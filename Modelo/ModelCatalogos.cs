using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;

namespace Modelo
{
    public static class ModelCatalogos
    {
        private static (string Tabla, string Id, string Nombre, int Maximo) Datos(string tipo)
        {
            switch (tipo)
            {
                case "Cargos": return ("cargos", "id_cargo", "cargo", 80);
                case "Departamentos": return ("departamentos", "id_departamento", "departamento", 60);
                case "Habilidades": return ("habilidades", "id_habilidad", "habilidad", 60);
                case "Competencias": return ("competencias", "id_competencia", "competencia", 60);
                default: throw new ArgumentException("Catálogo no permitido.");
            }
        }

        public static DataTable Listar(string tipo)
        {
            var d = Datos(tipo);
            using (var cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null) throw new InvalidOperationException("No hay conexión SQL.");
                using (var da = new SqlDataAdapter("SELECT " + d.Id + " AS Id, " + d.Nombre + " AS Nombre FROM dbo." + d.Tabla + " ORDER BY " + d.Nombre, cn))
                {
                    var tabla = new DataTable(); da.Fill(tabla); return tabla;
                }
            }
        }

        public static void Guardar(string tipo, int id, string nombre, int actor)
        {
            var d = Datos(tipo);
            nombre = (nombre ?? "").Trim();
            if (nombre.Length < 2 || nombre.Length > d.Maximo)
                throw new ArgumentException("El nombre debe tener entre 2 y " + d.Maximo + " caracteres.");
            if (id < 0) throw new ArgumentException("Identificador inválido.");
            using (var cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null) throw new InvalidOperationException("No hay conexión SQL.");
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        Autorizar(cn, tx, actor);
                        string anterior = null;
                        if (id > 0)
                        {
                            using (var cmd = new SqlCommand("SELECT " + d.Nombre + " FROM dbo." + d.Tabla + " WITH (UPDLOCK,HOLDLOCK) WHERE " + d.Id + "=@Id", cn, tx))
                            {
                                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                                anterior = cmd.ExecuteScalar() as string;
                                if (anterior == null) throw new InvalidOperationException("El registro ya no existe.");
                            }
                            if (string.Equals(anterior, nombre, StringComparison.Ordinal)) { tx.Commit(); return; }
                        }
                        using (var check = new SqlCommand("SELECT COUNT(1) FROM dbo." + d.Tabla + " WITH (UPDLOCK,HOLDLOCK) WHERE " + d.Nombre + "=@Nombre AND (@Id=0 OR " + d.Id + "<>@Id)", cn, tx))
                        {
                            check.Parameters.Add("@Nombre", SqlDbType.VarChar, d.Maximo).Value = nombre;
                            check.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            if (Convert.ToInt32(check.ExecuteScalar()) > 0) throw new InvalidOperationException("Ya existe un registro con ese nombre.");
                        }
                        string sql = id == 0 ? "INSERT INTO dbo." + d.Tabla + " (" + d.Nombre + ") VALUES (@Nombre)" : "UPDATE dbo." + d.Tabla + " SET " + d.Nombre + "=@Nombre WHERE " + d.Id + "=@Id";
                        using (var cmd = new SqlCommand(sql, cn, tx))
                        {
                            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, d.Maximo).Value = nombre;
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("No se pudo guardar el catálogo.");
                        }
                        Auditar(cn, tx, actor, (id == 0 ? "Registro" : "Actualización") + " de " + tipo + ": " + (anterior == null ? nombre : anterior + " → " + nombre));
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static void Eliminar(string tipo, int id, int actor)
        {
            var d = Datos(tipo);
            if (id <= 0) throw new ArgumentException("Seleccione un registro.");
            using (var cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null) throw new InvalidOperationException("No hay conexión SQL.");
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        Autorizar(cn, tx, actor);
                        string anterior;
                        using (var cmd = new SqlCommand("SELECT " + d.Nombre + " FROM dbo." + d.Tabla + " WITH (UPDLOCK,HOLDLOCK) WHERE " + d.Id + "=@Id", cn, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            anterior = cmd.ExecuteScalar() as string;
                            if (anterior == null) throw new InvalidOperationException("El registro ya no existe.");
                        }
                        using (var cmd = new SqlCommand("DELETE FROM dbo." + d.Tabla + " WHERE " + d.Id + "=@Id", cn, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            cmd.ExecuteNonQuery();
                        }
                        Auditar(cn, tx, actor, "Eliminación de " + tipo + ": " + anterior);
                        tx.Commit();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        tx.Rollback();
                        throw new InvalidOperationException("No se puede eliminar: este registro está siendo utilizado por colaboradores u otros datos. Puede editar su nombre.", ex);
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        private static void Autorizar(SqlConnection cn, SqlTransaction tx, int actor)
        {
            using (var cmd = new SqlCommand(@"SELECT COUNT(1) FROM dbo.usuarios u WITH (UPDLOCK,HOLDLOCK)
                WHERE u.id_usuario=@Actor AND u.id_rol=1 AND u.id_estado_usuario=1
                AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta<=GETDATE())
                AND (u.id_colaborador IS NULL OR EXISTS
                  (SELECT 1 FROM dbo.colaboradores c WHERE c.id_colaborador=u.id_colaborador AND c.id_estado_colaborador=1))", cn, tx))
            {
                cmd.Parameters.Add("@Actor", SqlDbType.Int).Value = actor;
                if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                    throw new UnauthorizedAccessException("Solo un administrador activo puede gestionar catálogos.");
            }
        }

        private static void Auditar(SqlConnection cn, SqlTransaction tx, int actor, string detalle)
        {
            const string sql = @"DECLARE @Tipo INT;
                SELECT @Tipo=MIN(id_tipo_accion) FROM dbo.tipos_accion
                WHERE tipo_accion='Gestión de catálogos' AND categoria='Sistema';
                IF @Tipo IS NULL THROW 51051, 'Falta el tipo de acción Gestión de catálogos / Sistema.', 1;
                INSERT INTO dbo.actividades(detalle,id_usuario,id_tipo_accion,id_colaborador,id_usuario_afectado)
                VALUES (@Detalle,@Actor,@Tipo,NULL,NULL);";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.Add("@Detalle", SqlDbType.VarChar, 300).Value = detalle.Length > 300 ? detalle.Substring(0, 300) : detalle;
                cmd.Parameters.Add("@Actor", SqlDbType.Int).Value = actor;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
