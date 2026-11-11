using System.Data;
using System.Threading.Tasks;
using Modelo;

namespace Controlador
{
    public static class ControllerNotificaciones
    {
        public static DataTable Listar(int idUsuario, string filtro, int limite) => ModelNotificaciones.Listar(idUsuario, filtro, limite);
        public static Task<DataTable> ListarAsync(int idUsuario, string filtro, int limite) => ModelNotificaciones.ListarAsync(idUsuario, filtro, limite);
        public static DataTable Resumen(int idUsuario) => ModelNotificaciones.Resumen(idUsuario);
        public static Task<DataTable> ResumenAsync(int idUsuario) => ModelNotificaciones.ResumenAsync(idUsuario);
        public static int ContarSinLeer(int idUsuario) => ModelNotificaciones.ContarSinLeer(idUsuario);
        public static Task<int> ContarSinLeerAsync(int idUsuario) => ModelNotificaciones.ContarSinLeerAsync(idUsuario);
        public static Task<string> ObtenerEstadoAsync(int idUsuario) => ModelNotificaciones.ObtenerEstadoAsync(idUsuario);
        public static bool MarcarLeida(int idUsuario, int idNotificacion) => ModelNotificaciones.MarcarLeida(idUsuario, idNotificacion);
        public static Task<bool> MarcarLeidaAsync(int idUsuario, int idNotificacion) => ModelNotificaciones.MarcarLeidaAsync(idUsuario, idNotificacion);
        public static void MarcarTodasLeidas(int idUsuario) => ModelNotificaciones.MarcarTodasLeidas(idUsuario);
        public static Task MarcarTodasLeidasAsync(int idUsuario) => ModelNotificaciones.MarcarTodasLeidasAsync(idUsuario);
        public static DataTable ObtenerCambios(int idUsuario, int idNotificacion) => ModelNotificaciones.ObtenerCambios(idUsuario, idNotificacion);
        public static Task<DataTable> ObtenerCambiosAsync(int idUsuario, int idNotificacion) => ModelNotificaciones.ObtenerCambiosAsync(idUsuario, idNotificacion);
        public static DataTable ObtenerPreferencias(int idUsuario) => ModelNotificaciones.ObtenerPreferencias(idUsuario);
        public static Task<DataTable> ObtenerPreferenciasAsync(int idUsuario) => ModelNotificaciones.ObtenerPreferenciasAsync(idUsuario);
        public static void GuardarPreferencias(int idUsuario, bool emergentes, bool sonido, bool solicitudes)
            => ModelNotificaciones.GuardarPreferencias(idUsuario, emergentes, sonido, solicitudes);
        public static Task GuardarPreferenciasAsync(int idUsuario, bool emergentes, bool sonido, bool solicitudes)
            => ModelNotificaciones.GuardarPreferenciasAsync(idUsuario, emergentes, sonido, solicitudes);
    }
}
