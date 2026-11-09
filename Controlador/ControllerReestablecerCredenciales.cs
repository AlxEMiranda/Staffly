using Modelo;
using System;

namespace Controlador
{
    public class ControllerReestablecerCredenciales
    {
        private ControllerReestablecerCredenciales() { }

        // Este controlador se utiliza exclusivamente en el cambio obligatorio del login.
        // La recuperación por PIN usa ControllerRecuperarContrasena.ActualizarContrasena.
        public static int ReestablecerContrasena(string nuevaContrasena)
        {
            if (ControllerLogin.IdUsuario <= 0 ||
                !ControllerLogin.DebeCambiarClave ||
                string.IsNullOrWhiteSpace(ControllerLogin.NombreUsuario))
                return -2;

            try
            {
                return ModelReestablecerCredenciales.ActualizarContrasena(
                    ControllerLogin.NombreUsuario, nuevaContrasena) ? 0 : -2;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error de cambio obligatorio: " + ex.Message);
                return -2;
            }
        }

        public static void LimpiarEstado() { }
    }
}
