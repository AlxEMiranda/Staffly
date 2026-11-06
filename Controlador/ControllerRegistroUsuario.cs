using Modelo;
using System;

namespace Controlador
{
    public class ControllerRegistroUsuario
    {
        // Variables privadas de respaldo (backing fields)
        private static string _nombreUsuario = "";
        private static string _nombre = "";
        private static string _correo = "";
        private static string _contrasenaTemporal = "";
        private static int _idRol;

        private ControllerRegistroUsuario() { }

        // Propiedad NombreUsuario con getter y setter explícitos
        public static string NombreUsuario
        {
            get { return _nombreUsuario; }
            set { _nombreUsuario = value; }
        }

        // Propiedad Nombre con getter y setter explícitos
        public static string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        // Propiedad Correo con getter y setter explícitos
        public static string Correo
        {
            get { return _correo; }
            set { _correo = value; }
        }

        // Propiedad ContrasenaTemporal con getter y setter explícitos
        public static string ContrasenaTemporal
        {
            get { return _contrasenaTemporal; }
            set { _contrasenaTemporal = value; }
        }

        // Propiedad IdRol con getter y setter explícitos
        public static int IdRol
        {
            get { return _idRol; }
            set { _idRol = value; }
        }

        /// Coordina el registro delegando al modelo sin tocar la BD
        public static bool RegistrarUsuario()
        {
            try
            {
                return ModeloRegistroUsuario.RegistrarUsuario(
                    _nombreUsuario,
                    _nombre,
                    _correo,
                    _contrasenaTemporal,
                    _idRol
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en el controlador: {ex.Message}");
                return false;
            }
        }
    }
}