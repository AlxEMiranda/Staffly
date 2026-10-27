using Controlador;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            // PRIMERO: Verificar si existen los archivos de configuración
            if (!ExistenArchivosConfiguracion())
            {
                // No hay configuración guardada - Ir directo al asistente de conexión
                IniciarAsistenteCompleto();
                return;
            }

            // SEGUNDO: Cargar la configuración guardada
            CargarConfiguracionGuardada();

            // TERCERO: Verificar el estado de la configuración en la base de datos
            int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();

            switch (estado)
            {
                case -1:
                    // Error de conexión - Mostrar asistente completo para reconfigurar
                    MessageBox.Show("No se pudo establecer conexión con la base de datos.\n" +
                                  "Se iniciará el asistente de configuración desde el inicio.",
                                  "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    IniciarAsistenteCompleto();
                    break;

                case 0:
                    // Todo completo (hay empresa y al menos 1 usuario) - Ir directo al Login
                    IrAlLogin();
                    break;

                case 1:
                    // No hay empresa - Asistente completo (empresa + admin)
                    IniciarAsistenteCompleto();
                    break;

                case 2:
                    // Ya hay empresa - Solo falta el usuario administrador
                    IniciarDesdeAdministrador();
                    break;

                default:
                    MessageBox.Show("Estado de configuración no reconocido.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }

        }

        /// <summary>
        /// Verifica si existen los archivos de configuración de conexión
        /// </summary>
        private bool ExistenArchivosConfiguracion()
        {
            string rutaEjecutable = AppDomain.CurrentDomain.BaseDirectory;
            string rutaArchivo = Path.Combine(rutaEjecutable, "ConfigIp.Dat");
            return File.Exists(rutaArchivo);
        }

        /// <summary>
        /// Carga la configuración guardada desde los archivos serializados
        /// </summary>
        private void CargarConfiguracionGuardada()
        {
            string rutaEjecutable = AppDomain.CurrentDomain.BaseDirectory;

            ControllerConfiguracion.Ip = Serializar.DeserializarObjeto<string>(
                Path.Combine(rutaEjecutable, "ConfigIp.Dat")) ?? "";
            ControllerConfiguracion.Port = Serializar.DeserializarObjeto<string>(
                Path.Combine(rutaEjecutable, "ConfigPort.Dat")) ?? "";
            ControllerConfiguracion.Database = Serializar.DeserializarObjeto<string>(
                Path.Combine(rutaEjecutable, "ConfigDatabase.Dat")) ?? "";
            ControllerConfiguracion.User = Serializar.DeserializarObjeto<string>(
                Path.Combine(rutaEjecutable, "ConfigUser.Dat")) ?? "";
            ControllerConfiguracion.Password = Serializar.DeserializarObjeto<string>(
                Path.Combine(rutaEjecutable, "ConfigClave.Dat")) ?? "";
        }

        /// <summary>
        /// Inicia el asistente completo desde el formulario de conexión
        /// </summary>
        private void IniciarAsistenteCompleto()
        {
            FrmConexion frmConexion = new FrmConexion();
            frmConexion.Show();
            this.Hide();
        }

        /// <summary>
        /// Inicia el asistente desde el registro de administrador (ya existe empresa)
        /// </summary>
        private void IniciarDesdeAdministrador()
        {
            FrmPrimerUsuario frmAdmin = new FrmPrimerUsuario();
            frmAdmin.Show();
            this.Hide();
        }

        /// <summary>
        /// Redirige al formulario de Login
        /// </summary>
        private void IrAlLogin()
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Hide();
        }

    }
}
