using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    // Clase encargada de gestionar la conexión a la base de datos
    public class ModelConexion
    {
        // Método que establece y devuelve una conexión a la base de datos

        public static SqlConnection GetConexion(string ip, string port, string db, string user, string password)
        {
            SqlConnection conexion = null;

            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
                {
                    InitialCatalog = db,
                    UserID = user,
                    Password = password,
                    ConnectTimeout = 4,
                    TrustServerCertificate = true // Importante para conexiones locales
                };

                // Detectar si es una instancia con nombre (contiene \)
                if (ip.Contains("\\"))
                {
                    // Es una instancia con nombre, NO usar puerto
                    builder.DataSource = ip;
                }
                else
                {
                    // Es una IP o nombre de servidor, usar puerto
                    builder.DataSource = string.IsNullOrEmpty(port) ? ip : $"{ip},{port}";
                }

                conexion = new SqlConnection(builder.ConnectionString);
                conexion.Open();

                return conexion;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error E001 al conectar: {ex.Message}");
                return null;
            }
        }
    }
}
