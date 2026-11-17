using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Text;

namespace Modelo
{
    public static class ModelMiPerfil
    {
        private static SqlConnection Conexion()
        {
            var cn = DbConnectionHelper.GetConexion();
            if (cn == null) throw new InvalidOperationException("No hay conexión SQL.");
            if (cn.State != ConnectionState.Open) cn.Open();
            return cn;
        }

        // Catalogos propios de Mi Perfil; sin dependencia de ModelColaboradores.
        public static DataTable ObtenerDepartamentos()
        {
            using (var cn = Conexion())
            using (var da = new SqlDataAdapter(
                "SELECT id_departamento, departamento FROM dbo.departamentos ORDER BY departamento", cn))
            {
                var tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public static DataTable ObtenerCargos()
        {
            using (var cn = Conexion())
            using (var da = new SqlDataAdapter(
                "SELECT id_cargo, cargo FROM dbo.cargos ORDER BY cargo", cn))
            {
                var tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        private static object Nulo(object valor) => valor ?? DBNull.Value;

        private static int Colaborador(SqlConnection cn, SqlTransaction tx, int usuario)
        {
            using (var cmd = new SqlCommand(@"SELECT u.id_colaborador FROM dbo.usuarios u
                INNER JOIN dbo.colaboradores c ON c.id_colaborador=u.id_colaborador
                WHERE u.id_usuario=@U", cn, tx))
            {
                cmd.Parameters.Add("@U", SqlDbType.Int).Value = usuario;
                object id = cmd.ExecuteScalar();
                if (id == null || id == DBNull.Value)
                    throw new InvalidOperationException("Tu cuenta no tiene colaborador asociado. Vincúlalo desde Mi perfil.");
                return Convert.ToInt32(id);
            }
        }

        // Instantánea de los campos del expediente antes y después de cada operación.
        // Las claves incluyen el ID del registro para distinguir elementos repetidos.
        private static System.Collections.Generic.Dictionary<string, string> CapturarCambios(
            SqlConnection cn, SqlTransaction tx, int colaborador)
        {
            const string sql = @"
SELECT 'Datos personales' AS Seccion, CAST(c.id_colaborador AS VARCHAR(20)) AS Registro,
       v.Campo, v.Valor
FROM dbo.colaboradores c
LEFT JOIN dbo.departamentos d ON d.id_departamento=c.id_departamento
LEFT JOIN dbo.cargos ca ON ca.id_cargo=c.id_cargo
CROSS APPLY (VALUES
 (N'Nombre',CONVERT(NVARCHAR(MAX),c.nombre)),
 (N'Correo',CONVERT(NVARCHAR(MAX),c.correo)),
 (N'Teléfono',CONVERT(NVARCHAR(MAX),c.telefono)),
 (N'DUI',CONVERT(NVARCHAR(MAX),c.dui)),
 (N'Objetivo profesional',CONVERT(NVARCHAR(MAX),c.objetivo)),
 (N'Departamento',CONVERT(NVARCHAR(MAX),d.departamento)),
 (N'Cargo',CONVERT(NVARCHAR(MAX),ca.cargo)),
 (N'Fotografía',CONVERT(NVARCHAR(MAX),CONVERT(VARCHAR(64),HASHBYTES('SHA2_256',c.foto),2)))
) v(Campo,Valor) WHERE c.id_colaborador=@C
UNION ALL
SELECT 'Formación',CAST(f.id_formacion AS VARCHAR(20)),v.Campo,v.Valor
FROM dbo.formaciones f CROSS APPLY (VALUES
 (N'Institución',CONVERT(NVARCHAR(MAX),f.institucion)),
 (N'Título',CONVERT(NVARCHAR(MAX),f.titulo)),
 (N'Año inicio',CONVERT(NVARCHAR(MAX),f.anio_inicio)),
 (N'Año fin',CONVERT(NVARCHAR(MAX),f.anio_fin))
) v(Campo,Valor) WHERE f.id_colaborador=@C
UNION ALL
SELECT 'Diploma',CAST(f.id_formacion AS VARCHAR(20)),N'Archivo',CONVERT(NVARCHAR(MAX),d.nombre_archivo)
FROM dbo.formaciones f INNER JOIN dbo.documentos_formacion d ON d.id_formacion=f.id_formacion
WHERE f.id_colaborador=@C
UNION ALL
SELECT 'Experiencia',CAST(e.id_experiencia AS VARCHAR(20)),v.Campo,v.Valor
FROM dbo.experiencias e CROSS APPLY (VALUES
 (N'Cargo',CONVERT(NVARCHAR(MAX),e.cargo)),
 (N'Entidad',CONVERT(NVARCHAR(MAX),e.institucion)),
 (N'Año inicio',CONVERT(NVARCHAR(MAX),e.anio_inicio)),
 (N'Año fin',COALESCE(CONVERT(NVARCHAR(MAX),e.anio_fin),N'Actualidad')),
 (N'Descripción',CONVERT(NVARCHAR(MAX),e.descripcion))
) v(Campo,Valor) WHERE e.id_colaborador=@C
UNION ALL
SELECT 'Habilidad',CAST(hc.id_habilidad_colaborador AS VARCHAR(20)),v.Campo,v.Valor
FROM dbo.habilidades_colaborador hc
INNER JOIN dbo.habilidades h ON h.id_habilidad=hc.id_habilidad
CROSS APPLY (VALUES
 (N'Nombre',CONVERT(NVARCHAR(MAX),h.habilidad)),
 (N'Tipo',CONVERT(NVARCHAR(MAX),hc.tipo_habilidad))
) v(Campo,Valor) WHERE hc.id_colaborador=@C
UNION ALL
SELECT 'Certificado habilidad',CAST(hc.id_habilidad_colaborador AS VARCHAR(20)),N'Archivo',CONVERT(NVARCHAR(MAX),dh.nombre_archivo)
FROM dbo.habilidades_colaborador hc INNER JOIN dbo.documentos_habilidad dh
ON dh.id_habilidad_colaborador=hc.id_habilidad_colaborador WHERE hc.id_colaborador=@C
UNION ALL
SELECT 'Competencia',CAST(cc.id_competencia_colaborador AS VARCHAR(20)),v.Campo,v.Valor
FROM dbo.competencias_colaborador cc
INNER JOIN dbo.competencias co ON co.id_competencia=cc.id_competencia
INNER JOIN dbo.dominios dom ON dom.id_dominio=cc.id_dominio
CROSS APPLY (VALUES
 (N'Nombre',CONVERT(NVARCHAR(MAX),co.competencia)),
 (N'Dominio',CONVERT(NVARCHAR(MAX),dom.dominio))
) v(Campo,Valor) WHERE cc.id_colaborador=@C
UNION ALL
SELECT 'Referencia',CAST(r.id_referencia AS VARCHAR(20)),v.Campo,v.Valor
FROM dbo.referencias r
INNER JOIN dbo.tipo_referencias tr ON tr.id_tipo_referencia=r.id_tipo_referencia
CROSS APPLY (VALUES
 (N'Nombre',CONVERT(NVARCHAR(MAX),r.nombre)),
 (N'Teléfono',CONVERT(NVARCHAR(MAX),r.telefono)),
 (N'Tipo',CONVERT(NVARCHAR(MAX),tr.tipo_referencia))
) v(Campo,Valor) WHERE r.id_colaborador=@C";
            var datos = new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal);
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = colaborador;
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                    {
                        string seccion = rd.GetString(0);
                        string registro = rd.GetString(1);
                        string campo = rd.GetString(2);
                        string valor = rd.IsDBNull(3) ? "" : Convert.ToString(rd.GetValue(3));
                        datos[seccion + " #" + registro + " | " + campo] = valor;
                    }
            }
            return datos;
        }

        private static string TextoAuditoria(string valor, bool existe, bool fotografia)
        {
            if (!existe) return "(sin registro)";
            if (fotografia) return string.IsNullOrEmpty(valor) ? "(sin fotografía)" : "(fotografía registrada)";
            if (string.IsNullOrEmpty(valor)) return "(vacío)";
            return valor.Length <= 300 ? valor : valor.Substring(0, 297) + "...";
        }

        // Audita exclusivamente diferencias reales; no genera una actividad si
        // se pulsó Guardar sin modificar información.
        private static void Auditar(SqlConnection cn, SqlTransaction tx, int usuario,
            int colaborador, string detalle, string accion = "Actualización de perfil",
            System.Collections.Generic.Dictionary<string, string> antes = null,
            string campoExplicito = null, string anteriorExplicito = null, string nuevoExplicito = null)
        {
            var diferencias = new System.Collections.Generic.List<System.Tuple<string, string, string>>();
            if (antes != null)
            {
                var despues = CapturarCambios(cn, tx, colaborador);
                var claves = new System.Collections.Generic.SortedSet<string>(antes.Keys, StringComparer.Ordinal);
                claves.UnionWith(despues.Keys);
                foreach (string clave in claves)
                {
                    string anterior, nuevo;
                    bool existia = antes.TryGetValue(clave, out anterior);
                    bool existe = despues.TryGetValue(clave, out nuevo);
                    // En registros antiguos, el tipo vacío se mostraba como "Blanda" en Mi Perfil.
                    // Normalizarlo antes de comparar evita un falso cambio de (vacío) a Técnica.
                    bool esTipoHabilidad = clave.StartsWith("Habilidad #", StringComparison.Ordinal) &&
                        clave.EndsWith(" | Tipo", StringComparison.Ordinal);
                    if (esTipoHabilidad)
                    {
                        if (existia && string.IsNullOrWhiteSpace(anterior)) anterior = "Blanda";
                        if (existe && string.IsNullOrWhiteSpace(nuevo)) nuevo = "Blanda";
                        if (string.Equals(anterior, "Tecnica", StringComparison.OrdinalIgnoreCase)) anterior = "Técnica";
                        if (string.Equals(nuevo, "Tecnica", StringComparison.OrdinalIgnoreCase)) nuevo = "Técnica";
                    }
                    if (existia && existe && string.Equals(anterior, nuevo, StringComparison.Ordinal)) continue;
                    bool foto = clave.EndsWith(" | Fotografía", StringComparison.Ordinal);
                    string campoVisible = clave;
                    if (clave.StartsWith("Habilidad #", StringComparison.Ordinal))
                    {
                        int separador = clave.IndexOf(" | ", StringComparison.Ordinal);
                        if (separador > 0)
                        {
                            string identificador = clave.Substring(0, separador);
                            string nombreClave = identificador + " | Nombre";
                            string nombreHabilidad;
                            if ((despues.TryGetValue(nombreClave, out nombreHabilidad) ||
                                 antes.TryGetValue(nombreClave, out nombreHabilidad)) &&
                                !string.IsNullOrWhiteSpace(nombreHabilidad))
                                campoVisible = "Habilidad: " + nombreHabilidad + clave.Substring(separador);
                        }
                    }
                    diferencias.Add(System.Tuple.Create(
                        campoVisible.Length > 60 ? campoVisible.Substring(0, 60) : campoVisible,
                        TextoAuditoria(anterior, existia, foto),
                        TextoAuditoria(nuevo, existe, foto)));
                }
            }
            if (!string.IsNullOrEmpty(campoExplicito))
                diferencias.Add(System.Tuple.Create(campoExplicito,
                    anteriorExplicito ?? "(sin registro)", nuevoExplicito ?? "(vacío)"));
            if (diferencias.Count == 0) return;

            const string sql = @"DECLARE @Tipo INT;
                SELECT TOP (1) @Tipo = id_tipo_accion FROM dbo.tipos_accion
                WHERE tipo_accion=@Accion AND categoria='Sistema' ORDER BY id_tipo_accion;
                IF @Tipo IS NULL
                    SELECT TOP (1) @Tipo = id_tipo_accion FROM dbo.tipos_accion
                    WHERE tipo_accion='Actualización de perfil' AND categoria='Sistema'
                    ORDER BY id_tipo_accion;
                IF @Tipo IS NULL
                    SELECT TOP (1) @Tipo = id_tipo_accion FROM dbo.tipos_accion
                    WHERE tipo_accion='Actualización' AND categoria='Sistema'
                    ORDER BY id_tipo_accion;
                IF @Tipo IS NULL
                    THROW 51040, 'No existe Actualización de perfil en tipos_accion.', 1;
                INSERT INTO dbo.actividades
                    (detalle,id_usuario,id_tipo_accion,id_colaborador,id_usuario_afectado)
                OUTPUT INSERTED.id_actividad
                VALUES (@Detalle,@Usuario,@Tipo,@Colaborador,@Usuario);";
            int idActividad;
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                string mensaje = "Mi perfil | " + (detalle ?? "Modificación del perfil");
                if (mensaje.Length > 300) mensaje = mensaje.Substring(0, 300);
                cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 100).Value = accion;
                cmd.Parameters.Add("@Detalle", SqlDbType.VarChar, 300).Value = mensaje;
                cmd.Parameters.Add("@Usuario", SqlDbType.Int).Value = usuario;
                cmd.Parameters.Add("@Colaborador", SqlDbType.Int).Value = colaborador;
                idActividad = Convert.ToInt32(cmd.ExecuteScalar());
            }
            using (var cmd = new SqlCommand(@"INSERT INTO dbo.detalle_actividades
                (campo,valor_anterior,valor_nuevo,id_actividad)
                VALUES (@Campo,@Anterior,@Nuevo,@Actividad)", cn, tx))
            {
                var pCampo = cmd.Parameters.Add("@Campo", SqlDbType.VarChar, 60);
                var pAnterior = cmd.Parameters.Add("@Anterior", SqlDbType.VarChar, 300);
                var pNuevo = cmd.Parameters.Add("@Nuevo", SqlDbType.VarChar, 300);
                cmd.Parameters.Add("@Actividad", SqlDbType.Int).Value = idActividad;
                foreach (var cambio in diferencias)
                {
                    pCampo.Value = cambio.Item1;
                    pAnterior.Value = cambio.Item2.Length > 300 ? cambio.Item2.Substring(0, 300) : cambio.Item2;
                    pNuevo.Value = cambio.Item3.Length > 300 ? cambio.Item3.Substring(0, 300) : cambio.Item3;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable Obtener(int usuario)
        {
            using (var cn = Conexion())
            using (var da = new SqlDataAdapter(@"SELECT u.id_usuario, u.nombre_usuario,
                COALESCE(c.nombre,u.nombre) AS nombre,
                COALESCE(c.correo,u.correo) AS correo,
                c.telefono, c.dui, c.id_departamento, c.id_cargo, c.id_estado_colaborador, c.objetivo AS biografia, c.foto, c.fecha_nacimiento,
                u.id_colaborador, r.rol
                FROM dbo.usuarios u
                INNER JOIN dbo.roles r ON r.id_rol=u.id_rol
                LEFT JOIN dbo.colaboradores c ON c.id_colaborador=u.id_colaborador
                WHERE u.id_usuario=@U", cn))
            {
                da.SelectCommand.Parameters.Add("@U", SqlDbType.Int).Value = usuario;
                var dt = new DataTable(); da.Fill(dt);
                if (dt.Rows.Count != 1) throw new InvalidOperationException("Usuario autenticado no encontrado.");
                return dt;
            }
        }

        public static void GuardarDatosPerfil(int usuario, string nombre, string correo,
            string telefono, string objetivo, byte[] foto, bool reemplazar,
            string dui, int departamento, int cargo)
        {
            if (!Regex.IsMatch((dui ?? "").Trim(), @"^\d{8}-\d$"))
                throw new ArgumentException("El DUI debe tener formato 00000000-0.");
            if (departamento <= 0 || cargo <= 0)
                throw new ArgumentException("Seleccione departamento y cargo.");
            nombre = (nombre ?? "").Trim(); correo = (correo ?? "").Trim();
            telefono = (telefono ?? "").Trim(); objetivo = (objetivo ?? "").Trim();
            if (nombre.Length < 3 || nombre.Length > 100 ||
                !Regex.IsMatch(nombre, @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$"))
                throw new ArgumentException("Nombre inválido.");
            if (correo.Length > 120 || !Regex.IsMatch(correo, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                throw new ArgumentException("Correo inválido.");
            if (!Regex.IsMatch(telefono, @"^[267]\d{3}-\d{4}$"))
                throw new ArgumentException("Teléfono inválido.");
            if (objetivo.Length > 300) throw new ArgumentException("Objetivo demasiado largo.");
            if (reemplazar && (foto == null || foto.Length == 0 || foto.Length > 2 * 1024 * 1024))
                throw new ArgumentException("Fotografía inválida.");
            using (var cn = Conexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    using (var cmd = new SqlCommand(@"UPDATE dbo.colaboradores SET
                        nombre=@N, correo=@E, telefono=@T, objetivo=@O,
                        foto=CASE WHEN @R=1 THEN @F ELSE foto END,
                        dui=@D, id_departamento=@Depto, id_cargo=@Cargo
                        WHERE id_colaborador=@C
                        AND EXISTS(SELECT 1 FROM dbo.departamentos WHERE id_departamento=@Depto)
                        AND EXISTS(SELECT 1 FROM dbo.cargos WHERE id_cargo=@Cargo)", cn, tx))
                    {
                        cmd.Parameters.Add("@N", SqlDbType.VarChar, 120).Value = nombre;
                        cmd.Parameters.Add("@E", SqlDbType.VarChar, 120).Value = correo;
                        cmd.Parameters.Add("@T", SqlDbType.VarChar, 20).Value = telefono;
                        cmd.Parameters.Add("@O", SqlDbType.VarChar, 300).Value = string.IsNullOrEmpty(objetivo) ? (object)DBNull.Value : objetivo;
                        cmd.Parameters.Add("@R", SqlDbType.Bit).Value = reemplazar;
                        cmd.Parameters.Add("@F", SqlDbType.VarBinary, -1).Value = Nulo(foto);
                        cmd.Parameters.Add("@D", SqlDbType.VarChar, 10).Value = dui.Trim();
                        cmd.Parameters.Add("@Depto", SqlDbType.Int).Value = departamento;
                        cmd.Parameters.Add("@Cargo", SqlDbType.Int).Value = cargo;
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        if (cmd.ExecuteNonQuery() != 1) throw new ArgumentException("Colaborador, departamento o cargo inválido.");
                    }
                    Auditar(cn, tx, usuario, c, "Actualización de datos de expediente desde Mi perfil", antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static DataTable Referencias(int usuario)
        {
            using (var cn = Conexion())
            {
                int c = Colaborador(cn, null, usuario);
                using (var da = new SqlDataAdapter(@"SELECT id_referencia AS Id, nombre AS Nombre,
                    telefono AS Telefono, id_tipo_referencia AS Tipo FROM dbo.referencias
                    WHERE id_colaborador=@C ORDER BY id_referencia DESC", cn))
                {
                    da.SelectCommand.Parameters.Add("@C", SqlDbType.Int).Value = c;
                    var dt = new DataTable(); da.Fill(dt); return dt;
                }
            }
        }

        public static void GuardarReferencia(int usuario, string nombre, string telefono, int tipo)
        {
            nombre = (nombre ?? "").Trim(); telefono = (telefono ?? "").Trim();
            if (nombre.Length < 3 || nombre.Length > 100) throw new ArgumentException("Nombre de referencia inválido.");
            if (!Regex.IsMatch(telefono, @"^[267]\d{3}-\d{4}$")) throw new ArgumentException("Teléfono de referencia inválido.");
            if (tipo <= 0) throw new ArgumentException("Seleccione un tipo de referencia.");
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    using (var cmd = new SqlCommand(@"INSERT INTO dbo.referencias
                        (nombre, telefono, id_tipo_referencia, id_colaborador)
                        VALUES (@N,@T,@Tipo,@C)", cn, tx))
                    {
                        cmd.Parameters.Add("@N", SqlDbType.VarChar, 100).Value = nombre;
                        cmd.Parameters.Add("@T", SqlDbType.VarChar, 9).Value = telefono;
                        cmd.Parameters.Add("@Tipo", SqlDbType.Int).Value = tipo;
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        cmd.ExecuteNonQuery();
                    }
                    Auditar(cn, tx, usuario, c, "Referencia agregada desde Mi perfil", antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static void EliminarReferencia(int usuario, int id)
        {
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    using (var cmd = new SqlCommand(@"DELETE FROM dbo.referencias
                        WHERE id_referencia=@Id AND id_colaborador=@C", cn, tx))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Referencia no encontrada.");
                    }
                    Auditar(cn, tx, usuario, c, "Referencia eliminada desde Mi perfil", antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static DataTable ColaboradoresDisponibles(int usuario)
        {
            using (var cn = Conexion())
            using (var da = new SqlDataAdapter(@"SELECT c.id_colaborador AS Id,
                c.nombre + ' | ' + c.correo AS Nombre
                FROM dbo.colaboradores c
                WHERE NOT EXISTS (SELECT 1 FROM dbo.usuarios u WHERE u.id_colaborador=c.id_colaborador)
                ORDER BY c.nombre", cn))
            {
                var dt = new DataTable(); da.Fill(dt); return dt;
            }
        }

        public static void VincularColaborador(int usuario, int colaborador)
        {
            if (colaborador <= 0) throw new ArgumentException("Seleccione un colaborador válido.");
            using (var cn = Conexion())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    using (var cmd = new SqlCommand(@"SELECT r.rol, u.id_colaborador
                        FROM dbo.usuarios u INNER JOIN dbo.roles r ON r.id_rol=u.id_rol
                        WHERE u.id_usuario=@U", cn, tx))
                    {
                        cmd.Parameters.Add("@U", SqlDbType.Int).Value = usuario;
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read()) throw new InvalidOperationException("Usuario no encontrado.");
                            string rol = Convert.ToString(rd[0]);
                            if (!string.Equals(rol, "Administrador", StringComparison.OrdinalIgnoreCase))
                                throw new UnauthorizedAccessException("Solo un administrador puede vincular su cuenta desde Mi perfil. Solicite la vinculación a un administrador.");
                            if (!rd.IsDBNull(1)) throw new InvalidOperationException("La cuenta ya está vinculada.");
                        }
                    }
                    using (var cmd = new SqlCommand(@"UPDATE dbo.usuarios SET id_colaborador=@C
                        WHERE id_usuario=@U AND id_colaborador IS NULL
                          AND EXISTS(SELECT 1 FROM dbo.colaboradores WHERE id_colaborador=@C)
                          AND NOT EXISTS(SELECT 1 FROM dbo.usuarios WHERE id_colaborador=@C);", cn, tx))
                    {
                        cmd.Parameters.Add("@U", SqlDbType.Int).Value = usuario;
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = colaborador;
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("El colaborador no está disponible o la cuenta ya fue vinculada.");
                    }
                    Auditar(cn, tx, usuario, colaborador, "Vinculación de cuenta al colaborador #" + colaborador,
                        "Vinculación de colaborador", campoExplicito: "Colaborador vinculado",
                        nuevoExplicito: colaborador.ToString());
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static void GuardarDatos(int usuario, string nombre, string correo, string telefono, string biografia, byte[] foto, string mime, bool reemplazar)
        {
            nombre = (nombre ?? "").Trim(); correo = (correo ?? "").Trim();
            telefono = (telefono ?? "").Trim(); biografia = (biografia ?? "").Trim();
            if (nombre.Length < 3 || nombre.Length > 100 ||
                !Regex.IsMatch(nombre, @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$"))
                throw new ArgumentException("Nombre inválido (3 a 100 caracteres; solo letras y separadores válidos).");
            if (correo.Length > 120 || !Regex.IsMatch(correo, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                throw new ArgumentException("Correo inválido.");
            if (!Regex.IsMatch(telefono, @"^[267]\d{3}-\d{4}$"))
                throw new ArgumentException("Teléfono inválido. Use 7000-0000.");
            if (biografia.Length > 300) throw new ArgumentException("El objetivo profesional admite hasta 300 caracteres.");
            if (reemplazar && (foto == null || foto.Length == 0 || foto.Length > 2 * 1024 * 1024))
                throw new ArgumentException("Fotografía inválida o superior a 2 MB.");
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    using (var cmd = new SqlCommand(@"UPDATE dbo.colaboradores SET nombre=@N,correo=@E,
                        telefono=@T,objetivo=@O,
                        foto=CASE WHEN @R=1 THEN @F ELSE foto END
                        WHERE id_colaborador=@C", cn, tx))
                    {
                        cmd.Parameters.Add("@N", SqlDbType.VarChar, 120).Value = nombre;
                        cmd.Parameters.Add("@E", SqlDbType.VarChar, 120).Value = correo;
                        cmd.Parameters.Add("@T", SqlDbType.VarChar, 20).Value = telefono;
                        cmd.Parameters.Add("@O", SqlDbType.VarChar, 300).Value = string.IsNullOrWhiteSpace(biografia) ? (object)DBNull.Value : biografia;
                        cmd.Parameters.Add("@R", SqlDbType.Bit).Value = reemplazar;
                        cmd.Parameters.Add("@F", SqlDbType.VarBinary, -1).Value = Nulo(foto);
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Colaborador no encontrado.");
                    }
                    Auditar(cn, tx, usuario, c, "Actualización de datos personales del colaborador #" + c, antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static DataTable Listar(int usuario, string tipo)
        {
            string sql;
            switch (tipo)
            {
                case "Formaciones": sql = @"SELECT f.id_formacion AS Id, f.institucion AS Institucion,
                    f.titulo AS Titulo,f.anio_inicio AS Inicio,f.anio_fin AS Fin,
                    (SELECT TOP (1) d.nombre_archivo FROM dbo.documentos_formacion d
                    WHERE d.id_formacion=f.id_formacion ORDER BY d.id_documento DESC) AS Diploma
                    FROM dbo.formaciones f WHERE f.id_colaborador=@C ORDER BY f.anio_inicio DESC"; break;
                case "Experiencias": sql = @"SELECT e.id_experiencia AS Id,e.cargo AS Cargo,e.institucion AS Entidad,
                    e.anio_inicio AS Inicio,e.anio_fin AS Fin,e.descripcion AS Descripcion,
                    CAST(CASE WHEN e.id_experiencia = (SELECT MIN(e0.id_experiencia)
                         FROM dbo.experiencias e0 WHERE e0.id_colaborador=e.id_colaborador)
                         THEN 1 ELSE 0 END AS bit) AS EsAutomatica
                    FROM dbo.experiencias e
                    WHERE e.id_colaborador=@C ORDER BY e.anio_inicio DESC"; break;
                case "Habilidades": sql = @"SELECT hc.id_habilidad_colaborador AS Id,hc.id_habilidad AS IdCatalogo,
                    h.habilidad AS Nombre,hc.tipo_habilidad AS Tipo,
                    (SELECT TOP (1) dh.nombre_archivo FROM dbo.documentos_habilidad dh
                     WHERE dh.id_habilidad_colaborador=hc.id_habilidad_colaborador ORDER BY dh.id_documento DESC) AS Certificado
                    FROM dbo.habilidades_colaborador hc INNER JOIN dbo.habilidades h ON h.id_habilidad=hc.id_habilidad
                    WHERE hc.id_colaborador=@C ORDER BY h.habilidad"; break;
                case "Competencias": sql = @"SELECT cc.id_competencia_colaborador AS Id,cc.id_competencia AS IdCatalogo,
                    c.competencia AS Nombre,cc.id_dominio AS IdDominio,d.dominio AS Dominio
                    FROM dbo.competencias_colaborador cc
                    INNER JOIN dbo.competencias c ON c.id_competencia=cc.id_competencia
                    INNER JOIN dbo.dominios d ON d.id_dominio=cc.id_dominio
                    WHERE cc.id_colaborador=@C ORDER BY c.competencia"; break;
                default: throw new ArgumentException("Sección no permitida.");
            }
            using (var cn = Conexion())
            {
                int c = Colaborador(cn, null, usuario);
                using (var da = new SqlDataAdapter(sql, cn))
                {
                    da.SelectCommand.Parameters.Add("@C", SqlDbType.Int).Value = c;
                    var dt = new DataTable(); da.Fill(dt); return dt;
                }
            }
        }

        public static DataTable Catalogo(string tipo)
        {
            string sql;
            switch (tipo)
            {
                case "Habilidades": sql = "SELECT id_habilidad AS Id, habilidad AS Nombre FROM dbo.habilidades ORDER BY habilidad"; break;
                case "Competencias": sql = "SELECT id_competencia AS Id, competencia AS Nombre FROM dbo.competencias ORDER BY competencia"; break;
                case "Dominios": sql = "SELECT id_dominio AS Id, dominio AS Nombre FROM dbo.dominios ORDER BY id_dominio"; break;
                default: throw new ArgumentException("Catálogo no permitido.");
            }
            using (var cn = Conexion()) using (var da = new SqlDataAdapter(sql, cn))
            { var dt = new DataTable(); da.Fill(dt); return dt; }
        }

        // Crea una habilidad o competencia global solo si no existe.
        // La transacción serializable evita creaciones simultáneas duplicadas.
        private static string NormalizarNombreCatalogo(string texto)
        {
            string limpio = Regex.Replace((texto ?? "").Trim(), @"\s+", " ");
            string descompuesto = limpio.Normalize(NormalizationForm.FormD);
            var resultado = new StringBuilder();
            foreach (char letra in descompuesto)
                if (CharUnicodeInfo.GetUnicodeCategory(letra) != UnicodeCategory.NonSpacingMark)
                    resultado.Append(char.ToUpperInvariant(letra));
            return resultado.ToString().Normalize(NormalizationForm.FormC);
        }

        public static int CrearElementoCatalogo(int usuario, string tipo, string nombre)
        {
            if (tipo != "Habilidades" && tipo != "Competencias")
                throw new ArgumentException("Solo se pueden crear habilidades y competencias.");
            nombre = Regex.Replace((nombre ?? "").Trim(), @"\s+", " ");
            if (nombre.Length < 2 || nombre.Length > 100 ||
                !Regex.IsMatch(nombre, @"^[\p{L}\p{N}][\p{L}\p{N} .,'()&/+\-#]*$"))
                throw new ArgumentException("El nombre debe tener de 2 a 100 caracteres y no contener símbolos no permitidos.");

            string tabla = tipo == "Habilidades" ? "dbo.habilidades" : "dbo.competencias";
            string campo = tipo == "Habilidades" ? "habilidad" : "competencia";
            string clave = tipo == "Habilidades" ? "id_habilidad" : "id_competencia";
            using (var cn = Conexion())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    int colaborador = Colaborador(cn, tx, usuario);
                    using (var cmd = new SqlCommand(
                        "SELECT " + clave + ", " + campo + " FROM " + tabla + " WITH (TABLOCKX, HOLDLOCK)", cn, tx))
                    using (var lector = cmd.ExecuteReader())
                    {
                        string buscado = NormalizarNombreCatalogo(nombre);
                        while (lector.Read())
                        {
                            if (NormalizarNombreCatalogo(Convert.ToString(lector[1])) == buscado)
                            {
                                int existente = Convert.ToInt32(lector[0]);
                                lector.Close();
                                tx.Commit();
                                return existente;
                            }
                        }
                    }
                    int nuevo;
                    using (var cmd = new SqlCommand(
                        "INSERT INTO " + tabla + " (" + campo + ") OUTPUT INSERTED." + clave + " VALUES (@Nombre)", cn, tx))
                    {
                        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                        nuevo = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    Auditar(cn, tx, usuario, colaborador, "Creación de " + tipo + ": " + nombre,
                        campoExplicito: "Catálogo " + tipo, nuevoExplicito: nombre);
                    tx.Commit();
                    return nuevo;
                }
                catch { tx.Rollback(); throw; }
            }
        }

        private static void Anios(int inicio, int? fin, bool requiereFin)
        {
            if (inicio < 1950 || inicio > DateTime.Now.Year ||
                (requiereFin && !fin.HasValue) ||
                (fin.HasValue && (fin.Value < inicio || fin.Value > DateTime.Now.Year)))
                throw new ArgumentException(requiereFin ? "La formación requiere año de fin válido." : "Años de experiencia inválidos.");
        }

        // Validación de fechas en la capa de datos para impedir omisiones desde otros formularios.
        private static void ValidarNacimiento(SqlConnection cn, SqlTransaction tx, int colaborador, int anioInicio)
        {
            using (var cmd = new SqlCommand(
                "SELECT fecha_nacimiento FROM dbo.colaboradores WHERE id_colaborador=@C", cn, tx))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = colaborador;
                object fecha = cmd.ExecuteScalar();
                if (fecha != null && fecha != DBNull.Value)
                {
                    int nacimiento = Convert.ToDateTime(fecha).Year;
                    if (anioInicio < nacimiento)
                        throw new ArgumentException(
                            "El año de inicio no puede ser anterior al nacimiento del colaborador (" +
                            nacimiento + ").");
                }
            }
        }

        public static void GuardarFormacion(int usuario, int id, string institucion, string titulo, int inicio, int? fin, byte[] diploma, string archivo, string mime, bool cambiar)
        {
            institucion = (institucion ?? "").Trim(); titulo = (titulo ?? "").Trim();
            if (institucion.Length < 2 || institucion.Length > 120 || titulo.Length < 2 || titulo.Length > 120)
                throw new ArgumentException("Institución o título inválido (2 a 120 caracteres).");
            Anios(inicio, fin, true); // dbo.formaciones.anio_fin es NOT NULL en el esquema proporcionado.
            if (cambiar && (diploma == null || diploma.Length == 0 || diploma.Length > 5 * 1024 * 1024 || string.IsNullOrWhiteSpace(archivo)))
                throw new ArgumentException("Diploma inválido o superior a 5 MB.");
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    ValidarNacimiento(cn, tx, c, inicio);
                    if (id > 0)
                    {
                        using (var cmd = new SqlCommand(@"UPDATE dbo.formaciones SET institucion=@I,titulo=@T,
                            anio_inicio=@Inicio,anio_fin=@Fin WHERE id_formacion=@Id AND id_colaborador=@C", cn, tx))
                        {
                            cmd.Parameters.Add("@I", SqlDbType.VarChar, 120).Value = institucion;
                            cmd.Parameters.Add("@T", SqlDbType.VarChar, 120).Value = titulo;
                            cmd.Parameters.Add("@Inicio", SqlDbType.Int).Value = inicio;
                            cmd.Parameters.Add("@Fin", SqlDbType.Int).Value = fin.Value;
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Formación no encontrada.");
                        }
                    }
                    else
                    {
                        using (var cmd = new SqlCommand(@"INSERT INTO dbo.formaciones(institucion,titulo,anio_inicio,anio_fin,id_colaborador)
                            OUTPUT INSERTED.id_formacion VALUES(@I,@T,@Inicio,@Fin,@C)", cn, tx))
                        {
                            cmd.Parameters.Add("@I", SqlDbType.VarChar, 120).Value = institucion;
                            cmd.Parameters.Add("@T", SqlDbType.VarChar, 120).Value = titulo;
                            cmd.Parameters.Add("@Inicio", SqlDbType.Int).Value = inicio;
                            cmd.Parameters.Add("@Fin", SqlDbType.Int).Value = fin.Value;
                            cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                            id = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    if (cambiar)
                    {
                        using (var cmd = new SqlCommand(@"DELETE FROM dbo.documentos_formacion WHERE id_formacion=@Id;
                            INSERT INTO dbo.documentos_formacion(id_formacion,nombre_archivo,tipo_mime,contenido)
                            VALUES(@Id,@Nombre,@Mime,@Contenido)", cn, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 255).Value = System.IO.Path.GetFileName(archivo);
                            cmd.Parameters.Add("@Mime", SqlDbType.VarChar, 100).Value = mime ?? "application/octet-stream";
                            cmd.Parameters.Add("@Contenido", SqlDbType.VarBinary, -1).Value = diploma;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    Auditar(cn, tx, usuario, c, "Formación académica guardada" + (id > 0 ? " #" + id : ""), antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        // Solo permite editar la descripción de una experiencia automática vigente.
        // Comprueba tanto el propietario como la condición automática en SQL Server.
        public static void GuardarDescripcionExperiencia(int usuario, int id, string descripcion)
        {
            descripcion = (descripcion ?? "").Trim();
            if (id <= 0) throw new ArgumentException("Seleccione una experiencia guardada.");
            if (descripcion.Length > 500)
                throw new ArgumentException("La descripción no puede superar 500 caracteres.");
            using (var cn = Conexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    using (var check = new SqlCommand(@"SELECT CASE WHEN @Id = (SELECT MIN(e0.id_experiencia) FROM dbo.experiencias e0 WHERE e0.id_colaborador=@C) THEN 1 ELSE 0 END", cn, tx))
                    {
                        check.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        check.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                            throw new InvalidOperationException("El registro no corresponde a su experiencia automática actual.");
                    }
                    using (var cmd = new SqlCommand(@"UPDATE dbo.experiencias
                        SET descripcion=@Descripcion
                        WHERE id_experiencia=@Id AND id_colaborador=@C", cn, tx))
                    {
                        cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500).Value =
                            descripcion.Length == 0 ? (object)DBNull.Value : descripcion;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("No se pudo actualizar la descripción.");
                    }
                    Auditar(cn, tx, usuario, c, "Descripción de experiencia actualizada #" + id, antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static void GuardarExperiencia(int usuario, int id, string cargo, string entidad, int inicio, int? fin, string descripcion)
        {
            cargo = (cargo ?? "").Trim(); entidad = (entidad ?? "").Trim(); descripcion = (descripcion ?? "").Trim();
            if (descripcion.Length > 500) throw new ArgumentException("La descripción no puede superar 500 caracteres.");
            if (cargo.Length < 2 || cargo.Length > 80 || entidad.Length < 2 || entidad.Length > 120)
                throw new ArgumentException("Cargo o entidad inválidos.");
            Anios(inicio, fin, false);
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    ValidarNacimiento(cn, tx, c, inicio);
                    if (id > 0)
                    {
                        using (var check = new SqlCommand(@"SELECT CASE WHEN @Id = (SELECT MIN(e0.id_experiencia) FROM dbo.experiencias e0 WHERE e0.id_colaborador=@C) THEN 1 ELSE 0 END", cn, tx))
                        {
                            check.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            check.Parameters.Add("@C", SqlDbType.Int).Value = c;
                            if (Convert.ToInt32(check.ExecuteScalar()) == 1)
                                throw new InvalidOperationException("La experiencia laboral actual es automática. Edítela desde Colaboradores.");
                        }
                    }
                    string sql = id == 0
                        ? @"INSERT INTO dbo.experiencias(cargo,institucion,anio_inicio,anio_fin,descripcion,id_colaborador)
                            VALUES(@Cargo,@Entidad,@Inicio,@Fin,@Descripcion,@C)"
                        : @"UPDATE dbo.experiencias SET cargo=@Cargo,institucion=@Entidad,anio_inicio=@Inicio,
                            anio_fin=@Fin,descripcion=@Descripcion WHERE id_experiencia=@Id AND id_colaborador=@C";
                    using (var cmd = new SqlCommand(sql, cn, tx))
                    {
                        cmd.Parameters.Add("@Cargo", SqlDbType.VarChar, 80).Value = cargo;
                        cmd.Parameters.Add("@Entidad", SqlDbType.VarChar, 120).Value = entidad;
                        cmd.Parameters.Add("@Inicio", SqlDbType.Int).Value = inicio;
                        cmd.Parameters.Add("@Fin", SqlDbType.Int).Value = Nulo(fin);
                        cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(descripcion) ? (object)DBNull.Value : descripcion;
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("No se guardó la experiencia.");
                    }
                    Auditar(cn, tx, usuario, c, "Experiencia laboral guardada" + (id > 0 ? " #" + id : ""), antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }


        public static void GuardarHabilidadConCertificado(int usuario, int id, string clasificacion,
            byte[] certificado, string archivo, string mime)
        {
            if (id <= 0 || (clasificacion != "Blanda" && clasificacion != "Tecnica"))
                throw new ArgumentException("Seleccione una habilidad y su tipo.");
            if (certificado != null && (certificado.Length == 0 || certificado.Length > 5 * 1024 * 1024 ||
                string.IsNullOrWhiteSpace(archivo) || string.IsNullOrWhiteSpace(mime)))
                throw new ArgumentException("Certificado inválido o demasiado grande.");
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int colaborador = Colaborador(cn, tx, usuario);
                    var antes = CapturarCambios(cn, tx, colaborador);
                    int idRegistro;
                    using (var cmd = new SqlCommand(@"DECLARE @Registro INT;
                        SELECT @Registro=id_habilidad_colaborador FROM dbo.habilidades_colaborador WITH (UPDLOCK, HOLDLOCK)
                        WHERE id_colaborador=@C AND id_habilidad=@H;
                        IF @Registro IS NULL
                        BEGIN
                            INSERT INTO dbo.habilidades_colaborador(id_colaborador,id_habilidad,tipo_habilidad)
                            VALUES(@C,@H,@Tipo);
                            SET @Registro=CONVERT(INT,SCOPE_IDENTITY());
                        END
                        ELSE UPDATE dbo.habilidades_colaborador SET tipo_habilidad=@Tipo WHERE id_habilidad_colaborador=@Registro;
                        SELECT @Registro;", cn, tx))
                    {
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = colaborador;
                        cmd.Parameters.Add("@H", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = clasificacion;
                        idRegistro = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (certificado != null)
                    {
                        using (var cmd = new SqlCommand(@"DELETE FROM dbo.documentos_habilidad WHERE id_habilidad_colaborador=@Id;
                            INSERT INTO dbo.documentos_habilidad(id_habilidad_colaborador,nombre_archivo,tipo_mime,contenido)
                            VALUES(@Id,@Archivo,@Mime,@Contenido);", cn, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idRegistro;
                            cmd.Parameters.Add("@Archivo", SqlDbType.NVarChar, 255).Value = Path.GetFileName(archivo);
                            cmd.Parameters.Add("@Mime", SqlDbType.VarChar, 100).Value = mime;
                            cmd.Parameters.Add("@Contenido", SqlDbType.VarBinary, -1).Value = certificado;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    Auditar(cn, tx, usuario, colaborador, "Habilidad guardada", antes: antes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        // Cambia la habilidad asociada SOLO a este colaborador; no renombra el catálogo global.
        public static void ActualizarHabilidadPerfil(int usuario, int idRegistro, int nuevaHabilidad,
            string clasificacion, byte[] certificado, string archivo, string mime)
        {
            if (idRegistro <= 0 || nuevaHabilidad <= 0 ||
                (clasificacion != "Blanda" && clasificacion != "Tecnica"))
                throw new ArgumentException("Seleccione una habilidad y su tipo.");
            if (certificado != null && (certificado.Length == 0 || certificado.Length > 5 * 1024 * 1024 ||
                string.IsNullOrWhiteSpace(archivo) || string.IsNullOrWhiteSpace(mime)))
                throw new ArgumentException("Certificado inválido o demasiado grande.");
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int colaborador = Colaborador(cn, tx, usuario);
                    var antes = CapturarCambios(cn, tx, colaborador);
                    using (var cmd = new SqlCommand(@"IF EXISTS (
                            SELECT 1 FROM dbo.habilidades_colaborador
                            WHERE id_colaborador=@C AND id_habilidad=@H AND id_habilidad_colaborador<>@Registro)
                            THROW 51001, 'Esta habilidad ya está agregada a su perfil.', 1;
                        UPDATE dbo.habilidades_colaborador
                        SET id_habilidad=@H, tipo_habilidad=@Tipo
                        WHERE id_habilidad_colaborador=@Registro AND id_colaborador=@C;
                        SELECT @@ROWCOUNT;", cn, tx))
                    {
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = colaborador;
                        cmd.Parameters.Add("@Registro", SqlDbType.Int).Value = idRegistro;
                        cmd.Parameters.Add("@H", SqlDbType.Int).Value = nuevaHabilidad;
                        cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = clasificacion;
                        if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                            throw new InvalidOperationException("La habilidad no pertenece a este perfil.");
                    }
                    if (certificado != null)
                    {
                        using (var cmd = new SqlCommand(@"DELETE FROM dbo.documentos_habilidad
                            WHERE id_habilidad_colaborador=@Registro;
                            INSERT INTO dbo.documentos_habilidad
                            (id_habilidad_colaborador,nombre_archivo,tipo_mime,contenido)
                            VALUES(@Registro,@Archivo,@Mime,@Contenido);", cn, tx))
                        {
                            cmd.Parameters.Add("@Registro", SqlDbType.Int).Value = idRegistro;
                            cmd.Parameters.Add("@Archivo", SqlDbType.NVarChar, 255).Value = Path.GetFileName(archivo);
                            cmd.Parameters.Add("@Mime", SqlDbType.VarChar, 100).Value = mime;
                            cmd.Parameters.Add("@Contenido", SqlDbType.VarBinary, -1).Value = certificado;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    Auditar(cn, tx, usuario, colaborador, "Habilidad actualizada", antes: antes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static byte[] ObtenerCertificadoHabilidad(int usuario, int id, out string nombre)
        {
            using (var cn = Conexion())
            {
                int colaborador = Colaborador(cn, null, usuario);
                using (var cmd = new SqlCommand(@"SELECT TOP (1) dh.nombre_archivo,dh.contenido
                    FROM dbo.documentos_habilidad dh
                    INNER JOIN dbo.habilidades_colaborador hc ON hc.id_habilidad_colaborador=dh.id_habilidad_colaborador
                    WHERE hc.id_habilidad_colaborador=@Id AND hc.id_colaborador=@C
                    ORDER BY dh.id_documento DESC", cn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@C", SqlDbType.Int).Value = colaborador;
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException("No se encontró el certificado de esta habilidad.");
                        nombre = rd.GetString(0);
                        return (byte[])rd[1];
                    }
                }
            }
        }

        public static void GuardarCatalogo(int usuario, string tipo, int id, string clasificacion, int dominio)
        {
            if (id <= 0) throw new ArgumentException("Seleccione un elemento.");
            if (tipo != "Habilidades" && tipo != "Competencias") throw new ArgumentException("Catálogo inválido.");
            if (tipo == "Habilidades" && clasificacion != "Blanda" && clasificacion != "Tecnica")
                throw new ArgumentException("Seleccione el tipo de habilidad.");
            if (tipo == "Competencias" && dominio <= 0) throw new ArgumentException("Seleccione un dominio.");
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    string sql = tipo == "Habilidades"
                        ? @"IF EXISTS(SELECT 1 FROM dbo.habilidades_colaborador WHERE id_colaborador=@C AND id_habilidad=@Id)
                            UPDATE dbo.habilidades_colaborador SET tipo_habilidad=@Tipo WHERE id_colaborador=@C AND id_habilidad=@Id
                            ELSE INSERT INTO dbo.habilidades_colaborador(id_colaborador,id_habilidad,tipo_habilidad) VALUES(@C,@Id,@Tipo)"
                        : @"IF EXISTS(SELECT 1 FROM dbo.competencias_colaborador WHERE id_colaborador=@C AND id_competencia=@Id)
                            UPDATE dbo.competencias_colaborador SET id_dominio=@Dominio WHERE id_colaborador=@C AND id_competencia=@Id
                            ELSE INSERT INTO dbo.competencias_colaborador(id_colaborador,id_competencia,id_dominio) VALUES(@C,@Id,@Dominio)";
                    using (var cmd = new SqlCommand(sql, cn, tx))
                    {
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = Nulo(clasificacion);
                        cmd.Parameters.Add("@Dominio", SqlDbType.Int).Value = dominio;
                        cmd.ExecuteNonQuery();
                    }
                    Auditar(cn, tx, usuario, c, "Actualización de " + tipo + " (catálogo #" + id + ")", antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static void Eliminar(int usuario, string tipo, int id)
        {
            if (id <= 0) throw new ArgumentException("Seleccione un registro.");
            string sql;
            switch (tipo)
            {
                case "Formaciones": sql = "DELETE FROM dbo.formaciones WHERE id_formacion=@Id AND id_colaborador=@C"; break;
                case "Experiencias": sql = "DELETE FROM dbo.experiencias WHERE id_experiencia=@Id AND id_colaborador=@C"; break;
                case "Habilidades": sql = "DELETE FROM dbo.habilidades_colaborador WHERE id_habilidad_colaborador=@Id AND id_colaborador=@C"; break;
                case "Competencias": sql = "DELETE FROM dbo.competencias_colaborador WHERE id_competencia_colaborador=@Id AND id_colaborador=@C"; break;
                default: throw new ArgumentException("Tipo inválido.");
            }
            using (var cn = Conexion()) using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    if (tipo == "Experiencias")
                    {
                        using (var check = new SqlCommand(@"SELECT CASE WHEN @Id = (SELECT MIN(e0.id_experiencia) FROM dbo.experiencias e0 WHERE e0.id_colaborador=@C) THEN 1 ELSE 0 END", cn, tx))
                        {
                            check.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            check.Parameters.Add("@C", SqlDbType.Int).Value = c;
                            if (Convert.ToInt32(check.ExecuteScalar()) == 1)
                                throw new InvalidOperationException("No se puede eliminar la experiencia automática del cargo actual.");
                        }
                    }
                    using (var cmd = new SqlCommand(sql, cn, tx))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Registro no encontrado.");
                    }
                    Auditar(cn, tx, usuario, c, "Eliminación de " + tipo + " #" + id, antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static byte[] ObtenerDiploma(int usuario, int id, out string nombre)
        {
            using (var cn = Conexion())
            {
                int c = Colaborador(cn, null, usuario);
                using (var cmd = new SqlCommand(@"SELECT TOP (1) d.nombre_archivo,d.contenido
                    FROM dbo.documentos_formacion d INNER JOIN dbo.formaciones f ON f.id_formacion=d.id_formacion
                    WHERE f.id_formacion=@Id AND f.id_colaborador=@C ORDER BY d.id_documento DESC", cn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@C", SqlDbType.Int).Value = c;
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException("La formación no tiene diploma.");
                        nombre = rd.GetString(0); return (byte[])rd[1];
                    }
                }
            }
        }

        public static void ActualizarReferencia(int usuario, int id, string nombre, string telefono, int tipo)
        {
            nombre = (nombre ?? "").Trim();
            telefono = (telefono ?? "").Trim();
            if (id <= 0) throw new ArgumentException("Seleccione una referencia.");
            if (nombre.Length < 3 || nombre.Length > 100)
                throw new ArgumentException("El nombre debe tener entre 3 y 100 caracteres.");
            if (!Regex.IsMatch(telefono, @"^[267]\d{3}-\d{4}$"))
                throw new ArgumentException("El teléfono debe tener formato 7000-0000 y comenzar con 2, 6 o 7.");
            if (tipo <= 0) throw new ArgumentException("Seleccione un tipo de referencia.");

            using (var cn = Conexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    using (var cmd = new SqlCommand(@"UPDATE dbo.referencias
                        SET nombre=@Nombre, telefono=@Telefono, id_tipo_referencia=@Tipo
                        WHERE id_referencia=@Id AND id_colaborador=@Colaborador", cn, tx))
                    {
                        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                        cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 9).Value = telefono;
                        cmd.Parameters.Add("@Tipo", SqlDbType.Int).Value = tipo;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Colaborador", SqlDbType.Int).Value = c;
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("Referencia no encontrada en su perfil.");
                    }
                    Auditar(cn, tx, usuario, c, "Referencia actualizada desde Mi perfil #" + id, antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static void ActualizarCompetencia(int usuario, int id, int idCompetencia, int idDominio)
        {
            if (id <= 0 || idCompetencia <= 0 || idDominio <= 0)
                throw new ArgumentException("Seleccione una competencia y un dominio válidos.");
            using (var cn = Conexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int c = Colaborador(cn, tx, usuario);
                    var estadoAntes = CapturarCambios(cn, tx, c);
                    using (var cmd = new SqlCommand(@"UPDATE dbo.competencias_colaborador
                        SET id_competencia=@Competencia, id_dominio=@Dominio
                        WHERE id_competencia_colaborador=@Id AND id_colaborador=@Colaborador
                          AND EXISTS (SELECT 1 FROM dbo.competencias WHERE id_competencia=@Competencia)
                          AND EXISTS (SELECT 1 FROM dbo.dominios WHERE id_dominio=@Dominio)
                          AND NOT EXISTS (SELECT 1 FROM dbo.competencias_colaborador
                              WHERE id_colaborador=@Colaborador AND id_competencia=@Competencia
                                AND id_competencia_colaborador<>@Id)", cn, tx))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Competencia", SqlDbType.Int).Value = idCompetencia;
                        cmd.Parameters.Add("@Dominio", SqlDbType.Int).Value = idDominio;
                        cmd.Parameters.Add("@Colaborador", SqlDbType.Int).Value = c;
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("Competencia no encontrada, inválida o duplicada.");
                    }
                    Auditar(cn, tx, usuario, c, "Competencia actualizada desde Mi perfil #" + id, antes: estadoAntes);
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

    }
}
