using Modelo;
using System;

namespace Controlador
{
    public class ControllerLogin
    {
        // Estado INTERNO y PRIVADO. La vista NO puede modificarlo directamente.
        private static int _idUsuario = 0;
        private static int _idRol = 0;
        private static bool _debeCambiarClave = false;
        private static string _nombreUsuario = "";

        private ControllerLogin() { }

        // PROPIEDADES DE SOLO LECTURA (Getters únicamente)
        // La vista puede CONSULTAR el estado, pero NUNCA asignarlo.
        public static int IdUsuario => _idUsuario;
        public static int IdRol => _idRol;
        public static bool DebeCambiarClave => _debeCambiarClave;
        public static string NombreUsuario => _nombreUsuario;

        // ACCIÓN PÚBLICA: Iniciar sesión
        // Solo este método tiene permiso para modificar el estado interno.
        public static int IniciarSesion(string usuario, string contrasena)
        {
            LimpiarInterno(); // Limpieza automática antes de validar

            try
            {
                var resultado = ModeloLogin.ValidarCredenciales(usuario, contrasena);

                if (resultado.Exito)
                {
                    // Asignación INTERNA controlada
                    _idUsuario = resultado.IdUsuario;
                    _idRol = resultado.IdRol;
                    _debeCambiarClave = resultado.DebeCambiarClave;
                    _nombreUsuario = resultado.NombreUsuario;
                }

                return resultado.CodigoError;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerLogin: {ex.Message}");
                return -1;
            }
        }

        // ACCIÓN PÚBLICA: Cerrar sesión
        // La vista llama a esta acción, no manipula variables.
        public static void CerrarSesion()
        {
            LimpiarInterno();
        }

        // MÉTODO PRIVADO: Encapsula la lógica de limpieza
        // Nadie fuera de esta clase puede llamarlo directamente.
        private static void LimpiarInterno()
        {
            _idUsuario = 0;
            _idRol = 0;
            _debeCambiarClave = false;
            _nombreUsuario = "";
        }

        // ACCIÓN PÚBLICA: Marcar que la clave temporal ya fue cambiada
        // La sesión se mantiene; solo se quita la obligación de cambiarla.
        public static void ConfirmarCambioClave()
        {
            _debeCambiarClave = false;
        }
    }
}