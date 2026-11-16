using Controlador;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Staffly
{
    public sealed partial class FrmMiPerfil : Form
    {
        private int idFormacion, idExperiencia;
        private bool tieneColaborador;
        private DateTime? fechaNacimientoColaborador;
        private bool experienciaAutomaticaSeleccionada;
        private Label lblFinActualidad;
        private readonly ToolTip ayudaExperienciaActual = new ToolTip();
        private bool puedeVincular;
        private bool editorAbierto;
        private readonly bool[] seccionesCargadas = new bool[5];
        private byte[] nuevoDiploma, nuevaFoto;
        private string nombreDiploma, mimeDiploma, mimeFoto;
        private bool cambiarDiploma, cambiarFoto;
        private readonly ErrorProvider errores = new ErrorProvider();
        private readonly ToolTip ayudas = new ToolTip();
        public FrmMiPerfil()
        {
            InitializeComponent();
            ActualizarDocumento();
            PrepararDashboard();
            MejorarInterfaz();
            ConstruirEditorUnificado();
            ConfigurarIndicadorActualidad();
            ConfigurarValidaciones();
            ConfigurarBuscadoresPerfil();
            FormClosed += (s, e) =>
            {
                Image imagen = picFoto.Image;
                picFoto.Image = null;
                if (imagen != null) imagen.Dispose();
                errores.Dispose();
                ayudas.Dispose();
                ayudaExperienciaActual.Dispose();
            };
            Load += (s, e) => Ejecutar(CargarTodo);
            btnGuardarDatos.Click += (s, e) => Ejecutar(GuardarDatos);
            btnFoto.Click += (s, e) => Ejecutar(SeleccionarFoto);
            btnDiploma.Click += (s, e) => Ejecutar(SeleccionarDiploma);
            btnVerDiploma.Click += (s, e) => Ejecutar(VerDiploma);
            gridFormaciones.CellClick += (s, e) => SeleccionarFormacion();
            gridExperiencias.CellClick += (s, e) => SeleccionarExperiencia();
            gridExperiencias.CellFormatting += FormatearExperienciaActual;
            gridExperiencias.DataBindingComplete += (s, e) => ResaltarExperienciaActual();
            gridHabilidades.CellClick += (s, e) => SeleccionarCatalogo("Habilidades");
            gridCompetencias.CellClick += (s, e) => SeleccionarCatalogo("Competencias");
            btnNuevoFormaciones.Click += (s, e) => LimpiarFormacion();
            btnNuevoExperiencias.Click += (s, e) => LimpiarExperiencia();
            btnNuevoHabilidades.Click += (s, e) => LimpiarCatalogo("Habilidades");
            btnNuevoCompetencias.Click += (s, e) => LimpiarCatalogo("Competencias");
            btnGuardarFormaciones.Click += (s, e) => Ejecutar(GuardarFormacion);
            btnGuardarExperiencias.Click += (s, e) => Ejecutar(GuardarExperiencia);
            btnGuardarHabilidades.Click += (s, e) => Ejecutar(() => GuardarCatalogo("Habilidades"));
            btnGuardarCompetencias.Click += (s, e) => Ejecutar(() => GuardarCatalogo("Competencias"));
            btnEliminarFormaciones.Click += (s, e) => Ejecutar(() => Eliminar("Formaciones", idFormacion));
            btnEliminarExperiencias.Click += (s, e) => Ejecutar(() => Eliminar("Experiencias", idExperiencia));
            btnEliminarHabilidades.Click += (s, e) => Ejecutar(() => Eliminar("Habilidades", IdSeleccionado(gridHabilidades)));
            btnEliminarCompetencias.Click += (s, e) => Ejecutar(() => Eliminar("Competencias", IdSeleccionado(gridCompetencias)));
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || Disposing) return;
                foreach (var tipo in new[] { "Formaciones", "Experiencias", "Habilidades", "Competencias" })
                {
                    Grid(tipo).ClearSelection();
                    Grid(tipo).CurrentCell = null;
                }
            }));
        }
        private void Ejecutar(Action accion)
        {
            try { accion(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Staffly · Mi perfil", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void CargarTodo()
        {
            DataTable dt = ControllerMiPerfil.Obtener();
            if (dt.Rows.Count == 0) throw new InvalidOperationException("No se encontró la cuenta.");
            DataRow row = dt.Rows[0];
            tieneColaborador = row["id_colaborador"] != DBNull.Value;
            fechaNacimientoColaborador = row.Table.Columns.Contains("fecha_nacimiento")
                && row["fecha_nacimiento"] != DBNull.Value
                ? (DateTime?)Convert.ToDateTime(row["fecha_nacimiento"])
                : null;
            puedeVincular = string.Equals(Convert.ToString(row["rol"]), "Administrador", StringComparison.OrdinalIgnoreCase);
            txtNombre.Text = Convert.ToString(row["nombre"]);
            txtCorreo.Text = Convert.ToString(row["correo"]);
            txtTelefono.Text = row["telefono"] == DBNull.Value ? "" : Convert.ToString(row["telefono"]);
            txtBio.Text = row["biografia"] == DBNull.Value ? "" : Convert.ToString(row["biografia"]);
            AsignarFoto(null);
            if (row["foto"] != DBNull.Value)
            {
                byte[] bytes = (byte[])row["foto"];
                using (var ms = new MemoryStream(bytes))
                using (var img = Image.FromStream(ms))
                    AsignarFoto(new Bitmap(img));
            }
            lblEstado.Text = tieneColaborador ? "Colaborador vinculado" : "Sin colaborador asociado";
            btnEditarPerfil.Text = tieneColaborador ? "Editar mis datos" : "Vincular colaborador";
            btnEditarPerfil.Enabled = tieneColaborador || puedeVincular;
            btnFormacionCard.Enabled = tieneColaborador;
            btnExperienciaCard.Enabled = tieneColaborador;
            btnHabilidadesCard.Enabled = tieneColaborador;
            btnCompetenciasCard.Enabled = tieneColaborador;
            txtDescripcion.ReadOnly = false;
            txtDescripcion.Enabled = tieneColaborador;
            txtDescripcion.MaxLength = 500;
            ActualizarCabeceraPerfil();
            ActualizarContadores();
        }

        private void VincularColaborador()
        {
            if (!puedeVincular)
                throw new UnauthorizedAccessException("Solicite a un administrador que vincule su cuenta.");
            DataTable disponibles = ControllerMiPerfil.ColaboradoresDisponibles();
            if (disponibles.Rows.Count == 0)
            {
                MessageBox.Show(this, "No hay colaboradores disponibles. Registre uno desde Colaboradores y vuelva a Mi perfil.", "Staffly");
                return;
            }
            using (var dialogo = new Form())
            using (var combo = new ComboBox())
            using (var confirmar = new Button())
            using (var cancelar = new Button())
            using (var descripcion = new Label())
            {
                dialogo.Text = "Vincular mi cuenta";
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.MaximizeBox = false;
                dialogo.MinimizeBox = false;
                dialogo.ClientSize = new Size(500, 185);
                dialogo.Font = Font;
                descripcion.Text = "Seleccione su colaborador. Esta asociación no se podrá cambiar desde Mi perfil.";
                descripcion.SetBounds(20, 18, 460, 42);
                combo.SetBounds(20, 68, 460, 30);
                combo.DropDownStyle = ComboBoxStyle.DropDown;
                combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                combo.AutoCompleteSource = AutoCompleteSource.ListItems;
                ConfigurarComboBuscable(combo);
                combo.DisplayMember = "Nombre";
                combo.ValueMember = "Id";
                combo.DataSource = disponibles;
                combo.SelectedIndex = -1;
                confirmar.Text = "Vincular";
                confirmar.SetBounds(278, 125, 96, 34);
                confirmar.DialogResult = DialogResult.OK;
                cancelar.Text = "Cancelar";
                cancelar.SetBounds(382, 125, 96, 34);
                cancelar.DialogResult = DialogResult.Cancel;
                dialogo.Controls.AddRange(new Control[] { descripcion, combo, confirmar, cancelar });
                dialogo.AcceptButton = confirmar;
                dialogo.CancelButton = cancelar;
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                int id = ObtenerIdCatalogoSeleccionado(combo, "Seleccione un colaborador existente de la lista.");
                if (MessageBox.Show(this, "¿Confirmas vincular definitivamente esta cuenta con el colaborador seleccionado?",
                    "Confirmar vinculación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                ControllerMiPerfil.VincularColaborador(id);
                CargarTodo();
                MessageBox.Show(this, "Colaborador vinculado correctamente.", "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CargarCatalogosDisponibles()
        {
            Vincular(cboHabilidades, ControllerMiPerfil.Catalogo("Habilidades"));
            Vincular(cboCompetencias, ControllerMiPerfil.Catalogo("Competencias"));
            Vincular(cboDominio, ControllerMiPerfil.Catalogo("Dominios"));
            cboTipo.SelectedIndex = 0;
            ConfigurarComboBuscable(cboHabilidades);
            ConfigurarComboBuscable(cboCompetencias);
            ConfigurarComboBuscable(cboDominio);
            MostrarSeleccione(cboHabilidades);
            MostrarSeleccione(cboCompetencias);
            MostrarSeleccione(cboDominio);
        }
        private static void Vincular(ComboBox cbo, DataTable dt)
        { cbo.DisplayMember = "Nombre"; cbo.ValueMember = "Id"; cbo.DataSource = dt; cbo.SelectedIndex = -1; }
        private void Recargar(string tipo)
        {
            DataGridView grid = Grid(tipo); grid.DataSource = ControllerMiPerfil.Listar(tipo);
            if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;
            if (grid.Columns.Contains("IdDominio")) grid.Columns["IdDominio"].Visible = false;
            if (grid.Columns.Contains("IdCatalogo")) grid.Columns["IdCatalogo"].Visible = false;
            if (tipo == "Experiencias" && grid.Columns.Contains("EsAutomatica"))
                grid.Columns["EsAutomatica"].Visible = false;
            ActualizarBadge(tipo, grid.Rows.Count);
            grid.ClearSelection(); grid.CurrentCell = null;
        }
        private DataGridView Grid(string tipo)
        { switch (tipo) { case "Formaciones": return gridFormaciones; case "Experiencias": return gridExperiencias; case "Habilidades": return gridHabilidades; default: return gridCompetencias; } }
        private static int IdSeleccionado(DataGridView grid)
        { return grid.CurrentRow == null || grid.CurrentRow.Cells["Id"].Value == null ? 0 : Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value); }
        private static string Celda(DataGridViewRow row, string campo)
        { var value = row.Cells[campo].Value; return value == null || value == DBNull.Value ? "" : Convert.ToString(value); }
        private static int? Fin(TextBoxBase txt)
        {
            if (txt is MaskedTextBox mascara &&
                mascara.MaskedTextProvider.AssignedEditPositionCount == 0) return null;
            if (string.IsNullOrWhiteSpace(txt.Text)) return null;
            if (!int.TryParse(txt.Text.Trim(), out int anio)) throw new ArgumentException("El año de finalización debe ser numérico.");
            return anio;
        }
        private static int Inicio(TextBoxBase txt)
        { if (!int.TryParse(txt.Text, out int anio)) throw new ArgumentException("Introduzca un año de inicio válido."); return anio; }
        private void GuardarDatos()
        {
            if (!ValidarDatosPersonales()) return;
            ControllerMiPerfil.GuardarDatos(txtNombre.Text, txtCorreo.Text, txtTelefono.Text, txtBio.Text, nuevaFoto, mimeFoto, cambiarFoto);
            cambiarFoto = false; nuevaFoto = null; CargarTodo(); MessageBox.Show(this, "Perfil actualizado.", "Staffly");
        }
        private void AsignarFoto(Image imagen)
        {
            Image anterior = picFoto.Image;
            picFoto.Image = imagen;
            if (anterior != null) anterior.Dispose();
        }

        private void SeleccionarFoto()
        {
            using (var dlg = new OpenFileDialog { Filter = "Imágenes|*.jpg;*.jpeg;*.png" })
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var fi = new FileInfo(dlg.FileName); if (fi.Length > 2 * 1024 * 1024) throw new ArgumentException("La imagen supera 2 MB.");
                    byte[] bytes = File.ReadAllBytes(dlg.FileName);
                    using (var ms = new MemoryStream(bytes)) using (var img = Image.FromStream(ms)) AsignarFoto(new Bitmap(img));
                    nuevaFoto = bytes; mimeFoto = Path.GetExtension(dlg.FileName).ToLowerInvariant() == ".png" ? "image/png" : "image/jpeg"; cambiarFoto = true;
                }
        }
        private void SeleccionarDiploma()
        {
            using (var dlg = new OpenFileDialog { Filter = "Diplomas|*.pdf;*.jpg;*.jpeg;*.png" })
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var fi = new FileInfo(dlg.FileName); if (fi.Length > 5 * 1024 * 1024) throw new ArgumentException("El diploma supera 5 MB.");
                    nuevoDiploma = File.ReadAllBytes(dlg.FileName); nombreDiploma = Path.GetFileName(dlg.FileName);
                    string ext = Path.GetExtension(nombreDiploma).ToLowerInvariant(); mimeDiploma = ext == ".pdf" ? "application/pdf" : ext == ".png" ? "image/png" : "image/jpeg";
                    cambiarDiploma = true; lblArchivo.Text = nombreDiploma + " (pendiente de guardar)"; ActualizarDocumento();
                }
        }
        private void SeleccionarFormacion()
        {
            var row = gridFormaciones.CurrentRow; if (row == null) return;
            idFormacion = IdSeleccionado(gridFormaciones); txtInstitucion.Text = Celda(row, "Institucion"); txtTitulo.Text = Celda(row, "Titulo");
            txtInicioF.Text = Celda(row, "Inicio"); txtFinF.Text = Celda(row, "Fin"); lblArchivo.Text = string.IsNullOrWhiteSpace(Celda(row, "Diploma")) ? "Sin documento adjunto" : Celda(row, "Diploma");
            nuevoDiploma = null; cambiarDiploma = false; ActualizarDocumento();
        }
        private void LimpiarFormacion()
        {
            idFormacion = 0; txtInstitucion.Clear(); txtTitulo.Clear(); txtInicioF.Clear(); txtFinF.Clear();
            nuevoDiploma = null; nombreDiploma = null; mimeDiploma = null; cambiarDiploma = false; lblArchivo.Text = "Sin documento adjunto"; ActualizarDocumento();
            gridFormaciones.ClearSelection(); gridFormaciones.CurrentCell = null;
        }
        private void ActualizarDocumento()
        {
            bool guardado = idFormacion > 0 &&
                !string.IsNullOrWhiteSpace(lblArchivo.Text) &&
                lblArchivo.Text != "Sin documento adjunto" &&
                lblArchivo.Text != "Sin diploma nuevo" &&
                !cambiarDiploma;
            btnVerDiploma.Enabled = guardado;
            btnVerDiploma.Text = "Ver documento";
            btnDiploma.Text = guardado || cambiarDiploma ? "Cambiar archivo" : "Adjuntar diploma";
        }

        private void GuardarFormacion()
        {
            if (!ValidarFormacion()) return;
            ControllerMiPerfil.GuardarFormacion(idFormacion, txtInstitucion.Text, txtTitulo.Text, Inicio(txtInicioF), Fin(txtFinF), nuevoDiploma, nombreDiploma, mimeDiploma, cambiarDiploma);
            Recargar("Formaciones"); LimpiarFormacion(); MessageBox.Show(this, "Formación guardada.", "Staffly");
        }
        private void VerDiploma()
        {
            if (idFormacion <= 0)
                throw new InvalidOperationException("Seleccione una formación guardada para ver su diploma.");

            string nombre;
            byte[] contenido = ControllerMiPerfil.ObtenerDiploma(idFormacion, out nombre);
            if (contenido == null || contenido.Length == 0)
                throw new InvalidOperationException("La formación seleccionada no tiene un diploma guardado.");

            string extension = Path.GetExtension(nombre ?? "").ToLowerInvariant();
            if (extension != ".pdf" && extension != ".png" &&
                extension != ".jpg" && extension != ".jpeg")
                throw new InvalidOperationException("Solo se pueden abrir diplomas PDF, PNG o JPG.");

            // Igual que Registrar Colaboradores: abrir con la aplicación predeterminada.
            // El archivo temporal permanece disponible mientras el visor lo utiliza.
            string rutaTemporal = Path.Combine(
                Path.GetTempPath(),
                "Staffly_Diploma_" + Guid.NewGuid().ToString("N") + extension);

            File.WriteAllBytes(rutaTemporal, contenido);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(rutaTemporal)
            {
                UseShellExecute = true
            });
        }
        private static bool EsExperienciaAutomatica(DataGridViewRow fila)
        {
            if (fila == null || !fila.DataGridView.Columns.Contains("EsAutomatica")) return false;
            object valor = fila.Cells["EsAutomatica"].Value;
            return valor != null && valor != DBNull.Value && Convert.ToBoolean(valor);
        }

        private void FormatearExperienciaActual(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string columna = gridExperiencias.Columns[e.ColumnIndex].Name;
            if (columna == "Fin" && (e.Value == null || e.Value == DBNull.Value))
            {
                e.Value = "Actualidad";
                e.FormattingApplied = true;
            }
            else if (columna == "Cargo" && EsExperienciaAutomatica(gridExperiencias.Rows[e.RowIndex]))
            {
                e.Value = Convert.ToString(e.Value) + "  ·  Actual";
                e.FormattingApplied = true;
            }
        }

        private void ResaltarExperienciaActual()
        {
            foreach (DataGridViewRow fila in gridExperiencias.Rows)
            {
                if (!EsExperienciaAutomatica(fila)) continue;
                fila.DefaultCellStyle.BackColor = Color.FromArgb(245, 241, 229);
                fila.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 227, 206);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(60, 65, 60);
            }
        }

        // El año de finalización es una máscara de cuatro dígitos.
        // Para el puesto automático se superpone una etiqueta visual;
        // no se escribe texto en el campo ni se modifica la base de datos.
        private void ConfigurarIndicadorActualidad()
        {
            if (lblFinActualidad != null || txtFinE.Parent == null) return;

            lblFinActualidad = new Label
            {
                Name = "lblFinActualidad",
                Text = "●  Actualidad",
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(45, 105, 72),
                BackColor = Color.FromArgb(245, 241, 229),
                Font = txtFinE.Font,
                Padding = new Padding(10, 0, 0, 0),
                AutoSize = false,
                Visible = false,
                TabStop = false
            };

            Control contenedor = txtFinE.Parent;
            if (contenedor is TableLayoutPanel tabla)
            {
                TableLayoutPanelCellPosition celda = tabla.GetCellPosition(txtFinE);
                tabla.Controls.Add(lblFinActualidad, celda.Column, celda.Row);
                lblFinActualidad.Dock = txtFinE.Dock;
                lblFinActualidad.Margin = txtFinE.Margin;
                lblFinActualidad.Anchor = txtFinE.Anchor;
            }
            else
            {
                contenedor.Controls.Add(lblFinActualidad);
                lblFinActualidad.Anchor = txtFinE.Anchor;
            }

            ActualizarPosicionActualidad();
            txtFinE.LocationChanged += (s, e) => ActualizarPosicionActualidad();
            txtFinE.SizeChanged += (s, e) => ActualizarPosicionActualidad();
            contenedor.Resize += (s, e) => ActualizarPosicionActualidad();
            ayudas.SetToolTip(lblFinActualidad,
                "El colaborador sigue trabajando en este puesto. La fecha final no se ha registrado.");
        }

        private void ActualizarPosicionActualidad()
        {
            if (lblFinActualidad == null || lblFinActualidad.IsDisposed) return;
            lblFinActualidad.Bounds = txtFinE.Bounds;
            if (experienciaAutomaticaSeleccionada)
                lblFinActualidad.BringToFront();
        }

        private void BloquearExperienciaAutomatica(bool bloquear)
        {
            experienciaAutomaticaSeleccionada = bloquear;
            foreach (Control campo in new Control[] { txtCargo, txtEntidad, txtInicioE, txtFinE })
            {
                if (campo is TextBoxBase texto) texto.ReadOnly = bloquear;
                campo.BackColor = bloquear ? Color.FromArgb(245, 241, 229) : Color.White;
            }
            // Mantener la máscara numérica intacta; la etiqueta es solo visual.
            if (lblFinActualidad != null)
            {
                lblFinActualidad.Visible = bloquear;
                if (bloquear)
                {
                    ActualizarPosicionActualidad();
                    lblFinActualidad.BringToFront();
                }
            }
            // El puesto actual conserva sus datos automáticos, pero admite descripción.
            txtDescripcion.ReadOnly = false;
            txtDescripcion.Enabled = tieneColaborador;
            txtDescripcion.BackColor = Color.White;
            btnGuardarExperiencias.Enabled = tieneColaborador;
            btnEliminarExperiencias.Enabled = !bloquear;
            ayudaExperienciaActual.SetToolTip(btnGuardarExperiencias,
                bloquear ? "Guardar solamente la descripción del puesto actual." : "Guardar experiencia");
            ayudaExperienciaActual.SetToolTip(btnEliminarExperiencias,
                bloquear ? "La experiencia del cargo actual no se puede eliminar aquí." : "Eliminar experiencia");
        }

        private void SeleccionarExperiencia()
        {
            var row = gridExperiencias.CurrentRow;
            if (row == null) return;
            idExperiencia = IdSeleccionado(gridExperiencias);
            txtCargo.Text = Celda(row, "Cargo");
            txtEntidad.Text = Celda(row, "Entidad");
            txtInicioE.Text = Celda(row, "Inicio");
            txtFinE.Text = Celda(row, "Fin");
            txtDescripcion.Text = Celda(row, "Descripcion");
            bool esAutomatica = EsExperienciaAutomatica(row);
            BloquearExperienciaAutomatica(esAutomatica);
            if (esAutomatica)
                ayudaExperienciaActual.SetToolTip(txtFinE,
                    "Actualidad: el colaborador continúa trabajando en este puesto.");
        }
        private void LimpiarExperiencia()
        {
            idExperiencia = 0;
            BloquearExperienciaAutomatica(false);
            txtCargo.Clear(); txtEntidad.Clear(); txtInicioE.Clear(); txtFinE.Clear(); txtDescripcion.Clear();
            gridExperiencias.ClearSelection(); gridExperiencias.CurrentCell = null;
        }
        private void GuardarExperiencia()
        {
            if (experienciaAutomaticaSeleccionada)
            {
                errores.Clear();
                if (idExperiencia <= 0)
                    throw new InvalidOperationException("Seleccione una experiencia guardada.");
                if (txtDescripcion.Text.Trim().Length > 500)
                {
                    Error(txtDescripcion, "La descripción admite un máximo de 500 caracteres.");
                    return;
                }
                ControllerMiPerfil.GuardarDescripcionExperiencia(idExperiencia, txtDescripcion.Text);
                Recargar("Experiencias");
                LimpiarExperiencia();
                MessageBox.Show(this, "Descripción del puesto actualizada.", "Staffly");
                return;
            }
            if (!ValidarExperiencia()) return;
            ControllerMiPerfil.GuardarExperiencia(idExperiencia, txtCargo.Text, txtEntidad.Text,
                Inicio(txtInicioE), Fin(txtFinE), txtDescripcion.Text);
            Recargar("Experiencias"); LimpiarExperiencia();
            MessageBox.Show(this, "Experiencia guardada.", "Staffly");
        }
        private void SeleccionarCatalogo(string tipo)
        {
            var row = Grid(tipo).CurrentRow; if (row == null) return;
            int id = Convert.ToInt32(row.Cells["IdCatalogo"].Value); ComboBox cbo = tipo == "Habilidades" ? cboHabilidades : cboCompetencias; cbo.SelectedValue = id;
            if (tipo == "Habilidades") cboTipo.SelectedItem = Celda(row, "Tipo");
            else if (row.Cells["IdDominio"].Value != DBNull.Value) cboDominio.SelectedValue = Convert.ToInt32(row.Cells["IdDominio"].Value);
        }
        private void LimpiarCatalogo(string tipo)
        {
            ComboBox cbo = tipo == "Habilidades" ? cboHabilidades : cboCompetencias;
            MostrarSeleccione(cbo);
            if (tipo == "Habilidades") cboTipo.SelectedIndex = 0;
            else MostrarSeleccione(cboDominio);
            Grid(tipo).ClearSelection();
            Grid(tipo).CurrentCell = null;
        }
        // Coincidencia compatible con Registrar Colaboradores: sin distinguir
        // mayúsculas, tildes ni espacios repetidos. Solo se guardan IDs reales.
        private static string NormalizarBusqueda(string valor)
        {
            string limpio = Regex.Replace((valor ?? "").Trim(), @"\s+", " ");
            string descompuesto = limpio.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in descompuesto)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(char.ToUpperInvariant(c));
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static DataRow BuscarFilaCombo(ComboBox combo, string texto)
        {
            if (!(combo.DataSource is DataTable tabla) || EsTextoSeleccione(texto)) return null;
            string buscado = NormalizarBusqueda(texto);
            foreach (DataRow fila in tabla.Rows)
            {
                if (fila["Id"] == DBNull.Value || Convert.ToInt32(fila["Id"]) <= 0) continue;
                if (NormalizarBusqueda(Convert.ToString(fila["Nombre"])) == buscado)
                    return fila;
            }
            return null;
        }

        private static int ObtenerIdCatalogoSeleccionado(ComboBox combo, string mensaje)
        {
            DataRow fila = BuscarFilaCombo(combo, combo.Text);
            if (fila != null)
            {
                int id = Convert.ToInt32(fila["Id"]);
                combo.SelectedValue = id;
                return id;
            }
            combo.Focus();
            throw new ArgumentException(mensaje);
        }

        private void ConfigurarBuscadoresPerfil()
        {
            // Los catálogos se enlazan al entrar en su sección.
            // Este método instala la experiencia de búsqueda también en el diálogo de vinculación.
            ayudas.SetToolTip(cboHabilidades, "Busque una habilidad o escriba una nueva y pulse Guardar.");
            ayudas.SetToolTip(cboCompetencias, "Busque una competencia o escriba una nueva y pulse Guardar.");
            ayudas.SetToolTip(cboDominio, "Escribe para buscar un nivel de dominio existente.");
        }

        // El texto es una indicación visual; nunca es una opción del catálogo.
        private static void MostrarSeleccione(ComboBox combo)
        {
            combo.SelectedIndex = -1;
            combo.Text = "Seleccione...";
            combo.ForeColor = Color.Gray;
        }

        private static bool EsTextoSeleccione(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ||
                   string.Equals(texto.Trim(), "Seleccione...", StringComparison.OrdinalIgnoreCase);
        }

        private void ConfigurarComboBuscable(ComboBox combo)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDown;
            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            combo.AutoCompleteSource = AutoCompleteSource.ListItems;
            combo.MaxDropDownItems = 12;
            combo.Enter -= QuitarSeleccioneAlEntrar;
            combo.Enter += QuitarSeleccioneAlEntrar;
            combo.TextChanged -= ActualizarColorCombo;
            combo.TextChanged += ActualizarColorCombo;
            combo.Leave -= ValidarComboAlSalir;
            combo.Leave += ValidarComboAlSalir;
        }

        private void QuitarSeleccioneAlEntrar(object sender, EventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            if (combo != null && EsTextoSeleccione(combo.Text))
            {
                combo.Text = "";
                combo.ForeColor = Color.Black;
            }
        }

        private void ActualizarColorCombo(object sender, EventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            if (combo != null)
                combo.ForeColor = EsTextoSeleccione(combo.Text) ? Color.Gray : Color.Black;
        }

        private void ValidarComboAlSalir(object sender, EventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            if (combo == null || combo.IsDisposed || combo.DataSource == null) return;
            string escrito = (combo.Text ?? "").Trim();
            if (EsTextoSeleccione(escrito))
            {
                MostrarSeleccione(combo);
                errores.SetError(combo, "");
                return;
            }
            DataRow fila = BuscarFilaCombo(combo, escrito);
            if (fila != null)
            {
                combo.SelectedValue = Convert.ToInt32(fila["Id"]);
                errores.SetError(combo, "");
            }
            else
            {
                combo.SelectedIndex = -1;
                combo.Text = escrito;

                if (combo == cboHabilidades || combo == cboCompetencias)
                    errores.SetError(combo, ""); // Se ofrecerá crear al pulsar Guardar.
                else
                    errores.SetError(combo, "Seleccione una opción existente del catálogo.");
            }

            combo.SelectionStart = combo.Text.Length;
            combo.SelectionLength = 0;
        }

        private void GuardarCatalogo(string tipo)
        {
            ComboBox cbo = tipo == "Habilidades" ? cboHabilidades : cboCompetencias;
            string escrito = Regex.Replace((cbo.Text ?? "").Trim(), @"\s+", " ");
            if (EsTextoSeleccione(escrito))
            {
                Error(cbo, "Escriba o seleccione una " + (tipo == "Habilidades" ? "habilidad." : "competencia."));
                return;
            }
            string clasificacion = Convert.ToString(cboTipo.SelectedItem);
            if (tipo == "Habilidades" && clasificacion != "Blanda" && clasificacion != "Tecnica")
            {
                Error(cboTipo, "Seleccione un tipo de habilidad.");
                return;
            }
            int dominio = tipo == "Competencias"
                ? ObtenerIdCatalogoSeleccionado(cboDominio, "Seleccione un nivel de dominio válido.")
                : 0;
            DataRow existente = BuscarFilaCombo(cbo, escrito);
            int idCatalogo;
            if (existente != null)
            {
                idCatalogo = Convert.ToInt32(existente["Id"]);
            }
            else
            {
                if (escrito.Length < 2 || escrito.Length > 100 ||
                    !Regex.IsMatch(escrito, @"^[\p{L}\p{N}][\p{L}\p{N} .,'()&/+\-#]*$"))
                {
                    Error(cbo, "El nombre debe tener entre 2 y 100 caracteres y usar caracteres válidos.");
                    return;
                }
                string singular = tipo == "Habilidades" ? "habilidad" : "competencia";
                if (MessageBox.Show(this,
                    "La " + singular + " «" + escrito + "» no existe. ¿Desea agregarla al catálogo general?",
                    "Crear nueva " + singular, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                idCatalogo = ControllerMiPerfil.CrearElementoCatalogo(tipo, escrito);
                // Actualizar solo el catálogo afectado, conservando el resto del formulario.
                Vincular(cbo, ControllerMiPerfil.Catalogo(tipo));
                cbo.SelectedValue = idCatalogo;
            }
            ControllerMiPerfil.GuardarCatalogo(tipo, idCatalogo, clasificacion, dominio);
            Recargar(tipo); LimpiarCatalogo(tipo); MessageBox.Show(this, "Registro guardado.", "Staffly");
        }
        private void Eliminar(string tipo, int id)
        {
            if (id <= 0) throw new InvalidOperationException("Seleccione un registro para eliminar.");
            if (tipo == "Experiencias" && experienciaAutomaticaSeleccionada)
                throw new InvalidOperationException("La experiencia automática no se puede eliminar desde Mi perfil.");
            if (MessageBox.Show(this, "¿Eliminar este registro de su perfil?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            ControllerMiPerfil.Eliminar(tipo, id); Recargar(tipo);
            if (tipo == "Formaciones") LimpiarFormacion(); else if (tipo == "Experiencias") LimpiarExperiencia(); else LimpiarCatalogo(tipo);
        }

        private void ConfigurarValidaciones()
        {
            errores.ContainerControl = this;
            errores.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            ayudas.SetToolTip(txtTelefono, "8 dígitos. Debe comenzar con 2, 6 o 7.");
            ayudas.SetToolTip(txtFinE, "Obligatorio para experiencias manuales. El puesto actual se gestiona automáticamente.");
            ayudas.SetToolTip(txtFinF, "Escribe 4 dígitos. La formación debe tener un año de finalización.");
            ayudas.SetToolTip(txtInicioF, "Año de cuatro dígitos (1950 hasta el año actual).");
            ayudas.SetToolTip(txtInicioE, "Año de cuatro dígitos (1950 hasta el año actual).");
            txtTelefono.MaskInputRejected += (s, e) => errores.SetError(txtTelefono, "Ingrese únicamente 8 dígitos.");
            txtBio.TextChanged += (s, e) => ActualizarContadores();
            txtDescripcion.TextChanged += (s, e) => ActualizarContadores();
            foreach (TextBoxBase campo in new TextBoxBase[] { txtNombre, txtCorreo, txtInstitucion, txtTitulo, txtInicioF, txtFinF, txtCargo, txtEntidad, txtInicioE, txtFinE, txtDescripcion })
                campo.TextChanged += (s, e) => errores.SetError(campo, "");
        }

        private void ActualizarContadores()
        {
            if (lblContadorObjetivo != null) lblContadorObjetivo.Text = txtBio.TextLength + "/300";
            if (lblContadorDescripcion != null) lblContadorDescripcion.Text = txtDescripcion.TextLength + "/500";
            ayudas.SetToolTip(txtBio, "Objetivo profesional: " + txtBio.TextLength + "/300 caracteres");
            ayudas.SetToolTip(txtDescripcion, "Descripción: " + txtDescripcion.TextLength + "/500 caracteres");
        }

        private void ActualizarBadge(string tipo, int cantidad)
        {
            Label badge = tipo == "Formaciones" ? badgeFormacion : tipo == "Experiencias" ? badgeExperiencia :
                tipo == "Habilidades" ? badgeHabilidades : badgeCompetencias;
            if (badge != null) badge.Text = cantidad == 1 ? "1 registro" : cantidad + " registros";
        }


        private bool Error(Control control, string mensaje)
        {
            errores.SetError(control, mensaje);
            control.Focus();
            MessageBox.Show(this, mensaje, "Revisa los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool ValidarDatosPersonales()
        {
            errores.Clear();
            string nombre = txtNombre.Text.Trim();
            if (nombre.Length < 3 || nombre.Length > 100 ||
                !Regex.IsMatch(nombre, @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$"))
                return Error(txtNombre, "El nombre debe tener de 3 a 100 caracteres y solo letras, espacios, apóstrofes o guiones.");
            string correo = txtCorreo.Text.Trim();
            if (correo.Length > 120 || !Regex.IsMatch(correo, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return Error(txtCorreo, "Introduce un correo electrónico válido (máximo 120 caracteres).");
            if (!txtTelefono.MaskCompleted || !Regex.IsMatch(txtTelefono.Text.Trim(), @"^[267]\d{3}-\d{4}$"))
                return Error(txtTelefono, "El teléfono debe tener formato 7000-0000 y comenzar con 2, 6 o 7.");
            if (txtBio.Text.Trim().Length > 300)
                return Error(txtBio, "El objetivo profesional admite un máximo de 300 caracteres.");
            return true;
        }

        private bool ValidarAnios(TextBoxBase inicio, TextBoxBase fin, bool obligatorio)
        {
            int anioActual = DateTime.Today.Year;
            if ((inicio is MaskedTextBox mascaraInicio && !mascaraInicio.MaskCompleted) ||
                !int.TryParse(inicio.Text.Trim(), out int anio) ||
                anio < 1950 || anio > anioActual)
                return Error(inicio, "El año de inicio es obligatorio y debe estar entre 1950 y " + anioActual + ".");

            if (fechaNacimientoColaborador.HasValue &&
                anio < fechaNacimientoColaborador.Value.Year)
                return Error(inicio, "El año de inicio no puede ser anterior al nacimiento del colaborador (" +
                    fechaNacimientoColaborador.Value.Year + ").");

            // Una máscara vacía puede contener caracteres de relleno como ____.
            bool finVacio = fin is MaskedTextBox mascaraFinVacia
                ? mascaraFinVacia.MaskedTextProvider.AssignedEditPositionCount == 0
                : string.IsNullOrWhiteSpace(fin.Text);
            if (finVacio)
                return obligatorio ? Error(fin, "El año de finalización es obligatorio.") : true;

            if (fin is MaskedTextBox mascaraFin && !mascaraFin.MaskCompleted)
                return Error(fin, "Complete los cuatro dígitos del año de finalización.");

            if (!int.TryParse(fin.Text.Trim(), out int anioFin) ||
                anioFin < anio || anioFin > anioActual)
                return Error(fin, "El año de finalización debe estar entre " + anio + " y " + anioActual + ".");
            return true;
        }

        private bool ValidarFormacion()
        {
            errores.Clear();
            if (txtInstitucion.Text.Trim().Length < 2 || txtInstitucion.Text.Trim().Length > 120)
                return Error(txtInstitucion, "La institución debe tener de 2 a 120 caracteres.");
            if (txtTitulo.Text.Trim().Length < 2 || txtTitulo.Text.Trim().Length > 120)
                return Error(txtTitulo, "El título debe tener de 2 a 120 caracteres.");
            return ValidarAnios(txtInicioF, txtFinF, true);
        }

        private bool ValidarExperiencia()
        {
            errores.Clear();
            if (txtCargo.Text.Trim().Length < 2 || txtCargo.Text.Trim().Length > 80)
                return Error(txtCargo, "El cargo debe tener de 2 a 80 caracteres.");
            if (txtEntidad.Text.Trim().Length < 2 || txtEntidad.Text.Trim().Length > 120)
                return Error(txtEntidad, "La entidad debe tener de 2 a 120 caracteres.");
            if (txtDescripcion.Text.Trim().Length > 500)
                return Error(txtDescripcion, "La descripción admite un máximo de 500 caracteres.");
            return ValidarAnios(txtInicioE, txtFinE, true);
        }

        private void PrepararDashboard()
        {
            btnEditarPerfil.Click += (s, e) => Ejecutar(() => { if (tieneColaborador) AbrirSeccion(0); else VincularColaborador(); });
            btnFormacionCard.Click += (s, e) => AbrirSeccion(1);
            btnExperienciaCard.Click += (s, e) => AbrirSeccion(2);
            btnHabilidadesCard.Click += (s, e) => AbrirSeccion(3);
            btnCompetenciasCard.Click += (s, e) => AbrirSeccion(4);
            btnVolverPerfil.Click += (s, e) => MostrarDashboard();
            MostrarDashboard();
        }

        private void AbrirSeccion(int indice)
        {
            if (!tieneColaborador)
            {
                MessageBox.Show(this, "Vincule primero un colaborador a su cuenta.", "Staffly");
                return;
            }
            if (indice > 0 && !seccionesCargadas[indice])
            {
                try
                {
                    if (indice == 3 || indice == 4)
                        CargarCatalogosDisponibles();
                    string tipo = indice == 1 ? "Formaciones" :
                                  indice == 2 ? "Experiencias" :
                                  indice == 3 ? "Habilidades" : "Competencias";
                    Recargar(tipo);
                    if (indice == 1) LimpiarFormacion();
                    else if (indice == 2) LimpiarExperiencia();
                    else LimpiarCatalogo(tipo);
                    seccionesCargadas[indice] = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Staffly · Mi perfil",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            tabs.SelectedIndex = indice;
            if (editorUnificado != null)
                editorUnificado.Visible = true;
            tituloEditor.Text = new[] { "Datos personales", "Formación académica",
                "Experiencia laboral", "Mis habilidades", "Mis competencias" }[indice];
            dashboard.Visible = false;
            panelEditor.Visible = true;
            panelEditor.BringToFront();
            editorAbierto = true;
        }

        private void LimpiarSeccionActual()
        {
            errores.Clear();
            switch (tabs.SelectedIndex)
            {
                case 0:
                    nuevaFoto = null;
                    mimeFoto = null;
                    cambiarFoto = false;
                    CargarTodo(); // Recupera los valores guardados, sin borrar datos de SQL.
                    break;
                case 1:
                    LimpiarFormacion();
                    break;
                case 2:
                    LimpiarExperiencia();
                    break;
                case 3:
                    LimpiarCatalogo("Habilidades");
                    break;
                case 4:
                    LimpiarCatalogo("Competencias");
                    break;
            }
            errores.Clear();
        }

        private void MostrarDashboard()
        {
            // No limpiar durante la construcción inicial del formulario.
            if (editorAbierto)
            {
                LimpiarSeccionActual();
                editorAbierto = false;
            }
            panelEditor.Visible = false;
            dashboard.Visible = true;
            dashboard.BringToFront();
            dashboard.AutoScrollPosition = new System.Drawing.Point(0, 0);
        }

        private void ActualizarCabeceraPerfil()
        {
            string nombre = txtNombre.Text.Trim();
            lblNombrePerfil.Text = string.IsNullOrWhiteSpace(nombre) ? "Mi perfil" : nombre;
            lblCorreoPerfil.Text = txtCorreo.Text.Trim();
            string[] palabras = nombre.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string iniciales = palabras.Length == 0 ? "MP" :
                palabras.Length == 1 ? palabras[0].Substring(0, 1).ToUpperInvariant() :
                (palabras[0].Substring(0, 1) + palabras[palabras.Length - 1].Substring(0, 1)).ToUpperInvariant();
            lblAvatar.Text = iniciales;
        }
        private Panel editorUnificado;
        private readonly Color fondoTarjetaPerfil = Color.FromArgb(255, 254, 250);
        private readonly Color bordeTarjetaPerfil = Color.FromArgb(233, 228, 216);

        // Se reutilizan los controles originales: no se duplican eventos ni lógica de guardado.
        private void ConstruirEditorUnificado()
        {
            editorUnificado = new Panel
            {
                Name = "pnlEditorUnificado",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                AutoScrollMinSize = new Size(1080, 1160)
            };
            layoutEditor.Controls.Remove(tabs);
            layoutEditor.Controls.Add(editorUnificado, 0, 1);
            // Mantener las páginas vivas y los índices para la lógica existente.
            tabs.Visible = false;
            panelEditor.Controls.Add(tabs);

            var columnas = new TableLayoutPanel
            {
                Name = "tlpColumnasMiPerfil",
                ColumnCount = 3,
                RowCount = 1,
                MinimumSize = new Size(1080, 1160),
                Dock = DockStyle.Top,
                Height = 1160,
                Padding = new Padding(22, 14, 22, 18),
                BackColor = Color.White
            };
            columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
            columnas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editorUnificado.Controls.Add(columnas);

            var izquierda = CrearColumnaPerfil();
            var centro = CrearColumnaPerfil();
            var derecha = CrearColumnaPerfil();
            columnas.Controls.Add(izquierda, 0, 0);
            columnas.Controls.Add(centro, 1, 0);
            columnas.Controls.Add(derecha, 2, 0);

            AgregarTarjetaPerfil(izquierda, 0, "Información personal", 100F);
            AgregarTarjetaPerfil(centro, 1, "Formación académica", 50F);
            AgregarTarjetaPerfil(centro, 2, "Experiencia profesional", 50F);
            AgregarTarjetaPerfil(derecha, 3, "Habilidades", 50F);
            AgregarTarjetaPerfil(derecha, 4, "Competencias", 50F);

            editorUnificado.Resize += (s, e) =>
            {
                int ancho = Math.Max(1080, editorUnificado.ClientSize.Width - 18);
                columnas.Width = ancho;
            };
        }

        private static TableLayoutPanel CrearColumnaPerfil()
        {
            return new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 0,
                BackColor = Color.White,
                Margin = new Padding(7, 0, 7, 0),
                Padding = new Padding(0)
            };
        }

        private void AgregarTarjetaPerfil(TableLayoutPanel columna, int indice, string titulo, float porcentaje)
        {
            var tarjeta = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = fondoTarjetaPerfil,
                Margin = new Padding(0, 0, 0, 14),
                Padding = new Padding(13, 12, 13, 12)
            };
            tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tarjeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tarjeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tarjeta.Paint += (s, e) =>
            {
                using (var lapiz = new Pen(bordeTarjetaPerfil))
                    e.Graphics.DrawRectangle(lapiz, 0, 0, tarjeta.Width - 1, tarjeta.Height - 1);
            };
            var encabezado = new Label
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 34, 34),
                TextAlign = ContentAlignment.MiddleLeft
            };
            tarjeta.Controls.Add(encabezado, 0, 0);

            var contenido = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = fondoTarjetaPerfil,
                Margin = new Padding(0)
            };
            // Mover únicamente los controles visuales de cada página; se preservan
            // sus instancias, enlaces a datos y controladores de eventos.
            TabPage pagina = tabs.TabPages[indice];
            Control[] controles = pagina.Controls.Cast<Control>().ToArray();
            foreach (Control control in controles)
            {
                pagina.Controls.Remove(control);
                control.Dock = DockStyle.Top;
                control.MinimumSize = new Size(0, Math.Max(control.Height, indice == 0 ? 650 : 430));
                contenido.Controls.Add(control);
                control.BringToFront();
            }
            tarjeta.Controls.Add(contenido, 0, 1);
            columna.RowStyles.Add(new RowStyle(SizeType.Percent, porcentaje));
            columna.RowCount++;
            columna.Controls.Add(tarjeta, 0, columna.RowCount - 1);
        }

    }
}
