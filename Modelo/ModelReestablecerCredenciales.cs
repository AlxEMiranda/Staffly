using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Modelo
{
    public class ModelReestablecerCredenciales
    {
        // Constructor privado
        private ModelReestablecerCredenciales()
        {
        }

        /// <summary>
        /// Actualiza la contraseña del usuario en la base de datos usando el nombre de usuario.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="nombreUsuario">Nombre de usuario cuya contraseña se actualizará</param>
        /// <param name="nuevaContrasena">Nueva contraseña en texto plano</param>
        /// <returns>True si la actualización fue exitosa</returns>
        public static bool ActualizarContrasena(SqlConnection conexion, string nombreUsuario, string nuevaContrasena)
        {
            try
            {
                // 1. Encriptar la nueva contraseña con SHA-256
                string contrasenaEncriptada = EncriptarContrasena(nuevaContrasena);

                // 2. Query de actualización
                string query = @"UPDATE Usuarios 
                                SET Clave = @Clave, 
                                    DebeCambiarClave = 0, 
                                    IntentosFallidos = 0, 
                                    BloqueadoHasta = NULL
                                WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        Console.WriteLine($"Contraseña actualizada exitosamente para: {nombreUsuario}");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"No se encontró el usuario: {nombreUsuario}");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Encripta la contraseña usando SHA-256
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
