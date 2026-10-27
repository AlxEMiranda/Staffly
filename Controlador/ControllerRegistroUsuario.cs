using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    public class ControllerRegistroUsuario
    {
        private static string nombreUsuario;
        private static string nombre;
        private static string correo;
        private static string contrasenaTemporal;
        private static int idRol;

        private ControllerRegistroUsuario() { }

        public static string NombreUsuario { get { return nombreUsuario; } set { nombreUsuario = value; } }
        public static string Nombre { get { return nombre; } set { nombre = value; } }
        public static string Correo { get { return correo; } set { correo = value; } }
        public static string ContrasenaTemporal { get { return contrasenaTemporal; } set { contrasenaTemporal = value; } }
        public static int IdRol { get { return idRol; } set { idRol = value; } }

        /// <summary>
        /// Coordina la obtención de la conexión y llama al modelo para guardar.
        /// </summary>
        public static bool RegistrarUsuario()
        {
            try
            {
                // 1. El Controlador obtiene la conexión
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return false; // Falló la conexión
                    }

                    // 2. El Controlador pasa la conexión y los datos al Modelo
                    bool resultado = ModeloRegistroUsuario.RegistrarUsuario(
                        conexion,
                        nombreUsuario,
                        nombre,
                        correo,
                        contrasenaTemporal,
                        idRol
                    );

                    return resultado;
                } // 3. El bloque 'using' cierra la conexión automáticamente aquí
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en el controlador: {ex.Message}");
                return false;
            }
        }
    }
}