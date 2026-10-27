using Controlador;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmReestablecerCredenciales : Form
    {
        public FrmReestablecerCredenciales()
        {
            InitializeComponent();

            // Enfoca el campo de nueva contraseña al abrir el formulario
            txtNuevaContrasena.Focus();
        }

        /// <summary>
        /// Valida las contraseñas y ejecuta el restablecimiento
        /// </summary>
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
                MessageBox.Show("La contraseña debe tener al menos 8 caracteres, " +
                                "incluir una letra y un número.",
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

            // Cursor de espera mientras se procesa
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

                    case 0:
                        // ÉXITO
                        MessageBox.Show("¡Contraseña actualizada exitosamente!\n\n" +
                                        "Ahora podrá ingresar al sistema con su nueva contraseña.",
                                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Limpiar campos
                        LimpiarCampos();

                        // Si venía del login (DebeCambiarClave), abrir el menú principal
                        if (!ControllerLogin.DebeCambiarClave)
                        {
                            FrmContenedor frmMenu = new FrmContenedor();
                            frmMenu.Show();
                            this.Hide();
                        }
                        else
                        {
                            // Si fue desde otra ruta, simplemente cerrar
                            this.Hide();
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

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarCampos()
        {
            txtNuevaContrasena.Clear();
            txtConfirmarContrasena.Clear();
            chkMostrarContrasena.Checked = false;
        }

        private void btnGuardarContrasena_Click(object sender, EventArgs e)
        {
            GuardarContrasena();
        }

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            // Aplica el mismo estado a ambos campos de contraseña
            txtNuevaContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;
            txtConfirmarContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;
        }

        private void txtNuevaContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Al presionar Enter, mover el foco al campo de confirmación
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtConfirmarContrasena.Focus();
            }
        }

        private void txtConfirmarContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Al presionar Enter, guardar la contraseña
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                GuardarContrasena();
            }
        }
    }
}
