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
    public partial class FrmLogin : Form
    {
        // Campo privado para controlar el número de intentos en la sesión actual
        private int intentosFallidos;

        public FrmLogin()
        {
            InitializeComponent();

            // Inicializa el contador de intentos
            this.intentosFallidos = 0;

            // Enfoca el campo de usuario al abrir el formulario
            txtUsuario.Focus();
        }

        /// <summary>
        /// Método principal que valida las credenciales e inicia sesión
        /// </summary>
        private void IniciarSesion()
        {
            // 1. VALIDACIÓN DE CAMPOS VACÍOS
            if (Validaciones.EsVacioOBlanco(txtUsuario.Text) ||
                Validaciones.EsVacioOBlanco(txtContrasena.Text))
            {
                MessageBox.Show("Por favor, ingrese su usuario y contraseña.",
                                "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cambia el cursor a modo espera mientras valida
            this.Cursor = Cursors.WaitCursor;

            try
            {
                // 2. Llamar al Controlador para validar las credenciales
                int resultado = ControllerLogin.IniciarSesion(
                    txtUsuario.Text.Trim(),
                    txtContrasena.Text
                );

                // 3. Procesar el resultado según el código de error
                switch (resultado)
                {
                    case -4:
                        // Error de conexión
                        MessageBox.Show("No se pudo conectar a la base de datos.\nVerifique la configuración de conexión.",
                                        "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;

                    case -3:
                        // Usuario bloqueado temporalmente
                        MessageBox.Show("Su usuario está bloqueado temporalmente por múltiples intentos fallidos.\nIntente nuevamente en 15 minutos o contacte al administrador.",
                                        "Usuario bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;

                    case -2:
                        // Usuario inactivo
                        MessageBox.Show("Su usuario está inactivo en el sistema.\nContacte al administrador para reactivarlo.",
                                        "Usuario inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;

                    case -1:
                        // Credenciales incorrectas
                        intentosFallidos++;
                        MessageBox.Show($"Usuario o contraseña incorrectos.\nIntento {intentosFallidos} de 3.",
                                        "Credenciales inválidas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtContrasena.Clear();
                        txtContrasena.Focus();

                        // Si supera 3 intentos en la sesión, mostrar advertencia adicional
                        if (intentosFallidos >= 3)
                        {
                            MessageBox.Show("Ha superado el número de intentos permitidos en esta sesión.\nEl sistema se cerrará por seguridad.",
                                            "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit();
                        }
                        break;

                    default:
                        // ÉXITO - resultado es el IdUsuario (código 0)
                        intentosFallidos = 0; // Reinicia el contador

                        MessageBox.Show($"¡Bienvenido al sistema, {ControllerLogin.NombreUsuario}!",
                                      "Inicio de sesión exitoso",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);

                        // Verificar si el usuario debe cambiar su contraseña temporal
                        if (ControllerLogin.DebeCambiarClave)
                        {
                            MessageBox.Show("Por seguridad, debe cambiar su contraseña temporal antes de continuar.",
                                          "Cambio de contraseña obligatorio",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);

                            // Abrir formulario de cambio de contraseña
                            FrmReestablecerCredenciales frmCambiar = new FrmReestablecerCredenciales();
                            frmCambiar.ShowDialog();
                        }

                        // Abrir el menú principal / dashboard
                        FrmContenedor frmMenu = new FrmContenedor();
                        frmMenu.Show();
                        this.Hide();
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
                // Restaura el cursor normal
                this.Cursor = Cursors.Default;
            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            IniciarSesion();
        }

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            // Si está marcado, muestra la contraseña; si no, la oculta con caracteres
            txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;
        }

        private void lblOlvidasteContrasena_Click(object sender, EventArgs e)
        {
            MessageBox.Show("La funcionalidad de recuperación de contraseña estará disponible próximamente.\nContacte al administrador del sistema.",
                         "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Cuando tengas el formulario de recuperación, descomenta la siguiente línea:
            // FrmRecuperarContrasena frmRecuperar = new FrmRecuperarContrasena();
            // frmRecuperar.Show();
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Al presionar Enter, mover el foco al campo de contraseña
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtContrasena.Focus();
            }
        }

        private void txtContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Al presionar Enter, intentar iniciar sesión
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                IniciarSesion();
            }
        }
    }
}
