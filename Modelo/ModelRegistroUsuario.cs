using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;

namespace Modelo
{
    /// <summary>Registra usuarios con contraseñas PBKDF2.</summary>
    public class ModeloRegistroUsuario
    {
        private const int RolAdministrador = 1;
        private ModeloRegistroUsuario() { }

        /// <summary>Registro general. Su autorización corresponde al módulo que lo invoque.</summary>
        public static bool RegistrarUsuario(string usuario, string nombre, string correo,
            string contrasena, int idRol)
        {
            if (!DatosValidos(usuario, nombre, correo, contrasena) || idRol <= 0)
                return false;
            try
            {
                using (SqlConnection cn = DbConnectionHelper.GetConexion())
                    return Insertar(cn, null, usuario, nombre, correo, contrasena, idRol);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Registro de usuario: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Registra el primer administrador y marca primer_uso_completado=1
        /// en la misma transacción. No permite repetir la operación.
        /// </summary>
        public static bool RegistrarPrimerAdministrador(string usuario, string nombre,
            string correo, string contrasena)
        {
            if (!DatosValidos(usuario, nombre, correo, contrasena)) return false;
            try
            {
                using (SqlConnection cn = DbConnectionHelper.GetConexion())
                using (SqlTransaction tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // La tabla se bloquea para evitar dos administradores iniciales simultáneos.
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.usuarios WITH (TABLOCKX, HOLDLOCK) WHERE id_rol = @rol", cn, tx))
                        {
                            cmd.Parameters.Add("@rol", SqlDbType.Int).Value = RolAdministrador;
                            if (Convert.ToInt32(cmd.ExecuteScalar()) != 0)
                            {
                                tx.Rollback();
                                return false;
                            }
                        }

                        // Confirmar que la empresa ya se registró.
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.empresa", cn, tx))
                        {
                            if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                            {
                                tx.Rollback();
                                return false;
                            }
                        }

                        // El script suministrado crea Administrador como id_rol=1.
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.roles WHERE id_rol = @rol AND rol = 'Administrador'", cn, tx))
                        {
                            cmd.Parameters.Add("@rol", SqlDbType.Int).Value = RolAdministrador;
                            if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                            {
                                tx.Rollback();
                                return false;
                            }
                        }

                        if (!Insertar(cn, tx, usuario, nombre, correo, contrasena, RolAdministrador))
                        {
                            tx.Rollback();
                            return false;
                        }

                        // Completar el primer uso en la misma transacción del alta.
                        using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.configuraciones
                            SET valor = '1' WHERE clave = 'primer_uso_completado'", cn, tx))
                        {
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
                System.Diagnostics.Debug.WriteLine("Primer administrador: " + ex.Message);
                return false;
            }
        }

        /// <summary>Valida los campos mínimos sin mostrar mensajes.</summary>
        private static bool DatosValidos(string usuario, string nombre, string correo, string clave)
        {
            return !string.IsNullOrWhiteSpace(usuario) && usuario.Trim().Length <= 40 &&
                !string.IsNullOrWhiteSpace(nombre) && nombre.Trim().Length <= 120 &&
                !string.IsNullOrWhiteSpace(correo) && correo.Trim().Length <= 120 &&
                SeguridadContrasenas.EsSegura(clave);
        }

        /// <summary>Inserta el usuario; acepta una transacción existente o null.</summary>
        private static bool Insertar(SqlConnection cn, SqlTransaction tx, string usuario,
            string nombre, string correo, string clave, int rol)
        {
            const string sql = @"INSERT INTO dbo.usuarios
                (nombre_usuario, nombre, correo, clave, debe_cambiar_clave,
                 intentos_fallidos, id_rol, id_estado_usuario)
                VALUES (@usuario, @nombre, @correo, @clave, 1, 0, @rol, 1)";
            using (SqlCommand cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 40).Value = usuario.Trim();
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar, 120).Value = nombre.Trim();
                cmd.Parameters.Add("@correo", SqlDbType.VarChar, 120).Value = correo.Trim();
                cmd.Parameters.Add("@clave", SqlDbType.VarChar, 2000).Value = SeguridadContrasenas.CrearHash(clave);
                cmd.Parameters.Add("@rol", SqlDbType.Int).Value = rol;
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}
