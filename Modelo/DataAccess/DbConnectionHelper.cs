
using Microsoft.Data.SqlClient;

namespace Modelo.DataAccess
{
    // Clase auxiliar que centraliza la obtención
    // de conexiones a la base de datos.
    public static class DbConnectionHelper
    {
        // Obtiene una conexión a SQL Server utilizando
        // los parámetros almacenados en AppConfig.
        public static SqlConnection GetConexion()
        {
            // Envía los datos de configuración
            // al administrador de conexiones.
            //
            // SqlConnectionManager crea y abre
            // la conexión antes de devolverla.
            return SqlConnectionManager.GetConexion(
                AppConfig.Ip,
                AppConfig.Port,
                AppConfig.Database,
                AppConfig.User,
                AppConfig.Password
            );
        }
    }
}
