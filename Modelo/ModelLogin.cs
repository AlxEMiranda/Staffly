using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    // DTO para encapsular el resultado del login
    public class ResultadoLogin
    {
        private bool _exito;
        private int _codigoError;
        private int _idUsuario;
        private int _idRol;
        private bool _debeCambiarClave;
        private string _nombreUsuario;

        public ResultadoLogin()
        {
            _exito = false;
            _codigoError = -1; // -1 = credenciales incorrectas por defecto
            _nombreUsuario = string.Empty;
        }

        public bool Exito { get => _exito; set => _exito = value; }
        public int CodigoError { get => _codigoError; set => _codigoError = value; }
        public int IdUsuario { get => _idUsuario; set => _idUsuario = value; }
        public int IdRol { get => _idRol; set => _idRol = value; }
        public bool DebeCambiarClave { get => _debeCambiarClave; set => _debeCambiarClave = value; }
        public string NombreUsuario { get => _nombreUsuario; set => _nombreUsuario = value; }
    }

    // Lógica de validación de credenciales
    public class ModelLogin
    {
        private ModelLogin() { }

        // Valida credenciales y retorna objeto ResultadoLogin
        public static ResultadoLogin ValidarCredenciales(string nombreUsuario, string contrasena)
        {
            var resultado = new ResultadoLogin { NombreUsuario = nombreUsuario };

            try
            {
                string contrasenaEncriptada = EncriptarContrasena(contrasena);

                // Query adaptada a snake_case
                string query = @"SELECT id_usuario, id_rol, id_estado_usuario, debe_cambiar_clave, bloqueado_hasta 
                                FROM usuarios 
                                WHERE nombre_usuario = @NombreUsuario AND clave = @Clave";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null)
                    {
                        resultado.CodigoError = -4;
                        return resultado;
                    }

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        cmd.Parameters.AddWithValue("@Clave", contrasenaEncriptada);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                resultado.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
                                resultado.IdRol = Convert.ToInt32(reader["id_rol"]);
                                resultado.DebeCambiarClave = Convert.ToInt32(reader["debe_cambiar_clave"]) == 1;

                                var idEstadoUsuario = Convert.ToInt32(reader["id_estado_usuario"]);
                                var bloqueadoHasta = reader["bloqueado_hasta"] as DateTime?;

                                // Verificar bloqueo temporal
                                if (bloqueadoHasta.HasValue && bloqueadoHasta.Value > DateTime.Now)
                                {
                                    resultado.CodigoError = -3;
                                    return resultado;
                                }

                                // Verificar estado activo
                                if (idEstadoUsuario != 1)
                                {
                                    resultado.CodigoError = -2;
                                    return resultado;
                                }

                                // Login exitoso
                                resultado.Exito = true;
                                resultado.CodigoError = 0;

                                // Actualizar BD en background
                                ActualizarUltimoAcceso(resultado.IdUsuario);
                                LimpiarIntentosFallidos(resultado.IdUsuario);
                            }
                            else
                            {
                                IncrementarIntentosFallidos(nombreUsuario);
                            }
                        }
                    }
                }
                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al validar credenciales: {ex.Message}");
                return resultado;
            }
        }

        // Incrementa intentos fallidos y bloquea si supera límite
        private static void IncrementarIntentosFallidos(string nombreUsuario)
        {
            try
            {
                string query = @"UPDATE usuarios 
                                SET intentos_fallidos = intentos_fallidos + 1,
                                    bloqueado_hasta = CASE 
                                        WHEN intentos_fallidos + 1 >= 5 THEN DATEADD(MINUTE, 15, GETDATE())
                                        ELSE NULL
                                    END
                                WHERE nombre_usuario = @NombreUsuario";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return;
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error al incrementar intentos: {ex.Message}"); }
        }

        // Limpia intentos tras login exitoso
        private static void LimpiarIntentosFallidos(int idUsuario)
        {
            try
            {
                string query = "UPDATE usuarios SET intentos_fallidos = 0, bloqueado_hasta = NULL WHERE id_usuario = @IdUsuario";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return;
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error al limpiar intentos: {ex.Message}"); }
        }

        // Actualiza fecha de último acceso
        private static void ActualizarUltimoAcceso(int idUsuario)
        {
            try
            {
                string query = "UPDATE usuarios SET ultimo_acceso = GETDATE() WHERE id_usuario = @IdUsuario";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return;
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error al actualizar acceso: {ex.Message}"); }
        }

        // Encriptación SHA-256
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

        // Obtiene un usuario por id para restaurar una sesión guardada.
        // No toca intentos fallidos ni último acceso: no es un inicio de sesión con credenciales.
        public static ResultadoLogin ObtenerPorId(int idUsuario)
        {
            var resultado = new ResultadoLogin();

            try
            {
                string query = @"SELECT id_usuario, nombre_usuario, id_rol, id_estado_usuario,
                                debe_cambiar_clave, bloqueado_hasta
                         FROM usuarios
                         WHERE id_usuario = @IdUsuario";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null)
                    {
                        resultado.CodigoError = -4;
                        return resultado;
                    }

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                resultado.CodigoError = -1; // El usuario ya no existe
                                return resultado;
                            }

                            resultado.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
                            resultado.NombreUsuario = Convert.ToString(reader["nombre_usuario"]) ?? string.Empty;
                            resultado.IdRol = Convert.ToInt32(reader["id_rol"]);
                            resultado.DebeCambiarClave = Convert.ToInt32(reader["debe_cambiar_clave"]) == 1;

                            var idEstadoUsuario = Convert.ToInt32(reader["id_estado_usuario"]);
                            var bloqueadoHasta = reader["bloqueado_hasta"] as DateTime?;

                            if (bloqueadoHasta.HasValue && bloqueadoHasta.Value > DateTime.Now)
                            {
                                resultado.CodigoError = -3;
                                return resultado;
                            }

                            if (idEstadoUsuario != 1)
                            {
                                resultado.CodigoError = -2;
                                return resultado;
                            }

                            resultado.Exito = true;
                            resultado.CodigoError = 0;
                        }
                    }
                }
                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener usuario por id: {ex.Message}");
                return resultado;
            }
        }
    }
}