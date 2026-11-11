using Modelo;

namespace Controlador
{
    /// <summary>Controlador de registro de usuarios y primer administrador.</summary>
    public class ControllerRegistroUsuario
    {
        private static string _nombreUsuario = "", _nombre = "", _correo = "", _contrasenaTemporal = "";
        private static int _idRol;
        private ControllerRegistroUsuario() { }

        // Datos que asignan los formularios.
        public static string NombreUsuario { get { return _nombreUsuario; } set { _nombreUsuario = value; } }
        public static string Nombre { get { return _nombre; } set { _nombre = value; } }
        public static string Correo { get { return _correo; } set { _correo = value; } }
        public static string ContrasenaTemporal { get { return _contrasenaTemporal; } set { _contrasenaTemporal = value; } }
        public static int IdRol { get { return _idRol; } set { _idRol = value; } }

        /// <summary>Conserva el registro general utilizado por otros módulos.</summary>
        public static bool RegistrarUsuario()
        {
            return ModeloRegistroUsuario.RegistrarUsuario(_nombreUsuario, _nombre,
                _correo, _contrasenaTemporal, _idRol);
        }

        /// <summary>Solo para el asistente de primer uso.</summary>
        public static bool RegistrarPrimerAdministrador()
        {
            return ModeloRegistroUsuario.RegistrarPrimerAdministrador(_nombreUsuario,
                _nombre, _correo, _contrasenaTemporal);
        }
    }
}
