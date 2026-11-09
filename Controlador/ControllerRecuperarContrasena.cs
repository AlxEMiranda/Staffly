using Modelo;
using System;

namespace Controlador
{
    public class ControllerRecuperarContrasena
    {
        private static string _nombreUsuario = "";
        private static string _correoUsuario = "";
        private ControllerRecuperarContrasena() { }
        public static string NombreUsuario => _nombreUsuario;
        public static string CorreoUsuario => _correoUsuario;

        public static int EstadoRecuperacion(string usuario)
        {
            try { return ModelRecuperarContrasena.EstadoRecuperacion(usuario); }
            catch { return -4; }
        }
        public static string GenerarYEnviarPin(string usuario)
        {
            ReiniciarFlujo();
            try
            {
                string correo = ModelRecuperarContrasena.GenerarYGuardarPin(usuario);
                if (correo != null)
                {
                    _nombreUsuario = usuario.Trim();
                    _correoUsuario = correo;
                }
                return correo;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public static bool ValidarPin(string pin)
        {
            if (string.IsNullOrWhiteSpace(_nombreUsuario)) return false;
            try { return ModelRecuperarContrasena.ValidarPin(_nombreUsuario, pin); }
            catch { return false; }
        }
        public static bool ActualizarContrasena(string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(_nombreUsuario)) return false;
            try { return ModelRecuperarContrasena.ActualizarContrasena(_nombreUsuario, nuevaContrasena); }
            catch { return false; }
        }
        public static void ReiniciarFlujo()
        {
            _nombreUsuario = "";
            _correoUsuario = "";
        }
    }
}
