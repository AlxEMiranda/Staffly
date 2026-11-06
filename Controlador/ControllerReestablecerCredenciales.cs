using Controlador; // Necesario para acceder a ControllerLogin y ControllerRecuperarContrasena
using Modelo;
using System;

namespace Controlador
{
    public class ControllerReestablecerCredenciales
    {
        // Variable privada de respaldo (backing field)
        private static string _nombreUsuario = "";

        private ControllerReestablecerCredenciales() { }

        // Propiedad NombreUsuario con getter y setter explícitos
        public static string NombreUsuario
        {
            get { return _nombreUsuario; }
            set { _nombreUsuario = value; }
        }

        // Restablece la contraseña detectando automáticamente el contexto
        // Retorna: 0 = Éxito, -1 = Error Conexión, -2 = Error Actualización/Usuario
        public static int ReestablecerContrasena(string nuevaContrasena)
        {
            try
            {
                // 1. Determinar el nombre de usuario según el contexto
                var usuario = ObtenerNombreUsuario();

                if (string.IsNullOrEmpty(usuario))
                {
                    Console.WriteLine("Error: No se pudo determinar el nombre de usuario.");
                    return -2;
                }

                // 2. Llamar al modelo (el modelo gestiona su propia conexión internamente)
                bool actualizado = ModelReestablecerCredenciales.ActualizarContrasena(
                    usuario,
                    nuevaContrasena
                );

                if (actualizado)
                {
                    // Limpiar flag de cambio obligatorio en sesión activa
                    //ControllerLogin.DebeCambiarClave = false;
                    return 0; // Éxito
                }

                return -2; // Error al actualizar en BD
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerReestablecerCredenciales: {ex.Message}");
                return -2;
            }
        }

        // Obtiene el nombre de usuario priorizando flujos
        private static string ObtenerNombreUsuario()
        {
            // Prioridad 1: Flujo de recuperación por PIN
            if (!string.IsNullOrEmpty(ControllerRecuperarContrasena.NombreUsuario))
            {
                return ControllerRecuperarContrasena.NombreUsuario;
            }

            // Prioridad 2: Flujo de login (cambio obligatorio)
            if (!string.IsNullOrEmpty(ControllerLogin.NombreUsuario))
            {
                return ControllerLogin.NombreUsuario;
            }

            // Prioridad 3: Asignación directa a este controlador
            if (!string.IsNullOrEmpty(_nombreUsuario))
            {
                return _nombreUsuario;
            }

            return null;
        }

        // Limpia el estado del controlador
        public static void LimpiarEstado()
        {
            _nombreUsuario = string.Empty;
        }
    }
}