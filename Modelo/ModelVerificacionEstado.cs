using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;

namespace Modelo
{
    /// <summary>Determina qué parte del primer uso está pendiente.</summary>
    public class ModelVerificacionEstado
    {
        private ModelVerificacionEstado() { }

        /// <summary>0 listo, 1 falta empresa, 2 falta administrador, -1 error.</summary>
        public static int VerificarEstado()
        {
            try
            {
                using (SqlConnection cn = DbConnectionHelper.GetConexion())
                {
                    // No confundir errores de SQL con ausencia de registros.
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.empresa) THEN 1 ELSE 0 END", cn))
                    {
                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0) return 1;
                    }

                    // Se valida el nombre del rol además del ID definido por el script.
                    const string sql = @"SELECT CASE WHEN EXISTS (
                        SELECT 1 FROM dbo.usuarios u
                        INNER JOIN dbo.roles r ON r.id_rol = u.id_rol
                        WHERE u.id_rol = @rol AND r.rol = 'Administrador'
                    ) THEN 1 ELSE 0 END";
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add("@rol", SqlDbType.Int).Value = 1;
                        return Convert.ToInt32(cmd.ExecuteScalar()) == 1 ? 0 : 2;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Estado de instalación: " + ex.Message);
                return -1;
            }
        }
    }
}
