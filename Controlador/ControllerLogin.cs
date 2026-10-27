using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    public class ControllerLogin
    {
        // Campos privados estáticos en camelCase para almacenar el estado de la sesión
        private static int idUsuario;
        private static int idRol;
        private static bool debeCambiarClave;
        private static string nombreUsuario;

        // Constructor privado para evitar la instanciación de esta clase
        private ControllerLogin()
        {
        }

        // Propiedad pública que permite obtener y modificar el Id del usuario en sesión
        public static int IdUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }

        // Propiedad pública que permite obtener y modificar el Id del rol del usuario
        public static int IdRol
        {
            get { return idRol; }
            set { idRol = value; }
        }

        // Propiedad pública que permite obtener y modificar si el usuario debe cambiar su clave
        public static bool DebeCambiarClave
        {
            get { return debeCambiarClave; }
            set { debeCambiarClave = value; }
        }

        // Propiedad pública que permite obtener y modificar el nombre de usuario en sesión
        public static string NombreUsuario
        {
            get { return nombreUsuario; }
            set { nombreUsuario = value; }
        }

        /// <summary>
        /// Coordina la validación de credenciales con el Modelo y actualiza el estado de la sesión.
        /// </summary>
        /// <param name="usuario">Nombre de usuario ingresado</param>
        /// <param name="contrasena">Contraseña ingresada</param>
        /// <returns>
        /// 0 = Éxito
        /// -1 = Credenciales incorrectas
        /// -2 = Usuario inactivo
        /// -3 = Usuario bloqueado temporalmente
        /// -4 = Error de conexión a la base de datos
        /// </returns>
        public static int IniciarSesion(string usuario, string contrasena)
        {
            try
            {
                // 1. El Controlador solicita la conexión
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return -4; // Error de conexión
                    }

                    // 2. El Controlador le pide al Modelo que valide las credenciales
                    ResultadoLogin resultado = ModeloLogin.ValidarCredenciales(conexion, usuario, contrasena);

                    // 3. Si el Modelo reporta éxito, el Controlador actualiza SU PROPIO estado
                    if (resultado.Exito)
                    {
                        IdUsuario = resultado.IdUsuario;
                        IdRol = resultado.IdRol;
                        DebeCambiarClave = resultado.DebeCambiarClave;
                        NombreUsuario = resultado.NombreUsuario;
                    }

                    // 4. El Controlador devuelve el código de resultado a la Vista
                    return resultado.CodigoError;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerLogin: {ex.Message}");
                return -1; // En caso de excepción inesperada, tratar como credenciales inválidas
            }
        }

        /// <summary>
        /// Limpia el estado de la sesión actual (se usa al cerrar sesión).
        /// </summary>
        public static void CerrarSesion()
        {
            idUsuario = 0;
            idRol = 0;
            debeCambiarClave = false;
            nombreUsuario = string.Empty;
        }
    }
}
