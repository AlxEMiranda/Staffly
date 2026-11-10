
using Modelo;
using System.Data;
using System.Threading.Tasks;

namespace Controlador
{
    public static class ControllerHistorial
    {
        public static Task<DataTable> ListarAsync(
            string buscar,
            string accion,
            int? idUsuario,
            int dias)
        {
            return ModelHistorial.ListarAsync(
                buscar, accion, idUsuario, dias);
        }

        public static Task<DataTable> ObtenerUsuariosAsync()
        {
            return ModelHistorial.ObtenerUsuariosAsync();
        }

        public static Task<DataTable> ObtenerTiposAccionAsync()
        {
            return ModelHistorial.ObtenerTiposAccionAsync();
        }

        public static Task<DataTable> ObtenerActividadAsync(
            int idActividad)
        {
            return ModelHistorial.ObtenerActividadAsync(idActividad);
        }

        public static Task<DataTable> ObtenerCambiosAsync(
            int idActividad)
        {
            return ModelHistorial.ObtenerCambiosAsync(idActividad);
        }

        public static Task<DataTable> ObtenerActividadNotificacionAsync(
            int idUsuario,
            int idNotificacion)
        {
            return ModelHistorial.ObtenerActividadNotificacionAsync(
                idUsuario, idNotificacion);
        }
    }
}
