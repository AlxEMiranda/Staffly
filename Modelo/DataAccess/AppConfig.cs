namespace Modelo.DataAccess
{
    // Almacén centralizado de configuración para acceso a datos
    public static class AppConfig
    {
        // Variables privadas de respaldo (backing fields)
        private static string _ip = "";
        private static string _port = "";
        private static string _database = "";
        private static string _user = "";
        private static string _clave = "";

        // Propiedad Ip con getter y setter explícitos
        public static string Ip
        {
            get { return _ip; }
            set { _ip = value; }
        }

        // Propiedad Port con getter y setter explícitos
        public static string Port
        {
            get { return _port; }
            set { _port = value; }
        }

        // Propiedad Database con getter y setter explícitos
        public static string Database
        {
            get { return _database; }
            set { _database = value; }
        }

        // Propiedad User con getter y setter explícitos
        public static string User
        {
            get { return _user; }
            set { _user = value; }
        }

        // Propiedad Password con getter y setter explícitos
        public static string Password
        {
            get { return _clave; }
            set { _clave = value; }
        }

        // Método único para cargar toda la configuración sin repetir asignaciones
        public static void Cargar(string ip, string port, string db, string user, string pass)
        {
            Ip = ip;
            Port = port;
            Database = db;
            User = user;
            Password = pass;
        }

        // Método para limpiar/resetear la configuración
        public static void Limpiar()
        {
            Ip = Port = Database = User = Password = "";
        }
    }
}