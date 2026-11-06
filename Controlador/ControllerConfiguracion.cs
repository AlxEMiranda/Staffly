using Modelo.DataAccess;

namespace Controlador
{
    // Puente de compatibilidad: delega toda la gestión a AppConfig
    public static class ControllerConfiguracion
    {

        public static string Ip
        {
            get { return AppConfig.Ip; }
            set { AppConfig.Ip = value; }
        }

        public static string Port
        {
            get { return AppConfig.Port; }
            set { AppConfig.Port = value; }
        }

        public static string Database
        {
            get { return AppConfig.Database; }
            set { AppConfig.Database = value; }
        }

        public static string User
        {
            get { return AppConfig.User; }
            set { AppConfig.User = value; }
        }

        public static string Password
        {
            get { return AppConfig.Password; }
            set { AppConfig.Password = value; }
        }

        public static void Cargar(string ip, string port, string db, string user, string pass)
        {
            AppConfig.Cargar(ip, port, db, user, pass);
        }

        public static void Limpiar()
        {
            AppConfig.Limpiar();
        }

        public static bool ProbarConexion()
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                return conexion != null;
            }
        }
    }
}