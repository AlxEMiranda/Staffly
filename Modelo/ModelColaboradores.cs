using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;

namespace Modelo
{
    public class ModelColaboradores
    {
        // Consultas
        // Búsqueda general por datos personales, cargo, departamento y hoja de vida.
        public static DataTable ObtenerColaboradores(string filtro = "", int idDepartamento = 0, int idEstado = 0)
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

                using (var comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@Filtro", SqlDbType.NVarChar, 250).Value =
                        (filtro ?? "").Trim();
                    comando.Parameters.Add("@IdDepto", SqlDbType.Int).Value = idDepartamento;
                    comando.Parameters.Add("@IdEstado", SqlDbType.Int).Value = idEstado;

                    using (var adapter = new SqlDataAdapter(comando))
                    {
                        var tablaDatos = new DataTable();
                        adapter.Fill(tablaDatos);
                        return tablaDatos;
                    }
                }
            }
        }

        public static DataTable ObtenerColaboradorPorId(int idColaborador)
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
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", idColaborador);
                        using (var adapter = new SqlDataAdapter(comando))
                        {
                            var tablaDatos = new DataTable();
                            adapter.Fill(tablaDatos);
                            return tablaDatos;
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
                    using (var comando = new SqlCommand(query, conexion))
                    using (var reader = comando.ExecuteReader())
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
                    using (var comando = new SqlCommand(query, conexion))
                    using (var adapter = new SqlDataAdapter(comando))
                    {
                        var tablaDatos = new DataTable();
                        adapter.Fill(tablaDatos);
                        return tablaDatos;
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
                    using (var comando = new SqlCommand(query, conexion))
                    using (var adapter = new SqlDataAdapter(comando))
                    {
                        var tablaDatos = new DataTable();
                        adapter.Fill(tablaDatos);
                        return tablaDatos;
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
                    using (var comando = new SqlCommand(query, conexion))
                    using (var adapter = new SqlDataAdapter(comando))
                    {
                        var tablaDatos = new DataTable();
                        adapter.Fill(tablaDatos);
                        return tablaDatos;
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

                using (var comando = new SqlCommand(query, conexion))
                {
                    object resultado = comando.ExecuteScalar();
                    return resultado == null || resultado == DBNull.Value
                        ? ""
                        : Convert.ToString(resultado);
                }
            }
        }

        // Consultas para listas existentes (para edición)
        public static DataTable ObtenerFormacionesPorColaborador(int idColaborador)
        {
            string query = "SELECT institucion, titulo, anio_inicio, anio_fin, id_departamento FROM formaciones WHERE id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", idColaborador);
                    using (var adaptador = new SqlDataAdapter(comando)) { var tablaDatos = new DataTable(); adaptador.Fill(tablaDatos); return tablaDatos; }
                }
            }
        }

        public static DataTable ObtenerExperienciasPorColaborador(int idColaborador)
        {
            string query = "SELECT cargo, institucion, anio_inicio, anio_fin FROM experiencias WHERE id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", idColaborador);
                    using (var adaptador = new SqlDataAdapter(comando)) { var tablaDatos = new DataTable(); adaptador.Fill(tablaDatos); return tablaDatos; }
                }
            }
        }

        public static DataTable ObtenerHabilidadesPorColaborador(int idColaborador)
        {
            string query = "SELECT h.habilidad FROM habilidades_colaborador hc JOIN habilidades h ON hc.id_habilidad=h.id_habilidad WHERE hc.id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", idColaborador);
                    using (var adaptador = new SqlDataAdapter(comando)) { var tablaDatos = new DataTable(); adaptador.Fill(tablaDatos); return tablaDatos; }
                }
            }
        }

        public static DataTable ObtenerCompetenciasPorColaborador(int idColaborador)
        {
            string query = "SELECT comp.competencia, cc.id_dominio FROM competencias_colaborador cc JOIN competencias comp ON cc.id_competencia=comp.id_competencia WHERE cc.id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", idColaborador);
                    using (var adaptador = new SqlDataAdapter(comando)) { var tablaDatos = new DataTable(); adaptador.Fill(tablaDatos); return tablaDatos; }
                }
            }
        }

        public static DataTable ObtenerReferenciasPorColaborador(int idColaborador)
        {
            string query = "SELECT nombre, telefono, id_tipo_referencia FROM referencias WHERE id_colaborador=@Id";
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return null;
                using (var comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", idColaborador);
                    using (var adaptador = new SqlDataAdapter(comando)) { var tablaDatos = new DataTable(); adaptador.Fill(tablaDatos); return tablaDatos; }
                }
            }
        }

        // Registro y actualización
        public static int RegistrarColaboradorPrincipal(
            string nombre, string telefono, string correo, string dui,
            int idCargo, string objetivo, byte[] foto, int idDepartamento, int idEstado, int idUsuarioRegistro)
        {
            try
            {
                string query = @"INSERT INTO colaboradores 
                                (nombre, telefono, correo, dui, id_cargo, objetivo, foto, fecha_ingreso, id_departamento, id_estado_colaborador, id_usuario_registro) 
                                VALUES (@N,@T,@C,@DUI,@IC,@O,@F,GETDATE(),@D,@E,@U); SELECT SCOPE_IDENTITY();";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return -1;
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@N", nombre);
                        comando.Parameters.AddWithValue("@T", telefono);
                        comando.Parameters.AddWithValue("@C", correo);
                        comando.Parameters.AddWithValue("@DUI", (object)dui ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@IC", idCargo > 0 ? (object)idCargo : DBNull.Value);
                        comando.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);
                        // Tipo explícito: un DBNull sin tipo se envía como nvarchar y choca con la columna IMAGE
                        comando.Parameters.Add("@F", SqlDbType.VarBinary, -1).Value = (object)foto ?? DBNull.Value;
                        comando.Parameters.AddWithValue("@D", idDepartamento);
                        comando.Parameters.AddWithValue("@E", idEstado);
                        comando.Parameters.AddWithValue("@U", idUsuarioRegistro);

                        return Convert.ToInt32(comando.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al registrar: " + ex.Message); }
        }

        public static bool ActualizarColaboradorPrincipal(
            int idColaborador, string nombre, string telefono, string correo, string dui,
            int idCargo, string objetivo, byte[] foto, int idDepartamento, int idEstado)
        {
            try
            {
                // Si no se eligió una foto nueva, no se toca la columna foto (conserva la actual)
                string asignacionFoto = foto != null ? "foto=@F, " : "";
                string query = @"UPDATE colaboradores SET
                                nombre=@N, telefono=@T, correo=@C, dui=@DUI, id_cargo=@IC,
                                objetivo=@O, " + asignacionFoto + @"id_departamento=@D,
                                id_estado_colaborador=@E WHERE id_colaborador=@Id";

                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", idColaborador);
                        comando.Parameters.AddWithValue("@N", nombre);
                        comando.Parameters.AddWithValue("@T", telefono);
                        comando.Parameters.AddWithValue("@C", correo);
                        comando.Parameters.AddWithValue("@DUI", (object)dui ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@IC", idCargo > 0 ? (object)idCargo : DBNull.Value);
                        comando.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);

                        if (foto != null) comando.Parameters.Add("@F", SqlDbType.VarBinary, -1).Value = foto;

                        comando.Parameters.AddWithValue("@D", idDepartamento);
                        comando.Parameters.AddWithValue("@E", idEstado);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error SQL al actualizar: " + ex.Message); }
        }

        // Eliminación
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
                    foreach (string query in queries)
                    {
                        using (var comando = new SqlCommand(query, conexion))
                        {
                            comando.Parameters.AddWithValue("@Id", idColaborador);
                            comando.ExecuteNonQuery();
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

                    string query = "DELETE FROM colaboradores WHERE id_colaborador=@Id";
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", idColaborador);
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        // Inserción de listas
        public static bool InsertarFormacion(int idColaborador, string institucion, string titulo, int anioInicio, int anioFin, int? idDepartamento)
        {
            try
            {
                string query = "INSERT INTO formaciones(institucion,titulo,anio_inicio,anio_fin,id_departamento,id_colaborador)VALUES(@I,@T,@AI,@AF,@D,@C)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@I", institucion); comando.Parameters.AddWithValue("@T", titulo);
                        comando.Parameters.AddWithValue("@AI", anioInicio); comando.Parameters.AddWithValue("@AF", anioFin);
                        comando.Parameters.AddWithValue("@D", idDepartamento.HasValue ? (object)idDepartamento.Value : DBNull.Value); comando.Parameters.AddWithValue("@C", idColaborador); return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static bool InsertarExperiencia(int idColaborador, string cargo, string entidad, int anioInicio, int? anioFin)
        {
            try
            {
                string query = "INSERT INTO experiencias(cargo,institucion,anio_inicio,anio_fin,id_colaborador)VALUES(@C,@I,@AI,@AF,@Co)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@C", cargo); comando.Parameters.AddWithValue("@I", entidad);
                        comando.Parameters.AddWithValue("@AI", anioInicio);
                        comando.Parameters.Add("@AF", SqlDbType.Int).Value = anioFin.HasValue ? (object)anioFin.Value : DBNull.Value;
                        comando.Parameters.AddWithValue("@Co", idColaborador); return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static int ObtenerOCrearHabilidad(string habilidad)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return -1;
                    using (var comandoConsulta = new SqlCommand("SELECT id_habilidad FROM habilidades WHERE habilidad=@H", conexion))
                    {
                        comandoConsulta.Parameters.AddWithValue("@H", habilidad); var resultadoConsulta = comandoConsulta.ExecuteScalar(); if (resultadoConsulta != null) return (int)resultadoConsulta;
                    }
                    using (var comandoInsercion = new SqlCommand("INSERT INTO habilidades(habilidad)OUTPUT INSERTED.id_habilidad VALUES(@H)", conexion))
                    {
                        comandoInsercion.Parameters.AddWithValue("@H", habilidad); return (int)comandoInsercion.ExecuteScalar();
                    }
                }
            }
            catch { return -1; }
        }

        public static bool RelacionarHabilidad(int idColaborador, int idHabilidad)
        {
            try
            {
                string query = "INSERT INTO habilidades_colaborador(id_colaborador,id_habilidad)VALUES(@C,@H)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@C", idColaborador); comando.Parameters.AddWithValue("@H", idHabilidad); return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static int ObtenerOCrearCompetencia(string competencia)
        {
            try
            {
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return -1;
                    using (var comandoConsulta = new SqlCommand("SELECT id_competencia FROM competencias WHERE competencia=@C", conexion))
                    {
                        comandoConsulta.Parameters.AddWithValue("@C", competencia); var resultadoConsulta = comandoConsulta.ExecuteScalar(); if (resultadoConsulta != null) return (int)resultadoConsulta;
                    }
                    using (var comandoInsercion = new SqlCommand("INSERT INTO competencias(competencia)OUTPUT INSERTED.id_competencia VALUES(@C)", conexion))
                    {
                        comandoInsercion.Parameters.AddWithValue("@C", competencia); return (int)comandoInsercion.ExecuteScalar();
                    }
                }
            }
            catch { return -1; }
        }

        public static bool RelacionarCompetencia(int idColaborador, int idCompetencia, int idDominio)
        {
            try
            {
                string query = "INSERT INTO competencias_colaborador(id_colaborador,id_competencia,id_dominio)VALUES(@C,@Co,@D)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@C", idColaborador); comando.Parameters.AddWithValue("@Co", idCompetencia); comando.Parameters.AddWithValue("@D", idDominio); return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static bool InsertarReferencia(int idColaborador, string nombre, string telefono, int idTipoReferencia)
        {
            try
            {
                string query = "INSERT INTO referencias(nombre,telefono,id_tipo_referencia,id_colaborador)VALUES(@N,@T,@TR,@C)";
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;
                    using (var comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@N", nombre); comando.Parameters.AddWithValue("@T", telefono);
                        comando.Parameters.AddWithValue("@TR", idTipoReferencia); comando.Parameters.AddWithValue("@C", idColaborador); return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        // Métodos auxiliares para procesar habilidad/competencia completa
        public static bool ProcesarHabilidad(int idColaborador, string habilidad)
        {
            int idHabilidad = ObtenerOCrearHabilidad(habilidad);
            if (idHabilidad <= 0) return false;
            return RelacionarHabilidad(idColaborador, idHabilidad);
        }

        public static bool ProcesarCompetencia(int idColaborador, string competencia, int idDominio)
        {
            int idCompetencia = ObtenerOCrearCompetencia(competencia);
            if (idCompetencia <= 0) return false;
            return RelacionarCompetencia(idColaborador, idCompetencia, idDominio);
        }
    }
}