using Controlador;
using Staffly.Utilidades;
using System;
using System.IO;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>Permite configurar y probar SQL Server.</summary>
    public partial class FrmConexion : Form
    {
        public FrmConexion()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            DeserializarCampos();
        }

        /// <summary>Transfiere la configuración al controlador.</summary>
        public void ConfigServer()
        {
            ControllerConfiguracion.Cargar(txtIp.Text.Trim(), txtPort.Text.Trim(),
                txtDatabase.Text.Trim(), txtUser.Text.Trim(), txtClave.Text);
        }

        /// <summary>Guarda los datos; la contraseña se protege mediante DPAPI.</summary>
        public void SerializarCampos()
        {
            string ruta = AppDomain.CurrentDomain.BaseDirectory;
            // Ejecutar todas las escrituras para detectar fallos de cada archivo.
            bool a = Serializar.SerializarObjeto(Path.Combine(ruta, "ConfigIp.Dat"), txtIp.Text.Trim());
            bool b = Serializar.SerializarObjeto(Path.Combine(ruta, "ConfigPort.Dat"), txtPort.Text.Trim());
            bool c = Serializar.SerializarObjeto(Path.Combine(ruta, "ConfigDatabase.Dat"), txtDatabase.Text.Trim());
            bool d = Serializar.SerializarObjeto(Path.Combine(ruta, "ConfigUser.Dat"), txtUser.Text.Trim());
            bool e = Serializar.SerializarProtegido(Path.Combine(ruta, "ConfigClave.Dat"), txtClave.Text);
            if (!(a && b && c && d && e))
                throw new IOException("No fue posible guardar todos los archivos de configuración.");
        }

        /// <summary>Recupera datos guardados sin mostrar errores técnicos.</summary>
        public void DeserializarCampos()
        {
            string ruta = AppDomain.CurrentDomain.BaseDirectory;
            txtIp.Text = Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigIp.Dat")) ?? "";
            txtPort.Text = Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigPort.Dat")) ?? "";
            txtDatabase.Text = Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigDatabase.Dat")) ?? "";
            txtUser.Text = Serializar.DeserializarObjeto<string>(Path.Combine(ruta, "ConfigUser.Dat")) ?? "";
            string rutaClave = Path.Combine(ruta, "ConfigClave.Dat");
            string clave = Serializar.DeserializarProtegido<string>(rutaClave);
            if (clave == null)
            {
                clave = Serializar.DeserializarObjeto<string>(rutaClave);
                if (clave != null) Serializar.SerializarProtegido(rutaClave, clave);
            }
            txtClave.Text = clave ?? "";
        }

        /// <summary>Comprueba los campos obligatorios de la vista.</summary>
        private bool ValidarCampos()
        {
            if (!string.IsNullOrWhiteSpace(txtIp.Text) &&
                !string.IsNullOrWhiteSpace(txtDatabase.Text)) return true;
            MessageBox.Show(this, "Ingrese el servidor y la base de datos.",
                "Campos obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        /// <summary>Prueba conexión, comprueba instalación y navega.</summary>
        private void btnContinuar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            btnContinuar.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                // La conexión se prueba antes de guardar credenciales.
                ConfigServer();
                if (!ControllerConfiguracion.ProbarConexion())
                {
                    MessageBox.Show(this, "No se pudo conectar con SQL Server. Verifique los datos.",
                        "Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();
                if (estado == -1)
                {
                    MessageBox.Show(this, "La conexión funciona, pero no se pudo consultar la instalación.",
                        "Verificación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Form siguiente;
                switch (estado)
                {
                    case 0: siguiente = new FrmLogin(); break;
                    case 1: siguiente = new FrmRegistroEmpresa(); break;
                    case 2: siguiente = new FrmPrimerUsuario(); break;
                    default:
                        MessageBox.Show(this, "Estado de instalación no reconocido.", "Error");
                        return;
                }

                // Guardar solo cuando se haya verificado la instalación.
                SerializarCampos();
                NavegacionPrimerUso.Avanzar(this, siguiente);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo configurar la conexión: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnContinuar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
