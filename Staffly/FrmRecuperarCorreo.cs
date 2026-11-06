using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmRecuperarCorreo : Form
    {
        public FrmRecuperarCorreo()
        {
            InitializeComponent();
        }

        // Valida usuario y envía PIN al correo registrado
        private void EnviarPin()
        {
            if (Validaciones.EsVacioOBlanco(txtUsuario.Text))
            {
                MessageBox.Show("Por favor, ingrese su nombre de usuario.",
                                "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            try
            {
                var correo = ControllerRecuperarContrasena.GenerarYEnviarPin(txtUsuario.Text.Trim());

                if (correo != null)
                {
                    MessageBox.Show($"Se ha enviado un PIN de 6 dígitos al correo:\n{correo}",
                                    "PIN enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var frmPin = new FrmPin();
                    frmPin.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se encontró un usuario con ese nombre o hubo un error al enviar el PIN.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnEnviarPin_Click(object sender, EventArgs e) => EnviarPin();

        private void lblVolverInicioSesion_Click(object sender, EventArgs e)
        {
            var frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Close();
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                EnviarPin();
            }
        }
    }
}