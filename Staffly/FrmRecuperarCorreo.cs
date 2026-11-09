using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmRecuperarCorreo : Form
    {
        public FrmRecuperarCorreo() { InitializeComponent(); }

        private void EnviarPin()
        {
            if (Validaciones.EsVacioOBlanco(txtUsuario.Text))
            {
                MessageBox.Show("Por favor, ingrese su nombre de usuario.",
                    "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string usuario = txtUsuario.Text.Trim();
            Cursor = Cursors.WaitCursor;
            try
            {
                int estado = ControllerRecuperarContrasena.EstadoRecuperacion(usuario);
                if (estado != 0)
                {
                    string mensaje = estado == -4
                        ? "No se pudo verificar la cuenta. Comprueba la conexión."
                        : "No se puede recuperar esta cuenta. Si está bloqueada o inactiva, contacta al administrador.";
                    MessageBox.Show(mensaje, "Recuperación no disponible",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string correo = ControllerRecuperarContrasena.GenerarYEnviarPin(usuario);
                if (correo == null)
                {
                    MessageBox.Show("No se pudo iniciar la recuperación ni confirmar el envío del PIN.",
                        "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Se ha enviado un PIN de 6 dígitos al correo:\n" + correo,
                    "PIN enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var frmPin = new FrmPin();
                frmPin.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al recuperar la cuenta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }
        private void btnEnviarPin_Click(object sender, EventArgs e) => EnviarPin();
        private void lblVolverInicioSesion_Click(object sender, EventArgs e)
        {
            ControllerRecuperarContrasena.ReiniciarFlujo();
            var login = new FrmLogin();
            login.Show();
            Close();
        }
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; EnviarPin(); }
        }
    }
}
