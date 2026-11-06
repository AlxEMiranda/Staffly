using Modelo;
using System;

namespace Controlador
{
    public class ControllerRecuperarContrasena
    {
        // Estado INTERNO y PRIVADO. La vista NO puede asignarlo.
        private static string _nombreUsuario = "";
        private static string _correoUsuario = "";

        private ControllerRecuperarContrasena() { }

        // PROPIEDADES DE SOLO LECTURA
        // La vista puede consultar estos datos (ej: mostrar el correo en FrmPin), 
        // pero nunca modificarlos directamente.
        public static string NombreUsuario => _nombreUsuario;
        public static string CorreoUsuario => _correoUsuario;

        // ACCIÓN 1: Generar y enviar PIN
        // Este método es el ÚNICO encargado de asignar el estado interno.
        public static string GenerarYEnviarPin(string usuario)
        {
            try
            {
                var correo = ModelRecuperarContrasena.GenerarYGuardarPin(usuario);

                if (correo != null)
                {
                    // Asignación INTERNA controlada tras éxito
                    _nombreUsuario = usuario;
                    _correoUsuario = correo;
                }

                return correo;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ControllerRecuperarContrasena: {ex.Message}");
                return null;
            }
        }

        // ACCIÓN 2: Validar PIN
        // Usa el estado interno automáticamente, sin que la vista lo pase como parámetro.
        public static bool ValidarPin(string pin)
        {
            try
            {
                return ModelRecuperarContrasena.ValidarPin(_nombreUsuario, pin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al validar PIN: {ex.Message}");
                return false;
            }
        }

        // ACCIÓN 3: Actualizar contraseña
        // Usa el estado interno automáticamente.
        public static bool ActualizarContrasena(string nuevaContrasena)
        {
            try
            {
                return ModelRecuperarContrasena.ActualizarContrasena(_nombreUsuario, nuevaContrasena);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
                return false;
            }
        }

        // ACCIÓN PÚBLICA: Reiniciar flujo
        // La vista llama a esta acción cuando cancela o termina el proceso.
        // Internamente limpia las variables privadas.
        public static void ReiniciarFlujo()
        {
            _nombreUsuario = "";
            _correoUsuario = "";
        }
    }
}