using Modelo;
using System.Data;
using System.Threading.Tasks;

namespace Controlador
{
    public static class ControllerHistorial
    {
        public static Task<DataTable> ListarAsync(string buscar, string accion, int? idUsuario, int dias)
            => ModelHistorial.ListarAsync(buscar, accion, idUsuario, dias);
        public static Task<DataTable> ObtenerUsuariosAsync() => ModelHistorial.ObtenerUsuariosAsync();
        public static Task<DataTable> ObtenerTiposAccionAsync() => ModelHistorial.ObtenerTiposAccionAsync();
        public static Task<DataTable> ObtenerActividadAsync(int idActividad) => ModelHistorial.ObtenerActividadAsync(idActividad);
        public static Task<DataTable> ObtenerCambiosAsync(int idActividad) => ModelHistorial.ObtenerCambiosAsync(idActividad);
        public static Task<DataTable> ObtenerActividadNotificacionAsync(int idUsuario, int idNotificacion)
            => ModelHistorial.ObtenerActividadNotificacionAsync(idUsuario, idNotificacion);
        // Los eventos de autenticación se registran desde los Modelos para compartir la transacción SQL.
        public static DataTable ObtenerCuentaBloqueada(int idAdmin, int idNotificacion)
            => ModelHistorial.ObtenerCuentaBloqueada(idAdmin, idNotificacion);

        public static int DesbloquearDesdeNotificacion(int idAdmin, int idNotificacion)
            => ModelHistorial.DesbloquearDesdeNotificacion(idAdmin, idNotificacion);

    }
}
