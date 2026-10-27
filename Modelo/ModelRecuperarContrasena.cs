using Microsoft.Data.SqlClient;
using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    public class ModelRecuperarContrasena
    {
        // Constructor privado para evitar la instanciación de esta clase
        private ModelRecuperarContrasena()
        {
        }

        /// <summary>
        /// Obtiene el correo del usuario, genera un PIN de 6 dígitos, lo guarda en la BD 
        /// y lo envía por correo electrónico usando el correo de la empresa registrada.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="nombreUsuario">Nombre de usuario que solicita la recuperación</param>
        /// <returns>El correo del usuario si todo fue exitoso, null en caso de error</returns>
        public static string GenerarYGuardarPin(SqlConnection conexion, string nombreUsuario)
        {
            try
            {
                // 1. Obtener el correo del usuario desde la tabla Usuarios
                string correoUsuario = null;
                string queryObtenerCorreo = "SELECT Correo FROM Usuarios WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand cmd = new SqlCommand(queryObtenerCorreo, conexion))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    correoUsuario = cmd.ExecuteScalar() as string;
                }

                // Si no se encontró el usuario, retornar null
                if (string.IsNullOrEmpty(correoUsuario))
                {
                    return null;
                }

                // 2. Generar PIN aleatorio de 6 dígitos
                string pin = GenerarPinAleatorio();

                // 3. Encriptar el PIN usando SHA-256 antes de guardarlo
                string pinEncriptado = EncriptarPin(pin);

                // 4. Calcular fecha de vencimiento (10 minutos desde ahora)
                DateTime fechaVencimiento = DateTime.Now.AddMinutes(10);

                // 5. Guardar el PIN en la tabla PinesRecuperacion
                string queryGuardarPin = @"INSERT INTO PinesRecuperacion 
                                          (Pin, FechaCreacion, FechaVencimiento, Intentos, Usado, IdUsuario)
                                          SELECT @Pin, GETDATE(), @FechaVencimiento, 0, 0, IdUsuario
                                          FROM Usuarios WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand cmd = new SqlCommand(queryGuardarPin, conexion))
                {
                    cmd.Parameters.AddWithValue("@Pin", pinEncriptado);
                    cmd.Parameters.AddWithValue("@FechaVencimiento", fechaVencimiento);
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    cmd.ExecuteNonQuery();
                }

                // 6. Enviar el correo real con el PIN usando el correo de la empresa
                bool enviado = EnviarCorreoConPin(conexion, correoUsuario, pin);

                if (!enviado)
                {
                    Console.WriteLine("Advertencia: No se pudo enviar el correo con el PIN");
                }

                // Retornar el correo del usuario para mostrarlo en la UI
                return correoUsuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al generar PIN: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Valida el PIN ingresado por el usuario contra el último PIN generado y no usado.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="nombreUsuario">Nombre de usuario que valida el PIN</param>
        /// <param name="pinIngresado">PIN de 6 dígitos ingresado por el usuario</param>
        /// <returns>True si el PIN es válido, false en caso contrario</returns>
        public static bool ValidarPin(SqlConnection conexion, string nombreUsuario, string pinIngresado)
        {
            try
            {
                // Encriptar el PIN ingresado para compararlo con el almacenado
                string pinEncriptado = EncriptarPin(pinIngresado);

                string query = @"SELECT TOP 1 IdPin, FechaVencimiento, Usado, Intentos
                                FROM PinesRecuperacion 
                                WHERE IdUsuario = (SELECT IdUsuario FROM Usuarios WHERE NombreUsuario = @NombreUsuario)
                                AND Pin = @Pin
                                ORDER BY FechaCreacion DESC";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    cmd.Parameters.AddWithValue("@Pin", pinEncriptado);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int idPin = Convert.ToInt32(reader["IdPin"]);
                            DateTime fechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]);
                            int usado = Convert.ToInt32(reader["Usado"]);
                            int intentos = Convert.ToInt32(reader["Intentos"]);

                            // Verificar si el PIN ya fue usado
                            if (usado == 1)
                            {
                                return false;
                            }

                            // Verificar si el PIN ha vencido
                            if (fechaVencimiento < DateTime.Now)
                            {
                                return false;
                            }

                            // Verificar si superó el máximo de intentos (3)
                            if (intentos >= 3)
                            {
                                return false;
                            }

                            // PIN válido: marcarlo como usado
                            MarcarPinComoUsado(conexion, idPin);
                            return true;
                        }
                    }
                }

                // Si no encontró el PIN, incrementar intentos fallidos
                IncrementarIntentosPin(conexion, nombreUsuario);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al validar PIN: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Actualiza la contraseña del usuario, la encripta y limpia los flags de seguridad.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="nombreUsuario">Nombre de usuario cuya contraseña se actualizará</param>
        /// <param name="nuevaContrasena">Nueva contraseña en texto plano</param>
        /// <returns>True si la actualización fue exitosa</returns>
        public static bool ActualizarContrasena(SqlConnection conexion, string nombreUsuario, string nuevaContrasena)
        {
            try
            {
                // Encriptar la nueva contraseña antes de guardarla
                string contrasenaEncriptada = EncriptarContrasena(nuevaContrasena);

                string query = @"UPDATE Usuarios 
                                SET Clave = @Clave, DebeCambiarClave = 0, IntentosFallidos = 0, BloqueadoHasta = NULL
                                WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Envía el correo con el PIN usando el correo de la empresa registrada en el primer uso.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="correoDestino">Correo del usuario que recibirá el PIN</param>
        /// <param name="pin">PIN de 6 dígitos en texto plano</param>
        /// <returns>True si el correo se envió correctamente</returns>
        private static bool EnviarCorreoConPin(SqlConnection conexion, string correoDestino, string pin)
        {
            try
            {
                // 1. Obtener el correo y nombre de la empresa registrada (tabla Empresa es singleton)
                string correoRemitente = null;
                string nombreEmpresa = null;

                string queryEmpresa = "SELECT TOP 1 Correo, Nombre_empresa FROM Empresa WHERE IdEmpresa = 1";
                using (SqlCommand cmdEmpresa = new SqlCommand(queryEmpresa, conexion))
                {
                    using (SqlDataReader reader = cmdEmpresa.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            correoRemitente = reader["Correo"] as string;
                            nombreEmpresa = reader["Nombre_empresa"] as string;
                        }
                    }
                }

                // 2. Validar que la empresa tenga un correo registrado
                if (string.IsNullOrEmpty(correoRemitente))
                {
                    Console.WriteLine("Error: La empresa no tiene un correo registrado.");
                    return false;
                }

                // 3. Obtener la contraseña de aplicación desde la tabla Configuraciones
                string claveAplicacion = ObtenerConfiguracion(conexion, "ClaveAplicacion");

                if (string.IsNullOrEmpty(claveAplicacion))
                {
                    Console.WriteLine("Error: No hay contraseña de aplicación configurada en el sistema.");
                    return false;
                }

                // 4. Configurar el cliente SMTP (Gmail por defecto)
                string smtpServidor = "smtp.gmail.com";
                int smtpPuerto = 587;

                using (SmtpClient smtpClient = new SmtpClient(smtpServidor))
                {
                    smtpClient.Port = smtpPuerto;
                    smtpClient.Credentials = new NetworkCredential(correoRemitente, claveAplicacion);
                    smtpClient.EnableSsl = true;
                    smtpClient.Timeout = 10000; // 10 segundos de timeout

                    // 5. Crear el mensaje con el nombre de la empresa como remitente visible
                    using (MailMessage mailMessage = new MailMessage())
                    {
                        mailMessage.From = new MailAddress(correoRemitente, nombreEmpresa ?? "Staffly");
                        mailMessage.To.Add(correoDestino);
                        mailMessage.Subject = "Recuperación de Contraseña - " + (nombreEmpresa ?? "Staffly");
                        mailMessage.IsBodyHtml = true;
                        mailMessage.Body = GenerarCuerpoCorreo(pin, nombreEmpresa ?? "Staffly");

                        // 6. Enviar el correo
                        smtpClient.Send(mailMessage);
                    }
                }

                Console.WriteLine($"Correo enviado exitosamente desde {correoRemitente} a {correoDestino}");
                return true;
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"Error SMTP al enviar correo: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar correo: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Obtiene un valor de configuración desde la tabla Configuraciones.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="clave">Clave de la configuración a obtener</param>
        /// <returns>El valor de la configuración o null si no existe</returns>
        private static string ObtenerConfiguracion(SqlConnection conexion, string clave)
        {
            try
            {
                string query = "SELECT Valor FROM Configuraciones WHERE Clave = @Clave";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Clave", clave);
                    return cmd.ExecuteScalar() as string;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener configuración {clave}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Genera el cuerpo HTML del correo con el nombre de la empresa personalizada.
        /// </summary>
        /// <param name="pin">PIN de 6 dígitos a mostrar</param>
        /// <param name="nombreEmpresa">Nombre de la empresa registrada</param>
        /// <returns>Cadena HTML con el diseño del correo</returns>
        private static string GenerarCuerpoCorreo(string pin, string nombreEmpresa)
        {
            return $@"
                <html>
                <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <h1 style='color: #3d6680; text-align: center;'>Recuperación de Contraseña</h1>
                        <p style='font-size: 16px; color: #333;'>Hola,</p>
                        <p style='font-size: 16px; color: #333;'>Hemos recibido una solicitud para restablecer tu contraseña en <strong>{nombreEmpresa}</strong>.</p>
                        <p style='font-size: 16px; color: #333;'>Tu código PIN de verificación es:</p>
                        <div style='background-color: #f2af2d; padding: 20px; text-align: center; border-radius: 8px; margin: 20px 0;'>
                            <h2 style='color: white; font-size: 36px; margin: 0; letter-spacing: 5px;'>{pin}</h2>
                        </div>
                        <p style='font-size: 14px; color: #666;'>Este código expira en <strong>10 minutos</strong>.</p>
                        <p style='font-size: 14px; color: #666;'>Si no solicitaste este cambio, por favor ignora este correo.</p>
                        <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;'>
                        <p style='font-size: 12px; color: #999; text-align: center;'>© 2026 {nombreEmpresa} - Sistema Staffly</p>
                    </div>
                </body>
                </html>";
        }

        /// <summary>
        /// Genera un PIN aleatorio de 6 dígitos numéricos.
        /// </summary>
        /// <returns>Cadena de 6 dígitos (entre 100000 y 999999)</returns>
        private static string GenerarPinAleatorio()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        /// <summary>
        /// Encripta una cadena usando el algoritmo SHA-256.
        /// </summary>
        /// <param name="pin">Texto en plano a encriptar</param>
        /// <returns>Cadena encriptada en formato hexadecimal</returns>
        private static string EncriptarPin(string pin)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Encripta una contraseña usando el algoritmo SHA-256.
        /// </summary>
        /// <param name="contrasena">Contraseña en texto plano</param>
        /// <returns>Contraseña encriptada en formato hexadecimal</returns>
        private static string EncriptarContrasena(string contrasena)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Marca un PIN como usado en la base de datos para evitar reutilización.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="idPin">Identificador del PIN a marcar</param>
        private static void MarcarPinComoUsado(SqlConnection conexion, int idPin)
        {
            try
            {
                string query = "UPDATE PinesRecuperacion SET Usado = 1 WHERE IdPin = @IdPin";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@IdPin", idPin);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al marcar PIN como usado: {ex.Message}");
            }
        }

        /// <summary>
        /// Incrementa el contador de intentos fallidos del PIN más reciente del usuario.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="nombreUsuario">Nombre de usuario asociado al PIN</param>
        private static void IncrementarIntentosPin(SqlConnection conexion, string nombreUsuario)
        {
            try
            {
                string query = @"UPDATE PinesRecuperacion 
                                SET Intentos = Intentos + 1 
                                WHERE IdUsuario = (SELECT IdUsuario FROM Usuarios WHERE NombreUsuario = @NombreUsuario)
                                AND Usado = 0 AND FechaVencimiento > GETDATE()";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al incrementar intentos: {ex.Message}");
            }
        }
    }
}
