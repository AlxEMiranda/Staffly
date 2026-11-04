using Controlador;
using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerColaboradores
    {
        private ControllerColaboradores() { }

        /// <summary>
        /// Obtiene la lista de colaboradores filtrados
        /// </summary>
        public static DataTable ObtenerColaboradores(string filtroBusqueda = "",
            int idDepartamento = 0, int idEstado = 0)
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        Console.WriteLine("ERROR: No se pudo obtener la conexión");
                        return null;
                    }
                    return Modelo.ModelColaboradores.ObtenerColaboradores(conexion, filtroBusqueda, idDepartamento, idEstado);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerColaboradores.ObtenerColaboradores: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Detalle: {ex.InnerException.Message}");
                }
                return null;
            }
        }

        /// <summary>
        /// Obtiene las estadísticas de colaboradores
        /// </summary>
        public static Dictionary<string, int> ObtenerEstadisticas()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return null;
                    return Modelo.ModelColaboradores.ObtenerEstadisticas(conexion);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerColaboradores.ObtenerEstadisticas: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Obtiene el conteo por departamento
        /// </summary>
        public static DataTable ObtenerConteoPorDepartamento()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return null;
                    return Modelo.ModelColaboradores.ObtenerConteoPorDepartamento(conexion);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerColaboradores.ObtenerConteoPorDepartamento: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Obtiene la lista de departamentos
        /// </summary>
        public static DataTable ObtenerDepartamentos()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return null;
                    return Modelo.ModelColaboradores.ObtenerDepartamentos(conexion);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerColaboradores.ObtenerDepartamentos: {ex.Message}");
                return null;
            }
        }
    }
}