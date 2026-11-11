using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>Registra el primer administrador de Staffly.</summary>
    public partial class FrmPrimerUsuario : Form
    {
        private string contrasenaTemporalGenerada;

        public FrmPrimerUsuario()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            GenerarNuevaContrasena();
        }

        /// <summary>Genera una contraseña temporal segura.</summary>
        private void GenerarNuevaContrasena()
        {
            contrasenaTemporalGenerada = Validaciones.GenerarContrasenaSegura(12);
            txtContrasenaTemporal.Text = contrasenaTemporalGenerada;
            txtContrasenaTemporal.ReadOnly = true;
        }

        /// <summary>Valida los campos y registra el primer administrador.</summary>
        private void RegistrarUsuarioAdministrador()
        {
            if (Validaciones.EsVacioOBlanco(txtNombreCompleto.Text) ||
                Validaciones.EsVacioOBlanco(txtCorreo.Text) ||
                Validaciones.EsVacioOBlanco(txtUsuario.Text))
            {
                MessageBox.Show(this, "Complete todos los campos obligatorios.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNombreCompleto.Text.Trim().Length > 120 ||
                txtCorreo.Text.Trim().Length > 120 || txtUsuario.Text.Trim().Length > 40)
            {
                MessageBox.Show(this, "Uno o más campos superan la longitud permitida.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validaciones.EsCorreoValido(txtCorreo.Text))
            {
                MessageBox.Show(this, "El correo electrónico no es válido.", "Correo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus(); return;
            }
            if (!Validaciones.SoloLetrasYNumeros(txtUsuario.Text))
            {
                MessageBox.Show(this, "El usuario solo puede contener letras y números.", "Usuario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus(); return;
            }
            if (!Validaciones.EsContrasenaSegura(contrasenaTemporalGenerada))
            {
                // Regenerar si el generador produjo una clave que no cumple las reglas.
                GenerarNuevaContrasena();
                MessageBox.Show(this, "Se generó una nueva contraseña segura. Revísela antes de continuar.",
                    "Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnSiguiente.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                // El administrador solo puede crearse si existe empresa y falta administrador.
                int estado = ControllerVerificacionEstado.VerificarEstadoConfiguracion();
                if (estado == 0)
                {
                    MessageBox.Show(this, "Ya existe un administrador. Inicie sesión.",
                        "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    NavegacionPrimerUso.Avanzar(this, new FrmLogin());
                    return;
                }
                if (estado != 2)
                {
                    MessageBox.Show(this, "No es posible crear el administrador en el estado actual.",
                        "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // La vista asigna las propiedades del controlador.
                ControllerRegistroUsuario.Nombre = txtNombreCompleto.Text.Trim();
                ControllerRegistroUsuario.Correo = txtCorreo.Text.Trim();
                ControllerRegistroUsuario.NombreUsuario = txtUsuario.Text.Trim();
                ControllerRegistroUsuario.ContrasenaTemporal = contrasenaTemporalGenerada;

                // El modelo valida que se trata realmente del primer administrador.
                if (!ControllerRegistroUsuario.RegistrarPrimerAdministrador())
                {
                    MessageBox.Show(this, "No se pudo registrar el administrador. Revise los datos y la base.",
                        "Registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Mostrar la clave temporal una sola vez al finalizar.
                MessageBox.Show(this,
                    "Configuración inicial completada.\n\n" +
                    "Contraseña temporal: " + contrasenaTemporalGenerada +
                    "\n\nGuárdela en un lugar seguro. Deberá cambiarla al iniciar sesión.",
                    "Primer administrador", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Evitar conservar innecesariamente la contraseña en el controlador.
                ControllerRegistroUsuario.ContrasenaTemporal = "";
                NavegacionPrimerUso.Avanzar(this, new FrmLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al registrar el administrador: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnSiguiente.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e) { RegistrarUsuarioAdministrador(); }

        /// <summary>Copia la contraseña temporal cuando el usuario lo solicita.</summary>
        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContrasenaTemporal.Text)) return;
            try
            {
                Clipboard.SetText(txtContrasenaTemporal.Text);
                MessageBox.Show(this, "Contraseña copiada al portapapeles.", "Copiado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo copiar: " + ex.Message, "Portapapeles",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtNombreCompleto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.SoloLetras(e.KeyChar.ToString()) &&
                !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar)) e.Handled = true;
        }
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.SoloLetrasYNumeros(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }
    }
}
