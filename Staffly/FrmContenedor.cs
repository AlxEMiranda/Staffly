using Controlador;
using Staffly.Componentes;
using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmContenedor : Form
    {
        private Form? formActual;
        private FrmDashboard? frmDashboard;
        private FrmColaboradores? frmColaboradores;
        private System.Windows.Forms.Timer timerTransicion = null!;

        private const int posicionInicialY = 40;
        private const double factorSuavizado = 0.25;

        public FrmContenedor()
        {
            InitializeComponent();

            // 1. Configuración de pantalla completa (respetando barra de tareas)
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.Manual;
            Rectangle areaTrabajo = Screen.PrimaryScreen.WorkingArea;
            this.Size = areaTrabajo.Size;
            this.Location = areaTrabajo.Location;

            // 2. Anclaje y limpieza de espacios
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
        }

        private void ConfigurarHeader()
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
            formActual.Location = new Point(0, posicionInicialY);
            formActual.Show();
            formActual.BringToFront();
            timerTransicion.Start();
        }

        private void EjecutarTransicionSuave(object? sender, EventArgs e)
        {
            if (formActual == null) { timerTransicion.Stop(); return; }

            int distanciaRestante = formActual.Top;
            if (distanciaRestante > 0)
            {
                int pasoMover = (int)Math.Ceiling(distanciaRestante * factorSuavizado);
                formActual.Top -= pasoMover;
            }
            else
            {
                formActual.Top = 0;
                timerTransicion.Stop();
            }
        }

        private void PanelContenido_Resize(object? sender, EventArgs e)
        {
            if (formActual != null)
            {
                formActual.Size = panelContenido.Size;
                if (!timerTransicion.Enabled) formActual.Location = Point.Empty;
            }
        }

        private void CustomHeaderBar1_SelectedIndexChanged(object? sender, EventArgs e)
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
            }
        }

        private void CustomHeaderBar1_UserMenuItemClick(object? sender, HeaderMenuItemEventArgs e)
        {
            if (e.Text == "Cerrar sesión") CerrarSesion();
        }

        // 🔥 MÉTODO CORREGIDO DE CIERRE DE SESIÓN
        private void CerrarSesion()
        {
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // 1. Limpiar estado
                ControllerLogin.CerrarSesion();
                ControllerReestablecerCredenciales.LimpiarEstado();
                ControllerRecuperarContrasena.NombreUsuario = null;
                ControllerRecuperarContrasena.CorreoUsuario = null;

                // 2. Ocultar el contenedor actual
                this.Hide();

                // 3. Mostrar el Login como ventana modal (pausa la ejecución aquí)
                FrmLogin frmLogin = new FrmLogin();
                DialogResult loginResult = frmLogin.ShowDialog();

                // 4. Si el usuario cerró el login con la "X" (no inició sesión), cerramos la app
                if (loginResult != DialogResult.OK)
                {
                    Application.Exit();
                }
                else
                {
                    // Si inició sesión, el FrmLogin ya abrió un NUEVO contenedor y se cerró.
                    // Este contenedor viejo ya no sirve, lo cerramos definitivamente.
                    this.Close();
                }
            }
        }
    }
}