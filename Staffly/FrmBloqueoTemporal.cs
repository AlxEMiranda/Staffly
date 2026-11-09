using Controlador;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmBloqueoTemporal : Form
    {
        private readonly string _usuario;
        private int _segundosRestantes;
        private int _ticks;
        private bool _consultando;
        private bool _puedeCerrar;

        public FrmBloqueoTemporal(string usuario)
        {
            InitializeComponent();
            _usuario = usuario;
        }

        private async void FrmBloqueoTemporal_Shown(object sender, EventArgs e)
        {
            await ConsultarBloqueoAsync();
            if (!_puedeCerrar && !IsDisposed)
                temporizador.Start();
        }

        private void FrmBloqueoTemporal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_puedeCerrar)
            {
                e.Cancel = true;
                return;
            }
            temporizador.Stop();
        }

        private async void temporizador_Tick(object sender, EventArgs e)
        {
            if (_segundosRestantes > 0)
                _segundosRestantes--;
            ActualizarContador();
            _ticks++;
            if (_ticks % 5 == 0 || _segundosRestantes <= 0)
                await ConsultarBloqueoAsync();
        }

        private void ActualizarContador()
        {
            int segundos = Math.Max(0, _segundosRestantes);
            lblContador.Text = string.Format("{0:00}:{1:00}", segundos / 60, segundos % 60);
        }

        private async Task ConsultarBloqueoAsync()
        {
            if (_consultando || _puedeCerrar || IsDisposed)
                return;

            _consultando = true;
            try
            {
                var estado = await Task.Run(() => ControllerLogin.ConsultarBloqueo(_usuario));
                if (IsDisposed) return;

                if (estado.Codigo == -3)
                {
                    _segundosRestantes = Math.Max(1, estado.SegundosRestantes);
                    ActualizarContador();
                    lblMensaje.Text = "Espera a que termine el bloqueo.\n" +
                                      "Un administrador también puede desbloquear tu cuenta.";
                }
                else if (estado.Codigo == 0)
                {
                    _puedeCerrar = true;
                    temporizador.Stop();
                    MessageBox.Show(this,
                        "Tu cuenta ya está desbloqueada. Puedes intentar iniciar sesión.\n\n" +
                        "ADVERTENCIA: Si vuelves a acumular 5 intentos fallidos, " +
                        "tu cuenta quedará bloqueada y solamente un administrador " +
                        "podrá desbloquearla.",
                        "Cuenta desbloqueada - Advertencia de seguridad",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else if (estado.Codigo == -4)
                {
                    lblMensaje.Text = "Sin conexión. Se volverá a consultar automáticamente.";
                    lblContador.Text = "--:--";
                }
                else
                {
                    // Cuenta inactiva, bloqueada por administrador o inexistente.
                    _puedeCerrar = true;
                    temporizador.Stop();
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
            catch
            {
                if (!IsDisposed)
                {
                    lblMensaje.Text = "No se pudo consultar el bloqueo. Reintentando...";
                    lblContador.Text = "--:--";
                }
            }
            finally
            {
                _consultando = false;
            }
        }
    }
}
