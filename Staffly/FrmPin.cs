using Controlador;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmPin : Form
    {
        private DateTime fechaVencimientoPin;
        private DateTime fechaPermitirReenvio;
        private Timer timerVencimiento;
        private Timer timerReenvio;

        public FrmPin()
        {
            InitializeComponent();

            // Mostrar el correo al que se envió el PIN
            label5.Text = ControllerRecuperarContrasena.CorreoUsuario;

            // Asignar eventos TextChanged manualmente para navegación entre campos
            txtPin1.TextChanged += TxtPin1_TextChanged;
            txtPin2.TextChanged += TxtPin2_TextChanged;
            txtPin3.TextChanged += TxtPin3_TextChanged;
            txtPin4.TextChanged += TxtPin4_TextChanged;
            txtPin5.TextChanged += TxtPin5_TextChanged;
            txtPin6.TextChanged += TxtPin6_TextChanged;

            // Asignar evento KeyPress manualmente (todos comparten el mismo)
            txtPin1.KeyPress += TxtPin_KeyPress;
            txtPin2.KeyPress += TxtPin_KeyPress;
            txtPin3.KeyPress += TxtPin_KeyPress;
            txtPin4.KeyPress += TxtPin_KeyPress;
            txtPin5.KeyPress += TxtPin_KeyPress;
            txtPin6.KeyPress += TxtPin_KeyPress;

            // Inicializar temporizadores
            timerVencimiento = new Timer { Interval = 1000 };
            timerVencimiento.Tick += TimerVencimiento_Tick;

            timerReenvio = new Timer { Interval = 1000 };
            timerReenvio.Tick += TimerReenvio_Tick;

            // Iniciar conteos
            fechaVencimientoPin = DateTime.Now.AddMinutes(3);
            fechaPermitirReenvio = DateTime.Now.AddSeconds(60);

            timerVencimiento.Start();
            timerReenvio.Start();

            txtPin1.Focus();
        }

        // Valida el PIN ingresado concatenando los 6 dígitos
        private void VerificarPin()
        {
            string pin = txtPin1.Text + txtPin2.Text + txtPin3.Text +
                         txtPin4.Text + txtPin5.Text + txtPin6.Text;

            if (pin.Length != 6)
            {
                MessageBox.Show("Por favor, ingrese el PIN completo de 6 dígitos.",
                                "PIN incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            try
            {
                // Llama al controlador (que delega al modelo autónomo)
                bool pinValido = ControllerRecuperarContrasena.ValidarPin(pin);

                if (pinValido)
                {
                    timerVencimiento.Stop();
                    timerReenvio.Stop();

                    MessageBox.Show("PIN verificado correctamente.",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var frmReestablecer = new FrmReestablecerCredenciales();
                    frmReestablecer.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("PIN incorrecto o vencido. Intente nuevamente.",
                                    "PIN inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LimpiarCamposPin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // Limpia todos los campos de PIN y enfoca el primero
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

        // Temporizador que muestra el tiempo restante para que venza el PIN
        private void TimerVencimiento_Tick(object sender, EventArgs e)
        {
            var tiempoRestante = fechaVencimientoPin - DateTime.Now;

            if (tiempoRestante.TotalSeconds <= 0)
            {
                timerVencimiento.Stop();
                lblVencimiento.Text = "El PIN ha vencido";
                MessageBox.Show("El PIN ha vencido. Solicite uno nuevo.",
                                "PIN vencido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                lblVencimiento.Text = $"El pin vence en {tiempoRestante.Minutes:D2}:{tiempoRestante.Seconds:D2}";
            }
        }

        // Temporizador que controla cuándo se puede reenviar el PIN
        private void TimerReenvio_Tick(object sender, EventArgs e)
        {
            var tiempoRestante = fechaPermitirReenvio - DateTime.Now;

            if (tiempoRestante.TotalSeconds <= 0)
            {
                timerReenvio.Stop();
                lblReenviar.Text = "Reenviar PIN";
                lblReenviar.Enabled = true;
            }
            else
            {
                lblReenviar.Text = $"Reenviar en {tiempoRestante.Minutes:D2}:{tiempoRestante.Seconds:D2}s";
                lblReenviar.Enabled = false;
            }
        }

        // Reenvía el PIN al correo del usuario
        private void ReenviarPin()
        {
            if (lblReenviar.Enabled)
            {
                string correo = ControllerRecuperarContrasena.GenerarYEnviarPin(
                    ControllerRecuperarContrasena.NombreUsuario);

                if (correo != null)
                {
                    MessageBox.Show("Se ha reenviado el PIN a su correo.",
                                    "PIN reenviado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reiniciar temporizadores
                    fechaVencimientoPin = DateTime.Now.AddMinutes(3);
                    fechaPermitirReenvio = DateTime.Now.AddSeconds(60);
                    timerVencimiento.Start();
                    timerReenvio.Start();

                    LimpiarCamposPin();
                }
            }
        }

        // Eventos de botones y enlaces (Nombres exactos para el Diseñador)
        private void btnVerificarPin_Click(object sender, EventArgs e) => VerificarPin();
        private void lblReenviar_Click(object sender, EventArgs e) => ReenviarPin();

        private void lblVolverInicioSesion_Click(object sender, EventArgs e)
        {
            timerVencimiento.Stop();
            timerReenvio.Stop();
            var frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Close();
        }

        // Validación de entrada: Solo números
        private void txtPin1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Evento compartido para todos los campos PIN
        private void TxtPin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Eventos de navegación automática entre campos
        private void TxtPin1_TextChanged(object sender, EventArgs e)
        {
            if (txtPin1.Text.Length == 1) txtPin2.Focus();
        }

        private void TxtPin2_TextChanged(object sender, EventArgs e)
        {
            if (txtPin2.Text.Length == 1) txtPin3.Focus();
        }

        private void TxtPin3_TextChanged(object sender, EventArgs e)
        {
            if (txtPin3.Text.Length == 1) txtPin4.Focus();
        }

        private void TxtPin4_TextChanged(object sender, EventArgs e)
        {
            if (txtPin4.Text.Length == 1) txtPin5.Focus();
        }

        private void TxtPin5_TextChanged(object sender, EventArgs e)
        {
            if (txtPin5.Text.Length == 1) txtPin6.Focus();
        }

        private void TxtPin6_TextChanged(object sender, EventArgs e)
        {
            if (txtPin6.Text.Length == 1) VerificarPin();
        }
    }
}