using Modelo;
namespace Controlador
{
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
                ResultadoLogin resultado = ModelLogin.ValidarCredenciales(usuario, contrasena);
                if (resultado.Exito)
                {
                    _idUsuario = resultado.IdUsuario;
                    _idRol = resultado.IdRol;
                    _debeCambiarClave = resultado.DebeCambiarClave;
                    _nombreUsuario = resultado.NombreUsuario;
                }
                return resultado.CodigoError;
            }
            catch { return -4; }
        }
        public static EstadoBloqueoLogin ConsultarBloqueo(string usuario)
        {
            return ModelLogin.ConsultarBloqueo(usuario);
        }
        public static void CerrarSesion() { LimpiarInterno(); }
        private static void LimpiarInterno()
        {
            _idUsuario = 0; _idRol = 0; _debeCambiarClave = false; _nombreUsuario = "";
        }
        public static void ConfirmarCambioClave() { _debeCambiarClave = false; }
        // Restauración solicitada: revalida estado y bloqueo contra la base de datos.
        // IMPORTANTE: un ID local no demuestra identidad. Úsalo solo en un dispositivo confiable.
        public static int RestaurarSesion(int idUsuario)
        {
            LimpiarInterno();
            if (idUsuario <= 0) return -1;
            try
            {
                ResultadoLogin resultado = ModelLogin.ObtenerPorId(idUsuario);
                if (resultado.Exito && !resultado.DebeCambiarClave)
                {
                    _idUsuario = resultado.IdUsuario;
                    _idRol = resultado.IdRol;
                    _nombreUsuario = resultado.NombreUsuario;
                    return 0;
                }
                return resultado.CodigoError == 0 ? -1 : resultado.CodigoError;
            }
            catch { return -4; }
        }
    }
}
