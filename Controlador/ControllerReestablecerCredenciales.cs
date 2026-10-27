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
        // Campo privado para almacenar el nombre de usuario
        private static string nombreUsuario;

        // Constructor privado
        private ControllerReestablecerCredenciales()
        {
        }

        /// <summary>
        /// Propiedad pública para obtener o asignar el nombre de usuario
        /// </summary>
        public static string NombreUsuario
        {
            get { return nombreUsuario; }
            set { nombreUsuario = value; }
        }

        /// <summary>
        /// Restablece la contraseña del usuario.
        /// Detecta automáticamente de qué flujo viene (recuperación o cambio obligatorio).
        /// </summary>
        /// <param name="nuevaContrasena">La nueva contraseña en texto plano</param>
        /// <returns>
        ///  0 = Éxito
        /// -1 = Error de conexión
        /// -2 = Error al actualizar (usuario no encontrado o fallo en BD)
        /// </returns>
        public static int ReestablecerContrasena(string nuevaContrasena)
        {
            try
            {
                // 1. Determinar el nombre de usuario según el contexto
                string usuario = ObtenerNombreUsuario();

                if (string.IsNullOrEmpty(usuario))
                {
                    Console.WriteLine("Error: No se pudo determinar el nombre de usuario.");
                    return -2;
                }

                // 2. Obtener la conexión
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return -1; // Error de conexión
                    }

                    // 3. Llamar al modelo para actualizar la contraseña
                    bool actualizado = ModelReestablecerCredenciales.ActualizarContrasena(
                        conexion,
                        usuario,
                        nuevaContrasena
                    );

                    if (actualizado)
                    {
                        // Limpiar el flag de "debe cambiar clave" en el ControllerLogin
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

        /// <summary>
        /// Obtiene el nombre de usuario según el contexto actual.
        /// Prioriza el flujo de recuperación de contraseña, luego el login.
        /// </summary>
        private static string ObtenerNombreUsuario()
        {
            // Si viene del flujo de recuperación de contraseña (PIN)
            if (!string.IsNullOrEmpty(ControllerRecuperarContrasena.NombreUsuario))
            {
                return ControllerRecuperarContrasena.NombreUsuario;
            }

            // Si viene del login (DebeCambiarClave = true)
            if (!string.IsNullOrEmpty(ControllerLogin.NombreUsuario))
            {
                return ControllerLogin.NombreUsuario;
            }

            // Si se asignó directamente a este controlador
            if (!string.IsNullOrEmpty(nombreUsuario))
            {
                return nombreUsuario;
            }

            return null;
        }

        /// <summary>
        /// Limpia el estado del controlador (útil al cerrar sesión o cambiar de flujo)
        /// </summary>
        public static void LimpiarEstado()
        {
            nombreUsuario = string.Empty;
        }
    }
}
