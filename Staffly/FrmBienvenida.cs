using Controlador;
using Staffly.Utilidades;
using System;
using System.IO;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmBienvenida : Form
    {
        public FrmBienvenida()
        {
            InitializeComponent();
        }

        private void btnBienvenida_Click(object sender, EventArgs e)
        {
            // 1. Verificar si existen archivos de configuración local
            if (!ExistenArchivosConfiguracion())
            {
                IniciarAsistenteCompleto();
                return;
            }

            // 2. Cargar configuración guardada en memoria
            CargarConfiguracionGuardada();

            // 3. Verificar estado real en base de datos a través del Controlador
            int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();

            switch (estado)
            {
                case -1:
                    // Error de conexión: reconfigurar desde cero
                    MessageBox.Show("No se pudo conectar a la base de datos.\nSe iniciará el asistente de configuración.",
                                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    IniciarAsistenteCompleto();
                    break;

                case 0:
                    // Sistema listo: ir al login
                    IrAlLogin();
                    break;

                case 1:
                    // Falta empresa: asistente completo
                    IniciarAsistenteCompleto();
                    break;

                case 2:
                    // Falta administrador: solo registro de usuario
                    IniciarDesdeAdministrador();
                    break;

                default:
                    MessageBox.Show("Estado de configuración no reconocido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        // Verifica existencia de archivo de configuración IP como indicador
        private bool ExistenArchivosConfiguracion()
        {
            string rutaBase = AppDomain.CurrentDomain.BaseDirectory;
            return File.Exists(Path.Combine(rutaBase, "ConfigIp.Dat"));
        }

        // Carga datos serializados usando el método unificado del Controlador
        private void CargarConfiguracionGuardada()
        {
            string rutaBase = AppDomain.CurrentDomain.BaseDirectory;

            ControllerConfiguracion.Cargar(
                Serializar.DeserializarObjeto<string>(Path.Combine(rutaBase, "ConfigIp.Dat")) ?? "",
                Serializar.DeserializarObjeto<string>(Path.Combine(rutaBase, "ConfigPort.Dat")) ?? "",
                Serializar.DeserializarObjeto<string>(Path.Combine(rutaBase, "ConfigDatabase.Dat")) ?? "",
                Serializar.DeserializarObjeto<string>(Path.Combine(rutaBase, "ConfigUser.Dat")) ?? "",
                Serializar.DeserializarObjeto<string>(Path.Combine(rutaBase, "ConfigClave.Dat")) ?? ""
            );
        }

        private void IniciarAsistenteCompleto()
        {
            var frm = new FrmConexion();
            frm.Show();
            this.Hide();
        }

        private void IniciarDesdeAdministrador()
        {
            var frm = new FrmPrimerUsuario();
            frm.Show();
            this.Hide();
        }

        private void IrAlLogin()
        {
            var frm = new FrmLogin();
            frm.Show();
            this.Hide();
        }
    }
}