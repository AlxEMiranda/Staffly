
using Controlador;
using Staffly.Componentes;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmColaboradores : Form
    {
        private int idDepartamentoFiltro = 0;
        private int idEstadoFiltro = 0;
        private DataTable datosColaboradores;
        private bool actualizando = false;
        private int idColaboradorSeleccionado = 0;

        public FrmColaboradores()
        {
            InitializeComponent();
            ConfigurarTabla();
            CargarDatosIniciales();

            cmbDepartamento.SelectionChangeCommitted +=
                cmbDepartamento_SelectionChangeCommitted;

            customComboBox2.SelectionChangeCommitted +=
                cmbEstado_SelectionChangeCommitted;

            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    CargarTabla();
            };
        }

        // Método público para refrescar desde el hijo
        public void RefrescarTabla()
        {
            CargarTabla();
            CargarEstadisticas();
        }

        private void ConfigurarTabla()
        {
            dgvColaboradores.AutoGenerateColumns = false;
            dgvColaboradores.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "id_colaborador",
                Visible = false
            };

            var colNombre = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "nombre",
                HeaderText = "Colaborador",
                Width = 200
            };

            var colDepto = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "departamento",
                HeaderText = "Departamento",
                Width = 150
            };

            var colCargo = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "cargo",
                HeaderText = "Cargo",
                Width = 180
            };

            var colTel = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "telefono",
                HeaderText = "Teléfono",
                Width = 120
            };

            var colEstado = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "estado_colaborador",
                HeaderText = "Estado",
                Width = 100,
                Name = "EstadoColaborador"
            };

            dgvColaboradores.Columns.AddRange(
                colId,
                colNombre,
                colDepto,
                colCargo,
                colTel,
                colEstado);

            dgvColaboradores.ColumnaBadge = "EstadoColaborador";
            dgvColaboradores.EnvolverEnTarjeta();

            dgvColaboradores.CellClick -=
                dgvColaboradores_CellClick;

            dgvColaboradores.CellClick +=
                dgvColaboradores_CellClick;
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
            DataTable dt =
                ControllerColaboradores.ObtenerDepartamentos();

            if (dt == null)
                return;

            cmbDepartamento.Items.Clear();

            cmbDepartamento.Items.Add(
                new ComboBoxItem("Todos los departamentos", 0));

            foreach (DataRow row in dt.Rows)
            {
                cmbDepartamento.Items.Add(
                    new ComboBoxItem(
                        row["departamento"].ToString(),
                        Convert.ToInt32(row["id_departamento"])));
            }

            cmbDepartamento.SelectedIndex = 0;
        }

        private void CargarEstados()
        {
            customComboBox2.Items.Clear();

            customComboBox2.Items.Add(
                new ComboBoxItem("Todos los estados", 0));

            customComboBox2.Items.Add(
                new ComboBoxItem("Activo", 1));

            customComboBox2.Items.Add(
                new ComboBoxItem("Inactivo", 2));

            customComboBox2.SelectedIndex = 0;
        }

        private void CargarEstadisticas()
        {
            var estadisticas =
                ControllerColaboradores.ObtenerEstadisticas();

            if (estadisticas == null)
                return;

            var itemsProgreso = new List<ProgressItem>
            {
                new ProgressItem
                {
                    Label = "Activos",
                    Value = estadisticas["Activos"],
                    Color = Color.FromArgb(16, 185, 129)
                },

                new ProgressItem
                {
                    Label = "Inactivos",
                    Value = estadisticas["Inactivos"],
                    Color = Color.FromArgb(239, 68, 68)
                },

                new ProgressItem
                {
                    Label = "Hojas incompletas",
                    Value = estadisticas["HojasIncompletas"],
                    Color = Color.FromArgb(245, 158, 27)
                }
            };

            customProgressCard1.SetItems(itemsProgreso);

            customProgressCard1.CardTitle =
                "Estado de colaboradores";

            customProgressCard1.FooterText =
                $"Calculado sobre {estadisticas["Total"]} colaboradores";

            customProgressCard1.ReferenceMaxValue =
                estadisticas["Total"] > 0
                    ? estadisticas["Total"]
                    : 1;
        }

        private void CargarTabla()
        {
            try
            {
                string busqueda = txtBuscar.Text.Trim();

                if (busqueda == txtBuscar.PlaceholderText)
                    busqueda = "";

                datosColaboradores =
                    ControllerColaboradores.ObtenerColaboradores(
                        busqueda,
                        idDepartamentoFiltro,
                        idEstadoFiltro);

                if (datosColaboradores == null ||
                    datosColaboradores.Rows.Count == 0)
                {
                    dgvColaboradores.DataSource = null;
                    idColaboradorSeleccionado = 0;
                    return;
                }

                dgvColaboradores.DataSource = datosColaboradores;
                idColaboradorSeleccionado = 0;
                dgvColaboradores.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar la tabla:\n\n{ex.Message}",
                    "Error");
            }
        }

        // FILTRO POR DEPARTAMENTO
        private void cmbDepartamento_SelectionChangeCommitted(
            object sender, EventArgs e)
        {
            if (actualizando)
                return;

            if (cmbDepartamento.SelectedItem is ComboBoxItem item)
            {
                idDepartamentoFiltro = item.Id;
                CargarTabla();
            }
        }

        // FILTRO POR ESTADO
        private void cmbEstado_SelectionChangeCommitted(
            object sender, EventArgs e)
        {
            if (actualizando)
                return;

            if (customComboBox2.SelectedItem is ComboBoxItem item)
            {
                idEstadoFiltro = item.Id;
                CargarTabla();
            }
        }

        // BOTÓN BUSCAR
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarTabla();
        }

        // BOTÓN LIMPIAR FILTROS
        private void roundedButton1_Click(object sender, EventArgs e)
        {
            actualizando = true;

            txtBuscar.Clear();
            cmbDepartamento.SelectedIndex = 0;
            customComboBox2.SelectedIndex = 0;

            actualizando = false;

            idDepartamentoFiltro = 0;
            idEstadoFiltro = 0;
            idColaboradorSeleccionado = 0;

            CargarTabla();
        }

        // SELECCIONAR COLABORADOR
        private void dgvColaboradores_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                dgvColaboradores.DataSource != null)
            {
                object valorCelda =
                    dgvColaboradores[0, e.RowIndex].Value;

                idColaboradorSeleccionado =
                    (valorCelda != null &&
                     valorCelda != DBNull.Value)
                        ? Convert.ToInt32(valorCelda)
                        : 0;
            }
        }

        // BOTÓN ACTUALIZAR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idColaboradorSeleccionado <= 0)
            {
                MessageBox.Show(
                    "Seleccione un colaborador de la tabla para actualizar.",
                    "Advertencia");

                return;
            }

            FrmRegistrarColaborador frmEditar =
                new FrmRegistrarColaborador(
                    this,
                    1,
                    idColaboradorSeleccionado);

            frmEditar.Show();
        }

        // BOTÓN ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idColaboradorSeleccionado <= 0)
            {
                MessageBox.Show(
                    "Seleccione un colaborador.",
                    "Advertencia");

                return;
            }

            string nombre =
                dgvColaboradores.CurrentRow?.Cells[1]
                    .Value?.ToString() ?? "Desconocido";

            DialogResult respuesta = MessageBox.Show(
                $"¿Eliminar a '{nombre}'?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                if (ControllerColaboradores.EliminarColaborador(
                    idColaboradorSeleccionado))
                {
                    MessageBox.Show(
                        "Eliminado exitosamente.",
                        "Éxito");

                    RefrescarTabla();

                    idColaboradorSeleccionado = 0;
                }
            }
        }

        // BOTÓN AGREGAR
        private void roundedButton2_Click(object sender, EventArgs e)
        {
            FrmRegistrarColaborador frmNuevo =
                new FrmRegistrarColaborador(this);

            frmNuevo.Show();
        }

        // ============================================================
        // BOTÓN GENERAR CURRÍCULUM PDF
        // ============================================================
        private void btnGenerarPdf_Click(object sender, EventArgs e)
        {
            if (idColaboradorSeleccionado <= 0)
            {
                MessageBox.Show(
                    "Seleccione un colaborador de la tabla para generar su currículum.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int id = idColaboradorSeleccionado;

                DataTable colaborador =
                    ControllerColaboradores.ObtenerColaboradorPorId(id);

                if (colaborador == null ||
                    colaborador.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron los datos del colaborador.",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DataTable experiencias =
                    ControllerColaboradores.ObtenerExperienciasPorColaborador(id);

                DataTable formaciones =
                    ControllerColaboradores.ObtenerFormacionesPorColaborador(id);

                DataTable habilidades =
                    ControllerColaboradores.ObtenerHabilidadesPorColaborador(id);

                DataTable competencias =
                    ControllerColaboradores.ObtenerCompetenciasPorColaborador(id);

                string nombre =
                    colaborador.Rows[0]["nombre"].ToString();

                foreach (char caracter in Path.GetInvalidFileNameChars())
                {
                    nombre = nombre.Replace(caracter, '_');
                }

                using (SaveFileDialog guardar = new SaveFileDialog())
                {
                    guardar.Title = "Guardar currículum del colaborador";
                    guardar.Filter = "Documento PDF (*.pdf)|*.pdf";
                    guardar.DefaultExt = "pdf";
                    guardar.AddExtension = true;
                    guardar.FileName = "Curriculum_" + nombre + ".pdf";

                    if (guardar.ShowDialog() == DialogResult.OK)
                    {
                        GeneradorCurriculumPdf.Generar(
                            guardar.FileName,
                            colaborador,
                            experiencias,
                            formaciones,
                            habilidades,
                            competencias);

                        MessageBox.Show(
                            "El currículum se generó correctamente.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al generar el currículum:\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
