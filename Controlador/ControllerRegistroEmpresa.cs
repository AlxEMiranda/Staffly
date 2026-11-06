using Modelo;
using System;

namespace Controlador
{
    public class ControllerRegistroEmpresa
    {
        // Variables privadas de respaldo (backing fields)
        private static int _idEmpresa;
        private static string _nombreEmpresa = "";
        private static string _nit = "";
        private static string _nrc = "";
        private static string _correo = "";
        private static string _telefono = "";
        private static string _direccion = "";

        // Constructor privado para evitar instanciación
        private ControllerRegistroEmpresa() { }

        // Propiedad IdEmpresa con getter y setter explícitos
        public static int IdEmpresa
        {
            get { return _idEmpresa; }
            set { _idEmpresa = value; }
        }

        // Propiedad NombreEmpresa con getter y setter explícitos
        public static string NombreEmpresa
        {
            get { return _nombreEmpresa; }
            set { _nombreEmpresa = value; }
        }

        // Propiedad NIT con getter y setter explícitos
        public static string NIT
        {
            get { return _nit; }
            set { _nit = value; }
        }

        // Propiedad NRC con getter y setter explícitos
        public static string NRC
        {
            get { return _nrc; }
            set { _nrc = value; }
        }

        // Propiedad Correo con getter y setter explícitos
        public static string Correo
        {
            get { return _correo; }
            set { _correo = value; }
        }

        // Propiedad Telefono con getter y setter explícitos
        public static string Telefono
        {
            get { return _telefono; }
            set { _telefono = value; }
        }

        // Propiedad Direccion con getter y setter explícitos
        public static string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; }
        }

        // Coordina el registro delegando al modelo
        public static bool RegistrarEmpresa()
        {
            try
            {
                // Llama directamente al modelo pasando solo los datos
                return ModelRegistroEmpresa.RegistrarEmpresa(
                    _nombreEmpresa,
                    _nit,
                    _nrc,
                    _correo,
                    _telefono,
                    _direccion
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