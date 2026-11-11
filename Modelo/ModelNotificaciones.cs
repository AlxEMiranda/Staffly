
using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Modelo
{
    public static class ModelNotificaciones
    {
        // ==========================================
        // CONEXIÓN Y CONSULTAS
        // ==========================================

        private static async Task<SqlConnection> AbrirConexionAsync()
        {
            SqlConnection cn = DbConnectionHelper.GetConexion();

            if (cn == null)
                throw new InvalidOperationException(
                    "No se pudo crear la conexión a SQL Server.");

            try
            {
                if (cn.State == ConnectionState.Closed)
                    await cn.OpenAsync().ConfigureAwait(false);

                if (cn.State != ConnectionState.Open)
                    throw new InvalidOperationException(
                        "La conexión no está abierta.");

                return cn;
            }
            catch
            {
                cn.Dispose();
                throw;
            }
        }

        private static async Task<DataTable> ConsultarAsync(
            string sql,
            Action<SqlParameterCollection> parametros)
        {
            using (SqlConnection cn =
                await AbrirConexionAsync().ConfigureAwait(false))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.CommandTimeout = 15;
                parametros(cmd.Parameters);

                using (SqlDataReader reader =
                    await cmd.ExecuteReaderAsync()
                        .ConfigureAwait(false))
                {
                    DataTable tabla = new DataTable();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        tabla.Columns.Add(
                            reader.GetName(i),
                            reader.GetFieldType(i));
                    }

                    while (await reader.ReadAsync()
                        .ConfigureAwait(false))
                    {
                        object[] valores =
                            new object[reader.FieldCount];

                        reader.GetValues(valores);
                        tabla.Rows.Add(valores);
                    }

                    return tabla;
                }
            }
        }

        private static async Task<int> EjecutarAsync(
            string sql,
            Action<SqlParameterCollection> parametros)
        {
            using (SqlConnection cn =
                await AbrirConexionAsync().ConfigureAwait(false))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.CommandTimeout = 15;
                parametros(cmd.Parameters);

                return await cmd.ExecuteNonQueryAsync()
                    .ConfigureAwait(false);
            }
        }

        private static void ParametroUsuario(
            SqlParameterCollection p,
            int idUsuario)
        {
            p.Add("@Usuario", SqlDbType.Int).Value = idUsuario;
        }

        // ==========================================
        // LISTAR NOTIFICACIONES
        // ==========================================

        public static async Task<DataTable> ListarAsync(
            int idUsuario,
            string filtro,
            int limite)
        {
            const string sql = @"
                SELECT TOP (@Limite)
                    n.id_notificacion,
                    n.titulo,
                    n.mensaje,
                    n.tipo,
                    n.fecha_hora,
                    n.id_actividad,
                    n.id_solicitud,
                    nu.leida,
                    a.detalle AS detalle_actividad,
                    a.id_colaborador,
                    responsable.nombre_usuario AS responsable,
                    cn.categoria
                FROM dbo.notificaciones_usuario nu
                INNER JOIN dbo.notificaciones n
                    ON n.id_notificacion = nu.id_notificacion
                LEFT JOIN dbo.actividades a
                    ON a.id_actividad = n.id_actividad
                LEFT JOIN dbo.usuarios responsable
                    ON responsable.id_usuario = a.id_usuario
                INNER JOIN dbo.categorias_notificacion cn
                    ON cn.id_categoria_notificacion =
                       n.id_categoria_notificacion
                WHERE nu.id_usuario = @Usuario
                  AND (
                    @Filtro = 'Todas'
                    OR (@Filtro = 'Sin leer' AND nu.leida = 0)
                    OR cn.categoria = @Filtro
                  )
                ORDER BY
                    n.fecha_hora DESC,
                    n.id_notificacion DESC;";

            return await ConsultarAsync(sql, p =>
            {
                ParametroUsuario(p, idUsuario);

                p.Add("@Filtro", SqlDbType.VarChar, 30)
                    .Value = filtro ?? "Todas";

                p.Add("@Limite", SqlDbType.Int)
                    .Value = Math.Max(1, limite);

            }).ConfigureAwait(false);
        }

        public static DataTable Listar(
            int idUsuario,
            string filtro,
            int limite)
        {
            return ListarAsync(idUsuario, filtro, limite)
                .GetAwaiter().GetResult();
        }

        // ==========================================
        // RESUMEN
        // ==========================================

        public static Task<DataTable> ResumenAsync(int idUsuario)
        {
            const string sql = @"
                SELECT
                    cn.categoria,
                    COUNT(*) AS cantidad
                FROM dbo.notificaciones_usuario nu
                INNER JOIN dbo.notificaciones n
                    ON n.id_notificacion = nu.id_notificacion
                INNER JOIN dbo.categorias_notificacion cn
                    ON cn.id_categoria_notificacion =
                       n.id_categoria_notificacion
                WHERE nu.id_usuario = @Usuario
                  AND nu.leida = 0
                GROUP BY cn.categoria;";

            return ConsultarAsync(sql,
                p => ParametroUsuario(p, idUsuario));
        }

        public static DataTable Resumen(int idUsuario)
        {
            return ResumenAsync(idUsuario)
                .GetAwaiter().GetResult();
        }

        // ==========================================
        // CONTAR NOTIFICACIONES SIN LEER
        // ==========================================

        public static async Task<int> ContarSinLeerAsync(
            int idUsuario)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.notificaciones_usuario
                WHERE id_usuario = @Usuario
                  AND leida = 0;";

            using (SqlConnection cn =
                await AbrirConexionAsync().ConfigureAwait(false))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.CommandTimeout = 15;
                ParametroUsuario(cmd.Parameters, idUsuario);

                object resultado =
                    await cmd.ExecuteScalarAsync()
                        .ConfigureAwait(false);

                return Convert.ToInt32(resultado);
            }
        }

        public static int ContarSinLeer(int idUsuario)
        {
            return ContarSinLeerAsync(idUsuario)
                .GetAwaiter().GetResult();
        }

        // ==========================================
        // ESTADO LIGERO DE NOTIFICACIONES
        // ==========================================

        public static async Task<string> ObtenerEstadoAsync(
            int idUsuario)
        {
            const string sql = @"
                SELECT
                    COUNT_BIG(*) AS total,
                    ISNULL(MAX(n.id_notificacion), 0) AS ultimo_id,
                    ISNULL(SUM(
                        CASE WHEN nu.leida = 0
                        THEN CONVERT(BIGINT, 1)
                        ELSE CONVERT(BIGINT, 0) END
                    ), 0) AS sin_leer
                FROM dbo.notificaciones_usuario nu
                INNER JOIN dbo.notificaciones n
                    ON n.id_notificacion = nu.id_notificacion
                WHERE nu.id_usuario = @Usuario;";

            using (SqlConnection cn =
                await AbrirConexionAsync().ConfigureAwait(false))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.CommandTimeout = 15;
                ParametroUsuario(cmd.Parameters, idUsuario);

                using (SqlDataReader reader =
                    await cmd.ExecuteReaderAsync()
                        .ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync()
                        .ConfigureAwait(false))
                    {
                        return "0|0|0";
                    }

                    return Convert.ToString(reader["total"]) + "|" +
                           Convert.ToString(reader["ultimo_id"]) + "|" +
                           Convert.ToString(reader["sin_leer"]);
                }
            }
        }

        // ==========================================
        // MARCAR NOTIFICACIÓN COMO LEÍDA
        // ==========================================

        public static async Task<bool> MarcarLeidaAsync(
            int idUsuario,
            int idNotificacion)
        {
            const string sql = @"
                UPDATE dbo.notificaciones_usuario
                SET
                    leida = 1,
                    fecha_lectura =
                        COALESCE(fecha_lectura, GETDATE())
                WHERE id_usuario = @Usuario
                  AND id_notificacion = @Notificacion
                  AND leida = 0;";

            int filas = await EjecutarAsync(sql, p =>
            {
                ParametroUsuario(p, idUsuario);

                p.Add("@Notificacion", SqlDbType.Int)
                    .Value = idNotificacion;

            }).ConfigureAwait(false);

            return filas > 0;
        }

        public static bool MarcarLeida(
            int idUsuario,
            int idNotificacion)
        {
            return MarcarLeidaAsync(idUsuario, idNotificacion)
                .GetAwaiter().GetResult();
        }

        // ==========================================
        // MARCAR TODAS COMO LEÍDAS
        // ==========================================

        public static async Task MarcarTodasLeidasAsync(
            int idUsuario)
        {
            const string sql = @"
                UPDATE dbo.notificaciones_usuario
                SET
                    leida = 1,
                    fecha_lectura =
                        COALESCE(fecha_lectura, GETDATE())
                WHERE id_usuario = @Usuario
                  AND leida = 0;";

            await EjecutarAsync(sql,
                p => ParametroUsuario(p, idUsuario))
                .ConfigureAwait(false);
        }

        public static void MarcarTodasLeidas(int idUsuario)
        {
            MarcarTodasLeidasAsync(idUsuario)
                .GetAwaiter().GetResult();
        }

        // ==========================================
        // HISTORIAL DE CAMBIOS
        // ==========================================

        public static Task<DataTable> ObtenerCambiosAsync(
            int idUsuario,
            int idNotificacion)
        {
            const string sql = @"
                SELECT
                    d.campo,
                    d.valor_anterior,
                    d.valor_nuevo
                FROM dbo.detalle_actividades d
                INNER JOIN dbo.notificaciones n
                    ON n.id_actividad = d.id_actividad
                INNER JOIN dbo.notificaciones_usuario nu
                    ON nu.id_notificacion = n.id_notificacion
                WHERE nu.id_usuario = @Usuario
                  AND n.id_notificacion = @Notificacion
                ORDER BY d.id_detalle_actividad;";

            return ConsultarAsync(sql, p =>
            {
                ParametroUsuario(p, idUsuario);

                p.Add("@Notificacion", SqlDbType.Int)
                    .Value = idNotificacion;
            });
        }

        public static DataTable ObtenerCambios(
            int idUsuario,
            int idNotificacion)
        {
            return ObtenerCambiosAsync(
                idUsuario, idNotificacion)
                .GetAwaiter().GetResult();
        }

        // ==========================================
        // OBTENER PREFERENCIAS
        // ==========================================

        public static Task<DataTable> ObtenerPreferenciasAsync(
            int idUsuario)
        {
            const string sql = @"
                SELECT
                    avisos_emergentes,
                    sonido,
                    avisos_solicitudes
                FROM dbo.preferencias_notificaciones
                WHERE id_usuario = @Usuario;";

            return ConsultarAsync(sql,
                p => ParametroUsuario(p, idUsuario));
        }

        public static DataTable ObtenerPreferencias(int idUsuario)
        {
            return ObtenerPreferenciasAsync(idUsuario)
                .GetAwaiter().GetResult();
        }

        // ==========================================
        // GUARDAR PREFERENCIAS
        // ==========================================

        public static async Task GuardarPreferenciasAsync(
            int idUsuario,
            bool emergentes,
            bool sonido,
            bool solicitudes)
        {
            const string sql = @"
                SET XACT_ABORT ON;

                BEGIN TRANSACTION;

                UPDATE dbo.preferencias_notificaciones
                    WITH (UPDLOCK, SERIALIZABLE)
                SET
                    avisos_emergentes = @Emergentes,
                    sonido = @Sonido,
                    avisos_solicitudes = @Solicitudes
                WHERE id_usuario = @Usuario;

                IF @@ROWCOUNT = 0
                BEGIN
                    INSERT INTO dbo.preferencias_notificaciones
                    (
                        id_usuario,
                        avisos_emergentes,
                        sonido,
                        avisos_solicitudes
                    )
                    VALUES
                    (
                        @Usuario,
                        @Emergentes,
                        @Sonido,
                        @Solicitudes
                    );
                END;

                COMMIT TRANSACTION;";

            await EjecutarAsync(sql, p =>
            {
                ParametroUsuario(p, idUsuario);

                p.Add("@Emergentes", SqlDbType.Bit)
                    .Value = emergentes;

                p.Add("@Sonido", SqlDbType.Bit)
                    .Value = sonido;

                p.Add("@Solicitudes", SqlDbType.Bit)
                    .Value = solicitudes;

            }).ConfigureAwait(false);
        }

        public static void GuardarPreferencias(
            int idUsuario,
            bool emergentes,
            bool sonido,
            bool solicitudes)
        {
            GuardarPreferenciasAsync(
                idUsuario,
                emergentes,
                sonido,
                solicitudes)
                .GetAwaiter().GetResult();
        }
    }
}
