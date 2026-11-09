using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmCambiarContrasenaUsuario : Form
    {
        private readonly int idUsuario;
        private readonly string nombreUsuario;
        private readonly string correoUsuario;

        public FrmCambiarContrasenaUsuario(int idUsuario, string nombreUsuario, string correoUsuario)
        {
            InitializeComponent();
            this.idUsuario = idUsuario;
            this.nombreUsuario = nombreUsuario;
            this.correoUsuario = correoUsuario;
            lblUsuario.Text = "Usuario: " + nombreUsuario;
            lblCorreo.Text = "Correo: " + correoUsuario;
            btnGuardar.Click += (s, e) => Guardar();
        }

        private void Guardar()
        {
            if (ControllerLogin.IdUsuario <= 0 || ControllerLogin.IdUsuario == idUsuario ||
                Validaciones.EsVacioOBlanco(txtClaveAdministrador.Text))
            {
                MessageBox.Show(this, "Ingresa tu contraseña de administrador y selecciona otra cuenta.",
                    "Autorización", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(this,
                "¿Restablecer la contraseña de " + nombreUsuario + "?\nSe notificará a: " + correoUsuario,
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bool guardado = false;
            string claveTemporal = null;
            try
            {
                btnGuardar.Enabled = false;
                UseWaitCursor = true;

                // Se genera solo al confirmar; nunca se muestra en la pantalla.
                claveTemporal = ControllerUsuarios.GenerarContrasena();
                if (!Validaciones.EsContrasenaSegura(claveTemporal))
                    throw new InvalidOperationException("No se pudo generar una contraseña temporal segura.");

                ControllerUsuarios.RestablecerContrasenaAdministrativamente(
                    idUsuario, claveTemporal, ControllerLogin.IdUsuario, txtClaveAdministrador.Text);
                guardado = true;
                txtClaveAdministrador.Clear();

                // El correo se envía después de guardar en SQL Server.
                ControllerUsuarios.NotificarRestablecimientoAdministrativo(idUsuario, claveTemporal);

                MessageBox.Show(this,
                    "Contraseña temporal generada y enviada al correo registrado.\n" +
                    "El usuario deberá cambiarla al iniciar sesión.",
                    "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                if (guardado)
                {
                    MessageBox.Show(this,
                        "La contraseña se actualizó, pero NO se pudo enviar el correo.\n" +
                        "La cuenta requerirá asistencia del administrador.\n\nDetalle: " + ex.Message +
                        "\n\nNo repitas el restablecimiento solo para reenviar el correo.",
                        "Correo no enviado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(this, ex.Message, "No se pudo restablecer la contraseña",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                claveTemporal = null;
                UseWaitCursor = false;
                if (!IsDisposed) btnGuardar.Enabled = true;
            }
        }
    }
}
