using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    public class ModelReestablecerCredenciales
    {
        private ModelReestablecerCredenciales() { }

        // Exclusivo para el cambio obligatorio tras un inicio de sesión válido.
        // La recuperación por PIN usa ModelRecuperarContrasena.ActualizarContrasena.
        public static bool ActualizarContrasena(string nombreUsuario, string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || !ContrasenaSegura(nuevaContrasena))
                return false;

            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return false;

                const string sql = @"UPDATE dbo.usuarios
                    SET clave = @Clave,
                        debe_cambiar_clave = 0,
                        intentos_fallidos = 0
                    WHERE nombre_usuario = @NombreUsuario
                      AND id_estado_usuario = 1
                      AND debe_cambiar_clave = 1
                      AND (bloqueado_hasta IS NULL OR bloqueado_hasta <= GETDATE())";

                using (var cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@Clave", EncriptarContrasena(nuevaContrasena));
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario.Trim());
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
        }

        private static bool ContrasenaSegura(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 8 || clave.Length > 128)
                return false;
            bool mayuscula = false, minuscula = false, numero = false, simbolo = false;
            foreach (char c in clave)
            {
                if (char.IsWhiteSpace(c)) return false;
                if (char.IsUpper(c)) mayuscula = true;
                else if (char.IsLower(c)) minuscula = true;
                else if (char.IsDigit(c)) numero = true;
                else simbolo = true;
            }
            return mayuscula && minuscula && numero && simbolo;
        }

        private static string EncriptarContrasena(string contrasena)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                var builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
