using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Modelo
{
    public class ModeloRegistroUsuario
    {
        // Constructor privado
        private ModeloRegistroUsuario()
        {
        }

        /// <summary>
        /// Registra el usuario en la base de datos.
        /// Recibe la conexión ya abierta desde el Controlador para mantener la independencia.
        /// </summary>
        public static bool RegistrarUsuario(SqlConnection conexion, string nombreUsuario, string nombre,
                                            string correo, string contrasena, int idRol)
        {
            try
            {
                // Encriptar la contraseña antes de guardarla (lógica propia del modelo)
                string contrasenaEncriptada = EncriptarContrasena(contrasena);

                // Query de inserción (DebeCambiarClave = 1, IntentosFallidos = 0, IdEstadoUsuario = 1)
                string query = @"INSERT INTO Usuarios 
                                (NombreUsuario, Nombre, Correo, Clave, DebeCambiarClave, 
                                 IntentosFallidos, IdRol, IdEstadoUsuario) 
                                VALUES 
                                (@NombreUsuario, @Nombre, @Correo, @Clave, 1, 0, @IdRol, 1)";

                // Usamos la conexión que nos pasó el controlador
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);
                    cmd.Parameters.AddWithValue("@IdRol", idRol);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    return filasAfectadas > 0;
                }
            }
            catch (SqlException ex)
            {
                // Solo registramos el error. La Vista se encargará de mostrarlo.
                Console.WriteLine($"Error SQL al registrar usuario: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar usuario: {ex.Message}");
                return false;
            }
            // Nota: No cerramos la conexión aquí, porque el Controlador es el dueño de la conexión.
        }

        /// <summary>
        /// Encripta la contraseña usando SHA-256.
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
