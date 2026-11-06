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
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string rutaConfig = Path.Combine(baseDir, "ConfigIp.Dat");

            if (File.Exists(rutaConfig))
            {
                // Cargar config temporalmente para verificar estado
                ControllerConfiguracion.Ip = Serializar.DeserializarObjeto<string>(Path.Combine(baseDir, "ConfigIp.Dat")) ?? "";
                ControllerConfiguracion.Port = Serializar.DeserializarObjeto<string>(Path.Combine(baseDir, "ConfigPort.Dat")) ?? "";
                ControllerConfiguracion.Database = Serializar.DeserializarObjeto<string>(Path.Combine(baseDir, "ConfigDatabase.Dat")) ?? "";
                ControllerConfiguracion.User = Serializar.DeserializarObjeto<string>(Path.Combine(baseDir, "ConfigUser.Dat")) ?? "";

                // La contraseña va cifrada con DPAPI
                string rutaClave = Path.Combine(baseDir, "ConfigClave.Dat");
                string clave = Serializar.DeserializarProtegido<string>(rutaClave);

                if (clave == null)
                {
                    // Formato antiguo (texto plano): se lee y se vuelve a guardar cifrado
                    clave = Serializar.DeserializarObjeto<string>(rutaClave);
                    if (clave != null) Serializar.SerializarProtegido(rutaClave, clave);
                }
                ControllerConfiguracion.Password = clave ?? "";

                try
                {
                    int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();

                    if (estado != 0)
                    {
                        startupForm = new FrmBienvenida();
                    }
                    else
                    {
                        int? idGuardado = SesionLocal.Leer();

                        if (idGuardado.HasValue && ControllerLogin.RestaurarSesion(idGuardado.Value) == 0)
                        {
                            // Sesión restaurada y revalidada en la BD: entra directo
                            startupForm = new FrmContenedor();
                        }
                        else
                        {
                            // Sin sesión válida: se limpia el archivo y se muestra el login
                            SesionLocal.Borrar();
                            startupForm = new FrmLogin();
                        }
                    }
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

            // Usar ApplicationContext vacío desacopla la vida de la app del formulario inicial
            var context = new ApplicationContext();
            startupForm.Show();

            // Si el formulario inicial se cierra y no queda ninguno abierto, termina la app
            startupForm.FormClosed += (s, e) =>
            {
                if (Application.OpenForms.Count == 0) Application.Exit();
            };

            Application.Run(context);
        }
    }
}