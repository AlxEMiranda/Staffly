using Controlador;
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
            timerVencimiento = new Timer();
            timerVencimiento.Interval = 1000;
            timerVencimiento.Tick += TimerVencimiento_Tick;

            timerReenvio = new Timer();
            timerReenvio.Interval = 1000;
            timerReenvio.Tick += TimerReenvio_Tick;

            // Iniciar temporizadores
            fechaVencimientoPin = DateTime.Now.AddMinutes(3);
            fechaPermitirReenvio = DateTime.Now.AddSeconds(60);

            timerVencimiento.Start();
            timerReenvio.Start();

            txtPin1.Focus();
        }


        /// <summary>
        /// Valida el PIN ingresado
        /// </summary>
        private void VerificarPin()
        {
            // Concatenar los 6 dígitos del PIN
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
                bool pinValido = ControllerRecuperarContrasena.ValidarPin(pin);

                if (pinValido)
                {
                    timerVencimiento.Stop();
                    timerReenvio.Stop();

                    MessageBox.Show("PIN verificado correctamente.",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Abrir formulario para restablecer contraseña (Paso 3)
                    FrmReestablecerCredenciales frmReestablecer = new FrmReestablecerCredenciales();
                    frmReestablecer.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("PIN incorrecto o vencido. Intente nuevamente.",
                                    "PIN inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // Limpiar campos de PIN
                    LimpiarCamposPin();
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

        /// <summary>
        /// Limpia todos los campos de PIN y enfoca el primero
        /// </summary>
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

        /// <summary>
        /// Temporizador que muestra el tiempo restante para que venza el PIN
        /// </summary>
        private void TimerVencimiento_Tick(object sender, EventArgs e)
        {
            TimeSpan tiempoRestante = fechaVencimientoPin - DateTime.Now;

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

        /// <summary>
        /// Temporizador que controla cuándo se puede reenviar el PIN
        /// </summary>
        private void TimerReenvio_Tick(object sender, EventArgs e)
        {
            TimeSpan tiempoRestante = fechaPermitirReenvio - DateTime.Now;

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

        /// <summary>
        /// Reenvía el PIN al correo del usuario
        /// </summary>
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

        private void btnVerificarPin_Click(object sender, EventArgs e)
        {
            VerificarPin();
        }

        private void lblReenviar_Click(object sender, EventArgs e)
        {
            ReenviarPin();
        }

        private void lblVolverInicioSesion_Click(object sender, EventArgs e)
        {
            timerVencimiento.Stop();
            timerReenvio.Stop();

            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Close();
        }

        private void txtPin1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Eventos de navegación automática entre campos
        private void TxtPin1_TextChanged(object sender, EventArgs e)
        {
            if (txtPin1.Text.Length == 1)
            {
                txtPin2.Focus();
            }
        }

        private void TxtPin2_TextChanged(object sender, EventArgs e)
        {
            if (txtPin2.Text.Length == 1)
            {
                txtPin3.Focus();
            }
        }

        private void TxtPin3_TextChanged(object sender, EventArgs e)
        {
            if (txtPin3.Text.Length == 1)
            {
                txtPin4.Focus();
            }
        }

        private void TxtPin4_TextChanged(object sender, EventArgs e)
        {
            if (txtPin4.Text.Length == 1)
            {
                txtPin5.Focus();
            }
        }

        private void TxtPin5_TextChanged(object sender, EventArgs e)
        {
            if (txtPin5.Text.Length == 1)
            {
                txtPin6.Focus();
            }
        }

        private void TxtPin6_TextChanged(object sender, EventArgs e)
        {
            if (txtPin6.Text.Length == 1)
            {
                // Auto-verificar cuando complete el último dígito
                VerificarPin();
            }
        }

        // Evento compartido: Solo permite números
        private void TxtPin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
