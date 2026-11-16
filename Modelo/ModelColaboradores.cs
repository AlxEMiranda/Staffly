using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;

namespace Modelo
{
    public class ModelColaboradores
    {
        // CONSULTAS
        // Busca por nombre, contacto, departamento, cargo, habilidad o competencia.
        // EXISTS evita duplicados cuando hay varias coincidencias.
        public static DataTable ObtenerColaboradores(string filtro = "", int idDepto = 0, int idEstado = 0)
        {
            if (idDepto < 0 || idEstado < 0)
                throw new ArgumentException("Los filtros no pueden ser negativos.");

            const string sql = @"
                SELECT c.id_colaborador, c.nombre, c.correo, cat.cargo,
                       c.telefono, c.fecha_ingreso, d.departamento,
                       ec.estado_colaborador, c.id_departamento,
                       c.id_estado_colaborador
                FROM dbo.colaboradores c
                INNER JOIN dbo.departamentos d ON d.id_departamento=c.id_departamento
                INNER JOIN dbo.estado_colaboradores ec
                    ON ec.id_estado_colaborador=c.id_estado_colaborador
                LEFT JOIN dbo.cargos cat ON cat.id_cargo=c.id_cargo
                WHERE (@Texto='' OR c.nombre LIKE @Patron OR c.correo LIKE @Patron
                       OR c.telefono LIKE @Patron OR c.dui LIKE @Patron
                       OR cat.cargo LIKE @Patron OR d.departamento LIKE @Patron
                       OR EXISTS (SELECT 1 FROM dbo.habilidades_colaborador hc
                                  INNER JOIN dbo.habilidades h
                                      ON h.id_habilidad=hc.id_habilidad
                                  WHERE hc.id_colaborador=c.id_colaborador
                                    AND h.habilidad LIKE @Patron)
                       OR EXISTS (SELECT 1 FROM dbo.competencias_colaborador cc
                                  INNER JOIN dbo.competencias co
                                      ON co.id_competencia=cc.id_competencia
                                  WHERE cc.id_colaborador=c.id_colaborador
                                    AND co.competencia LIKE @Patron))
                  AND (@IdDepto=0 OR c.id_departamento=@IdDepto)
                  AND (@IdEstado=0 OR c.id_estado_colaborador=@IdEstado)
                ORDER BY c.fecha_ingreso DESC, c.id_colaborador DESC;";
            string texto = (filtro ?? "").Trim();
            string patron = "%" + texto.Replace("[", "[[]")
                                       .Replace("%", "[%]")
                                       .Replace("_", "[_]") + "%";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null)
                    throw new InvalidOperationException("No se pudo conectar a SQL Server.");
                using (var cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.Add("@Texto", SqlDbType.VarChar, 4000).Value = texto;
                    cmd.Parameters.Add("@Patron", SqlDbType.VarChar, 4000).Value = patron;
                    cmd.Parameters.Add("@IdDepto", SqlDbType.Int).Value = idDepto;
                    cmd.Parameters.Add("@IdEstado", SqlDbType.Int).Value = idEstado;
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static DataTable ObtenerColaboradorPorId(int id)
        {
            try
            {
                string query = @"SELECT c.id_colaborador, c.nombre, c.telefono, c.correo, c.dui, 
                                c.id_cargo, c.objetivo, c.foto, c.fecha_ingreso, c.id_departamento, 
                                c.id_estado_colaborador, c.fecha_nacimiento, c.fecha_inicio_laboral
                          FROM colaboradores c WHERE c.id_colaborador = @Id";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return null;
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch { return null; }
        }

        public static Dictionary<string, int> ObtenerEstadisticas()
        {
            try
            {
                string query = @"SELECT COUNT(*) as total,
                        SUM(CASE WHEN id_estado_colaborador = 1 THEN 1 ELSE 0 END) as activos,
                        SUM(CASE WHEN id_estado_colaborador = 2 THEN 1 ELSE 0 END) as inactivos,
                        28 as hojas_incompletas FROM colaboradores";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return null;
                    using (var cmd = new SqlCommand(query, conexion))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Dictionary<string, int>
                            {
                                { "Total", Convert.ToInt32(reader["total"]) },
                                { "Activos", Convert.ToInt32(reader["activos"]) },
                                { "Inactivos", Convert.ToInt32(reader["inactivos"]) },
                                { "HojasIncompletas", Convert.ToInt32(reader["hojas_incompletas"]) }
                            };
                        }
                    }
                }
                return new Dictionary<string, int> { { "Total", 0 }, { "Activos", 0 }, { "Inactivos", 0 }, { "HojasIncompletas", 0 } };
            }
            catch { return null; }
        }

        public static DataTable ObtenerConteoPorDepartamento()
        {
            try
            {
                string query = @"SELECT d.id_departamento, d.departamento, COUNT(c.id_colaborador) as cantidad
                    FROM departamentos d LEFT JOIN colaboradores c ON d.id_departamento = c.id_departamento
                    GROUP BY d.id_departamento, d.departamento ORDER BY d.departamento";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return null;
                    using (var cmd = new SqlCommand(query, conexion))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch { return null; }
        }

        public static DataTable ObtenerDepartamentos()
        {
            try
            {
                string query = "SELECT id_departamento, departamento FROM departamentos ORDER BY departamento";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return null;
                    using (var cmd = new SqlCommand(query, conexion))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch { return null; }
        }

        public static DataTable ObtenerCargos()
        {
            try
            {
                string query = "SELECT id_cargo, cargo FROM cargos ORDER BY cargo";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return null;
                    using (var cmd = new SqlCommand(query, conexion))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch { return null; }
        }

        // Obtener el nombre de la empresa configurada en Staffly.
        // El esquema de la base de datos permite una sola empresa (id_empresa = 1).
        public static string ObtenerNombreEmpresa()
        {
            const string query = "SELECT TOP (1) nombre_empresa FROM empresa WHERE id_empresa = 1";

            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null)
                    throw new Exception("No se pudo establecer la conexión con SQL Server.");

                using (var cmd = new SqlCommand(query, conexion))
                {
                    object resultado = cmd.ExecuteScalar();
                    return resultado == null || resultado == DBNull.Value
                        ? ""
                        : Convert.ToString(resultado);
                }
            }
        }

        // Consultas para listas existentes (para edición)
        public static DataTable ObtenerFormacionesPorColaborador(int id)
        {
            const string q = @"
                SELECT f.id_formacion, f.institucion, f.titulo,
                       f.anio_inicio, f.anio_fin, f.id_departamento,
                       doc.id_documento, doc.nombre_archivo,
                       doc.tipo_mime, doc.contenido, doc.fecha_carga
                FROM dbo.formaciones AS f
                OUTER APPLY
                (
                    SELECT TOP (1) d.id_documento, d.nombre_archivo,
                           d.tipo_mime, d.contenido, d.fecha_carga
                    FROM dbo.documentos_formacion AS d
                    WHERE d.id_formacion = f.id_formacion
                    ORDER BY d.id_documento DESC
                ) AS doc
                WHERE f.id_colaborador = @Id
                ORDER BY f.id_formacion;";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var cmd = new SqlCommand(q, conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static DataTable ObtenerExperienciasPorColaborador(int id)
        {
            string q = "SELECT cargo, institucion, anio_inicio, anio_fin FROM experiencias WHERE id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var cmd = new SqlCommand(q, conexion))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var da = new SqlDataAdapter(cmd)) { var dt = new DataTable(); da.Fill(dt); return dt; }
                }
            }
        }

        // Catálogos globales para sugerencias, sin crear registros al consultar.
        public static DataTable ObtenerCatalogoHabilidades()
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return new DataTable();
                using (var da = new SqlDataAdapter("SELECT habilidad FROM dbo.habilidades ORDER BY habilidad", conexion))
                {
                    var tabla = new DataTable();
                    da.Fill(tabla);
                    return tabla;
                }
            }
        }

        public static DataTable ObtenerCatalogoCompetencias()
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return new DataTable();
                using (var da = new SqlDataAdapter("SELECT competencia FROM dbo.competencias ORDER BY competencia", conexion))
                {
                    var tabla = new DataTable();
                    da.Fill(tabla);
                    return tabla;
                }
            }
        }

        public static DataTable ObtenerHabilidadesPorColaborador(int id)
        {
            const string q = @"
                SELECT hc.id_habilidad_colaborador, h.habilidad,
                       hc.tipo_habilidad, doc.id_documento,
                       doc.nombre_archivo, doc.tipo_mime,
                       doc.contenido, doc.fecha_carga
                FROM dbo.habilidades_colaborador AS hc
                INNER JOIN dbo.habilidades AS h
                    ON hc.id_habilidad = h.id_habilidad
                OUTER APPLY
                (
                    SELECT TOP (1) d.id_documento, d.nombre_archivo,
                           d.tipo_mime, d.contenido, d.fecha_carga
                    FROM dbo.documentos_habilidad AS d
                    WHERE d.id_habilidad_colaborador = hc.id_habilidad_colaborador
                    ORDER BY d.id_documento DESC
                ) AS doc
                WHERE hc.id_colaborador = @Id
                ORDER BY hc.id_habilidad_colaborador;";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var cmd = new SqlCommand(q, conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static DataTable ObtenerCompetenciasPorColaborador(int id)
        {
            string q = "SELECT comp.competencia, cc.id_dominio FROM competencias_colaborador cc JOIN competencias comp ON cc.id_competencia=comp.id_competencia WHERE cc.id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var cmd = new SqlCommand(q, conexion))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var da = new SqlDataAdapter(cmd)) { var dt = new DataTable(); da.Fill(dt); return dt; }
                }
            }
        }

        public static DataTable ObtenerReferenciasPorColaborador(int id)
        {
            string q = "SELECT nombre, telefono, id_tipo_referencia FROM referencias WHERE id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var cmd = new SqlCommand(q, conexion))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var da = new SqlDataAdapter(cmd)) { var dt = new DataTable(); da.Fill(dt); return dt; }
                }
            }
        }

        public static DataTable ObtenerDocumentosFormacion(int idFormacion)
        {
            return ObtenerDocumentos("documentos_formacion", "id_formacion", idFormacion);
        }

        public static DataTable ObtenerDocumentosHabilidad(int idHabilidadColaborador)
        {
            return ObtenerDocumentos("documentos_habilidad", "id_habilidad_colaborador", idHabilidadColaborador);
        }

        private static DataTable ObtenerDocumentos(string tabla, string campo, int id)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new InvalidOperationException("No se pudo conectar a SQL Server.");
                using (var cmd = new SqlCommand("SELECT id_documento,nombre_archivo,tipo_mime,contenido,fecha_carga FROM dbo." + tabla + " WHERE " + campo + "=@Id ORDER BY id_documento", conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // AUDITORÍA OBLIGATORIA: se ejecuta en la misma transacción que el expediente.
        // Devuelve el ID real de la actividad principal, dentro de la misma transacción.
        private static int RegistrarAuditoriaExpediente(
            SqlConnection conexion, SqlTransaction tx, int idUsuario,
            int idColaborador, string nombre, bool editar)
        {
            string accion = editar ? "Actualización" : "Ingreso";
            string detalle = (editar ? "Actualización de colaborador" : "Registro de colaborador") + " - " + nombre + " (ID " + idColaborador + ")";
            if (detalle.Length > 300) detalle = detalle.Substring(0, 300);

            const string sql = @"DECLARE @Tipo INT;
                SELECT @Tipo = MIN(id_tipo_accion)
                FROM dbo.tipos_accion
                WHERE tipo_accion=@Accion AND categoria='Colaboradores';
                IF @Tipo IS NULL
                    THROW 51022, 'No existe el tipo de acción requerido.', 1;
                INSERT INTO dbo.actividades
                    (detalle,id_usuario,id_tipo_accion,id_colaborador,id_usuario_afectado)
                VALUES (@Detalle,@Usuario,@Tipo,@Colaborador,NULL);
                SELECT CONVERT(INT,SCOPE_IDENTITY());";
            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.Add("@Detalle", SqlDbType.VarChar, 300).Value = detalle;
                cmd.Parameters.Add("@Usuario", SqlDbType.Int).Value = idUsuario;
                cmd.Parameters.Add("@Colaborador", SqlDbType.Int).Value = idColaborador;
                cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 100).Value = accion;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Notificación obligatoria: actividad y destinatarios se guardan en la misma transacción.
        // Se envía a administradores activos y al usuario que ejecutó la acción.
        private static void NotificarColaborador(
            SqlConnection conexion, SqlTransaction tx, int idActor, int idColaborador,
            string nombre, string operacion, int idActividad)
        {
            if (idActividad <= 0)
                throw new InvalidOperationException("La notificación requiere una actividad válida.");
            string titulo = operacion == "Registro" ? "Nuevo colaborador registrado" :
                operacion == "Actualización" ? "Colaborador actualizado" :
                operacion == "Baja" ? "Colaborador dado de baja" :
                "Colaborador reactivado";
            string mensaje = titulo + ": " + nombre + " (ID " + idColaborador + ").";
            const string sql = @"
                DECLARE @Categoria INT;
                SELECT @Categoria = MIN(id_categoria_notificacion)
                FROM dbo.categorias_notificacion
                WHERE categoria = 'Colaboradores';
                IF @Categoria IS NULL
                    THROW 51021, 'Falta la categoría de notificación Colaboradores.', 1;

                DECLARE @IdNotificacion INT;
                INSERT INTO dbo.notificaciones
                    (tipo, titulo, mensaje, id_categoria_notificacion, id_actividad)
                VALUES (@Tipo, @Titulo, @Mensaje, @Categoria, @Actividad);
                SET @IdNotificacion = CONVERT(INT, SCOPE_IDENTITY());

                INSERT INTO dbo.notificaciones_usuario (id_notificacion, id_usuario)
                SELECT @IdNotificacion, u.id_usuario
                FROM dbo.usuarios u
                WHERE u.id_estado_usuario = 1
                  AND (u.id_rol = 1 OR u.id_usuario = @Actor)
                  AND (u.id_colaborador IS NULL OR EXISTS
                      (SELECT 1 FROM dbo.colaboradores c
                       WHERE c.id_colaborador = u.id_colaborador
                         AND c.id_estado_colaborador = 1));";
            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 30).Value = operacion;
                cmd.Parameters.Add("@Titulo", SqlDbType.VarChar, 100).Value = titulo;
                cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 250).Value =
                    mensaje.Length > 250 ? mensaje.Substring(0, 250) : mensaje;
                cmd.Parameters.Add("@Actor", SqlDbType.Int).Value = idActor;
                cmd.Parameters.Add("@Actividad", SqlDbType.Int).Value = idActividad;
                cmd.ExecuteNonQuery();
            }
        }

        private static string ObtenerNombreColaborador(
            SqlConnection conexion, SqlTransaction tx, int idColaborador)
        {
            using (var cmd = new SqlCommand(
                "SELECT nombre FROM dbo.colaboradores WHERE id_colaborador=@Id", conexion, tx))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                return Convert.ToString(cmd.ExecuteScalar()) ?? "Colaborador";
            }
        }

        // Compara los valores originales con los nuevos, antes del UPDATE.
        private static List<string> ObtenerCambiosPrincipales(
            SqlConnection conexion, SqlTransaction tx, int idColaborador,
            string nombre, string telefono, string correo, string dui,
            int cargo, string objetivo, byte[] foto, int departamento,
            DateTime? fechaNacimiento, DateTime? fechaInicioTrabajo)
        {
            var cambios = new List<string>();
            const string sql = @"SELECT c.nombre, c.telefono, c.correo, c.dui,
                    c.objetivo, c.foto, c.id_cargo, c.id_departamento,
                    c.fecha_nacimiento, c.fecha_inicio_laboral,
                    ca.cargo AS nombre_cargo, d.departamento AS nombre_departamento
                FROM dbo.colaboradores c WITH (UPDLOCK, HOLDLOCK)
                LEFT JOIN dbo.cargos ca ON ca.id_cargo = c.id_cargo
                LEFT JOIN dbo.departamentos d ON d.id_departamento = c.id_departamento
                WHERE c.id_colaborador = @Id";

            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                        throw new InvalidOperationException("El colaborador no existe o está inactivo.");

                    CompararCampo(cambios, "Nombre", Valor(r["nombre"]), nombre);
                    CompararCampo(cambios, "Teléfono", Valor(r["telefono"]), telefono);
                    CompararCampo(cambios, "Correo", Valor(r["correo"]), correo);
                    CompararCampo(cambios, "DUI", Valor(r["dui"]), dui);
                    CompararCampo(cambios, "Objetivo", Valor(r["objetivo"]), objetivo);
                    if (fechaNacimiento.HasValue)
                        CompararCampo(cambios, "Fecha de nacimiento", FechaTexto(r["fecha_nacimiento"]), FechaTexto(fechaNacimiento));
                    if (fechaInicioTrabajo.HasValue)
                        CompararCampo(cambios, "Inicio laboral", FechaTexto(r["fecha_inicio_laboral"]), FechaTexto(fechaInicioTrabajo));

                    int cargoAnterior = r["id_cargo"] == DBNull.Value ? 0 : Convert.ToInt32(r["id_cargo"]);
                    if (cargoAnterior != cargo)
                        cambios.Add("Cargo: " + Valor(r["nombre_cargo"]) + " → [CARGO_NUEVO]");

                    int deptoAnterior = Convert.ToInt32(r["id_departamento"]);
                    if (deptoAnterior != departamento)
                        cambios.Add("Departamento: " + Valor(r["nombre_departamento"]) + " → [DEPTO_NUEVO]");

                    if (foto != null)
                    {
                        byte[] anterior = r["foto"] == DBNull.Value ? null : (byte[])r["foto"];
                        if (!BytesIguales(anterior, foto))
                            cambios.Add("Fotografía: actualizada");
                    }
                }
            }
            for (int i = 0; i < cambios.Count; i++)
            {
                if (cambios[i].EndsWith("[CARGO_NUEVO]"))
                    cambios[i] = cambios[i].Replace("[CARGO_NUEVO]",
                        ObtenerNombreCatalogo(conexion, tx, "cargos", "id_cargo", "cargo", cargo));
                if (cambios[i].EndsWith("[DEPTO_NUEVO]"))
                    cambios[i] = cambios[i].Replace("[DEPTO_NUEVO]",
                        ObtenerNombreCatalogo(conexion, tx, "departamentos", "id_departamento", "departamento", departamento));
            }
            return cambios;
        }

        private static string FechaTexto(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            return Convert.ToDateTime(valor).ToString("yyyy-MM-dd");
        }

        private static string Valor(object valor)
            => valor == null || valor == DBNull.Value ? "(vacío)" : Convert.ToString(valor) ?? "(vacío)";

        private static void CompararCampo(List<string> cambios, string campo, string anterior, string nuevo)
        {
            string a = anterior == "(vacío)" ? "" : anterior;
            string b = nuevo ?? "";
            if (!string.Equals(a, b, StringComparison.Ordinal))
                cambios.Add(campo + ": " + (a.Length == 0 ? "(vacío)" : a) +
                    " → " + (b.Length == 0 ? "(vacío)" : b));
        }

        private static bool BytesIguales(byte[] a, byte[] b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }

        private static string ObtenerNombreCatalogo(SqlConnection conexion, SqlTransaction tx,
            string tabla, string idCampo, string nombreCampo, int id)
        {
            // Los identificadores de tabla/columna son constantes internas.
            using (var cmd = new SqlCommand(
                "SELECT " + nombreCampo + " FROM dbo." + tabla + " WHERE " + idCampo + "=@Id", conexion, tx))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                return Valor(cmd.ExecuteScalar());
            }
        }

        // Guarda los cambios en la actividad principal, sin crear actividades duplicadas.
        private static void RegistrarDetalleCambios(
            SqlConnection conexion, SqlTransaction tx, int idActividad, List<string> cambios)
        {
            foreach (string cambio in cambios)
            {
                int separador = cambio.IndexOf(": ", StringComparison.Ordinal);
                if (separador < 0)
                    throw new InvalidOperationException("Formato de cambio inválido: " + cambio);

                string campo = cambio.Substring(0, separador);
                string valores = cambio.Substring(separador + 2);
                int flecha = valores.IndexOf(" → ", StringComparison.Ordinal);
                string anterior = flecha < 0 ? "" : valores.Substring(0, flecha);
                string nuevo = flecha < 0 ? valores : valores.Substring(flecha + 3);

                GuardarFilaDetalle(conexion, tx, idActividad, campo, anterior, nuevo);
            }
        }

        private static void GuardarFilaDetalle(
            SqlConnection conexion, SqlTransaction tx, int idActividad,
            string campo, string anterior, string nuevo)
        {
            const string sql = @"INSERT INTO dbo.detalle_actividades
                (campo, valor_anterior, valor_nuevo, id_actividad)
                VALUES (@Campo, @Anterior, @Nuevo, @Actividad)";

            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.Add("@Campo", SqlDbType.NVarChar, 200).Value = campo;
                cmd.Parameters.Add("@Anterior", SqlDbType.NVarChar, -1).Value = anterior ?? "";
                cmd.Parameters.Add("@Nuevo", SqlDbType.NVarChar, -1).Value = nuevo ?? "";
                cmd.Parameters.Add("@Actividad", SqlDbType.Int).Value = idActividad;
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("No se pudo guardar el detalle de la actividad.");
            }
        }

        private static int RegistrarAuditoriaEstado(SqlConnection conexion, SqlTransaction tx,
            int idAdmin, int? idColaborador, string nombre, string accion, int? idUsuarioAfectado)
        {
            const string sql = @"DECLARE @Tipo INT;
                SELECT @Tipo = MIN(id_tipo_accion)
                FROM dbo.tipos_accion
                WHERE tipo_accion = CASE
                    WHEN @EsEliminacion = 1 THEN 'Eliminación'
                    ELSE 'Cambio de estado'
                END
                AND categoria = 'Colaboradores';
                IF @Tipo IS NULL
                    THROW 51023, 'Falta el tipo de acción requerido en Colaboradores.', 1;
                INSERT INTO dbo.actividades
                    (detalle,id_usuario,id_tipo_accion,id_colaborador,id_usuario_afectado)
                VALUES (@Detalle,@Admin,@Tipo,@Colaborador,@Usuario);
                SELECT CONVERT(INT,SCOPE_IDENTITY());";
            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                string detalle = accion + " - " + nombre;
                cmd.Parameters.Add("@EsEliminacion", SqlDbType.Bit).Value =
                    accion.StartsWith("Eliminación definitiva", StringComparison.OrdinalIgnoreCase);
                cmd.Parameters.Add("@Detalle", SqlDbType.VarChar, 300).Value =
                    detalle.Length > 300 ? detalle.Substring(0, 300) : detalle;
                cmd.Parameters.Add("@Admin", SqlDbType.Int).Value = idAdmin;
                cmd.Parameters.Add("@Colaborador", SqlDbType.Int).Value =
                    (object)idColaborador ?? DBNull.Value;
                cmd.Parameters.Add("@Usuario", SqlDbType.Int).Value =
                    (object)idUsuarioAfectado ?? DBNull.Value;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Puede haber varias actividades si hay varios usuarios vinculados.
        // La notificación se enlaza con la primera actividad de la operación.
        private static int AuditarCambio(SqlConnection conexion, SqlTransaction tx,
            int idAdmin, int idColaborador, string accion, bool conservarReferencia)
        {
            string nombre;
            using (var cmd = new SqlCommand(
                "SELECT nombre FROM dbo.colaboradores WHERE id_colaborador=@Id", conexion, tx))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                nombre = Convert.ToString(cmd.ExecuteScalar()) ?? "Colaborador";
            }
            var usuarios = new List<int>();
            using (var cmd = new SqlCommand(
                "SELECT id_usuario FROM dbo.usuarios WHERE id_colaborador=@Id ORDER BY id_usuario", conexion, tx))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) usuarios.Add(r.GetInt32(0));
            }
            int? idActividad = null;
            if (usuarios.Count == 0)
                idActividad = RegistrarAuditoriaEstado(conexion, tx, idAdmin,
                    conservarReferencia ? (int?)idColaborador : null,
                    nombre + " (ID " + idColaborador + ")", accion, null);
            foreach (int usuario in usuarios)
            {
                int idActual = RegistrarAuditoriaEstado(conexion, tx, idAdmin,
                    conservarReferencia ? (int?)idColaborador : null,
                    nombre + " (ID " + idColaborador + ")", accion, usuario);
                if (!idActividad.HasValue) idActividad = idActual;
            }
            return idActividad.Value;
        }

        // BAJA Y ELIMINACIÓN DEFINITIVA: transacciones en la misma conexión.
        public static int ObtenerEstadoColaborador(int idColaborador)
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a la base de datos.");
                using (var cmd = new SqlCommand(
                    "SELECT id_estado_colaborador FROM dbo.colaboradores WHERE id_colaborador=@Id", conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                    object valor = cmd.ExecuteScalar();
                    return valor == null || valor == DBNull.Value ? 0 : Convert.ToInt32(valor);
                }
            }
        }

        // Validación centralizada: reutiliza la misma verificación del login.
        // Evita comparar un hash nuevo con el hash almacenado.
        private static void VerificarAdministrador(int idAdministrador, string contrasena)
        {
            if (idAdministrador <= 0 || string.IsNullOrWhiteSpace(contrasena))
                throw new UnauthorizedAccessException("Se requiere autorización administrativa.");

            string usuario;
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null)
                    throw new InvalidOperationException("No se pudo conectar a SQL Server.");
                using (var cmd = new SqlCommand(@"
                    SELECT u.nombre_usuario
                    FROM dbo.usuarios u
                    WHERE u.id_usuario=@Id AND u.id_rol=1
                      AND u.id_estado_usuario=1
                      AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta<=GETDATE())
                      AND (u.id_colaborador IS NULL OR EXISTS (
                           SELECT 1 FROM dbo.colaboradores c
                           WHERE c.id_colaborador=u.id_colaborador
                             AND c.id_estado_colaborador=1))", conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idAdministrador;
                    usuario = cmd.ExecuteScalar() as string;
                }
            }
            if (string.IsNullOrEmpty(usuario))
                throw new UnauthorizedAccessException("Administrador no autorizado.");

            ResultadoLogin resultado = ModelLogin.ValidarCredenciales(usuario, contrasena);
            if (!resultado.Exito || resultado.IdUsuario != idAdministrador || resultado.IdRol != 1)
                throw new UnauthorizedAccessException("Contraseña incorrecta o administrador no autorizado.");
        }

        // Baja con contraseña: autenticación y modificación en la misma transacción.
        public static bool DarDeBajaColaborador(int idColaborador, int idAdministrador, string contrasena)
        {
            if (idColaborador <= 0 || idAdministrador <= 0 || string.IsNullOrWhiteSpace(contrasena))
                throw new UnauthorizedAccessException("Se requiere autorización administrativa.");
            VerificarAdministrador(idAdministrador, contrasena);
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var tx = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Revalidar estado y rol dentro de la transacción.
                        using (var autorizacion = new SqlCommand(@"
                            SELECT COUNT(1) FROM dbo.usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_usuario=@Admin AND id_rol=1 AND id_estado_usuario=1
                              AND (bloqueado_hasta IS NULL OR bloqueado_hasta<=GETDATE())
                              AND (id_colaborador IS NULL OR EXISTS (
                                  SELECT 1 FROM dbo.colaboradores c
                                  WHERE c.id_colaborador=usuarios.id_colaborador
                                    AND c.id_estado_colaborador=1))", conexion, tx))
                        {
                            autorizacion.Parameters.Add("@Admin", SqlDbType.Int).Value = idAdministrador;
                            if (Convert.ToInt32(autorizacion.ExecuteScalar()) != 1)
                                throw new UnauthorizedAccessException("El administrador ya no está autorizado.");
                        }
                        using (var check = new SqlCommand(@"SELECT COUNT(1) FROM dbo.usuarios u
                            WHERE u.id_colaborador=@Id AND u.id_rol=1 AND u.id_estado_usuario=1
                              AND (SELECT COUNT(1) FROM dbo.usuarios a WHERE a.id_rol=1 AND a.id_estado_usuario=1
                                AND (a.id_colaborador IS NULL OR EXISTS(SELECT 1 FROM dbo.colaboradores ac
                                  WHERE ac.id_colaborador=a.id_colaborador AND ac.id_estado_colaborador=1))) <= 1", conexion, tx))
                        {
                            check.Parameters.AddWithValue("@Id", idColaborador);
                            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("No se puede dar de baja al último administrador activo.");
                        }
                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.colaboradores SET id_estado_colaborador=2, fecha_baja=GETDATE()
                            WHERE id_colaborador=@Id AND id_estado_colaborador=1", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("El colaborador no está activo.");
                        }
                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.usuarios SET id_estado_usuario=2
                            WHERE id_colaborador=@Id", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(@"
                            UPDATE s SET fin=GETDATE() FROM dbo.sesiones s
                            INNER JOIN dbo.usuarios u ON u.id_usuario=s.id_usuario
                            WHERE u.id_colaborador=@Id AND s.fin IS NULL", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            cmd.ExecuteNonQuery();
                        }
                        int idActividad = AuditarCambio(conexion, tx, idAdministrador,
                            idColaborador, "Baja autorizada", true);
                        NotificarColaborador(conexion, tx, idAdministrador, idColaborador,
                            ObtenerNombreColaborador(conexion, tx, idColaborador), "Baja", idActividad);
                        tx.Commit();
                        return true;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        // Reactiva solo al colaborador. La cuenta de usuario permanece desactivada.
        // Autorización y cambio se realizan en la misma transacción.
        public static bool ReactivarColaborador(int idColaborador, int idAdministrador, string contrasena)
        {
            if (idColaborador <= 0 || idAdministrador <= 0 || string.IsNullOrWhiteSpace(contrasena))
                throw new UnauthorizedAccessException("Se requiere la contraseña del administrador.");

            VerificarAdministrador(idAdministrador, contrasena);
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var tx = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Revalidar estado y rol dentro de la transacción.
                        using (var autorizacion = new SqlCommand(@"
                            SELECT COUNT(1) FROM dbo.usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_usuario=@Admin AND id_rol=1 AND id_estado_usuario=1
                              AND (bloqueado_hasta IS NULL OR bloqueado_hasta<=GETDATE())
                              AND (id_colaborador IS NULL OR EXISTS (
                                  SELECT 1 FROM dbo.colaboradores c
                                  WHERE c.id_colaborador=usuarios.id_colaborador
                                    AND c.id_estado_colaborador=1))", conexion, tx))
                        {
                            autorizacion.Parameters.Add("@Admin", SqlDbType.Int).Value = idAdministrador;
                            if (Convert.ToInt32(autorizacion.ExecuteScalar()) != 1)
                                throw new UnauthorizedAccessException("El administrador ya no está autorizado.");
                        }

                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.colaboradores
                            SET id_estado_colaborador=1, fecha_baja=NULL
                            WHERE id_colaborador=@Id AND id_estado_colaborador=2", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("El colaborador no existe o no está inactivo.");
                        }

                        int idActividad = AuditarCambio(conexion, tx, idAdministrador,
                            idColaborador, "Reactivación autorizada; cuenta permanece inactiva", true);
                        NotificarColaborador(conexion, tx, idAdministrador, idColaborador,
                            ObtenerNombreColaborador(conexion, tx, idColaborador), "Reactivación", idActividad);
                        tx.Commit();
                        return true;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static bool EliminarColaboradorDefinitivamente(int idColaborador, int idAdministrador, string contrasena)
        {
            // Verificar la identidad de la cuenta administradora actual en el modelo.
            if (idAdministrador <= 0 || string.IsNullOrWhiteSpace(contrasena))
                throw new UnauthorizedAccessException("Debe confirmar la contraseña del administrador.");

            string usuarioAdministrador;
            using (var conexionAdmin = DbConnectionHelper.GetConexion())
            {
                if (conexionAdmin == null) throw new Exception("No se pudo conectar a la base de datos.");
                using (var cmdAdmin = new SqlCommand(@"
                    SELECT nombre_usuario FROM dbo.usuarios
                    WHERE id_usuario=@Id AND id_rol=1 AND id_estado_usuario=1
                      AND (bloqueado_hasta IS NULL OR bloqueado_hasta<=GETDATE())
                      AND (id_colaborador IS NULL OR EXISTS(SELECT 1 FROM dbo.colaboradores c
                        WHERE c.id_colaborador=usuarios.id_colaborador AND c.id_estado_colaborador=1))", conexionAdmin))
                {
                    cmdAdmin.Parameters.Add("@Id", SqlDbType.Int).Value = idAdministrador;
                    usuarioAdministrador = cmdAdmin.ExecuteScalar() as string;
                }
            }
            if (string.IsNullOrEmpty(usuarioAdministrador))
                throw new UnauthorizedAccessException("La cuenta administradora no está autorizada.");

            ResultadoLogin validacion = ModelLogin.ValidarCredenciales(usuarioAdministrador, contrasena);
            if (!validacion.Exito || validacion.IdUsuario != idAdministrador || validacion.IdRol != 1)
                throw new UnauthorizedAccessException("Contraseña incorrecta o administrador no autorizado.");
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a la base de datos.");
                using (var tx = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (var cmd = new SqlCommand(@"
                            SELECT id_estado_colaborador
                            FROM dbo.colaboradores WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_colaborador=@Id", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            object estado = cmd.ExecuteScalar();
                            if (estado == null || Convert.ToInt32(estado) != 2)
                            {
                                tx.Rollback();
                                return false;
                            }
                        }
                        // Solo impide borrar si una cuenta del colaborador realizó acciones.
                        // id_colaborador en actividades representa al AFECTADO, no al actor.
                        using (var cmd = new SqlCommand(@"
                            SELECT COUNT(1)
                            FROM dbo.actividades a WITH (HOLDLOCK)
                            INNER JOIN dbo.usuarios u ON u.id_usuario = a.id_usuario
                            WHERE u.id_colaborador = @Id", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new InvalidOperationException(
                                    "No se puede eliminar: este colaborador realizó acciones " +
                                    "en Staffly que deben permanecer vinculadas a su identidad.");
                        }

                        // Se conserva la auditoría de acciones SOBRE el colaborador.
                        // El campo debe aceptar NULL para desvincular al afectado sin borrar eventos.
                        using (var cmd = new SqlCommand(@"
                            SELECT c.is_nullable
                            FROM sys.columns c
                            WHERE c.object_id = OBJECT_ID(N'dbo.actividades')
                              AND c.name = N'id_colaborador'", conexion, tx))
                        {
                            object permiteNull = cmd.ExecuteScalar();
                            if (permiteNull == null || !Convert.ToBoolean(permiteNull))
                                throw new InvalidOperationException(
                                    "La columna actividades.id_colaborador debe admitir NULL " +
                                    "para conservar el historial sin conservar el expediente. " +
                                    "No se eliminó ningún dato.");
                        }

                        // Registrar quién autorizó la eliminación antes de borrar el expediente.
                        // AuditarCambio(false) no vincula el evento nuevo al expediente eliminado.
                        AuditarCambio(conexion, tx, idAdministrador, idColaborador,
                            "Eliminación definitiva autorizada", false);

                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.actividades
                            SET id_colaborador = NULL
                            WHERE id_colaborador = @Id", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            cmd.ExecuteNonQuery();
                        }

                        // Desactivar y desvincular cuentas sin destruir sesiones ni auditoría.
                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.usuarios
                            SET id_estado_usuario = 2, id_colaborador = NULL
                            WHERE id_colaborador = @Id", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            cmd.ExecuteNonQuery();
                        }

                        // Eliminar documentos antes de sus registros padre.
                        using (var cmd = new SqlCommand(@"
                            DELETE df
                            FROM dbo.documentos_formacion df
                            INNER JOIN dbo.formaciones f ON f.id_formacion = df.id_formacion
                            WHERE f.id_colaborador = @Id;

                            DELETE dh
                            FROM dbo.documentos_habilidad dh
                            INNER JOIN dbo.habilidades_colaborador hc
                                ON hc.id_habilidad_colaborador = dh.id_habilidad_colaborador
                            WHERE hc.id_colaborador = @Id;", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            cmd.ExecuteNonQuery();
                        }

                        string[] tablas = {
                            "habilidades_colaborador", "competencias_colaborador", "referencias",
                            "experiencias", "formaciones"
                        };
                        foreach (string tabla in tablas)
                        {
                            using (var cmd = new SqlCommand(
                                "DELETE FROM dbo." + tabla + " WHERE id_colaborador=@Id", conexion, tx))
                            {
                                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        using (var cmd = new SqlCommand(
                            "DELETE FROM dbo.colaboradores WHERE id_colaborador=@Id AND id_estado_colaborador=2", conexion, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("No se pudo eliminar el colaborador.");
                        }
                        tx.Commit();
                        return true;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }


        // Fotografía y datos principales se auditan por separado.
        // Captura el estado de las listas antes/después, dentro de la misma transacción.
        private static Dictionary<string, DataTable> CapturarListas(
            SqlConnection conexion, SqlTransaction tx, int idColaborador)
        {
            var consultas = new Dictionary<string, string>
            {
                { "Formación", @"SELECT f.institucion, f.titulo, f.anio_inicio, f.anio_fin,
                    f.id_departamento, d.departamento AS nombre_departamento,
                    doc.nombre_archivo AS nombre_diploma,
                    doc.huella AS huella_diploma
                    FROM dbo.formaciones f
                    LEFT JOIN dbo.departamentos d ON d.id_departamento = f.id_departamento
                    OUTER APPLY (SELECT TOP (1) df.nombre_archivo,
                        CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', df.contenido), 2) AS huella
                        FROM dbo.documentos_formacion df
                        WHERE df.id_formacion=f.id_formacion
                        ORDER BY df.id_documento DESC) doc
                    WHERE f.id_colaborador=@Id" },
                { "Experiencia", @"SELECT e.cargo, e.institucion, e.anio_inicio, e.anio_fin
                    FROM dbo.experiencias e WHERE e.id_colaborador=@Id" },
                { "Habilidad", @"SELECT h.habilidad, hc.tipo_habilidad,
                    doc.nombre_archivo AS nombre_diploma,
                    doc.huella AS huella_diploma
                    FROM dbo.habilidades_colaborador hc
                    INNER JOIN dbo.habilidades h ON h.id_habilidad=hc.id_habilidad
                    OUTER APPLY (SELECT TOP (1) dh.nombre_archivo,
                        CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', dh.contenido), 2) AS huella
                        FROM dbo.documentos_habilidad dh
                        WHERE dh.id_habilidad_colaborador=hc.id_habilidad_colaborador
                        ORDER BY dh.id_documento DESC) doc
                    WHERE hc.id_colaborador=@Id" },
                { "Competencia", @"SELECT c.competencia, cc.id_dominio
                    FROM dbo.competencias_colaborador cc
                    INNER JOIN dbo.competencias c ON c.id_competencia=cc.id_competencia
                    WHERE cc.id_colaborador=@Id" },
                { "Referencia", @"SELECT r.nombre, r.telefono, r.id_tipo_referencia,
                    tr.tipo_referencia AS nombre_tipo_referencia
                    FROM dbo.referencias r
                    LEFT JOIN dbo.tipo_referencias tr
                        ON tr.id_tipo_referencia = r.id_tipo_referencia
                    WHERE r.id_colaborador=@Id" }
            };
            var resultado = new Dictionary<string, DataTable>();
            foreach (var consulta in consultas)
            {
                using (var cmd = new SqlCommand(consulta.Value, conexion, tx))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                    using (var adaptador = new SqlDataAdapter(cmd))
                    {
                        var tabla = new DataTable();
                        adaptador.Fill(tabla);
                        if (consulta.Key == "Competencia")
                            AgregarNombresDominio(conexion, tx, tabla);
                        resultado.Add(consulta.Key, tabla);
                    }
                }
            }
            return resultado;
        }

        // Obtiene el nombre visible del dominio sin asumir el nombre exacto
        // de la columna descriptiva en dbo.dominios.
        private static void AgregarNombresDominio(
            SqlConnection conexion, SqlTransaction tx, DataTable competencias)
        {
            competencias.Columns.Add("nombre_dominio", typeof(string));
            var nombres = new Dictionary<int, string>();
            foreach (DataRow fila in competencias.Rows)
            {
                if (fila["id_dominio"] == DBNull.Value)
                {
                    fila["nombre_dominio"] = "(sin dominio)";
                    continue;
                }

                int id = Convert.ToInt32(fila["id_dominio"]);
                if (!nombres.TryGetValue(id, out string nombre))
                {
                    nombre = "ID " + id;
                    using (var cmd = new SqlCommand(
                        "SELECT * FROM dbo.dominios WHERE id_dominio=@Id", conexion, tx))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        using (var lector = cmd.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                string[] columnas = {
                                    "dominio", "nivel_dominio", "nombre_dominio",
                                    "nivel", "nombre", "descripcion"
                                };
                                foreach (string columna in columnas)
                                {
                                    int indice = -1;
                                    for (int i = 0; i < lector.FieldCount; i++)
                                        if (string.Equals(lector.GetName(i), columna,
                                            StringComparison.OrdinalIgnoreCase))
                                        {
                                            indice = i;
                                            break;
                                        }
                                    if (indice >= 0 && !lector.IsDBNull(indice))
                                    {
                                        string texto = Convert.ToString(lector.GetValue(indice));
                                        if (!string.IsNullOrWhiteSpace(texto))
                                        {
                                            nombre = texto;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    nombres[id] = nombre;
                }
                fila["nombre_dominio"] = nombre;
            }
        }

        private static string Campo(DataRow fila, string nombre)
        {
            return fila[nombre] == DBNull.Value ? "" : Convert.ToString(fila[nombre]) ?? "";
        }

        private static string ClaveLista(string tipo, DataRow fila)
        {
            switch (tipo)
            {
                case "Formación": return Campo(fila, "institucion") + "\u001f" + Campo(fila, "titulo");
                case "Experiencia": return Campo(fila, "cargo") + "\u001f" + Campo(fila, "institucion");
                case "Habilidad": return Campo(fila, "habilidad");
                case "Competencia": return Campo(fila, "competencia");
                default: return Campo(fila, "nombre");
            }
        }

        // Texto breve para altas y bajas: evita repetir teléfonos, fechas y categorías.
        private static string DescripcionLista(string tipo, DataRow fila)
        {
            switch (tipo)
            {
                case "Formación": return Campo(fila, "titulo");
                case "Experiencia": return Campo(fila, "cargo") + " - " + Campo(fila, "institucion");
                case "Habilidad": return Campo(fila, "habilidad");
                case "Competencia": return Campo(fila, "competencia");
                default: return Campo(fila, "nombre");
            }
        }

        // En modificaciones se registra solamente cada dato que cambió.
        // El historial sigue guardándose en detalle_actividades, no en nuevas actividades.
        private static void CompararCampoLista(List<string> cambios, string campo,
            DataRow anterior, DataRow nuevo, string columna)
        {
            string a = Campo(anterior, columna);
            string n = Campo(nuevo, columna);
            if (!string.Equals(a, n, StringComparison.Ordinal))
                cambios.Add(campo + ": " + (a.Length == 0 ? "(vacío)" : a) +
                    " → " + (n.Length == 0 ? "(vacío)" : n));
        }

        private static void RegistrarModificacionesLista(List<string> cambios, string tipo,
            DataRow anterior, DataRow nuevo)
        {
            switch (tipo)
            {
                case "Referencia":
                    CompararCampoLista(cambios, "Teléfono de referencia", anterior, nuevo, "telefono");
                    CompararCampoLista(cambios, "Tipo de referencia", anterior, nuevo, "nombre_tipo_referencia");
                    break;
                case "Habilidad":
                    CompararCampoLista(cambios, "Nombre de habilidad", anterior, nuevo, "habilidad");
                    CompararCampoLista(cambios, "Tipo de habilidad", anterior, nuevo, "tipo_habilidad");
                    CompararDocumento(cambios, "habilidad", anterior, nuevo);
                    break;
                case "Competencia":
                    CompararCampoLista(cambios, "Nivel de dominio", anterior, nuevo, "nombre_dominio");
                    break;
                case "Formación":
                    CompararCampoLista(cambios, "Institución de formación", anterior, nuevo, "institucion");
                    CompararCampoLista(cambios, "Título de formación", anterior, nuevo, "titulo");
                    CompararDocumento(cambios, "formación", anterior, nuevo);
                    CompararCampoLista(cambios, "Año de inicio de formación", anterior, nuevo, "anio_inicio");
                    CompararCampoLista(cambios, "Año de fin de formación", anterior, nuevo, "anio_fin");
                    CompararCampoLista(cambios, "Departamento de formación", anterior, nuevo, "nombre_departamento");
                    break;
                case "Experiencia":
                    CompararCampoLista(cambios, "Cargo de experiencia", anterior, nuevo, "cargo");
                    CompararCampoLista(cambios, "Entidad de experiencia", anterior, nuevo, "institucion");
                    CompararCampoLista(cambios, "Año de inicio de experiencia", anterior, nuevo, "anio_inicio");
                    CompararCampoLista(cambios, "Año de fin de experiencia", anterior, nuevo, "anio_fin");
                    break;
            }
        }

        // Registrar tanto el nombre anterior como el nuevo del diploma.
        // Si el nombre no cambia pero se reemplaza el archivo, registrar el reemplazo.
        private static void CompararDocumento(List<string> cambios, string tipo,
            DataRow anterior, DataRow nuevo)
        {
            string a = Campo(anterior, "nombre_diploma");
            string n = Campo(nuevo, "nombre_diploma");
            if (!string.Equals(a, n, StringComparison.Ordinal))
                cambios.Add("Diploma de " + tipo + ": " +
                    (a.Length == 0 ? "(sin diploma)" : a) + " → " +
                    (n.Length == 0 ? "(sin diploma)" : n));
            else if (a.Length > 0 && !string.Equals(
                Campo(anterior, "huella_diploma"), Campo(nuevo, "huella_diploma"),
                StringComparison.Ordinal))
                cambios.Add("Archivo de diploma de " + tipo + ": " + a +
                    " → " + n + " (contenido reemplazado)");
        }

        // Una clave editable no debe convertir automáticamente una modificación
        // en una eliminación y un alta. Solo se empareja si no hay ambigüedad.
        private static int BuscarParejaUnica(string tipo, DataRow anterior,
            List<DataRow> anteriores, List<DataRow> nuevos)
        {
            string[] columnas = tipo == "Formación"
                ? new[] { "institucion", "titulo" }
                : tipo == "Experiencia"
                    ? new[] { "institucion", "cargo" }
                    : tipo == "Referencia"
                        ? new[] { "telefono" }
                        : tipo == "Habilidad"
                            ? new[] { "tipo_habilidad" }
                            : new[] { "id_dominio" };
            foreach (string columna in columnas)
            {
                string valor = Campo(anterior, columna);
                if (string.IsNullOrWhiteSpace(valor)) continue;
                int cantidadViejos = anteriores.FindAll(r => Campo(r, columna) == valor).Count;
                int indice = nuevos.FindIndex(r => Campo(r, columna) == valor);
                int cantidadNuevos = nuevos.FindAll(r => Campo(r, columna) == valor).Count;
                if (cantidadViejos == 1 && cantidadNuevos == 1) return indice;
            }
            // Un único elemento en ambos lados es una modificación inequívoca
            // dentro de esa categoría, incluso si cambian todos sus campos.
            return anteriores.Count == 1 && nuevos.Count == 1 ? 0 : -1;
        }

        private static string FirmaLista(DataRow fila)
        {
            var valores = new List<string>();
            foreach (DataColumn columna in fila.Table.Columns)
                valores.Add(Campo(fila, columna.ColumnName));
            return string.Join("\u001f", valores);
        }

        // Empareja primero filas idénticas. Luego, dentro de la misma clave lógica,
        // distingue modificaciones de altas/bajas; soporta elementos duplicados.
        private static List<string> CompararListas(
            Dictionary<string, DataTable> anteriores,
            Dictionary<string, DataTable> actuales)
        {
            var cambios = new List<string>();
            foreach (string tipo in actuales.Keys)
            {
                var viejos = new List<DataRow>();
                var nuevos = new List<DataRow>();
                if (anteriores.ContainsKey(tipo))
                    foreach (DataRow r in anteriores[tipo].Rows) viejos.Add(r);
                foreach (DataRow r in actuales[tipo].Rows) nuevos.Add(r);

                for (int i = viejos.Count - 1; i >= 0; i--)
                {
                    int j = nuevos.FindIndex(r => FirmaLista(r) == FirmaLista(viejos[i]));
                    if (j >= 0)
                    {
                        viejos.RemoveAt(i);
                        nuevos.RemoveAt(j);
                    }
                }

                for (int i = viejos.Count - 1; i >= 0; i--)
                {
                    int j = nuevos.FindIndex(r => ClaveLista(tipo, r) == ClaveLista(tipo, viejos[i]));
                    if (j >= 0)
                    {
                        RegistrarModificacionesLista(cambios, tipo, viejos[i], nuevos[j]);
                        viejos.RemoveAt(i);
                        nuevos.RemoveAt(j);
                    }
                }
                // Segundo intento: emparejar registros cuyas claves editables cambiaron.
                // No emparejar por orden cuando hay múltiples candidatos ambiguos.
                for (int i = viejos.Count - 1; i >= 0; i--)
                {
                    int j = BuscarParejaUnica(tipo, viejos[i], viejos, nuevos);
                    if (j >= 0)
                    {
                        RegistrarModificacionesLista(cambios, tipo, viejos[i], nuevos[j]);
                        viejos.RemoveAt(i);
                        nuevos.RemoveAt(j);
                    }
                }
                foreach (DataRow r in viejos)
                    cambios.Add(tipo + " eliminada: " + DescripcionLista(tipo, r));
                foreach (DataRow r in nuevos)
                    cambios.Add(tipo + " agregada: " + DescripcionLista(tipo, r));
            }
            return cambios;
        }

        // Las altas, bajas y modificaciones de las listas pertenecen a la misma actividad.
        private static void AuditarCambiosListas(
            SqlConnection conexion, SqlTransaction tx, int idActividad, List<string> cambios)
        {
            foreach (string cambio in cambios)
            {
                int separador = cambio.IndexOf(": ", StringComparison.Ordinal);
                if (separador < 0)
                    throw new InvalidOperationException("Formato de cambio inválido: " + cambio);

                string campo = cambio.Substring(0, separador);
                string valores = cambio.Substring(separador + 2);
                int flecha = valores.IndexOf(" → ", StringComparison.Ordinal);

                string anterior;
                string nuevo;
                if (flecha >= 0)
                {
                    anterior = valores.Substring(0, flecha);
                    nuevo = valores.Substring(flecha + 3);
                }
                else if (campo.EndsWith(" eliminada", StringComparison.OrdinalIgnoreCase))
                {
                    anterior = valores;
                    nuevo = "(eliminado)";
                }
                else
                {
                    anterior = "(sin valor)";
                    nuevo = valores;
                }

                GuardarFilaDetalle(conexion, tx, idActividad, campo, anterior, nuevo);
            }
        }

        // Registro/edición del expediente completo: una sola conexión y transacción.
        public static int GuardarExpediente(bool editar, int idColaborador, string nombre,
            string telefono, string correo, string dui, int cargo, string objetivo, byte[] foto,
            int departamento, int idUsuarioRegistro, DataTable formaciones, DataTable experiencias,
            DataTable habilidades, DataTable competencias, DataTable referencias,
            int estadoSolicitado = 0, int idAdministrador = 0, string claveAdministrador = null,
            DateTime? fechaNacimiento = null, DateTime? fechaInicioTrabajo = null)
        {
            if (fechaNacimiento.HasValue && fechaNacimiento.Value.Date > DateTime.Today)
                throw new ArgumentException("La fecha de nacimiento no puede ser futura.");
            if (fechaInicioTrabajo.HasValue && fechaNacimiento.HasValue &&
                fechaInicioTrabajo.Value.Date < fechaNacimiento.Value.Date)
                throw new ArgumentException("El inicio laboral no puede ser anterior al nacimiento.");
            bool autorizacionValidada = false;
            int estadoValidado = 0;
            if (editar && estadoSolicitado != 0)
            {
                if (estadoSolicitado != 1 && estadoSolicitado != 2)
                    throw new ArgumentException("Estado solicitado no válido.");
                // Se verifica antes de iniciar la transacción. Si el estado no cambió,
                // no se solicita contraseña ni se autentica de nuevo.
                estadoValidado = ObtenerEstadoColaborador(idColaborador);
                if (estadoValidado != estadoSolicitado)
                {
                    VerificarAdministrador(idAdministrador, claveAdministrador);
                    autorizacionValidada = true;
                }
            }
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new InvalidOperationException("No hay conexión SQL.");
                using (var tx = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Evitar que una cuenta inactiva o un colaborador dado de baja modifiquen datos.
                        using (var auth = new SqlCommand(@"SELECT COUNT(1) FROM dbo.usuarios u WITH (UPDLOCK,HOLDLOCK)
                            WHERE u.id_usuario=@U AND u.id_estado_usuario=1
                            AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta<=GETDATE())
                            AND (u.id_colaborador IS NULL OR EXISTS(SELECT 1 FROM dbo.colaboradores c
                                WHERE c.id_colaborador=u.id_colaborador AND c.id_estado_colaborador=1))", conexion, tx))
                        {
                            auth.Parameters.AddWithValue("@U", idUsuarioRegistro);
                            if (Convert.ToInt32(auth.ExecuteScalar()) != 1)
                                throw new UnauthorizedAccessException("La sesión ya no está autorizada.");
                        }
                        int estadoAnterior = 0;
                        bool cambiarEstado = false;
                        if (editar)
                        {
                            using (var estadoCmd = new SqlCommand(
                                "SELECT id_estado_colaborador FROM dbo.colaboradores WITH (UPDLOCK,HOLDLOCK) WHERE id_colaborador=@Id", conexion, tx))
                            {
                                estadoCmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                                object actual = estadoCmd.ExecuteScalar();
                                if (actual == null || actual == DBNull.Value)
                                    throw new InvalidOperationException("El colaborador no existe.");
                                estadoAnterior = Convert.ToInt32(actual);
                            }
                            cambiarEstado = estadoSolicitado != 0 && estadoSolicitado != estadoAnterior;
                            if (estadoSolicitado != 0 && estadoAnterior != estadoValidado)
                                throw new InvalidOperationException("El estado cambió mientras se editaba. Recargue el colaborador.");
                            if (cambiarEstado)
                            {
                                // Si cambió desde la validación inicial, se cancela por seguridad.
                                // También se revalidan los permisos del administrador dentro de la transacción.
                                if (!autorizacionValidada || idAdministrador <= 0 || string.IsNullOrWhiteSpace(claveAdministrador))
                                    throw new UnauthorizedAccessException("Se requiere autorización administrativa.");
                                using (var authAdmin = new SqlCommand(@"
                                    SELECT COUNT(1) FROM dbo.usuarios u WITH (UPDLOCK,HOLDLOCK)
                                    WHERE u.id_usuario=@Admin AND u.id_rol=1 AND u.id_estado_usuario=1
                                    AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta<=GETDATE())
                                    AND (u.id_colaborador IS NULL OR EXISTS(
                                        SELECT 1 FROM dbo.colaboradores c
                                        WHERE c.id_colaborador=u.id_colaborador AND c.id_estado_colaborador=1))", conexion, tx))
                                {
                                    authAdmin.Parameters.Add("@Admin", SqlDbType.Int).Value = idAdministrador;
                                    if (Convert.ToInt32(authAdmin.ExecuteScalar()) != 1)
                                        throw new UnauthorizedAccessException("El administrador ya no está autorizado.");
                                }
                                if (estadoSolicitado == 2)
                                {
                                    using (var ultimoAdmin = new SqlCommand(@"
                                        SELECT COUNT(1) FROM dbo.usuarios u
                                        WHERE u.id_colaborador=@Id AND u.id_rol=1 AND u.id_estado_usuario=1
                                        AND (SELECT COUNT(1) FROM dbo.usuarios a
                                             WHERE a.id_rol=1 AND a.id_estado_usuario=1
                                             AND (a.id_colaborador IS NULL OR EXISTS(
                                                 SELECT 1 FROM dbo.colaboradores c
                                                 WHERE c.id_colaborador=a.id_colaborador
                                                 AND c.id_estado_colaborador=1))) <= 1", conexion, tx))
                                    {
                                        ultimoAdmin.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                                        if (Convert.ToInt32(ultimoAdmin.ExecuteScalar()) > 0)
                                            throw new InvalidOperationException("No se puede dar de baja al último administrador activo.");
                                    }
                                }
                            }
                        }

                        var listasAntes = editar
                            ? CapturarListas(conexion, tx, idColaborador)
                            : new Dictionary<string, DataTable>();

                        List<string> cambios = editar
                            ? ObtenerCambiosPrincipales(conexion, tx, idColaborador, nombre,
                                telefono, correo, dui, cargo, objetivo, foto, departamento,
                                fechaNacimiento, fechaInicioTrabajo)
                            : new List<string>();

                        using (var cmd = new SqlCommand(editar ? @"UPDATE dbo.colaboradores SET
                            nombre=@N, telefono=@T, correo=@C, dui=@DUI, id_cargo=@Cargo,
                            objetivo=@O, id_departamento=@D,
                            fecha_nacimiento=COALESCE(@FN,fecha_nacimiento),
                            fecha_inicio_laboral=COALESCE(@FIT,fecha_inicio_laboral),
                            foto=COALESCE(@F,foto)
                            WHERE id_colaborador=@Id" : @"INSERT INTO dbo.colaboradores
                            (nombre,telefono,correo,dui,id_cargo,objetivo,foto,id_departamento,
                            id_estado_colaborador,id_usuario_registro,fecha_nacimiento,fecha_inicio_laboral)
                            VALUES(@N,@T,@C,@DUI,@Cargo,@O,@F,@D,1,@U,@FN,@FIT);
                            SELECT CAST(SCOPE_IDENTITY() AS int)", conexion, tx))
                        {
                            cmd.Parameters.AddWithValue("@N", nombre);
                            cmd.Parameters.AddWithValue("@T", telefono);
                            cmd.Parameters.AddWithValue("@C", correo);
                            cmd.Parameters.AddWithValue("@DUI", (object)dui ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Cargo", cargo);
                            cmd.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);
                            cmd.Parameters.Add("@F", SqlDbType.VarBinary, -1).Value = (object)foto ?? DBNull.Value;
                            cmd.Parameters.AddWithValue("@D", departamento);
                            cmd.Parameters.Add("@FN", SqlDbType.Date).Value = (object)fechaNacimiento?.Date ?? DBNull.Value;
                            cmd.Parameters.Add("@FIT", SqlDbType.Date).Value = (object)fechaInicioTrabajo?.Date ?? DBNull.Value;
                            cmd.Parameters.AddWithValue("@U", idUsuarioRegistro);
                            cmd.Parameters.AddWithValue("@Id", idColaborador);
                            if (editar)
                            {
                                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("No existe el colaborador.");
                            }
                            else idColaborador = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        // Recupera los diplomas anteriores antes de reemplazar las listas.
                        // La clave corresponde al contenido lógico de cada formación/habilidad.
                        var diplomasAnteriores = editar
                            ? CargarDocumentosAnteriores(conexion, tx, idColaborador)
                            : new Dictionary<string, List<DocumentoAdjunto>>();
                        if (editar)
                        {
                            foreach (string tabla in new[]{"habilidades_colaborador","competencias_colaborador",
                                "referencias","experiencias","formaciones"})
                                EjecutarSql(conexion, tx, "DELETE FROM dbo." + tabla + " WHERE id_colaborador=@Id",
                                    new SqlParameter("@Id", idColaborador));
                        }
                        foreach (DataRow r in formaciones.Rows)
                        {
                            int idFormacion = EjecutarInsertId(conexion, tx, @"INSERT INTO dbo.formaciones
                                (institucion,titulo,anio_inicio,anio_fin,id_departamento,id_colaborador)
                                OUTPUT INSERTED.id_formacion
                                VALUES(@I,@T,@AI,@AF,@D,@Id)",
                                new SqlParameter("@I", r["Institucion"]), new SqlParameter("@T", r["Titulo"]),
                                new SqlParameter("@AI", r["Inicio"]), new SqlParameter("@AF", r["Fin"]),
                                new SqlParameter("@D", r["Departamento"]), new SqlParameter("@Id", idColaborador));
                            GuardarDocumentosFila(conexion, tx, "documentos_formacion", "id_formacion",
                                idFormacion, r, ClaveFormacion(r), diplomasAnteriores);
                        }
                        foreach (DataRow r in experiencias.Rows)
                            EjecutarSql(conexion, tx, @"INSERT INTO dbo.experiencias
                                (cargo,institucion,anio_inicio,anio_fin,id_colaborador)
                                VALUES(@C,@E,@AI,@AF,@Id)", new SqlParameter("@C", r["Cargo"]),
                                new SqlParameter("@E", r["Entidad"]), new SqlParameter("@AI", r["Inicio"]),
                                new SqlParameter("@AF", r["Fin"]), new SqlParameter("@Id", idColaborador));
                        foreach (DataRow r in habilidades.Rows)
                        {
                            int id = ObtenerOCrearCatalogo(conexion, tx, "habilidades", "id_habilidad", "habilidad", Convert.ToString(r["Nombre"]));
                            string tipo = LeerTextoOpcional(r, "TipoHabilidad", "Tipo", "tipo_habilidad");
                            if (string.IsNullOrWhiteSpace(tipo)) tipo = null;
                            else if (string.Equals(tipo, "Técnica", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(tipo, "Tecnica", StringComparison.OrdinalIgnoreCase)) tipo = "Tecnica";
                            else if (string.Equals(tipo, "Blanda", StringComparison.OrdinalIgnoreCase)) tipo = "Blanda";
                            else throw new ArgumentException("Tipo de habilidad inválido: " + tipo);
                            int idHabilidadColaborador = EjecutarInsertId(conexion, tx,
                                @"INSERT INTO dbo.habilidades_colaborador(id_colaborador,id_habilidad,tipo_habilidad)
                                  OUTPUT INSERTED.id_habilidad_colaborador
                                  VALUES(@Id,@V,@Tipo)",
                                new SqlParameter("@Id", idColaborador), new SqlParameter("@V", id),
                                new SqlParameter("@Tipo", SqlDbType.VarChar, 10) { Value = (object)tipo ?? DBNull.Value });
                            GuardarDocumentosFila(conexion, tx, "documentos_habilidad", "id_habilidad_colaborador",
                                idHabilidadColaborador, r, "H|" + Convert.ToString(r["Nombre"]), diplomasAnteriores);
                        }
                        foreach (DataRow r in competencias.Rows)
                        {
                            int id = ObtenerOCrearCatalogo(conexion, tx, "competencias", "id_competencia", "competencia", Convert.ToString(r["Nombre"]));
                            EjecutarSql(conexion, tx, @"INSERT INTO dbo.competencias_colaborador
                                (id_colaborador,id_competencia,id_dominio) VALUES(@Id,@V,@D)",
                                new SqlParameter("@Id", idColaborador), new SqlParameter("@V", id),
                                new SqlParameter("@D", r["Dominio"]));
                        }
                        foreach (DataRow r in referencias.Rows)
                            EjecutarSql(conexion, tx, @"INSERT INTO dbo.referencias
                                (nombre,telefono,id_tipo_referencia,id_colaborador) VALUES(@N,@T,@Tipo,@Id)",
                                new SqlParameter("@N", r["Nombre"]), new SqlParameter("@T", r["Telefono"]),
                                new SqlParameter("@Tipo", r["Tipo"]), new SqlParameter("@Id", idColaborador));
                        if (cambiarEstado)
                        {
                            using (var estadoCmd = new SqlCommand(@"
                                UPDATE dbo.colaboradores
                                SET id_estado_colaborador=@Estado,
                                    fecha_baja=CASE WHEN @Estado=2 THEN GETDATE() ELSE NULL END
                                WHERE id_colaborador=@Id AND id_estado_colaborador=@Anterior", conexion, tx))
                            {
                                estadoCmd.Parameters.Add("@Estado", SqlDbType.Int).Value = estadoSolicitado;
                                estadoCmd.Parameters.Add("@Anterior", SqlDbType.Int).Value = estadoAnterior;
                                estadoCmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                                if (estadoCmd.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("No se pudo actualizar el estado.");
                            }
                            if (estadoSolicitado == 2)
                            {
                                EjecutarSql(conexion, tx,
                                    "UPDATE dbo.usuarios SET id_estado_usuario=2 WHERE id_colaborador=@Id",
                                    new SqlParameter("@Id", idColaborador));
                                EjecutarSql(conexion, tx, @"
                                    UPDATE s SET fin=GETDATE() FROM dbo.sesiones s
                                    INNER JOIN dbo.usuarios u ON u.id_usuario=s.id_usuario
                                    WHERE u.id_colaborador=@Id AND s.fin IS NULL",
                                    new SqlParameter("@Id", idColaborador));
                            }
                        }
                        var listasDespues = CapturarListas(conexion, tx, idColaborador);
                        var cambiosListas = CompararListas(listasAntes, listasDespues);
                        int idActividadPrincipal = RegistrarAuditoriaExpediente(
                            conexion, tx, idUsuarioRegistro, idColaborador, nombre, editar);
                        // DEBUG: diagnosticar los cambios detectados y su persistencia.
                        System.Diagnostics.Debug.WriteLine(
                            $"STAFFLY: Actividad #{idActividadPrincipal} | Colaborador #{idColaborador} | Editar: {editar}");
                        System.Diagnostics.Debug.WriteLine(
                            $"Cambios principales: {cambios.Count}");
                        System.Diagnostics.Debug.WriteLine(
                            $"Cambios en listas: {cambiosListas.Count}");

                        foreach (string cambio in cambios)
                            System.Diagnostics.Debug.WriteLine("CAMBIO PRINCIPAL: " + cambio);

                        foreach (string cambio in cambiosListas)
                            System.Diagnostics.Debug.WriteLine("CAMBIO EN LISTA: " + cambio);

                        if (editar)
                            RegistrarDetalleCambios(conexion, tx, idActividadPrincipal, cambios);

                        AuditarCambiosListas(conexion, tx, idActividadPrincipal, cambiosListas);

                        // La consulta se ejecuta en la misma transacción, antes del COMMIT.
                        using (var verificar = new SqlCommand(
                            @"SELECT COUNT(*) FROM dbo.detalle_actividades WHERE id_actividad = @Id",
                            conexion, tx))
                        {
                            verificar.Parameters.Add("@Id", SqlDbType.Int).Value = idActividadPrincipal;
                            int totalDetalles = Convert.ToInt32(verificar.ExecuteScalar());
                            System.Diagnostics.Debug.WriteLine(
                                $"STAFFLY: Detalles guardados = {totalDetalles}");

                            if (editar && cambios.Count + cambiosListas.Count > 0 && totalDetalles == 0)
                                throw new InvalidOperationException(
                                    "Se detectaron cambios, pero no se registraron en detalle_actividades.");
                        }

                        if (cambiarEstado)
                        {
                            GuardarFilaDetalle(conexion, tx, idActividadPrincipal,
                                "Estado del colaborador",
                                estadoAnterior == 1 ? "Activo" : "Inactivo",
                                estadoSolicitado == 1 ? "Activo" : "Inactivo");
                            int actividadEstado = AuditarCambio(conexion, tx, idAdministrador,
                                idColaborador,
                                estadoSolicitado == 1
                                    ? "Reactivación autorizada; cuenta permanece inactiva"
                                    : "Baja autorizada", true);
                            NotificarColaborador(conexion, tx, idAdministrador, idColaborador,
                                nombre, estadoSolicitado == 1 ? "Reactivación" : "Baja", actividadEstado);
                        }
                        NotificarColaborador(conexion, tx, idUsuarioRegistro, idColaborador,
                            nombre, editar ? "Actualización" : "Registro", idActividadPrincipal);
                        tx.Commit();
                        return idColaborador;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }
        private sealed class DocumentoAdjunto
        {
            public string Nombre;
            public string Mime;
            public byte[] Contenido;
        }

        private static string LeerTextoOpcional(DataRow fila, params string[] nombres)
        {
            foreach (string nombre in nombres)
                if (fila.Table.Columns.Contains(nombre) && fila[nombre] != DBNull.Value)
                    return Convert.ToString(fila[nombre]) ?? "";
            return "";
        }

        private static object LeerOpcional(DataRow fila, params string[] nombres)
        {
            foreach (string nombre in nombres)
                if (fila.Table.Columns.Contains(nombre)) return fila[nombre];
            return DBNull.Value;
        }

        private static string ClaveFormacion(DataRow fila)
        {
            string institucion = LeerTextoOpcional(fila, "Institucion", "institucion");
            string titulo = LeerTextoOpcional(fila, "Titulo", "titulo");
            return "F|" + institucion + "|" + titulo;
        }

        private static Dictionary<string, List<DocumentoAdjunto>> CargarDocumentosAnteriores(
            SqlConnection conexion, SqlTransaction tx, int idColaborador)
        {
            var resultado = new Dictionary<string, List<DocumentoAdjunto>>(StringComparer.OrdinalIgnoreCase);
            const string sql = @"SELECT 'F|' + f.institucion + '|' + f.titulo AS clave,
                       d.nombre_archivo, d.tipo_mime, d.contenido
                       FROM dbo.documentos_formacion d
                       INNER JOIN dbo.formaciones f ON f.id_formacion=d.id_formacion
                       WHERE f.id_colaborador=@Id
                       UNION ALL
                       SELECT 'H|' + h.habilidad AS clave,
                       d.nombre_archivo, d.tipo_mime, d.contenido
                       FROM dbo.documentos_habilidad d
                       INNER JOIN dbo.habilidades_colaborador hc
                           ON hc.id_habilidad_colaborador=d.id_habilidad_colaborador
                       INNER JOIN dbo.habilidades h ON h.id_habilidad=hc.id_habilidad
                       WHERE hc.id_colaborador=@Id";
            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idColaborador;
                using (var lector = cmd.ExecuteReader())
                    while (lector.Read())
                    {
                        string clave = lector.GetString(0);
                        if (!resultado.TryGetValue(clave, out var lista))
                        {
                            lista = new List<DocumentoAdjunto>();
                            resultado.Add(clave, lista);
                        }
                        lista.Add(new DocumentoAdjunto
                        {
                            Nombre = lector.GetString(1),
                            Mime = lector.GetString(2),
                            Contenido = (byte[])lector[3]
                        });
                    }
            }
            return resultado;
        }

        // Columnas opcionales del DataTable: DiplomaNombre, DiplomaMime, DiplomaContenido.
        // También acepta DocumentoNombre, DocumentoMime, DocumentoContenido.
        // Si no se envía un documento nuevo, conserva los existentes al editar.
        private static void GuardarDocumentosFila(SqlConnection conexion, SqlTransaction tx,
            string tabla, string columnaId, int idRegistro, DataRow fila, string clave,
            Dictionary<string, List<DocumentoAdjunto>> anteriores)
        {
            object bytes = LeerOpcional(fila, "Contenido", "DiplomaContenido", "DocumentoContenido", "contenido_documento");
            var documentos = new List<DocumentoAdjunto>();
            if (bytes != DBNull.Value && bytes != null)
            {
                if (!(bytes is byte[] contenido) || contenido.Length == 0)
                    throw new ArgumentException("El contenido del diploma debe ser un archivo binario no vacío.");
                string nombre = LeerTextoOpcional(fila, "Archivo", "DiplomaNombre", "DocumentoNombre", "nombre_archivo");
                string mime = LeerTextoOpcional(fila, "Mime", "DiplomaMime", "DocumentoMime", "tipo_mime");
                if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Falta el nombre del diploma.");
                if (string.IsNullOrWhiteSpace(mime)) mime = "application/octet-stream";
                documentos.Add(new DocumentoAdjunto { Nombre = nombre, Mime = mime, Contenido = contenido });
            }
            else if (anteriores.TryGetValue(clave, out var guardados))
            {
                documentos.AddRange(guardados);
                anteriores.Remove(clave);
            }
            foreach (var documento in documentos)
            {
                EjecutarSql(conexion, tx, "INSERT INTO dbo." + tabla +
                    " (" + columnaId + ",nombre_archivo,tipo_mime,contenido) VALUES(@Id,@Nombre,@Mime,@Contenido)",
                    new SqlParameter("@Id", SqlDbType.Int) { Value = idRegistro },
                    new SqlParameter("@Nombre", SqlDbType.NVarChar, 255) { Value = documento.Nombre },
                    new SqlParameter("@Mime", SqlDbType.VarChar, 100) { Value = documento.Mime },
                    new SqlParameter("@Contenido", SqlDbType.VarBinary, -1) { Value = documento.Contenido });
            }
        }

        private static int EjecutarInsertId(SqlConnection conexion, SqlTransaction tx,
            string sql, params SqlParameter[] parametros)
        {
            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.AddRange(parametros);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static void EjecutarSql(SqlConnection conexion, SqlTransaction tx, string sql, params SqlParameter[] parametros)
        {
            using (var cmd = new SqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.AddRange(parametros);
                cmd.ExecuteNonQuery();
            }
        }
        private static int ObtenerOCrearCatalogo(SqlConnection conexion, SqlTransaction tx,
            string tabla, string idCol, string nombreCol, string valor)
        {
            // Los identificadores son constantes internas, nunca provienen del usuario.
            using (var cmd = new SqlCommand("SELECT " + idCol + " FROM dbo." + tabla +
                " WITH (UPDLOCK,HOLDLOCK) WHERE " + nombreCol + "=@V", conexion, tx))
            {
                cmd.Parameters.AddWithValue("@V", valor);
                object existente = cmd.ExecuteScalar();
                if (existente != null && existente != DBNull.Value) return Convert.ToInt32(existente);
            }
            using (var cmd = new SqlCommand("INSERT INTO dbo." + tabla + "(" + nombreCol + ") OUTPUT INSERTED." + idCol +
                " VALUES(@V)", conexion, tx))
            {
                cmd.Parameters.AddWithValue("@V", valor);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

    }
}
