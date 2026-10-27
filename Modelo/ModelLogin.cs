using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Modelo
{
    /// <summary>
    /// Clase de transporte de datos (DTO) que encapsula el resultado 
    /// de la validación de credenciales de inicio de sesión.
    /// </summary>
    public class ResultadoLogin
    {
        // Campos privados en camelCase
        private bool exito;
        private int codigoError;
        private int idUsuario;
        private int idRol;
        private bool debeCambiarClave;
        private string nombreUsuario;

        // Constructor de la clase
        public ResultadoLogin()
        {
            // Valores por defecto para un intento fallido
            this.exito = false;
            this.codigoError = -1; // -1 = credenciales incorrectas por defecto
            this.nombreUsuario = string.Empty;
        }

        // Propiedad pública que permite obtener y modificar el estado de éxito
        public bool Exito
        {
            get { return this.exito; }
            set { this.exito = value; }
        }

        // Propiedad pública que permite obtener y modificar el código de error
        // (0 = éxito, -1 = credenciales, -2 = inactivo, -3 = bloqueado)
        public int CodigoError
        {
            get { return this.codigoError; }
            set { this.codigoError = value; }
        }

        // Propiedad pública que permite obtener y modificar el Id del usuario
        public int IdUsuario
        {
            get { return this.idUsuario; }
            set { this.idUsuario = value; }
        }

        // Propiedad pública que permite obtener y modificar el Id del rol
        public int IdRol
        {
            get { return this.idRol; }
            set { this.idRol = value; }
        }

        // Propiedad pública que permite obtener y modificar si debe cambiar la clave
        public bool DebeCambiarClave
        {
            get { return this.debeCambiarClave; }
            set { this.debeCambiarClave = value; }
        }

        // Propiedad pública que permite obtener y modificar el nombre de usuario
        public string NombreUsuario
        {
            get { return this.nombreUsuario; }
            set { this.nombreUsuario = value; }
        }
    }

    /// <summary>
    /// Clase encargada de la lógica de validación de credenciales contra la base de datos.
    /// </summary>
    public class ModeloLogin
    {
        // Constructor privado para evitar la instanciación de esta clase utilitaria
        private ModeloLogin()
        {
        }

        /// <summary>
        /// Valida las credenciales del usuario y retorna un objeto ResultadoLogin con los datos.
        /// </summary>
        public static ResultadoLogin ValidarCredenciales(SqlConnection conexion, string nombreUsuario, string contrasena)
        {
            // Instanciamos el objeto de retorno con valores por defecto (fallido)
            ResultadoLogin resultado = new ResultadoLogin();
            resultado.NombreUsuario = nombreUsuario;

            try
            {
                // Encriptar la contraseña ingresada para compararla con la BD
                string contrasenaEncriptada = EncriptarContrasena(contrasena);

                string query = @"SELECT IdUsuario, IdRol, IdEstadoUsuario, DebeCambiarClave, BloqueadoHasta 
                                FROM Usuarios 
                                WHERE NombreUsuario = @NombreUsuario AND Clave = @Clave";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Asignamos los datos obtenidos a las propiedades del objeto resultado
                            resultado.IdUsuario = Convert.ToInt32(reader["IdUsuario"]);
                            resultado.IdRol = Convert.ToInt32(reader["IdRol"]);
                            resultado.DebeCambiarClave = Convert.ToInt32(reader["DebeCambiarClave"]) == 1;

                            int idEstadoUsuario = Convert.ToInt32(reader["IdEstadoUsuario"]);
                            DateTime? bloqueadoHasta = reader["BloqueadoHasta"] as DateTime?;

                            // 1. Verificar si el usuario está bloqueado temporalmente
                            if (bloqueadoHasta.HasValue && bloqueadoHasta.Value > DateTime.Now)
                            {
                                resultado.CodigoError = -3;
                                return resultado;
                            }

                            // 2. Verificar si el usuario está activo (1 = Activo)
                            if (idEstadoUsuario != 1)
                            {
                                resultado.CodigoError = -2;
                                return resultado;
                            }

                            // 3. Si llegamos aquí, el login es exitoso
                            resultado.Exito = true;
                            resultado.CodigoError = 0;

                            // Actualizar último acceso y limpiar intentos fallidos en la BD
                            ActualizarUltimoAcceso(conexion, resultado.IdUsuario);
                            LimpiarIntentosFallidos(conexion, resultado.IdUsuario);
                        }
                        else
                        {
                            // Credenciales incorrectas: incrementar intentos fallidos en la BD
                            IncrementarIntentosFallidos(conexion, nombreUsuario);
                        }
                    }
                }

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al validar credenciales en el Modelo: {ex.Message}");
                return resultado; // Retorna el objeto con Exito = false y CodigoError = -1
            }
        }

        /// <summary>
        /// Incrementa el contador de intentos fallidos y bloquea si supera el límite (5 intentos = 15 min)
        /// </summary>
        private static void IncrementarIntentosFallidos(SqlConnection conexion, string nombreUsuario)
        {
            try
            {
                string query = @"UPDATE Usuarios 
                                SET IntentosFallidos = IntentosFallidos + 1,
                                    BloqueadoHasta = CASE 
                                        WHEN IntentosFallidos + 1 >= 5 THEN DATEADD(MINUTE, 15, GETDATE())
                                        ELSE NULL
                                    END
                                WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al incrementar intentos fallidos: {ex.Message}");
            }
        }

        /// <summary>
        /// Limpia los intentos fallidos y el bloqueo después de un login exitoso
        /// </summary>
        private static void LimpiarIntentosFallidos(SqlConnection conexion, int idUsuario)
        {
            try
            {
                string query = "UPDATE Usuarios SET IntentosFallidos = 0, BloqueadoHasta = NULL WHERE IdUsuario = @IdUsuario";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al limpiar intentos fallidos: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza la fecha del último acceso del usuario
        /// </summary>
        private static void ActualizarUltimoAcceso(SqlConnection conexion, int idUsuario)
        {
            try
            {
                string query = "UPDATE Usuarios SET UltimoAcceso = GETDATE() WHERE IdUsuario = @IdUsuario";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar último acceso: {ex.Message}");
            }
        }

        /// <summary>
        /// Encripta la contraseña usando el algoritmo SHA-256
        /// </summary>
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
    }
}
