using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    // Clase encargada de coordinar la conexión a la base de datos
    public class ControllerConexion
    {
        // Método que obtiene la conexión utilizando la configuración guardada
        public static SqlConnection GetConexionController()
        {
            try
            {
                // Obtiene los datos del ControllerConfiguracion
                string ip = ControllerConfiguracion.Ip;
                string port = ControllerConfiguracion.Port;
                string db = ControllerConfiguracion.Database;
                string user = ControllerConfiguracion.User;
                string password = ControllerConfiguracion.Password;

                // Llama al modelo para crear y abrir la conexión
                SqlConnection conexion = ModelConexion.GetConexion(ip, port, db, user, password);

                // Retorna la conexión (puede ser null si falló)
                return conexion;
            }
            catch (Exception ex)
            {
                // Solo registramos el error en consola
                Console.WriteLine($"Error inesperado al conectar: {ex.Message}");
                return null;
            }
        }
    }
}
