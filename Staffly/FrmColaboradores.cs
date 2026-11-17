
using Controlador;
using Staffly.Componentes;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Staffly
{
    public partial class FrmColaboradores : Form
    {
        private DashboardDonutChart graficoDepartamentos;

        private int idDepartamentoFiltro = 0;
        private int idEstadoFiltro = 0;
        private DataTable datosColaboradores;
        private bool actualizando = false;
        private int idColaboradorSeleccionado = 0;
        private int versionFiltros = 0;
        private bool cerrandoFormulario = false;
        private bool cargaInicialRealizada = false;

        public FrmColaboradores()
        {
            InitializeComponent();
            ConfigurarTabla();
            ConfigurarGraficoDepartamentos();
            AplicarPermisos();
            // Cargar datos después de mostrar el formulario, sin bloquear su apertura.
            Shown += FrmColaboradores_Shown;

            cmbDepartamento.SelectionChangeCommitted +=
                cmbDepartamento_SelectionChangeCommitted;

            customComboBox2.SelectionChangeCommitted +=
                cmbEstado_SelectionChangeCommitted;

            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    CargarTabla();
                }
            };

            txtBuscar.TextChanged += (s, e) => versionFiltros++;

            FormClosing += (s, e) => cerrandoFormulario = true;
        }

        // Los permisos se consultan para el usuario que inició sesión.
        private void AplicarPermisos()
        {
            roundedButton2.Visible = ControllerPermisos.TengoPermiso("Registrar colaboradores");
            btnActualizar.Visible = ControllerPermisos.TengoPermiso("Actualizar colaboradores");
            btnEliminar.Visible = ControllerPermisos.TengoPermiso("Dar de baja colaboradores");
            btnGenerarPdf.Visible = ControllerPermisos.TengoPermiso("Generar PDF");
        }

        private bool AutorizarAccion(string permiso)
        {
            if (ControllerPermisos.TengoPermiso(permiso))
                return true;

            MessageBox.Show(
                "No tiene permiso para realizar esta acción.",
                "Acceso denegado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        // Método público para refrescar desde el hijo
        public void RefrescarTabla()
        {
            CargarTabla();
            CargarGraficoDepartamentos();
        }

        private void ConfigurarGraficoDepartamentos()
        {
            graficoDepartamentos = dashboardDonutChart1;
            graficoDepartamentos.MainTitle = "Colaboradores por departamento";
        }

        private void CargarGraficoDepartamentos()
        {
            if (graficoDepartamentos == null) return;
            try
            {
                DataTable datos = ControllerColaboradores.ObtenerConteoPorDepartamento();
                if (datos == null)
                {
                    graficoDepartamentos.SetDepartamentos(new List<KeyValuePair<string, int>>());
                    return;
                }

                var lista = new List<KeyValuePair<string, int>>();
                foreach (DataRow fila in datos.Rows)
                {
                    lista.Add(new KeyValuePair<string, int>(
                        Convert.ToString(fila["departamento"]) ?? "Sin departamento",
                        Convert.ToInt32(fila["cantidad"])));
                }
                graficoDepartamentos.SetDepartamentos(lista);
                ultimoConteoDepartamentos = datos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la distribución por departamento: " + ex.Message,
                    "Estadísticas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

        private async void FrmColaboradores_Shown(object sender, EventArgs e)
        {
            if (cargaInicialRealizada || cerrandoFormulario) return;
            cargaInicialRealizada = true;
            await CargarDatosInicialesAsync();
        }

        private async Task CargarDatosInicialesAsync()
        {
            try
            {
                // Consultar SQL Server en segundo plano, sin bloquear la interfaz.
                var datos = await Task.Run(() =>
                {
                    DataTable departamentos = ControllerColaboradores.ObtenerDepartamentos();
                    DataTable colaboradores = ControllerColaboradores.ObtenerColaboradores("", 0, 0);
                    DataTable conteo = ControllerColaboradores.ObtenerConteoPorDepartamento();
                    return (departamentos, colaboradores, conteo);
                });

                if (cerrandoFormulario || IsDisposed || Disposing) return;

                actualizando = true;
                try
                {
                    AplicarDepartamentos(datos.departamentos);
                    CargarEstados();
                }
                finally { actualizando = false; }

                // No reemplazar una búsqueda que el usuario haya iniciado.
                if (versionFiltros == 0)
                {
                    datosColaboradores = datos.colaboradores;
                    dgvColaboradores.DataSource = datosColaboradores;
                    idColaboradorSeleccionado = 0;
                }
                AplicarConteoDepartamentos(datos.conteo);
            }
            catch (Exception ex)
            {
                if (!cerrandoFormulario && !IsDisposed)
                    MessageBox.Show("No se pudieron cargar los colaboradores: " + ex.Message,
                        "Staffly - Colaboradores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AplicarConteoDepartamentos(DataTable datos)
        {
            if (graficoDepartamentos == null) return;
            var lista = new List<KeyValuePair<string, int>>();
            if (datos != null)
                foreach (DataRow fila in datos.Rows)
                    lista.Add(new KeyValuePair<string, int>(
                        Convert.ToString(fila["departamento"]) ?? "Sin departamento",
                        Convert.ToInt32(fila["cantidad"])));
            graficoDepartamentos.SetDepartamentos(lista);
            ultimoConteoDepartamentos = datos;
        }

        private void CargarDepartamentos()
        {
            AplicarDepartamentos(ControllerColaboradores.ObtenerDepartamentos());
        }

        private void AplicarDepartamentos(DataTable dt)
        {
            if (dt == null) return;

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

        private void CargarTabla()
        {
            versionFiltros++;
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

        // Sin consultas automáticas cada cinco segundos.
        // Los datos se actualizan al realizar búsquedas, aplicar filtros
        // y después de registrar, editar o eliminar colaboradores.

        private DataTable ultimoConteoDepartamentos;

        private static bool TablasIguales(DataTable anterior, DataTable nueva)
        {
            if (ReferenceEquals(anterior, nueva)) return true;
            if (anterior == null || nueva == null) return false;
            if (anterior.Columns.Count != nueva.Columns.Count ||
                anterior.Rows.Count != nueva.Rows.Count) return false;

            for (int c = 0; c < anterior.Columns.Count; c++)
                if (anterior.Columns[c].ColumnName != nueva.Columns[c].ColumnName)
                    return false;

            for (int r = 0; r < anterior.Rows.Count; r++)
                for (int c = 0; c < anterior.Columns.Count; c++)
                    if (!object.Equals(anterior.Rows[r][c], nueva.Rows[r][c]))
                        return false;
            return true;
        }

        private void AplicarTablaPreservandoVista(DataTable nueva)
        {
            int idAnterior = idColaboradorSeleccionado;
            int primeraFila = -1;
            try { primeraFila = dgvColaboradores.FirstDisplayedScrollingRowIndex; }
            catch (InvalidOperationException) { }

            datosColaboradores = nueva;
            dgvColaboradores.DataSource = nueva;
            dgvColaboradores.ClearSelection();
            idColaboradorSeleccionado = 0;

            if (nueva != null && idAnterior > 0)
            {
                foreach (DataGridViewRow fila in dgvColaboradores.Rows)
                {
                    if (fila.DataBoundItem is DataRowView vista &&
                        Convert.ToInt32(vista["id_colaborador"]) == idAnterior)
                    {
                        fila.Selected = true;
                        idColaboradorSeleccionado = idAnterior;
                        break;
                    }
                }
            }

            if (primeraFila >= 0 && dgvColaboradores.Rows.Count > 0)
            {
                try
                {
                    dgvColaboradores.FirstDisplayedScrollingRowIndex =
                        Math.Min(primeraFila, dgvColaboradores.Rows.Count - 1);
                }
                catch (InvalidOperationException) { }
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

        // Devuelve al frente una ventana existente sin perder los cambios escritos.
        private static void ActivarFormularioColaborador(FrmRegistrarColaborador formulario)
        {
            if (formulario == null || formulario.IsDisposed) return;

            if (!formulario.Visible)
                formulario.Show();

            if (formulario.WindowState == FormWindowState.Minimized)
                formulario.WindowState = FormWindowState.Normal;

            formulario.BringToFront();
            formulario.Activate();
        }

        // Busca una ventana de registro o edición según su identificador.
        private static FrmRegistrarColaborador BuscarFormularioColaborador(string identificador)
        {
            foreach (Form ventana in Application.OpenForms)
            {
                if (ventana is FrmRegistrarColaborador formulario &&
                    !formulario.IsDisposed &&
                    string.Equals(formulario.Tag as string, identificador,
                        StringComparison.Ordinal))
                {
                    return formulario;
                }
            }

            return null;
        }

        // BOTÓN ACTUALIZAR: solo una ventana por colaborador.
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!AutorizarAccion("Actualizar colaboradores")) return;

            if (idColaboradorSeleccionado <= 0)
            {
                MessageBox.Show(
                    "Seleccione un colaborador de la tabla para actualizar.",
                    "Advertencia");
                return;
            }

            string identificador = "ACTUALIZAR_COLABORADOR_" + idColaboradorSeleccionado;
            FrmRegistrarColaborador existente = BuscarFormularioColaborador(identificador);

            if (existente != null)
            {
                ActivarFormularioColaborador(existente);
                return;
            }

            FrmRegistrarColaborador frmEditar = new FrmRegistrarColaborador(
                this, 1, idColaboradorSeleccionado);
            frmEditar.Tag = identificador;
            frmEditar.Show();
        }

        private static string SolicitarContrasenaAdministrador()
        {
            using (var dialogo = new Form())
            using (var etiqueta = new Label())
            using (var clave = new TextBox())
            using (var aceptar = new Button())
            using (var cancelar = new Button())
            {
                dialogo.Text = "Confirmación del administrador";
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.MaximizeBox = false;
                dialogo.MinimizeBox = false;
                dialogo.ClientSize = new Size(410, 150);
                etiqueta.Text = "Ingrese su contraseña para eliminar definitivamente:";
                etiqueta.SetBounds(20, 18, 370, 25);
                clave.SetBounds(20, 48, 370, 26);
                clave.UseSystemPasswordChar = true;
                aceptar.Text = "Confirmar";
                aceptar.DialogResult = DialogResult.OK;
                aceptar.SetBounds(208, 99, 88, 30);
                cancelar.Text = "Cancelar";
                cancelar.DialogResult = DialogResult.Cancel;
                cancelar.SetBounds(302, 99, 88, 30);
                dialogo.Controls.AddRange(new Control[] { etiqueta, clave, aceptar, cancelar });
                dialogo.AcceptButton = aceptar;
                dialogo.CancelButton = cancelar;
                return dialogo.ShowDialog() == DialogResult.OK ? clave.Text : null;
            }
        }

        // BOTÓN ELIMINAR: primera vez baja, segunda vez eliminación definitiva.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!AutorizarAccion("Dar de baja colaboradores")) return;
            if (idColaboradorSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un colaborador.", "Advertencia");
                return;
            }

            int id = idColaboradorSeleccionado;
            string nombre = dgvColaboradores.CurrentRow?.Cells[1].Value?.ToString() ?? "Colaborador";
            try
            {
                int estado = ControllerColaboradores.ObtenerEstadoColaborador(id);
                if (estado == 1)
                {
                    if (MessageBox.Show(
                        $"¿Dar de baja a '{nombre}'?\n\n" +
                        "Si tiene una cuenta de usuario, quedará inactiva y se cerrarán sus sesiones registradas.",
                        "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                        != DialogResult.Yes) return;

                    using (var autorizar = new FrmAutorizarEstadoColaborador(nombre, false))
                    {
                        if (autorizar.ShowDialog(this) != DialogResult.OK) return;
                        if (!ControllerColaboradores.DarDeBajaColaborador(id,
                            ControllerLogin.IdUsuario, autorizar.ClaveAdministrador))
                            throw new InvalidOperationException("No fue posible dar de baja al colaborador.");
                    }

                    MessageBox.Show("Colaborador dado de baja correctamente.", "Éxito");
                }
                else if (estado == 2)
                {
                    if (ControllerLogin.IdRol != 1 ||
                        !ControllerPermisos.TengoPermiso("Dar de baja colaboradores"))
                    {
                        MessageBox.Show("Solo un administrador puede eliminar definitivamente.",
                            "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (MessageBox.Show(
                        $"¿Eliminar DEFINITIVAMENTE a '{nombre}'?\n\n" +
                        "Esta acción es irreversible y solo se permitirá si no afecta el historial.",
                        "Eliminación definitiva", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                        != DialogResult.Yes) return;

                    string contrasena = SolicitarContrasenaAdministrador();
                    if (contrasena == null) return;
                    if (!ControllerColaboradores.EliminarColaboradorDefinitivamente(id, ControllerLogin.IdUsuario, contrasena))
                        throw new InvalidOperationException("No fue posible eliminar el colaborador.");

                    MessageBox.Show("Colaborador eliminado definitivamente.", "Éxito");
                }
                else
                {
                    MessageBox.Show("El colaborador ya no existe.", "Aviso");
                    return;
                }
                RefrescarTabla();
                idColaboradorSeleccionado = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se completó la operación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // BOTÓN AGREGAR: reutilizar la ventana abierta.
        private void roundedButton2_Click(object sender, EventArgs e)
        {
            if (!AutorizarAccion("Registrar colaboradores")) return;

            const string identificador = "AGREGAR_COLABORADOR";
            FrmRegistrarColaborador existente = BuscarFormularioColaborador(identificador);

            if (existente != null)
            {
                ActivarFormularioColaborador(existente);
                return;
            }

            FrmRegistrarColaborador frmNuevo = new FrmRegistrarColaborador(this);
            frmNuevo.Tag = identificador;
            frmNuevo.Show();
        }

        // ============================================================
        // BOTÓN GENERAR CURRÍCULUM PDF
        // ============================================================
        private void btnGenerarPdf_Click(object sender, EventArgs e)
        {
            if (!AutorizarAccion("Generar PDF")) return;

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

                DataTable referencias =
                    ControllerColaboradores.ObtenerReferenciasPorColaborador(id);

                DialogResult modalidad = MessageBox.Show(
                    "¿Desea adjuntar diplomas y certificados al currículum Harvard?\n\n" +
                    "Sí: currículum con anexos.\n" +
                    "No: solo currículum.\n" +
                    "Cancelar: volver sin generar.",
                    "Staffly - Generar currículum",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (modalidad == DialogResult.Cancel) return;
                bool incluirAnexos = modalidad == DialogResult.Yes;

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
                            competencias,
                            referencias,
                            incluirAnexos);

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
                    ex.ToString(),
                    "Error detallado al generar PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
