using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Modelo
{
    public static class ModelHistorial
    {
        private static async Task<DataTable> ConsultarAsync(string sql, Action<SqlParameterCollection> configurar)
        {
            using (SqlConnection cn = DbConnectionHelper.GetConexion())
            {
                if (cn.State != ConnectionState.Open) await cn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.CommandTimeout = 20;
                    configurar(cmd.Parameters);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        DataTable tabla = new DataTable();
                        tabla.Load(reader);
                        return tabla;
                    }
                }
            }
        }

        public static Task<DataTable> ListarAsync(string buscar, string accion, int? idUsuario, int dias)
        {
            const string sql = @"SELECT a.id_actividad, a.fecha_hora,
                COALESCE(u.nombre_usuario, 'No identificado') AS usuario,
                ta.tipo_accion AS accion, ta.categoria, a.detalle,
                a.id_colaborador, a.id_usuario_afectado
                FROM dbo.actividades a
                LEFT JOIN dbo.usuarios u ON u.id_usuario = a.id_usuario
                INNER JOIN dbo.tipos_accion ta ON ta.id_tipo_accion = a.id_tipo_accion
                WHERE (@Buscar = '' OR u.nombre_usuario LIKE '%' + @Buscar + '%'
                    OR a.detalle LIKE '%' + @Buscar + '%')
                AND (@Accion = '' OR CONCAT(ta.categoria, ' | ', ta.tipo_accion) = @Accion)
                AND (@Usuario IS NULL OR a.id_usuario = @Usuario)
                AND (@Dias = 0 OR a.fecha_hora >= DATEADD(DAY, -@Dias, GETDATE()))
                ORDER BY a.fecha_hora DESC, a.id_actividad DESC;";
            return ConsultarAsync(sql, p =>
            {
                p.Add("@Buscar", SqlDbType.VarChar, 300).Value = buscar ?? "";
                p.Add("@Accion", SqlDbType.NVarChar, 250).Value = (accion ?? "").Trim();
                p.Add("@Usuario", SqlDbType.Int).Value = idUsuario.HasValue ? (object)idUsuario.Value : DBNull.Value;
                p.Add("@Dias", SqlDbType.Int).Value = Math.Max(0, dias);
            });
        }

        public static Task<DataTable> ObtenerUsuariosAsync()
        {
            return ConsultarAsync(@"SELECT DISTINCT u.id_usuario, u.nombre_usuario
                FROM dbo.actividades a INNER JOIN dbo.usuarios u ON u.id_usuario = a.id_usuario
                ORDER BY u.nombre_usuario;", p => { });
        }

        public static Task<DataTable> ObtenerTiposAccionAsync()
        {
            return ConsultarAsync(@"SELECT DISTINCT CONCAT(ta.categoria, ' | ', ta.tipo_accion) AS tipo_accion
                FROM dbo.actividades a INNER JOIN dbo.tipos_accion ta ON ta.id_tipo_accion = a.id_tipo_accion
                ORDER BY tipo_accion;", p => { });
        }

        public static Task<DataTable> ObtenerActividadAsync(int idActividad)
        {
            return ConsultarAsync(@"SELECT a.id_actividad, a.fecha_hora, a.detalle,
                a.id_colaborador, a.id_usuario_afectado,
                COALESCE(u.nombre_usuario, 'No identificado') AS usuario,
                ta.tipo_accion AS accion, ta.categoria
                FROM dbo.actividades a LEFT JOIN dbo.usuarios u ON u.id_usuario = a.id_usuario
                INNER JOIN dbo.tipos_accion ta ON ta.id_tipo_accion = a.id_tipo_accion
                WHERE a.id_actividad = @Id;",
                p => p.Add("@Id", SqlDbType.Int).Value = idActividad);
        }

        // Traduce los IDs históricos de permisos a nombres y muestra únicamente
        // los permisos añadidos o retirados, sin alterar los registros guardados.
        public static async Task<DataTable> ObtenerCambiosAsync(int idActividad)
        {
            DataTable originales = await ConsultarAsync(@"SELECT campo, valor_anterior, valor_nuevo
                FROM dbo.detalle_actividades WHERE id_actividad = @Id
                ORDER BY id_detalle_actividad;",
                p => p.Add("@Id", SqlDbType.Int).Value = idActividad);

            DataTable resultado = new DataTable();
            resultado.Columns.Add("campo", typeof(string));
            resultado.Columns.Add("valor_anterior", typeof(string));
            resultado.Columns.Add("valor_nuevo", typeof(string));

            // Solo se consulta el catálogo si esta actividad tiene cambios de permisos.
            bool hayPermisos = originales.AsEnumerable().Any(f =>
                string.Equals(Convert.ToString(f["campo"]), "Permisos", StringComparison.OrdinalIgnoreCase));
            Dictionary<int, string> nombres = new Dictionary<int, string>();
            if (hayPermisos)
            {
                DataTable catalogo = await ConsultarAsync(
                    "SELECT id_permiso, permiso FROM dbo.permisos", p => { });
                foreach (DataRow permiso in catalogo.Rows)
                    nombres[Convert.ToInt32(permiso["id_permiso"])] =
                        Convert.ToString(permiso["permiso"]) ?? "";
            }

            foreach (DataRow fila in originales.Rows)
            {
                string campo = Convert.ToString(fila["campo"]) ?? "";
                string anterior = fila["valor_anterior"] == DBNull.Value
                    ? null : Convert.ToString(fila["valor_anterior"]);
                string nuevo = fila["valor_nuevo"] == DBNull.Value
                    ? null : Convert.ToString(fila["valor_nuevo"]);

                if (!string.Equals(campo, "Permisos", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.Equals(anterior, nuevo, StringComparison.Ordinal))
                        resultado.Rows.Add(campo, (object)anterior ?? DBNull.Value,
                            (object)nuevo ?? DBNull.Value);
                    continue;
                }

                HashSet<int> antes = LeerIdsPermisos(anterior);
                HashSet<int> despues = LeerIdsPermisos(nuevo);
                foreach (int id in despues.Except(antes).OrderBy(x => x))
                    resultado.Rows.Add("Permiso agregado", DBNull.Value, NombrePermiso(id, nombres));
                foreach (int id in antes.Except(despues).OrderBy(x => x))
                    resultado.Rows.Add("Permiso eliminado", NombrePermiso(id, nombres), DBNull.Value);
            }
            return resultado;
        }

        private static HashSet<int> LeerIdsPermisos(string texto)
        {
            HashSet<int> ids = new HashSet<int>();
            if (string.IsNullOrWhiteSpace(texto)) return ids;
            foreach (string parte in texto.Split(','))
            {
                int id;
                if (int.TryParse(parte.Trim(), out id) && id > 0) ids.Add(id);
            }
            return ids;
        }

        private static string NombrePermiso(int id, Dictionary<int, string> nombres)
        {
            string nombre;
            return nombres.TryGetValue(id, out nombre) && !string.IsNullOrWhiteSpace(nombre)
                ? nombre : "Permiso #" + id + " (ya no existe en el catálogo)";
        }

        public static Task<DataTable> ObtenerActividadNotificacionAsync(int idUsuario, int idNotificacion)
        {
            return ConsultarAsync(@"SELECT n.id_actividad FROM dbo.notificaciones n
                INNER JOIN dbo.notificaciones_usuario nu ON nu.id_notificacion = n.id_notificacion
                WHERE nu.id_usuario = @Usuario AND n.id_notificacion = @Notificacion
                AND n.id_actividad IS NOT NULL;", p =>
            {
                p.Add("@Usuario", SqlDbType.Int).Value = idUsuario;
                p.Add("@Notificacion", SqlDbType.Int).Value = idNotificacion;
            });
        }

        // Registra actividad con una transacción independiente.
        public static int RegistrarActividadSeguridad(int? idUsuario, string tipoAccion,
            string detalle, bool notificarAdministradores = false,
            string tituloNotificacion = null, string mensajeNotificacion = null,
            int? idUsuarioAfectado = null)
        {
            using (SqlConnection cn = DbConnectionHelper.GetConexion())
            {
                if (cn.State != ConnectionState.Open) cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int id = RegistrarActividadSeguridad(cn, tx, idUsuario, tipoAccion,
                            detalle, notificarAdministradores, tituloNotificacion,
                            mensajeNotificacion, idUsuarioAfectado);
                        tx.Commit();
                        return id;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        // Usar esta sobrecarga cuando el Modelo ya tenga una transacción abierta.
        public static int RegistrarActividadSeguridad(SqlConnection cn, SqlTransaction tx,
            int? idUsuario, string tipoAccion, string detalle,
            bool notificarAdministradores = false,
            string tituloNotificacion = null, string mensajeNotificacion = null,
            int? idUsuarioAfectado = null)
        {
            if (cn == null) throw new ArgumentNullException(nameof(cn));
            if (tx == null) throw new ArgumentNullException(nameof(tx));
            if (cn.State != ConnectionState.Open) throw new InvalidOperationException("Conexión cerrada.");
            if (string.IsNullOrWhiteSpace(tipoAccion)) throw new ArgumentException("Tipo de acción obligatorio.");
            if (string.IsNullOrWhiteSpace(detalle) || detalle.Length > 300)
                throw new ArgumentException("Detalle obligatorio (máximo 300 caracteres).");
            int idTipo;
            using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 id_tipo_accion
                FROM dbo.tipos_accion WHERE tipo_accion = @Tipo
                AND categoria IN ('Seguridad', 'Sesiones')", cn, tx))
            {
                cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 100).Value = tipoAccion;
                object valor = cmd.ExecuteScalar();
                if (valor == null || valor == DBNull.Value)
                    throw new InvalidOperationException("Tipo de acción no configurado: " + tipoAccion);
                idTipo = Convert.ToInt32(valor);
            }
            int idActividad;
            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.actividades
                (detalle, id_usuario, id_tipo_accion, id_usuario_afectado)
                OUTPUT INSERTED.id_actividad VALUES (@Detalle, @Usuario, @Tipo, @Afectado);", cn, tx))
            {
                cmd.Parameters.Add("@Detalle", SqlDbType.VarChar, 300).Value = detalle;
                cmd.Parameters.Add("@Usuario", SqlDbType.Int).Value = idUsuario.HasValue ? (object)idUsuario.Value : DBNull.Value;
                cmd.Parameters.Add("@Tipo", SqlDbType.Int).Value = idTipo;
                cmd.Parameters.Add("@Afectado", SqlDbType.Int).Value = idUsuarioAfectado.HasValue ? (object)idUsuarioAfectado.Value : DBNull.Value;
                idActividad = Convert.ToInt32(cmd.ExecuteScalar());
            }
            if (notificarAdministradores)
                RegistrarNotificacionSeguridad(cn, tx, idActividad, tituloNotificacion, mensajeNotificacion);
            return idActividad;
        }

        private static void RegistrarNotificacionSeguridad(SqlConnection cn, SqlTransaction tx,
            int idActividad, string titulo, string mensaje)
        {
            int categoria;
            using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 id_categoria_notificacion
                FROM dbo.categorias_notificacion WHERE categoria = 'Seguridad';", cn, tx))
            {
                object valor = cmd.ExecuteScalar();
                if (valor == null || valor == DBNull.Value)
                    throw new InvalidOperationException("Falta la categoría Seguridad en categorías de notificación.");
                categoria = Convert.ToInt32(valor);
            }
            string tituloFinal = string.IsNullOrWhiteSpace(titulo) ? "Alerta de seguridad" : titulo.Trim();
            string mensajeFinal = string.IsNullOrWhiteSpace(mensaje) ? "Se registró una actividad de seguridad." : mensaje.Trim();
            if (tituloFinal.Length > 100 || mensajeFinal.Length > 250)
                throw new ArgumentException("Notificación demasiado larga.");
            int idNotificacion;
            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.notificaciones
                (tipo, titulo, mensaje, id_categoria_notificacion, id_actividad)
                OUTPUT INSERTED.id_notificacion VALUES
                ('Seguridad', @Titulo, @Mensaje, @Categoria, @Actividad);", cn, tx))
            {
                cmd.Parameters.Add("@Titulo", SqlDbType.VarChar, 100).Value = tituloFinal;
                cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 250).Value = mensajeFinal;
                cmd.Parameters.Add("@Categoria", SqlDbType.Int).Value = categoria;
                cmd.Parameters.Add("@Actividad", SqlDbType.Int).Value = idActividad;
                idNotificacion = Convert.ToInt32(cmd.ExecuteScalar());
            }
            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.notificaciones_usuario
                (id_notificacion, id_usuario)
                SELECT @Notificacion, u.id_usuario FROM dbo.usuarios u
                WHERE u.id_rol = 1 AND u.id_estado_usuario = 1;", cn, tx))
            {
                cmd.Parameters.Add("@Notificacion", SqlDbType.Int).Value = idNotificacion;
                cmd.ExecuteNonQuery();
            }
        }
        // La notificación debe pertenecer al administrador autenticado.
        // El usuario objetivo se obtiene de la actividad, no del texto mostrado.
        public static DataTable ObtenerCuentaBloqueada(int idAdministrador, int idNotificacion)
        {
            const string sql = @"SELECT u.id_usuario, u.nombre_usuario, u.intentos_fallidos,
                u.bloqueos_temporales, u.bloqueado_hasta, u.id_estado_usuario
                FROM dbo.notificaciones_usuario nu
                INNER JOIN dbo.notificaciones n ON n.id_notificacion = nu.id_notificacion
                INNER JOIN dbo.actividades a ON a.id_actividad = n.id_actividad
                INNER JOIN dbo.tipos_accion ta ON ta.id_tipo_accion = a.id_tipo_accion
                INNER JOIN dbo.usuarios admin ON admin.id_usuario = nu.id_usuario
                INNER JOIN dbo.usuarios u ON u.id_usuario = COALESCE(a.id_usuario_afectado, a.id_usuario)
                WHERE nu.id_usuario = @Admin AND n.id_notificacion = @Notificacion
                  AND admin.id_rol = 1 AND admin.id_estado_usuario = 1
                  AND ta.categoria = 'Seguridad'
                  AND ta.tipo_accion IN ('Cuenta bloqueada temporalmente',
                                        'Cuenta bloqueada permanentemente');";
            using (SqlConnection cn = DbConnectionHelper.GetConexion())
            {
                if (cn.State != ConnectionState.Open) cn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Admin", SqlDbType.Int).Value = idAdministrador;
                    cmd.Parameters.Add("@Notificacion", SqlDbType.Int).Value = idNotificacion;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
        }

        // 1 = desbloqueado; 0 = ya no está bloqueado; -1 = sin autorización.
        public static int DesbloquearDesdeNotificacion(int idAdministrador, int idNotificacion)
        {
            using (SqlConnection cn = DbConnectionHelper.GetConexion())
            {
                if (cn.State != ConnectionState.Open) cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        const string sql = @"SELECT u.id_usuario, u.nombre_usuario,
                            u.bloqueado_hasta, u.id_estado_usuario,
                            GETDATE() AS ahora
                            FROM dbo.notificaciones_usuario nu
                            INNER JOIN dbo.notificaciones n ON n.id_notificacion = nu.id_notificacion
                            INNER JOIN dbo.actividades a ON a.id_actividad = n.id_actividad
                            INNER JOIN dbo.tipos_accion ta ON ta.id_tipo_accion = a.id_tipo_accion
                            INNER JOIN dbo.usuarios admin ON admin.id_usuario = nu.id_usuario
                            INNER JOIN dbo.usuarios u WITH (UPDLOCK, HOLDLOCK)
                                ON u.id_usuario = COALESCE(a.id_usuario_afectado, a.id_usuario)
                            WHERE nu.id_usuario = @Admin AND n.id_notificacion = @Notificacion
                              AND admin.id_rol = 1 AND admin.id_estado_usuario = 1
                              AND ta.categoria = 'Seguridad'
                              AND ta.tipo_accion IN ('Cuenta bloqueada temporalmente',
                                                    'Cuenta bloqueada permanentemente');";
                        int objetivo;
                        int estadoCuenta;
                        string nombre;
                        DateTime? hasta;
                        DateTime ahora;
                        using (SqlCommand cmd = new SqlCommand(sql, cn, tx))
                        {
                            cmd.Parameters.Add("@Admin", SqlDbType.Int).Value = idAdministrador;
                            cmd.Parameters.Add("@Notificacion", SqlDbType.Int).Value = idNotificacion;
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (!r.Read())
                                {
                                    tx.Rollback();
                                    return -1;
                                }
                                objetivo = Convert.ToInt32(r["id_usuario"]);
                                nombre = Convert.ToString(r["nombre_usuario"]) ?? "";
                                estadoCuenta = Convert.ToInt32(r["id_estado_usuario"]);
                                hasta = r["bloqueado_hasta"] == DBNull.Value
                                    ? (DateTime?)null : Convert.ToDateTime(r["bloqueado_hasta"]);
                                ahora = Convert.ToDateTime(r["ahora"]);
                            }
                        }

                        bool permanente = estadoCuenta == 3;
                        bool temporalVigente = estadoCuenta == 1 &&
                            hasta.HasValue && hasta.Value > ahora;
                        if (!permanente && !temporalVigente)
                        {
                            tx.Rollback();
                            return 0;
                        }

                        const string actualizar = @"UPDATE dbo.usuarios
                            SET intentos_fallidos = 0,
                                bloqueos_temporales = 0,
                                bloqueado_hasta = NULL,
                                id_estado_usuario = CASE WHEN id_estado_usuario = 3
                                    THEN 1 ELSE id_estado_usuario END
                            WHERE id_usuario = @Objetivo
                              AND (id_estado_usuario = 3 OR
                                   (id_estado_usuario = 1 AND bloqueado_hasta > GETDATE()));";
                        using (SqlCommand cmd = new SqlCommand(actualizar, cn, tx))
                        {
                            cmd.Parameters.Add("@Objetivo", SqlDbType.Int).Value = objetivo;
                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                tx.Rollback();
                                return 0;
                            }
                        }
                        RegistrarActividadSeguridad(cn, tx, idAdministrador,
                            "Cuenta desbloqueada por administrador",
                            "El administrador desbloqueó la cuenta de " + nombre + ".",
                            false, null, null, objetivo);
                        tx.Commit();
                        return 1;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }
    }
}
