
using System.Data;
using System.Threading.Tasks;
using Modelo;

namespace Controlador
{
    public static class ControllerNotificaciones
    {
        // ==========================================
        // LISTAR NOTIFICACIONES
        // ==========================================

        public static DataTable Listar(
            int idUsuario,
            string filtro,
            int limite)
        {
            return ModelNotificaciones.Listar(
                idUsuario, filtro, limite);
        }

        public static Task<DataTable> ListarAsync(
            int idUsuario,
            string filtro,
            int limite)
        {
            return ModelNotificaciones.ListarAsync(
                idUsuario, filtro, limite);
        }

        // ==========================================
        // RESUMEN
        // ==========================================

        public static DataTable Resumen(int idUsuario)
        {
            return ModelNotificaciones.Resumen(idUsuario);
        }

        public static Task<DataTable> ResumenAsync(
            int idUsuario)
        {
            return ModelNotificaciones.ResumenAsync(idUsuario);
        }

        // ==========================================
        // CONTAR SIN LEER
        // ==========================================

        public static int ContarSinLeer(int idUsuario)
        {
            return ModelNotificaciones.ContarSinLeer(idUsuario);
        }

        public static Task<int> ContarSinLeerAsync(
            int idUsuario)
        {
            return ModelNotificaciones.ContarSinLeerAsync(
                idUsuario);
        }

        // ==========================================
        // COMPROBAR ESTADO
        // ==========================================

        public static Task<string> ObtenerEstadoAsync(
            int idUsuario)
        {
            return ModelNotificaciones.ObtenerEstadoAsync(
                idUsuario);
        }

        // ==========================================
        // MARCAR COMO LEÍDA
        // ==========================================

        public static bool MarcarLeida(
            int idUsuario,
            int idNotificacion)
        {
            return ModelNotificaciones.MarcarLeida(
                idUsuario, idNotificacion);
        }

        public static Task<bool> MarcarLeidaAsync(
            int idUsuario,
            int idNotificacion)
        {
            return ModelNotificaciones.MarcarLeidaAsync(
                idUsuario, idNotificacion);
        }

        // ==========================================
        // MARCAR TODAS COMO LEÍDAS
        // ==========================================

        public static void MarcarTodasLeidas(int idUsuario)
        {
            ModelNotificaciones.MarcarTodasLeidas(
                idUsuario);
        }

        public static Task MarcarTodasLeidasAsync(
            int idUsuario)
        {
            return ModelNotificaciones.MarcarTodasLeidasAsync(
                idUsuario);
        }

        // ==========================================
        // HISTORIAL DE CAMBIOS
        // ==========================================

        public static DataTable ObtenerCambios(
            int idUsuario,
            int idNotificacion)
        {
            return ModelNotificaciones.ObtenerCambios(
                idUsuario, idNotificacion);
        }

        public static Task<DataTable> ObtenerCambiosAsync(
            int idUsuario,
            int idNotificacion)
        {
            return ModelNotificaciones.ObtenerCambiosAsync(
                idUsuario, idNotificacion);
        }

        // ==========================================
        // OBTENER PREFERENCIAS
        // ==========================================

        public static DataTable ObtenerPreferencias(
            int idUsuario)
        {
            return ModelNotificaciones.ObtenerPreferencias(
                idUsuario);
        }

        public static Task<DataTable> ObtenerPreferenciasAsync(
            int idUsuario)
        {
            return ModelNotificaciones.ObtenerPreferenciasAsync(
                idUsuario);
        }

        // ==========================================
        // GUARDAR PREFERENCIAS
        // ==========================================

        public static void GuardarPreferencias(
            int idUsuario,
            bool emergentes,
            bool sonido,
            bool solicitudes)
        {
            ModelNotificaciones.GuardarPreferencias(
                idUsuario,
                emergentes,
                sonido,
                solicitudes);
        }

        public static Task GuardarPreferenciasAsync(
            int idUsuario,
            bool emergentes,
            bool sonido,
            bool solicitudes)
        {
            return ModelNotificaciones.GuardarPreferenciasAsync(
                idUsuario,
                emergentes,
                sonido,
                solicitudes);
        }
    }
}
