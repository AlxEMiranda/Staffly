
using Controlador;
using Staffly.Componentes;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmContenedor : Form
    {
        // ==========================================
        // FORMULARIOS
        // ==========================================

        private Form formActual = null!;

        private FrmDashboard frmDashboard = null!;
        private FrmColaboradores frmColaboradores = null!;
        private FrmUsuarios frmUsuarios = null!;
        private FrmHistorial frmHistorial = null!;

        // ==========================================
        // TEMPORIZADORES
        // ==========================================

        private System.Windows.Forms.Timer timerTransicion = null!;
        private System.Windows.Forms.Timer timerNotificaciones = null!;

        // ==========================================
        // ESTADOS
        // ==========================================

        private bool _cerrandoSesion = false;
        private bool _consultandoNotificaciones = false;
        private bool _detenerNotificaciones = false;
        private bool _abriendoNotificaciones = false;

        private bool _revirtiendoSeleccion = false;
        private string _ultimaSeccion = "Inicio";

        private HashSet<string> _permisos =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

        private const int PosicionInicialY = 40;
        private const double FactorSuavizado = 0.25;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmContenedor()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.Manual;

            Rectangle areaTrabajo =
                Screen.PrimaryScreen.WorkingArea;

            Size = areaTrabajo.Size;
            Location = areaTrabajo.Location;

            customHeaderBar1.Dock = DockStyle.Top;
            panelContenido.Dock = DockStyle.Fill;

            Padding = Padding.Empty;
            Margin = Padding.Empty;

            panelContenido.Padding = Padding.Empty;
            panelContenido.Margin = Padding.Empty;

            ConfigurarTemporizador();
            ConfigurarTemporizadorNotificaciones();
            ConfigurarHeader();

            customHeaderBar1.SelectedIndexChanged +=
                CustomHeaderBar1_SelectedIndexChanged;

            customHeaderBar1.UserMenuItemClick +=
                CustomHeaderBar1_UserMenuItemClick;

            customHeaderBar1.BellClick +=
                CustomHeaderBar1_BellClick;

            panelContenido.Resize +=
                PanelContenido_Resize;

            Shown += FrmContenedor_Shown;

            // ======================================
            // CARGAR PERMISOS
            // ======================================

            try
            {
                _permisos =
                    ControllerPermisos.ObtenerMisPermisos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los permisos. " +
                    "Se denegará el acceso a los módulos protegidos.\n" +
                    ex.Message,
                    "Permisos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            AplicarPermisosAlHeader();

            // ======================================
            // FORMULARIO INICIAL
            // ======================================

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

        // ==========================================
        // PERMISOS
        // ==========================================

        private bool TienePermiso(string nombre)
        {
            return _permisos.Contains(nombre);
        }

        private void AplicarPermisosAlHeader()
        {
            var opciones = new List<string>
            {
                "Inicio"
            };

            if (TienePermiso("Ver colaboradores"))
                opciones.Add("Colaboradores");

            if (TienePermiso("Gestionar usuarios"))
                opciones.Add("Usuarios");

            if (TienePermiso("Ver historial de actividades"))
                opciones.Add("Historial");

            customHeaderBar1.Items = opciones.ToArray();

            customHeaderBar1.ShowSettingsButton =
                TienePermiso("Configuración");

            customHeaderBar1.SelectedIndex = 0;

            _ultimaSeccion = "Inicio";
        }

        private void RevertirSeleccion()
        {
            int anterior = Array.IndexOf(
                customHeaderBar1.Items,
                _ultimaSeccion);

            if (anterior < 0)
                anterior = 0;

            _revirtiendoSeleccion = true;

            try
            {
                customHeaderBar1.SelectedIndex = anterior;
            }
            finally
            {
                _revirtiendoSeleccion = false;
            }
        }

        private bool AutorizarModulo(string permiso)
        {
            try
            {
                if (ControllerPermisos.TengoPermiso(permiso))
                    return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo verificar el permiso.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }

            MessageBox.Show(
                "Tu usuario no tiene el permiso: " + permiso,
                "Acceso denegado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        // ==========================================
        // CIERRE DEL FORMULARIO
        // ==========================================

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (!_cerrandoSesion &&
                e.CloseReason == CloseReason.UserClosing)
            {
                var resultado = MessageBox.Show(
                    "¿Desea salir de la aplicación?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.No)
                    e.Cancel = true;
            }

            base.OnFormClosing(e);

            if (!e.Cancel)
            {
                _detenerNotificaciones = true;

                timerNotificaciones?.Stop();
                timerTransicion?.Stop();
            }
        }

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            timerNotificaciones?.Dispose();
            timerTransicion?.Dispose();

            base.OnFormClosed(e);

            if (!_cerrandoSesion)
                Application.Exit();
        }

        // ==========================================
        // CONFIGURACIÓN DEL HEADER
        // ==========================================

        private void ConfigurarHeader()
        {
            customHeaderBar1.UserName =
                ControllerLogin.NombreUsuario ?? "Usuario";

            customHeaderBar1.UserRole =
                ControllerLogin.IdRol == 1
                    ? "Administrador"
                    : "Operador";

            customHeaderBar1.UserMenuItems = new string[]
            {
                "Mi perfil",
                "Cerrar sesión"
            };
        }

        private void ActualizarHeader()
        {
            ConfigurarHeader();
        }

        // ==========================================
        // NOTIFICACIONES ASÍNCRONAS
        // ==========================================

        private void ConfigurarTemporizadorNotificaciones()
        {
            timerNotificaciones =
                new System.Windows.Forms.Timer
                {
                    Interval = 5000
                };

            timerNotificaciones.Tick +=
                TimerNotificaciones_Tick;

            customHeaderBar1.ShowBellBadge = false;
        }

        private async void FrmContenedor_Shown(
            object sender,
            EventArgs e)
        {
            await ActualizarIndicadorNotificacionesAsync();

            if (!_detenerNotificaciones && !IsDisposed)
                timerNotificaciones.Start();
        }

        private async void TimerNotificaciones_Tick(
            object sender,
            EventArgs e)
        {
            await ActualizarIndicadorNotificacionesAsync();
        }

        private async Task ActualizarIndicadorNotificacionesAsync()
        {
            if (_detenerNotificaciones ||
                IsDisposed ||
                Disposing ||
                _consultandoNotificaciones)
            {
                return;
            }

            int usuario = ControllerLogin.IdUsuario;

            if (usuario <= 0)
            {
                customHeaderBar1.ShowBellBadge = false;
                return;
            }

            _consultandoNotificaciones = true;

            try
            {
                int pendientes =
                    await ControllerNotificaciones
                        .ContarSinLeerAsync(usuario);

                if (_detenerNotificaciones ||
                    IsDisposed ||
                    Disposing ||
                    usuario != ControllerLogin.IdUsuario)
                {
                    return;
                }

                bool mostrar = pendientes > 0;

                if (customHeaderBar1.ShowBellBadge != mostrar)
                {
                    customHeaderBar1.ShowBellBadge = mostrar;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Error al consultar notificaciones: " +
                    ex.Message);
            }
            finally
            {
                _consultandoNotificaciones = false;
            }
        }

        // ==========================================
        // ABRIR NOTIFICACIONES
        // ==========================================

        private async void CustomHeaderBar1_BellClick(
            object sender,
            EventArgs e)
        {
            if (_abriendoNotificaciones)
                return;

            _abriendoNotificaciones = true;

            timerNotificaciones.Stop();

            try
            {
                using (FrmNotificaciones frm =
                    new FrmNotificaciones())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el módulo de notificaciones.\n\n" +
                    ex.Message,
                    "Staffly - Notificaciones",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _abriendoNotificaciones = false;

                if (!_detenerNotificaciones && !IsDisposed)
                {
                    await ActualizarIndicadorNotificacionesAsync();

                    if (!_detenerNotificaciones && !IsDisposed)
                        timerNotificaciones.Start();
                }
            }
        }

        // ==========================================
        // TEMPORIZADOR DE TRANSICIÓN
        // ==========================================

        private void ConfigurarTemporizador()
        {
            timerTransicion =
                new System.Windows.Forms.Timer
                {
                    Interval = 10
                };

            timerTransicion.Tick +=
                EjecutarTransicionSuave;
        }

        // ==========================================
        // PREPARAR FORMULARIO HIJO
        // ==========================================

        private void PrepararFormulario(Form formHijo)
        {
            formHijo.TopLevel = false;

            formHijo.FormBorderStyle =
                FormBorderStyle.None;

            formHijo.Dock = DockStyle.None;

            formHijo.Size = panelContenido.Size;

            formHijo.Visible = false;

            typeof(Control)
                .GetProperty(
                    "DoubleBuffered",
                    BindingFlags.NonPublic |
                    BindingFlags.Instance)
                ?.SetValue(formHijo, true, null);

            panelContenido.Controls.Add(formHijo);
        }

        // ==========================================
        // MOSTRAR FORMULARIO HIJO
        // ==========================================

        private void MostrarFormulario(Form formHijo)
        {
            if (formActual == formHijo &&
                formActual.Top == 0)
            {
                return;
            }

            timerTransicion.Stop();

            foreach (Control control in panelContenido.Controls)
            {
                if (control is Form frm)
                    frm.Hide();
            }

            formActual = formHijo;

            formActual.Size = panelContenido.Size;

            formActual.Location =
                new Point(0, PosicionInicialY);

            formActual.Show();

            formActual.BringToFront();

            timerTransicion.Start();
        }

        // ==========================================
        // TRANSICIÓN SUAVE
        // ==========================================

        private void EjecutarTransicionSuave(
            object sender,
            EventArgs e)
        {
            if (formActual == null)
            {
                timerTransicion.Stop();
                return;
            }

            int distanciaRestante = formActual.Top;

            if (distanciaRestante > 0)
            {
                formActual.Top -= (int)Math.Ceiling(
                    distanciaRestante * FactorSuavizado);
            }
            else
            {
                formActual.Top = 0;
                timerTransicion.Stop();
            }
        }

        // ==========================================
        // REDIMENSIONAR CONTENIDO
        // ==========================================

        private void PanelContenido_Resize(
            object sender,
            EventArgs e)
        {
            if (formActual != null)
            {
                formActual.Size = panelContenido.Size;

                if (!timerTransicion.Enabled)
                    formActual.Location = Point.Empty;
            }
        }

        // ==========================================
        // NAVEGACIÓN DEL HEADER
        // ==========================================

        private void CustomHeaderBar1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_revirtiendoSeleccion)
                return;

            int indice = customHeaderBar1.SelectedIndex;

            if (indice < 0 ||
                indice >= customHeaderBar1.Items.Length)
            {
                return;
            }

            string seccion =
                customHeaderBar1.Items[indice];

            switch (seccion)
            {
                // ==================================
                // INICIO
                // ==================================

                case "Inicio":

                    if (frmDashboard == null ||
                        frmDashboard.IsDisposed)
                    {
                        frmDashboard = new FrmDashboard();

                        PrepararFormulario(frmDashboard);
                    }

                    MostrarFormulario(frmDashboard);
                    break;

                // ==================================
                // COLABORADORES
                // ==================================

                case "Colaboradores":

                    if (!AutorizarModulo("Ver colaboradores"))
                    {
                        RevertirSeleccion();
                        return;
                    }

                    if (frmColaboradores == null ||
                        frmColaboradores.IsDisposed)
                    {
                        frmColaboradores =
                            new FrmColaboradores();

                        PrepararFormulario(frmColaboradores);
                    }

                    MostrarFormulario(frmColaboradores);
                    break;

                // ==================================
                // USUARIOS
                // ==================================

                case "Usuarios":

                    if (!AutorizarModulo("Gestionar usuarios"))
                    {
                        RevertirSeleccion();
                        return;
                    }

                    if (frmUsuarios == null ||
                        frmUsuarios.IsDisposed)
                    {
                        frmUsuarios = new FrmUsuarios();

                        PrepararFormulario(frmUsuarios);
                    }

                    MostrarFormulario(frmUsuarios);
                    break;

                // ==================================
                // HISTORIAL DE ACTIVIDADES
                // ==================================

                case "Historial":

                    if (!AutorizarModulo(
                        "Ver historial de actividades"))
                    {
                        RevertirSeleccion();
                        return;
                    }

                    if (frmHistorial == null ||
                        frmHistorial.IsDisposed)
                    {
                        frmHistorial = new FrmHistorial();

                        PrepararFormulario(frmHistorial);
                    }

                    MostrarFormulario(frmHistorial);
                    break;

            }

            _ultimaSeccion = seccion;
        }

        // ==========================================
        // MENÚ DEL USUARIO
        // ==========================================

        private void CustomHeaderBar1_UserMenuItemClick(
            object sender,
            HeaderMenuItemEventArgs e)
        {
            if (e.Text == "Cerrar sesión")
            {
                CerrarSesion();
            }
        }

        // ==========================================
        // CERRAR SESIÓN
        // ==========================================

        private void CerrarSesion()
        {
            if (MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
            {
                return;
            }

            _detenerNotificaciones = true;

            timerNotificaciones.Stop();

            ControllerLogin.CerrarSesion();

            SesionLocal.Borrar();

            ControllerReestablecerCredenciales.LimpiarEstado();

            ControllerRecuperarContrasena.ReiniciarFlujo();

            var frmLogin = new FrmLogin();

            frmLogin.FormClosed += (s, e) =>
            {
                if (ControllerLogin.IdUsuario == 0)
                    Application.Exit();
            };

            frmLogin.Show();

            _cerrandoSesion = true;

            Close();
        }
    }
}
