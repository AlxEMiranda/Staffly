
namespace Modelo.DataAccess
{
    // Clase que almacena los parámetros de conexión a SQL Server.
    // Permite que todas las clases del modelo utilicen
    // la misma configuración durante la ejecución.
    public static class AppConfig
    {
        // Variables privadas donde se guardan los datos.
        private static string _ip = "";
        private static string _port = "";
        private static string _database = "";
        private static string _user = "";
        private static string _clave = "";

        // Dirección IP o nombre del servidor SQL Server.
        public static string Ip
        {
            get { return _ip; }
            set { _ip = value ?? ""; }
        }

        // Puerto utilizado para conectarse al servidor.
        // Puede estar vacío si no se necesita especificar.
        public static string Port
        {
            get { return _port; }
            set { _port = value ?? ""; }
        }

        // Nombre de la base de datos.
        // En nuestro sistema corresponde a stafflyy.
        public static string Database
        {
            get { return _database; }
            set { _database = value ?? ""; }
        }

        // Usuario utilizado para autenticación SQL Server.
        public static string User
        {
            get { return _user; }
            set { _user = value ?? ""; }
        }

        // Contraseña del usuario de SQL Server.
        // Se mantiene temporalmente en memoria.
        public static string Password
        {
            get { return _clave; }
            set { _clave = value ?? ""; }
        }

        // Recibe todos los parámetros de conexión
        // y los almacena mediante las propiedades.
        public static void Cargar(
            string ip,
            string port,
            string db,
            string user,
            string pass)
        {
            Ip = ip;
            Port = port;
            Database = db;
            User = user;
            Password = pass;
        }

        // Restablece los parámetros a cadenas vacías.
        // Se utiliza cuando se necesita cambiar
        // o reiniciar la configuración de conexión.
        public static void Limpiar()
        {
            Ip = "";
            Port = "";
            Database = "";
            User = "";
            Password = "";
        }
    }
}
