using Controlador;
using Staffly.Componentes;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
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
        private bool _cerrandoSesion = false;
        private HashSet<string> _permisos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private bool _revirtiendoSeleccion;
        private string _ultimaSeccion = "Inicio";

        private const int PosicionInicialY = 40;
        private const double FactorSuavizado = 0.25;

        public FrmContenedor()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.Manual;
            Rectangle areaTrabajo = Screen.PrimaryScreen.WorkingArea;
            Size = areaTrabajo.Size;
            Location = areaTrabajo.Location;

            customHeaderBar1.Dock = DockStyle.Top;
            panelContenido.Dock = DockStyle.Fill;
            Padding = Padding.Empty;
            Margin = Padding.Empty;
            panelContenido.Padding = Padding.Empty;
            panelContenido.Margin = Padding.Empty;

            ConfigurarTemporizador();
            ConfigurarHeader();
            customHeaderBar1.SelectedIndexChanged += CustomHeaderBar1_SelectedIndexChanged;
            customHeaderBar1.UserMenuItemClick += CustomHeaderBar1_UserMenuItemClick;
            panelContenido.Resize += PanelContenido_Resize;

            try
            {
                _permisos = ControllerPermisos.ObtenerMisPermisos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los permisos. Se denegará el acceso a los módulos protegidos.\n" + ex.Message,
                    "Permisos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            AplicarPermisosAlHeader();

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

        private bool TienePermiso(string nombre) => _permisos.Contains(nombre);

        private void AplicarPermisosAlHeader()
        {
            // Items es un arreglo de cadenas; el componente ya recalcula el ancho
            // y la posición de cada botón cuando se cambia esta propiedad.
            var opciones = new List<string> { "Inicio" };
            if (TienePermiso("Ver colaboradores")) opciones.Add("Colaboradores");
            if (TienePermiso("Realizar búsquedas")) opciones.Add("Búsqueda");
            if (TienePermiso("Gestionar usuarios")) opciones.Add("Usuarios");
            if (TienePermiso("Ver historial de actividades")) opciones.Add("Historial");

            customHeaderBar1.Items = opciones.ToArray();
            customHeaderBar1.ShowSettingsButton = TienePermiso("Configuración");
            customHeaderBar1.SelectedIndex = 0;
            _ultimaSeccion = "Inicio";
        }

        private void RevertirSeleccion()
        {
            int anterior = Array.IndexOf(customHeaderBar1.Items, _ultimaSeccion);
            if (anterior < 0) anterior = 0;
            _revirtiendoSeleccion = true;
            try { customHeaderBar1.SelectedIndex = anterior; }
            finally { _revirtiendoSeleccion = false; }
        }

        private bool AutorizarModulo(string permiso)
        {
            // Reconsulta SQL al abrir el módulo para no confiar solo en la caché visual.
            try
            {
                if (ControllerPermisos.TengoPermiso(permiso)) return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo verificar el permiso.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            MessageBox.Show("Tu usuario no tiene el permiso: " + permiso,
                "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!_cerrandoSesion && e.CloseReason == CloseReason.UserClosing)
            {
                var r = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar salida",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.No) e.Cancel = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!_cerrandoSesion) Application.Exit();
        }

        private void ConfigurarHeader()
        {
            customHeaderBar1.UserName = ControllerLogin.NombreUsuario ?? "Usuario";
            customHeaderBar1.UserRole = ControllerLogin.IdRol == 1 ? "Administrador" : "Operador";
            customHeaderBar1.UserMenuItems = new string[] { "Mi perfil", "Cerrar sesión" };
        }

        private void ActualizarHeader() => ConfigurarHeader();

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
                if (control is Form frm) frm.Hide();
            formActual = formHijo;
            formActual.Size = panelContenido.Size;
            formActual.Location = new Point(0, PosicionInicialY);
            formActual.Show();
            formActual.BringToFront();
            timerTransicion.Start();
        }

        private void EjecutarTransicionSuave(object sender, EventArgs e)
        {
            if (formActual == null) { timerTransicion.Stop(); return; }
            int distanciaRestante = formActual.Top;
            if (distanciaRestante > 0)
                formActual.Top -= (int)Math.Ceiling(distanciaRestante * FactorSuavizado);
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
            if (_revirtiendoSeleccion) return;
            int indice = customHeaderBar1.SelectedIndex;
            if (indice < 0 || indice >= customHeaderBar1.Items.Length) return;
            string seccion = customHeaderBar1.Items[indice];
            switch (seccion)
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
                    if (!AutorizarModulo("Ver colaboradores")) { RevertirSeleccion(); return; }
                    if (frmColaboradores == null || frmColaboradores.IsDisposed)
                    {
                        frmColaboradores = new FrmColaboradores();
                        PrepararFormulario(frmColaboradores);
                    }
                    MostrarFormulario(frmColaboradores);
                    break;
                case "Usuarios":
                    if (!AutorizarModulo("Gestionar usuarios")) { RevertirSeleccion(); return; }
                    if (frmUsuarios == null || frmUsuarios.IsDisposed)
                    {
                        frmUsuarios = new FrmUsuarios();
                        PrepararFormulario(frmUsuarios);
                    }
                    MostrarFormulario(frmUsuarios);
                    break;
                case "Búsqueda":
                case "Historial":
                    // Los formularios de estos módulos aún no están conectados
                    // al contenedor compartido. No marcar una sección vacía.
                    RevertirSeleccion();
                    return;
            }
            _ultimaSeccion = seccion;
        }

        private void CustomHeaderBar1_UserMenuItemClick(object sender, HeaderMenuItemEventArgs e)
        {
            if (e.Text == "Cerrar sesión") CerrarSesion();
        }

        private void CerrarSesion()
        {
            if (MessageBox.Show("¿Está seguro que desea cerrar sesión?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            ControllerLogin.CerrarSesion();
            SesionLocal.Borrar();
            ControllerReestablecerCredenciales.LimpiarEstado();
            ControllerRecuperarContrasena.ReiniciarFlujo();
            var frmLogin = new FrmLogin();
            frmLogin.FormClosed += (s, e) =>
            {
                if (ControllerLogin.IdUsuario == 0) Application.Exit();
            };
            frmLogin.Show();
            _cerrandoSesion = true;
            Close();
        }
    }
}
