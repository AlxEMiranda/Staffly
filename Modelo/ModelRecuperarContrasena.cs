using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    public class ModelRecuperarContrasena
    {
        private ModelRecuperarContrasena() { }

        // Genera PIN, lo guarda en BD y envía correo. Retorna el correo del usuario o null si falla.
        public static string GenerarYGuardarPin(string nombreUsuario)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return null;

                    // Obtener correo del usuario
                    string correoUsuario = null;
                    var queryCorreo = "SELECT correo FROM usuarios WHERE nombre_usuario = @NombreUsuario";
                    using (var cmd = new SqlCommand(queryCorreo, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        correoUsuario = cmd.ExecuteScalar() as string;
                    }

                    if (string.IsNullOrEmpty(correoUsuario)) return null;

                    // Generar y encriptar PIN
                    var pin = GenerarPinAleatorio();
                    var pinEncriptado = EncriptarPin(pin);
                    var fechaVencimiento = DateTime.Now.AddMinutes(10);

                    // Guardar PIN en BD
                    var queryGuardar = @"INSERT INTO pines_recuperacion 
                                          (pin, fecha_creacion, fecha_vencimiento, intentos, usado, id_usuario)
                                          SELECT @Pin, GETDATE(), @FechaVencimiento, 0, 0, id_usuario
                                          FROM usuarios WHERE nombre_usuario = @NombreUsuario";

                    using (var cmd = new SqlCommand(queryGuardar, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Pin", pinEncriptado);
                        cmd.Parameters.AddWithValue("@FechaVencimiento", fechaVencimiento);
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        cmd.ExecuteNonQuery();
                    }

                    // Enviar correo
                    EnviarCorreoConPin(conexion, correoUsuario, pin);

                    return correoUsuario;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al generar PIN: {ex.Message}");
                return null;
            }
        }

        // Valida PIN ingresado contra el último generado no usado
        public static bool ValidarPin(string nombreUsuario, string pinIngresado)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;

                    var pinEncriptado = EncriptarPin(pinIngresado);
                    var query = @"SELECT TOP 1 id_pin, fecha_vencimiento, usado, intentos
                                FROM pines_recuperacion 
                                WHERE id_usuario = (SELECT id_usuario FROM usuarios WHERE nombre_usuario = @NombreUsuario)
                                AND pin = @Pin
                                ORDER BY fecha_creacion DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        cmd.Parameters.AddWithValue("@Pin", pinEncriptado);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var idPin = Convert.ToInt32(reader["id_pin"]);
                                var fechaVencimiento = Convert.ToDateTime(reader["fecha_vencimiento"]);
                                var usado = Convert.ToInt32(reader["usado"]);
                                var intentos = Convert.ToInt32(reader["intentos"]);

                                if (usado == 1 || fechaVencimiento < DateTime.Now || intentos >= 3)
                                    return false;

                                MarcarPinComoUsado(idPin);
                                return true;
                            }
                        }
                    }

                    IncrementarIntentosPin(nombreUsuario);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al validar PIN: {ex.Message}");
                return false;
            }
        }

        // Actualiza contraseña, encripta y limpia flags de seguridad
        public static bool ActualizarContrasena(string nombreUsuario, string nuevaContrasena)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;

                    var contrasenaEncriptada = EncriptarContrasena(nuevaContrasena);
                    var query = @"UPDATE usuarios 
                                SET clave = @Clave, debe_cambiar_clave = 0, intentos_fallidos = 0, bloqueado_hasta = NULL
                                WHERE nombre_usuario = @NombreUsuario";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
                return false;
            }
        }

        // Envía correo con PIN usando configuración de empresa
        private static void EnviarCorreoConPin(SqlConnection conexion, string correoDestino, string pin)
        {
            try
            {
                string correoRemitente = null;
                string nombreEmpresa = null;

                var queryEmpresa = "SELECT TOP 1 correo, nombre_empresa FROM empresa WHERE id_empresa = 1";
                using (var cmd = new SqlCommand(queryEmpresa, conexion))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        correoRemitente = reader["correo"] as string;
                        nombreEmpresa = reader["nombre_empresa"] as string;
                    }
                }

                if (string.IsNullOrEmpty(correoRemitente)) return;

                var claveAplicacion = ObtenerConfiguracion(conexion, "clave_aplicacion");
                if (string.IsNullOrEmpty(claveAplicacion)) return;

                using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtpClient.Credentials = new NetworkCredential(correoRemitente, claveAplicacion);
                    smtpClient.EnableSsl = true;
                    smtpClient.Timeout = 10000;

                    using (var mailMessage = new MailMessage())
                    {
                        mailMessage.From = new MailAddress(correoRemitente, nombreEmpresa ?? "Staffly");
                        mailMessage.To.Add(correoDestino);
                        mailMessage.Subject = $"Recuperación de Contraseña - {nombreEmpresa ?? "Staffly"}";
                        mailMessage.IsBodyHtml = true;
                        mailMessage.Body = GenerarCuerpoCorreo(pin, nombreEmpresa ?? "Staffly");
                        smtpClient.Send(mailMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar correo: {ex.Message}");
            }
        }

        // Obtiene valor de configuración desde tabla configuraciones
        private static string ObtenerConfiguracion(SqlConnection conexion, string clave)
        {
            try
            {
                var query = "SELECT valor FROM configuraciones WHERE clave = @Clave";
                using (var cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Clave", clave);
                    return cmd.ExecuteScalar() as string;
                }
            }
            catch { return null; }
        }

        // Genera cuerpo HTML del correo
        private static string GenerarCuerpoCorreo(string pin, string nombreEmpresa) => $@"
<html><body style='font-family:Arial,sans-serif;background:#f4f4f4;padding:20px;'>
<div style='max-width:600px;margin:0 auto;background:white;padding:30px;border-radius:10px;box-shadow:0 2px 10px rgba(0,0,0,0.1);'>
<h1 style='color:#3d6680;text-align:center;'>Recuperación de Contraseña</h1>
<p style='font-size:16px;color:#333;'>Hola,</p>
<p style='font-size:16px;color:#333;'>Hemos recibido una solicitud para restablecer tu contraseña en <strong>{nombreEmpresa}</strong>.</p>
<p style='font-size:16px;color:#333;'>Tu código PIN de verificación es:</p>
<div style='background:#f2af2d;padding:20px;text-align:center;border-radius:8px;margin:20px 0;'>
<h2 style='color:white;font-size:36px;margin:0;letter-spacing:5px;'>{pin}</h2></div>
<p style='font-size:14px;color:#666;'>Este código expira en <strong>10 minutos</strong>.</p>
<p style='font-size:14px;color:#666;'>Si no solicitaste este cambio, ignora este correo.</p>
<hr style='border:none;border-top:1px solid #eee;margin:20px 0;'>
<p style='font-size:12px;color:#999;text-align:center;'>© 2026 {nombreEmpresa} - Sistema Staffly</p></div></body></html>";

        // Genera PIN aleatorio de 6 dígitos
        private static string GenerarPinAleatorio() => new Random().Next(100000, 999999).ToString();

        // Encripta texto con SHA-256
        private static string EncriptarPin(string texto) => EncriptarContrasena(texto);

        // Encripta contraseña con SHA-256
        private static string EncriptarContrasena(string contrasena)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                var builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        // Marca PIN como usado
        private static void MarcarPinComoUsado(int idPin)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return;
                    var query = "UPDATE pines_recuperacion SET usado = 1 WHERE id_pin = @IdPin";
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@IdPin", idPin);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error al marcar PIN: {ex.Message}"); }
        }

        // Incrementa intentos fallidos del PIN más reciente
        private static void IncrementarIntentosPin(string nombreUsuario)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return;
                    var query = @"UPDATE pines_recuperacion 
                                SET intentos = intentos + 1 
                                WHERE id_usuario = (SELECT id_usuario FROM usuarios WHERE nombre_usuario = @NombreUsuario)
                                AND usado = 0 AND fecha_vencimiento > GETDATE()";
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error al incrementar intentos: {ex.Message}"); }
        }
    }
}