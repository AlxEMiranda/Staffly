using Microsoft.Data.SqlClient;
using Modelo.DataAccess; // Namespace donde están AppConfig y DbConnectionHelper
using System;

namespace Modelo
{
    // Clase encargada de verificar el estado inicial de la base de datos
    public class ModelVerificacionEstado
    {
        private ModelVerificacionEstado() { }

        // Verifica si el sistema está configurado completamente
        // Retorna: 0 (Listo), 1 (Falta empresa), 2 (Falta admin), -1 (Error conexión)
        public static int VerificarEstado()
        {
            // Obtiene la conexión usando el helper interno (lee AppConfig automáticamente)
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) return -1;

                var hayEmpresa = ExisteEmpresa(conexion);
                var hayAdmin = ExisteUsuarioAdministrador(conexion);

                // Si hay empresa y administrador, el sistema está listo
                if (hayEmpresa && hayAdmin) return 0;

                // Si no hay empresa, falta todo el asistente de configuración
                if (!hayEmpresa) return 1;

                // Si hay empresa pero no admin, solo falta crear el usuario administrador
                if (hayEmpresa && !hayAdmin) return 2;

                return 0;
            }
        }

        // Consulta si existe al menos un registro en la tabla empresa
        private static bool ExisteEmpresa(SqlConnection conexion)
        {
            try
            {
                var query = "SELECT COUNT(*) FROM empresa";
                using (var cmd = new SqlCommand(query, conexion))
                {
                    var cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar empresa: {ex.Message}");
                return false;
            }
        }

        // Consulta si existe al menos un usuario con rol de administrador (id_rol = 1)
        private static bool ExisteUsuarioAdministrador(SqlConnection conexion)
        {
            try
            {
                var query = "SELECT COUNT(*) FROM usuarios WHERE id_rol = 1";
                using (var cmd = new SqlCommand(query, conexion))
                {
                    var cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar usuario admin: {ex.Message}");
                return false;
            }
        }
    }
}