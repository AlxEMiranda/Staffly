using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    public class ControllerReestablecerCredenciales
    {
        // Constructor privado para evitar la instanciación de esta clase
        private ControllerReestablecerCredenciales()
        {
        }

        /// <summary>
        /// Valida y actualiza la contraseña del usuario actualmente logueado.
        /// </summary>
        /// <param name="nuevaContrasena">La nueva contraseña ingresada</param>
        /// <returns>
        /// 0 = Éxito
        /// -1 = Error de conexión
        /// -2 = Error al actualizar en la base de datos
        /// </returns>
        public static int ReestablecerContrasena(string nuevaContrasena)
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return -1; // Error de conexión
                    }

                    // Obtener el IdUsuario del usuario actualmente logueado
                    int idUsuario = ControllerLogin.IdUsuario;

                    if (idUsuario <= 0)
                    {
                        return -2; // No hay usuario en sesión
                    }

                    // Llamar al Modelo para actualizar la contraseña
                    bool resultado = ModelReestablecerCredenciales.ActualizarContrasena(
                        conexion,
                        idUsuario,
                        nuevaContrasena
                    );

                    if (resultado)
                    {
                        // Actualizar el estado en el ControllerLogin
                        ControllerLogin.DebeCambiarClave = false;
                        return 0; // Éxito
                    }
                    else
                    {
                        return -2; // Error al actualizar
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerReestablecerCredenciales: {ex.Message}");
                return -2;
            }
        }
    }
}
