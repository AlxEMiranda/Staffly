using System;
using Microsoft.Data.SqlClient;

namespace Modelo
{
    public class ModelRegistroEmpresa
    {
        // Constructor privado
        private ModelRegistroEmpresa()
        {
        }

        /// Registra la empresa en la base de datos.
        /// Recibe la conexión ya abierta desde el Controlador para mantener la independencia.
        public static bool RegistrarEmpresa(SqlConnection conexion, string nombreEmpresa, string nit,
                                            string nrc, string correo, string telefono, string direccion)
        {
            try
            {
                // Query de inserción
                string query = @"INSERT INTO Empresa 
                                (Nombre_empresa, NIT, NRC, Correo, Telefono, Direccion) 
                                VALUES 
                                (@NombreEmpresa, @NIT, @NRC, @Correo, @Telefono, @Direccion)";

                // Usamos la conexión que nos pasó el controlador
                using (SqlCommand cmd = new SqlCommand(query, conexion))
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
            catch (SqlException ex)
            {
                // Solo registramos el error. La Vista se encargará de mostrarlo.
                Console.WriteLine($"Error SQL al registrar empresa: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar empresa: {ex.Message}");
                return false;
            }
            // Nota: No cerramos la conexión aquí (no hay bloque finally con Close), 
            // porque el Controlador es el dueño de la conexión y él la cerrará.
        }
    }
}