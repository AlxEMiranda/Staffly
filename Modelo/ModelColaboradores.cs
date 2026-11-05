using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Modelo
{
    public class ModelColaboradores
    {
        private ModelColaboradores() { }

        // ==========================================
        // MÉTODOS DE CONSULTA
        // ==========================================

        public static DataTable ObtenerColaboradores(SqlConnection conexion, string filtroBusqueda = "",
            int idDepartamento = 0, int idEstado = 0)
        {
            try
            {
                string query = @"
                    SELECT 
                        c.IdColaborador, c.Nombre, c.Correo, c.Cargo, c.Telefono, 
                        c.FechaIngreso, d.Departamento, ec.EstadoColaborador, 
                        c.IdDepartamento, c.IdEstadoColaborador
                    FROM Colaboradores c
                    INNER JOIN Departamentos d ON c.IdDepartamento = d.IdDepartamento
                    INNER JOIN EstadoColaboradores ec ON c.IdEstadoColaborador = ec.IdEstadoColaborador
                    WHERE 
                        (@FiltroBusqueda = '' OR @FiltroBusqueda IS NULL OR
                         c.Nombre LIKE @FiltroBusqueda + '%' OR           
                         c.Nombre LIKE '% ' + @FiltroBusqueda + '%' OR    
                         c.Correo LIKE @FiltroBusqueda + '%' OR           
                         c.Cargo LIKE @FiltroBusqueda + '%')              
                    AND (@IdDepartamento = 0 OR c.IdDepartamento = @IdDepartamento)
                    AND (@IdEstado = 0 OR c.IdEstadoColaborador = @IdEstado)
                    ORDER BY c.FechaIngreso DESC";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    if (string.IsNullOrEmpty(filtroBusqueda))
                        cmd.Parameters.AddWithValue("@FiltroBusqueda", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@FiltroBusqueda", filtroBusqueda.Trim());

                    cmd.Parameters.AddWithValue("@IdDepartamento", idDepartamento);
                    cmd.Parameters.AddWithValue("@IdEstado", idEstado);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ModelColaboradores.ObtenerColaboradores: {ex.Message}");
                return null;
            }
        }

        public static Dictionary<string, int> ObtenerEstadisticas(SqlConnection conexion)
        {
            try
            {
                string query = @"SELECT COUNT(*) as Total,
                        SUM(CASE WHEN IdEstadoColaborador = 1 THEN 1 ELSE 0 END) as Activos,
                        SUM(CASE WHEN IdEstadoColaborador = 2 THEN 1 ELSE 0 END) as Inactivos,
                        28 as HojasIncompletas FROM Colaboradores";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Dictionary<string, int>
                        {
                            { "Total", Convert.ToInt32(reader["Total"]) },
                            { "Activos", Convert.ToInt32(reader["Activos"]) },
                            { "Inactivos", Convert.ToInt32(reader["Inactivos"]) },
                            { "HojasIncompletas", Convert.ToInt32(reader["HojasIncompletas"]) }
                        };
                    }
                }
                return new Dictionary<string, int> { { "Total", 0 }, { "Activos", 0 }, { "Inactivos", 0 }, { "HojasIncompletas", 0 } };
            }
            catch (Exception ex) { Console.WriteLine($"Error estadísticas: {ex.Message}"); return null; }
        }

        public static DataTable ObtenerConteoPorDepartamento(SqlConnection conexion)
        {
            try
            {
                string query = @"SELECT d.IdDepartamento, d.Departamento, COUNT(c.IdColaborador) as Cantidad
                    FROM Departamentos d LEFT JOIN Colaboradores c ON d.IdDepartamento = c.IdDepartamento
                    GROUP BY d.IdDepartamento, d.Departamento ORDER BY d.Departamento";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error conteo deptos: {ex.Message}"); return null; }
        }

        public static DataTable ObtenerDepartamentos(SqlConnection conexion)
        {
            try
            {
                string query = "SELECT IdDepartamento, Departamento FROM Departamentos ORDER BY Departamento";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error deptos: {ex.Message}"); return null; }
        }

        // ==========================================
        // MÉTODOS ATÓMICOS PARA REGISTRO (SIN CARGO PRINCIPAL)
        // ==========================================

        /// <summary>
        /// Registra el colaborador principal SIN el campo Cargo (se maneja en Experiencias).
        /// </summary>
        public static int RegistrarColaboradorPrincipal(
            SqlConnection conexion, string nombre, string telefono, string correo,
            string objetivo, byte[] foto, int idDepto, int idEstado, int idUserReg)
        {
            try
            {
                string query = @"INSERT INTO Colaboradores 
                                (Nombre, Telefono, Correo, Objetivo, Foto, FechaIngreso, IdDepartamento, IdEstadoColaborador, IdUsuarioRegistro) 
                                VALUES (@N,@T,@C,@O,@F,GETDATE(),@D,@E,@U); SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@N", nombre);
                    cmd.Parameters.AddWithValue("@T", telefono);
                    cmd.Parameters.AddWithValue("@C", correo);
                    cmd.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@F", (object)foto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@D", idDepto);
                    cmd.Parameters.AddWithValue("@E", idEstado);
                    cmd.Parameters.AddWithValue("@U", idUserReg);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error registrar colab: {ex.Message}");
                throw new Exception($"Error al registrar colaborador: {ex.Message}", ex);
            }
        }

        public static bool InsertarFormacion(SqlConnection conn, int idColaborador, string institucion, string titulo, int anioInicio, int anioFin, int? idDepto)
        {
            try
            {
                string q = "INSERT INTO Formaciones (Institucion, Titulo, AnioInicio, AnioFin, IdDepartamento, IdColaborador) VALUES (@I,@T,@AI,@AF,@D,@C)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@I", institucion);
                    cmd.Parameters.AddWithValue("@T", titulo);
                    cmd.Parameters.AddWithValue("@AI", anioInicio);
                    cmd.Parameters.AddWithValue("@AF", anioFin);
                    cmd.Parameters.AddWithValue("@D", idDepto.HasValue ? idDepto.Value : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@C", idColaborador);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }

        public static bool InsertarExperiencia(SqlConnection conn, int idColaborador, string cargo, string entidad, int anioInicio, int anioFin)
        {
            try
            {
                string q = "INSERT INTO Experiencias (Cargo, Institucion, AnioInicio, AnioFin, IdColaborador) VALUES (@C,@I,@AI,@AF,@Co)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@C", cargo);
                    cmd.Parameters.AddWithValue("@I", entidad);
                    cmd.Parameters.AddWithValue("@AI", anioInicio);
                    cmd.Parameters.AddWithValue("@AF", anioFin);
                    cmd.Parameters.AddWithValue("@Co", idColaborador);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }

        public static int ObtenerOCrearHabilidad(SqlConnection conn, string habilidad)
        {
            try
            {
                using (SqlCommand chk = new SqlCommand("SELECT IdHabilidad FROM Habilidades WHERE Habilidad=@H", conn))
                {
                    chk.Parameters.AddWithValue("@H", habilidad);
                    var res = chk.ExecuteScalar();
                    if (res != null) return (int)res;
                }
                using (SqlCommand ins = new SqlCommand("INSERT INTO Habilidades (Habilidad) OUTPUT INSERTED.IdHabilidad VALUES (@H)", conn))
                {
                    ins.Parameters.AddWithValue("@H", habilidad);
                    return (int)ins.ExecuteScalar();
                }
            }
            catch { return -1; }
        }

        public static bool RelacionarHabilidad(SqlConnection conn, int idColaborador, int idHabilidad)
        {
            try
            {
                string q = "INSERT INTO HabilidadesColaborador (IdColaborador, IdHabilidad) VALUES (@C,@H)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@C", idColaborador);
                    cmd.Parameters.AddWithValue("@H", idHabilidad);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }

        public static int ObtenerOCrearCompetencia(SqlConnection conn, string competencia)
        {
            try
            {
                using (SqlCommand chk = new SqlCommand("SELECT IdCompetencia FROM Competencias WHERE Competencia=@C", conn))
                {
                    chk.Parameters.AddWithValue("@C", competencia);
                    var res = chk.ExecuteScalar();
                    if (res != null) return (int)res;
                }
                using (SqlCommand ins = new SqlCommand("INSERT INTO Competencias (Competencia) OUTPUT INSERTED.IdCompetencia VALUES (@C)", conn))
                {
                    ins.Parameters.AddWithValue("@C", competencia);
                    return (int)ins.ExecuteScalar();
                }
            }
            catch { return -1; }
        }

        public static bool RelacionarCompetencia(SqlConnection conn, int idColaborador, int idCompetencia, int idDominio)
        {
            try
            {
                string q = "INSERT INTO CompetenciasColaborador (IdColaborador, IdCompetencia, IdDominio) VALUES (@C,@Co,@D)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@C", idColaborador);
                    cmd.Parameters.AddWithValue("@Co", idCompetencia);
                    cmd.Parameters.AddWithValue("@D", idDominio);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }

        public static bool InsertarReferencia(SqlConnection conn, int idColaborador, string nombre, string telefono, int idTipoRef)
        {
            try
            {
                string q = "INSERT INTO Referencias (Nombre, Telefono, IdTipoReferencia, IdColaborador) VALUES (@N,@T,@TR,@C)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@N", nombre);
                    cmd.Parameters.AddWithValue("@T", telefono);
                    cmd.Parameters.AddWithValue("@TR", idTipoRef);
                    cmd.Parameters.AddWithValue("@C", idColaborador);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }
    }
}