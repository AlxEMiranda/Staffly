using Controlador;
using Staffly.Utilidades;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmReestablecerCredenciales : Form
    {
        public FrmReestablecerCredenciales()
        {
            InitializeComponent();
            txtNuevaContrasena.Focus();
        }
        private void GuardarContrasena()
        {
            if (Validaciones.EsVacioOBlanco(txtNuevaContrasena.Text) ||
                Validaciones.EsVacioOBlanco(txtConfirmarContrasena.Text))
            {
                MessageBox.Show("Complete los campos obligatorios.", "Campos requeridos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validaciones.EsContrasenaSegura(txtNuevaContrasena.Text))
            {
                MessageBox.Show("La contraseña debe tener entre 8 y 128 caracteres, incluir mayúsculas, " +
                    "minúsculas, números y un símbolo, sin espacios.", "Contraseña insegura",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNuevaContrasena.Focus();
                return;
            }
            if (!Validaciones.CoincidenContrasenas(txtNuevaContrasena.Text, txtConfirmarContrasena.Text))
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmarContrasena.Clear();
                txtConfirmarContrasena.Focus();
                return;
            }
            Cursor = Cursors.WaitCursor;
            try
            {
                // Mantener el flujo de cambio obligatorio desde el Login.
                // El flujo de recuperación usa PIN validado y no permite cuentas bloqueadas.
                bool recuperacion = !string.IsNullOrWhiteSpace(ControllerRecuperarContrasena.NombreUsuario);
                if (!recuperacion && (!Modal || ControllerLogin.IdUsuario <= 0 || !ControllerLogin.DebeCambiarClave))
                {
                    MessageBox.Show("No hay una recuperación verificada ni un cambio obligatorio autorizado.",
                        "Operación no autorizada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (recuperacion)
                {
                    int estado = ControllerRecuperarContrasena.EstadoRecuperacion(
                        ControllerRecuperarContrasena.NombreUsuario);
                    if (estado != 0)
                    {
                        MessageBox.Show("La cuenta no está habilitada para recuperar contraseña. " +
                            "Contacta al administrador.", "Cuenta no disponible",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                int resultado = recuperacion
                    ? (ControllerRecuperarContrasena.ActualizarContrasena(txtNuevaContrasena.Text) ? 0 : -2)
                    : ControllerReestablecerCredenciales.ReestablecerContrasena(txtNuevaContrasena.Text);
                if (resultado != 0)
                {
                    MessageBox.Show(resultado == -1 ? "No se pudo conectar a la base de datos." :
                        "No se pudo cambiar la contraseña. Comprueba el PIN, su vigencia y el estado de la cuenta.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                LimpiarCampos();
                ControllerReestablecerCredenciales.LimpiarEstado();
                ControllerRecuperarContrasena.ReiniciarFlujo();
                if (!recuperacion)
                {
                    ControllerLogin.ConfirmarCambioClave();
                    MessageBox.Show("Contraseña actualizada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Contraseña actualizada. Inicia sesión nuevamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ControllerLogin.CerrarSesion();
                    foreach (Form f in Application.OpenForms.Cast<Form>().Where(f => f != this).ToList())
                        f.Close();
                    var login = new FrmLogin();
                    login.FormClosed += (s, e) => Application.Exit();
                    Hide();
                    login.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo restablecer la contraseña: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }
        private void LimpiarCampos()
        {
            txtNuevaContrasena.Clear();
            txtConfirmarContrasena.Clear();
            chkMostrarContrasena.Checked = false;
        }
        private void btnGuardarContrasena_Click(object sender, EventArgs e) => GuardarContrasena();
        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            bool ocultar = !chkMostrarContrasena.Checked;
            txtNuevaContrasena.UseSystemPasswordChar = ocultar;
            txtConfirmarContrasena.UseSystemPasswordChar = ocultar;
        }
        private void txtNuevaContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; txtConfirmarContrasena.Focus(); }
        }
        private void txtConfirmarContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; GuardarContrasena(); }
        }
    }
}
