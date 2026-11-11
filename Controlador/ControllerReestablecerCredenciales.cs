using Modelo;
using System;

namespace Controlador
{
    // Delega al Modelo el cambio obligatorio de contraseña del usuario autenticado.
    public class ControllerReestablecerCredenciales
    {
        // Ejecuta la operación indicada dentro de la responsabilidad de esta capa.
        private ControllerReestablecerCredenciales() { }
        // 0 éxito; -1 error técnico; -2 solicitud no autorizada/rechazada.
        // Ejecuta la operación indicada dentro de la responsabilidad de esta capa.
        public static int ReestablecerContrasena(string nuevaContrasena)
        {
            if (ControllerLogin.IdUsuario <= 0 || !ControllerLogin.DebeCambiarClave ||
                string.IsNullOrWhiteSpace(ControllerLogin.NombreUsuario) ||
                !SeguridadContrasenas.EsSegura(nuevaContrasena)) return -2;
            try
            {
                return ModelReestablecerCredenciales.ActualizarContrasena(
                    ControllerLogin.NombreUsuario, nuevaContrasena) ? 0 : -2;
            }
            catch (Exception ex) { Console.WriteLine("Error de cambio obligatorio: " + ex.Message); return -1; }
        }
        // Limpia los datos temporales correspondientes a este proceso.
        public static void LimpiarEstado() { }
    }
}
