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
        private DataTable datosColaboradores;
        private bool actualizando = false;

        // Variable para almacenar el ID seleccionado
        private int idColaboradorSeleccionado = 0;

        public FrmColaboradores()
        {
            InitializeComponent();

            // ELIMINADA LA LÍNEA: btnActualizar.Click += btnActualizar_Click;
            // Confía en que el evento está conectado desde el Diseñador (Properties -> Events -> Click)
            // O si prefieres código, asegúrate de borrar cualquier conexión en el diseñador.

            ConfigurarTabla();
            CargarDatosIniciales();

            cmbDepartamento.SelectionChangeCommitted += cmbDepartamento_SelectionChangeCommitted;
            customComboBox2.SelectionChangeCommitted += cmbEstado_SelectionChangeCommitted;
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) CargarTabla(); };
        }

        // MÉTODO PÚBLICO PARA REFRESCAR DESDE EL HIJO
        public void RefrescarTabla()
        {
            CargarTabla();
            CargarEstadisticas();
        }

        private void ConfigurarTabla()
        {
            dgvColaboradores.AutoGenerateColumns = false;
            dgvColaboradores.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn { DataPropertyName = "IdColaborador", Visible = false };
            var colNombre = new DataGridViewTextBoxColumn { DataPropertyName = "Nombre", HeaderText = "Colaborador", Width = 200 };
            var colDepto = new DataGridViewTextBoxColumn { DataPropertyName = "Departamento", HeaderText = "Departamento", Width = 150 };
            var colCargo = new DataGridViewTextBoxColumn { DataPropertyName = "Cargo", HeaderText = "Cargo", Width = 180 };
            var colTel = new DataGridViewTextBoxColumn { DataPropertyName = "Telefono", HeaderText = "Teléfono", Width = 120 };
            var colEstado = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EstadoColaborador",
                HeaderText = "Estado",
                Width = 100,
                Name = "EstadoColaborador"
            };

            dgvColaboradores.Columns.AddRange(colId, colNombre, colDepto, colCargo, colTel, colEstado);
            dgvColaboradores.ColumnaBadge = "EstadoColaborador";
            dgvColaboradores.EnvolverEnTarjeta();

            dgvColaboradores.CellClick -= dgvColaboradores_CellClick;
            dgvColaboradores.CellClick += dgvColaboradores_CellClick;
        }

        private void CargarDatosIniciales() { actualizando = true; CargarDepartamentos(); CargarEstados(); CargarEstadisticas(); actualizando = false; CargarTabla(); }

        private void CargarDepartamentos()
        {
            DataTable dt = ControllerColaboradores.ObtenerDepartamentos();
            if (dt == null) return;
            cmbDepartamento.Items.Clear();
            cmbDepartamento.Items.Add(new ComboBoxItem("Todos los departamentos", 0));
            foreach (DataRow row in dt.Rows) cmbDepartamento.Items.Add(new ComboBoxItem(row["Departamento"].ToString(), Convert.ToInt32(row["IdDepartamento"])));
            cmbDepartamento.SelectedIndex = 0;
        }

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
            var itemsProgreso = new List<ProgressItem> {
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
                if (busqueda == txtBuscar.PlaceholderText) busqueda = "";
                datosColaboradores = ControllerColaboradores.ObtenerColaboradores(busqueda, idDepartamentoFiltro, idEstadoFiltro);
                if (datosColaboradores == null || datosColaboradores.Rows.Count == 0) { dgvColaboradores.DataSource = null; return; }
                dgvColaboradores.DataSource = datosColaboradores;
                dgvColaboradores.Refresh();
            }
            catch (Exception ex) { MessageBox.Show($"Error al cargar la tabla:\n\n{ex.Message}", "Error"); }
        }

        private void cmbDepartamento_SelectionChangeCommitted(object sender, EventArgs e) { if (actualizando) return; if (cmbDepartamento.SelectedItem is ComboBoxItem item) { idDepartamentoFiltro = item.Id; CargarTabla(); } }
        private void cmbEstado_SelectionChangeCommitted(object sender, EventArgs e) { if (actualizando) return; if (customComboBox2.SelectedItem is ComboBoxItem item) { idEstadoFiltro = item.Id; CargarTabla(); } }
        private void btnBuscar_Click(object sender, EventArgs e) => CargarTabla();
        private void roundedButton1_Click(object sender, EventArgs e) { actualizando = true; txtBuscar.Clear(); cmbDepartamento.SelectedIndex = 0; customComboBox2.SelectedIndex = 0; actualizando = false; idDepartamentoFiltro = 0; idEstadoFiltro = 0; CargarTabla(); }

        // CAPTURA DEL ID POR ÍNDICE
        private void dgvColaboradores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvColaboradores.DataSource != null)
            {
                object valorCelda = dgvColaboradores[0, e.RowIndex].Value;
                idColaboradorSeleccionado = (valorCelda != null && valorCelda != DBNull.Value) ? Convert.ToInt32(valorCelda) : 0;
            }
        }

        // BOTÓN ACTUALIZAR: SOLO UNA INSTANCIA
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idColaboradorSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un colaborador de la tabla para actualizar.", "Advertencia");
                return;
            }

            // Pasar 'this' como referencia y '1' como modo edición
            FrmRegistrarColaborador frmEditar = new FrmRegistrarColaborador(this, 1, idColaboradorSeleccionado);
            frmEditar.Show(); // USAR SHOW
        }

        // BOTÓN ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idColaboradorSeleccionado <= 0) { MessageBox.Show("Seleccione un colaborador.", "Advertencia"); return; }
            string nombre = dgvColaboradores.CurrentRow?.Cells[1].Value?.ToString() ?? "Desconocido";

            if (MessageBox.Show($"¿Eliminar a '{nombre}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ControllerColaboradores.EliminarColaborador(idColaboradorSeleccionado))
                {
                    MessageBox.Show("Eliminado exitosamente.", "Éxito");
                    RefrescarTabla();
                    idColaboradorSeleccionado = 0;
                }
            }
        }

        // BOTÓN AGREGAR
        private void roundedButton2_Click(object sender, EventArgs e)
        {
            FrmRegistrarColaborador frmNuevo = new FrmRegistrarColaborador(this);
            frmNuevo.Show();
        }
    }

    public class ComboBoxItem { public string Texto { get; set; } public int Id { get; set; } public ComboBoxItem(string texto, int id) { Texto = texto; Id = id; } public override string ToString() => Texto; }
}