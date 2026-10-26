using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    // Clase encargada de gestionar las variables de configuración del servidor
    public class ControllerConfiguracion
    {
        // Variables privadas estáticas que almacenan los datos de conexión
        private static string ip;
        private static string port;
        private static string database;
        private static string user;
        private static string password;

        // Constructor privado para evitar la instanciación de esta clase
        private ControllerConfiguracion()
        {
        }

        // Propiedad pública para obtener y modificar la IP
        public static string Ip
        {
            get { return ip; }
            set { ip = value; }
        }

        // Propiedad pública para obtener y modificar el Puerto
        public static string Port
        {
            get { return port; }
            set { port = value; }
        }

        // Propiedad pública para obtener y modificar el Nombre de la Base de Datos
        public static string Database
        {
            get { return database; }
            set { database = value; }
        }

        // Propiedad pública para obtener y modificar el Usuario
        public static string User
        {
            get { return user; }
            set { user = value; }
        }

        // Propiedad pública para obtener y modificar la Contraseña
        public static string Password
        {
            get { return password; }
            set { password = value; }
        }
    }
}
