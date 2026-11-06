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

        // Valida las contraseñas y ejecuta el restablecimiento
        private void GuardarContrasena()
        {
            // 1. VALIDACIÓN DE CAMPOS VACÍOS
            if (Validaciones.EsVacioOBlanco(txtNuevaContrasena.Text) ||
                Validaciones.EsVacioOBlanco(txtConfirmarContrasena.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.",
                                "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. VALIDACIÓN DE SEGURIDAD DE LA CONTRASEÑA
            if (!Validaciones.EsContrasenaSegura(txtNuevaContrasena.Text))
            {
                MessageBox.Show("La contraseña debe tener al menos 8 caracteres e incluir letras y números.",
                                "Contraseña insegura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNuevaContrasena.Focus();
                return;
            }

            // 3. VALIDACIÓN DE COINCIDENCIA DE CONTRASEÑAS
            if (txtNuevaContrasena.Text != txtConfirmarContrasena.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.\nVerifique e intente nuevamente.",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConfirmarContrasena.Clear();
                txtConfirmarContrasena.Focus();
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            try
            {
                // 4. LLAMAR AL CONTROLADOR PARA ACTUALIZAR LA CONTRASEÑA
                int resultado = ControllerReestablecerCredenciales.ReestablecerContrasena(
                    txtNuevaContrasena.Text
                );

                // 5. PROCESAR EL RESULTADO
                switch (resultado)
                {
                    case -1:
                        MessageBox.Show("No se pudo conectar a la base de datos.\nVerifique la configuración.",
                                        "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;

                    case -2:
                        MessageBox.Show("Error al actualizar la contraseña.\nIntente nuevamente.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;

                    case 0: // ÉXITO
                        LimpiarCampos();
                        ControllerReestablecerCredenciales.LimpiarEstado();
                        ControllerRecuperarContrasena.ReiniciarFlujo();

                        if (this.Modal)
                        {
                            // Cambio obligatorio desde el login: la sesión se mantiene
                            ControllerLogin.ConfirmarCambioClave();

                            MessageBox.Show("¡Contraseña actualizada exitosamente!",
                                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            // Flujo "Olvidé mi contraseña": aquí no hay sesión, se vuelve al login
                            MessageBox.Show("¡Contraseña actualizada exitosamente!\n\nInicie sesión nuevamente.",
                                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ControllerLogin.CerrarSesion();

                            foreach (Form f in Application.OpenForms.Cast<Form>().Where(f => f != this).ToList())
                                f.Close();

                            var frmLogin = new FrmLogin();
                            frmLogin.FormClosed += (s, e) => Application.Exit();
                            this.Hide();
                            frmLogin.Show();
                        }
                        break;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // Limpia todos los campos del formulario
        private void LimpiarCampos()
        {
            txtNuevaContrasena.Clear();
            txtConfirmarContrasena.Clear();
            chkMostrarContrasena.Checked = false;
        }

        // Eventos de UI
        private void btnGuardarContrasena_Click(object sender, EventArgs e) => GuardarContrasena();

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            bool mostrar = !chkMostrarContrasena.Checked;
            txtNuevaContrasena.UseSystemPasswordChar = mostrar;
            txtConfirmarContrasena.UseSystemPasswordChar = mostrar;
        }

        private void txtNuevaContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtConfirmarContrasena.Focus();
            }
        }

        private void txtConfirmarContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                GuardarContrasena();
            }
        }
    }
}