using Modelo;
using System;

namespace Controlador
{
    // Controlador que coordina la verificación del estado del sistema
    public class ControllerVerificacionEstado
    {
        private ControllerVerificacionEstado() { }

        // Método público llamado por la Vista para saber qué pantalla mostrar
        // Delega toda la lógica de base de datos al Modelo
        public static int VerificarEstadoConfiguracion()
        {
            try
            {
                // Llama al modelo y retorna el código de estado directamente
                // El controlador no maneja conexiones ni queries SQL
                var resultado = ModelVerificacionEstado.VerificarEstado();
                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en verificación de estado: {ex.Message}");
                return -1; // Retorna error ante cualquier excepción inesperada
            }
        }
    }
}