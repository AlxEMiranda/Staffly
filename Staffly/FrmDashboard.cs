using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controlador;

namespace Staffly
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
            Load += FrmDashboard_Load;
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            CargarDashboard();
        }

        public void CargarDashboard()
        {
            try
            {
                DataTable resumen = ControllerDashboard.ObtenerResumen();
                DataTable departamentos = ControllerDashboard.ObtenerPorDepartamento();
                DataTable cargos = ControllerDashboard.ObtenerPorCargo();
                DataTable usuarios = ControllerDashboard.ObtenerUsuarios();
                DataTable recientes = ControllerDashboard.ObtenerRecientes();

                int total = ObtenerEntero(resumen, "Total");
                int activos = ObtenerEntero(resumen, "Activos");
                int inactivos = ObtenerEntero(resumen, "Inactivos");

                dashboardCard1.Title = "Total de colaboradores";
                dashboardCard1.MainValue = total.ToString("N0");
                dashboardCard1.SecondaryText = "registrados";
                dashboardCard2.Title = "Activos";
                dashboardCard2.MainValue = activos.ToString("N0");
                dashboardCard2.SecondaryText = "colaboradores";
                dashboardCard3.Title = "Inactivos";
                dashboardCard3.MainValue = inactivos.ToString("N0");
                dashboardCard3.SecondaryText = "colaboradores";

                // El control de dona tiene dos modos: dos series o departamentos.
                // Para el resumen de estados usamos el modo de dos series.
                dashboardDonutChart1.LimpiarDepartamentos();
                dashboardDonutChart1.MainTitle = "Estado de colaboradores";
                dashboardDonutChart1.Series1Label = "Activos";
                dashboardDonutChart1.Series2Label = "Inactivos";
                dashboardDonutChart1.ValueActive = activos;
                dashboardDonutChart1.ValueRest = inactivos;
                dashboardDonutChart1.CenterSubtext = "activos";
                dashboardDonutChart1.BottomDescription = total > 0
                    ? $"{(100.0 * activos / total):0.#}% activos"
                    : "Sin colaboradores";

                CargarBarras(dashboardBarList2, departamentos, "Por departamento");
                CargarBarras(dashboardBarList1, cargos, "Por cargo");
                CargarUsuarios(usuarios);
                CargarTabla(recientes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el dashboard:\n" + ex.Message,
                    "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static int ObtenerEntero(DataTable tabla, string columna)
        {
            if (tabla.Rows.Count == 0 || tabla.Rows[0][columna] == DBNull.Value)
                return 0;
            return Convert.ToInt32(tabla.Rows[0][columna]);
        }

        private static void CargarBarras(Componentes.DashboardBarList grafico,
            DataTable datos, string titulo)
        {
            grafico.Title = titulo;
            grafico.ClearItems();

            var filas = datos.AsEnumerable()
                .Select(f => new
                {
                    Nombre = Convert.ToString(f["Nombre"]) ?? "Sin especificar",
                    Cantidad = Convert.ToInt32(f["Cantidad"])
                })
                .Where(x => x.Cantidad > 0)
                .OrderByDescending(x => x.Cantidad)
                .ToList();

            grafico.MaxValue = Math.Max(1, filas.Count > 0 ? filas.Max(x => x.Cantidad) : 0);
            grafico.TopRightLabel = filas.Sum(x => x.Cantidad).ToString("N0");

            // El componente muestra tantas filas como permita su altura.
            foreach (var fila in filas)
                grafico.AddItem(fila.Nombre, fila.Cantidad);
        }

        private void CargarUsuarios(DataTable usuarios)
        {
            dashboardUserList1.MainTitle = "Usuarios del sistema";
            dashboardUserList1.ClearUsers();

            int activos = 0;
            foreach (DataRow fila in usuarios.Rows)
            {
                string nombre = Texto(fila, "nombre_usuario");
                string rol = Texto(fila, "rol");
                string estado = Texto(fila, "estado_usuario");
                bool activo = estado.Equals("Activo", StringComparison.OrdinalIgnoreCase);
                if (activo) activos++;

                // Estar activo no equivale a estar conectado en este momento.
                // No se muestra ningún usuario como 'en línea' sin datos de sesión.
                dashboardUserList1.AddUser(
                    nombre,
                    rol,
                    estado,
                    false,
                    Color.FromArgb(245, 183, 49));
            }

            dashboardUserList1.TopRightText = $"{usuarios.Rows.Count} usuarios";
            dashboardUserList1.BottomDescription = $"{activos} activos · {usuarios.Rows.Count - activos} no activos";
        }

        private static string Texto(DataRow fila, string columna)
        {
            if (!fila.Table.Columns.Contains(columna) || fila.IsNull(columna))
                return "Sin especificar";
            return Convert.ToString(fila[columna]) ?? "Sin especificar";
        }

        private void CargarTabla(DataTable recientes)
        {
            dgvColaboradores.AutoGenerateColumns = true;
            dgvColaboradores.DataSource = recientes;
            dgvColaboradores.ReadOnly = true;
            dgvColaboradores.AllowUserToAddRows = false;
            dgvColaboradores.RowHeadersVisible = false;
            dgvColaboradores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvColaboradores.Columns.Contains("Nombre"))
                dgvColaboradores.Columns["Nombre"].HeaderText = "Colaborador";
            if (dgvColaboradores.Columns.Contains("FechaIngreso"))
            {
                dgvColaboradores.Columns["FechaIngreso"].HeaderText = "Fecha de ingreso";
                dgvColaboradores.Columns["FechaIngreso"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            dgvColaboradores.ClearSelection();
        }
    }
}
