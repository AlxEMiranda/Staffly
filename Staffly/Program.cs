using Controlador;
using Staffly.Utilidades;
using System;
using System.IO;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>Punto de entrada. No restaura sesiones de usuarios.</summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form inicio = new FrmBienvenida();
            string ruta = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                // La ausencia de configuración obliga a pasar por Bienvenida.
                if (File.Exists(Path.Combine(ruta, "ConfigIp.Dat")))
                {
                    string claveRuta = Path.Combine(ruta, "ConfigClave.Dat");
                    string clave = Serializar.DeserializarProtegido<string>(claveRuta);
                    if (clave == null)
                    {
                        // Migración compatible con la versión antigua de ConfigClave.Dat.
                        clave = Serializar.DeserializarObjeto<string>(claveRuta);
                        if (clave != null) Serializar.SerializarProtegido(claveRuta, clave);
                    }
                    ControllerConfiguracion.Cargar(
                        Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigIp.Dat")) ?? "",
                        Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigPort.Dat")) ?? "",
                        Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigDatabase.Dat")) ?? "",
                        Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigUser.Dat")) ?? "",
                        clave ?? "");

                    // Solo se abre el login cuando ya hay empresa y administrador.
                    if (ControllerVerificacionEstado.VerificarEstadoConfiguracion() == 0)
                        inicio = new FrmLogin();
                }
            }
            catch (Exception ex)
            {
                // El error se registra; la pantalla de bienvenida permite reintentar.
                System.Diagnostics.Debug.WriteLine("Inicio: " + ex.Message);
            }

            // ApplicationContext permite cambiar entre formularios con Show/Hide.
            // El cierre de la raíz termina el ciclo de mensajes.
            ApplicationContext contexto = new ApplicationContext();
            inicio.FormClosed += (sender, e) => Application.ExitThread();
            inicio.Show();
            Application.Run(contexto);
        }
    }
}
