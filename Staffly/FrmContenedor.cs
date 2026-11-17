
using Controlador;
using Staffly.Componentes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>
    /// Formulario principal de Staffly.
    ///
    /// Responsabilidades:
    /// - Mostrar los módulos del sistema.
    /// - Controlar la navegación.
    /// - Aplicar permisos.
    /// - Gestionar el encabezado.
    /// - Consultar notificaciones.
    /// - Gestionar el cierre de sesión.
    /// </summary>
    public partial class FrmContenedor : Form
    {
        // ==========================================
        // FORMULARIOS HIJOS
        // ==========================================

        private Form formActual = null;

        private FrmDashboard frmDashboard = null;
        private FrmColaboradores frmColaboradores = null;
        private FrmUsuarios frmUsuarios = null;
        private FrmHistorial frmHistorial = null;
        private FrmCatalogos frmCatalogos = null;
        private FrmPerfil frmMiPerfil = null;

        // ==========================================
        // TEMPORIZADORES
        // ==========================================

        private System.Windows.Forms.Timer timerTransicion;
        private System.Windows.Forms.Timer timerNotificaciones;

        // ==========================================
        // ESTADOS DEL CONTENEDOR
        // ==========================================

        // Indica que el usuario está cerrando sesión.
        private bool _cerrandoSesion = false;

        // Impide ejecutar dos consultas simultáneas.
        private bool _consultandoNotificaciones = false;

        // Impide nuevas consultas durante el cierre.
        private bool _detenerNotificaciones = false;

        // Impide abrir varias ventanas de avisos.
        private bool _abriendoNotificaciones = false;


        // Evita ejecutar navegación al restaurar
        // una selección anterior del encabezado.
        private bool _revirtiendoSeleccion = false;

        // Evita navegar durante la inicialización.
        private bool _inicializando = true;

        // Sección seleccionada actualmente.
        private string _ultimaSeccion = "Inicio";

        // Permisos del usuario autenticado.
        private HashSet<string> _permisos =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

        // ==========================================
        // CONFIGURACIÓN DE ANIMACIONES
        // ==========================================

        private const int PosicionInicialY = 40;

        private const double FactorSuavizado = 0.25;

        private const int IntervaloTransicion = 10;

        private const int IntervaloNotificaciones = 30000;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmContenedor()
        {
            InitializeComponent();

            // Configurar apariencia del contenedor.
            ConfigurarVentana();

            // Configurar encabezado y temporizadores.
            ConfigurarHeader();

            ConfigurarTemporizador();

            ConfigurarTemporizadorNotificaciones();

            // Solo Administrador visualiza la campana.
            customHeaderBar1.ShowBellButton = ControllerLogin.IdRol == 1;

            // Registrar eventos de navegación.
            ConfigurarEventos();

            // Cargar los permisos del usuario.
            CargarPermisos();

            // Mostrar únicamente los módulos permitidos.
            AplicarPermisosAlHeader();

            // El colaborador no puede abrir el dashboard de gestión.
            if (ControllerLogin.IdRol == 3)
            {
                _inicializando = false;
                Shown += (s, e) => AbrirMiPerfil();
                ActualizarHeader();
                return;
            }

            // Crear el Dashboard inicial.
            frmDashboard = new FrmDashboard();

            PrepararFormulario(frmDashboard);

            // Mostrar el Dashboard sin animación inicial.
            formActual = frmDashboard;

            frmDashboard.Location = Point.Empty;

            frmDashboard.Size = panelContenido.ClientSize;

            frmDashboard.Show();

            frmDashboard.BringToFront();

            // Seleccionar Inicio sin disparar navegación.
            _revirtiendoSeleccion = true;

            try
            {
                customHeaderBar1.SelectedIndex = 0;
            }
            finally
            {
                _revirtiendoSeleccion = false;
            }

            _ultimaSeccion = "Inicio";

            _inicializando = false;

            ActualizarHeader();
        }

        // ==========================================
        // CONFIGURACIÓN DE VENTANA
        // ==========================================

        private void ConfigurarVentana()
        {
            // Eliminar bordes predeterminados.
            FormBorderStyle = FormBorderStyle.None;

            // Obtener la pantalla donde se muestra
            // actualmente el formulario.
            Rectangle areaTrabajo =
                Screen.FromControl(this).WorkingArea;

            // Ajustar el formulario al área disponible.
            StartPosition = FormStartPosition.Manual;

            WindowState = FormWindowState.Normal;

            Bounds = areaTrabajo;

            // Configurar el encabezado.
            customHeaderBar1.Dock = DockStyle.Top;

            // Configurar el área de contenido.
            panelContenido.Dock = DockStyle.Fill;

            // Eliminar espacios innecesarios.
            Padding = Padding.Empty;

            Margin = Padding.Empty;

            panelContenido.Padding = Padding.Empty;

            panelContenido.Margin = Padding.Empty;
        }

        // ==========================================
        // REGISTRAR EVENTOS
        // ==========================================

        private void ConfigurarEventos()
        {
            // Navegación del encabezado.
            customHeaderBar1.SelectedIndexChanged +=
                CustomHeaderBar1_SelectedIndexChanged;

            // Menú de usuario.
            customHeaderBar1.UserMenuItemClick +=
                CustomHeaderBar1_UserMenuItemClick;

            // Campana de notificaciones.
            customHeaderBar1.BellClick +=
                CustomHeaderBar1_BellClick;

            customHeaderBar1.SettingsClick += (s, e) => AbrirCatalogos();

            // Redimensionamiento del contenido.
            panelContenido.Resize +=
                PanelContenido_Resize;

            // Primera visualización del contenedor.
            Shown += FrmContenedor_Shown;
        }

        // ==========================================
        // CARGAR PERMISOS
        // ==========================================

        private void CargarPermisos()
        {
            try
            {
                // Obtener los permisos del usuario actual.
                HashSet<string> permisos =
                    ControllerPermisos.ObtenerMisPermisos();

                // Si el controlador no devuelve permisos,
                // utilizar una colección vacía.
                _permisos = permisos ??
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                // Denegar acceso a módulos protegidos.
                _permisos =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                MessageBox.Show(
                    "No se pudieron cargar los permisos.\n\n" +
                    "Los módulos protegidos permanecerán " +
                    "deshabilitados.\n\n" +
                    ex.Message,
                    "Staffly - Permisos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // ==========================================
        // COMPROBAR PERMISO LOCAL
        // ==========================================

        private bool TienePermiso(string permiso)
        {
            return _permisos.Contains(permiso);
        }

        // ==========================================
        // APLICAR PERMISOS AL HEADER
        // ==========================================

        private void AplicarPermisosAlHeader()
        {
            List<string> opciones = new List<string>();

            // Inicio está disponible para usuarios
            // que hayan iniciado sesión.
            if (ControllerLogin.IdRol != 3) opciones.Add("Inicio");

            if (TienePermiso("Ver colaboradores"))
            {
                opciones.Add("Colaboradores");
            }

            if (TienePermiso("Gestionar usuarios"))
            {
                opciones.Add("Usuarios");
            }

            if (TienePermiso(
                "Ver historial de actividades"))
            {
                opciones.Add("Historial");
            }

            // Actualizar las opciones visibles.
            customHeaderBar1.Items = opciones.ToArray();

            // Catálogos disponibles únicamente para administradores.
            customHeaderBar1.ShowSettingsButton = ControllerLogin.IdRol != 3 && TienePermiso("Ver configuración");
        }

        private void CerrarCatalogosAnterior()
        {
            if (frmCatalogos == null)
                return;

            // Detener la animación antes de retirar un formulario activo.
            if (timerTransicion != null)
                timerTransicion.Stop();

            if (ReferenceEquals(formActual, frmCatalogos))
                formActual = null;

            if (!frmCatalogos.IsDisposed)
            {
                if (panelContenido.Controls.Contains(frmCatalogos))
                    panelContenido.Controls.Remove(frmCatalogos);

                frmCatalogos.Close();
                if (!frmCatalogos.IsDisposed)
                    frmCatalogos.Dispose();
            }

            frmCatalogos = null;
        }

        private void AbrirCatalogos()
        {
            if (_cerrandoSesion || ControllerLogin.IdRol == 3)
                return;

            try
            {
                if (!ControllerPermisos.TengoPermiso("Ver configuración"))
                {
                    MessageBox.Show(this, "No tiene permiso para acceder a Configuración.");
                    return;
                }

                // Cada pulsación abre una instancia nueva; no acumular formularios.
                CerrarCatalogosAnterior();
                CerrarPerfilAnterior();
                frmCatalogos = new FrmCatalogos();
                PrepararFormulario(frmCatalogos);
                MostrarFormulario(frmCatalogos);

                // Configuración no pertenece a las pestañas del menú central.
                // Quitar la selección para permitir regresar incluso a la
                // pestaña que estaba activa antes de abrir Catálogos.
                _revirtiendoSeleccion = true;
                try
                {
                    customHeaderBar1.SelectedIndex = -1;
                    customHeaderBar1.SettingsSelected = true;
                }
                finally
                {
                    _revirtiendoSeleccion = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Catálogos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CerrarPerfilAnterior()
        {
            // Conservar la referencia: FormClosed puede poner frmMiPerfil en null.
            FrmPerfil perfil = frmMiPerfil;
            if (perfil == null) return;

            timerTransicion?.Stop();
            if (ReferenceEquals(formActual, perfil)) formActual = null;
            frmMiPerfil = null;

            try
            {
                if (perfil.IsDisposed) return;

                if (panelContenido != null && !panelContenido.IsDisposed &&
                    panelContenido.Controls.Contains(perfil))
                    panelContenido.Controls.Remove(perfil);

                perfil.Close();
                if (!perfil.IsDisposed)
                    perfil.Dispose();
            }
            finally
            {
                if (ReferenceEquals(formActual, perfil))
                    formActual = null;
            }
        }

        private void AbrirMiPerfil()
        {
            if (_cerrandoSesion || ControllerLogin.IdUsuario <= 0) return;
            try
            {
                // Construir primero: si el Designer falla, no se pierde la vista actual.
                FrmPerfil nuevoPerfil = new FrmPerfil();
                CerrarCatalogosAnterior();
                CerrarPerfilAnterior();
                frmMiPerfil = nuevoPerfil;
                frmMiPerfil.FormClosed += (s, e) =>
                {
                    if (ReferenceEquals(frmMiPerfil, s))
                        frmMiPerfil = null;
                };
                PrepararFormulario(frmMiPerfil);
                MostrarFormulario(frmMiPerfil);
                _revirtiendoSeleccion = true;
                try
                {
                    customHeaderBar1.SelectedIndex = -1;
                    customHeaderBar1.SettingsSelected = false;
                }
                finally { _revirtiendoSeleccion = false; }
                _ultimaSeccion = "Mi perfil";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Staffly - Mi perfil",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ==========================================
        // VERIFICAR ACCESO AL MÓDULO
        // ==========================================

        private bool AutorizarModulo(string permiso)
        {
            try
            {
                // Verificar nuevamente desde el controlador.
                if (ControllerPermisos.TengoPermiso(permiso))
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No fue posible verificar el permiso.\n\n" +
                    ex.Message,
                    "Staffly - Permisos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }

            MessageBox.Show(
                "No tiene autorización para acceder " +
                "a este módulo.\n\n" +
                "Permiso requerido: " + permiso,
                "Acceso denegado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return false;
        }

        // ==========================================
        // RESTAURAR SELECCIÓN
        // ==========================================

        private void RevertirSeleccion()
        {
            int indiceAnterior = Array.IndexOf(
                customHeaderBar1.Items,
                _ultimaSeccion
            );

            if (indiceAnterior < 0)
            {
                indiceAnterior = 0;
            }

            // Evitar que el cambio programático
            // vuelva a ejecutar la navegación.
            _revirtiendoSeleccion = true;

            try
            {
                customHeaderBar1.SelectedIndex =
                    indiceAnterior;
            }
            finally
            {
                _revirtiendoSeleccion = false;
            }
        }

        // ==========================================
        // CONFIGURAR HEADER
        // ==========================================

        private void ConfigurarHeader()
        {
            // Mostrar nombre del usuario autenticado.
            customHeaderBar1.UserName =
                ControllerLogin.NombreUsuario ?? "Usuario";

            // Obtener nombre del rol.
            customHeaderBar1.UserRole =
                ControllerLogin.IdRol == 1
                    ? "Administrador"
                    : ControllerLogin.IdRol == 3 ? "Colaborador" : "Operador";

            // Opciones del menú del usuario.
            customHeaderBar1.UserMenuItems =
                new string[]
                {
                    "Mi perfil",
                    "Cerrar sesión"
                };
        }

        // ==========================================
        // ACTUALIZAR HEADER
        // ==========================================

        private void ActualizarHeader()
        {
            ConfigurarHeader();
        }

        // ==========================================
        // TEMPORIZADOR DE TRANSICIÓN
        // ==========================================

        private void ConfigurarTemporizador()
        {
            timerTransicion =
                new System.Windows.Forms.Timer();

            timerTransicion.Interval =
                IntervaloTransicion;

            timerTransicion.Tick +=
                EjecutarTransicionSuave;
        }

        // ==========================================
        // PREPARAR FORMULARIO HIJO
        // ==========================================

        private void PrepararFormulario(Form formHijo)
        {
            if (formHijo == null || formHijo.IsDisposed)
            {
                return;
            }

            // Convertir el formulario en un control hijo.
            formHijo.TopLevel = false;

            // Eliminar bordes del formulario.
            formHijo.FormBorderStyle =
                FormBorderStyle.None;

            // El tamaño se administra manualmente
            // para permitir la animación.
            formHijo.Dock = DockStyle.None;

            // Ajustar al área disponible.
            formHijo.Size = panelContenido.ClientSize;

            formHijo.Location = Point.Empty;

            // Mantenerlo oculto inicialmente.
            formHijo.Visible = false;

            // Activar doble búfer para reducir
            // parpadeos durante las transiciones.
            try
            {
                PropertyInfo propiedad =
                    typeof(Control).GetProperty(
                        "DoubleBuffered",
                        BindingFlags.NonPublic |
                        BindingFlags.Instance
                    );

                if (propiedad != null)
                {
                    propiedad.SetValue(
                        formHijo,
                        true,
                        null
                    );
                }
            }
            catch (Exception ex)
            {
                // Si no se puede activar el doble búfer,
                // el formulario puede funcionar igualmente.
                Debug.WriteLine(
                    "No se pudo activar DoubleBuffered: " +
                    ex.Message
                );
            }

            // Agregar el formulario al contenedor.
            panelContenido.Controls.Add(formHijo);
        }

        // ==========================================
        // MOSTRAR FORMULARIO HIJO
        // ==========================================

        private void MostrarFormulario(Form formHijo)
        {
            if (formHijo == null ||
                formHijo.IsDisposed ||
                _cerrandoSesion)
            {
                return;
            }

            // Si el módulo ya está visible,
            // no repetir la animación.
            if (formActual == formHijo &&
                formHijo.Visible)
            {
                return;
            }

            // Detener cualquier animación anterior.
            timerTransicion.Stop();

            // Ocultar los demás formularios.
            foreach (Control control
                in panelContenido.Controls)
            {
                Form frm = control as Form;

                if (frm != null && frm != formHijo)
                {
                    frm.Hide();
                }
            }

            // Actualizar el formulario actual.
            formActual = formHijo;

            // Ajustar el tamaño.
            formActual.Size =
                panelContenido.ClientSize;

            // Iniciar ligeramente desplazado
            // hacia abajo.
            formActual.Location =
                new Point(0, PosicionInicialY);

            // Mostrar el formulario seleccionado.
            formActual.Show();

            formActual.BringToFront();

            // Ejecutar la animación.
            timerTransicion.Start();
        }

        // ==========================================
        // ANIMACIÓN SUAVE
        // ==========================================

        private void EjecutarTransicionSuave(
            object sender,
            EventArgs e)
        {
            if (formActual == null ||
                formActual.IsDisposed ||
                _cerrandoSesion)
            {
                timerTransicion.Stop();
                return;
            }

            // Calcular la distancia hasta Y = 0.
            int distancia = formActual.Top;

            if (distancia <= 0)
            {
                // Finalizar la animación.
                formActual.Top = 0;

                timerTransicion.Stop();

                return;
            }

            // Calcular el desplazamiento.
            int desplazamiento =
                (int)Math.Ceiling(
                    distancia * FactorSuavizado
                );

            // Evitar desplazamientos de cero.
            desplazamiento = Math.Max(
                1,
                desplazamiento
            );

            // Actualizar la posición.
            formActual.Top = Math.Max(
                0,
                distancia - desplazamiento
            );
        }

        // ==========================================
        // REDIMENSIONAR CONTENIDO
        // ==========================================

        private void PanelContenido_Resize(
            object sender,
            EventArgs e)
        {
            if (formActual == null ||
                formActual.IsDisposed)
            {
                return;
            }

            // Ajustar el tamaño del formulario activo.
            formActual.Size =
                panelContenido.ClientSize;

            // Si no existe animación activa,
            // mantener el formulario en el origen.
            if (timerTransicion == null ||
                !timerTransicion.Enabled)
            {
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
            // Ignorar eventos durante inicialización,
            // restauración de selección o cierre.
            if (_inicializando ||
                _revirtiendoSeleccion ||
                _cerrandoSesion)
            {
                return;
            }

            int indice =
                customHeaderBar1.SelectedIndex;

            string[] opciones =
                customHeaderBar1.Items;

            // Validar el índice seleccionado.
            if (opciones == null ||
                indice < 0 ||
                indice >= opciones.Length)
            {
                return;
            }

            string seccion = opciones[indice];

            // Evitar volver a cargar la misma sección.
            if (seccion == _ultimaSeccion &&
                formActual != null &&
                formActual.Visible &&
                !(formActual is FrmCatalogos) &&
                !(formActual is FrmPerfil) &&
                !customHeaderBar1.SettingsSelected)
            {
                return;
            }

            try
            {
                Form siguiente = null;

                switch (seccion)
                {
                    // ==============================
                    // DASHBOARD
                    // ==============================

                    case "Inicio":
                        if (ControllerLogin.IdRol == 3) { AbrirMiPerfil(); return; }

                        if (frmDashboard == null ||
                            frmDashboard.IsDisposed)
                        {
                            frmDashboard =
                                new FrmDashboard();

                            PrepararFormulario(
                                frmDashboard
                            );
                        }

                        siguiente = frmDashboard;
                        break;

                    // ==============================
                    // COLABORADORES
                    // ==============================

                    case "Colaboradores":

                        if (!AutorizarModulo(
                            "Ver colaboradores"))
                        {
                            RevertirSeleccion();
                            return;
                        }

                        if (frmColaboradores == null ||
                            frmColaboradores.IsDisposed)
                        {
                            frmColaboradores =
                                new FrmColaboradores();

                            PrepararFormulario(
                                frmColaboradores
                            );
                        }

                        siguiente = frmColaboradores;
                        break;

                    // ==============================
                    // USUARIOS
                    // ==============================

                    case "Usuarios":

                        if (!AutorizarModulo(
                            "Gestionar usuarios"))
                        {
                            RevertirSeleccion();
                            return;
                        }

                        if (frmUsuarios == null ||
                            frmUsuarios.IsDisposed)
                        {
                            frmUsuarios =
                                new FrmUsuarios();

                            PrepararFormulario(
                                frmUsuarios
                            );
                        }

                        siguiente = frmUsuarios;
                        break;

                    // ==============================
                    // HISTORIAL
                    // ==============================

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
                            frmHistorial =
                                new FrmHistorial();

                            PrepararFormulario(
                                frmHistorial
                            );
                        }

                        siguiente = frmHistorial;
                        break;

                    default:

                        RevertirSeleccion();
                        return;
                }

                // Al salir de Configuración, cerrar y liberar Catálogos.
                // Los demás módulos siguen conservando sus instancias.
                if (frmCatalogos != null &&
                    !ReferenceEquals(siguiente, frmCatalogos))
                {
                    CerrarCatalogosAnterior();
                }

                if (frmMiPerfil != null && !ReferenceEquals(siguiente, frmMiPerfil))
                    CerrarPerfilAnterior();

                // La selección del menú es la fuente de verdad para la navegación.
                // Evita que Configuración quede marcada al entrar a otro módulo.
                if (customHeaderBar1.SettingsSelected)
                    customHeaderBar1.SettingsSelected = false;

                // Mostrar el módulo seleccionado.
                MostrarFormulario(siguiente);

                // Refrescar los datos al regresar a Inicio.
                if (seccion == "Inicio" && frmDashboard != null && !frmDashboard.IsDisposed)
                {
                    frmDashboard.CargarDashboard();
                }

                // Actualizar la última sección
                // únicamente después de navegar.
                _ultimaSeccion = seccion;
            }
            catch (Exception ex)
            {
                // Restaurar la selección anterior
                // si ocurre un error al abrir el módulo.
                RevertirSeleccion();

                MessageBox.Show(
                    "No fue posible abrir el módulo.\n\n" +
                    ex.Message,
                    "Staffly - Navegación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // CONFIGURAR NOTIFICACIONES
        // ==========================================

        private void ConfigurarTemporizadorNotificaciones()
        {
            timerNotificaciones =
                new System.Windows.Forms.Timer();

            // Consultar cada treinta segundos para reducir carga en reposo.
            timerNotificaciones.Interval =
                IntervaloNotificaciones;

            timerNotificaciones.Tick +=
                TimerNotificaciones_Tick;

            // Ocultar inicialmente el indicador.
            customHeaderBar1.ShowBellBadge = false;
        }

        // ==========================================
        // PRIMERA VISUALIZACIÓN
        // ==========================================

        private async void FrmContenedor_Shown(
            object sender,
            EventArgs e)
        {
            if (ControllerLogin.IdRol != 1) return;

            // Consultar las notificaciones iniciales.
            await ActualizarIndicadorNotificacionesAsync();

            // Iniciar consultas periódicas si
            // el formulario continúa activo.
            if (!_detenerNotificaciones &&
                !IsDisposed &&
                !Disposing)
            {
                timerNotificaciones.Start();
            }
        }

        // ==========================================
        // EVENTO DEL TEMPORIZADOR
        // ==========================================

        private async void TimerNotificaciones_Tick(
            object sender,
            EventArgs e)
        {
            await ActualizarIndicadorNotificacionesAsync();
        }

        // ==========================================
        // CONSULTAR NOTIFICACIONES
        // ==========================================

        private async Task ActualizarIndicadorNotificacionesAsync()
        {
            // Evitar consultas innecesarias o simultáneas.
            if (ControllerLogin.IdRol != 1) return;
            if (_detenerNotificaciones ||
                _consultandoNotificaciones ||
                IsDisposed ||
                Disposing)
            {
                return;
            }

            // Capturar el usuario actual.
            int idUsuario = ControllerLogin.IdUsuario;

            if (idUsuario <= 0)
            {
                customHeaderBar1.ShowBellBadge = false;
                return;
            }

            _consultandoNotificaciones = true;

            try
            {
                // Consultar la cantidad de avisos sin leer.
                int pendientes =
                    await ControllerNotificaciones
                        .ContarSinLeerAsync(idUsuario);

                // Comprobar que el formulario y
                // la sesión sigan siendo válidos.
                if (_detenerNotificaciones ||
                    IsDisposed ||
                    Disposing ||
                    idUsuario != ControllerLogin.IdUsuario)
                {
                    return;
                }

                // Solo actualizar el indicador de notificaciones pendientes.
                // No mostrar ventanas emergentes al guardar o actualizar datos.

                // Mostrar indicador si existen avisos.
                bool mostrar = pendientes > 0;

                if (customHeaderBar1.ShowBellBadge != mostrar)
                {
                    customHeaderBar1.ShowBellBadge =
                        mostrar;
                }
            }
            catch (Exception ex)
            {
                // No interrumpir la navegación
                // por un error de notificaciones.
                Debug.WriteLine(
                    "Error al consultar notificaciones: " +
                    ex.Message
                );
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
            if (ControllerLogin.IdRol != 1 ||
                _abriendoNotificaciones ||
                _cerrandoSesion ||
                _detenerNotificaciones)
            {
                return;
            }

            _abriendoNotificaciones = true;

            // Pausar consultas mientras
            // la ventana de avisos esté abierta.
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
                    "No se pudo abrir el módulo " +
                    "de notificaciones.\n\n" +
                    ex.Message,
                    "Staffly - Notificaciones",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _abriendoNotificaciones = false;

                if (!_detenerNotificaciones &&
                    !IsDisposed &&
                    !Disposing)
                {
                    // Actualizar el indicador después
                    // de cerrar las notificaciones.
                    await ActualizarIndicadorNotificacionesAsync();

                    if (!_detenerNotificaciones &&
                        !IsDisposed &&
                        !Disposing)
                    {
                        timerNotificaciones.Start();
                    }
                }
            }
        }

        // ==========================================
        // MENÚ DE USUARIO
        // ==========================================

        private void CustomHeaderBar1_UserMenuItemClick(
            object sender,
            HeaderMenuItemEventArgs e)
        {
            if (_cerrandoSesion)
            {
                return;
            }

            switch (e.Text)
            {
                case "Cerrar sesión":

                    CerrarSesion();
                    break;

                case "Mi perfil":
                    AbrirMiPerfil();
                    break;
            }
        }

        // ==========================================
        // CERRAR SESIÓN
        // ==========================================



        private void CerrarSesion()
        {
            // Evitar ejecutar el cierre varias veces.
            if (_cerrandoSesion)
            {
                return;
            }

            // Solicitar confirmación.
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Staffly - Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            // Detener nuevas consultas de notificaciones.
            _detenerNotificaciones = true;

            timerNotificaciones.Stop();

            // Detener animaciones.
            timerTransicion.Stop();

            // Limpiar la sesión activa en memoria.
            ControllerLogin.CerrarSesion();

            // Limpiar estados de recuperación.
            ControllerReestablecerCredenciales.LimpiarEstado();

            ControllerRecuperarContrasena.ReiniciarFlujo();

            // No guardar ni restaurar sesiones locales.
            // No se utiliza SesionLocal.

            // Indicar que este cierre es por logout.
            _cerrandoSesion = true;

            // Cerrar el contenedor.
            // FrmLogin detectará FormClosed y volverá a mostrarse.
            Close();
        }




        // ==========================================
        // CIERRE DEL FORMULARIO
        // ==========================================

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            // Solicitar confirmación únicamente
            // cuando el usuario cierra la aplicación.
            if (!_cerrandoSesion &&
                e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Desea salir de Staffly?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }

            base.OnFormClosing(e);

            // Si se canceló el cierre,
            // conservar los temporizadores activos.
            if (e.Cancel)
            {
                return;
            }

            // Impedir nuevas consultas.
            _detenerNotificaciones = true;

            // Detener animaciones y notificaciones.
            if (timerNotificaciones != null)
            {
                timerNotificaciones.Stop();
            }

            if (timerTransicion != null)
            {
                timerTransicion.Stop();
            }
        }

        // ==========================================
        // LIBERAR RECURSOS
        // ==========================================

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            // Liberar los temporizadores.
            if (timerNotificaciones != null)
            {
                timerNotificaciones.Dispose();
                timerNotificaciones = null;
            }

            if (timerTransicion != null)
            {
                timerTransicion.Dispose();
                timerTransicion = null;
            }

            // Liberar los formularios hijos.
            // El contenedor es propietario de ellos.
            if (panelContenido != null &&
                !panelContenido.IsDisposed)
            {
                while (panelContenido.Controls.Count > 0)
                {
                    Control control =
                        panelContenido.Controls[0];

                    panelContenido.Controls.Remove(control);

                    control.Dispose();
                }
            }

            formActual = null;

            frmDashboard = null;
            frmColaboradores = null;
            frmUsuarios = null;
            frmHistorial = null;
            frmCatalogos = null;
            frmMiPerfil = null;

            base.OnFormClosed(e);

            // Si el usuario cerró Staffly,
            // terminar la aplicación.
            //
            // Si cerró sesión, el formulario Login
            // ya se encuentra visible.
            if (!_cerrandoSesion)
            {
                Application.Exit();
            }
        }
    }
}
