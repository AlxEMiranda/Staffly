using Modelo;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Controlador
{
    public class ControllerRecuperarContrasena
    {
        private static string _nombreUsuario = "";
        private static string _correoUsuario = "";
        private static bool _pinValidado;
        private ControllerRecuperarContrasena() { }
        public static string NombreUsuario => _nombreUsuario;
        public static string CorreoUsuario => _correoUsuario;
        public static bool PinValidado => _pinValidado;

        public static int EstadoRecuperacion(string usuario)
        {
            try { return ModelRecuperarContrasena.EstadoRecuperacion(usuario); }
            catch (Exception ex) { Debug.WriteLine(ex); return -4; }
        }

        public static string GenerarYEnviarPin(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario)) return null;
            try
            {
                string correo = ModelRecuperarContrasena.GenerarYGuardarPin(usuario);
                if (!string.IsNullOrWhiteSpace(correo))
                {
                    _nombreUsuario = usuario.Trim();
                    _correoUsuario = correo;
                    _pinValidado = false;
                }
                return correo;
            }
            catch (Exception ex) { Debug.WriteLine(ex); return null; }
        }

        public static async Task<string> GenerarYEnviarPinAsync(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario)) return null;
            try
            {
                string correo = await ModelRecuperarContrasena.GenerarYGuardarPinAsync(usuario);
                if (!string.IsNullOrWhiteSpace(correo))
                {
                    _nombreUsuario = usuario.Trim();
                    _correoUsuario = correo;
                    _pinValidado = false;
                }
                return correo;
            }
            catch (Exception ex) { Debug.WriteLine(ex); return null; }
        }

        public static int ValidarPin(string pin)
        {
            if (string.IsNullOrWhiteSpace(_nombreUsuario)) { _pinValidado = false; return -5; }
            try
            {
                int resultado = ModelRecuperarContrasena.ValidarPin(_nombreUsuario, pin);
                _pinValidado = resultado == 0;
                return resultado;
            }
            catch (Exception ex) { Debug.WriteLine(ex); _pinValidado = false; return -4; }
        }

        public static int ConsultarEstadoPin()
        {
            if (string.IsNullOrWhiteSpace(_nombreUsuario)) return -5;
            try { return ModelRecuperarContrasena.ConsultarEstadoPin(_nombreUsuario); }
            catch (Exception ex) { Debug.WriteLine(ex); return -4; }
        }

        // Conserva la firma original para otros formularios.
        public static bool ActualizarContrasena(string nuevaContrasena)
            => ActualizarContrasenaConResultado(nuevaContrasena) == 0;

        public static int ActualizarContrasenaConResultado(string nuevaContrasena)
        {
            if (!_pinValidado || string.IsNullOrWhiteSpace(_nombreUsuario)) return -2;
            try
            {
                int resultado = ModelRecuperarContrasena.ActualizarContrasenaConResultado(
                    _nombreUsuario, nuevaContrasena);
                if (resultado == 0) ReiniciarFlujo();
                return resultado;
            }
            catch (Exception ex) { Debug.WriteLine(ex); return -1; }
        }

        public static bool ContieneNombreUsuario(string usuario, string clave)
            => ModelRecuperarContrasena.ContieneNombreUsuario(usuario, clave);

        public static void ReiniciarFlujo()
        {
            _nombreUsuario = "";
            _correoUsuario = "";
            _pinValidado = false;
        }
    }
}
