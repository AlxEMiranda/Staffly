using Modelo;

namespace Controlador
{
    /// <summary>Transfiere los datos de la vista al modelo de empresa.</summary>
    public class ControllerRegistroEmpresa
    {
        private static int _idEmpresa;
        private static string _nombreEmpresa = "", _nit = "", _nrc = "";
        private static string _correo = "", _telefono = "", _direccion = "";
        private ControllerRegistroEmpresa() { }

        // Las propiedades get/set permanecen únicamente en el controlador.
        public static int IdEmpresa { get { return _idEmpresa; } set { _idEmpresa = value; } }
        public static string NombreEmpresa { get { return _nombreEmpresa; } set { _nombreEmpresa = value; } }
        public static string NIT { get { return _nit; } set { _nit = value; } }
        public static string NRC { get { return _nrc; } set { _nrc = value; } }
        public static string Correo { get { return _correo; } set { _correo = value; } }
        public static string Telefono { get { return _telefono; } set { _telefono = value; } }
        public static string Direccion { get { return _direccion; } set { _direccion = value; } }

        /// <summary>Retorna directamente el resultado del modelo.</summary>
        public static bool RegistrarEmpresa()
        {
            return ModelRegistroEmpresa.RegistrarEmpresa(_nombreEmpresa, _nit, _nrc,
                _correo, _telefono, _direccion);
        }
    }
}
