using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;

namespace Modelo
{
    /// <summary>Registra exclusivamente la empresa del primer uso.</summary>
    public class ModelRegistroEmpresa
    {
        private ModelRegistroEmpresa() { }

        /// <summary>Devuelve true si se insertó la primera empresa.</summary>
        public static bool RegistrarEmpresa(string nombreEmpresa, string nit, string nrc,
            string correo, string telefono, string direccion)
        {
            // Las validaciones visuales se realizan en el formulario.
            // El modelo también comprueba los datos mínimos antes de acceder a SQL.
            if (string.IsNullOrWhiteSpace(nombreEmpresa) || string.IsNullOrWhiteSpace(nit) ||
                string.IsNullOrWhiteSpace(nrc) || string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(telefono) || string.IsNullOrWhiteSpace(direccion))
                return false;

            try
            {
                // DbConnectionHelper devuelve una conexión abierta.
                using (SqlConnection cn = DbConnectionHelper.GetConexion())
                using (SqlTransaction tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Bloquear la tabla durante la comprobación evita inserciones simultáneas.
                        using (SqlCommand verificar = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.empresa WITH (TABLOCKX, HOLDLOCK)", cn, tx))
                        {
                            if (Convert.ToInt32(verificar.ExecuteScalar()) != 0)
                            {
                                tx.Rollback();
                                return false;
                            }
                        }

                        // La restricción chk_empresa_singleton también protege la base.
                        const string sql = @"INSERT INTO dbo.empresa
                            (nombre_empresa, nit, nrc, correo, telefono, direccion)
                            VALUES (@nombre, @nit, @nrc, @correo, @telefono, @direccion)";
                        using (SqlCommand cmd = new SqlCommand(sql, cn, tx))
                        {
                            cmd.Parameters.Add("@nombre", SqlDbType.VarChar, 120).Value = nombreEmpresa.Trim();
                            cmd.Parameters.Add("@nit", SqlDbType.VarChar, 20).Value = nit.Trim();
                            cmd.Parameters.Add("@nrc", SqlDbType.VarChar, 20).Value = nrc.Trim();
                            cmd.Parameters.Add("@correo", SqlDbType.VarChar, 120).Value = correo.Trim();
                            cmd.Parameters.Add("@telefono", SqlDbType.VarChar, 20).Value = telefono.Trim();
                            cmd.Parameters.Add("@direccion", SqlDbType.VarChar, 200).Value = direccion.Trim();
                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                tx.Rollback();
                                return false;
                            }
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
            catch (Exception ex)
            {
                // El modelo registra el fallo técnico; no muestra ventanas.
                System.Diagnostics.Debug.WriteLine("Registro de empresa: " + ex.Message);
                return false;
            }
        }
    }
}
