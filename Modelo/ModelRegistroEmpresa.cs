using Microsoft.Data.SqlClient;
using Modelo.DataAccess; // Para acceder al helper de conexión
using System;

namespace Modelo
{
    public class ModelRegistroEmpresa
    {
        private ModelRegistroEmpresa() { }

        /// Registra la empresa en la base de datos.
        /// El modelo gestiona su propia conexión internamente.
        public static bool RegistrarEmpresa(string nombreEmpresa, string nit, string nrc,
                                            string correo, string telefono, string direccion)
        {
            try
            {
                // Query adaptada a snake_case
                string query = @"INSERT INTO empresa 
                                (nombre_empresa, nit, nrc, correo, telefono, direccion) 
                                VALUES 
                                (@NombreEmpresa, @NIT, @NRC, @Correo, @Telefono, @Direccion)";

                // Obtiene la conexión automáticamente desde AppConfig
                using (var conexion = DbConnectionHelper.GetConexion())
                {
                    if (conexion == null) return false;

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreEmpresa", nombreEmpresa);
                        cmd.Parameters.AddWithValue("@NIT", nit);
                        cmd.Parameters.AddWithValue("@NRC", nrc);
                        cmd.Parameters.AddWithValue("@Correo", correo);
                        cmd.Parameters.AddWithValue("@Telefono", telefono);
                        cmd.Parameters.AddWithValue("@Direccion", direccion);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error SQL al registrar empresa: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar empresa: {ex.Message}");
                return false;
            }
        }
    }
}