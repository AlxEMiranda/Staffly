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
    public partial class FrmRecuperarCorreo : Form
    {
        public FrmRecuperarCorreo()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Valida el usuario y envía el PIN al correo registrado
        /// </summary>
        private void EnviarPin()
        {
            // 1. Validar campo vacío
            if (Validaciones.EsVacioOBlanco(txtUsuario.Text))
            {
                MessageBox.Show("Por favor, ingrese su nombre de usuario.",
                                "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            try
            {
                // 2. Llamar al controlador para generar y enviar el PIN
                string correo = ControllerRecuperarContrasena.GenerarYEnviarPin(txtUsuario.Text.Trim());

                if (correo != null)
                {
                    MessageBox.Show($"Se ha enviado un PIN de 6 dígitos al correo:\n{correo}",
                                    "PIN enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 3. Abrir el formulario del PIN (Paso 2)
                    FrmPin frmPin = new FrmPin();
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
                MessageBox.Show($"Error: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnEnviarPin_Click(object sender, EventArgs e)
        {
            EnviarPin();
        }

        private void lblVolverInicioSesion_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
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
