using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    public class ControllerRecuperarContrasena
    {
        private static string nombreUsuario;
        private static string correoUsuario;

        private ControllerRecuperarContrasena() { }

        public static string NombreUsuario { get { return nombreUsuario; } set { nombreUsuario = value; } }
        public static string CorreoUsuario { get { return correoUsuario; } set { correoUsuario = value; } }

        /// <summary>
        /// Genera y envía el PIN al correo del usuario
        /// </summary>
        public static string GenerarYEnviarPin(string usuario)
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return null;
                    }

                    string correo = ModelRecuperarContrasena.GenerarYGuardarPin(conexion, usuario);

                    if (correo != null)
                    {
                        NombreUsuario = usuario;
                        CorreoUsuario = correo;
                    }

                    return correo;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerRecuperarContrasena: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Valida el PIN ingresado
        /// </summary>
        public static bool ValidarPin(string pin)
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return false;
                    }

                    return ModelRecuperarContrasena.ValidarPin(conexion, nombreUsuario, pin);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al validar PIN: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Actualiza la contraseña del usuario
        /// </summary>
        public static bool ActualizarContrasena(string nuevaContrasena)
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return false;
                    }

                    return ModelRecuperarContrasena.ActualizarContrasena(conexion, nombreUsuario, nuevaContrasena);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
                return false;
            }
        }
    }

}
