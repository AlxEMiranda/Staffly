
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Controlador;

namespace Staffly
{
    public partial class FrmDashboard : Form
    {
        // ==========================================
        // VARIABLES
        // ==========================================

        private bool cargando = false;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmDashboard()
        {
            InitializeComponent();

            Load += FrmDashboard_Load;
        }

        // ==========================================
        // EVENTO LOAD
        // ==========================================

        private async void FrmDashboard_Load(
            object sender,
            EventArgs e)
        {
            await CargarDashboardAsync();
        }

        // ==========================================
        // RECARGAR DASHBOARD
        // ==========================================

        public void CargarDashboard()
        {
            _ = CargarDashboardAsync();
        }

        // ==========================================
        // CARGAR INFORMACIÓN DEL DASHBOARD
        // ==========================================

        public async Task CargarDashboardAsync()
        {
            if (cargando || IsDisposed || Disposing)
                return;

            cargando = true;

            Cursor = Cursors.WaitCursor;

            try
            {
                // Obtener información desde el controlador.
                DataSet datos =
                    await ControllerDashboard.ObtenerDashboardAsync();

                if (IsDisposed || Disposing)
                    return;

                // ==================================
                // OBTENER TABLAS
                // ==================================

                DataTable resumen =
                    datos.Tables["Resumen"];

                DataTable departamentos =
                    datos.Tables["Departamentos"];

                DataTable cargos =
                    datos.Tables["Cargos"];

                DataTable usuarios =
                    datos.Tables["Usuarios"];

                DataTable recientes =
                    datos.Tables["Recientes"];

                // ==================================
                // OBTENER INDICADORES
                // ==================================

                int total = ObtenerEntero(
                    resumen,
                    "Total");

                int activos = ObtenerEntero(
                    resumen,
                    "Activos");

                int inactivos = ObtenerEntero(
                    resumen,
                    "Inactivos");

                // ==================================
                // CARGAR TARJETAS
                // ==================================

                CargarIndicadores(
                    total,
                    activos,
                    inactivos);

                // ==================================
                // CARGAR GRÁFICO DE DONA
                // ==================================

                CargarGraficoEstados(
                    total,
                    activos,
                    inactivos);

                // ==================================
                // CARGAR GRÁFICOS DE BARRAS
                // ==================================

                CargarBarras(
                    dashboardBarList2,
                    departamentos,
                    "Por departamento");

                CargarBarras(
                    dashboardBarList1,
                    cargos,
                    "Por cargo");

                // ==================================
                // CARGAR USUARIOS
                // ==================================

                CargarUsuarios(usuarios);

                // ==================================
                // CARGAR COLABORADORES RECIENTES
                // ==================================

                CargarTabla(recientes);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Error al cargar Dashboard: " +
                    ex.ToString());

                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(
                        this,
                        "No fue posible cargar la información " +
                        "del dashboard.\n\n" +
                        "Comprueba la conexión con SQL Server " +
                        "e inténtalo nuevamente.",
                        "Error al cargar el dashboard",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                cargando = false;

                if (!IsDisposed && !Disposing)
                    Cursor = Cursors.Default;
            }
        }

        // ==========================================
        // INDICADORES PRINCIPALES
        // ==========================================

        private void CargarIndicadores(
            int total,
            int activos,
            int inactivos)
        {
            // TOTAL DE COLABORADORES

            dashboardCard1.Title =
                "Total de colaboradores";

            dashboardCard1.MainValue =
                total.ToString("N0");

            dashboardCard1.SecondaryText =
                "registrados";

            // COLABORADORES ACTIVOS

            dashboardCard2.Title =
                "Activos";

            dashboardCard2.MainValue =
                activos.ToString("N0");

            dashboardCard2.SecondaryText =
                "colaboradores";

            // COLABORADORES INACTIVOS

            dashboardCard3.Title =
                "Inactivos";

            dashboardCard3.MainValue =
                inactivos.ToString("N0");

            dashboardCard3.SecondaryText =
                "colaboradores";
        }

        // ==========================================
        // GRÁFICO DE ESTADOS
        // ==========================================

        private void CargarGraficoEstados(
            int total,
            int activos,
            int inactivos)
        {
            // Limpiar configuraciones anteriores.

            dashboardDonutChart1.LimpiarDepartamentos();

            // Configurar títulos.

            dashboardDonutChart1.MainTitle =
                "Estado de colaboradores";

            dashboardDonutChart1.Series1Label =
                "Activos";

            dashboardDonutChart1.Series2Label =
                "Inactivos";

            // Configurar valores.

            dashboardDonutChart1.ValueActive =
                activos;

            dashboardDonutChart1.ValueRest =
                inactivos;

            dashboardDonutChart1.CenterSubtext =
                "activos";

            // Calcular porcentaje de colaboradores activos.

            double porcentaje = total > 0
                ? (activos * 100.0) / total
                : 0;

            dashboardDonutChart1.BottomDescription =
                total > 0
                    ? $"{porcentaje:0.#}% activos"
                    : "Sin colaboradores";
        }

        // ==========================================
        // OBTENER VALORES NUMÉRICOS
        // ==========================================

        private static int ObtenerEntero(
            DataTable tabla,
            string columna)
        {
            if (tabla == null ||
                tabla.Rows.Count == 0 ||
                !tabla.Columns.Contains(columna) ||
                tabla.Rows[0].IsNull(columna))
            {
                return 0;
            }

            return Convert.ToInt32(
                tabla.Rows[0][columna]);
        }

        // ==========================================
        // GRÁFICOS DE BARRAS
        // ==========================================

        private static void CargarBarras(
            Componentes.DashboardBarList grafico,
            DataTable datos,
            string titulo)
        {
            grafico.Title = titulo;

            // Limpiar barras anteriores.

            grafico.ClearItems();

            if (datos == null ||
                datos.Rows.Count == 0 ||
                !datos.Columns.Contains("Nombre") ||
                !datos.Columns.Contains("Cantidad"))
            {
                grafico.MaxValue = 1;
                grafico.TopRightLabel = "0";
                return;
            }

            // Preparar información.

            var filas = datos.AsEnumerable()
                .Select(f => new
                {
                    Nombre = Texto(f, "Nombre"),

                    Cantidad = f.IsNull("Cantidad")
                        ? 0
                        : Convert.ToInt32(
                            f["Cantidad"])
                })
                .Where(x => x.Cantidad > 0)
                .OrderByDescending(x => x.Cantidad)
                .ThenBy(x => x.Nombre)
                .ToList();

            // Obtener valor máximo.

            int maximo = filas.Count > 0
                ? filas.Max(x => x.Cantidad)
                : 0;

            grafico.MaxValue =
                Math.Max(1, maximo);

            // Mostrar total.

            grafico.TopRightLabel =
                filas.Sum(x => x.Cantidad)
                    .ToString("N0");

            // Agregar barras.

            foreach (var fila in filas)
            {
                grafico.AddItem(
                    fila.Nombre,
                    fila.Cantidad);
            }
        }

        // ==========================================
        // LISTA DE USUARIOS
        // ==========================================

        private void CargarUsuarios(DataTable usuarios)
        {
            dashboardUserList1.MainTitle =
                "Usuarios del sistema";

            // Evitar que se redibuje la lista
            // mientras agregamos los usuarios.

            dashboardUserList1.BeginUpdate();

            try
            {
                dashboardUserList1.ClearUsers();

                int activos = 0;
                int conectados = 0;

                int total =
                    usuarios?.Rows.Count ?? 0;

                if (usuarios != null)
                {
                    foreach (DataRow fila in usuarios.Rows)
                    {
                        // ==========================
                        // DATOS DEL USUARIO
                        // ==========================

                        string nombre =
                            Texto(fila, "nombre_usuario");

                        string rol =
                            Texto(fila, "rol");

                        string estado =
                            Texto(fila, "estado_usuario");

                        // ==========================
                        // ESTADO DE LA CUENTA
                        // ==========================

                        bool activo = estado.Equals(
                            "Activo",
                            StringComparison.OrdinalIgnoreCase);

                        // ==========================
                        // ESTADO DE CONEXIÓN
                        // ==========================

                        bool enLinea =
                            usuarios.Columns.Contains("en_linea") &&
                            !fila.IsNull("en_linea") &&
                            Convert.ToBoolean(
                                fila["en_linea"]);

                        // ==========================
                        // CONTADORES
                        // ==========================

                        if (activo)
                            activos++;

                        if (enLinea)
                            conectados++;

                        // ==========================
                        // COLOR DEL AVATAR
                        // ==========================

                        Color colorAvatar =
                            Color.FromArgb(245, 183, 49);

                        // ==========================
                        // AGREGAR USUARIO
                        // ==========================

                        dashboardUserList1.AddUser(
                            nombre,
                            rol,
                            estado,
                            enLinea,
                            colorAvatar);
                    }
                }

                // ==================================
                // RESUMEN SUPERIOR
                // ==================================

                dashboardUserList1.TopRightText =
                    $"{total} usuarios";

                // ==================================
                // RESUMEN INFERIOR
                // ==================================

                dashboardUserList1.BottomDescription =
                    $"{activos} activos · " +
                    $"{conectados} conectados";
            }
            finally
            {
                dashboardUserList1.EndUpdate();
            }
        }

        // ==========================================
        // OBTENER TEXTO DE DATATABLE
        // ==========================================

        private static string Texto(
            DataRow fila,
            string columna)
        {
            if (fila == null ||
                !fila.Table.Columns.Contains(columna) ||
                fila.IsNull(columna))
            {
                return "Sin especificar";
            }

            string valor =
                Convert.ToString(fila[columna]);

            return string.IsNullOrWhiteSpace(valor)
                ? "Sin especificar"
                : valor.Trim();
        }

        // ==========================================
        // TABLA DE COLABORADORES RECIENTES
        // ==========================================

        private void CargarTabla(DataTable recientes)
        {
            dgvColaboradores.SuspendLayout();

            try
            {
                // ==================================
                // CONFIGURACIÓN GENERAL
                // ==================================

                dgvColaboradores.AutoGenerateColumns =
                    true;

                dgvColaboradores.DataSource =
                    recientes;

                dgvColaboradores.ReadOnly =
                    true;

                dgvColaboradores.AllowUserToAddRows =
                    false;

                dgvColaboradores.AllowUserToDeleteRows =
                    false;

                dgvColaboradores.AllowUserToResizeRows =
                    false;

                dgvColaboradores.RowHeadersVisible =
                    false;

                dgvColaboradores.MultiSelect =
                    false;

                dgvColaboradores.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvColaboradores.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvColaboradores.BackgroundColor =
                    Color.White;

                dgvColaboradores.BorderStyle =
                    BorderStyle.None;

                // ==================================
                // ENCABEZADOS
                // ==================================

                dgvColaboradores.EnableHeadersVisualStyles =
                    false;

                dgvColaboradores.ColumnHeadersHeight =
                    38;

                dgvColaboradores.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                dgvColaboradores.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(255, 250, 240);

                dgvColaboradores.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.FromArgb(55, 55, 55);

                dgvColaboradores.ColumnHeadersDefaultCellStyle.Font =
                    new Font(
                        "Segoe UI",
                        9F,
                        FontStyle.Bold);

                dgvColaboradores.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(255, 250, 240);

                dgvColaboradores.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                    Color.FromArgb(55, 55, 55);

                // ==================================
                // FILAS
                // ==================================

                dgvColaboradores.RowTemplate.Height =
                    36;

                dgvColaboradores.DefaultCellStyle.Font =
                    new Font(
                        "Segoe UI",
                        9F,
                        FontStyle.Regular);

                dgvColaboradores.DefaultCellStyle.ForeColor =
                    Color.FromArgb(60, 60, 60);

                dgvColaboradores.DefaultCellStyle.BackColor =
                    Color.White;

                dgvColaboradores.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(255, 239, 204);

                dgvColaboradores.DefaultCellStyle.SelectionForeColor =
                    Color.FromArgb(45, 45, 45);

                dgvColaboradores.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(254, 252, 248);

                dgvColaboradores.CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal;

                dgvColaboradores.GridColor =
                    Color.FromArgb(240, 237, 230);

                // ==================================
                // NOMBRES DE COLUMNAS
                // ==================================

                if (dgvColaboradores.Columns.Contains("Nombre"))
                {
                    dgvColaboradores.Columns["Nombre"]
                        .HeaderText = "Colaborador";

                    dgvColaboradores.Columns["Nombre"]
                        .FillWeight = 150;
                }

                if (dgvColaboradores.Columns.Contains("Departamento"))
                {
                    dgvColaboradores.Columns["Departamento"]
                        .HeaderText = "Departamento";

                    dgvColaboradores.Columns["Departamento"]
                        .FillWeight = 120;
                }

                if (dgvColaboradores.Columns.Contains("Cargo"))
                {
                    dgvColaboradores.Columns["Cargo"]
                        .HeaderText = "Cargo";

                    dgvColaboradores.Columns["Cargo"]
                        .FillWeight = 110;
                }

                if (dgvColaboradores.Columns.Contains("Estado"))
                {
                    dgvColaboradores.Columns["Estado"]
                        .HeaderText = "Estado";

                    dgvColaboradores.Columns["Estado"]
                        .FillWeight = 85;
                }

                if (dgvColaboradores.Columns.Contains("FechaIngreso"))
                {
                    dgvColaboradores.Columns["FechaIngreso"]
                        .HeaderText = "Fecha de ingreso";

                    dgvColaboradores.Columns["FechaIngreso"]
                        .FillWeight = 110;

                    dgvColaboradores.Columns["FechaIngreso"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                // ==================================
                // QUITAR SELECCIÓN INICIAL
                // ==================================

                dgvColaboradores.ClearSelection();
            }
            finally
            {
                dgvColaboradores.ResumeLayout();
            }
        }
    }
}
