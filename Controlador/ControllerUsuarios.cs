using Modelo;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerUsuarios
    {
        private ControllerUsuarios() { }

        public static DataTable ObtenerUsuarios(string filtro) => ModelUsuarios.ObtenerUsuarios(filtro);
        public static DataTable ObtenerColaboradoresDisponibles(string filtro, int idUsuario = 0)
            => ModelUsuarios.ObtenerColaboradoresDisponibles(filtro, idUsuario);
        public static DataTable ObtenerRoles() => ModelUsuarios.ObtenerRoles();
        public static DataTable ObtenerPermisos() => ModelUsuarios.ObtenerPermisos();
        public static DataTable ObtenerPermisosRol(int idRol) => ModelUsuarios.ObtenerPermisosRol(idRol);
        public static DataTable ObtenerPermisosUsuario(int idUsuario) => ModelUsuarios.ObtenerPermisosUsuario(idUsuario);
        public static DataTable ObtenerUsuario(int idUsuario) => ModelUsuarios.ObtenerUsuario(idUsuario);
        public static string GenerarNombreUsuario(string nombre) => ModelUsuarios.GenerarNombreUsuario(nombre);
        public static string GenerarContrasena() => ModelUsuarios.GenerarContrasena();
        public static bool ExisteNombreUsuario(string nombre, int excluirId = 0)
            => ModelUsuarios.ExisteNombreUsuario(nombre, excluirId);
        public static int GuardarUsuario(int idUsuario, int idColaborador, string nombreUsuario,
            string contrasena, int idRol, int idEstado, IEnumerable<int> permisos, int? idCreador = null)
            => ModelUsuarios.GuardarUsuario(idUsuario, idColaborador, nombreUsuario,
                contrasena, idRol, idEstado, permisos, idCreador);
        public static void EnviarBienvenida(int idUsuario, string contrasenaTemporal)
            => ModelUsuarios.EnviarCorreoBienvenida(idUsuario, contrasenaTemporal);
        public static bool EliminarUsuario(int idUsuario) => ModelUsuarios.EliminarUsuario(idUsuario);
        public static void CambiarContrasena(int idUsuario, string contrasena)
            => ModelUsuarios.CambiarContrasena(idUsuario, contrasena);
        public static void RestablecerContrasenaAdministrativamente(int idUsuario,
            string nuevaContrasena, int idAdministrador, string contrasenaAdministrador)
            => ModelUsuarios.RestablecerContrasenaAdministrativamente(
                idUsuario, nuevaContrasena, idAdministrador, contrasenaAdministrador);
        public static void NotificarRestablecimientoAdministrativo(int idUsuario, string contrasenaTemporal)
            => ModelUsuarios.NotificarRestablecimientoAdministrativo(idUsuario, contrasenaTemporal);
        public static void CambiarEstadoUsuario(int idUsuario, int idEstado,
            int idAdministrador, string contrasenaAdministrador)
            => ModelUsuarios.CambiarEstadoUsuario(idUsuario, idEstado, idAdministrador, contrasenaAdministrador);
        public static void DesbloquearUsuario(int idUsuario, int idAdministrador, string contrasenaAdministrador)
            => ModelUsuarios.DesbloquearUsuario(idUsuario, idAdministrador, contrasenaAdministrador);
        public static void EliminarUsuarioDefinitivamente(int idUsuario,
            int idAdministrador, string contrasenaAdministrador)
            => ModelUsuarios.EliminarUsuarioDefinitivamente(idUsuario, idAdministrador, contrasenaAdministrador);
    }
}
