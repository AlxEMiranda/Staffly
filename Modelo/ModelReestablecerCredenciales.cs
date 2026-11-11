using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.Diagnostics;

namespace Modelo
{
    // Actualiza la contraseña del primer acceso bajo condiciones de seguridad.
    public class ModelReestablecerCredenciales
    {
        private ModelReestablecerCredenciales() { }

        // Solo cambio obligatorio; la recuperación por PIN tiene un modelo independiente.
        public static bool ActualizarContrasena(string nombreUsuario, string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                !SeguridadContrasenas.EsSegura(nuevaContrasena))
                return false;

            nombreUsuario = nombreUsuario.Trim();

            if (ModelRecuperarContrasena.ContieneNombreUsuario(nombreUsuario, nuevaContrasena))
                return false;

            try
            {
                using (SqlConnection cn = DbConnectionHelper.GetConexion())
                {
                    if (cn.State != ConnectionState.Open) cn.Open();
                    using (SqlTransaction tx = cn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            const string sqlConsultar = @"
                                SELECT u.id_usuario, u.clave
                                FROM dbo.usuarios u WITH (UPDLOCK, HOLDLOCK)
                                LEFT JOIN dbo.colaboradores c
                                    ON c.id_colaborador = u.id_colaborador
                                WHERE u.nombre_usuario COLLATE Latin1_General_100_BIN2
                                    = @usuario COLLATE Latin1_General_100_BIN2
                                  AND u.id_estado_usuario = 1
                                  AND u.debe_cambiar_clave = 1
                                  AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta <= GETDATE())
                                  AND (u.id_colaborador IS NULL OR c.id_estado_colaborador = 1);";

                            int idUsuario;
                            string hashActual;
                            using (SqlCommand cmd = new SqlCommand(sqlConsultar, cn, tx))
                            {
                                cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 40).Value = nombreUsuario;
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) return false;
                                    idUsuario = Convert.ToInt32(reader["id_usuario"]);
                                    hashActual = Convert.ToString(reader["clave"]) ?? "";
                                }
                            }

                            bool esHashLegado;
                            if (SeguridadContrasenas.Verificar(nuevaContrasena, hashActual, out esHashLegado))
                                return false;

                            const string sqlActualizar = @"
                                UPDATE dbo.usuarios
                                SET clave = @clave, debe_cambiar_clave = 0,
                                    intentos_fallidos = 0, bloqueado_hasta = NULL
                                WHERE id_usuario = @id AND debe_cambiar_clave = 1;";

                            using (SqlCommand cmd = new SqlCommand(sqlActualizar, cn, tx))
                            {
                                cmd.Parameters.Add("@clave", SqlDbType.VarChar, 2000).Value =
                                    SeguridadContrasenas.CrearHash(nuevaContrasena);
                                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;
                                if (cmd.ExecuteNonQuery() != 1) return false;
                            }

                            tx.Commit();
                            return true;
                        }
                        catch
                        {
                            try { tx.Rollback(); } catch { }
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error al actualizar contraseña obligatoria: " + ex);
                return false;
            }
        }
    }
}
