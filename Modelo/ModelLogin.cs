using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.Diagnostics;

namespace Modelo
{
    public class ResultadoLogin
    {
        public bool Exito;
        public int CodigoError = -1;
        public int IdUsuario;
        public int IdRol;
        public bool DebeCambiarClave;
        public string NombreUsuario = "";
    }

    public sealed class EstadoBloqueoLogin
    {
        public int Codigo;
        public int SegundosRestantes;
    }

    public class ModelLogin
    {
        private ModelLogin() { }

        private const int MaxIntentos = 5;
        private const int MaxBloqueos = 2;
        private const int MinutosBloqueo = 5;

        // 0 correcto; -1 clave incorrecta; -2 inactivo;
        // -3 bloqueo temporal; -4 error técnico;
        // -5 bloqueo permanente; -6 usuario inexistente.
        private static void MostrarErrorDebug(string etapa, Exception ex)
        {
            Debug.WriteLine("========== MODELLOGIN ==========");
            Debug.WriteLine("ETAPA: " + etapa);
            Debug.WriteLine("TIPO: " + ex.GetType().FullName);
            Debug.WriteLine("MENSAJE: " + ex.Message);
            if (ex is SqlException sqlEx)
            {
                Debug.WriteLine("SQL NUMERO: " + sqlEx.Number);
                Debug.WriteLine("SQL LINEA: " + sqlEx.LineNumber);
            }
            Debug.WriteLine(ex.ToString());
            Debug.WriteLine("================================");
            if (Debugger.IsAttached) Debugger.Break();
        }

        public static ResultadoLogin ValidarCredenciales(string nombreUsuario, string contrasena)
        {
            var resultado = new ResultadoLogin();
            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                resultado.CodigoError = -6;
                return resultado;
            }
            if (string.IsNullOrEmpty(contrasena))
            {
                resultado.CodigoError = -1;
                return resultado;
            }

            string etapa = "Abrir conexión";
            try
            {
                using (var cn = DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open) cn.Open();
                    etapa = "Iniciar transacción";
                    using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            etapa = "Consultar usuario";
                            const string sql = @"
                                SELECT u.id_usuario, u.nombre_usuario, u.clave,
                                       u.id_rol, u.id_estado_usuario,
                                       u.debe_cambiar_clave, u.intentos_fallidos,
                                       u.bloqueos_temporales, u.bloqueado_hasta,
                                       GETDATE() AS ahora,
                                       CASE WHEN u.id_colaborador IS NULL
                                                 OR c.id_estado_colaborador = 1
                                            THEN 1 ELSE 0 END AS laboral_activo
                                FROM dbo.usuarios u WITH (UPDLOCK, HOLDLOCK)
                                LEFT JOIN dbo.colaboradores c
                                    ON c.id_colaborador = u.id_colaborador
                                WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2
                                    = @usuario COLLATE Latin1_General_100_BIN2;";

                            int id = 0, rol = 0, estado = 0, intentos = 0, bloqueos = 0;
                            bool cambiar = false, laboral = false, encontrado = false;
                            DateTime? bloqueo = null;
                            DateTime ahora = DateTime.MinValue;
                            string guardado = "", nombre = "";

                            using (var cmd = new SqlCommand(sql, cn, tx))
                            {
                                cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 100).Value = nombreUsuario.Trim();
                                using (var r = cmd.ExecuteReader())
                                {
                                    encontrado = r.Read();
                                    if (encontrado)
                                    {
                                        id = Convert.ToInt32(r["id_usuario"]);
                                        rol = Convert.ToInt32(r["id_rol"]);
                                        estado = Convert.ToInt32(r["id_estado_usuario"]);
                                        cambiar = Convert.ToBoolean(r["debe_cambiar_clave"]);
                                        laboral = Convert.ToInt32(r["laboral_activo"]) == 1;
                                        intentos = r["intentos_fallidos"] == DBNull.Value ? 0 : Convert.ToInt32(r["intentos_fallidos"]);
                                        bloqueos = r["bloqueos_temporales"] == DBNull.Value ? 0 : Convert.ToInt32(r["bloqueos_temporales"]);
                                        bloqueo = r["bloqueado_hasta"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["bloqueado_hasta"]);
                                        ahora = Convert.ToDateTime(r["ahora"]);
                                        guardado = Convert.ToString(r["clave"]) ?? "";
                                        nombre = Convert.ToString(r["nombre_usuario"]) ?? "";
                                    }
                                }
                            }

                            if (!encontrado)
                            {
                                resultado.CodigoError = -6;
                                tx.Commit();
                                return resultado;
                            }

                            if (estado == 3 || bloqueos >= MaxBloqueos)
                            {
                                resultado.CodigoError = -5;
                            }
                            else if (!laboral || estado != 1)
                            {
                                resultado.CodigoError = -2;
                            }
                            else if (bloqueo.HasValue && bloqueo.Value > ahora)
                            {
                                resultado.CodigoError = -3;
                            }
                            else
                            {
                                etapa = "Verificar contraseña";
                                bool legado;
                                bool valido = SeguridadContrasenas.Verificar(contrasena, guardado, out legado);
                                if (valido)
                                {
                                    etapa = "Actualizar acceso correcto";
                                    string nuevoHash = legado && SeguridadContrasenas.EsSegura(contrasena)
                                        ? SeguridadContrasenas.CrearHash(contrasena)
                                        : guardado;
                                    using (var cmd = new SqlCommand(@"
                                        UPDATE dbo.usuarios
                                        SET clave = @clave, intentos_fallidos = 0,
                                            bloqueado_hasta = NULL, ultimo_acceso = GETDATE()
                                        WHERE id_usuario = @id;", cn, tx))
                                    {
                                        cmd.Parameters.Add("@clave", SqlDbType.VarChar, -1).Value = nuevoHash;
                                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                                        cmd.ExecuteNonQuery();
                                    }
                                    etapa = "Registrar inicio de sesión";
                                    ModelHistorial.RegistrarActividadSeguridad(cn, tx, id,
                                        "Inicio de sesión", "Inicio de sesión correcto de " + nombre + ".",
                                        idUsuarioAfectado: id);
                                    resultado.Exito = true;
                                    resultado.CodigoError = 0;
                                    resultado.IdUsuario = id;
                                    resultado.IdRol = rol;
                                    resultado.DebeCambiarClave = cambiar;
                                    resultado.NombreUsuario = nombre;
                                }
                                else
                                {
                                    etapa = "Calcular intentos fallidos";
                                    if (bloqueo.HasValue && bloqueo.Value <= ahora)
                                        intentos = 0;
                                    intentos++;
                                    bool limite = intentos >= MaxIntentos;
                                    if (limite) bloqueos++;
                                    bool permanente = limite && bloqueos >= MaxBloqueos;

                                    etapa = "Actualizar intentos y bloqueos";
                                    using (var cmd = new SqlCommand(@"
                                        UPDATE dbo.usuarios
                                        SET intentos_fallidos = @intentos,
                                            bloqueos_temporales = @bloqueos,
                                            id_estado_usuario = CASE WHEN @permanente = 1 THEN 3 ELSE id_estado_usuario END,
                                            bloqueado_hasta = CASE
                                                WHEN @permanente = 1 THEN NULL
                                                WHEN @limite = 1 THEN DATEADD(MINUTE, @minutos, GETDATE())
                                                ELSE NULL END
                                        WHERE id_usuario = @id;", cn, tx))
                                    {
                                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                                        cmd.Parameters.Add("@intentos", SqlDbType.Int).Value = intentos;
                                        cmd.Parameters.Add("@bloqueos", SqlDbType.Int).Value = bloqueos;
                                        cmd.Parameters.Add("@permanente", SqlDbType.Bit).Value = permanente;
                                        cmd.Parameters.Add("@limite", SqlDbType.Bit).Value = limite;
                                        cmd.Parameters.Add("@minutos", SqlDbType.Int).Value = MinutosBloqueo;
                                        cmd.ExecuteNonQuery();
                                    }

                                    resultado.CodigoError = permanente ? -5 : limite ? -3 : -1;
                                    etapa = "Registrar intento fallido";
                                    ModelHistorial.RegistrarActividadSeguridad(cn, tx, id,
                                        "Intento de acceso fallido",
                                        "Contraseña incorrecta para " + nombre + ". Intento " + intentos + " de " + MaxIntentos + ".",
                                        idUsuarioAfectado: id);

                                    if (limite)
                                    {
                                        etapa = permanente ? "Registrar bloqueo permanente" : "Registrar bloqueo temporal";
                                        if (permanente)
                                        {
                                            ModelHistorial.RegistrarActividadSeguridad(cn, tx, id,
                                                "Cuenta bloqueada permanentemente",
                                                "La cuenta " + nombre + " acumuló dos bloqueos por intentos fallidos.",
                                                true, "Bloqueo permanente",
                                                "La cuenta " + nombre + " requiere desbloqueo administrativo.", id);
                                        }
                                        else
                                        {
                                            ModelHistorial.RegistrarActividadSeguridad(cn, tx, id,
                                                "Cuenta bloqueada temporalmente",
                                                "Cuenta " + nombre + " bloqueada durante " + MinutosBloqueo + " minutos.",
                                                true, "Cuenta bloqueada",
                                                "La cuenta " + nombre + " alcanzó cinco intentos fallidos.", id);
                                        }
                                    }
                                }
                            }

                            if (resultado.CodigoError == -5 || resultado.CodigoError == -2 ||
                                (resultado.CodigoError == -3 && bloqueo.HasValue && bloqueo.Value > ahora))
                            {
                                etapa = "Registrar acceso rechazado";
                                ModelHistorial.RegistrarActividadSeguridad(cn, tx, id,
                                    "Acceso a cuenta bloqueada",
                                    "Acceso rechazado para la cuenta " + nombre + ".",
                                    idUsuarioAfectado: id);
                            }
                            etapa = "Confirmar transacción";
                            tx.Commit();
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine("FALLO EN TRANSACCION / " + etapa + ": " + ex);
                            try { tx.Rollback(); }
                            catch (Exception rollbackEx) { Debug.WriteLine("FALLO EN ROLLBACK: " + rollbackEx); }
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErrorDebug(etapa, ex);
                return new ResultadoLogin { CodigoError = -4 };
            }
            return resultado;
        }

        public static void RegistrarCierreSesion(int idUsuario, string nombreUsuario)
        {
            if (idUsuario <= 0) return;
            try
            {
                ModelHistorial.RegistrarActividadSeguridad(idUsuario, "Cierre de sesión",
                    "Cierre de sesión de " + nombreUsuario + ".", idUsuarioAfectado: idUsuario);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ERROR AL REGISTRAR CIERRE DE SESIÓN: " + ex);
            }
        }

        public static EstadoBloqueoLogin ConsultarBloqueo(string usuario)
        {
            var resultado = new EstadoBloqueoLogin { Codigo = -4 };
            if (string.IsNullOrWhiteSpace(usuario))
            {
                resultado.Codigo = -1;
                return resultado;
            }
            try
            {
                using (var cn = DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open) cn.Open();
                    const string sql = @"
                        SELECT u.id_estado_usuario, u.bloqueos_temporales,
                            CASE WHEN u.bloqueado_hasta > GETDATE()
                                THEN DATEDIFF(SECOND, GETDATE(), u.bloqueado_hasta) + 1
                                ELSE 0 END AS segundos,
                            CASE WHEN u.id_colaborador IS NULL OR c.id_estado_colaborador = 1
                                THEN 1 ELSE 0 END AS laboral_activo
                        FROM dbo.usuarios u
                        LEFT JOIN dbo.colaboradores c ON c.id_colaborador = u.id_colaborador
                        WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2
                            = @usuario COLLATE Latin1_General_100_BIN2;";
                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 100).Value = usuario.Trim();
                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                resultado.Codigo = -1;
                                return resultado;
                            }
                            int estado = Convert.ToInt32(r["id_estado_usuario"]);
                            int bloqueos = r["bloqueos_temporales"] == DBNull.Value ? 0 : Convert.ToInt32(r["bloqueos_temporales"]);
                            int segundos = Convert.ToInt32(r["segundos"]);
                            resultado.SegundosRestantes = Math.Max(0, segundos);
                            resultado.Codigo = estado == 3 || bloqueos >= MaxBloqueos ? -5
                                : estado != 1 || Convert.ToInt32(r["laboral_activo"]) != 1 ? -2
                                : segundos > 0 ? -3 : 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErrorDebug("ConsultarBloqueo", ex);
                resultado.Codigo = -4;
            }
            return resultado;
        }

        public static ResultadoLogin ObtenerPorId(int idUsuario)
        {
            var resultado = new ResultadoLogin();
            if (idUsuario <= 0) return resultado;
            try
            {
                using (var cn = DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open) cn.Open();
                    const string sql = @"
                        SELECT u.id_usuario, u.nombre_usuario, u.id_rol,
                            u.id_estado_usuario, u.debe_cambiar_clave,
                            u.bloqueos_temporales, u.bloqueado_hasta,
                            GETDATE() AS ahora,
                            CASE WHEN u.id_colaborador IS NULL OR c.id_estado_colaborador = 1
                                THEN 1 ELSE 0 END AS laboral_activo
                        FROM dbo.usuarios u
                        LEFT JOIN dbo.colaboradores c ON c.id_colaborador = u.id_colaborador
                        WHERE u.id_usuario = @id;";
                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;
                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read()) return resultado;
                            int estado = Convert.ToInt32(r["id_estado_usuario"]);
                            int bloqueos = r["bloqueos_temporales"] == DBNull.Value ? 0 : Convert.ToInt32(r["bloqueos_temporales"]);
                            DateTime ahora = Convert.ToDateTime(r["ahora"]);
                            DateTime? bloqueo = r["bloqueado_hasta"] == DBNull.Value
                                ? (DateTime?)null : Convert.ToDateTime(r["bloqueado_hasta"]);
                            resultado.CodigoError = estado == 3 || bloqueos >= MaxBloqueos ? -5
                                : estado != 1 || Convert.ToInt32(r["laboral_activo"]) != 1 ? -2
                                : bloqueo.HasValue && bloqueo.Value > ahora ? -3 : 0;
                            if (resultado.CodigoError != 0) return resultado;
                            resultado.Exito = true;
                            resultado.IdUsuario = Convert.ToInt32(r["id_usuario"]);
                            resultado.IdRol = Convert.ToInt32(r["id_rol"]);
                            resultado.NombreUsuario = Convert.ToString(r["nombre_usuario"]) ?? "";
                            resultado.DebeCambiarClave = Convert.ToBoolean(r["debe_cambiar_clave"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErrorDebug("ObtenerPorId", ex);
                return new ResultadoLogin { CodigoError = -4 };
            }
            return resultado;
        }
    }
}
