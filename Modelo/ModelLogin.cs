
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

        // ==========================================
        // CÓDIGOS DE RESPUESTA
        // ==========================================
        //  0 = Inicio de sesión correcto
        // -1 = Contraseña incorrecta
        // -2 = Cuenta inactiva
        // -3 = Bloqueo temporal
        // -4 = Error técnico
        // -5 = Bloqueo administrativo
        // -6 = Usuario no existe

        // ==========================================
        // VALIDAR CREDENCIALES
        // ==========================================

        public static ResultadoLogin ValidarCredenciales(
            string nombreUsuario,
            string contrasena)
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

            try
            {
                using (var cn = DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open)
                        cn.Open();

                    using (var tx = cn.BeginTransaction(
                        IsolationLevel.Serializable))
                    {
                        try
                        {
                            const string sql = @"
                                SELECT
                                    u.id_usuario,
                                    u.nombre_usuario,
                                    u.clave,
                                    u.id_rol,
                                    u.id_estado_usuario,
                                    u.debe_cambiar_clave,
                                    u.intentos_fallidos,
                                    u.bloqueado_hasta,
                                    GETDATE() AS ahora,
                                    CASE
                                        WHEN u.id_colaborador IS NULL
                                          OR c.id_estado_colaborador = 1
                                        THEN 1
                                        ELSE 0
                                    END AS laboral_activo
                                FROM dbo.usuarios u
                                    WITH (UPDLOCK, HOLDLOCK)
                                LEFT JOIN dbo.colaboradores c
                                    ON c.id_colaborador = u.id_colaborador
                                WHERE
                                    u.nombre_usuario COLLATE Latin1_General_100_BIN2
                                    = @usuario COLLATE Latin1_General_100_BIN2;";

                            int id = 0;
                            int rol = 0;
                            int estado = 0;
                            int intentos = 0;

                            bool cambiar = false;
                            bool laboral = false;

                            DateTime? bloqueo = null;
                            DateTime ahora = DateTime.MinValue;

                            string guardado = "";
                            string nombre = "";

                            bool usuarioEncontrado = false;

                            using (var cmd = new SqlCommand(sql, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@usuario",
                                    SqlDbType.VarChar,
                                    100
                                ).Value = nombreUsuario.Trim();

                                using (var r = cmd.ExecuteReader())
                                {
                                    usuarioEncontrado = r.Read();

                                    if (usuarioEncontrado)
                                    {
                                        id = Convert.ToInt32(
                                            r["id_usuario"]);

                                        rol = Convert.ToInt32(
                                            r["id_rol"]);

                                        estado = Convert.ToInt32(
                                            r["id_estado_usuario"]);

                                        cambiar = Convert.ToBoolean(
                                            r["debe_cambiar_clave"]);

                                        laboral = Convert.ToInt32(
                                            r["laboral_activo"]) == 1;

                                        intentos =
                                            r["intentos_fallidos"] == DBNull.Value
                                                ? 0
                                                : Convert.ToInt32(
                                                    r["intentos_fallidos"]);

                                        bloqueo =
                                            r["bloqueado_hasta"] == DBNull.Value
                                                ? (DateTime?)null
                                                : Convert.ToDateTime(
                                                    r["bloqueado_hasta"]);

                                        ahora = Convert.ToDateTime(
                                            r["ahora"]);

                                        guardado =
                                            Convert.ToString(
                                                r["clave"]) ?? "";

                                        nombre =
                                            Convert.ToString(
                                                r["nombre_usuario"]) ?? "";
                                    }
                                }
                            }

                            // ==================================
                            // USUARIO NO ENCONTRADO
                            // ==================================

                            if (!usuarioEncontrado)
                            {
                                resultado.CodigoError = -6;

                                // El DataReader ya está cerrado.
                                tx.Commit();

                                return resultado;
                            }

                            // ==================================
                            // VALIDAR ESTADO DE LA CUENTA
                            // ==================================

                            if (estado == 3)
                            {
                                resultado.CodigoError = -5;
                            }
                            else if (!laboral || estado != 1)
                            {
                                resultado.CodigoError = -2;
                            }
                            else if (bloqueo.HasValue &&
                                     bloqueo.Value > ahora)
                            {
                                resultado.CodigoError = -3;
                            }
                            else
                            {
                                // ==================================
                                // VERIFICAR CONTRASEÑA
                                // ==================================

                                bool legado;

                                bool valido =
                                    SeguridadContrasenas.Verificar(
                                        contrasena,
                                        guardado,
                                        out legado);

                                if (valido)
                                {
                                    // Migración del hash antiguo a PBKDF2.
                                    string nuevoHash =
                                        legado &&
                                        SeguridadContrasenas.EsSegura(
                                            contrasena)
                                            ? SeguridadContrasenas.CrearHash(
                                                contrasena)
                                            : guardado;

                                    const string sqlActualizar = @"
                                        UPDATE dbo.usuarios
                                        SET
                                            clave = @clave,
                                            intentos_fallidos = 0,
                                            bloqueado_hasta = NULL,
                                            ultimo_acceso = GETDATE()
                                        WHERE id_usuario = @id;";

                                    using (var cmd = new SqlCommand(
                                        sqlActualizar, cn, tx))
                                    {
                                        cmd.Parameters.Add(
                                            "@clave",
                                            SqlDbType.VarChar,
                                            -1
                                        ).Value = nuevoHash;

                                        cmd.Parameters.Add(
                                            "@id",
                                            SqlDbType.Int
                                        ).Value = id;

                                        cmd.ExecuteNonQuery();
                                    }

                                    resultado.Exito = true;
                                    resultado.CodigoError = 0;
                                    resultado.IdUsuario = id;
                                    resultado.IdRol = rol;
                                    resultado.DebeCambiarClave = cambiar;
                                    resultado.NombreUsuario = nombre;

                                    // Registrar inicio de sesión.
                                    ModelHistorial
                                        .RegistrarActividadSeguridad(
                                            cn,
                                            tx,
                                            id,
                                            "Inicio de sesión",
                                            "Inicio de sesión correcto de " +
                                                nombre + ".",
                                            idUsuarioAfectado: id);
                                }
                                else
                                {
                                    // ==================================
                                    // CONTABILIZAR INTENTOS FALLIDOS
                                    // ==================================

                                    intentos = bloqueo.HasValue
                                        ? 1
                                        : intentos + 1;

                                    const string sqlIntentos = @"
                                        UPDATE dbo.usuarios
                                        SET
                                            intentos_fallidos = @intentos,
                                            bloqueado_hasta =
                                                CASE
                                                    WHEN @intentos >= 5
                                                    THEN DATEADD(
                                                        MINUTE,
                                                        15,
                                                        GETDATE())
                                                    ELSE NULL
                                                END
                                        WHERE id_usuario = @id;";

                                    using (var cmd = new SqlCommand(
                                        sqlIntentos, cn, tx))
                                    {
                                        cmd.Parameters.Add(
                                            "@id",
                                            SqlDbType.Int
                                        ).Value = id;

                                        cmd.Parameters.Add(
                                            "@intentos",
                                            SqlDbType.Int
                                        ).Value = intentos;

                                        cmd.ExecuteNonQuery();
                                    }

                                    resultado.CodigoError =
                                        intentos >= 5 ? -3 : -1;

                                    // Registrar intento incorrecto.
                                    ModelHistorial
                                        .RegistrarActividadSeguridad(
                                            cn,
                                            tx,
                                            id,
                                            "Intento de acceso fallido",
                                            "Contraseña incorrecta para " +
                                                nombre +
                                                ". Intento " +
                                                intentos +
                                                " de 5.",
                                            idUsuarioAfectado: id);

                                    // Notificar bloqueo al administrador.
                                    if (intentos >= 5)
                                    {
                                        ModelHistorial
                                            .RegistrarActividadSeguridad(
                                                cn,
                                                tx,
                                                id,
                                                "Cuenta bloqueada temporalmente",
                                                "Cuenta " + nombre +
                                                    " bloqueada durante 15 minutos.",
                                                true,
                                                "Cuenta bloqueada",
                                                "La cuenta " + nombre +
                                                    " alcanzó cinco intentos fallidos.",
                                                id);
                                    }
                                }
                            }

                            // ==================================
                            // REGISTRAR ACCESO RECHAZADO
                            // ==================================

                            if (resultado.CodigoError == -5 ||
                                resultado.CodigoError == -2 ||
                                (resultado.CodigoError == -3 &&
                                 bloqueo.HasValue &&
                                 bloqueo.Value > ahora))
                            {
                                ModelHistorial
                                    .RegistrarActividadSeguridad(
                                        cn,
                                        tx,
                                        id,
                                        "Acceso a cuenta bloqueada",
                                        "Acceso rechazado para la cuenta " +
                                            nombre + ".",
                                        idUsuarioAfectado: id);
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "====================================");

                Debug.WriteLine(
                    "ERROR EN MODELLOGIN:");

                Debug.WriteLine(ex.ToString());

                Debug.WriteLine(
                    "====================================");

                return new ResultadoLogin
                {
                    CodigoError = -4
                };
            }

            return resultado;
        }

        // ==========================================
        // REGISTRAR CIERRE DE SESIÓN
        // ==========================================

        public static void RegistrarCierreSesion(
            int idUsuario,
            string nombreUsuario)
        {
            if (idUsuario <= 0)
                return;

            try
            {
                ModelHistorial.RegistrarActividadSeguridad(
                    idUsuario,
                    "Cierre de sesión",
                    "Cierre de sesión de " + nombreUsuario + ".",
                    idUsuarioAfectado: idUsuario);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "ERROR AL REGISTRAR CIERRE DE SESIÓN:");

                Debug.WriteLine(ex.ToString());
            }
        }

        // ==========================================
        // CONSULTAR BLOQUEO
        // ==========================================

        public static EstadoBloqueoLogin ConsultarBloqueo(
            string usuario)
        {
            var estado = new EstadoBloqueoLogin
            {
                Codigo = -4
            };

            if (string.IsNullOrWhiteSpace(usuario))
            {
                estado.Codigo = -1;
                return estado;
            }

            try
            {
                using (var cn = DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open)
                        cn.Open();

                    const string sql = @"
                        SELECT
                            u.id_estado_usuario,
                            CASE
                                WHEN u.bloqueado_hasta > GETDATE()
                                THEN DATEDIFF(
                                    SECOND,
                                    GETDATE(),
                                    u.bloqueado_hasta) + 1
                                ELSE 0
                            END AS segundos,
                            CASE
                                WHEN u.id_colaborador IS NULL
                                  OR c.id_estado_colaborador = 1
                                THEN 1
                                ELSE 0
                            END AS laboral_activo
                        FROM dbo.usuarios u
                        LEFT JOIN dbo.colaboradores c
                            ON c.id_colaborador = u.id_colaborador
                        WHERE
                            u.nombre_usuario COLLATE Latin1_General_100_BIN2
                            = @usuario COLLATE Latin1_General_100_BIN2;";

                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add(
                            "@usuario",
                            SqlDbType.VarChar,
                            100
                        ).Value = usuario.Trim();

                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                estado.Codigo = -1;
                                return estado;
                            }

                            int e = Convert.ToInt32(
                                r["id_estado_usuario"]);

                            int s = Convert.ToInt32(
                                r["segundos"]);

                            estado.SegundosRestantes = Math.Max(0, s);

                            estado.Codigo =
                                e == 3
                                    ? -5
                                    : e != 1 ||
                                      Convert.ToInt32(
                                          r["laboral_activo"]) != 1
                                        ? -2
                                        : s > 0
                                            ? -3
                                            : 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "ERROR EN CONSULTARBLOQUEO:");

                Debug.WriteLine(ex.ToString());

                estado.Codigo = -4;
            }

            return estado;
        }

        // ==========================================
        // OBTENER USUARIO POR ID
        // ==========================================

        public static ResultadoLogin ObtenerPorId(
            int idUsuario)
        {
            var resultado = new ResultadoLogin();

            if (idUsuario <= 0)
                return resultado;

            try
            {
                using (var cn = DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open)
                        cn.Open();

                    const string sql = @"
                        SELECT
                            u.id_usuario,
                            u.nombre_usuario,
                            u.id_rol,
                            u.id_estado_usuario,
                            u.debe_cambiar_clave,
                            u.bloqueado_hasta,
                            GETDATE() AS ahora,
                            CASE
                                WHEN u.id_colaborador IS NULL
                                  OR c.id_estado_colaborador = 1
                                THEN 1
                                ELSE 0
                            END AS laboral_activo
                        FROM dbo.usuarios u
                        LEFT JOIN dbo.colaboradores c
                            ON c.id_colaborador = u.id_colaborador
                        WHERE u.id_usuario = @id;";

                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add(
                            "@id",
                            SqlDbType.Int
                        ).Value = idUsuario;

                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                                return resultado;

                            int e = Convert.ToInt32(
                                r["id_estado_usuario"]);

                            DateTime ahora = Convert.ToDateTime(
                                r["ahora"]);

                            DateTime? bloqueo =
                                r["bloqueado_hasta"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        r["bloqueado_hasta"]);

                            resultado.CodigoError =
                                e == 3
                                    ? -5
                                    : e != 1 ||
                                      Convert.ToInt32(
                                          r["laboral_activo"]) != 1
                                        ? -2
                                        : bloqueo.HasValue &&
                                          bloqueo.Value > ahora
                                            ? -3
                                            : 0;

                            if (resultado.CodigoError != 0)
                                return resultado;

                            resultado.Exito = true;

                            resultado.IdUsuario =
                                Convert.ToInt32(
                                    r["id_usuario"]);

                            resultado.IdRol =
                                Convert.ToInt32(
                                    r["id_rol"]);

                            resultado.NombreUsuario =
                                Convert.ToString(
                                    r["nombre_usuario"]) ?? "";

                            resultado.DebeCambiarClave =
                                Convert.ToBoolean(
                                    r["debe_cambiar_clave"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "ERROR EN OBTENERPORID:");

                Debug.WriteLine(ex.ToString());

                return new ResultadoLogin
                {
                    CodigoError = -4
                };
            }

            return resultado;
        }
    }
}
