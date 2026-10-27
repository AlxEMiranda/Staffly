using Controlador;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Verificar si el primer uso ya fue completado
            if (EsPrimerUsoCompletado())
            {
                // Ya se completó la configuración inicial → Ir directo al Login
                Application.Run(new FrmLogin());
            }
            else
            {
                // Aún no se completa el primer uso → Mostrar pantalla de bienvenida "Hola"
                Application.Run(new FrmBienvenida());
            }
        }

        /// <summary>
        /// Verifica si el primer uso ya fue completado.
        /// Usa el ControllerVerificacionEstado existente sin modificarlo.
        /// </summary>
        private static bool EsPrimerUsoCompletado()
        {
            try
            {
                // 1. Verificar si existen los archivos de configuración
                string rutaEjecutable = AppDomain.CurrentDomain.BaseDirectory;
                string rutaArchivoConfig = Path.Combine(rutaEjecutable, "ConfigIp.Dat");

                if (!File.Exists(rutaArchivoConfig))
                {
                    return false; // No hay configuración guardada
                }

                // 2. Cargar la configuración guardada usando el método existente en FrmBienvenida
                // (Ya que FrmBienvenida tiene el método CargarConfiguracionGuardada)
                // Pero como estamos en Program.cs, debemos cargarla aquí también

                ControllerConfiguracion.Ip = Utilidades.Serializar.DeserializarObjeto<string>(
                    Path.Combine(rutaEjecutable, "ConfigIp.Dat")) ?? "";
                ControllerConfiguracion.Port = Utilidades.Serializar.DeserializarObjeto<string>(
                    Path.Combine(rutaEjecutable, "ConfigPort.Dat")) ?? "";
                ControllerConfiguracion.Database = Utilidades.Serializar.DeserializarObjeto<string>(
                    Path.Combine(rutaEjecutable, "ConfigDatabase.Dat")) ?? "";
                ControllerConfiguracion.User = Utilidades.Serializar.DeserializarObjeto<string>(
                    Path.Combine(rutaEjecutable, "ConfigUser.Dat")) ?? "";
                ControllerConfiguracion.Password = Utilidades.Serializar.DeserializarObjeto<string>(
                    Path.Combine(rutaEjecutable, "ConfigClave.Dat")) ?? "";

                // 3. Usar el ControllerVerificacionEstado existente (sin modificarlo)
                int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();

                // Si retorna 0, significa que todo está completo
                return estado == 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar estado del primer uso: {ex.Message}");
                return false; // En caso de error, mostrar la bienvenida
            }
        }
    }
}
