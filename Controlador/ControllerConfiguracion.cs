
using Modelo.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace Controlador
{
    // Controlador encargado de coordinar
    // la configuración y prueba de conexión.
    public class ControllerConfiguracion
    {
        // Constructor privado para evitar
        // crear objetos de este controlador.
        private ControllerConfiguracion() { }

        // Propiedad que permite consultar o modificar
        // el servidor almacenado en AppConfig.
        public static string Ip
        {
            get { return AppConfig.Ip; }
            set { AppConfig.Ip = value; }
        }

        // Propiedad que permite consultar o modificar
        // el puerto de conexión.
        public static string Port
        {
            get { return AppConfig.Port; }
            set { AppConfig.Port = value; }
        }

        // Propiedad que permite consultar o modificar
        // el nombre de la base de datos.
        public static string Database
        {
            get { return AppConfig.Database; }
            set { AppConfig.Database = value; }
        }

        // Propiedad que permite consultar o modificar
        // el usuario de SQL Server.
        public static string User
        {
            get { return AppConfig.User; }
            set { AppConfig.User = value; }
        }

        // Propiedad que permite consultar o modificar
        // la contraseña de SQL Server.
        public static string Password
        {
            get { return AppConfig.Password; }
            set { AppConfig.Password = value; }
        }

        // Recibe los parámetros desde el formulario
        // y delega su almacenamiento a AppConfig.
        public static void Cargar(
            string ip,
            string port,
            string db,
            string user,
            string pass)
        {
            AppConfig.Cargar(
                ip,
                port,
                db,
                user,
                pass
            );
        }

        // Limpia la configuración almacenada
        // para permitir ingresar nuevos parámetros.
        public static void Limpiar()
        {
            AppConfig.Limpiar();
        }

        // Comprueba si es posible establecer
        // una conexión real con SQL Server.
        public static bool ProbarConexion()
        {
            try
            {
                // Obtiene una conexión utilizando
                // la configuración almacenada.
                using (SqlConnection conexion =
                    DbConnectionHelper.GetConexion())
                {
                    // El administrador de conexiones
                    // ya ejecutó conexion.Open().
                    //
                    // Comprueba que la conexión
                    // se encuentre abierta.
                    return conexion != null &&
                        conexion.State == ConnectionState.Open;
                }
            }
            catch (SqlException ex)
            {
                // Captura errores relacionados
                // con SQL Server y la conexión.
                Console.WriteLine(
                    "Error SQL al probar conexión: " +
                    ex.Message
                );

                return false;
            }
            catch (Exception ex)
            {
                // Captura otros errores de configuración
                // o funcionamiento de la conexión.
                Console.WriteLine(
                    "Error al probar conexión: " +
                    ex.Message
                );

                return false;
            }
        }
    }
}
