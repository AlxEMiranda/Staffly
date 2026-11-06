using Microsoft.Data.SqlClient;

namespace Modelo.DataAccess
{
    // Helper interno que obtiene conexión leyendo AppConfig automáticamente
    // Cambia 'internal static class' por 'public static class'
    public static class DbConnectionHelper
    {
        public static SqlConnection GetConexion()
        {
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