using Modelo;
using System;
using System.Collections.Generic;

namespace Controlador
{
    public static class ControllerPermisos
    {
        public static HashSet<string> ObtenerMisPermisos()
        {
            return ModelPermisos.ObtenerPermisosEfectivos(ControllerLogin.IdUsuario);
        }

        public static bool TengoPermiso(string permiso)
        {
            return ModelPermisos.TienePermiso(ControllerLogin.IdUsuario, permiso);
        }

        public static void ExigirPermiso(string permiso)
        {
            ModelPermisos.ExigirPermiso(ControllerLogin.IdUsuario, permiso);
        }
    }
}
