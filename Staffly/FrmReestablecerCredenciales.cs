
using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmReestablecerCredenciales : Form
    {
        private bool procesando = false;

        public FrmReestablecerCredenciales()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            txtNuevaContrasena.UseSystemPasswordChar = true;
            txtConfirmarContrasena.UseSystemPasswordChar = true;

            chkMostrarContrasena.Checked = false;

            Shown += (s, e) => txtNuevaContrasena.Focus();
        }

        private void GuardarContrasena()
        {
            if (procesando)
                return;

            string nuevaContrasena = txtNuevaContrasena.Text;
            string confirmarContrasena = txtConfirmarContrasena.Text;

            if (Validaciones.EsVacioOBlanco(nuevaContrasena) ||
                Validaciones.EsVacioOBlanco(confirmarContrasena))
            {
                MostrarAviso(
                    "Campos requeridos",
                    "Completa ambos campos para establecer tu nueva contraseña."
                );
                return;
            }

            bool recuperacion =
                !string.IsNullOrWhiteSpace(
                    ControllerRecuperarContrasena.NombreUsuario);

            string usuarioActual = recuperacion
                ? ControllerRecuperarContrasena.NombreUsuario
                : ControllerLogin.NombreUsuario;

            // Primero comprobar si contiene el usuario.
            if (!string.IsNullOrWhiteSpace(usuarioActual) &&
                ControllerRecuperarContrasena.ContieneNombreUsuario(
                    usuarioActual, nuevaContrasena))
            {
                MostrarAviso(
                    "Contraseña no permitida",
                    "Por seguridad, tu contraseña no puede contener " +
                    "tu nombre de usuario.\n\n" +
                    "Elige una contraseña diferente, sin utilizar " +
                    "variaciones de tu usuario."
                );

                txtNuevaContrasena.Focus();
                return;
            }

            // Después comprobar los requisitos de seguridad.
            if (!Validaciones.EsContrasenaSegura(nuevaContrasena))
            {
                MostrarAviso(
                    "Contraseña insegura",
                    "Tu nueva contraseña debe cumplir estos requisitos:\n\n" +
                    "• Tener entre 8 y 128 caracteres.\n" +
                    "• Incluir al menos una letra mayúscula.\n" +
                    "• Incluir al menos una letra minúscula.\n" +
                    "• Incluir al menos un número.\n" +
                    "• Incluir al menos un símbolo.\n" +
                    "• No contener espacios."
                );

                txtNuevaContrasena.Focus();
                return;
            }

            if (!Validaciones.CoincidenContrasenas(
                nuevaContrasena, confirmarContrasena))
            {
                MostrarAviso(
                    "Las contraseñas no coinciden",
                    "Las contraseñas ingresadas son diferentes.\n\n" +
                    "Verifica ambos campos e inténtalo nuevamente."
                );

                txtConfirmarContrasena.Clear();
                txtConfirmarContrasena.Focus();
                return;
            }

            procesando = true;
            btnGuardarContrasena.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                if (recuperacion)
                {
                    if (!ControllerRecuperarContrasena.PinValidado)
                    {
                        MostrarAviso(
                            "PIN no verificado",
                            "Debes verificar el PIN de recuperación " +
                            "antes de cambiar tu contraseña."
                        );
                        return;
                    }

                    int estado =
                        ControllerRecuperarContrasena.EstadoRecuperacion(
                            ControllerRecuperarContrasena.NombreUsuario);

                    if (estado != 0)
                    {
                        MostrarErrorCuenta(estado);
                        return;
                    }
                }
                else
                {
                    if (!Modal ||
                        ControllerLogin.IdUsuario <= 0 ||
                        !ControllerLogin.DebeCambiarClave)
                    {
                        MostrarAviso(
                            "Operación no autorizada",
                            "No existe una solicitud válida para " +
                            "cambiar tu contraseña.\n\n" +
                            "Inicia sesión nuevamente."
                        );
                        return;
                    }
                }

                int resultado;

                if (recuperacion)
                {
                    resultado =
                        ControllerRecuperarContrasena
                            .ActualizarContrasenaConResultado(
                                nuevaContrasena);
                }
                else
                {
                    resultado =
                        ControllerReestablecerCredenciales
                            .ReestablecerContrasena(
                                nuevaContrasena);
                }

                if (resultado != 0)
                {
                    MostrarErrorCambio(resultado, recuperacion);
                    return;
                }

                LimpiarCampos();

                ControllerReestablecerCredenciales.LimpiarEstado();
                ControllerRecuperarContrasena.ReiniciarFlujo();

                if (!recuperacion)
                {
                    ControllerLogin.ConfirmarCambioClave();

                    MessageBox.Show(
                        this,
                        "Tu contraseña se actualizó correctamente.\n\n" +
                        "Ya puedes continuar utilizando Staffly.",
                        "Contraseña actualizada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    ControllerLogin.CerrarSesion();

                    MessageBox.Show(
                        this,
                        "Tu contraseña se restableció correctamente.\n\n" +
                        "Ahora puedes iniciar sesión con tu nueva contraseña.",
                        "Contraseña restablecida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    this,
                    "Ocurrió un problema inesperado al cambiar " +
                    "la contraseña.\n\nInténtalo nuevamente.",
                    "No se pudo completar el cambio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                procesando = false;

                if (!IsDisposed && !Disposing)
                {
                    btnGuardarContrasena.Enabled = true;
                    Cursor = Cursors.Default;
                }
            }
        }

        private void MostrarErrorCambio(
            int resultado, bool recuperacion)
        {
            string titulo;
            string mensaje;

            if (recuperacion)
            {
                switch (resultado)
                {
                    case -2:
                        titulo = "Recuperación no disponible";
                        mensaje =
                            "El PIN venció, ya fue utilizado o " +
                            "la cuenta no está disponible.\n\n" +
                            "Verifica el estado de tu recuperación " +
                            "o solicita un nuevo PIN.";
                        break;

                    case -3:
                        titulo = "Contraseña no permitida";
                        mensaje =
                            "Tu contraseña no puede contener " +
                            "tu nombre de usuario.\n\n" +
                            "Elige una contraseña diferente.";
                        break;

                    case -4:
                        titulo = "Contraseña utilizada anteriormente";
                        mensaje =
                            "Ya utilizas esta contraseña.\n\n" +
                            "Crea una nueva que sea diferente " +
                            "de tu contraseña actual.";
                        break;

                    case -5:
                        titulo = "Contraseña insegura";
                        mensaje =
                            "La nueva contraseña no cumple " +
                            "los requisitos de seguridad.\n\n" +
                            "Incluye mayúsculas, minúsculas, " +
                            "números y símbolos.";
                        break;

                    case -1:
                        titulo = "Error al guardar";
                        mensaje =
                            "No pudimos actualizar tu contraseña " +
                            "en este momento.\n\n" +
                            "Inténtalo nuevamente.";
                        break;

                    default:
                        titulo = "No se pudo cambiar la contraseña";
                        mensaje =
                            "No fue posible completar el cambio.\n\n" +
                            "Verifica la autorización y el estado " +
                            "de tu cuenta.";
                        break;
                }
            }
            else
            {
                titulo = "No se pudo cambiar la contraseña";

                mensaje = resultado == -1
                    ? "No pudimos actualizar tu contraseña " +
                      "en este momento.\n\nInténtalo nuevamente."
                    : "No se pudo completar el cambio.\n\n" +
                      "Verifica que tu contraseña sea nueva " +
                      "y cumpla los requisitos de seguridad.";
            }

            MessageBox.Show(
                this,
                mensaje,
                titulo,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private void MostrarErrorCuenta(int estado)
        {
            string titulo;
            string mensaje;

            switch (estado)
            {
                case -1:
                    titulo = "Cuenta no encontrada";
                    mensaje =
                        "No encontramos una cuenta con ese nombre de usuario.\n\n" +
                        "Verifica que esté escrito exactamente como fue registrado.";
                    break;

                case -2:
                    titulo = "Cuenta inactiva";
                    mensaje =
                        "Tu cuenta se encuentra inactiva.\n\n" +
                        "Contacta al administrador para solicitar su activación.";
                    break;

                case -3:
                    titulo = "Bloqueo temporal";
                    mensaje =
                        "Tu cuenta está bloqueada temporalmente.\n\n" +
                        "Espera a que finalice el bloqueo.";
                    break;

                case -5:
                    titulo = "Cuenta bloqueada";
                    mensaje =
                        "Tu cuenta fue bloqueada por un administrador.\n\n" +
                        "Contacta al administrador para recuperar el acceso.";
                    break;

                default:
                    titulo = "Error de conexión";
                    mensaje =
                        "No pudimos verificar tu cuenta.\n\n" +
                        "Comprueba la conexión con el servidor " +
                        "e inténtalo nuevamente.";
                    break;
            }

            MostrarAviso(titulo, mensaje);
        }

        private void MostrarAviso(string titulo, string mensaje)
        {
            MessageBox.Show(
                this,
                mensaje,
                titulo,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private void LimpiarCampos()
        {
            txtNuevaContrasena.Clear();
            txtConfirmarContrasena.Clear();
            chkMostrarContrasena.Checked = false;
        }

        private void btnGuardarContrasena_Click(
            object sender, EventArgs e)
        {
            GuardarContrasena();
        }

        private void chkMostrarContrasena_CheckedChanged(
            object sender, EventArgs e)
        {
            bool ocultar = !chkMostrarContrasena.Checked;

            txtNuevaContrasena.UseSystemPasswordChar = ocultar;
            txtConfirmarContrasena.UseSystemPasswordChar = ocultar;
        }

        private void txtNuevaContrasena_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtConfirmarContrasena.Focus();
            }
        }

        private void txtConfirmarContrasena_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                GuardarContrasena();
            }
        }
    }
}
