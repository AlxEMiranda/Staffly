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
        private bool procesando;

        public FrmPin()
        {
            InitializeComponent();
            label5.Text = ControllerRecuperarContrasena.CorreoUsuario;
            txtPin1.TextChanged += TxtPin1_TextChanged;
            txtPin2.TextChanged += TxtPin2_TextChanged;
            txtPin3.TextChanged += TxtPin3_TextChanged;
            txtPin4.TextChanged += TxtPin4_TextChanged;
            txtPin5.TextChanged += TxtPin5_TextChanged;
            txtPin6.TextChanged += TxtPin6_TextChanged;
            foreach (var caja in new[] { txtPin1, txtPin2, txtPin3, txtPin4, txtPin5, txtPin6 })
            {
                caja.MaxLength = 1;
                caja.KeyPress += TxtPin_KeyPress;
            }
            timerVencimiento = new Timer { Interval = 1000 };
            timerVencimiento.Tick += TimerVencimiento_Tick;
            timerReenvio = new Timer { Interval = 1000 };
            timerReenvio.Tick += TimerReenvio_Tick;
            ReiniciarTemporizadores();
        }

        private void ReiniciarTemporizadores()
        {
            // Debe coincidir con el vencimiento real de 10 minutos en SQL Server.
            fechaVencimientoPin = DateTime.Now.AddMinutes(10);
            fechaPermitirReenvio = DateTime.Now.AddSeconds(60);
            lblReenviar.Enabled = false;
            timerVencimiento.Start();
            timerReenvio.Start();
        }

        private void VerificarPin()
        {
            if (procesando) return;
            string pin = txtPin1.Text + txtPin2.Text + txtPin3.Text +
                         txtPin4.Text + txtPin5.Text + txtPin6.Text;
            if (pin.Length != 6)
            {
                MessageBox.Show("Ingrese los 6 dígitos del PIN.", "PIN incompleto",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            procesando = true;
            Cursor = Cursors.WaitCursor;
            try
            {
                int estado = ControllerRecuperarContrasena.EstadoRecuperacion(
                    ControllerRecuperarContrasena.NombreUsuario);
                if (estado != 0)
                {
                    MessageBox.Show("La cuenta no está habilitada para recuperar su contraseña. " +
                        "Contacte al administrador.", "Cuenta no disponible",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (ControllerRecuperarContrasena.ValidarPin(pin))
                {
                    timerVencimiento.Stop();
                    timerReenvio.Stop();
                    MessageBox.Show("PIN verificado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    var frm = new FrmReestablecerCredenciales();
                    frm.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("PIN incorrecto, utilizado o vencido.", "PIN inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LimpiarCamposPin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; procesando = false; }
        }

        private void LimpiarCamposPin()
        {
            txtPin1.Clear(); txtPin2.Clear(); txtPin3.Clear();
            txtPin4.Clear(); txtPin5.Clear(); txtPin6.Clear();
            txtPin1.Focus();
        }

        private void TimerVencimiento_Tick(object sender, EventArgs e)
        {
            TimeSpan restante = fechaVencimientoPin - DateTime.Now;
            if (restante.TotalSeconds <= 0)
            {
                timerVencimiento.Stop();
                lblVencimiento.Text = "El PIN ha vencido";
            }
            else lblVencimiento.Text = string.Format("El PIN vence en {0:00}:{1:00}",
                (int)restante.TotalMinutes, restante.Seconds);
        }

        private void TimerReenvio_Tick(object sender, EventArgs e)
        {
            TimeSpan restante = fechaPermitirReenvio - DateTime.Now;
            if (restante.TotalSeconds <= 0)
            {
                timerReenvio.Stop();
                lblReenviar.Text = "Reenviar PIN";
                lblReenviar.Enabled = true;
            }
            else
            {
                lblReenviar.Text = string.Format("Reenviar en {0:00}:{1:00}s",
                    (int)restante.TotalMinutes, restante.Seconds);
                lblReenviar.Enabled = false;
            }
        }

        private void ReenviarPin()
        {
            if (!lblReenviar.Enabled || procesando) return;
            string usuario = ControllerRecuperarContrasena.NombreUsuario;
            if (ControllerRecuperarContrasena.EstadoRecuperacion(usuario) != 0)
            {
                MessageBox.Show("La cuenta no permite recuperar contraseñas. Contacte al administrador.",
                    "Cuenta no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            procesando = true;
            try
            {
                string correo = ControllerRecuperarContrasena.GenerarYEnviarPin(usuario);
                if (correo == null)
                {
                    MessageBox.Show("No se pudo reenviar el PIN.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Se ha enviado un nuevo PIN.", "PIN reenviado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReiniciarTemporizadores();
                LimpiarCamposPin();
            }
            finally { procesando = false; }
        }

        private void btnVerificarPin_Click(object sender, EventArgs e) => VerificarPin();
        private void lblReenviar_Click(object sender, EventArgs e) => ReenviarPin();
        private void lblVolverInicioSesion_Click(object sender, EventArgs e)
        {
            ControllerRecuperarContrasena.ReiniciarFlujo();
            var frm = new FrmLogin(); frm.Show(); Close();
        }
        private void TxtPin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }
        private void txtPin1_KeyPress(object sender, KeyPressEventArgs e) => TxtPin_KeyPress(sender, e);
        private void TxtPin1_TextChanged(object sender, EventArgs e) { if (txtPin1.Text.Length == 1) txtPin2.Focus(); }
        private void TxtPin2_TextChanged(object sender, EventArgs e) { if (txtPin2.Text.Length == 1) txtPin3.Focus(); }
        private void TxtPin3_TextChanged(object sender, EventArgs e) { if (txtPin3.Text.Length == 1) txtPin4.Focus(); }
        private void TxtPin4_TextChanged(object sender, EventArgs e) { if (txtPin4.Text.Length == 1) txtPin5.Focus(); }
        private void TxtPin5_TextChanged(object sender, EventArgs e) { if (txtPin5.Text.Length == 1) txtPin6.Focus(); }
        private void TxtPin6_TextChanged(object sender, EventArgs e) { if (txtPin6.Text.Length == 1) VerificarPin(); }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerVencimiento.Stop(); timerReenvio.Stop();
            timerVencimiento.Dispose(); timerReenvio.Dispose();
            base.OnFormClosed(e);
        }
    }
}
