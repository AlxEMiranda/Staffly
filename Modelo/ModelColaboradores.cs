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
        // Búsqueda general por datos personales, cargo, departamento y hoja de vida.
        public static DataTable ObtenerColaboradores(string filtro = "", int idDepto = 0, int idEstado = 0)
        {
            string query = @"SELECT c.id_colaborador, c.nombre, c.correo, cat.cargo, c.telefono,
                    c.fecha_ingreso, d.departamento, ec.estado_colaborador,
                    c.id_departamento, c.id_estado_colaborador
                FROM colaboradores c
                INNER JOIN departamentos d ON c.id_departamento = d.id_departamento
                INNER JOIN estado_colaboradores ec ON c.id_estado_colaborador = ec.id_estado_colaborador
                LEFT JOIN cargos cat ON c.id_cargo = cat.id_cargo
                WHERE (
                    @Filtro = ''
                    OR c.nombre LIKE '%' + @Filtro + '%'
                    OR c.correo LIKE '%' + @Filtro + '%'
                    OR c.telefono LIKE '%' + @Filtro + '%'
                    OR cat.cargo LIKE '%' + @Filtro + '%'
                    OR d.departamento LIKE '%' + @Filtro + '%'
                    OR c.objetivo LIKE '%' + @Filtro + '%'
                    OR EXISTS (
                        SELECT 1 FROM habilidades_colaborador hc
                        INNER JOIN habilidades h ON hc.id_habilidad = h.id_habilidad
                        WHERE hc.id_colaborador = c.id_colaborador
                          AND h.habilidad LIKE '%' + @Filtro + '%'
                    )
                    OR EXISTS (
                        SELECT 1 FROM competencias_colaborador cc
                        INNER JOIN competencias co ON cc.id_competencia = co.id_competencia
                        WHERE cc.id_colaborador = c.id_colaborador
                          AND co.competencia LIKE '%' + @Filtro + '%'
                    )
                    OR EXISTS (
                        SELECT 1 FROM experiencias ex
                        WHERE ex.id_colaborador = c.id_colaborador
                          AND (ex.cargo LIKE '%' + @Filtro + '%'
                               OR ex.institucion LIKE '%' + @Filtro + '%')
                    )
                    OR EXISTS (
                        SELECT 1 FROM formaciones f
                        WHERE f.id_colaborador = c.id_colaborador
                          AND (f.titulo LIKE '%' + @Filtro + '%'
                               OR f.institucion LIKE '%' + @Filtro + '%')
                    )
                )
                AND (@IdDepto = 0 OR c.id_departamento = @IdDepto)
                AND (@IdEstado = 0 OR c.id_estado_colaborador = @IdEstado)
                ORDER BY c.fecha_ingreso DESC";

            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null)
                    throw new Exception("No se pudo establecer conexión con SQL Server.");

                using (var cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.Add("@Filtro", SqlDbType.NVarChar, 250).Value =
                        (filtro ?? "").Trim();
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
                                c.id_estado_colaborador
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
            string q = "SELECT institucion, titulo, anio_inicio, anio_fin, id_departamento FROM formaciones WHERE id_colaborador=@Id";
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

        public static DataTable ObtenerHabilidadesPorColaborador(int id)
        {
            string q = "SELECT h.habilidad FROM habilidades_colaborador hc JOIN habilidades h ON hc.id_habilidad=h.id_habilidad WHERE hc.id_colaborador=@Id";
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

        // REGISTRO Y ACTUALIZACIÓN
        public static int RegistrarColaboradorPrincipal(
            string nombre, string telefono, string correo, string dui,
            int idCargo, string objetivo, byte[] foto, int idDepto, int idEstado, int idUserReg)
        {
            try
            {
                string query = @"INSERT INTO colaboradores 
                                (nombre, telefono, correo, dui, id_cargo, objetivo, foto, fecha_ingreso, id_departamento, id_estado_colaborador, id_usuario_registro) 
                                VALUES (@N,@T,@C,@DUI,@IC,@O,@F,GETDATE(),@D,@E,@U); SELECT SCOPE_IDENTITY();";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return -1;
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@N", nombre);
                        cmd.Parameters.AddWithValue("@T", telefono);
                        cmd.Parameters.AddWithValue("@C", correo);
                        cmd.Parameters.AddWithValue("@DUI", (object)dui ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IC", idCargo > 0 ? (object)idCargo : DBNull.Value);
                        cmd.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);
                        // Tipo explícito: un DBNull sin tipo se envía como nvarchar y choca con la columna IMAGE
                        cmd.Parameters.Add("@F", SqlDbType.VarBinary, -1).Value = (object)foto ?? DBNull.Value;
                        cmd.Parameters.AddWithValue("@D", idDepto);
                        cmd.Parameters.AddWithValue("@E", idEstado);
                        cmd.Parameters.AddWithValue("@U", idUserReg);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al registrar: " + ex.Message); }
        }

        public static bool ActualizarColaboradorPrincipal(
            int idColaborador, string nombre, string telefono, string correo, string dui,
            int idCargo, string objetivo, byte[] foto, int idDepto, int idEstado)
        {
            try
            {
                // Si no se eligió una foto nueva, no se toca la columna foto (conserva la actual)
                string setFoto = foto != null ? "foto=@F, " : "";
                string query = @"UPDATE colaboradores SET
                                nombre=@N, telefono=@T, correo=@C, dui=@DUI, id_cargo=@IC,
                                objetivo=@O, " + setFoto + @"id_departamento=@D,
                                id_estado_colaborador=@E WHERE id_colaborador=@Id";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Id", idColaborador);
                        cmd.Parameters.AddWithValue("@N", nombre);
                        cmd.Parameters.AddWithValue("@T", telefono);
                        cmd.Parameters.AddWithValue("@C", correo);
                        cmd.Parameters.AddWithValue("@DUI", (object)dui ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IC", idCargo > 0 ? (object)idCargo : DBNull.Value);
                        cmd.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);

                        if (foto != null) cmd.Parameters.Add("@F", SqlDbType.VarBinary, -1).Value = foto;

                        cmd.Parameters.AddWithValue("@D", idDepto);
                        cmd.Parameters.AddWithValue("@E", idEstado);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error SQL al actualizar: " + ex.Message); }
        }

        // ELIMINACIÓN
        public static void EliminarListasColaborador(int idColaborador)
        {
            try
            {
                string[] queries = {
                    "DELETE FROM habilidades_colaborador WHERE id_colaborador=@Id",
                    "DELETE FROM competencias_colaborador WHERE id_colaborador=@Id",
                    "DELETE FROM referencias WHERE id_colaborador=@Id",
                    "DELETE FROM experiencias WHERE id_colaborador=@Id",
                    "DELETE FROM formaciones WHERE id_colaborador=@Id"
                };

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return;
                    foreach (string q in queries)
                    {
                        using (var cmd = new SqlCommand(q, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Id", idColaborador);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch { /* Ignorar errores parciales */ }
        }

        public static bool EliminarColaborador(int idColaborador)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    EliminarListasColaborador(idColaborador);

                    string q = "DELETE FROM colaboradores WHERE id_colaborador=@Id";
                    using (var cmd = new SqlCommand(q, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Id", idColaborador);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        // INSERCIÓN DE LISTAS (PUENTES ATÓMICOS)
        public static bool InsertarFormacion(int id, string inst, string tit, int ai, int af, int? depto)
        {
            try
            {
                string q = "INSERT INTO formaciones(institucion,titulo,anio_inicio,anio_fin,id_departamento,id_colaborador)VALUES(@I,@T,@AI,@AF,@D,@C)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var cmd = new SqlCommand(q, conexion))
                    {
                        cmd.Parameters.AddWithValue("@I", inst); cmd.Parameters.AddWithValue("@T", tit);
                        cmd.Parameters.AddWithValue("@AI", ai); cmd.Parameters.AddWithValue("@AF", af);
                        cmd.Parameters.AddWithValue("@D", depto.HasValue ? (object)depto.Value : DBNull.Value); cmd.Parameters.AddWithValue("@C", id); return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static bool InsertarExperiencia(int id, string car, string ent, int ai, int? af)
        {
            try
            {
                string q = "INSERT INTO experiencias(cargo,institucion,anio_inicio,anio_fin,id_colaborador)VALUES(@C,@I,@AI,@AF,@Co)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var cmd = new SqlCommand(q, conexion))
                    {
                        cmd.Parameters.AddWithValue("@C", car); cmd.Parameters.AddWithValue("@I", ent);
                        cmd.Parameters.AddWithValue("@AI", ai);
                        cmd.Parameters.Add("@AF", SqlDbType.Int).Value = af.HasValue ? (object)af.Value : DBNull.Value;
                        cmd.Parameters.AddWithValue("@Co", id); return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static int ObtenerOCrearHabilidad(string hab)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return -1;
                    using (var chk = new SqlCommand("SELECT id_habilidad FROM habilidades WHERE habilidad=@H", conexion))
                    {
                        chk.Parameters.AddWithValue("@H", hab); var r = chk.ExecuteScalar(); if (r != null) return (int)r;
                    }
                    using (var ins = new SqlCommand("INSERT INTO habilidades(habilidad)OUTPUT INSERTED.id_habilidad VALUES(@H)", conexion))
                    {
                        ins.Parameters.AddWithValue("@H", hab); return (int)ins.ExecuteScalar();
                    }
                }
            }
            catch { return -1; }
        }

        public static bool RelacionarHabilidad(int id, int idHab)
        {
            try
            {
                string q = "INSERT INTO habilidades_colaborador(id_colaborador,id_habilidad)VALUES(@C,@H)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var cmd = new SqlCommand(q, conexion))
                    {
                        cmd.Parameters.AddWithValue("@C", id); cmd.Parameters.AddWithValue("@H", idHab); return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static int ObtenerOCrearCompetencia(string comp)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return -1;
                    using (var chk = new SqlCommand("SELECT id_competencia FROM competencias WHERE competencia=@C", conexion))
                    {
                        chk.Parameters.AddWithValue("@C", comp); var r = chk.ExecuteScalar(); if (r != null) return (int)r;
                    }
                    using (var ins = new SqlCommand("INSERT INTO competencias(competencia)OUTPUT INSERTED.id_competencia VALUES(@C)", conexion))
                    {
                        ins.Parameters.AddWithValue("@C", comp); return (int)ins.ExecuteScalar();
                    }
                }
            }
            catch { return -1; }
        }

        public static bool RelacionarCompetencia(int id, int idComp, int dom)
        {
            try
            {
                string q = "INSERT INTO competencias_colaborador(id_colaborador,id_competencia,id_dominio)VALUES(@C,@Co,@D)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var cmd = new SqlCommand(q, conexion))
                    {
                        cmd.Parameters.AddWithValue("@C", id); cmd.Parameters.AddWithValue("@Co", idComp); cmd.Parameters.AddWithValue("@D", dom); return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static bool InsertarReferencia(int id, string nom, string tel, int tipo)
        {
            try
            {
                string q = "INSERT INTO referencias(nombre,telefono,id_tipo_referencia,id_colaborador)VALUES(@N,@T,@TR,@C)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var cmd = new SqlCommand(q, conexion))
                    {
                        cmd.Parameters.AddWithValue("@N", nom); cmd.Parameters.AddWithValue("@T", tel);
                        cmd.Parameters.AddWithValue("@TR", tipo); cmd.Parameters.AddWithValue("@C", id); return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        // Métodos auxiliares para procesar habilidad/competencia completa
        public static bool ProcesarHabilidad(int id, string hab)
        {
            int idHab = ObtenerOCrearHabilidad(hab);
            if (idHab <= 0) return false;
            return RelacionarHabilidad(id, idHab);
        }

        public static bool ProcesarCompetencia(int id, string comp, int dom)
        {
            int idComp = ObtenerOCrearCompetencia(comp);
            if (idComp <= 0) return false;
            return RelacionarCompetencia(id, idComp, dom);
        }
    }
}