
using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public static class ModelRecuperarContrasena
    {
        // ==========================================
        // CONSTANTES
        // ==========================================

        private const int MaxIntentosPin = 3;
        private const int MinutosVigencia = 10;
        private const int SegundosEntreSolicitudes = 60;

        // ==========================================
        // VERIFICAR ESTADO DE RECUPERACIÓN
        // ==========================================

        //  0 = Disponible.
        // -1 = Usuario inexistente.
        // -2 = Cuenta o colaborador inactivo.
        // -3 = Bloqueo temporal.
        // -4 = Error de conexión.
        // -5 = Bloqueo administrativo.
        public static int EstadoRecuperacion(
            string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return -1;

            try
            {
                using (SqlConnection cn =
                    DbConnectionHelper.GetConexion())
                {
                    const string sql = @"
                        SELECT
                            u.id_estado_usuario,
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
                        WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2 = @usuario COLLATE Latin1_General_100_BIN2;";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add(
                            "@usuario",
                            SqlDbType.VarChar, 40
                        ).Value = nombreUsuario.Trim();

                        using (SqlDataReader r =
                            cmd.ExecuteReader())
                        {
                            if (!r.Read())
                                return -1;

                            int estado = Convert.ToInt32(
                                r["id_estado_usuario"]);

                            bool laboralActivo =
                                Convert.ToInt32(
                                    r["laboral_activo"]) == 1;

                            if (estado == 3)
                                return -5;

                            if (estado != 1 || !laboralActivo)
                                return -2;

                            if (r["bloqueado_hasta"] !=
                                DBNull.Value)
                            {
                                DateTime hasta =
                                    Convert.ToDateTime(
                                        r["bloqueado_hasta"]);

                                DateTime ahora =
                                    Convert.ToDateTime(
                                        r["ahora"]);

                                if (hasta > ahora)
                                    return -3;
                            }

                            return 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Error al verificar recuperación: " +
                    ex.Message);

                return -4;
            }
        }

        // ==========================================
        // GENERAR PIN - COMPATIBILIDAD
        // ==========================================

        public static string GenerarYGuardarPin(
            string nombreUsuario)
        {
            return Task.Run(() =>
                GenerarYGuardarPinAsync(nombreUsuario)
            ).GetAwaiter().GetResult();
        }

        // ==========================================
        // GENERAR Y ENVIAR PIN ASÍNCRONO
        // ==========================================

        public static async Task<string>
            GenerarYGuardarPinAsync(string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return null;

            return await Task.Run(async () =>
            {
                return await GenerarYEnviarInternoAsync(
                    nombreUsuario.Trim()
                ).ConfigureAwait(false);
            }).ConfigureAwait(false);
        }

        private static async Task<string>
            GenerarYEnviarInternoAsync(string usuario)
        {
            if (EstadoRecuperacion(usuario) != 0)
                return null;

            string correoDestino;
            int idUsuario;
            int idPin;
            string pin = GenerarPin();

            try
            {
                using (SqlConnection cn =
                    DbConnectionHelper.GetConexion())
                {
                    const string sqlUsuario = @"
                        SELECT
                            u.id_usuario,
                            u.correo
                        FROM dbo.usuarios u
                        LEFT JOIN dbo.colaboradores c
                            ON c.id_colaborador = u.id_colaborador
                        WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2 = @usuario COLLATE Latin1_General_100_BIN2
                          AND u.id_estado_usuario = 1
                          AND (
                              u.bloqueado_hasta IS NULL
                              OR u.bloqueado_hasta <= GETDATE()
                          )
                          AND (
                              u.id_colaborador IS NULL
                              OR c.id_estado_colaborador = 1
                          );";

                    using (SqlCommand cmd =
                        new SqlCommand(sqlUsuario, cn))
                    {
                        cmd.Parameters.Add(
                            "@usuario",
                            SqlDbType.VarChar, 40
                        ).Value = usuario;

                        using (SqlDataReader r =
                            cmd.ExecuteReader())
                        {
                            if (!r.Read())
                                return null;

                            idUsuario = Convert.ToInt32(
                                r["id_usuario"]);

                            correoDestino =
                                Convert.ToString(r["correo"]);
                        }
                    }

                    if (string.IsNullOrWhiteSpace(
                        correoDestino))
                    {
                        return null;
                    }

                    if (cn.State != ConnectionState.Open) cn.Open();

                    using (SqlTransaction tx =
                     cn.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        try
                        {
                            // Bloquear el usuario para evitar
                            // solicitudes simultáneas.
                            const string sqlBloquear = @"
                                SELECT u.id_usuario
                                FROM dbo.usuarios u
                                    WITH (UPDLOCK, HOLDLOCK)
                                LEFT JOIN dbo.colaboradores c
                                    ON c.id_colaborador =
                                        u.id_colaborador
                                WHERE u.id_usuario = @id
                                  AND u.id_estado_usuario = 1
                                  AND (
                                      u.bloqueado_hasta IS NULL
                                      OR u.bloqueado_hasta <= GETDATE()
                                  )
                                  AND (
                                      u.id_colaborador IS NULL
                                      OR c.id_estado_colaborador = 1
                                  );";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlBloquear, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@id", SqlDbType.Int
                                ).Value = idUsuario;

                                if (cmd.ExecuteScalar() == null)
                                {
                                    tx.Rollback();
                                    return null;
                                }
                            }

                            // Controlar 60 segundos entre
                            // solicitudes del mismo usuario.
                            if (!PuedeSolicitarNuevoPin(
                                cn, tx, idUsuario))
                            {
                                tx.Commit();
                                return null;
                            }

                            // Invalidar PIN anteriores.
                            const string sqlInvalidar = @"
                                UPDATE dbo.pines_recuperacion
                                SET usado = 1
                                WHERE id_usuario = @id
                                  AND usado = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlInvalidar, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@id", SqlDbType.Int
                                ).Value = idUsuario;

                                cmd.ExecuteNonQuery();
                            }

                            // Registrar nuevo PIN.
                            const string sqlInsertar = @"
                                INSERT INTO dbo.pines_recuperacion
                                (
                                    pin,
                                    fecha_creacion,
                                    fecha_vencimiento,
                                    intentos,
                                    usado,
                                    pin_validado,
                                    id_usuario
                                )
                                OUTPUT INSERTED.id_pin
                                VALUES
                                (
                                    @pin,
                                    GETDATE(),
                                    DATEADD(
                                        MINUTE,
                                        @minutos,
                                        GETDATE()
                                    ),
                                    0,
                                    0,
                                    0,
                                    @id
                                );";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlInsertar, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@pin",
                                    SqlDbType.VarChar, 2000
                                ).Value = Hash(pin);

                                cmd.Parameters.Add(
                                    "@minutos",
                                    SqlDbType.Int
                                ).Value = MinutosVigencia;

                                cmd.Parameters.Add(
                                    "@id",
                                    SqlDbType.Int
                                ).Value = idUsuario;

                                idPin = Convert.ToInt32(
                                    cmd.ExecuteScalar());
                            }

                            ModelHistorial.RegistrarActividadSeguridad(cn, tx, idUsuario,
                                "Solicitud de recuperación",
                                "Solicitud de recuperación para " + usuario + ".",
                                idUsuarioAfectado: idUsuario);
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }

                    // Enviar después del commit.
                    bool enviado =
                        await EnviarCorreoConPinAsync(
                            cn,
                            correoDestino,
                            pin
                        ).ConfigureAwait(false);

                    if (!enviado)
                    {
                        // Invalidar el PIN si falla SMTP.
                        using (SqlCommand cmd =
                            new SqlCommand(@"
                                UPDATE dbo.pines_recuperacion
                                SET usado = 1
                                WHERE id_pin = @idPin
                                  AND usado = 0;", cn))
                        {
                            cmd.Parameters.Add(
                                "@idPin", SqlDbType.Int
                            ).Value = idPin;

                            cmd.ExecuteNonQuery();
                        }

                        return null;
                    }

                    // Confirmación del envío SMTP, sin guardar el PIN en el historial.
                    try
                    {
                        ModelHistorial.RegistrarActividadSeguridad(idUsuario, "PIN enviado",
                            "PIN de recuperación enviado a la cuenta " + usuario + ".",
                            idUsuarioAfectado: idUsuario);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Error al auditar el envío: " + ex.Message);
                    }
                    return correoDestino;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Error al generar o enviar PIN: " +
                    ex.Message);

                return null;
            }
        }

        // ==========================================
        // INTERVALO MÍNIMO ENTRE SOLICITUDES
        // ==========================================

        private static bool PuedeSolicitarNuevoPin(
            SqlConnection cn,
            SqlTransaction tx,
            int idUsuario)
        {
            const string sql = @"
                SELECT CASE
                    WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.pines_recuperacion
                        WHERE id_usuario = @idUsuario
                          AND fecha_creacion >
                              DATEADD(
                                  SECOND,
                                  -@segundos,
                                  GETDATE()
                              )
                    )
                    THEN 0
                    ELSE 1
                END;";

            using (SqlCommand cmd =
                new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.Add(
                    "@idUsuario",
                    SqlDbType.Int
                ).Value = idUsuario;

                cmd.Parameters.Add(
                    "@segundos",
                    SqlDbType.Int
                ).Value = SegundosEntreSolicitudes;

                return Convert.ToInt32(
                    cmd.ExecuteScalar()) == 1;
            }
        }

        // ==========================================
        // VALIDAR PIN CON CÓDIGOS DE RESULTADO
        // ==========================================

        //  0 = PIN correcto.
        // -1 = PIN incorrecto.
        // -2 = Intentos agotados.
        // -3 = PIN vencido, usado o inexistente.
        // -4 = Error de conexión.
        // -5 = Cuenta no disponible.
        public static int ValidarPin(
            string nombreUsuario,
            string pinIngresado)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return -5;

            if (string.IsNullOrWhiteSpace(pinIngresado) ||
                pinIngresado.Length != 6)
                return -1;

            foreach (char c in pinIngresado)
            {
                if (c < '0' || c > '9')
                    return -1;
            }

            try
            {
                using (SqlConnection cn =
                    DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open) cn.Open();
                    using (SqlTransaction tx =
                         cn.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        try
                        {
                            const string sqlUsuario = @"
                            SELECT u.id_usuario
                            FROM dbo.usuarios u
                                WITH (UPDLOCK, HOLDLOCK)
                            LEFT JOIN dbo.colaboradores c
                                ON c.id_colaborador = u.id_colaborador
                            WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2 = @usuario COLLATE Latin1_General_100_BIN2
                              AND u.id_estado_usuario = 1
                              AND (
                                  u.bloqueado_hasta IS NULL
                                  OR u.bloqueado_hasta <= GETDATE()
                              )
                              AND (
                                  u.id_colaborador IS NULL
                                  OR c.id_estado_colaborador = 1
                              );";

                            int idUsuario;

                            using (SqlCommand cmd =
                                new SqlCommand(sqlUsuario, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@usuario",
                                    SqlDbType.VarChar, 40
                                ).Value = nombreUsuario.Trim();

                                object valor = cmd.ExecuteScalar();

                                if (valor == null)
                                {
                                    tx.Commit();
                                    return -5;
                                }

                                idUsuario = Convert.ToInt32(valor);
                            }

                            const string sqlPin = @"
                            SELECT TOP 1
                                id_pin,
                                pin,
                                intentos,
                                usado,
                                pin_validado,
                                fecha_vencimiento,
                                GETDATE() AS ahora
                            FROM dbo.pines_recuperacion
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_usuario = @idUsuario
                            ORDER BY id_pin DESC;";

                            int idPin;
                            int intentos;
                            bool usado;
                            bool validado;
                            DateTime vencimiento;
                            DateTime ahora;
                            string hashGuardado;

                            using (SqlCommand cmd =
                                new SqlCommand(sqlPin, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@idUsuario",
                                    SqlDbType.Int
                                ).Value = idUsuario;

                                using (SqlDataReader r =
                                    cmd.ExecuteReader())
                                {
                                    if (!r.Read())
                                    {
                                        tx.Commit();
                                        return -3;
                                    }

                                    idPin = Convert.ToInt32(
                                        r["id_pin"]);

                                    hashGuardado =
                                        Convert.ToString(r["pin"]);

                                    intentos = Convert.ToInt32(
                                        r["intentos"]);

                                    usado = Convert.ToBoolean(
                                        r["usado"]);

                                    validado = Convert.ToBoolean(
                                        r["pin_validado"]);

                                    vencimiento =
                                        Convert.ToDateTime(
                                            r["fecha_vencimiento"]);

                                    ahora = Convert.ToDateTime(
                                        r["ahora"]);
                                }
                            }

                            if (intentos >= MaxIntentosPin)
                            {
                                tx.Commit();
                                return -2;
                            }

                            if (usado || validado || vencimiento <= ahora)
                            {
                                if (!usado && !validado && vencimiento <= ahora)
                                {
                                    using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.pines_recuperacion
                                    SET usado = 1 WHERE id_pin = @Id AND usado = 0 AND pin_validado = 0;", cn, tx))
                                    {
                                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idPin;
                                        if (cmd.ExecuteNonQuery() == 1)
                                            ModelHistorial.RegistrarActividadSeguridad(cn, tx, idUsuario,
                                                "PIN vencido", "PIN de recuperación vencido para " + nombreUsuario + ".",
                                                idUsuarioAfectado: idUsuario);
                                    }
                                }
                                tx.Commit();
                                return -3;
                            }

                            bool correcto = CompararHashes(
                                hashGuardado,
                                Hash(pinIngresado)
                            );

                            if (correcto)
                            {
                                const string sqlCorrecto = @"
                                UPDATE dbo.pines_recuperacion
                                SET pin_validado = 1
                                WHERE id_pin = @idPin
                                  AND usado = 0
                                  AND pin_validado = 0;";

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        sqlCorrecto, cn, tx))
                                {
                                    cmd.Parameters.Add(
                                        "@idPin", SqlDbType.Int
                                    ).Value = idPin;

                                    if (cmd.ExecuteNonQuery() != 1)
                                    {
                                        tx.Rollback();
                                        return -4;
                                    }
                                }

                                ModelHistorial.RegistrarActividadSeguridad(cn, tx, idUsuario,
                                    "PIN verificado", "PIN verificado para " + nombreUsuario + ".",
                                    idUsuarioAfectado: idUsuario);
                                tx.Commit();
                                return 0;
                            }

                            intentos++;

                            const string sqlIncorrecto = @"
                            UPDATE dbo.pines_recuperacion
                            SET intentos = @intentos
                            WHERE id_pin = @idPin
                              AND usado = 0
                              AND pin_validado = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlIncorrecto, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@intentos",
                                    SqlDbType.Int
                                ).Value = intentos;

                                cmd.Parameters.Add(
                                    "@idPin",
                                    SqlDbType.Int
                                ).Value = idPin;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    tx.Rollback();
                                    return -4;
                                }
                            }

                            ModelHistorial.RegistrarActividadSeguridad(cn, tx, idUsuario,
                                "PIN incorrecto", "PIN incorrecto para " + nombreUsuario +
                                ". Intento " + intentos + " de " + MaxIntentosPin + ".",
                                idUsuarioAfectado: idUsuario);
                            if (intentos == MaxIntentosPin)
                                ModelHistorial.RegistrarActividadSeguridad(cn, tx, idUsuario,
                                    "Intentos de PIN agotados",
                                    "Se agotaron los tres intentos de PIN para " + nombreUsuario + ".",
                                    true, "PIN bloqueado", "La cuenta " + nombreUsuario +
                                    " agotó los intentos de recuperación.", idUsuario);
                            tx.Commit();

                            return intentos >= MaxIntentosPin
                                ? -2
                                : -1;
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
                    "Error al validar PIN: " +
                    ex.Message);

                return -4;
            }
        }

        // ==========================================
        // CONSULTAR ESTADO DEL ÚLTIMO PIN
        // ==========================================

        public static int ConsultarEstadoPin(
            string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return -5;

            try
            {
                int estadoCuenta =
                    EstadoRecuperacion(nombreUsuario);

                if (estadoCuenta == -4)
                    return -4;

                if (estadoCuenta != 0)
                    return -5;

                using (SqlConnection cn =
                    DbConnectionHelper.GetConexion())
                {
                    const string sql = @"
                        SELECT TOP 1
                            p.intentos,
                            p.usado,
                            p.pin_validado,
                            p.fecha_vencimiento,
                            GETDATE() AS ahora
                        FROM dbo.pines_recuperacion p
                        INNER JOIN dbo.usuarios u
                            ON u.id_usuario = p.id_usuario
                        WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2 = @usuario COLLATE Latin1_General_100_BIN2
                        ORDER BY p.id_pin DESC;";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add(
                            "@usuario",
                            SqlDbType.VarChar, 40
                        ).Value = nombreUsuario.Trim();

                        using (SqlDataReader r =
                            cmd.ExecuteReader())
                        {
                            if (!r.Read())
                                return -3;

                            int intentos = Convert.ToInt32(
                                r["intentos"]);

                            bool usado = Convert.ToBoolean(
                                r["usado"]);

                            bool validado = Convert.ToBoolean(
                                r["pin_validado"]);

                            DateTime vencimiento =
                                Convert.ToDateTime(
                                    r["fecha_vencimiento"]);

                            DateTime ahora =
                                Convert.ToDateTime(r["ahora"]);

                            if (intentos >= MaxIntentosPin)
                                return -2;

                            if (usado || validado ||
                                vencimiento <= ahora)
                                return -3;

                            return 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Error al consultar PIN: " +
                    ex.Message);

                return -4;
            }
        }

        // Reglas de contraseña integradas en el modelo existente.
        public static bool ContieneNombreUsuario(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(clave))
                return false;

            string u = NormalizarParaContrasena(usuario);
            string c = NormalizarParaContrasena(clave);
            return u.Length > 0 && c.Contains(u);
        }

        private static string NormalizarParaContrasena(string valor)
        {
            var sb = new StringBuilder();
            foreach (char caracter in valor)
                if (char.IsLetterOrDigit(caracter))
                    sb.Append(char.ToLowerInvariant(caracter));
            return sb.ToString();
        }

        // ==========================================
        // ACTUALIZAR CONTRASEÑA
        // ==========================================

        // Mantiene compatibilidad con los controladores existentes.
        public static bool ActualizarContrasena(string nombreUsuario, string nuevaContrasena)
            => ActualizarContrasenaConResultado(nombreUsuario, nuevaContrasena) == 0;

        // 0 = correcto; -1 = error técnico; -2 = PIN/cuenta no disponible;
        // -3 = contiene el nombre de usuario; -4 = contraseña anterior;
        // -5 = contraseña insegura.
        public static int ActualizarContrasenaConResultado(
            string nombreUsuario,
            string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario)) return -2;
            if (!SeguridadContrasenas.EsSegura(nuevaContrasena)) return -5;

            nombreUsuario = nombreUsuario.Trim();
            if (ContieneNombreUsuario(nombreUsuario, nuevaContrasena))
                return -3;

            try
            {
                using (SqlConnection cn =
                    DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open) cn.Open();
                    using (SqlTransaction tx =
                         cn.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        try
                        {
                            const string sqlPin = @"
                            SELECT TOP 1 p.id_pin
                            FROM dbo.usuarios u
                                WITH (UPDLOCK, HOLDLOCK)
                            INNER JOIN dbo.pines_recuperacion p
                                WITH (UPDLOCK, HOLDLOCK)
                                ON p.id_usuario = u.id_usuario
                            LEFT JOIN dbo.colaboradores c
                                ON c.id_colaborador =
                                    u.id_colaborador
                            WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2 = @usuario COLLATE Latin1_General_100_BIN2
                              AND u.id_estado_usuario = 1
                              AND (
                                  u.bloqueado_hasta IS NULL
                                  OR u.bloqueado_hasta <= GETDATE()
                              )
                              AND (
                                  u.id_colaborador IS NULL
                                  OR c.id_estado_colaborador = 1
                              )
                              AND p.pin_validado = 1
                              AND p.usado = 0
                              AND p.intentos < @maxIntentos
                              AND p.fecha_vencimiento > GETDATE()
                              AND p.id_pin =
                              (
                                  SELECT TOP 1 p2.id_pin
                                  FROM dbo.pines_recuperacion p2
                                  WHERE p2.id_usuario = u.id_usuario
                                  ORDER BY p2.id_pin DESC
                              );";

                            int idPin;

                            using (SqlCommand cmd =
                                new SqlCommand(sqlPin, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@usuario",
                                    SqlDbType.VarChar, 40
                                ).Value = nombreUsuario.Trim();

                                cmd.Parameters.Add(
                                    "@maxIntentos",
                                    SqlDbType.Int
                                ).Value = MaxIntentosPin;

                                object valor = cmd.ExecuteScalar();

                                if (valor == null ||
                                    valor == DBNull.Value)
                                {
                                    tx.Rollback();
                                    return -2;
                                }

                                idPin = Convert.ToInt32(valor);
                            }

                            // Comparar con la contraseña actual antes de modificar
                            // la cuenta o consumir el PIN verificado.
                            string hashActual;
                            using (SqlCommand cmd = new SqlCommand(@"
                                SELECT u.clave
                                FROM dbo.usuarios u WITH (UPDLOCK, HOLDLOCK)
                                WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2
                                    = @usuario COLLATE Latin1_General_100_BIN2;", cn, tx))
                            {
                                cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 40).Value = nombreUsuario;
                                object valorHash = cmd.ExecuteScalar();
                                if (valorHash == null || valorHash == DBNull.Value)
                                    return -2;
                                hashActual = Convert.ToString(valorHash) ?? "";
                            }

                            bool hashLegado;
                            if (SeguridadContrasenas.Verificar(nuevaContrasena, hashActual, out hashLegado))
                                return -4;

                            string hashContrasena =
                                SeguridadContrasenas.CrearHash(
                                    nuevaContrasena);

                            const string sqlActualizar = @"
                            UPDATE dbo.usuarios
                            SET
                                clave = @clave,
                                debe_cambiar_clave = 0,
                                intentos_fallidos = 0,
                                bloqueado_hasta = NULL
                            WHERE nombre_usuario COLLATE Latin1_General_100_BIN2 = @usuario COLLATE Latin1_General_100_BIN2
                              AND id_estado_usuario = 1
                              AND (
                                  bloqueado_hasta IS NULL
                                  OR bloqueado_hasta <= GETDATE()
                              )
                              AND (
                                  id_colaborador IS NULL
                                  OR EXISTS
                                  (
                                      SELECT 1
                                      FROM dbo.colaboradores c
                                      WHERE c.id_colaborador =
                                          usuarios.id_colaborador
                                        AND c.id_estado_colaborador = 1
                                  )
                              );";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlActualizar, cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@clave",
                                    SqlDbType.VarChar, 2000
                                ).Value = hashContrasena;

                                cmd.Parameters.Add(
                                    "@usuario",
                                    SqlDbType.VarChar, 40
                                ).Value = nombreUsuario.Trim();

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    tx.Rollback();
                                    return -2;
                                }
                            }

                            using (SqlCommand cmd =
                                new SqlCommand(@"
                                UPDATE dbo.pines_recuperacion
                                SET usado = 1
                                WHERE id_pin = @idPin
                                  AND usado = 0;", cn, tx))
                            {
                                cmd.Parameters.Add(
                                    "@idPin",
                                    SqlDbType.Int
                                ).Value = idPin;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    tx.Rollback();
                                    return -2;
                                }
                            }

                            int usuarioAuditoria;
                            using (SqlCommand cmd = new SqlCommand(@"SELECT id_usuario FROM dbo.usuarios
                            WHERE nombre_usuario COLLATE Latin1_General_100_BIN2 = @Usuario COLLATE Latin1_General_100_BIN2;", cn, tx))
                            {
                                cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 40).Value = nombreUsuario.Trim();
                                usuarioAuditoria = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            ModelHistorial.RegistrarActividadSeguridad(cn, tx, usuarioAuditoria,
                                "Contraseña restablecida",
                                "Contraseña restablecida mediante PIN para " + nombreUsuario + ".",
                                true, "Contraseña restablecida",
                                "La cuenta " + nombreUsuario + " restableció su contraseña.", usuarioAuditoria);
                            tx.Commit();
                            return 0;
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
                    "Error al actualizar contraseña: " +
                    ex.Message);

                return -1;
            }
        }

        // ==========================================
        // GENERAR PIN CRIPTOGRÁFICO
        // ==========================================

        private static string GenerarPin()
        {
            byte[] bytes = new byte[4];
            uint numero;

            const uint limite = 4294800000U;

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                do
                {
                    rng.GetBytes(bytes);
                    numero = BitConverter.ToUInt32(
                        bytes, 0);

                } while (numero >= limite);
            }

            return (
                100000 + (numero % 900000)
            ).ToString();
        }

        // ==========================================
        // HASH DEL PIN
        // ==========================================

        private static string Hash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(
                    Encoding.UTF8.GetBytes(texto));

                StringBuilder resultado =
                    new StringBuilder();

                foreach (byte b in bytes)
                {
                    resultado.Append(
                        b.ToString("x2"));
                }

                return resultado.ToString();
            }
        }

        // ==========================================
        // COMPARACIÓN DE HASHES
        // ==========================================

        private static bool CompararHashes(
            string hash1,
            string hash2)
        {
            if (string.IsNullOrWhiteSpace(hash1) ||
                string.IsNullOrWhiteSpace(hash2))
            {
                return false;
            }

            byte[] a = Encoding.UTF8.GetBytes(hash1);
            byte[] b = Encoding.UTF8.GetBytes(hash2);

            if (a.Length != b.Length)
                return false;

            int diferencia = 0;

            for (int i = 0; i < a.Length; i++)
            {
                diferencia |= a[i] ^ b[i];
            }

            return diferencia == 0;
        }

        // ==========================================
        // OBTENER CONFIGURACIÓN SMTP
        // ==========================================

        private static string ObtenerConfiguracion(
            SqlConnection cn,
            string clave)
        {
            const string sql = @"
                SELECT valor
                FROM dbo.configuraciones
                WHERE clave = @clave;";

            using (SqlCommand cmd =
                new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add(
                    "@clave", SqlDbType.VarChar, 40
                ).Value = clave;

                object valor = cmd.ExecuteScalar();

                return valor == null ||
                       valor == DBNull.Value
                    ? ""
                    : Convert.ToString(valor);
            }
        }

        // ==========================================
        // ENVÍO SMTP ASÍNCRONO
        // ==========================================

        private static async Task<bool>
            EnviarCorreoConPinAsync(
                SqlConnection cn,
                string destino,
                string pin)
        {
            try
            {
                string servidor = ObtenerConfiguracion(
                    cn, "smtp_servidor");

                string puertoTexto = ObtenerConfiguracion(
                    cn, "smtp_puerto");

                string remitente = ObtenerConfiguracion(
                    cn, "correo_remitente");

                string clave = ObtenerConfiguracion(
                    cn, "clave_aplicacion");

                string empresa = "Staffly";

                using (SqlCommand cmd =
                    new SqlCommand(@"
                        SELECT TOP 1 nombre_empresa
                        FROM dbo.empresa
                        ORDER BY id_empresa;", cn))
                {
                    object valor = cmd.ExecuteScalar();

                    if (valor != null &&
                        valor != DBNull.Value)
                    {
                        empresa = Convert.ToString(valor);
                    }
                }

                if (string.IsNullOrWhiteSpace(servidor) ||
                    string.IsNullOrWhiteSpace(remitente) ||
                    string.IsNullOrWhiteSpace(clave) ||
                    !int.TryParse(
                        puertoTexto, out int puerto) ||
                    puerto < 1 || puerto > 65535)
                {
                    return false;
                }

                using (SmtpClient smtp =
                    new SmtpClient(
                        servidor.Trim(),
                        puerto))
                using (MailMessage correo =
                    new MailMessage())
                {
                    smtp.UseDefaultCredentials = false;

                    smtp.Credentials =
                        new NetworkCredential(
                            remitente.Trim(),
                            clave
                        );

                    smtp.EnableSsl = true;
                    smtp.Timeout = 10000;

                    correo.From = new MailAddress(
                        remitente.Trim(),
                        empresa
                    );

                    correo.To.Add(destino);

                    correo.Subject =
                        "PIN de recuperación - Staffly";

                    correo.Body =
                        "Hola,\n\n" +
                        "Se solicitó recuperar el acceso " +
                        "a tu cuenta de Staffly.\n\n" +
                        "Tu PIN de recuperación es: " +
                        pin + "\n\n" +
                        "Este código vence en " +
                        MinutosVigencia +
                        " minutos.\n\n" +
                        "Si no solicitaste este cambio, " +
                        "ignora este mensaje.\n\n" +
                        "Equipo de " + empresa;

                    correo.IsBodyHtml = false;

                    await smtp.SendMailAsync(correo)
                        .ConfigureAwait(false);

                    return true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Error SMTP: " + ex.Message);

                return false;
            }
        }
    }
}
