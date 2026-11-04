using Controlador;
using Staffly.Componentes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmColaboradores : Form
    {
        private int idDepartamentoFiltro = 0;
        private int idEstadoFiltro = 0;
        private int paginaActual = 1;
        private int totalRegistros = 0;
        private DataTable datosColaboradores;

        // evita recargar la tabla cuando el cambio viene del código
        private bool actualizando = false;

        public FrmColaboradores()
        {
            InitializeComponent();
            ConfigurarTabla();
            CargarDatosIniciales();

            // Filtros: se ejecutan solo cuando el usuario elige una opción
            cmbDepartamento.SelectionChangeCommitted += cmbDepartamento_SelectionChangeCommitted;
            customComboBox2.SelectionChangeCommitted += cmbEstado_SelectionChangeCommitted;
        }

        // el estilo vive en TablaEstilizada; aquí solo se indica qué columna es badge
        // (dgvColaboradores debe ser de tipo TablaEstilizada en el Designer)
        private void ConfigurarTabla()
        {
            dgvColaboradores.ColumnaBadge = "EstadoColaborador";
            dgvColaboradores.EnvolverEnTarjeta();

            dgvColaboradores.CellClick -= dgvColaboradores_CellClick;
            dgvColaboradores.CellClick += dgvColaboradores_CellClick;
        }

        private void CargarDatosIniciales()
        {
            actualizando = true;
            CargarDepartamentos();
            CargarEstados();
            CargarEstadisticas();
            actualizando = false;

            CargarTabla();
        }

        private void CargarDepartamentos()
        {
            DataTable dt = ControllerColaboradores.ObtenerDepartamentos();
            if (dt == null) return;

            cmbDepartamento.Items.Clear();
            cmbDepartamento.Items.Add(new ComboBoxItem("Todos los departamentos", 0));

            foreach (DataRow row in dt.Rows)
            {
                string departamento = row["Departamento"].ToString();
                int id = Convert.ToInt32(row["IdDepartamento"]);
                cmbDepartamento.Items.Add(new ComboBoxItem(departamento, id));
            }

            cmbDepartamento.SelectedIndex = 0;
        }

        // OJO: ajusta los Id a los de tu tabla de estados
        // (o cárgalos desde la base de datos como los departamentos)
        private void CargarEstados()
        {
            customComboBox2.Items.Clear();
            customComboBox2.Items.Add(new ComboBoxItem("Todos los estados", 0));
            customComboBox2.Items.Add(new ComboBoxItem("Activo", 1));
            customComboBox2.Items.Add(new ComboBoxItem("Inactivo", 2));

            customComboBox2.SelectedIndex = 0;
        }

        private void CargarEstadisticas()
        {
            var estadisticas = ControllerColaboradores.ObtenerEstadisticas();
            if (estadisticas == null) return;

            var itemsProgreso = new List<ProgressItem>
            {
                new ProgressItem { Label = "Activos", Value = estadisticas["Activos"], Color = Color.FromArgb(16, 185, 129) },
                new ProgressItem { Label = "Inactivos", Value = estadisticas["Inactivos"], Color = Color.FromArgb(239, 68, 68) },
                new ProgressItem { Label = "Hojas incompletas", Value = estadisticas["HojasIncompletas"], Color = Color.FromArgb(245, 158, 27) }
            };

            customProgressCard1.SetItems(itemsProgreso);
            customProgressCard1.CardTitle = "Estado de colaboradores";
            customProgressCard1.FooterText = $"Calculado sobre {estadisticas["Total"]} colaboradores";
            customProgressCard1.ReferenceMaxValue = estadisticas["Total"] > 0 ? estadisticas["Total"] : 1;
        }

        private void CargarTabla()
        {
            try
            {
                string busqueda = txtBuscar.Text.Trim();
                // ignora el placeholder
                if (busqueda == "Por ejemplo trabajo en equipo") busqueda = "";

                datosColaboradores = ControllerColaboradores.ObtenerColaboradores(busqueda, idDepartamentoFiltro, idEstadoFiltro);

                if (datosColaboradores == null)
                {
                    MessageBox.Show("Error: No se pudieron obtener los datos.\nVerifica la conexión a la base de datos.",
                                  "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (datosColaboradores.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron colaboradores con los filtros seleccionados.",
                                  "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvColaboradores.DataSource = null;
                    return;
                }

                dgvColaboradores.AutoGenerateColumns = true;
                dgvColaboradores.DataSource = datosColaboradores;

                ConfigurarColumnasDataGridView();

                totalRegistros = datosColaboradores.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la tabla:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasDataGridView()
        {
            if (dgvColaboradores.Columns.Count == 0) return;

            // Ocultar columnas innecesarias
            OcultarColumnaSiExiste("IdColaborador");
            OcultarColumnaSiExiste("Correo");
            OcultarColumnaSiExiste("FechaIngreso");
            OcultarColumnaSiExiste("IdDepartamento");
            OcultarColumnaSiExiste("IdEstadoColaborador");

            // Encabezados de las columnas visibles
            PonerEncabezado("Nombre", "Colaborador");
            PonerEncabezado("Departamento", "Departamento");
            PonerEncabezado("Cargo", "Cargo");
            PonerEncabezado("Telefono", "Teléfono");
            PonerEncabezado("EstadoColaborador", "Estado");
        }

        private void OcultarColumnaSiExiste(string nombreColumna)
        {
            if (dgvColaboradores.Columns.Contains(nombreColumna))
                dgvColaboradores.Columns[nombreColumna].Visible = false;
        }

        private void PonerEncabezado(string nombreColumna, string headerText)
        {
            if (dgvColaboradores.Columns.Contains(nombreColumna))
                dgvColaboradores.Columns[nombreColumna].HeaderText = headerText;
        }

        // ==========================================
        // FILTROS
        // ==========================================

        private void cmbDepartamento_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (actualizando) return;

            if (cmbDepartamento.SelectedItem is ComboBoxItem item)
            {
                idDepartamentoFiltro = item.Id;
                paginaActual = 1;
                CargarTabla();
            }
        }

        private void cmbEstado_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (actualizando) return;

            if (customComboBox2.SelectedItem is ComboBoxItem item)
            {
                idEstadoFiltro = item.Id;
                paginaActual = 1;
                CargarTabla();
            }
        }

        private void dgvColaboradores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvColaboradores.DataSource != null)
            {
                DataGridViewRow row = dgvColaboradores.Rows[e.RowIndex];
                string nombre = row.Cells["Nombre"].Value?.ToString() ?? "Desconocido";
                string correo = row.Cells["Correo"].Value?.ToString() ?? "Sin correo";

                MessageBox.Show($"Detalles del colaborador:\n\nNombre: {nombre}\nCorreo: {correo}",
                              "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            paginaActual = 1;
            CargarTabla();
        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {
            actualizando = true;
            txtBuscar.Clear();
            cmbDepartamento.SelectedIndex = 0;
            customComboBox2.SelectedIndex = 0;
            actualizando = false;

            idDepartamentoFiltro = 0;
            idEstadoFiltro = 0;
            CargarTabla();
        }

        private void roundedButton2_Click(object sender, EventArgs e)
        {
            FrmRegistrarColaborador frmRegistrar = new FrmRegistrarColaborador();

            frmRegistrar.Show(this);


        }
    }

    // ==========================================
    // CLASES AUXILIARES
    // ==========================================

    public class ComboBoxItem
    {
        public string Texto { get; set; }
        public int Id { get; set; }

        public ComboBoxItem(string texto, int id)
        {
            Texto = texto;
            Id = id;
        }

        public override string ToString() => Texto;
    }
}