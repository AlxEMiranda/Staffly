using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    public class ModelReestablecerCredenciales
    {
        private ModelReestablecerCredenciales() { }

        // Actualiza contraseña, limpia flags de seguridad y retorna éxito/fallo
        public static bool ActualizarContrasena(string nombreUsuario, string nuevaContrasena)
        {
            try
            {
                // 1. Encriptar la nueva contraseña con SHA-256
                var contrasenaEncriptada = EncriptarContrasena(nuevaContrasena);

                // 2. Query adaptada a snake_case
                var query = @"UPDATE usuarios 
                            SET clave = @Clave, 
                                debe_cambiar_clave = 0, 
                                intentos_fallidos = 0, 
                                bloqueado_hasta = NULL
                            WHERE nombre_usuario = @NombreUsuario";

                // 3. El modelo obtiene y gestiona su propia conexión
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

                        var filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            Console.WriteLine($"Contraseña actualizada exitosamente para: {nombreUsuario}");
                            return true;
                        }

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

        // Encripta texto plano usando SHA-256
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