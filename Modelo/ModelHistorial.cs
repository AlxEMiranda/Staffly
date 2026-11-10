
using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Modelo
{
    public static class ModelHistorial
    {
        private static async Task<DataTable> ConsultarAsync(
            string sql,
            Action<SqlParameterCollection> configurar)
        {
            using (SqlConnection cn = DbConnectionHelper.GetConexion())
            {
                if (cn.State != ConnectionState.Open)
                    await cn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.CommandTimeout = 20;
                    configurar(cmd.Parameters);

                    using (SqlDataReader reader =
                        await cmd.ExecuteReaderAsync())
                    {
                        DataTable tabla = new DataTable();

                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            tabla.Columns.Add(
                                reader.GetName(i),
                                reader.GetFieldType(i));
                        }

                        while (await reader.ReadAsync())
                        {
                            object[] valores = new object[reader.FieldCount];
                            reader.GetValues(valores);
                            tabla.Rows.Add(valores);
                        }

                        return tabla;
                    }
                }
            }
        }

        public static Task<DataTable> ListarAsync(
            string buscar,
            string accion,
            int? idUsuario,
            int dias)
        {
            const string sql = @"
                SELECT
                    a.id_actividad,
                    a.fecha_hora,
                    u.nombre_usuario AS usuario,
                    ta.tipo_accion AS accion,
                    ta.categoria,
                    a.detalle,
                    a.id_colaborador,
                    a.id_usuario_afectado
                FROM dbo.actividades a
                INNER JOIN dbo.usuarios u
                    ON u.id_usuario = a.id_usuario
                INNER JOIN dbo.tipos_accion ta
                    ON ta.id_tipo_accion = a.id_tipo_accion
                WHERE
                    (
                        @Buscar = ''
                        OR u.nombre_usuario LIKE '%' + @Buscar + '%'
                        OR a.detalle LIKE '%' + @Buscar + '%'
                    )
                    AND (
                        @Accion = ''
                        OR ta.tipo_accion = @Accion
                        OR ta.categoria = @Accion
                    )
                    AND (
                        @Usuario IS NULL
                        OR a.id_usuario = @Usuario
                    )
                    AND (
                        @Dias = 0
                        OR a.fecha_hora >= DATEADD(
                            DAY, -@Dias, GETDATE())
                    )
                ORDER BY a.fecha_hora DESC,
                         a.id_actividad DESC;";

            return ConsultarAsync(sql, p =>
            {
                p.Add("@Buscar", SqlDbType.VarChar, 300)
                    .Value = buscar ?? "";

                p.Add("@Accion", SqlDbType.VarChar, 30)
                    .Value = accion ?? "";

                p.Add("@Usuario", SqlDbType.Int)
                    .Value = idUsuario.HasValue
                        ? (object)idUsuario.Value
                        : DBNull.Value;

                p.Add("@Dias", SqlDbType.Int)
                    .Value = Math.Max(0, dias);
            });
        }

        public static Task<DataTable> ObtenerUsuariosAsync()
        {
            const string sql = @"
                SELECT DISTINCT
                    u.id_usuario,
                    u.nombre_usuario
                FROM dbo.actividades a
                INNER JOIN dbo.usuarios u
                    ON u.id_usuario = a.id_usuario
                ORDER BY u.nombre_usuario;";

            return ConsultarAsync(sql, p => { });
        }

        public static Task<DataTable> ObtenerTiposAccionAsync()
        {
            const string sql = @"
                SELECT DISTINCT
                    ta.tipo_accion
                FROM dbo.actividades a
                INNER JOIN dbo.tipos_accion ta
                    ON ta.id_tipo_accion = a.id_tipo_accion
                ORDER BY ta.tipo_accion;";

            return ConsultarAsync(sql, p => { });
        }

        public static Task<DataTable> ObtenerActividadAsync(
            int idActividad)
        {
            const string sql = @"
                SELECT
                    a.id_actividad,
                    a.fecha_hora,
                    a.detalle,
                    a.id_colaborador,
                    a.id_usuario_afectado,
                    u.nombre_usuario AS usuario,
                    ta.tipo_accion AS accion,
                    ta.categoria
                FROM dbo.actividades a
                INNER JOIN dbo.usuarios u
                    ON u.id_usuario = a.id_usuario
                INNER JOIN dbo.tipos_accion ta
                    ON ta.id_tipo_accion = a.id_tipo_accion
                WHERE a.id_actividad = @Id;";

            return ConsultarAsync(sql, p =>
            {
                p.Add("@Id", SqlDbType.Int).Value = idActividad;
            });
        }

        public static Task<DataTable> ObtenerCambiosAsync(
            int idActividad)
        {
            const string sql = @"
                SELECT
                    campo,
                    valor_anterior,
                    valor_nuevo
                FROM dbo.detalle_actividades
                WHERE id_actividad = @Id
                ORDER BY id_detalle_actividad;";

            return ConsultarAsync(sql, p =>
            {
                p.Add("@Id", SqlDbType.Int).Value = idActividad;
            });
        }

        public static Task<DataTable> ObtenerActividadNotificacionAsync(
            int idUsuario,
            int idNotificacion)
        {
            const string sql = @"
                SELECT n.id_actividad
                FROM dbo.notificaciones n
                INNER JOIN dbo.notificaciones_usuario nu
                    ON nu.id_notificacion = n.id_notificacion
                WHERE nu.id_usuario = @Usuario
                  AND n.id_notificacion = @Notificacion
                  AND n.id_actividad IS NOT NULL;";

            return ConsultarAsync(sql, p =>
            {
                p.Add("@Usuario", SqlDbType.Int)
                    .Value = idUsuario;

                p.Add("@Notificacion", SqlDbType.Int)
                    .Value = idNotificacion;
            });
        }
    }
}
