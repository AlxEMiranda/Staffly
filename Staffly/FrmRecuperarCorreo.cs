
using Controlador;
using Staffly.Utilidades;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmRecuperarCorreo : Form
    {
        // ==========================================
        // VARIABLES
        // ==========================================

        private bool procesando = false;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmRecuperarCorreo()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            Shown += (s, e) => txtUsuario.Focus();
        }

        // ==========================================
        // ENVIAR PIN
        // ==========================================

        private async Task EnviarPinAsync()
        {
            if (procesando)
                return;

            // Validar campo obligatorio.
            if (Validaciones.EsVacioOBlanco(txtUsuario.Text))
            {
                MostrarAviso(
                    "Campo requerido",
                    "Ingresa tu nombre de usuario para " +
                    "recuperar el acceso a tu cuenta."
                );

                txtUsuario.Focus();
                return;
            }

            string usuario = txtUsuario.Text.Trim();

            procesando = true;
            btnEnviarPin.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                // Consultar el estado de la cuenta.
                int estado = await Task.Run(() =>
                    ControllerRecuperarContrasena
                        .EstadoRecuperacion(usuario));

                if (IsDisposed || Disposing)
                    return;

                // Mostrar un mensaje según el resultado.
                if (estado != 0)
                {
                    MostrarErrorRecuperacion(estado);
                    txtUsuario.Focus();
                    return;
                }

                // Generar y enviar PIN.
                string correo =
                    await ControllerRecuperarContrasena
                        .GenerarYEnviarPinAsync(usuario);

                if (IsDisposed || Disposing)
                    return;

                // Verificar si se pudo enviar.
                if (string.IsNullOrWhiteSpace(correo))
                {
                    MostrarAviso(
                        "No se pudo enviar el PIN",
                        "No fue posible enviar el código " +
                        "de recuperación en este momento.\n\n" +
                        "Si solicitaste un PIN recientemente, " +
                        "espera al menos 60 segundos antes " +
                        "de intentarlo nuevamente.\n\n" +
                        "Verifica también que tu cuenta " +
                        "tenga un correo registrado."
                    );

                    return;
                }

                // Confirmar envío.
                MessageBox.Show(
                    this,
                    "Enviamos un código de verificación " +
                    "de 6 dígitos al correo registrado:\n\n" +
                    correo + "\n\n" +
                    "El código tendrá una vigencia " +
                    "de 10 minutos.",
                    "PIN enviado correctamente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Ocultar el formulario actual.
                Hide();

                // Abrir el formulario de PIN.
                using (FrmPin frmPin = new FrmPin())
                {
                    frmPin.ShowDialog(this);
                }

                // Finalizar el flujo y regresar al login.
                ControllerRecuperarContrasena.ReiniciarFlujo();

                Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Error en recuperación: " + ex.ToString()
                );

                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        this,
                        "Ocurrió un problema inesperado " +
                        "durante la recuperación de tu cuenta.\n\n" +
                        "Inténtalo nuevamente.",
                        "Error de recuperación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                procesando = false;

                if (!IsDisposed && !Disposing)
                {
                    Cursor = Cursors.Default;
                    btnEnviarPin.Enabled = true;
                }
            }
        }

        // ==========================================
        // MOSTRAR ERRORES DE RECUPERACIÓN
        // ==========================================

        private void MostrarErrorRecuperacion(int resultado)
        {
            string titulo;
            string mensaje;

            MessageBoxIcon icono = MessageBoxIcon.Warning;

            switch (resultado)
            {
                // Usuario inexistente.
                case -1:

                    titulo = "Usuario no encontrado";

                    mensaje =
                        "No encontramos una cuenta con " +
                        "el nombre de usuario ingresado.\n\n" +
                        "Verifica que esté escrito " +
                        "exactamente como fue registrado, " +
                        "incluyendo puntos, mayúsculas " +
                        "y minúsculas.";

                    break;

                // Cuenta inactiva.
                case -2:

                    titulo = "Cuenta inactiva";

                    mensaje =
                        "Tu cuenta se encuentra inactiva.\n\n" +
                        "Para recuperar el acceso, " +
                        "contacta al administrador " +
                        "y solicita su activación.";

                    break;

                // Bloqueo temporal.
                case -3:

                    titulo = "Cuenta bloqueada temporalmente";

                    mensaje =
                        "Tu cuenta se encuentra bloqueada " +
                        "temporalmente debido a varios " +
                        "intentos de acceso fallidos.\n\n" +
                        "Espera a que finalice el bloqueo " +
                        "e inténtalo nuevamente.";

                    break;

                // Bloqueo administrativo.
                case -5:

                    titulo = "Cuenta bloqueada";

                    mensaje =
                        "Tu cuenta fue bloqueada " +
                        "por un administrador.\n\n" +
                        "Contacta al administrador " +
                        "del sistema para recuperar " +
                        "el acceso.";

                    break;

                // Error técnico.
                case -4:

                    titulo = "Error de conexión";

                    mensaje =
                        "No pudimos verificar tu cuenta " +
                        "en este momento.\n\n" +
                        "Comprueba la conexión con " +
                        "SQL Server e inténtalo nuevamente.";

                    icono = MessageBoxIcon.Error;

                    break;

                // Resultado no reconocido.
                default:

                    titulo = "Recuperación no disponible";

                    mensaje =
                        "No fue posible verificar " +
                        "el estado de tu cuenta.\n\n" +
                        "Inténtalo nuevamente más tarde.";

                    icono = MessageBoxIcon.Error;

                    break;
            }

            MessageBox.Show(
                this,
                mensaje,
                titulo,
                MessageBoxButtons.OK,
                icono
            );
        }

        // ==========================================
        // MOSTRAR AVISOS
        // ==========================================

        private void MostrarAviso(
            string titulo,
            string mensaje)
        {
            MessageBox.Show(
                this,
                mensaje,
                titulo,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        // ==========================================
        // EVENTO ENVIAR PIN
        // ==========================================

        private async void btnEnviarPin_Click(
            object sender,
            EventArgs e)
        {
            await EnviarPinAsync();
        }

        // ==========================================
        // VOLVER AL INICIO DE SESIÓN
        // ==========================================

        private void lblVolverInicioSesion_Click(
            object sender,
            EventArgs e)
        {
            if (procesando)
                return;

            ControllerRecuperarContrasena.ReiniciarFlujo();

            Close();
        }

        // ==========================================
        // PRESIONAR ENTER
        // ==========================================

        private async void txtUsuario_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                await EnviarPinAsync();
            }
        }
    }
}
