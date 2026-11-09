using Staffly.Utilidades;
using Controlador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmSeleccionarColaborador : Form
    {
        private DataView vista;
        public DataRow ColaboradorSeleccionado { get; private set; }
        public FrmSeleccionarColaborador()
        {
            InitializeComponent();
            Load += (s, e) => CargarColaboradores();
            txtBuscar.TextChanged += (s, e) => Filtrar();
            cmbDepartamento.SelectedIndexChanged += (s, e) => Filtrar();
            btnSeleccionar.Click += (s, e) => Seleccionar();
            dgvColaboradores.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Seleccionar(); };
        }
        private void CargarColaboradores()
        {
            try
            {
                DataTable tabla = ControllerUsuarios.ObtenerColaboradoresDisponibles("", 0);
                vista = new DataView(tabla);
                dgvColaboradores.DataSource = vista;
                foreach (DataGridViewColumn columna in dgvColaboradores.Columns)
                {
                    columna.Visible = new[] { "id_colaborador", "nombre", "correo", "departamento", "cargo" }.Contains(columna.Name);
                    if (columna.Name == "id_colaborador") columna.HeaderText = "ID";
                    if (columna.Name == "nombre") columna.HeaderText = "Nombre";
                    if (columna.Name == "correo") columna.HeaderText = "Correo";
                    if (columna.Name == "departamento") columna.HeaderText = "Departamento";
                    if (columna.Name == "cargo") columna.HeaderText = "Cargo";
                }
                cmbDepartamento.Items.Clear();
                cmbDepartamento.Items.Add("Todos los departamentos");
                foreach (string nombre in tabla.AsEnumerable().Select(f => Convert.ToString(f["departamento"]))
                    .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x))
                    cmbDepartamento.Items.Add(nombre);
                cmbDepartamento.SelectedIndex = 0;
                dgvColaboradores.ClearSelection();
                dgvColaboradores.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al cargar colaboradores", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static string Escapar(string texto)
        {
            return (texto ?? "").Replace("'", "''").Replace("[", "[[]")
                .Replace("*", "[*]").Replace("%", "[%]");
        }
        private void Filtrar()
        {
            if (vista == null) return;
            string nombre = Escapar(txtBuscar.Text.Trim());
            string departamento = cmbDepartamento.SelectedIndex > 0
                ? Escapar(Convert.ToString(cmbDepartamento.SelectedItem)) : "";
            var condiciones = new List<string>();
            if (nombre.Length > 0) condiciones.Add("nombre LIKE '%" + nombre + "%'");
            if (departamento.Length > 0) condiciones.Add("departamento = '" + departamento + "'");
            try { vista.RowFilter = string.Join(" AND ", condiciones); }
            catch (EvaluateException) { vista.RowFilter = "1 = 0"; }
            dgvColaboradores.ClearSelection();
            dgvColaboradores.CurrentCell = null;
        }
        private void Seleccionar()
        {
            var fila = dgvColaboradores.CurrentRow == null ? null : dgvColaboradores.CurrentRow.DataBoundItem as DataRowView;
            if (fila == null)
            {
                MessageBox.Show(this, "Selecciona un colaborador de la tabla.", "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ColaboradorSeleccionado = fila.Row;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
