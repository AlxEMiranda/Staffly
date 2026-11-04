using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Modelo // Asegúrate de que el namespace coincida con tu proyecto
{
    public class ModelColaboradores
    {
        private ModelColaboradores() { }

        /// <summary>
        /// Obtiene colaboradores filtrando por palabras completas (no subcadenas internas).
        /// Ejemplo: "ali" encuentra "Alice" o "Juan Ali", pero NO "Carlos".
        /// </summary>
        public static DataTable ObtenerColaboradores(SqlConnection conexion, string filtroBusqueda = "",
            int idDepartamento = 0, int idEstado = 0)
        {
            try
            {
                // ✅ CONSULTA OPTIMIZADA PARA PALABRAS COMPLETAS
                string query = @"
                    SELECT 
                        c.IdColaborador,
                        c.Nombre,
                        c.Correo,
                        c.Cargo,
                        c.Telefono,
                        c.FechaIngreso,
                        d.Departamento,
                        ec.EstadoColaborador,
                        c.IdDepartamento,
                        c.IdEstadoColaborador
                    FROM Colaboradores c
                    INNER JOIN Departamentos d ON c.IdDepartamento = d.IdDepartamento
                    INNER JOIN EstadoColaboradores ec ON c.IdEstadoColaborador = ec.IdEstadoColaborador
                    WHERE 
                        -- Lógica de búsqueda inteligente
                        (@FiltroBusqueda = '' OR @FiltroBusqueda IS NULL OR
                         c.Nombre LIKE @FiltroBusqueda + '%' OR           -- Empieza con el texto (ej: 'Ali' -> 'Alice')
                         c.Nombre LIKE '% ' + @FiltroBusqueda + '%' OR    -- Palabra completa tras espacio (ej: 'Juan Ali')
                         c.Correo LIKE @FiltroBusqueda + '%' OR           -- Email empieza con texto
                         c.Cargo LIKE @FiltroBusqueda + '%')              -- Cargo empieza con texto
                    AND (@IdDepartamento = 0 OR c.IdDepartamento = @IdDepartamento)
                    AND (@IdEstado = 0 OR c.IdEstadoColaborador = @IdEstado)
                    ORDER BY c.FechaIngreso DESC";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    // Manejo seguro de parámetros nulos/vacíos
                    if (string.IsNullOrEmpty(filtroBusqueda))
                    {
                        cmd.Parameters.AddWithValue("@FiltroBusqueda", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@FiltroBusqueda", filtroBusqueda.Trim());
                    }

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
                Console.WriteLine($"Error en ModeloColaboradores.ObtenerColaboradores: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Detalle: {ex.InnerException.Message}");
                return null;
            }
        }

        /// <summary>
        /// Obtiene las estadísticas generales de colaboradores
        /// </summary>
        public static Dictionary<string, int> ObtenerEstadisticas(SqlConnection conexion)
        {
            try
            {
                string query = @"
                    SELECT 
                        COUNT(*) as Total,
                        SUM(CASE WHEN IdEstadoColaborador = 1 THEN 1 ELSE 0 END) as Activos,
                        SUM(CASE WHEN IdEstadoColaborador = 2 THEN 1 ELSE 0 END) as Inactivos,
                        28 as HojasIncompletas 
                    FROM Colaboradores";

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

                return new Dictionary<string, int>
                {
                    { "Total", 0 }, { "Activos", 0 }, { "Inactivos", 0 }, { "HojasIncompletas", 0 }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ModeloColaboradores.ObtenerEstadisticas: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Obtiene el conteo de colaboradores por departamento
        /// </summary>
        public static DataTable ObtenerConteoPorDepartamento(SqlConnection conexion)
        {
            try
            {
                string query = @"
                    SELECT 
                        d.IdDepartamento,
                        d.Departamento,
                        COUNT(c.IdColaborador) as Cantidad
                    FROM Departamentos d
                    LEFT JOIN Colaboradores c ON d.IdDepartamento = c.IdDepartamento
                    GROUP BY d.IdDepartamento, d.Departamento
                    ORDER BY d.Departamento";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ModeloColaboradores.ObtenerConteoPorDepartamento: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Obtiene todos los departamentos para el combo
        /// </summary>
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
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ModeloColaboradores.ObtenerDepartamentos: {ex.Message}");
                return null;
            }
        }
    }
}