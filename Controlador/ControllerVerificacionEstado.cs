using Modelo;

namespace Controlador
{
    /// <summary>Devuelve el estado de instalación obtenido del modelo.</summary>
    public class ControllerVerificacionEstado
    {
        private ControllerVerificacionEstado() { }

        /// <summary>0 listo, 1 empresa pendiente, 2 administrador pendiente, -1 error.</summary>
        public static int VerificarEstadoConfiguracion()
        {
            return ModelVerificacionEstado.VerificarEstado();
        }
    }
}
