using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    public class ControllerVerificacionEstado
    {
        private ControllerVerificacionEstado() { }

        /// <summary>
        /// Verifica el estado completo de la configuración inicial.
        /// Retorna un código:
        /// 0 = Todo completo (hay empresa y al menos 1 usuario) → Ir al Login
        /// 1 = No hay empresa → Asistente completo (empresa + admin)
        /// 2 = Hay empresa pero no hay usuario → Solo falta admin
        /// -1 = Error de conexión
        /// </summary>
        public static int VerificarEstadoConfiguracion()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return -1; // No hay conexión válida
                    }

                    bool hayEmpresa = ModeloVerificacionEstado.ExisteEmpresa(conexion);
                    bool hayAdmin = ModeloVerificacionEstado.ExisteUsuarioAdministrador(conexion);

                    // Si hay empresa Y al menos 1 usuario → Todo completo
                    if (hayEmpresa && hayAdmin)
                    {
                        return 0;
                    }

                    // Si no hay empresa → Mostrar todo (empresa + admin)
                    if (!hayEmpresa)
                    {
                        return 1;
                    }

                    // Si hay empresa pero no hay usuario → Solo falta admin
                    if (hayEmpresa && !hayAdmin)
                    {
                        return 2;
                    }

                    return 0; // Por defecto
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en verificación: {ex.Message}");
                return -1;
            }
        }
    }
}
