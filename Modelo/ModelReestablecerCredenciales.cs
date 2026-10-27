using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Modelo
{
    public class ModelReestablecerCredenciales
    {
        // Constructor privado para evitar la instanciación de esta clase
        private ModelReestablecerCredenciales()
        {
        }

        /// <summary>
        /// Actualiza la contraseña del usuario en la base de datos.
        /// Encripta la contraseña, marca DebeCambiarClave = 0, y limpia intentos fallidos.
        /// </summary>
        /// <param name="conexion">Conexión abierta a la base de datos</param>
        /// <param name="idUsuario">Id del usuario que cambia su contraseña</param>
        /// <param name="nuevaContrasena">La nueva contraseña en texto plano</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario</returns>
        public static bool ActualizarContrasena(SqlConnection conexion, int idUsuario, string nuevaContrasena)
        {
            try
            {
                // Encriptar la nueva contraseña con SHA-256
                string contrasenaEncriptada = EncriptarContrasena(nuevaContrasena);

                // Query que actualiza la contraseña, marca que ya no debe cambiarla,
                // limpia intentos fallidos y quita el bloqueo si existía
                string query = @"UPDATE Usuarios 
                                SET Clave = @Clave, 
                                    DebeCambiarClave = 0, 
                                    IntentosFallidos = 0, 
                                    BloqueadoHasta = NULL 
                                WHERE IdUsuario = @IdUsuario";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    return filasAfectadas > 0;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error SQL al actualizar contraseña: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Encripta la contraseña usando el algoritmo SHA-256
        /// (debe coincidir con la encriptación usada en el registro)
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
