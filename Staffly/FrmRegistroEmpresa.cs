using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>Formulario para registrar la única empresa inicial.</summary>
    public partial class FrmRegistroEmpresa : Form
    {
        public FrmRegistroEmpresa()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            // No crear FrmPrimerUsuario hasta completar el registro.
        }

        /// <summary>Transfiere los datos al controlador.</summary>
        private void ConfigurarEmpresa()
        {
            ControllerRegistroEmpresa.NombreEmpresa = txtNombreEmpresa.Text.Trim();
            ControllerRegistroEmpresa.NIT = txtNIT.Text.Trim();
            ControllerRegistroEmpresa.NRC = txtNRC.Text.Trim();
            ControllerRegistroEmpresa.Correo = txtCorreo.Text.Trim();
            ControllerRegistroEmpresa.Telefono = txtTelefono.Text.Trim();
            ControllerRegistroEmpresa.Direccion = txtDireccion.Text.Trim();
        }

        /// <summary>Limpia los campos de la vista.</summary>
        public void LimpiarCampos()
        {
            txtNombreEmpresa.Clear(); txtNIT.Clear(); txtNRC.Clear();
            txtCorreo.Clear(); txtTelefono.Clear(); txtDireccion.Clear();
        }

        /// <summary>Valida los datos y registra la empresa.</summary>
        private void GuardarEmpresa()
        {
            if (Validaciones.EsVacioOBlanco(txtNombreEmpresa.Text) ||
                Validaciones.EsVacioOBlanco(txtNIT.Text) ||
                Validaciones.EsVacioOBlanco(txtNRC.Text) ||
                Validaciones.EsVacioOBlanco(txtCorreo.Text) ||
                Validaciones.EsVacioOBlanco(txtTelefono.Text) ||
                Validaciones.EsVacioOBlanco(txtDireccion.Text))
            {
                MessageBox.Show(this, "Complete todos los campos obligatorios.",
                    "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Los nombres comerciales pueden contener números y signos válidos.
            if (txtNombreEmpresa.Text.Trim().Length > 120 ||
                txtNIT.Text.Trim().Length > 20 || txtNRC.Text.Trim().Length > 20 ||
                txtCorreo.Text.Trim().Length > 120 || txtTelefono.Text.Trim().Length > 20 ||
                txtDireccion.Text.Trim().Length > 200)
            {
                MessageBox.Show(this, "Uno o más campos superan la longitud permitida.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validaciones.EsCorreoValido(txtCorreo.Text))
            {
                MessageBox.Show(this, "Ingrese un correo válido.", "Correo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus(); return;
            }
            if (!Validaciones.EsTelefonoValido(txtTelefono.Text))
            {
                MessageBox.Show(this, "Ingrese un teléfono válido.", "Teléfono", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus(); return;
            }

            btnSiguiente.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                // Volver a consultar el estado antes de insertar.
                int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();
                if (estado == 2 || estado == 0)
                {
                    MessageBox.Show(this, "La empresa ya existe. Se continuará con el paso pendiente.",
                        "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    NavegacionPrimerUso.Avanzar(this, estado == 2 ? (Form)new FrmPrimerUsuario() : new FrmLogin());
                    return;
                }
                if (estado != 1)
                {
                    MessageBox.Show(this, "No fue posible verificar el estado de la instalación.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                ConfigurarEmpresa();
                if (!ControllerRegistroEmpresa.RegistrarEmpresa())
                {
                    MessageBox.Show(this, "No se pudo registrar la empresa. Compruebe si ya existe.",
                        "Registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MessageBox.Show(this, "Empresa registrada. Ahora cree el primer administrador.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NavegacionPrimerUso.Avanzar(this, new FrmPrimerUsuario());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al registrar la empresa: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnSiguiente.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e) { GuardarEmpresa(); }

        /// <summary>Regresa a la configuración de conexión.</summary>
        private void btnAtras_Click(object sender, EventArgs e)
        {
            NavegacionPrimerUso.Regresar(this, () => new FrmConexion());
        }

        // Validación durante la escritura. Las validaciones finales se realizan arriba.
        private void txtNombreEmpresa_KeyPress(object sender, KeyPressEventArgs e)
        {
            // No restringir nombres comerciales a letras solamente.
        }
        private void txtNIT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.SoloNumeros(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }
        private void txtNRC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.SoloNumeros(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }
        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.EsTelefonoValido(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }
    }
}
