using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.DataAccess
{
    public static class SqlConnectionManager
    {
        // Crea y abre una conexión usando los parámetros proporcionados
        public static SqlConnection GetConexion(string ip, string port, string db, string user, string password)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder
                {
                    InitialCatalog = db,
                    UserID = user,
                    Password = password,
                    ConnectTimeout = 5,
                    TrustServerCertificate = true
                };

                // Manejo inteligente de instancias con nombre vs IP:Puerto
                var dataSource = ip.Contains("\\")
                    ? ip
                    : (string.IsNullOrEmpty(port) ? ip : $"{ip},{port}");

                builder.DataSource = dataSource;

                var conexion = new SqlConnection(builder.ConnectionString);
                conexion.Open();

                return conexion;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error E001 (SQL) al conectar: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al conectar: {ex.Message}");
                return null;
            }
        }
    }
}
