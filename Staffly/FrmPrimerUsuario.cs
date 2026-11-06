using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmPrimerUsuario : Form
    {
        private string contrasenaTemporalGenerada;

        public FrmPrimerUsuario()
        {
            InitializeComponent();
            GenerarNuevaContrasena();
        }

        // Genera una nueva contraseña segura y la muestra en el formulario
        private void GenerarNuevaContrasena()
        {
            contrasenaTemporalGenerada = Validaciones.GenerarContrasenaSegura(12);
            txtContrasenaTemporal.Text = contrasenaTemporalGenerada;
            txtContrasenaTemporal.ReadOnly = true;
        }

        // Valida los datos y ejecuta el registro del usuario administrador
        private void RegistrarUsuarioAdministrador()
        {
            // 1. VALIDACIÓN DE CAMPOS VACÍOS
            if (Validaciones.EsVacioOBlanco(txtNombreCompleto.Text) ||
                Validaciones.EsVacioOBlanco(txtCorreo.Text) ||
                Validaciones.EsVacioOBlanco(txtUsuario.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. VALIDACIÓN DE FORMATO DE CORREO
            if (!Validaciones.EsCorreoValido(txtCorreo.Text))
            {
                MessageBox.Show("El formato del correo electrónico no es válido.",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCorreo.Focus();
                return;
            }

            // 3. VALIDACIÓN DE FORMATO DE USUARIO
            if (!Validaciones.SoloLetrasYNumeros(txtUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario solo puede contener letras y números.",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsuario.Focus();
                return;
            }

            // 4. EJECUCIÓN DEL REGISTRO
            try
            {
                ControllerRegistroUsuario.Nombre = txtNombreCompleto.Text.Trim();
                ControllerRegistroUsuario.Correo = txtCorreo.Text.Trim();
                ControllerRegistroUsuario.NombreUsuario = txtUsuario.Text.Trim();
                ControllerRegistroUsuario.ContrasenaTemporal = contrasenaTemporalGenerada;
                ControllerRegistroUsuario.IdRol = 1; // Administrador

                bool resultado = ControllerRegistroUsuario.RegistrarUsuario();

                if (resultado)
                {
                    MessageBox.Show("¡CONFIGURACIÓN INICIAL COMPLETADA EXITOSAMENTE!\n\n" +
                                    "CONTRASEÑA TEMPORAL:\n" + contrasenaTemporalGenerada + "\n\n" +
                                    "Guarde esta contraseña en un lugar seguro.",
                                    "Configuración Finalizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var frmLogin = new FrmLogin();
                    frmLogin.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al registrar el usuario.\nVerifique que el usuario o correo no existan.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e) => RegistrarUsuarioAdministrador();

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtContrasenaTemporal.Text))
            {
                Clipboard.SetText(txtContrasenaTemporal.Text);
                MessageBox.Show("Contraseña copiada al portapapeles.",
                                "Copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtNombreCompleto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.SoloLetras(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.SoloLetrasYNumeros(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }
    }
}