using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class ModeloVerificacionEstado
    {
        private ModeloVerificacionEstado() { }

        /// <summary>
        /// Verifica si existe al menos un registro en la tabla Empresa
        /// </summary>
        public static bool ExisteEmpresa(SqlConnection conexion)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Empresa";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar empresa: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Verifica si existe al menos un colaborador registrado
        /// </summary>
        public static bool ExisteColaborador(SqlConnection conexion)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Colaboradores";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar colaborador: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Verifica si existe al menos un usuario administrador
        /// </summary>
        public static bool ExisteUsuarioAdministrador(SqlConnection conexion)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Usuarios WHERE IdRol = 1";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar usuario admin: {ex.Message}");
                return false;
            }
        }
    }
}
