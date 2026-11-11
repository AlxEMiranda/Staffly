using Modelo;
using System;

namespace Controlador
{
    // Mantiene los datos de sesión exclusivamente en memoria.
    public class ControllerLogin
    {
        private static int _idUsuario, _idRol;
        private static bool _debeCambiarClave;
        private static string _nombreUsuario = "";
        private ControllerLogin() { }
        public static int IdUsuario => _idUsuario;
        public static int IdRol => _idRol;
        public static bool DebeCambiarClave => _debeCambiarClave;
        public static string NombreUsuario => _nombreUsuario;

        public static int IniciarSesion(string usuario, string contrasena)
        {
            LimpiarInterno();
            try
            {
                ResultadoLogin r = ModelLogin.ValidarCredenciales(usuario, contrasena);
                if (r.Exito)
                {
                    _idUsuario = r.IdUsuario;
                    _idRol = r.IdRol;
                    _debeCambiarClave = r.DebeCambiarClave;
                    _nombreUsuario = r.NombreUsuario;
                }
                return r.CodigoError;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); return -4; }
        }

        public static EstadoBloqueoLogin ConsultarBloqueo(string usuario)
            => ModelLogin.ConsultarBloqueo(usuario);

        public static void CerrarSesion()
        {
            try { ModelLogin.RegistrarCierreSesion(_idUsuario, _nombreUsuario); }
            finally { LimpiarInterno(); }
        }

        public static void ConfirmarCambioClave() { _debeCambiarClave = false; }
        private static void LimpiarInterno()
        {
            _idUsuario = 0;
            _idRol = 0;
            _debeCambiarClave = false;
            _nombreUsuario = "";
        }
    }
}
