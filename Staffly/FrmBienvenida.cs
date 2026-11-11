using Controlador;
using Staffly.Utilidades;
using System;
using System.IO;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>Pantalla de entrada al asistente de primer uso.</summary>
    public partial class FrmBienvenida : Form
    {
        public FrmBienvenida() { InitializeComponent(); }

        /// <summary>Selecciona el paso pendiente de instalación.</summary>
        private void btnBienvenida_Click(object sender, EventArgs e)
        {
            // Si no hay archivos de conexión, iniciar el asistente completo.
            if (!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigIp.Dat")))
            {
                NavegacionPrimerUso.Avanzar(this, new FrmConexion());
                return;
            }

            // Cargar la configuración desde los archivos existentes.
            try
            {
                string ruta = AppDomain.CurrentDomain.BaseDirectory;
                string rutaClave = Path.Combine(ruta, "ConfigClave.Dat");
                string clave = Serializar.DeserializarProtegido<string>(rutaClave);
                if (clave == null)
                {
                    clave = Serializar.DeserializarObjeto<string>(rutaClave);
                    if (clave != null) Serializar.SerializarProtegido(rutaClave, clave);
                }
                ControllerConfiguracion.Cargar(
                    Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigIp.Dat")) ?? "",
                    Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigPort.Dat")) ?? "",
                    Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigDatabase.Dat")) ?? "",
                    Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigUser.Dat")) ?? "",
                    clave ?? "");

                int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();
                switch (estado)
                {
                    case 0: NavegacionPrimerUso.Avanzar(this, new FrmLogin()); break;
                    case 1: NavegacionPrimerUso.Avanzar(this, new FrmRegistroEmpresa()); break;
                    case 2: NavegacionPrimerUso.Avanzar(this, new FrmPrimerUsuario()); break;
                    default:
                        // Si falla la conexión, no se debe registrar otra empresa.
                        MessageBox.Show(this, "No fue posible verificar la instalación. Revise la conexión.",
                            "Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        NavegacionPrimerUso.Avanzar(this, new FrmConexion());
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo cargar la configuración: " + ex.Message,
                    "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
