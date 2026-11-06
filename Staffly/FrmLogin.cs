using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmLogin : Form
    {
        private int intentosFallidos;

        public FrmLogin()
        {
            InitializeComponent();
            intentosFallidos = 0;
            txtUsuario.Focus();
        }

        // Método principal de inicio de sesión
        private void IniciarSesion()
        {
            if (Validaciones.EsVacioOBlanco(txtUsuario.Text) ||
                Validaciones.EsVacioOBlanco(txtContrasena.Text))
            {
                MessageBox.Show("Por favor, ingrese su usuario y contraseña.",
                                "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            try
            {
                int resultado = ControllerLogin.IniciarSesion(
                    txtUsuario.Text.Trim(),
                    txtContrasena.Text
                );

                switch (resultado)
                {
                    case -4:
                        MessageBox.Show("No se pudo conectar a la base de datos.\nVerifique la configuración.",
                                        "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;

                    case -3:
                        MessageBox.Show("Usuario bloqueado temporalmente.\nIntente en 15 minutos o contacte al admin.",
                                        "Usuario bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;

                    case -2:
                        MessageBox.Show("Usuario inactivo.\nContacte al administrador para reactivarlo.",
                                        "Usuario inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;

                    case -1:
                        intentosFallidos++;
                        MessageBox.Show($"Usuario o contraseña incorrectos.\nIntento {intentosFallidos} de 3.",
                                        "Credenciales inválidas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtContrasena.Clear();
                        txtContrasena.Focus();

                        if (intentosFallidos >= 3)
                        {
                            MessageBox.Show("Límite de intentos superado.\nEl sistema se cerrará por seguridad.",
                                            "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit();
                        }
                        break;

                    default: // Éxito
                        intentosFallidos = 0;
                        MessageBox.Show($"¡Bienvenido, {ControllerLogin.NombreUsuario}!",
                                      "Inicio de sesión exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (ControllerLogin.DebeCambiarClave)
                        {
                            MessageBox.Show("Debe cambiar su contraseña temporal antes de continuar.",
                                            "Cambio obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.Hide(); // Oculta el login mientras se cambia la clave

                            using (var frmCambiar = new FrmReestablecerCredenciales())
                            {
                                // Sin el parámetro "this": el diálogo no tiene dueño visible
                                if (frmCambiar.ShowDialog() != DialogResult.OK)
                                {
                                    // Cerró el diálogo sin cambiar la clave: vuelve al login
                                    ControllerLogin.CerrarSesion();
                                    txtContrasena.Clear();
                                    txtContrasena.Focus();
                                    this.Show();
                                    return;
                                }
                            }
                        }

                        // Llega aquí con la sesión activa y la clave ya cambiada
                        var frmMenu = new FrmContenedor();
                        frmMenu.Show();
                        this.Close();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnIngresar_Click(object sender, EventArgs e) => IniciarSesion();

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;
        }

        private void lblOlvidasteContrasena_Click(object sender, EventArgs e)
        {
            this.Hide();
            var frmRecuperar = new FrmRecuperarCorreo();
            frmRecuperar.Show();
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtContrasena.Focus();
            }
        }

        private void txtContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                IniciarSesion();
            }
        }
    }
}