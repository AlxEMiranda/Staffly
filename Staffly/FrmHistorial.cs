
using Controlador;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmHistorial : Form
    {
        private DataTable _actividades = new DataTable();

        private const int RegistrosPorPagina = 10;
        private int _pagina = 1;
        private bool _cargando = false;
        private bool _filtrosListos = false;
        private bool _cargaInicialTerminada = false;
        private bool _actualizacionPendiente = false;
        private bool _refrescando = false;
        private bool _cerrando = false;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cerrando = true;
            base.OnFormClosing(e);
            if (e.Cancel) _cerrando = false;
        }

        public FrmHistorial()
        {
            InitializeComponent();

            Load += FrmHistorial_Load;
            Activated += FrmHistorial_Activated;
            VisibleChanged += FrmHistorial_VisibleChanged;

            btnBuscar.Click += BtnBuscar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            btnAnterior.Click += BtnAnterior_Click;
            btnSiguiente.Click += BtnSiguiente_Click;

            dgvHistorial.CellContentClick +=
                DgvHistorial_CellContentClick;

            dgvHistorial.CellDoubleClick +=
                DgvHistorial_CellDoubleClick;

            txtBuscar.KeyDown += TxtBuscar_KeyDown;

            dgvHistorial.AutoGenerateColumns = false;
            dgvHistorial.ReadOnly = true;
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.RowHeadersVisible = false;

            colFecha.DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";

            colVerDetalle.Visible = true;
        }

        // ==========================================
        // CARGA INICIAL
        // ==========================================

        private async void FrmHistorial_Load(
            object sender,
            EventArgs e)
        {
            try
            {
                await CargarFiltrosAsync();
                if (!PuedeActualizar()) return;
                await CargarHistorialAsync();
            }
            catch (Exception ex)
            {
                if (PuedeActualizar()) MostrarError(ex);
            }
            finally
            {
                _cargaInicialTerminada = true;
            }
        }

        private async void FrmHistorial_Activated(object sender, EventArgs e)
        {
            await RefrescarAlRegresarAsync();
        }

        private async void FrmHistorial_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
                await RefrescarAlRegresarAsync();
        }

        private bool PuedeActualizar()
        {
            return !_cerrando && !IsDisposed && !Disposing &&
                dgvHistorial != null && !dgvHistorial.IsDisposed &&
                dgvHistorial.Columns.Count > 0 &&
                ControllerLogin.IdUsuario > 0;
        }

        private async Task RefrescarAlRegresarAsync()
        {
            if (!_cargaInicialTerminada || !_filtrosListos || !PuedeActualizar() || !Visible)
                return;

            if (_refrescando || _cargando)
            {
                _actualizacionPendiente = true;
                return;
            }

            _refrescando = true;
            try
            {
                do
                {
                    _actualizacionPendiente = false;
                    await CargarHistorialAsync();
                }
                while (_actualizacionPendiente && PuedeActualizar() && Visible);
            }
            finally
            {
                _refrescando = false;
            }
        }

        private async Task CargarFiltrosAsync()
        {
            DataTable usuarios =
                await ControllerHistorial.ObtenerUsuariosAsync();

            if (!PuedeActualizar()) return;

            DataTable acciones =
                await ControllerHistorial.ObtenerTiposAccionAsync();

            if (!PuedeActualizar()) return;

            cmbUsuario.Items.Clear();
            cmbUsuario.Items.Add(new OpcionUsuario(0, "Todos"));

            foreach (DataRow fila in usuarios.Rows)
            {
                cmbUsuario.Items.Add(new OpcionUsuario(
                    Convert.ToInt32(fila["id_usuario"]),
                    Convert.ToString(fila["nombre_usuario"]) ?? ""));
            }

            cmbUsuario.SelectedIndex = 0;

            cmbAccion.Items.Clear();
            cmbAccion.Items.Add("Todas");

            foreach (DataRow fila in acciones.Rows)
            {
                string nombre =
                    Convert.ToString(fila["tipo_accion"]) ?? "";

                if (!string.IsNullOrWhiteSpace(nombre))
                    cmbAccion.Items.Add(nombre);
            }

            cmbAccion.SelectedIndex = 0;

            cmbFecha.Items.Clear();
            cmbFecha.Items.Add("Todas las fechas");
            cmbFecha.Items.Add("Últimas 24 horas");
            cmbFecha.Items.Add("Últimos 7 días");
            cmbFecha.Items.Add("Últimos 30 días");

            cmbFecha.SelectedIndex = 2;

            _filtrosListos = true;
        }

        // ==========================================
        // CONSULTAR ACTIVIDADES
        // ==========================================

        private async Task CargarHistorialAsync()
        {
            if (_cargando || !_filtrosListos || !PuedeActualizar())
                return;

            _cargando = true;
            btnBuscar.Enabled = false;

            try
            {
                string buscar = txtBuscar.Text.Trim();

                string accion =
                    cmbAccion.SelectedIndex <= 0
                        ? ""
                        : cmbAccion.Text;

                int? idUsuario = null;

                if (cmbUsuario.SelectedItem is OpcionUsuario usuario &&
                    usuario.Id > 0)
                {
                    idUsuario = usuario.Id;
                }

                int dias = 0;

                switch (cmbFecha.SelectedIndex)
                {
                    case 1:
                        dias = 1;
                        break;

                    case 2:
                        dias = 7;
                        break;

                    case 3:
                        dias = 30;
                        break;
                }

                _actividades =
                    await ControllerHistorial.ListarAsync(
                        buscar,
                        accion,
                        idUsuario,
                        dias);

                if (!PuedeActualizar()) return;

                _pagina = 1;

                MostrarPagina();
                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                if (PuedeActualizar()) MostrarError(ex);
            }
            finally
            {
                _cargando = false;
                if (PuedeActualizar()) btnBuscar.Enabled = true;
                if (_actualizacionPendiente && !_refrescando && PuedeActualizar() && Visible)
                    _ = RefrescarAlRegresarAsync();
            }
        }

        // ==========================================
        // PAGINACIÓN
        // ==========================================

        private void MostrarPagina()
        {
            if (!PuedeActualizar()) return;
            dgvHistorial.Rows.Clear();

            int total = _actividades.Rows.Count;

            int paginas = Math.Max(
                1,
                (int)Math.Ceiling(
                    total / (double)RegistrosPorPagina));

            _pagina = Math.Max(1, Math.Min(_pagina, paginas));

            int inicio = (_pagina - 1) * RegistrosPorPagina;

            foreach (DataRow fila in _actividades.AsEnumerable()
                .Skip(inicio)
                .Take(RegistrosPorPagina))
            {
                int indice = dgvHistorial.Rows.Add(
                    Convert.ToDateTime(fila["fecha_hora"]),
                    Convert.ToString(fila["usuario"]),
                    Convert.ToString(fila["accion"]),
                    Convert.ToString(fila["detalle"]),
                    "Ver detalle");

                dgvHistorial.Rows[indice].Tag =
                    Convert.ToInt32(fila["id_actividad"]);
            }

            lblTotal.Text = total.ToString();
            lblPagina.Text = _pagina.ToString();

            if (total == 0)
            {
                lblPaginacion.Text = "Sin actividades";
            }
            else
            {
                int fin = Math.Min(
                    inicio + RegistrosPorPagina,
                    total);

                lblPaginacion.Text =
                    $"Mostrando {inicio + 1}-{fin} de {total}";
            }

            btnAnterior.Enabled = _pagina > 1;
            btnSiguiente.Enabled = _pagina < paginas;

            dgvHistorial.ClearSelection();
        }

        private void BtnAnterior_Click(object sender, EventArgs e)
        {
            if (_pagina > 1)
            {
                _pagina--;
                MostrarPagina();
            }
        }

        private void BtnSiguiente_Click(object sender, EventArgs e)
        {
            int paginas = Math.Max(
                1,
                (int)Math.Ceiling(
                    _actividades.Rows.Count /
                    (double)RegistrosPorPagina));

            if (_pagina < paginas)
            {
                _pagina++;
                MostrarPagina();
            }
        }

        // ==========================================
        // FILTROS
        // ==========================================

        private async void BtnBuscar_Click(
            object sender,
            EventArgs e)
        {
            await CargarHistorialAsync();
        }

        private async void BtnLimpiar_Click(
            object sender,
            EventArgs e)
        {
            txtBuscar.Clear();

            cmbAccion.SelectedIndex = 0;
            cmbUsuario.SelectedIndex = 0;
            cmbFecha.SelectedIndex = 2;

            await CargarHistorialAsync();
        }

        private async void TxtBuscar_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CargarHistorialAsync();
            }
        }

        // ==========================================
        // ESTADÍSTICAS
        // ==========================================

        private void ActualizarEstadisticas()
        {
            if (!PuedeActualizar()) return;
            int ingresos = 0;
            int actualizaciones = 0;
            int estados = 0;
            int busquedas = 0;
            int sesiones = 0;

            foreach (DataRow fila in _actividades.Rows)
            {
                string accion = (Convert.ToString(fila["accion"]) ?? "")
                    .Trim().ToLowerInvariant();
                string categoria = (Convert.ToString(fila["categoria"]) ?? "")
                    .Trim().ToLowerInvariant();

                switch (categoria)
                {
                    case "colaboradores":
                        if (accion == "ingreso" || accion == "registro de colaborador")
                            ingresos++;
                        else if (accion == "actualización" || accion == "actualizacion" ||
                                 accion == "actualización de colaborador" ||
                                 accion == "actualizacion de colaborador")
                            actualizaciones++;
                        else if (accion == "cambio de estado")
                            estados++;
                        break;

                    case "usuarios":
                        if (accion == "creación" || accion == "creacion")
                            ingresos++;
                        else if (accion == "actualización" || accion == "actualizacion")
                            actualizaciones++;
                        else if (accion == "cambio de estado" || accion == "desbloqueo")
                            estados++;
                        break;

                    case "búsquedas":
                    case "busquedas":
                        busquedas++;
                        break;

                    case "sesiones":
                        sesiones++;
                        break;
                }
            }

            lblIngresos.Text = $"Ingresos: {ingresos}";
            lblActualizaciones.Text = $"Actualizaciones: {actualizaciones}";
            lblEstados.Text = $"Cambios de estado: {estados}";
            lblBusquedas.Text = $"Búsquedas: {busquedas}";
            lblSesiones.Text = $"Sesiones: {sesiones}";

            var activos = _actividades.AsEnumerable()
                .GroupBy(f => Convert.ToString(f["usuario"]) ?? "No identificado")
                .OrderByDescending(g => g.Count())
                .Take(4)
                .Select(g => $"{g.Key}: {g.Count()} acciones");

            string texto = string.Join(Environment.NewLine, activos);
            lblSinUsuarios.Text = string.IsNullOrWhiteSpace(texto)
                ? "Sin actividades registradas."
                : texto;
        }

        // ==========================================
        // ABRIR DETALLE
        // ==========================================

        private async void DgvHistorial_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvHistorial.Columns[e.ColumnIndex].Name
                != "colVerDetalle")
            {
                return;
            }

            await AbrirFilaAsync(e.RowIndex);
        }

        private async void DgvHistorial_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // El botón ya se atiende en CellContentClick.
            if (dgvHistorial.Columns[e.ColumnIndex].Name == "colVerDetalle")
                return;

            await AbrirFilaAsync(e.RowIndex);
        }

        private async Task AbrirFilaAsync(int indice)
        {
            if (indice < 0 ||
                indice >= dgvHistorial.Rows.Count)
            {
                return;
            }

            object valor = dgvHistorial.Rows[indice].Tag;

            if (valor == null)
                return;

            await AbrirActividadAsync(Convert.ToInt32(valor));
        }

        public async void AbrirActividad(int idActividad)
        {
            await AbrirActividadAsync(idActividad);
        }

        public async Task AbrirActividadAsync(int idActividad)
        {
            if (idActividad <= 0)
                return;

            try
            {
                DataTable actividad =
                    await ControllerHistorial
                        .ObtenerActividadAsync(idActividad);

                if (actividad.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontró la actividad solicitada.",
                        "Staffly - Historial",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                DataTable cambios =
                    await ControllerHistorial
                        .ObtenerCambiosAsync(idActividad);

                DataRow fila = actividad.Rows[0];

                string usuario =
                    Convert.ToString(fila["usuario"]) ?? "";

                DateTime fecha =
                    Convert.ToDateTime(fila["fecha_hora"]);

                string accion =
                    Convert.ToString(fila["accion"]) ?? "";

                string descripcion =
                    Convert.ToString(fila["detalle"]) ?? "";

                using (FrmDetalleActividad frm =
                    new FrmDetalleActividad(idActividad))
                {
                    frm.MostrarDetalle(
                        usuario,
                        fecha,
                        accion,
                        descripcion,
                        cambios);

                    frm.ShowDialog(FindForm() ?? this);
                }
            }
            catch (Exception ex)
            {
                if (PuedeActualizar()) MostrarError(ex);
            }
        }

        // ==========================================
        // CLASE PARA FILTRO DE USUARIO
        // ==========================================

        private sealed class OpcionUsuario
        {
            public int Id { get; }
            public string Nombre { get; }

            public OpcionUsuario(int id, string nombre)
            {
                Id = id;
                Nombre = nombre;
            }

            public override string ToString()
            {
                return Nombre;
            }
        }

        private void MostrarError(Exception ex)
        {
            if (!PuedeActualizar()) return;
            MessageBox.Show(
                "No se pudo cargar el historial.\n\n" +
                ex.Message,
                "Staffly - Historial",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
