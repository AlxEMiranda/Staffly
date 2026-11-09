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

    public sealed class EstadoBloqueoLogin
    {
        public int Codigo { get; set; }
        public int SegundosRestantes { get; set; }
    }

    // Lógica de validación de credenciales
    public class ModelLogin
    {
        private ModelLogin() { }

        // Valida credenciales y retorna objeto ResultadoLogin
        public static ResultadoLogin ValidarCredenciales(string nombreUsuario, string contrasena)
        {
            var resultado = new ResultadoLogin();
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(contrasena))
                return resultado;
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) { resultado.CodigoError = -4; return resultado; }
                    using (var transaccion = conexion.BeginTransaction(System.Data.IsolationLevel.Serializable))
                    {
                        try
                        {
                            // La fila se bloquea hasta terminar la validación, evitando carreras entre intentos.
                            using (var cmd = new SqlCommand(@"SELECT id_usuario, nombre_usuario, clave, id_rol,
                                id_estado_usuario, debe_cambiar_clave, intentos_fallidos, bloqueado_hasta, bloqueos_temporales
                                FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                                WHERE nombre_usuario = @nombre", conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@nombre", nombreUsuario.Trim());
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        resultado.CodigoError = -1;
                                        // No se revela si el nombre de usuario existe.
                                    }
                                    else
                                    {
                                        int id = Convert.ToInt32(reader["id_usuario"]);
                                        int estado = Convert.ToInt32(reader["id_estado_usuario"]);
                                        int rol = Convert.ToInt32(reader["id_rol"]);
                                        bool cambiar = Convert.ToInt32(reader["debe_cambiar_clave"]) == 1;
                                        int intentos = reader["intentos_fallidos"] == DBNull.Value ? 0 : Convert.ToInt32(reader["intentos_fallidos"]);
                                        int bloqueosPrevios = reader["bloqueos_temporales"] == DBNull.Value ? 0 : Convert.ToInt32(reader["bloqueos_temporales"]);
                                        DateTime? hasta = reader["bloqueado_hasta"] == DBNull.Value
                                            ? (DateTime?)null : Convert.ToDateTime(reader["bloqueado_hasta"]);
                                        string hashGuardado = Convert.ToString(reader["clave"]);
                                        string nombreGuardado = Convert.ToString(reader["nombre_usuario"]);
                                        reader.Close();

                                        if (estado == 2) resultado.CodigoError = -2;
                                        else if (estado == 3) resultado.CodigoError = -5;
                                        else if (estado != 1) resultado.CodigoError = -2;
                                        else if (hasta.HasValue && hasta.Value > DateTime.Now)
                                            resultado.CodigoError = -3;
                                        else
                                        {
                                            // Al expirar el bloqueo comienza una nueva ventana de intentos.
                                            if (hasta.HasValue) intentos = 0;
                                            string hashIngresado = EncriptarContrasena(contrasena);
                                            bool coincide = string.Equals(hashGuardado, hashIngresado,
                                                StringComparison.OrdinalIgnoreCase);
                                            if (coincide)
                                            {
                                                using (var update = new SqlCommand(@"UPDATE usuarios SET
                                                    intentos_fallidos=0, bloqueado_hasta=NULL, ultimo_acceso=GETDATE()
                                                    WHERE id_usuario=@id", conexion, transaccion))
                                                {
                                                    update.Parameters.AddWithValue("@id", id);
                                                    update.ExecuteNonQuery();
                                                }
                                                resultado.Exito = true;
                                                resultado.CodigoError = 0;
                                                resultado.IdUsuario = id;
                                                resultado.IdRol = rol;
                                                resultado.NombreUsuario = nombreGuardado;
                                                resultado.DebeCambiarClave = cambiar;
                                            }
                                            else
                                            {
                                                intentos++;
                                                // Primer grupo de 5 fallos: bloqueo temporal.
                                                // Segundo grupo de 5 fallos: bloqueo administrativo.
                                                bool alcanzoLimite = intentos >= 5;
                                                bool bloqueoDefinitivo = alcanzoLimite && bloqueosPrevios >= 1;
                                                using (var update = new SqlCommand(@"UPDATE usuarios SET
                                                    intentos_fallidos=@intentos,
                                                    bloqueado_hasta=CASE WHEN @definitivo=1 THEN NULL
                                                        WHEN @limite=1 THEN DATEADD(MINUTE, 15, GETDATE())
                                                        ELSE NULL END,
                                                    bloqueos_temporales=CASE WHEN @limite=1 AND @definitivo=0
                                                        THEN bloqueos_temporales+1 ELSE bloqueos_temporales END,
                                                    id_estado_usuario=CASE WHEN @definitivo=1 THEN 3
                                                        ELSE id_estado_usuario END
                                                    WHERE id_usuario=@id", conexion, transaccion))
                                                {
                                                    update.Parameters.AddWithValue("@id", id);
                                                    update.Parameters.AddWithValue("@intentos", intentos);
                                                    update.Parameters.AddWithValue("@limite", alcanzoLimite ? 1 : 0);
                                                    update.Parameters.AddWithValue("@definitivo", bloqueoDefinitivo ? 1 : 0);
                                                    update.ExecuteNonQuery();
                                                }
                                                resultado.CodigoError = bloqueoDefinitivo ? -5
                                                    : alcanzoLimite ? -3 : -1;
                                            }
                                        }
                                    }
                                }
                            }
                            transaccion.Commit();
                        }
                        catch { transaccion.Rollback(); throw; }
                    }
                }
            }
            catch (SqlException)
            {
                resultado = new ResultadoLogin { CodigoError = -4 };
            }
            catch (Exception)
            {
                resultado = new ResultadoLogin { CodigoError = -4 };
            }
            return resultado;
        }

        // Consulta el bloqueo usando la hora del servidor SQL, no la del equipo.
        // Codigo: 0 disponible, -2 inactivo, -3 temporal, -4 conexión, -5 administrativo, -1 inexistente.
        public static EstadoBloqueoLogin ConsultarBloqueo(string nombreUsuario)
        {
            var estado = new EstadoBloqueoLogin { Codigo = -4 };
            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                estado.Codigo = -1;
                return estado;
            }
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return estado;
                    const string sql = @"SELECT id_estado_usuario,
                        CASE WHEN bloqueado_hasta > GETDATE()
                             THEN DATEDIFF(SECOND, GETDATE(), bloqueado_hasta) + 1
                             ELSE 0 END AS segundos_restantes
                        FROM usuarios WHERE nombre_usuario = @usuario";
                    using (var cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@usuario", nombreUsuario.Trim());
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) { estado.Codigo = -1; return estado; }
                            int administrativo = Convert.ToInt32(reader["id_estado_usuario"]);
                            int segundos = Convert.ToInt32(reader["segundos_restantes"]);
                            estado.SegundosRestantes = Math.Max(0, segundos);
                            estado.Codigo = administrativo == 3 ? -5 : administrativo != 1 ? -2
                                : segundos > 0 ? -3 : 0;
                        }
                    }
                }
            }
            catch (Exception) { estado.Codigo = -4; }
            return estado;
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