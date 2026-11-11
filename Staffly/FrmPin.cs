
using Controlador;
using Staffly.Componentes;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmPin : Form
    {
        // ==========================================
        // VARIABLES
        // ==========================================

        private DateTime fechaVencimientoPin;
        private DateTime fechaPermitirReenvio;

        private Timer timerVencimiento;
        private Timer timerReenvio;

        private bool procesando = false;
        private bool cerrando = false;
        private bool pinBloqueado = false;
        private bool pinValidado = false;
        private bool recuperacionCompletada = false;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmPin()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            label5.Text =
                ControllerRecuperarContrasena.CorreoUsuario;

            ConfigurarCamposPin();
            ConfigurarTemporizadores();
            ReiniciarTemporizadores();

            Shown += FrmPin_Shown;
        }

        // ==========================================
        // CONFIGURAR CAMPOS PIN
        // ==========================================

        private void ConfigurarCamposPin()
        {
            txtPin1.TextChanged += TxtPin1_TextChanged;
            txtPin2.TextChanged += TxtPin2_TextChanged;
            txtPin3.TextChanged += TxtPin3_TextChanged;
            txtPin4.TextChanged += TxtPin4_TextChanged;
            txtPin5.TextChanged += TxtPin5_TextChanged;
            txtPin6.TextChanged += TxtPin6_TextChanged;

            foreach (CustomTextBox caja in new[]
            {
                txtPin1,
                txtPin2,
                txtPin3,
                txtPin4,
                txtPin5,
                txtPin6
            })
            {
                caja.MaxLength = 1;

                caja.KeyPress -= TxtPin_KeyPress;
                caja.KeyPress += TxtPin_KeyPress;
            }
        }

        // ==========================================
        // CONFIGURAR TEMPORIZADORES
        // ==========================================

        private void ConfigurarTemporizadores()
        {
            timerVencimiento = new Timer
            {
                Interval = 1000
            };

            timerVencimiento.Tick +=
                TimerVencimiento_Tick;

            timerReenvio = new Timer
            {
                Interval = 1000
            };

            timerReenvio.Tick +=
                TimerReenvio_Tick;
        }

        // ==========================================
        // REINICIAR TEMPORIZADORES
        // ==========================================

        private void ReiniciarTemporizadores()
        {
            // SQL Server controla la vigencia real.
            fechaVencimientoPin =
                DateTime.Now.AddMinutes(10);

            fechaPermitirReenvio =
                DateTime.Now.AddSeconds(60);

            timerVencimiento.Start();
            timerReenvio.Start();

            ActualizarTiempoVencimiento();
            ActualizarTiempoReenvio();
        }

        // ==========================================
        // FORMULARIO MOSTRADO
        // ==========================================

        private async void FrmPin_Shown(
            object sender,
            EventArgs e)
        {
            txtPin1.Focus();

            await ConsultarEstadoInicialAsync();
        }

        // ==========================================
        // CONSULTAR ESTADO INICIAL
        // ==========================================

        private async Task ConsultarEstadoInicialAsync()
        {
            if (procesando || cerrando)
                return;

            procesando = true;
            btnVerificarPin.Enabled = false;

            try
            {
                int estado = await Task.Run(() =>
                    ControllerRecuperarContrasena
                        .ConsultarEstadoPin());

                if (cerrando || IsDisposed || Disposing)
                    return;

                switch (estado)
                {
                    case 0:
                        break;

                    case -2:
                        BloquearVerificacion();

                        MessageBox.Show(
                            this,
                            "Has agotado los 3 intentos " +
                            "de verificación.\n\n" +
                            "Debes solicitar un PIN nuevo.",
                            "Intentos agotados",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        break;

                    case -3:
                        BloquearVerificacion();

                        lblVencimiento.Text =
                            "El PIN ya no está disponible";
                        break;

                    case -4:
                        MessageBox.Show(
                            this,
                            "No fue posible consultar " +
                            "el estado del PIN.",
                            "Error de conexión",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        break;

                    case -5:
                        BloquearVerificacion();

                        MessageBox.Show(
                            this,
                            "La cuenta no está disponible " +
                            "para recuperar su contraseña.",
                            "Cuenta no disponible",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        break;
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        this,
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                procesando = false;

                if (!cerrando && !IsDisposed && !Disposing)
                {
                    btnVerificarPin.Enabled =
                        !pinBloqueado && !pinValidado;

                    ActualizarTiempoReenvio();
                }
            }
        }

        // ==========================================
        // OBTENER PIN
        // ==========================================

        private string ObtenerPin()
        {
            return txtPin1.Text +
                   txtPin2.Text +
                   txtPin3.Text +
                   txtPin4.Text +
                   txtPin5.Text +
                   txtPin6.Text;
        }

        // ==========================================
        // VERIFICAR PIN
        // ==========================================

        private async Task VerificarPinAsync()
        {
            if (procesando ||
                cerrando ||
                pinBloqueado ||
                pinValidado)
                return;

            string pin = ObtenerPin();

            if (pin.Length != 6)
            {
                MessageBox.Show(
                    this,
                    "Ingrese los seis dígitos del PIN.",
                    "PIN incompleto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            procesando = true;
            btnVerificarPin.Enabled = false;
            lblReenviar.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                int resultado = await Task.Run(() =>
                    ControllerRecuperarContrasena
                        .ValidarPin(pin));

                if (cerrando || IsDisposed || Disposing)
                    return;

                switch (resultado)
                {
                    case 0:
                        pinValidado = true;

                        timerVencimiento.Stop();
                        timerReenvio.Stop();

                        MessageBox.Show(
                            this,
                            "PIN verificado correctamente.",
                            "Staffly",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        AbrirCambioContrasena();
                        break;

                    case -1:
                        MessageBox.Show(
                            this,
                            "El PIN ingresado es incorrecto.",
                            "PIN incorrecto",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        LimpiarCamposPin();
                        break;

                    case -2:
                        BloquearVerificacion();

                        MessageBox.Show(
                            this,
                            "Has agotado los 3 intentos " +
                            "de verificación.\n\n" +
                            "Debes solicitar un PIN nuevo.",
                            "Intentos agotados",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        break;

                    case -3:
                        BloquearVerificacion();

                        MessageBox.Show(
                            this,
                            "El PIN ha vencido o ya " +
                            "fue utilizado.\n\n" +
                            "Solicita un PIN nuevo.",
                            "PIN no disponible",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        break;

                    case -4:
                        MessageBox.Show(
                            this,
                            "No fue posible consultar " +
                            "la base de datos.",
                            "Error de conexión",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        break;

                    case -5:
                        BloquearVerificacion();

                        MessageBox.Show(
                            this,
                            "La cuenta no está habilitada " +
                            "para recuperar contraseñas.",
                            "Cuenta no disponible",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        break;
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        this,
                        "Error al verificar PIN:\n\n" +
                        ex.Message,
                        "Staffly - Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                procesando = false;

                if (!cerrando && !IsDisposed && !Disposing)
                {
                    Cursor = Cursors.Default;

                    btnVerificarPin.Enabled =
                        !pinBloqueado && !pinValidado;

                    ActualizarTiempoReenvio();
                }
            }
        }

        // ==========================================
        // BLOQUEAR VERIFICACIÓN
        // ==========================================

        private void BloquearVerificacion()
        {
            pinBloqueado = true;

            btnVerificarPin.Enabled = false;

            foreach (CustomTextBox caja in new[]
            {
                txtPin1,
                txtPin2,
                txtPin3,
                txtPin4,
                txtPin5,
                txtPin6
            })
            {
                caja.Enabled = false;
            }

            lblVencimiento.Text =
                "Solicita un PIN nuevo";
        }

        // ==========================================
        // HABILITAR VERIFICACIÓN
        // ==========================================

        private void HabilitarVerificacion()
        {
            pinBloqueado = false;
            pinValidado = false;

            foreach (CustomTextBox caja in new[]
            {
                txtPin1,
                txtPin2,
                txtPin3,
                txtPin4,
                txtPin5,
                txtPin6
            })
            {
                caja.Enabled = true;
            }

            btnVerificarPin.Enabled = true;

            LimpiarCamposPin();
        }

        // ==========================================
        // REENVIAR PIN
        // ==========================================

        private async Task ReenviarPinAsync()
        {
            if (procesando ||
                cerrando ||
                !lblReenviar.Enabled)
                return;

            string usuario =
                ControllerRecuperarContrasena.NombreUsuario;

            if (string.IsNullOrWhiteSpace(usuario))
                return;

            procesando = true;
            lblReenviar.Enabled = false;
            btnVerificarPin.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                string correo =
                    await ControllerRecuperarContrasena
                        .GenerarYEnviarPinAsync(usuario);

                if (cerrando || IsDisposed || Disposing)
                    return;

                if (string.IsNullOrWhiteSpace(correo))
                {
                    MessageBox.Show(
                        this,
                        "No fue posible reenviar el PIN.\n\n" +
                        "Verifica que hayan transcurrido " +
                        "60 segundos desde la última solicitud.",
                        "Reenvío no disponible",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                label5.Text = correo;

                HabilitarVerificacion();
                ReiniciarTemporizadores();

                MessageBox.Show(
                    this,
                    "Se ha enviado un nuevo PIN.",
                    "PIN reenviado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        this,
                        "Error al reenviar el PIN:\n\n" +
                        ex.Message,
                        "Staffly - Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                procesando = false;

                if (!cerrando && !IsDisposed && !Disposing)
                {
                    Cursor = Cursors.Default;

                    btnVerificarPin.Enabled =
                        !pinBloqueado && !pinValidado;

                    ActualizarTiempoReenvio();
                }
            }
        }

        // ==========================================
        // ABRIR CAMBIO DE CONTRASEÑA
        // ==========================================

        private void AbrirCambioContrasena()
        {
            try
            {
                Hide();
                using (FrmReestablecerCredenciales frm = new FrmReestablecerCredenciales())
                {
                    DialogResult resultado = frm.ShowDialog(this);
                    if (resultado == DialogResult.OK)
                    {
                        recuperacionCompletada = true;
                        ControllerRecuperarContrasena.ReiniciarFlujo();
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }
                }

                // El PIN validado se conserva si el usuario cancela.
                if (!IsDisposed && !Disposing)
                {
                    Show();
                    Activate();
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    Show();
                    Activate();
                    MessageBox.Show(this,
                        "No se pudo completar el proceso:\n\n" + ex.Message,
                        "Staffly - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // LIMPIAR CASILLAS
        // ==========================================

        private void LimpiarCamposPin()
        {
            txtPin1.Clear();
            txtPin2.Clear();
            txtPin3.Clear();
            txtPin4.Clear();
            txtPin5.Clear();
            txtPin6.Clear();

            txtPin1.Focus();
        }

        // ==========================================
        // TEMPORIZADOR VENCIMIENTO
        // ==========================================

        private void TimerVencimiento_Tick(
            object sender,
            EventArgs e)
        {
            ActualizarTiempoVencimiento();
        }

        private void ActualizarTiempoVencimiento()
        {
            if (pinBloqueado || pinValidado)
                return;

            TimeSpan restante =
                fechaVencimientoPin - DateTime.Now;

            if (restante.TotalSeconds <= 0)
            {
                timerVencimiento.Stop();

                BloquearVerificacion();

                lblVencimiento.Text =
                    "El PIN ha vencido";

                return;
            }

            lblVencimiento.Text = string.Format(
                "El PIN vence en {0:00}:{1:00}",
                (int)restante.TotalMinutes,
                restante.Seconds
            );
        }

        // ==========================================
        // TEMPORIZADOR REENVÍO
        // ==========================================

        private void TimerReenvio_Tick(
            object sender,
            EventArgs e)
        {
            ActualizarTiempoReenvio();
        }

        private void ActualizarTiempoReenvio()
        {
            TimeSpan restante =
                fechaPermitirReenvio - DateTime.Now;

            if (restante.TotalSeconds <= 0)
            {
                timerReenvio.Stop();

                lblReenviar.Text = "Reenviar PIN";

                lblReenviar.Enabled =
                    !procesando &&
                    !cerrando &&
                    !pinValidado;

                return;
            }

            lblReenviar.Text = string.Format(
                "Reenviar en {0:00}:{1:00}s",
                (int)restante.TotalMinutes,
                restante.Seconds
            );

            lblReenviar.Enabled = false;
        }

        // ==========================================
        // EVENTOS
        // ==========================================

        private async void btnVerificarPin_Click(
            object sender,
            EventArgs e)
        {
            await VerificarPinAsync();
        }

        private async void lblReenviar_Click(
            object sender,
            EventArgs e)
        {
            await ReenviarPinAsync();
        }

        private void lblVolverInicioSesion_Click(
            object sender,
            EventArgs e)
        {
            if (procesando)
                return;

            ControllerRecuperarContrasena
                .ReiniciarFlujo();

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TxtPin_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Evento conservado del diseñador.
        private void txtPin1_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            TxtPin_KeyPress(sender, e);
        }

        private void TxtPin1_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtPin1.Text.Length == 1)
                txtPin2.Focus();
        }

        private void TxtPin2_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtPin2.Text.Length == 1)
                txtPin3.Focus();
        }

        private void TxtPin3_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtPin3.Text.Length == 1)
                txtPin4.Focus();
        }

        private void TxtPin4_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtPin4.Text.Length == 1)
                txtPin5.Focus();
        }

        private void TxtPin5_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtPin5.Text.Length == 1)
                txtPin6.Focus();
        }

        private void TxtPin6_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtPin6.Text.Length == 1 &&
                !procesando &&
                !pinBloqueado &&
                !pinValidado)
            {
                _ = VerificarPinAsync();
            }
        }

        // ==========================================
        // CERRAR FORMULARIO
        // ==========================================

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (procesando &&
                !recuperacionCompletada &&
                e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                return;
            }

            base.OnFormClosing(e);

            if (!e.Cancel)
                cerrando = true;
        }

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            timerVencimiento.Stop();
            timerReenvio.Stop();

            timerVencimiento.Dispose();
            timerReenvio.Dispose();

            base.OnFormClosed(e);
        }
    }
}
