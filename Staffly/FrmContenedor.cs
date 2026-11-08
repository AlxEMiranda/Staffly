using Controlador;
using Staffly.Componentes;
using Staffly.Utilidades;
using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmContenedor : Form
    {
        private Form formActual = null!;
        private FrmDashboard frmDashboard = null!;
        private FrmColaboradores frmColaboradores = null!;
        private FrmUsuarios frmUsuarios = null!;
        private System.Windows.Forms.Timer timerTransicion = null!;

        // Indica que el contenedor se cierra por "Cerrar sesión" y no por la X
        private bool _cerrandoSesion = false;

        private const int PosicionInicialY = 40;
        private const double FactorSuavizado = 0.25;

        public FrmContenedor()
        {
            InitializeComponent();

            // 1. Configuración de pantalla completa
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.Manual;
            Rectangle areaTrabajo = Screen.PrimaryScreen.WorkingArea;
            this.Size = areaTrabajo.Size;
            this.Location = areaTrabajo.Location;

            // 2. Anclaje y limpieza
            customHeaderBar1.Dock = DockStyle.Top;
            panelContenido.Dock = DockStyle.Fill;
            this.Padding = Padding.Empty;
            this.Margin = Padding.Empty;
            panelContenido.Padding = Padding.Empty;
            panelContenido.Margin = Padding.Empty;

            // 3. Eventos
            ConfigurarTemporizador();
            ConfigurarHeader();
            customHeaderBar1.SelectedIndexChanged += CustomHeaderBar1_SelectedIndexChanged;
            customHeaderBar1.UserMenuItemClick += CustomHeaderBar1_UserMenuItemClick;
            panelContenido.Resize += PanelContenido_Resize;

            // 4. Cargar formulario inicial
            frmDashboard = new FrmDashboard();
            PrepararFormulario(frmDashboard);
            formActual = frmDashboard;
            frmDashboard.Size = panelContenido.Size;
            frmDashboard.Location = Point.Empty;
            frmDashboard.Show();
            frmDashboard.BringToFront();
            customHeaderBar1.SelectedIndex = 0;

            ActualizarHeader();
        }

        // Pregunta confirmación solo cuando el usuario cierra con la X.
        // No borra la sesión guardada: la próxima vez entra directo.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (!_cerrandoSesion && e.CloseReason == CloseReason.UserClosing)
            {
                var r = MessageBox.Show("¿Desea salir de la aplicación?",
                                        "Confirmar salida",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question);
                if (r == DialogResult.No)
                    e.Cancel = true;
            }
        }

        // Si se cerró por la X (no por "Cerrar sesión"), termina la aplicación
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (!_cerrandoSesion)
                Application.Exit();
        }

        private void ConfigurarHeader()
        {
            customHeaderBar1.UserName = ControllerLogin.NombreUsuario ?? "Usuario";
            customHeaderBar1.UserRole = ControllerLogin.IdRol == 1 ? "Administrador" : "Operador";
            customHeaderBar1.UserMenuItems = new string[] { "Mi perfil", "Cerrar sesión" };
        }

        private void ActualizarHeader()
        {
            customHeaderBar1.UserName = ControllerLogin.NombreUsuario ?? "Usuario";
            customHeaderBar1.UserRole = ControllerLogin.IdRol == 1 ? "Administrador" : "Operador";
            customHeaderBar1.UserMenuItems = new string[] { "Mi perfil", "Cerrar sesión" };
        }

        private void ConfigurarTemporizador()
        {
            timerTransicion = new System.Windows.Forms.Timer { Interval = 10 };
            timerTransicion.Tick += EjecutarTransicionSuave;
        }

        private void PrepararFormulario(Form formHijo)
        {
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.None;
            formHijo.Size = panelContenido.Size;
            formHijo.Visible = false;

            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                           ?.SetValue(formHijo, true, null);

            panelContenido.Controls.Add(formHijo);
        }

        private void MostrarFormulario(Form formHijo)
        {
            if (formActual == formHijo && formActual.Top == 0) return;

            timerTransicion.Stop();
            foreach (Control control in panelContenido.Controls)
            {
                if (control is Form frm) frm.Hide();
            }

            formActual = formHijo;
            formActual.Size = panelContenido.Size;
            formActual.Location = new Point(0, PosicionInicialY);
            formActual.Show();
            formActual.BringToFront();
            timerTransicion.Start();
        }

        private void EjecutarTransicionSuave(object sender, EventArgs e)
        {
            if (formActual == null)
            {
                timerTransicion.Stop();
                return;
            }

            int distanciaRestante = formActual.Top;
            if (distanciaRestante > 0)
            {
                int pasoMover = (int)Math.Ceiling(distanciaRestante * FactorSuavizado);
                formActual.Top -= pasoMover;
            }
            else
            {
                formActual.Top = 0;
                timerTransicion.Stop();
            }
        }

        private void PanelContenido_Resize(object sender, EventArgs e)
        {
            if (formActual != null)
            {
                formActual.Size = panelContenido.Size;
                if (!timerTransicion.Enabled) formActual.Location = Point.Empty;
            }
        }

        private void CustomHeaderBar1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (customHeaderBar1.SelectedIndex < 0) return;

            switch (customHeaderBar1.Items[customHeaderBar1.SelectedIndex])
            {
                case "Inicio":
                    if (frmDashboard == null || frmDashboard.IsDisposed)
                    {
                        frmDashboard = new FrmDashboard();
                        PrepararFormulario(frmDashboard);
                    }
                    MostrarFormulario(frmDashboard);
                    break;

                case "Colaboradores":
                    if (frmColaboradores == null || frmColaboradores.IsDisposed)
                    {
                        frmColaboradores = new FrmColaboradores();
                        PrepararFormulario(frmColaboradores);
                    }
                    MostrarFormulario(frmColaboradores);
                    break;

                case "Usuarios":
                    if (frmUsuarios == null || frmUsuarios.IsDisposed)
                    {
                        frmUsuarios = new FrmUsuarios();
                        PrepararFormulario(frmUsuarios);
                    }
                    MostrarFormulario(frmUsuarios);
                    break;
            }
        }

        private void CustomHeaderBar1_UserMenuItemClick(object sender, HeaderMenuItemEventArgs e)
        {
            if (e.Text == "Cerrar sesión") CerrarSesion();
        }

        private void CerrarSesion()
        {
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // 1. Limpiar estado y borrar la sesión guardada
                ControllerLogin.CerrarSesion();
                SesionLocal.Borrar();
                ControllerReestablecerCredenciales.LimpiarEstado();
                ControllerRecuperarContrasena.ReiniciarFlujo();

                // 2. Mostrar un login nuevo (no modal)
                var frmLogin = new FrmLogin();

                // Si el usuario cierra el login con la X sin haber iniciado sesión, se cierra la app
                frmLogin.FormClosed += (s, e) =>
                {
                    if (ControllerLogin.IdUsuario == 0)
                        Application.Exit();
                };

                frmLogin.Show();

                // 3. Cerrar este contenedor sin terminar la aplicación
                _cerrandoSesion = true;
                this.Close();
            }
        }
    }
}