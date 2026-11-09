using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;

namespace Modelo
{
    public static class ModelPermisos
    {
        public static HashSet<string> ObtenerPermisosEfectivos(int idUsuario)
        {
            var permisos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (idUsuario <= 0) return permisos;

            using (SqlConnection cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null)
                    throw new InvalidOperationException("No se pudo conectar a SQL Server.");
                if (cn.State != ConnectionState.Open) cn.Open();

                const string sql = @"
                                SELECT DISTINCT p.permiso
                                FROM dbo.usuarios u
                                INNER JOIN dbo.permisos p ON
                                 (EXISTS (SELECT 1 FROM dbo.permisos_usuario pu
                                          WHERE pu.id_usuario=u.id_usuario AND pu.id_permiso=p.id_permiso)
                                  OR (NOT EXISTS (SELECT 1 FROM dbo.permisos_usuario pu
                                                  WHERE pu.id_usuario=u.id_usuario)
                                      AND EXISTS (SELECT 1 FROM dbo.permisos_rol pr
                                                  WHERE pr.id_rol=u.id_rol AND pr.id_permiso=p.id_permiso)))
                                INNER JOIN dbo.roles r ON r.id_rol=u.id_rol
                                WHERE u.id_usuario=@id_usuario
                                  AND u.id_estado_usuario=1
                                  AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta<=GETDATE())
                                  AND (p.solo_administrador=0 OR r.rol='Administrador');";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@id_usuario", SqlDbType.Int).Value = idUsuario;
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read()) permisos.Add(reader.GetString(0));
                }
            }
            return permisos;
        }

        public static bool TienePermiso(int idUsuario, string permiso)
        {
            return !string.IsNullOrWhiteSpace(permiso) &&
                   ObtenerPermisosEfectivos(idUsuario).Contains(permiso);
        }

        public static void ExigirPermiso(int idUsuario, string permiso)
        {
            if (!TienePermiso(idUsuario, permiso))
                throw new UnauthorizedAccessException("No tiene permiso para: " + permiso);
        }
    }
}
