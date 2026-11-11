
using Controlador;
using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmNotificaciones : Form
    {
        private string filtroActual = "Todas";
        private int limite = 30;
        private readonly int idUsuario;

        private bool cargando;
        private bool cargandoPreferencias;
        private bool _cerrando;
        private bool _consultando;
        private bool _operacionEnCurso;
        private bool _actualizacionPendiente;

        private int _versionSolicitud;
        private int ultimoIdVisto;
        private int ultimoTotalSinLeer = -1;

        private string ultimaFirmaNotificaciones = "";

        private System.Windows.Forms.Timer timerActualizacion;

        public FrmNotificaciones()
        {
            InitializeComponent();

            idUsuario = ControllerLogin.IdUsuario;

            btnTodas.Click +=
                (s, e) => CambiarFiltro("Todas");

            btnSinLeer.Click +=
                (s, e) => CambiarFiltro("Sin leer");

            btnColaboradores.Click +=
                (s, e) => CambiarFiltro("Colaboradores");

            btnUsuarios.Click +=
                (s, e) => CambiarFiltro("Usuarios");

            btnSistema.Click +=
                (s, e) => CambiarFiltro("Sistema");

            btnMarcarTodas.Click += BtnMarcarTodas_Click;

            btnVerAnteriores.Click += async (s, e) =>
            {
                limite += 30;
                await CargarNotificacionesAsync(true);
            };

            btnConfigurar.Click +=
                (s, e) => MostrarPreferencias();

            chkEmergentes.CheckedChanged += GuardarPreferencias;
            chkSonido.CheckedChanged += GuardarPreferencias;
            chkSolicitudes.CheckedChanged += GuardarPreferencias;

            flpNotificaciones.Resize +=
                (s, e) => AjustarAnchoTarjetas();

            ConfigurarActualizacionAutomatica();

            Shown += FrmNotificaciones_Shown;
            FormClosing += FrmNotificaciones_FormClosing;
            FormClosed += FrmNotificaciones_FormClosed;
        }

        // ==========================================
        // TEMPORIZADOR
        // ==========================================

        private void ConfigurarActualizacionAutomatica()
        {
            timerActualizacion = new System.Windows.Forms.Timer
            {
                Interval = 5000
            };

            timerActualizacion.Tick += TimerActualizacion_Tick;
        }

        private async void FrmNotificaciones_Shown(
            object sender,
            EventArgs e)
        {
            await CargarPreferenciasAsync();
            await CargarNotificacionesAsync(true);

            if (!_cerrando && !IsDisposed)
                timerActualizacion.Start();
        }

        private async void TimerActualizacion_Tick(
            object sender,
            EventArgs e)
        {
            await ComprobarActualizacionesAsync();
        }

        private void FrmNotificaciones_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (e.Cancel)
                return;

            _cerrando = true;
            _versionSolicitud++;
            timerActualizacion.Stop();
        }

        private void FrmNotificaciones_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            timerActualizacion.Tick -= TimerActualizacion_Tick;
            timerActualizacion.Dispose();
        }

        // ==========================================
        // FILTROS
        // ==========================================

        private async void CambiarFiltro(string filtro)
        {
            if (_cerrando || _operacionEnCurso)
                return;

            filtroActual = filtro;
            limite = 30;

            Button[] botones =
            {
                btnTodas,
                btnSinLeer,
                btnColaboradores,
                btnUsuarios,
                btnSistema
            };

            foreach (Button boton in botones)
            {
                bool seleccionado =
                    boton.Text.Equals(
                        filtro,
                        StringComparison.OrdinalIgnoreCase);

                boton.BackColor = seleccionado
                    ? Color.FromArgb(38, 38, 38)
                    : Color.White;

                boton.ForeColor = seleccionado
                    ? Color.White
                    : Color.FromArgb(95, 95, 95);
            }

            await CargarNotificacionesAsync(true);
        }

        // ==========================================
        // CARGAR NOTIFICACIONES
        // ==========================================

        private async Task CargarNotificacionesAsync(
            bool forzar = false)
        {
            if (_cerrando || IsDisposed || idUsuario <= 0)
                return;

            _versionSolicitud++;
            int version = _versionSolicitud;

            if (_consultando)
            {
                _actualizacionPendiente = true;
                return;
            }

            _consultando = true;
            cargando = true;

            string filtro = filtroActual;
            int cantidad = limite + 1;

            try
            {
                DataTable datos =
                    await ControllerNotificaciones.ListarAsync(
                        idUsuario,
                        filtro,
                        cantidad);

                if (_cerrando || IsDisposed)
                    return;

                if (version != _versionSolicitud ||
                    filtro != filtroActual ||
                    cantidad != limite + 1)
                {
                    _actualizacionPendiente = true;
                    return;
                }

                string firma =
                    GenerarFirmaNotificaciones(datos);

                if (forzar ||
                    firma != ultimaFirmaNotificaciones)
                {
                    ultimaFirmaNotificaciones = firma;
                    MostrarTarjetas(datos);
                }

                await ActualizarResumenAsync();
            }
            catch (Exception ex)
            {
                if (!_cerrando && !IsDisposed)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Error cargando notificaciones: " +
                        ex.Message);
                }
            }
            finally
            {
                cargando = false;
                _consultando = false;

                if (_actualizacionPendiente &&
                    !_cerrando &&
                    !IsDisposed &&
                    !_operacionEnCurso)
                {
                    _actualizacionPendiente = false;
                    await CargarNotificacionesAsync(true);
                }
            }
        }

        private void MostrarTarjetas(DataTable datos)
        {
            if (_cerrando || IsDisposed)
                return;

            flpNotificaciones.SuspendLayout();

            try
            {
                flpNotificaciones.Controls.Clear();

                int mostrar =
                    Math.Min(datos.Rows.Count, limite);

                for (int i = 0; i < mostrar; i++)
                {
                    flpNotificaciones.Controls.Add(
                        CrearTarjeta(datos.Rows[i]));
                }

                if (mostrar == 0)
                {
                    Label vacio = new Label
                    {
                        Text = "No hay notificaciones para mostrar.",
                        ForeColor = Color.Gray,
                        AutoSize = true,
                        Padding = new Padding(12)
                    };

                    flpNotificaciones.Controls.Add(vacio);
                }

                btnVerAnteriores.Visible =
                    datos.Rows.Count > limite;
            }
            finally
            {
                flpNotificaciones.ResumeLayout();
            }

            AjustarAnchoTarjetas();
        }

        private static string GenerarFirmaNotificaciones(
            DataTable datos)
        {
            StringBuilder firma = new StringBuilder();

            foreach (DataRow fila in datos.Rows)
            {
                foreach (DataColumn columna in datos.Columns)
                {
                    string valor = fila.IsNull(columna)
                        ? "<NULL>"
                        : Convert.ToString(fila[columna]) ?? "";

                    firma.Append(valor.Length);
                    firma.Append(':');
                    firma.Append(valor);
                    firma.Append('|');
                }

                firma.Append(';');
            }

            return firma.ToString();
        }

        // ==========================================
        // TARJETAS
        // ==========================================

        private Control CrearTarjeta(DataRow fila)
        {
            int id =
                Convert.ToInt32(fila["id_notificacion"]);

            bool leida =
                Convert.ToInt32(fila["leida"]) != 0;

            string titulo =
                Convert.ToString(fila["titulo"]) ?? "";

            string mensaje =
                Convert.ToString(fila["mensaje"]) ?? "";

            string categoria =
                Convert.ToString(fila["categoria"]) ?? "";

            DateTime fecha =
                Convert.ToDateTime(fila["fecha_hora"]);

            Panel tarjeta = new Panel
            {
                Width = Math.Max(
                    300,
                    flpNotificaciones.ClientSize.Width - 28),

                Height = 120,
                Margin = new Padding(0, 0, 0, 9),
                Padding = new Padding(12),

                BackColor = leida
                    ? Color.White
                    : Color.FromArgb(255, 250, 232),

                Cursor = Cursors.Hand,
                Tag = id
            };

            Label tituloLabel = new Label
            {
                Text =
                    (leida ? "" : "●  ") +
                    IconoCategoria(categoria) +
                    "  " + titulo,

                Font = new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold),

                ForeColor = Color.FromArgb(42, 42, 42),
                Location = new Point(12, 10),

                Size = new Size(
                    Math.Max(200, tarjeta.Width - 25),
                    23),

                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Label mensajeLabel = new Label
            {
                Text = mensaje,
                ForeColor = Color.FromArgb(95, 95, 95),
                Location = new Point(12, 37),

                Size = new Size(
                    Math.Max(200, tarjeta.Width - 25),
                    40),

                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Label fechaLabel = new Label
            {
                Text =
                    categoria + "  ·  " +
                    fecha.ToString("dd/MM/yyyy HH:mm"),

                ForeColor = Color.FromArgb(135, 135, 135),
                Font = new Font("Segoe UI", 8F),
                Location = new Point(12, 90),

                Size = new Size(
                    Math.Max(200, tarjeta.Width - 25),
                    18),

                Cursor = Cursors.Hand
            };

            tarjeta.Controls.Add(tituloLabel);
            tarjeta.Controls.Add(mensajeLabel);
            tarjeta.Controls.Add(fechaLabel);

            EventHandler abrir =
                async (s, e) =>
                    await AbrirNotificacionAsync(fila);

            tarjeta.Click += abrir;
            tituloLabel.Click += abrir;
            mensajeLabel.Click += abrir;
            fechaLabel.Click += abrir;

            return tarjeta;
        }

        // ==========================================
        // ABRIR NOTIFICACIÓN
        // ==========================================

        private async Task AbrirNotificacionAsync(
            DataRow fila)
        {
            if (_operacionEnCurso || _cerrando)
                return;

            _operacionEnCurso = true;
            timerActualizacion.Stop();

            try
            {
                int id =
                    Convert.ToInt32(fila["id_notificacion"]);

                string titulo =
                    Convert.ToString(fila["titulo"]) ??
                    "Notificación";

                string mensaje =
                    Convert.ToString(fila["mensaje"]) ?? "";

                string detalle =
                    fila["detalle_actividad"] == DBNull.Value
                        ? "Esta notificación no tiene una actividad vinculada."
                        : Convert.ToString(
                            fila["detalle_actividad"]) ?? "";

                string responsable =
                    fila["responsable"] == DBNull.Value
                        ? "No disponible"
                        : Convert.ToString(
                            fila["responsable"]) ?? "";

                string idActividad =
                    fila["id_actividad"] == DBNull.Value
                        ? "Sin vincular"
                        : Convert.ToString(
                            fila["id_actividad"]) ?? "";

                StringBuilder contenido = new StringBuilder();

                contenido.AppendLine(mensaje);
                contenido.AppendLine();
                contenido.AppendLine(
                    "Actividad: " + idActividad);

                contenido.AppendLine(
                    "Responsable: " + responsable);

                contenido.AppendLine();
                contenido.AppendLine("Detalle del historial:");
                contenido.AppendLine(detalle);

                DataTable cambios =
                    await ControllerNotificaciones
                        .ObtenerCambiosAsync(idUsuario, id);

                if (_cerrando || IsDisposed)
                    return;

                if (cambios.Rows.Count > 0)
                {
                    contenido.AppendLine();
                    contenido.AppendLine(
                        "CAMBIOS REGISTRADOS:");

                    foreach (DataRow cambio in cambios.Rows)
                    {
                        string campo =
                            Convert.ToString(
                                cambio["campo"]) ?? "";

                        string anterior =
                            cambio["valor_anterior"] == DBNull.Value
                                ? "(vacío)"
                                : Convert.ToString(
                                    cambio["valor_anterior"]) ?? "";

                        string nuevo =
                            cambio["valor_nuevo"] == DBNull.Value
                                ? "(vacío)"
                                : Convert.ToString(
                                    cambio["valor_nuevo"]) ?? "";

                        contenido.AppendLine(
                            "• " + campo + ": " +
                            anterior + " → " + nuevo);
                    }
                }

                await ControllerNotificaciones
                    .MarcarLeidaAsync(idUsuario, id);

                if (_cerrando || IsDisposed)
                    return;

                // Solo las notificaciones vinculadas a un bloqueo abren el formulario.
                bool esBloqueo = titulo.Equals(
                    "Cuenta bloqueada", StringComparison.OrdinalIgnoreCase);
                if (esBloqueo && ControllerLogin.IdRol == 1)
                {
                    DataTable cuenta = ControllerHistorial.ObtenerCuentaBloqueada(idUsuario, id);
                    if (cuenta.Rows.Count > 0)
                    {
                        using (FrmDesbloquearUsuario ventana = new FrmDesbloquearUsuario(idUsuario, id))
                            ventana.ShowDialog(this);
                    }
                    else
                    {
                        MessageBox.Show(this, contenido.ToString(), titulo,
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show(this, contenido.ToString(), titulo,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (!_cerrando && !IsDisposed)
                {
                    MessageBox.Show(
                        this,
                        "No se pudo abrir la notificación:\n" +
                        ex.Message,
                        "Staffly",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                _operacionEnCurso = false;

                if (!_cerrando && !IsDisposed)
                {
                    await CargarNotificacionesAsync(true);

                    if (!_cerrando && !IsDisposed)
                        timerActualizacion.Start();
                }
            }
        }

        // ==========================================
        // MARCAR TODAS COMO LEÍDAS
        // ==========================================

        private async void BtnMarcarTodas_Click(
            object sender,
            EventArgs e)
        {
            if (_operacionEnCurso || _cerrando)
                return;

            _operacionEnCurso = true;
            timerActualizacion.Stop();

            try
            {
                await ControllerNotificaciones
                    .MarcarTodasLeidasAsync(idUsuario);

                if (!_cerrando && !IsDisposed)
                    await CargarNotificacionesAsync(true);
            }
            catch (Exception ex)
            {
                if (!_cerrando && !IsDisposed)
                {
                    MessageBox.Show(
                        this,
                        "No se pudieron marcar como leídas:\n" +
                        ex.Message,
                        "Staffly",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                _operacionEnCurso = false;

                if (!_cerrando && !IsDisposed)
                    timerActualizacion.Start();
            }
        }

        // ==========================================
        // RESUMEN
        // ==========================================

        private async Task ActualizarResumenAsync()
        {
            DataTable resumen =
                await ControllerNotificaciones
                    .ResumenAsync(idUsuario);

            if (_cerrando || IsDisposed)
                return;

            int colaboradores = 0;
            int usuarios = 0;
            int sistema = 0;

            foreach (DataRow fila in resumen.Rows)
            {
                string categoria =
                    Convert.ToString(
                        fila["categoria"]) ?? "";

                int cantidad =
                    Convert.ToInt32(
                        fila["cantidad"]);

                if (categoria.Equals(
                    "Colaboradores",
                    StringComparison.OrdinalIgnoreCase))
                {
                    colaboradores += cantidad;
                }
                else if (categoria.Equals(
                    "Usuarios",
                    StringComparison.OrdinalIgnoreCase))
                {
                    usuarios += cantidad;
                }
                else
                {
                    sistema += cantidad;
                }
            }

            int total = colaboradores + usuarios + sistema;

            lblResumenTotal.Text = total.ToString();

            lblColaboradores.Text =
                "Colaboradores (" + colaboradores + ")";

            lblUsuarios.Text =
                "Usuarios (" + usuarios + ")";

            lblSistema.Text =
                "Sistema / otros (" + sistema + ")";

            prgColaboradores.Value =
                total == 0
                    ? 0
                    : (int)Math.Round(
                        colaboradores * 100.0 / total);

            prgUsuarios.Value =
                total == 0
                    ? 0
                    : (int)Math.Round(
                        usuarios * 100.0 / total);

            prgSistema.Value =
                total == 0
                    ? 0
                    : (int)Math.Round(
                        sistema * 100.0 / total);
        }

        // ==========================================
        // AJUSTAR TARJETAS
        // ==========================================

        private void AjustarAnchoTarjetas()
        {
            int ancho = Math.Max(
                300,
                flpNotificaciones.ClientSize.Width - 28);

            foreach (Control control
                in flpNotificaciones.Controls)
            {
                if (!(control is Panel))
                    continue;

                control.Width = ancho;

                foreach (Control hijo in control.Controls)
                {
                    hijo.Width = Math.Max(
                        200,
                        ancho - 24);
                }
            }
        }

        private static string IconoCategoria(
            string categoria)
        {
            if (categoria.Equals(
                "Colaboradores",
                StringComparison.OrdinalIgnoreCase))
            {
                return "👥";
            }

            if (categoria.Equals(
                "Usuarios",
                StringComparison.OrdinalIgnoreCase))
            {
                return "👤";
            }

            return "🔔";
        }

        // ==========================================
        // COMPROBAR NUEVAS NOTIFICACIONES
        // ==========================================

        private async Task ComprobarActualizacionesAsync()
        {
            if (_cerrando ||
                IsDisposed ||
                !Visible ||
                _consultando ||
                _operacionEnCurso)
            {
                return;
            }

            _consultando = true;

            try
            {
                int version = _versionSolicitud;
                string filtro = filtroActual;
                int cantidad = limite + 1;

                DataTable recientes =
                    await ControllerNotificaciones.ListarAsync(
                        idUsuario, "Todas", 1);

                if (_cerrando || IsDisposed)
                    return;

                int id = recientes.Rows.Count == 0
                    ? 0
                    : Convert.ToInt32(
                        recientes.Rows[0]["id_notificacion"]);

                DataTable datos =
                    await ControllerNotificaciones.ListarAsync(
                        idUsuario, filtro, cantidad);

                if (_cerrando || IsDisposed)
                    return;

                if (version != _versionSolicitud ||
                    filtro != filtroActual ||
                    cantidad != limite + 1)
                {
                    _actualizacionPendiente = true;
                    return;
                }

                string firma =
                    GenerarFirmaNotificaciones(datos);

                bool hayCambios =
                    firma != ultimaFirmaNotificaciones;

                bool esNueva =
                    id > ultimoIdVisto;

                if (ultimoIdVisto == 0)
                {
                    // Primera comprobación: no alertar
                    // por notificaciones antiguas.
                    ultimoIdVisto = id;
                    esNueva = false;
                }
                else
                {
                    ultimoIdVisto =
                        Math.Max(ultimoIdVisto, id);
                }

                if (hayCambios)
                {
                    ultimaFirmaNotificaciones = firma;
                    MostrarTarjetas(datos);
                }

                if (esNueva)
                {
                    if (chkSonido.Checked)
                    {
                        System.Media.SystemSounds
                            .Asterisk.Play();
                    }

                    if (chkEmergentes.Checked)
                    {
                        MessageBox.Show(
                            this,
                            "Tienes una nueva notificación.",
                            "Staffly",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }

                await ActualizarResumenAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Error de actualización automática: " +
                    ex.Message);
            }
            finally
            {
                _consultando = false;

                if (_actualizacionPendiente &&
                    !_cerrando &&
                    !IsDisposed &&
                    !_operacionEnCurso)
                {
                    _actualizacionPendiente = false;
                    await CargarNotificacionesAsync(true);
                }
            }
        }

        // ==========================================
        // PREFERENCIAS
        // ==========================================

        private async Task CargarPreferenciasAsync()
        {
            if (idUsuario <= 0)
                return;

            cargandoPreferencias = true;

            try
            {
                DataTable preferencias =
                    await ControllerNotificaciones
                        .ObtenerPreferenciasAsync(idUsuario);

                if (_cerrando || IsDisposed)
                    return;

                if (preferencias.Rows.Count > 0)
                {
                    DataRow fila = preferencias.Rows[0];

                    chkEmergentes.Checked =
                        Convert.ToBoolean(
                            fila["avisos_emergentes"]);

                    chkSonido.Checked =
                        Convert.ToBoolean(
                            fila["sonido"]);

                    chkSolicitudes.Checked =
                        Convert.ToBoolean(
                            fila["avisos_solicitudes"]);
                }
            }
            catch (Exception ex)
            {
                if (!_cerrando && !IsDisposed)
                {
                    MessageBox.Show(
                        this,
                        "No se pudieron cargar las preferencias.\n" +
                        ex.Message,
                        "Staffly",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                cargandoPreferencias = false;
            }
        }

        private async void GuardarPreferencias(
            object sender,
            EventArgs e)
        {
            if (cargandoPreferencias ||
                _cerrando ||
                idUsuario <= 0)
            {
                return;
            }

            bool emergentes = chkEmergentes.Checked;
            bool sonido = chkSonido.Checked;
            bool solicitudes = chkSolicitudes.Checked;

            try
            {
                await ControllerNotificaciones
                    .GuardarPreferenciasAsync(
                        idUsuario,
                        emergentes,
                        sonido,
                        solicitudes);
            }
            catch (Exception ex)
            {
                if (!_cerrando && !IsDisposed)
                {
                    MessageBox.Show(
                        this,
                        "No se pudieron guardar las preferencias:\n" +
                        ex.Message,
                        "Staffly",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void MostrarPreferencias()
        {
            MessageBox.Show(
                this,
                "Las preferencias se guardan automáticamente.\n\n" +
                "Avisos emergentes: muestra alertas cuando llegan " +
                "nuevas notificaciones mientras esta ventana está abierta.\n\n" +
                "Sonido: reproduce un sonido cuando llegan notificaciones.\n\n" +
                "Solicitudes: guarda la preferencia para utilizarla " +
                "en el módulo de solicitudes.",
                "Preferencias de notificaciones",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
