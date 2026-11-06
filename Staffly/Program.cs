using Controlador;
using Staffly.Utilidades;
using System;
using System.IO;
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

            // Determinar qué form mostrar primero
            Form startupForm;
            string rutaConfig = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigIp.Dat");

            if (File.Exists(rutaConfig))
            {
                // Cargar config temporalmente para verificar estado
                ControllerConfiguracion.Ip = Serializar.DeserializarObjeto<string>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigIp.Dat")) ?? "";
                ControllerConfiguracion.Port = Serializar.DeserializarObjeto<string>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigPort.Dat")) ?? "";
                ControllerConfiguracion.Database = Serializar.DeserializarObjeto<string>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigDatabase.Dat")) ?? "";
                ControllerConfiguracion.User = Serializar.DeserializarObjeto<string>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigUser.Dat")) ?? "";
                ControllerConfiguracion.Password = Serializar.DeserializarObjeto<string>(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigClave.Dat")) ?? "";

                try
                {
                    int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();
                    startupForm = (estado == 0) ? new FrmLogin() : new FrmBienvenida();
                }
                catch
                {
                    startupForm = new FrmBienvenida();
                }
            }
            else
            {
                startupForm = new FrmBienvenida();
            }

            // SOLUCIÓN DEFINITIVA: Usar ApplicationContext vacío
            // Esto desacopla la vida de la app del formulario inicial
            var context = new ApplicationContext();
            startupForm.Show();

            // Manejar cierre seguro desde cualquier punto
            startupForm.FormClosed += (s, e) =>
            {
                if (Application.OpenForms.Count == 0) Application.Exit();
            };

            Application.Run(context);
        }
    }
}