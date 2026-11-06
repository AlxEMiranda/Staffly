using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    public class ModeloRegistroUsuario
    {
        private ModeloRegistroUsuario() { }

        /// Registra el usuario administrador en la base de datos.
        /// El modelo obtiene su propia conexión internamente.
        public static bool RegistrarUsuario(string nombreUsuario, string nombre,
                                            string correo, string contrasena, int idRol)
        {
            try
            {
                // Encriptar contraseña (lógica exclusiva del modelo)
                string contrasenaEncriptada = EncriptarContrasena(contrasena);

                // Query adaptada a snake_case
                string query = @"INSERT INTO usuarios 
                                (nombre_usuario, nombre, correo, clave, debe_cambiar_clave, 
                                 intentos_fallidos, id_rol, id_estado_usuario) 
                                VALUES 
                                (@NombreUsuario, @Nombre, @Correo, @Clave, 1, 0, @IdRol, 1)";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        cmd.Parameters.AddWithValue("@Nombre", nombre);
                        cmd.Parameters.AddWithValue("@Correo", correo);
                        cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);
                        cmd.Parameters.AddWithValue("@IdRol", idRol);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error SQL al registrar usuario: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar usuario: {ex.Message}");
                return false;
            }
        }

        /// Encripta la contraseña usando SHA-256
        private static string EncriptarContrasena(string contrasena)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                var builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}