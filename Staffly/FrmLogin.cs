using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;
namespace Staffly
{
    public partial class FrmLogin : Form
    {
        public FrmLogin() { InitializeComponent(); txtUsuario.Focus(); }
        private void IniciarSesion()
        {
            if (Validaciones.EsVacioOBlanco(txtUsuario.Text) || Validaciones.EsVacioOBlanco(txtContrasena.Text))
            {
                MessageBox.Show(this, "Ingrese su usuario y contraseña.", "Campos requeridos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Cursor = Cursors.WaitCursor;
            try
            {
                int resultado = ControllerLogin.IniciarSesion(txtUsuario.Text.Trim(), txtContrasena.Text);
                switch (resultado)
                {
                    case -4: MessageBox.Show(this, "No fue posible consultar la base de datos.", "Error de conexión"); break;
                    case -5: MessageBox.Show(this, "Cuenta bloqueada por el administrador. Contacte al administrador.", "Cuenta bloqueada"); break;
                    case -3:
                        txtContrasena.Clear();
                        using (var frmBloqueo = new FrmBloqueoTemporal(txtUsuario.Text.Trim()))
                            frmBloqueo.ShowDialog();
                        txtContrasena.Focus();
                        break;
                    case -2: MessageBox.Show(this, "Cuenta inactiva. Contacte al administrador.", "Cuenta inactiva"); break;
                    case -1:
                        MessageBox.Show(this, "Usuario o contraseña incorrectos.", "Acceso denegado");
                        txtContrasena.Clear(); txtContrasena.Focus(); break;
                    case 0:
                        MessageBox.Show(this, "¡Bienvenido, " + ControllerLogin.NombreUsuario + "!", "Staffly");
                        if (ControllerLogin.DebeCambiarClave)
                        {
                            Hide();
                            using (var frmCambiar = new FrmReestablecerCredenciales())
                            {
                                if (frmCambiar.ShowDialog(this) != DialogResult.OK)
                                {
                                    ControllerLogin.CerrarSesion(); txtContrasena.Clear(); Show(); return;
                                }
                            }
                        }
                        // No persistir una sesión usando solamente el ID del usuario.
                        var frmMenu = new FrmContenedor();
                        frmMenu.Show();
                        Hide();
                        frmMenu.FormClosed += (s, e) => Close();
                        break;
                    default: MessageBox.Show(this, "No se pudo iniciar sesión.", "Staffly"); break;
                }
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error inesperado"); }
            finally { Cursor = Cursors.Default; }
        }
        private void btnIngresar_Click(object sender, EventArgs e) => IniciarSesion();
        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        { txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked; }
        private void lblOlvidasteContrasena_Click(object sender, EventArgs e)
        { Hide(); new FrmRecuperarCorreo().Show(); }
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        { if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; txtContrasena.Focus(); } }
        private void txtContrasena_KeyPress(object sender, KeyPressEventArgs e)
        { if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; IniciarSesion(); } }
    }
}
