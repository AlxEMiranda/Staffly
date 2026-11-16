
using Controlador;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmRegistrarColaborador : Form
    {
        // Referencia al formulario padre
        private FrmColaboradores formularioPadre;

        // Variable para controlar el modo (0=Crear, 1=Editar)
        private int modoEdicion = 0;
        private int idColaboradorActual = 0;

        private readonly List<dynamic> listaFormaciones = new();
        private readonly List<dynamic> listaExperiencias = new();
        private readonly List<HabilidadAdjunta> listaHabilidades = new();
        private byte[] diplomaPendiente;
        private string diplomaNombrePendiente, diplomaMimePendiente;
        private byte[] certificadoPendiente;
        private string certificadoNombrePendiente, certificadoMimePendiente;
        private sealed class HabilidadAdjunta { public string Nombre { get; set; } public string Tipo { get; set; } public string Archivo { get; set; } public string Mime { get; set; } public byte[] Contenido { get; set; } }
        private readonly List<dynamic> listaCompetencias = new();
        private readonly List<dynamic> listaReferencias = new();

        private int estadoSeleccionado = 1;
        private int dominioSeleccionado = 2;
        private int tipoRefSeleccionado = 1;
        private byte[] fotoBytes = null;
        private int? anioIngresoActual = null;
        // Referencia exclusiva a la experiencia agregada automáticamente.
        private object experienciaAutomatica = null;

        // -1 indica que el botón Agregar creará un registro nuevo.
        private int editFormacion = -1, editExperiencia = -1, editHabilidad = -1;
        private int editCompetencia = -1, editReferencia = -1;

        // Formulario para registrar un colaborador.
        public FrmRegistrarColaborador(FrmColaboradores padre)
        {
            InitializeComponent();
            ShowInTaskbar = true;
            formularioPadre = padre;
            InicializarFormulario();
            ConfigurarMascarasAnio();
        }

        // Formulario para editar un colaborador existente.
        public FrmRegistrarColaborador(FrmColaboradores padre, int modo, int idColaborador)
        {
            InitializeComponent();
            ShowInTaskbar = true;
            // Diagnóstico persistente: consultar en %TEMP%\Staffly_VisorDiploma.log
            FormClosing += (sender, args) => RegistrarDiagnosticoVisor("FormClosing: " + args.CloseReason);
            FormClosed += (sender, args) => RegistrarDiagnosticoVisor("FormClosed: " + args.CloseReason);
            VisibleChanged += (sender, args) => RegistrarDiagnosticoVisor("VisibleChanged: " + Visible);
            Deactivate += (sender, args) => RegistrarDiagnosticoVisor("Deactivate");
            Activated += (sender, args) => RegistrarDiagnosticoVisor("Activated");
            formularioPadre = padre;
            modoEdicion = modo;
            idColaboradorActual = idColaborador;
            InicializarFormulario();
            ConfigurarMascarasAnio();

            if (modoEdicion == 1)
                CargarDatosColaborador(idColaborador);
        }

        private Button btnTipoBlanda;
        private Button btnTipoTecnica;

        private void ConfigurarControlesStaffly15()
        {
            // Reorganizar las fechas inmediatamente después del correo, sin tocar
            // el orden ni los nombres de los demás controles del formulario.
            tlpContacto.SuspendLayout();
            try
            {
                int filaCorreo = tlpContacto.GetRow(pnlCampoEmail);
                int insertar = filaCorreo + 1;
                foreach (Control control in tlpContacto.Controls.Cast<Control>().ToArray())
                    if (tlpContacto.GetRow(control) >= insertar)
                        tlpContacto.SetRow(control, tlpContacto.GetRow(control) + 4);

                tlpContacto.RowStyles.Insert(insertar, new RowStyle(SizeType.Absolute, 22F));
                tlpContacto.RowStyles.Insert(insertar + 1, new RowStyle(SizeType.Absolute, 50F));
                tlpContacto.RowStyles.Insert(insertar + 2, new RowStyle(SizeType.Absolute, 22F));
                tlpContacto.RowStyles.Insert(insertar + 3, new RowStyle(SizeType.Absolute, 50F));
                tlpContacto.RowCount += 4;

                AgregarFechaStaffly(insertar, "Fecha de nacimiento *",
                    out dtpFechaNacimiento, "dtpFechaNacimiento");
                AgregarFechaStaffly(insertar + 2, "Inicio laboral *",
                    out dtpFechaInicioLaboral, "dtpFechaInicioLaboral");
                ConfigurarLimitesFechas();

                // La tarjeta debe crecer para que las fechas no reduzcan el objetivo.
                tlpCuerpo.MinimumSize = new Size(tlpCuerpo.MinimumSize.Width, 1180);
                pnlScrollCuerpo.AutoScrollMinSize = new Size(1040, 1180);
            }
            finally { tlpContacto.ResumeLayout(true); }

            // Se conserva el ComboBox como estado interno para no cambiar el
            // guardado/edición existente, pero el usuario ve botones segmentados.
            cboTipoHabilidad = new ComboBox
            {
                Name = "cboTipoHabilidad",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Visible = false
            };
            cboTipoHabilidad.Items.AddRange(new object[] { "Blanda", "Tecnica" });
            cboTipoHabilidad.SelectedIndex = 0;

            var opciones = new TableLayoutPanel
            {
                Name = "tlpTipoHabilidad",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 3, 0, 3),
                BackColor = Color.FromArgb(238, 234, 224)
            };
            opciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            opciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnTipoBlanda = CrearBotonTipoHabilidad("Blanda", "Blanda");
            btnTipoTecnica = CrearBotonTipoHabilidad("Técnica", "Tecnica");
            opciones.Controls.Add(btnTipoBlanda, 0, 0);
            opciones.Controls.Add(btnTipoTecnica, 1, 0);
            cboTipoHabilidad.SelectedIndexChanged += (s, e) => ActualizarBotonesTipoHabilidad();
            ActualizarBotonesTipoHabilidad();

            btnAdjuntarCertificado = new Button
            {
                Name = "btnAdjuntarCertificado",
                Text = "Adjuntar certificado (opcional)",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 0, 3),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 242, 234),
                ForeColor = Color.FromArgb(75, 75, 75),
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F)
            };
            btnAdjuntarCertificado.FlatAppearance.BorderSize = 0;
            btnAdjuntarCertificado.Click += (sender, e) => SeleccionarDocumento(false);

            tlpHabilidades.SuspendLayout();
            try
            {
                tlpHabilidades.RowStyles.Clear();
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                tlpHabilidades.RowCount = 6;
                tlpHabilidades.SetRow(flpHabilidades, 5);
                var etiqueta = new Label
                {
                    Text = "Tipo de habilidad",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.BottomLeft,
                    ForeColor = Color.FromArgb(110, 110, 110),
                    Font = new Font("Segoe UI", 8.5F),
                    Margin = new Padding(0)
                };
                tlpHabilidades.Controls.Add(etiqueta, 0, 2);
                tlpHabilidades.Controls.Add(opciones, 0, 3);
                tlpHabilidades.Controls.Add(btnAdjuntarCertificado, 0, 4);
            }
            finally { tlpHabilidades.ResumeLayout(true); }

            btnAdjuntarDiploma = new Button
            {
                Name = "btnAdjuntarDiploma",
                Text = "Adjuntar diploma / certificado",
                Dock = DockStyle.Fill,
                AutoSize = true
            };
            btnAdjuntarDiploma.Click += (sender, e) => SeleccionarDocumento(true);
            // Reconstruir filas para evitar que el botón amarillo se superponga
            // al selector de documentos en pantallas con escalado DPI.
            tlpFormacion.SuspendLayout();
            tlpFormacion.RowStyles.Clear();
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFormacion.RowCount = 6;
            var barraDiploma = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 6)
            };
            barraDiploma.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            barraDiploma.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            var btnVerDiploma = new Button
            {
                Name = "btnVerDiploma",
                Text = "Ver diploma",
                DialogResult = DialogResult.None,
                CausesValidation = false,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 245, 210),
                ForeColor = Color.FromArgb(60, 50, 35),
                Margin = new Padding(5, 0, 0, 0)
            };
            // Abre el documento sin cambiar el estado del formulario.
            btnVerDiploma.Click += (sender, e) => VerDiplomaSeleccionado();
            barraDiploma.Controls.Add(btnAdjuntarDiploma, 0, 0);
            barraDiploma.Controls.Add(btnVerDiploma, 1, 0);
            tlpFormacion.Controls.Add(barraDiploma, 0, 3);
            tlpFormacion.SetRow(btnAgregarFormacion, 4);
            tlpFormacion.SetRow(pnlListaFormacion, 5);
            btnAgregarFormacion.Margin = new Padding(0, 0, 0, 6);
            btnAdjuntarDiploma.AutoSize = false;
            btnAdjuntarDiploma.FlatStyle = FlatStyle.Flat;
            btnAdjuntarDiploma.FlatAppearance.BorderColor = Color.FromArgb(222, 214, 196);
            btnAdjuntarDiploma.BackColor = Color.FromArgb(245, 242, 234);
            btnAdjuntarDiploma.Font = new Font("Segoe UI", 9F);
            btnAdjuntarDiploma.Margin = new Padding(0, 0, 5, 0);
            tlpExperiencia.SuspendLayout();
            tlpExperiencia.RowStyles.Clear();
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpExperiencia.RowCount = 7;
            tlpExperiencia.Controls.Add(lblDescripcionExperiencia, 0, 3);
            tlpExperiencia.Controls.Add(pnlDescripcionExperiencia, 0, 4);
            tlpExperiencia.SetRow(btnAgregarExperiencia, 5);
            tlpExperiencia.SetRow(pnlListaExperiencia, 6);
            tlpExperiencia.ResumeLayout(true);
            tlpFormacion.ResumeLayout(true);
        }

        // Máscara de entrada AAAA (4 dígitos) sin alterar el tipo de los controles.
        // Se conserva "Actualidad" en experiencia para no romper el guardado de NULL.
        private void ConfigurarMascarasAnio()
        {
            foreach (TextBox campo in new[]
            {
                txtAnioInicioFormacion, txtAnioFinFormacion,
                txtAnioInicioExp, txtAnioFinExp
            })
            {
                campo.MaxLength = campo == txtAnioFinExp ? 10 : 4;
                campo.ShortcutsEnabled = true;
                campo.KeyPress += (sender, e) =>
                {
                    if (char.IsControl(e.KeyChar)) return;
                    // La palabra Actualidad se asigna desde la lógica del formulario.
                    if (!char.IsDigit(e.KeyChar) || e.KeyChar > '9' || e.KeyChar < '0')
                        e.Handled = true;
                    else if (campo.Text.Length >= 4 && campo.SelectionLength == 0)
                        e.Handled = true;
                };
                campo.TextChanged += (sender, e) =>
                {
                    string original = campo.Text;
                    if (campo == txtAnioFinExp &&
                        string.Equals(original.Trim(), "Actualidad", StringComparison.OrdinalIgnoreCase))
                        return;
                    string limpio = new string(original.Where(c => c >= '0' && c <= '9').Take(4).ToArray());
                    if (original == limpio) return;
                    int posicion = campo.SelectionStart;
                    campo.Text = limpio;
                    campo.SelectionStart = Math.Min(posicion, campo.TextLength);
                };
            }
        }

        private void ConfigurarLimitesFechas()
        {
            // Restricciones del calendario, además de la validación al guardar.
            DateTime hoy = DateTime.Today;
            dtpFechaNacimiento.MinDate = new DateTime(1900, 1, 1);
            dtpFechaNacimiento.MaxDate = hoy.AddYears(-18);
            dtpFechaNacimiento.Value = dtpFechaNacimiento.MaxDate;
            dtpFechaNacimiento.Checked = false;

            dtpFechaInicioLaboral.MinDate = new DateTime(1900, 1, 1);
            dtpFechaInicioLaboral.MaxDate = hoy;
            dtpFechaInicioLaboral.Value = hoy;
            dtpFechaInicioLaboral.Checked = false;

            void ActualizarMinimoLaboral()
            {
                DateTime minimo = dtpFechaNacimiento.Checked
                    ? dtpFechaNacimiento.Value.Date.AddYears(18)
                    : new DateTime(1900, 1, 1);
                if (minimo > DateTime.Today) minimo = DateTime.Today;
                // Primero ajustar el valor para no provocar excepciones al
                // aumentar MinDate sobre la fecha actualmente seleccionada.
                if (dtpFechaInicioLaboral.Value.Date < minimo)
                    dtpFechaInicioLaboral.Value = minimo;
                dtpFechaInicioLaboral.MinDate = minimo;
            }
            dtpFechaNacimiento.ValueChanged += (s, e) => ActualizarMinimoLaboral();
            ActualizarMinimoLaboral();
        }

        private void AgregarFechaStaffly(int fila, string titulo,
            out DateTimePicker selector, string nombre)
        {
            var etiqueta = new Label
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(110, 110, 110)
            };
            selector = new DateTimePicker
            {
                Name = nombre,
                Format = DateTimePickerFormat.Short,
                ShowCheckBox = true,
                Checked = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                CalendarMonthBackground = Color.FromArgb(245, 242, 234)
            };
            var panel = new Panel
            {
                BackColor = Color.FromArgb(245, 242, 234),
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 6, 10, 7),
                Margin = new Padding(0, 0, 0, 12),
                Tag = "campo"
            };
            selector.CalendarForeColor = Color.FromArgb(34, 34, 34);
            panel.Controls.Add(selector);
            tlpContacto.Controls.Add(etiqueta, 0, fila);
            tlpContacto.Controls.Add(panel, 0, fila + 1);
        }

        private Button CrearBotonTipoHabilidad(string texto, string valor)
        {
            var boton = new Button
            {
                Text = texto,
                Tag = valor,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0),
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F)
            };
            boton.FlatAppearance.BorderSize = 0;
            boton.Click += (s, e) => cboTipoHabilidad.SelectedItem = valor;
            return boton;
        }

        private void ActualizarBotonesTipoHabilidad()
        {
            string actual = cboTipoHabilidad.SelectedItem?.ToString() ?? "Blanda";
            foreach (Button boton in new[] { btnTipoBlanda, btnTipoTecnica })
            {
                bool activo = (string)boton.Tag == actual;
                boton.BackColor = activo ? Color.FromArgb(32, 32, 32) : Color.FromArgb(238, 234, 224);
                boton.ForeColor = activo ? Color.White : Color.FromArgb(100, 100, 100);
            }
        }

        private static void RegistrarDiagnosticoVisor(string evento)
        {
            try
            {
                File.AppendAllText(
                    Path.Combine(Path.GetTempPath(), "Staffly_VisorDiploma.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " | " + evento + Environment.NewLine);
            }
            catch (Exception) { /* El diagnóstico no debe interferir con Staffly. */ }
        }

        // Abre el documento almacenado en memoria (también al editar un registro
        // recuperado de SQL Server). Para PDF se utiliza el visor predeterminado.
        private void VerDiplomaSeleccionado()
        {
            byte[] contenido = diplomaPendiente;
            string nombre = diplomaNombrePendiente;
            if (contenido == null && editFormacion >= 0 && editFormacion < listaFormaciones.Count)
            {
                dynamic formacion = listaFormaciones[editFormacion];
                contenido = (byte[])formacion.Contenido;
                nombre = (string)formacion.Archivo;
            }
            if (contenido == null || contenido.Length == 0)
            {
                MessageBox.Show(this, "Seleccione una formación existente con diploma (clic en su tarjeta), o adjunte uno antes de verlo.",
                    "Sin documento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                string extension = Path.GetExtension(nombre ?? "").ToLowerInvariant();
                if (extension != ".pdf" && extension != ".png" && extension != ".jpg" && extension != ".jpeg")
                {
                    MessageBox.Show(this, "Tipo de documento no admitido.");
                    return;
                }
                string ruta = Path.Combine(Path.GetTempPath(), "Staffly_" + Guid.NewGuid().ToString("N") + extension);
                File.WriteAllBytes(ruta, contenido);
                RegistrarDiagnosticoVisor("Antes de Process.Start: " + extension);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(ruta)
                {
                    UseShellExecute = true
                });
                RegistrarDiagnosticoVisor("Después de Process.Start | Visible=" + Visible + " | IsDisposed=" + IsDisposed);
                if (!IsDisposed && !Disposing)
                    ShowInTaskbar = true;
                // El visor externo puede tomar el foco; no se fuerza el cierre ni se modifica el estado del formulario.
                // El archivo temporal permanece disponible mientras el visor externo esté abierto.
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo abrir el documento: " + ex.Message,
                    "Visor de diplomas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SeleccionarDocumento(bool formacion)
        {
            using (var dialogo = new OpenFileDialog { Filter = "Documentos PDF e imágenes|*.pdf;*.png;*.jpg;*.jpeg", Title = "Seleccionar diploma o certificado" })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                var info = new FileInfo(dialogo.FileName);
                if (info.Length > 5 * 1024 * 1024) { MessageBox.Show("El archivo no puede superar 5 MB."); return; }
                byte[] contenido = File.ReadAllBytes(dialogo.FileName);
                string mime = Path.GetExtension(dialogo.FileName).ToLowerInvariant() switch { ".pdf" => "application/pdf", ".png" => "image/png", _ => "image/jpeg" };
                if (formacion) { diplomaPendiente = contenido; diplomaNombrePendiente = info.Name; diplomaMimePendiente = mime; btnAdjuntarDiploma.Text = "Diploma: " + info.Name; }
                else { certificadoPendiente = contenido; certificadoNombrePendiente = info.Name; certificadoMimePendiente = mime; btnAdjuntarCertificado.Text = "Certificado: " + info.Name; }
            }
        }

        private void InicializarFormulario()
        {
            CargarCatalogos();
            ConfigurarControlesStaffly15();
            ConfigurarBuscadores();
            // Al mostrarse el formulario, evitar que el autocompletado deje
            // seleccionado en azul el texto inicial de los ComboBox editables.
            Shown += (s, e) =>
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed) return;
                    LimpiarSeleccionInicialCombo(cboDepartamento);
                    LimpiarSeleccionInicialCombo(cboCargo);

                    // El foco inicial debe estar en un campo de entrada,
                    // no en un ComboBox con autocompletado.
                    if (modoEdicion == 0 && txtNombre.CanFocus)
                        txtNombre.Focus();
                }));
            };
            cboCargo.SelectionChangeCommitted += (s, e) =>
            {
                // Sincronizar el cargo con la experiencia automática,
                // tanto al crear como al actualizar colaboradores.
                if (modoEdicion == 0)
                    AgregarExperienciaActualAutomatica();
                else
                    ActualizarCargoExperienciaAutomatica();
            };
            ConfigurarEventosYValidaciones();
            ConfigurarBotonesToggle();
            ActualizarBadges();
            ToggleEstado(btnActivo, btnInactivo, 1);

            // El estado solo se puede modificar al editar un colaborador existente.
            btnInactivo.Enabled = modoEdicion == 1;
            btnActivo.Enabled = modoEdicion == 1;

            if (modoEdicion == 0)
                AgregarExperienciaActualAutomatica();

            if (modoEdicion == 1)
            {
                btnGuardar.Text = "✓ Actualizar colaborador";
                this.Text = "Actualizar colaborador";
            }
        }

        // Carga de datos

        private void CargarCatalogos()
        {
            DataTable dtDeptos = ControllerColaboradores.ObtenerDepartamentos();
            if (dtDeptos != null)
            {
                // Copiar el catálogo para no modificar la tabla recibida del controlador.
                DataTable departamentos = dtDeptos.Copy();
                DataRow opcion = departamentos.NewRow();
                opcion["id_departamento"] = 0;
                opcion["departamento"] = "Seleccione un departamento...";
                departamentos.Rows.InsertAt(opcion, 0);

                cboDepartamento.DisplayMember = "departamento";
                cboDepartamento.ValueMember = "id_departamento";
                cboDepartamento.DataSource = departamentos;
                cboDepartamento.SelectedValue = 0;

            }

            DataTable dtCargos = ControllerColaboradores.ObtenerCargos();
            if (dtCargos != null)
            {
                DataTable cargos = dtCargos.Copy();
                DataRow opcion = cargos.NewRow();
                opcion["id_cargo"] = 0;
                opcion["cargo"] = "Seleccione un cargo...";
                cargos.Rows.InsertAt(opcion, 0);

                cboCargo.DisplayMember = "cargo";
                cboCargo.ValueMember = "id_cargo";
                cboCargo.DataSource = cargos;
                cboCargo.SelectedValue = 0;
            }
        }


        // Búsqueda nativa: no requiere controles externos ni modifica el Designer.
        private void ConfigurarBuscadores()
        {
            ConfigurarComboBuscable(cboDepartamento, "Seleccione un departamento...");
            ConfigurarComboBuscable(cboCargo, "Seleccione un cargo...");


            ConfigurarSugerencias(txtHabilidad,
                ControllerColaboradores.ObtenerCatalogoHabilidades(), "habilidad");
            ConfigurarSugerencias(txtCompetencia,
                ControllerColaboradores.ObtenerCatalogoCompetencias(), "competencia");
        }

        // La lista desplegable conserva el marcador, pero las sugerencias solo
        // contienen elementos reales. Nunca se acepta texto libre como un ID.
        private void ConfigurarComboBuscable(ComboBox combo, string marcador)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDown;
            var sugerencias = new AutoCompleteStringCollection();
            foreach (var elemento in combo.Items)
            {
                if (!(elemento is DataRowView fila)) continue;
                string nombre = Convert.ToString(fila[combo.DisplayMember])?.Trim();
                if (int.TryParse(Convert.ToString(fila[combo.ValueMember]), out int id) &&
                    id > 0 && !string.IsNullOrWhiteSpace(nombre))
                {
                    sugerencias.Add(nombre);
                }
            }
            combo.AutoCompleteSource = AutoCompleteSource.CustomSource;
            combo.AutoCompleteCustomSource = sugerencias;
            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            combo.Leave += (sender, args) =>
            {
                if (combo.IsDisposed || combo.DataSource == null) return;
                string escrito = (combo.Text ?? "").Trim();
                int encontrado = BuscarIndiceCombo(combo, escrito);
                bool esMarcador = string.IsNullOrWhiteSpace(escrito) ||
                    CoincideCatalogo(escrito, marcador);
                if (encontrado >= 0)
                    combo.SelectedIndex = encontrado;
                else
                {
                    combo.SelectedValue = 0;
                    combo.Text = marcador;
                    if (!esMarcador && !IsDisposed && !Disposing)
                        MessageBox.Show(this,
                            $"No se encontró '{escrito}' en {NombreCampoCombo(combo)}. " +
                            "Seleccione una opción existente de la lista.",
                            "Opción no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                combo.SelectionStart = 0;
                combo.SelectionLength = 0;
            };
        }

        private static int BuscarIndiceCombo(ComboBox combo, string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return -1;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is DataRowView fila &&
                    int.TryParse(Convert.ToString(fila[combo.ValueMember]), out int id) && id > 0 &&
                    CoincideCatalogo(Convert.ToString(fila[combo.DisplayMember]), texto))
                    return i;
            }
            return -1;
        }

        private string NombreCampoCombo(ComboBox combo)
        {
            if (combo == cboCargo) return "el catálogo de cargos";

            return "el catálogo de departamentos";
        }

        // Comprueba tanto el ID como el texto visible: evita guardar una selección
        // antigua cuando el usuario ha escrito una búsqueda sin confirmarla.
        private static void SincronizarCombo(ComboBox combo)
        {
            int indice = BuscarIndiceCombo(combo, combo.Text);
            if (indice >= 0)
            {
                combo.SelectedIndex = indice;
            }
        }

        private static bool ComboTieneSeleccionValida(ComboBox combo)
        {
            int indice = BuscarIndiceCombo(combo, combo.Text);
            if (indice < 0 || !(combo.Items[indice] is DataRowView fila)) return false;
            return int.TryParse(Convert.ToString(fila[combo.ValueMember]), out int esperado) &&
                   esperado > 0;
        }

        // Canoniza una habilidad/competencia con el nombre que ya existe en el catálogo.
        // La comprobación ignora tildes, espacios repetidos y mayúsculas.
        private bool ConfirmarNuevoCatalogo(TextBox caja, string tipo, out string nombreCanonico)
        {
            string nombreBuscado = Normalizar(caja.Text);
            nombreCanonico = nombreBuscado;
            var catalogo = caja == txtHabilidad ? catalogoHabilidades : catalogoCompetencias;
            // No capturar el parámetro out dentro de la expresión lambda (CS1628).
            string existente = catalogo.FirstOrDefault(x => CoincideCatalogo(x, nombreBuscado));
            if (existente != null)
            {
                nombreCanonico = existente;
                return true;
            }
            return MessageBox.Show(this,
                $"'{nombreCanonico}' no existe en el catálogo de {tipo}.\n\n" +
                "¿Desea agregarlo como nuevo al guardar el colaborador?",
                "Nuevo elemento", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private readonly List<string> catalogoHabilidades = new List<string>();
        private readonly List<string> catalogoCompetencias = new List<string>();

        private static string SinTildes(string valor)
        {
            string descompuesto = Normalizar(valor).Normalize(NormalizationForm.FormD);
            var resultado = new StringBuilder();
            foreach (char caracter in descompuesto)
                if (CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark)
                    resultado.Append(caracter);
            return resultado.ToString().Normalize(NormalizationForm.FormC);
        }

        private static bool CoincideCatalogo(string a, string b)
        {
            return string.Equals(SinTildes(a), SinTildes(b), StringComparison.OrdinalIgnoreCase);
        }

        // La lista visual contiene solo nombres canónicos, nunca alias sin tildes.
        private static void AgregarSugerencia(AutoCompleteStringCollection sugerencias, string nombre)
        {
            if (!sugerencias.Cast<string>().Any(x => CoincideCatalogo(x, nombre)))
                sugerencias.Add(nombre);
        }

        private readonly Dictionary<TextBox, ListBox> listasSugerencias = new Dictionary<TextBox, ListBox>();
        private bool seleccionandoSugerencia;

        private void PrepararBuscadorCatalogo(TextBox caja, List<string> catalogo)
        {
            // El autocompletado nativo muestra los alias como entradas distintas.
            // Usamos una lista de WinForms para buscar sin tildes y mostrar solo el original.
            caja.AutoCompleteMode = AutoCompleteMode.None;
            caja.AutoCompleteSource = AutoCompleteSource.None;
            var lista = new ListBox
            {
                Visible = false,
                IntegralHeight = false,
                Height = 125,
                Font = caja.Font,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(lista);
            listasSugerencias[caja] = lista;

            void Ocultar() => lista.Visible = false;
            void Seleccionar()
            {
                if (lista.SelectedItem == null) return;
                seleccionandoSugerencia = true;
                caja.Text = lista.SelectedItem.ToString();
                caja.SelectionStart = caja.TextLength;
                Ocultar();
                caja.Focus();
                seleccionandoSugerencia = false;
            }
            void Actualizar()
            {
                if (seleccionandoSugerencia || caja.IsDisposed || IsDisposed) return;
                string texto = SinTildes(caja.Text);
                lista.BeginUpdate();
                lista.Items.Clear();
                if (!string.IsNullOrWhiteSpace(texto))
                    foreach (string nombre in catalogo.Where(x =>
                        SinTildes(x).IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0).Take(12))
                        lista.Items.Add(nombre);
                lista.EndUpdate();
                if (lista.Items.Count == 0) { Ocultar(); return; }
                Point ubicacion = PointToClient(caja.Parent.PointToScreen(new Point(caja.Left, caja.Bottom)));
                lista.SetBounds(ubicacion.X, ubicacion.Y, caja.Width, Math.Min(125, lista.Items.Count * lista.ItemHeight + 4));
                lista.BringToFront();
                lista.Visible = true;
            }
            caja.TextChanged += (sender, args) => Actualizar();
            caja.KeyDown += (sender, args) =>
            {
                if (!lista.Visible) return;
                if (args.KeyCode == Keys.Escape) { Ocultar(); args.SuppressKeyPress = true; }
                else if (args.KeyCode == Keys.Down || args.KeyCode == Keys.Up)
                {
                    if (lista.Items.Count > 0)
                        lista.SelectedIndex = args.KeyCode == Keys.Down
                            ? Math.Min(lista.Items.Count - 1, lista.SelectedIndex + 1)
                            : Math.Max(0, lista.SelectedIndex < 0 ? 0 : lista.SelectedIndex - 1);
                    args.SuppressKeyPress = true;
                }
                else if (args.KeyCode == Keys.Enter && lista.SelectedIndex >= 0)
                { Seleccionar(); args.SuppressKeyPress = true; }
            };
            lista.MouseClick += (sender, args) => Seleccionar();
            caja.Leave += (sender, args) =>
            {
                // Permitir el clic en una sugerencia antes de ocultarla.
                if (!lista.Focused) Ocultar();
            };
            lista.Leave += (sender, args) => Ocultar();
        }

        private static void LimpiarSeleccionInicialCombo(ComboBox combo)
        {
            if (combo == null || combo.IsDisposed) return;
            combo.SelectionStart = 0;
            combo.SelectionLength = 0;
        }

        private void ConfigurarSugerencias(TextBox caja, DataTable tabla, string columna)
        {
            var catalogo = caja == txtHabilidad ? catalogoHabilidades : catalogoCompetencias;
            catalogo.Clear();
            var sugerencias = new AutoCompleteStringCollection();
            if (tabla != null && tabla.Columns.Contains(columna))
                foreach (DataRow fila in tabla.Rows)
                {
                    string nombre = Normalizar(Convert.ToString(fila[columna]));
                    if (string.IsNullOrWhiteSpace(nombre) || catalogo.Any(x => CoincideCatalogo(x, nombre))) continue;
                    catalogo.Add(nombre);
                    AgregarSugerencia(sugerencias, nombre);
                }
            caja.AutoCompleteCustomSource = sugerencias;
            PrepararBuscadorCatalogo(caja, catalogo);
        }

        private void CargarDatosColaborador(int id)
        {
            DataTable dt = ControllerColaboradores.ObtenerColaboradorPorId(id);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtNombre.Text = row["nombre"].ToString();
            txtTelefono.Text = row["telefono"].ToString();
            txtEmail.Text = row["correo"].ToString();

            txtDui.Text = row["dui"] != DBNull.Value
                ? row["dui"].ToString() : "";

            txtObjetivo.Text = row["objetivo"] != DBNull.Value
                ? row["objetivo"].ToString() : "";

            // Recuperar la fotografía del colaborador
            if (dt.Columns.Contains("foto") &&
                row["foto"] != DBNull.Value)
            {
                byte[] imagenGuardada = row["foto"] as byte[];

                if (imagenGuardada != null && imagenGuardada.Length > 0)
                {
                    try
                    {
                        MostrarFoto(imagenGuardada);
                        fotoBytes = imagenGuardada;
                        lblFotoInfo.Text = "Fotografía del colaborador";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "No se pudo mostrar la fotografía guardada: " + ex.Message,
                            "Advertencia",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }

            if (row["id_departamento"] != DBNull.Value)
                cboDepartamento.SelectedValue =
                    Convert.ToInt32(row["id_departamento"]);

            if (row["id_cargo"] != DBNull.Value)
                cboCargo.SelectedValue =
                    Convert.ToInt32(row["id_cargo"]);

            int estado = row["id_estado_colaborador"] != DBNull.Value
                ? Convert.ToInt32(row["id_estado_colaborador"])
                : 1;

            estadoSeleccionado = estado;
            ToggleEstado(
                estado == 1 ? btnActivo : btnInactivo,
                estado == 1 ? btnInactivo : btnActivo,
                estado);
            btnActivo.Enabled = true;
            btnInactivo.Enabled = true;

            if (row.Table.Columns.Contains("fecha_ingreso") && row["fecha_ingreso"] != DBNull.Value)
                anioIngresoActual = Convert.ToDateTime(row["fecha_ingreso"]).Year;

            if (row.Table.Columns.Contains("fecha_nacimiento") && row["fecha_nacimiento"] != DBNull.Value) { dtpFechaNacimiento.Value = Convert.ToDateTime(row["fecha_nacimiento"]); dtpFechaNacimiento.Checked = true; }
            if (row.Table.Columns.Contains("fecha_inicio_laboral") && row["fecha_inicio_laboral"] != DBNull.Value) { dtpFechaInicioLaboral.Value = Convert.ToDateTime(row["fecha_inicio_laboral"]); dtpFechaInicioLaboral.Checked = true; }
            CargarListasExistentes(id);

            // Recuperar la referencia de la experiencia generada al registrar.
            // Debe hacerse después de cargar todas las experiencias.
            IdentificarExperienciaAutomatica();
            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());

            // Los campos manuales permanecen vacíos al abrir la edición.
            LimpiarCamposExperiencia();
        }

        // Genera la experiencia vigente a partir del cargo principal y la empresa.
        // No modifica los campos de captura manual.
        private void AgregarExperienciaActualAutomatica()
        {
            if (modoEdicion != 0)
                return;

            // Retirar la tarjeta anterior incluso si el usuario vuelve a "Seleccione...".
            if (experienciaAutomatica != null)
            {
                int indiceAnterior = listaExperiencias.IndexOf(experienciaAutomatica);
                if (indiceAnterior >= 0)
                {
                    listaExperiencias.RemoveAt(indiceAnterior);
                    editExperiencia = AjustarIndiceEdicion(editExperiencia, indiceAnterior);
                }
                experienciaAutomatica = null;
            }

            if (cboCargo.SelectedValue == null ||
                !int.TryParse(cboCargo.SelectedValue.ToString(), out int idCargo) ||
                idCargo <= 0)
            {
                RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
                return;
            }

            string cargo = cboCargo.Text.Trim();
            string empresa;
            try
            {
                empresa = ControllerColaboradores.ObtenerNombreEmpresa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la empresa: " + ex.Message,
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
                return;
            }

            if (!string.IsNullOrWhiteSpace(cargo) && !string.IsNullOrWhiteSpace(empresa))
            {
                var nueva = new
                {
                    Cargo = cargo,
                    Entidad = empresa.Trim(),
                    AnioInicio = DateTime.Now.Year,
                    AnioFin = (int?)null,
                    Descripcion = "",
                    EsActual = true
                };
                listaExperiencias.Add(nueva);
                experienciaAutomatica = nueva;
            }

            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
        }

        // Identifica la experiencia automática ya guardada, sin cambiar la base.
        // Se compara el cargo anterior, la empresa y el año de ingreso.
        // Se protege únicamente cuando hay una coincidencia clara.
        private void IdentificarExperienciaAutomatica()
        {
            experienciaAutomatica = null;

            if (modoEdicion != 1 || !anioIngresoActual.HasValue ||
                listaExperiencias.Count == 0)
                return;

            string cargoOriginal = Normalizar(cboCargo.Text);
            string empresa;
            try
            {
                empresa = Normalizar(ControllerColaboradores.ObtenerNombreEmpresa());
            }
            catch
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(cargoOriginal) ||
                string.IsNullOrWhiteSpace(empresa))
                return;

            var coincidencias = listaExperiencias.Where(e =>
                string.Equals(Normalizar((string)e.Cargo), cargoOriginal,
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(Normalizar((string)e.Entidad), empresa,
                    StringComparison.OrdinalIgnoreCase) &&
                (int)e.AnioInicio == anioIngresoActual.Value &&
                (int?)e.AnioFin == null).ToList();

            if (coincidencias.Count == 1)
                experienciaAutomatica = coincidencias[0];
        }

        // Al cambiar el cargo, solo se actualiza la experiencia automática.
        // No escribe nada en los campos de experiencia manual.
        private void ActualizarCargoExperienciaAutomatica()
        {
            if (modoEdicion != 1 || experienciaAutomatica == null)
                return;

            if (cboCargo.SelectedValue == null ||
                !int.TryParse(cboCargo.SelectedValue.ToString(), out int idCargo) ||
                idCargo <= 0)
                return;

            int indice = listaExperiencias.IndexOf(experienciaAutomatica);
            if (indice < 0)
                return;

            dynamic anterior = experienciaAutomatica;
            string cargoNuevo = Normalizar(cboCargo.Text);
            string entidad = (string)anterior.Entidad;
            int inicio = (int)anterior.AnioInicio;

            // Mantener los datos originales de la experiencia vigente.
            var actualizada = new
            {
                Cargo = cargoNuevo,
                Entidad = entidad,
                AnioInicio = inicio,
                AnioFin = (int?)null,
                Descripcion = "",
                EsActual = true
            };

            listaExperiencias[indice] = actualizada;
            experienciaAutomatica = actualizada;
            editExperiencia = AjustarIndiceEdicion(editExperiencia, indice);

            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
        }

        private void CargarListasExistentes(int id)
        {
            DataTable dtForm =
                ControllerColaboradores.ObtenerFormacionesPorColaborador(id);

            if (dtForm != null)
            {
                foreach (DataRow r in dtForm.Rows)
                {
                    listaFormaciones.Add(new
                    {
                        Institucion = r["institucion"].ToString(),
                        Titulo = r["titulo"].ToString(),
                        AnioInicio = Convert.ToInt32(r["anio_inicio"]),
                        AnioFin = r["anio_fin"] == DBNull.Value ? Convert.ToInt32(r["anio_inicio"]) : Convert.ToInt32(r["anio_fin"]),
                        Archivo = r.Table.Columns.Contains("nombre_archivo") && r["nombre_archivo"] != DBNull.Value ? r["nombre_archivo"].ToString() : null,
                        Mime = r.Table.Columns.Contains("tipo_mime") && r["tipo_mime"] != DBNull.Value ? r["tipo_mime"].ToString() : null,
                        Contenido = r.Table.Columns.Contains("contenido") && r["contenido"] != DBNull.Value ? (byte[])r["contenido"] : null
                    });
                }

                RenderizarLista(
                    tlpItemsFormacion,
                    GetDescripcionesFormaciones());
            }

            DataTable dtExp =
                ControllerColaboradores.ObtenerExperienciasPorColaborador(id);

            if (dtExp != null)
            {
                foreach (DataRow r in dtExp.Rows)
                {
                    int? anioFinGuardado = r["anio_fin"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(r["anio_fin"]);
                    listaExperiencias.Add(new
                    {
                        Cargo = r["cargo"].ToString(),
                        Entidad = r["institucion"].ToString(),
                        AnioInicio = Convert.ToInt32(r["anio_inicio"]),
                        AnioFin = anioFinGuardado,
                        EsActual = !anioFinGuardado.HasValue,
                        Descripcion = r.Table.Columns.Contains("descripcion") && r["descripcion"] != DBNull.Value
                            ? Convert.ToString(r["descripcion"]) : ""
                    });
                }

                RenderizarLista(
                    tlpItemsExperiencia,
                    GetDescripcionesExperiencias());
            }

            DataTable dtHab =
                ControllerColaboradores.ObtenerHabilidadesPorColaborador(id);

            if (dtHab != null)
            {
                foreach (DataRow r in dtHab.Rows)
                    listaHabilidades.Add(new HabilidadAdjunta { Nombre = r["habilidad"].ToString(), Tipo = r.Table.Columns.Contains("tipo_habilidad") && r["tipo_habilidad"] != DBNull.Value ? r["tipo_habilidad"].ToString() : "Blanda", Archivo = r.Table.Columns.Contains("nombre_archivo") && r["nombre_archivo"] != DBNull.Value ? r["nombre_archivo"].ToString() : null, Mime = r.Table.Columns.Contains("tipo_mime") && r["tipo_mime"] != DBNull.Value ? r["tipo_mime"].ToString() : null, Contenido = r.Table.Columns.Contains("contenido") && r["contenido"] != DBNull.Value ? (byte[])r["contenido"] : null });

                RenderizarChips(
                    flpHabilidades,
                    GetDescripcionesHabilidades());
            }

            DataTable dtComp =
                ControllerColaboradores.ObtenerCompetenciasPorColaborador(id);

            if (dtComp != null)
            {
                foreach (DataRow r in dtComp.Rows)
                {
                    listaCompetencias.Add(new
                    {
                        Nombre = r["competencia"].ToString(),
                        IdDominio = Convert.ToInt32(r["id_dominio"])
                    });
                }

                RenderizarLista(
                    tlpItemsCompetencias,
                    GetDescripcionesCompetencias());
            }

            DataTable dtRef =
                ControllerColaboradores.ObtenerReferenciasPorColaborador(id);

            if (dtRef != null)
            {
                foreach (DataRow r in dtRef.Rows)
                {
                    listaReferencias.Add(new
                    {
                        Nombre = r["nombre"].ToString(),
                        Telefono = r["telefono"].ToString(),
                        IdTipoRef = Convert.ToInt32(r["id_tipo_referencia"])
                    });
                }

                RenderizarLista(
                    tlpItemsReferencias,
                    GetDescripcionesReferencias());
            }
        }

        // Validaciones centralizadas para impedir datos inválidos, incluso si se pegan.
        private bool ErrorCampo(Control control, string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control?.Focus();
            return false;
        }

        private static string Normalizar(string valor)
        {
            return Regex.Replace((valor ?? "").Trim(), @"\s+", " ");
        }

        private static bool NombreValido(string valor)
        {
            valor = Normalizar(valor);
            return valor.Length >= 3 && valor.Length <= 100 &&
                Regex.IsMatch(valor, @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$");
        }

        private static bool TelefonoValido(string valor)
        {
            return Regex.IsMatch((valor ?? "").Trim(), @"^[267]\d{3}-\d{4}$");
        }

        private static bool DuiValido(string valor)
        {
            return Regex.IsMatch((valor ?? "").Trim(), @"^\d{8}-\d$");
        }

        private bool ValidarPrincipal()
        {
            if (!NombreValido(txtNombre.Text))
                return ErrorCampo(txtNombre, "Ingrese un nombre válido (3 a 100 caracteres, solo letras, espacios, apóstrofes o guiones).");
            if (!TelefonoValido(txtTelefono.Text))
                return ErrorCampo(txtTelefono, "El teléfono debe tener el formato 0000-0000 y comenzar por 2, 6 o 7.");
            if (!DuiValido(txtDui.Text))
                return ErrorCampo(txtDui, "El DUI debe tener el formato 00000000-0.");
            string correo = (txtEmail.Text ?? "").Trim();
            if (correo.Length > 254 || !Validaciones.EsCorreoValido(correo) ||
                !Regex.IsMatch(correo, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return ErrorCampo(txtEmail, "Ingrese un correo electrónico válido (máximo 254 caracteres).");
            if ((txtObjetivo.Text ?? "").Trim().Length > 300)
                return ErrorCampo(txtObjetivo, "El objetivo profesional no puede superar 300 caracteres.");
            SincronizarCombo(cboDepartamento);
            SincronizarCombo(cboCargo);
            if (!ComboTieneSeleccionValida(cboDepartamento))
                return ErrorCampo(cboDepartamento, "Seleccione un departamento válido.");
            if (!ComboTieneSeleccionValida(cboCargo))
                return ErrorCampo(cboCargo, "Seleccione un cargo válido.");
            if (fotoBytes != null && fotoBytes.Length > 2 * 1024 * 1024)
                return ErrorCampo(btnSubirFoto, "La fotografía no puede superar los 2 MB.");
            return true;
        }

        // Evita valores compuestos solo por números o símbolos y caracteres de control.
        private static bool TextoDescriptivoValido(string texto, int minimo, int maximo)
        {
            texto = Normalizar(texto);
            return texto.Length >= minimo && texto.Length <= maximo &&
                   Regex.IsMatch(texto, @"\p{L}") &&
                   !Regex.IsMatch(texto, @"[\p{Cc}<>]");
        }

        // Evita registrar estudios o trabajos en años anteriores al nacimiento.
        // Se valida al agregar y nuevamente al guardar el expediente.
        private bool ValidarAnioPosteriorNacimiento(int anio, Control campo, string contexto)
        {
            if (!dtpFechaNacimiento.Checked)
                return ErrorCampo(dtpFechaNacimiento, "Seleccione primero la fecha de nacimiento del colaborador.");
            int anioNacimiento = dtpFechaNacimiento.Value.Year;
            if (anio < anioNacimiento)
                return ErrorCampo(campo, $"El año de {contexto} ({anio}) no puede ser anterior al nacimiento ({anioNacimiento}).");
            return true;
        }

        private bool ValidarListas()
        {
            int actual = DateTime.Now.Year;
            foreach (dynamic f in listaFormaciones)
            {
                if (string.IsNullOrWhiteSpace((string)f.Institucion) ||
                    string.IsNullOrWhiteSpace((string)f.Titulo) ||
                    f.AnioInicio < 1950 || f.AnioInicio > actual ||
                    f.AnioFin < f.AnioInicio || f.AnioFin > actual)
                    return ErrorCampo(txtInstitucion, "Hay una formación académica con datos o años inválidos.");
                if (!ValidarAnioPosteriorNacimiento((int)f.AnioInicio, txtAnioInicioFormacion, "inicio de formación"))
                    return false;
            }
            foreach (dynamic e in listaExperiencias)
            {
                int? fin = (int?)e.AnioFin;
                if (string.IsNullOrWhiteSpace((string)e.Cargo) ||
                    string.IsNullOrWhiteSpace((string)e.Entidad) ||
                    e.AnioInicio < 1950 || e.AnioInicio > actual ||
                    (fin.HasValue && (fin.Value < e.AnioInicio || fin.Value > actual)))
                    return ErrorCampo(txtCargo, "Hay una experiencia laboral con datos o años inválidos.");
                if (!ValidarAnioPosteriorNacimiento((int)e.AnioInicio, txtAnioInicioExp, "inicio de experiencia"))
                    return false;
            }
            foreach (HabilidadAdjunta item in listaHabilidades)
            {
                if (!TextoDescriptivoValido(item.Nombre, 2, 100))
                    return ErrorCampo(txtHabilidad, "Hay una habilidad inválida en la lista.");
            }
            foreach (dynamic competencia in listaCompetencias)
            {
                if (!TextoDescriptivoValido((string)competencia.Nombre, 2, 100) ||
                    (int)competencia.IdDominio < 1 || (int)competencia.IdDominio > 3)
                    return ErrorCampo(txtCompetencia, "Hay una competencia o nivel de dominio inválido.");
            }
            foreach (dynamic r in listaReferencias)
            {
                if (!NombreValido((string)r.Nombre) || !TelefonoValido((string)r.Telefono) ||
                    (int)r.IdTipoRef < 1 || (int)r.IdTipoRef > 2)
                    return ErrorCampo(txtNombreRef, "Hay una referencia con nombre, teléfono o tipo inválido.");
            }
            return true;
        }

        private void ConfigurarEventosYValidaciones()
        {
            txtNombre.KeyPress += (s, e) =>
            {
                if (!char.IsLetter(e.KeyChar) &&
                    !char.IsControl(e.KeyChar) &&
                    e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '\'')
                    e.Handled = true;
            };

            txtTelefono.KeyPress += (s, e) =>
                AplicarMascara(txtTelefono, e, 4);

            // Mismo formato automático 0000-0000 para referencias.
            txtTelefonoRef.KeyPress += (s, e) =>
                AplicarMascara(txtTelefonoRef, e, 4);

            txtDui.KeyPress += (s, e) =>
                AplicarMascara(txtDui, e, 8);

            txtObjetivo.TextChanged += (s, e) =>
                lblContador.Text =
                    $"{txtObjetivo.Text.Length} / 300";
        }

        private void AplicarMascara(
            TextBox txt,
            KeyPressEventArgs e,
            int posGuion)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            int maxLen = posGuion == 4 ? 9 : 10;

            if (txt.Text.Length >= maxLen &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (txt.Text.Length == posGuion &&
                !char.IsControl(e.KeyChar))
            {
                txt.Text += "-";
                txt.SelectionStart = txt.Text.Length;
            }
        }

        private void ConfigurarBotonesToggle()
        {
            btnActivo.Click += (s, e) => CambiarEstadoColaborador(1);
            btnInactivo.Click += (s, e) => CambiarEstadoColaborador(2);

            btnBasico.Click += (s, e) =>
                ToggleDominio(btnBasico, 1);

            btnIntermedio.Click += (s, e) =>
                ToggleDominio(btnIntermedio, 2);

            btnAvanzado.Click += (s, e) =>
                ToggleDominio(btnAvanzado, 3);

            btnPersonal.Click += (s, e) =>
                ToggleTipoRef(btnPersonal, btnLaboral, 1);

            btnLaboral.Click += (s, e) =>
                ToggleTipoRef(btnLaboral, btnPersonal, 2);
        }

        // La selección queda pendiente hasta pulsar Actualizar colaborador.
        private void CambiarEstadoColaborador(int nuevoEstado)
        {
            if (modoEdicion != 1 || idColaboradorActual <= 0 ||
                nuevoEstado == estadoSeleccionado)
                return;

            ToggleEstado(nuevoEstado == 1 ? btnActivo : btnInactivo,
                nuevoEstado == 1 ? btnInactivo : btnActivo, nuevoEstado);
        }

        private void ToggleEstado(Button a, Button i, int v)
        {
            if (modoEdicion == 0 && v == 2) return;
            estadoSeleccionado = v;
            SetBtnStyle(a, i);
        }

        private void ToggleDominio(Button b, int v)
        {
            dominioSeleccionado = v;
            ResetDominioBtns();
            b.BackColor = Color.FromArgb(28, 28, 28);
            b.ForeColor = Color.White;
        }

        private void ToggleTipoRef(Button a, Button i, int v)
        {
            tipoRefSeleccionado = v;
            SetBtnStyle(a, i);
        }

        private void SetBtnStyle(Button a, Button i)
        {
            a.BackColor = Color.FromArgb(28, 28, 28);
            a.ForeColor = Color.White;

            i.BackColor = Color.FromArgb(240, 236, 224);
            i.ForeColor = Color.FromArgb(110, 110, 110);
        }

        private void ResetDominioBtns()
        {
            foreach (var b in new[]
            {
                btnBasico,
                btnIntermedio,
                btnAvanzado
            })
            {
                b.BackColor = Color.FromArgb(240, 236, 224);
                b.ForeColor = Color.FromArgb(110, 110, 110);
            }
        }

        // Agregar elementos a las listas

        private void btnAgregarFormacion_Click(object s, EventArgs e)
        {
            string institucion = Normalizar(txtInstitucion.Text);
            string titulo = Normalizar(txtTituloAcademico.Text);
            if (!TextoDescriptivoValido(institucion, 2, 150))
            { ErrorCampo(txtInstitucion, "La institución debe tener entre 2 y 150 caracteres."); return; }
            if (!TextoDescriptivoValido(titulo, 2, 150))
            { ErrorCampo(txtTituloAcademico, "El título debe tener entre 2 y 150 caracteres."); return; }
            int actual = DateTime.Now.Year;
            if (!int.TryParse(txtAnioInicioFormacion.Text.Trim(), out int inicio) || inicio < 1950 || inicio > actual)
            { ErrorCampo(txtAnioInicioFormacion, $"Ingrese un año de inicio entre 1950 y {actual}."); return; }
            if (!int.TryParse(txtAnioFinFormacion.Text.Trim(), out int fin) || fin < inicio || fin > actual)
            { ErrorCampo(txtAnioFinFormacion, $"El año de finalización debe estar entre {inicio} y {actual}."); return; }
            if (!ValidarAnioPosteriorNacimiento(inicio, txtAnioInicioFormacion, "inicio de formación")) return;
            if (listaFormaciones.Where((f, i) => i != editFormacion).Any(f =>
                string.Equals((string)f.Institucion, institucion, StringComparison.OrdinalIgnoreCase) &&
                string.Equals((string)f.Titulo, titulo, StringComparison.OrdinalIgnoreCase) &&
                (int)f.AnioInicio == inicio && (int)f.AnioFin == fin))
            { ErrorCampo(txtTituloAcademico, "Esta formación académica ya está agregada."); return; }
            var formacion = new
            {
                Institucion = institucion,
                Titulo = titulo,
                AnioInicio = inicio,
                AnioFin = fin,
                Archivo = diplomaPendiente != null ? diplomaNombrePendiente : editFormacion >= 0 ? (string)listaFormaciones[editFormacion].Archivo : null,
                Mime = diplomaPendiente != null ? diplomaMimePendiente : editFormacion >= 0 ? (string)listaFormaciones[editFormacion].Mime : null,
                Contenido = diplomaPendiente != null ? diplomaPendiente : editFormacion >= 0 ? (byte[])listaFormaciones[editFormacion].Contenido : null
            };
            if (editFormacion >= 0) listaFormaciones[editFormacion] = formacion;
            else listaFormaciones.Add(formacion);
            editFormacion = -1;
            diplomaPendiente = null; diplomaNombrePendiente = null; diplomaMimePendiente = null; btnAdjuntarDiploma.Text = "Adjuntar diploma / certificado";
            RenderizarLista(tlpItemsFormacion, GetDescripcionesFormaciones());
            LimpiarCamposFormacion();
        }


        private void btnAgregarExperiencia_Click(object s, EventArgs e)
        {
            string cargo = Normalizar(txtCargo.Text);
            string empresa = Normalizar(txtEntidad.Text);
            if (!TextoDescriptivoValido(cargo, 2, 120))
            { ErrorCampo(txtCargo, "El cargo debe tener entre 2 y 120 caracteres."); return; }
            if (!TextoDescriptivoValido(empresa, 2, 150))
            { ErrorCampo(txtEntidad, "La empresa debe tener entre 2 y 150 caracteres."); return; }
            int actual = DateTime.Now.Year;
            if (!int.TryParse(txtAnioInicioExp.Text.Trim(), out int inicio) || inicio < 1950 || inicio > actual)
            { ErrorCampo(txtAnioInicioExp, $"El año de inicio debe estar entre 1950 y {actual}."); return; }
            string textoFin = txtAnioFinExp.Text.Trim();
            bool esActual = string.Equals(textoFin, "Actualidad", StringComparison.OrdinalIgnoreCase);
            int fin = 0;
            if (!esActual && (!int.TryParse(textoFin, out fin) || fin < inicio || fin > actual))
            { ErrorCampo(txtAnioFinExp, $"Escriba 'Actualidad' o un año entre {inicio} y {actual}."); return; }
            if (!ValidarAnioPosteriorNacimiento(inicio, txtAnioInicioExp, "inicio de experiencia")) return;
            int? anioFin = esActual ? (int?)null : fin;
            if (listaExperiencias.Where((e, i) => i != editExperiencia).Any(e =>
                string.Equals((string)e.Cargo, cargo, StringComparison.OrdinalIgnoreCase) &&
                string.Equals((string)e.Entidad, empresa, StringComparison.OrdinalIgnoreCase) &&
                (int)e.AnioInicio == inicio && (int?)e.AnioFin == anioFin))
            { ErrorCampo(txtCargo, "Esta experiencia laboral ya está agregada."); return; }
            string descripcionExperiencia = txtDescripcionExperiencia.Text.Trim();
            if (descripcionExperiencia.Length > 500)
            {
                ErrorCampo(txtDescripcionExperiencia, "La descripción no puede superar 500 caracteres.");
                return;
            }
            var experiencia = new
            {
                Descripcion = descripcionExperiencia,
                Cargo = cargo,
                Entidad = empresa,
                AnioInicio = inicio,
                AnioFin = anioFin,
                EsActual = esActual
            };
            if (editExperiencia >= 0)
            {
                if (ReferenceEquals(listaExperiencias[editExperiencia], experienciaAutomatica))
                {
                    ErrorCampo(txtCargo, "La experiencia automática no se puede editar desde esta sección.");
                    return;
                }
                listaExperiencias[editExperiencia] = experiencia;
            }
            else listaExperiencias.Add(experiencia);
            editExperiencia = -1;
            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
            LimpiarCamposExperiencia();
        }


        private void btnAgregarHabilidad_Click(object s, EventArgs e)
        {
            string hab = Normalizar(txtHabilidad.Text);
            if (!TextoDescriptivoValido(hab, 2, 100))
            { ErrorCampo(txtHabilidad, "La habilidad debe tener entre 2 y 100 caracteres."); return; }
            if (!ConfirmarNuevoCatalogo(txtHabilidad, "habilidades", out hab)) return;
            if (listaHabilidades.Where((h, i) => i != editHabilidad).Any(h => CoincideCatalogo(h.Nombre, hab)))
            { ErrorCampo(txtHabilidad, "Esta habilidad ya fue agregada."); return; }

            var habilidadNueva = new HabilidadAdjunta
            {
                Nombre = hab,
                Tipo = cboTipoHabilidad.SelectedItem?.ToString() ?? "Blanda",
                Archivo = certificadoPendiente != null ? certificadoNombrePendiente : editHabilidad >= 0 ? listaHabilidades[editHabilidad].Archivo : null,
                Mime = certificadoPendiente != null ? certificadoMimePendiente : editHabilidad >= 0 ? listaHabilidades[editHabilidad].Mime : null,
                Contenido = certificadoPendiente != null ? certificadoPendiente : editHabilidad >= 0 ? listaHabilidades[editHabilidad].Contenido : null
            };
            if (editHabilidad >= 0) listaHabilidades[editHabilidad] = habilidadNueva;
            else listaHabilidades.Add(habilidadNueva);
            editHabilidad = -1;
            RenderizarChips(flpHabilidades, GetDescripcionesHabilidades());
            if (!catalogoHabilidades.Any(x => CoincideCatalogo(x, hab)))
            {
                catalogoHabilidades.Add(hab);
                AgregarSugerencia(txtHabilidad.AutoCompleteCustomSource, hab);
            }
            txtHabilidad.Clear();
            certificadoPendiente = null; certificadoNombrePendiente = null; certificadoMimePendiente = null; btnAdjuntarCertificado.Text = "Adjuntar certificado";
        }


        private void btnAgregarCompetencia_Click(object s, EventArgs e)
        {
            string nombre = Normalizar(txtCompetencia.Text);
            if (!TextoDescriptivoValido(nombre, 2, 100))
            { ErrorCampo(txtCompetencia, "La competencia debe tener entre 2 y 100 caracteres."); return; }
            if (!ConfirmarNuevoCatalogo(txtCompetencia, "competencias", out nombre)) return;
            if (listaCompetencias.Where((c, i) => i != editCompetencia).Any(c => CoincideCatalogo((string)c.Nombre, nombre)))
            { ErrorCampo(txtCompetencia, "Esta competencia ya fue agregada. Elimine la anterior para cambiar su dominio."); return; }
            if (dominioSeleccionado < 1 || dominioSeleccionado > 3)
            { ErrorCampo(txtCompetencia, "Seleccione un dominio válido para la competencia."); return; }

            var competencia = new { Nombre = nombre, IdDominio = dominioSeleccionado };
            if (editCompetencia >= 0) listaCompetencias[editCompetencia] = competencia;
            else listaCompetencias.Add(competencia);
            editCompetencia = -1;
            RenderizarLista(tlpItemsCompetencias, GetDescripcionesCompetencias());
            if (!catalogoCompetencias.Any(x => CoincideCatalogo(x, nombre)))
            {
                catalogoCompetencias.Add(nombre);
                AgregarSugerencia(txtCompetencia.AutoCompleteCustomSource, nombre);
            }
            txtCompetencia.Clear();
        }


        private void btnAgregarReferencia_Click(object s, EventArgs e)
        {
            string nombre = Normalizar(txtNombreRef.Text);
            string telefono = (txtTelefonoRef.Text ?? "").Trim();
            if (!NombreValido(nombre))
            { ErrorCampo(txtNombreRef, "Ingrese un nombre de referencia válido (3 a 100 caracteres)."); return; }
            if (!TelefonoValido(telefono))
            { ErrorCampo(txtTelefonoRef, "El teléfono de referencia debe tener el formato 0000-0000 y comenzar por 2, 6 o 7."); return; }
            if (listaReferencias.Where((r, i) => i != editReferencia).Any(r => string.Equals((string)r.Nombre, nombre, StringComparison.OrdinalIgnoreCase)
                && string.Equals((string)r.Telefono, telefono, StringComparison.OrdinalIgnoreCase)))
            { ErrorCampo(txtNombreRef, "Esta referencia ya fue agregada."); return; }
            var referencia = new { Nombre = nombre, Telefono = telefono, IdTipoRef = tipoRefSeleccionado };
            if (editReferencia >= 0) listaReferencias[editReferencia] = referencia;
            else listaReferencias.Add(referencia);
            editReferencia = -1;
            RenderizarLista(tlpItemsReferencias, GetDescripcionesReferencias());
            LimpiarCamposReferencia();
        }


        // Textos que se muestran en las tarjetas

        private List<string> GetDescripcionesFormaciones()
        {
            var desc = new List<string>();

            foreach (dynamic f in listaFormaciones)
                desc.Add(
                    $"{f.Titulo} - {f.Institucion} ({f.AnioInicio}-{f.AnioFin})");

            return desc;
        }

        private List<string> GetDescripcionesExperiencias()
        {
            var desc = new List<string>();

            foreach (dynamic e in listaExperiencias)
            {
                string fin = e.EsActual ? "Actualidad" : e.AnioFin.ToString();
                desc.Add($"{e.Cargo} - {e.Entidad} ({e.AnioInicio}-{fin})");
            }

            return desc;
        }

        private List<string> GetDescripcionesHabilidades()
        {
            return listaHabilidades.Select(h => h.Nombre + " (" + h.Tipo + ")" + (h.Contenido != null ? " [Adjunto]" : "")).ToList();
        }

        private List<string> GetDescripcionesCompetencias()
        {
            var desc = new List<string>();

            foreach (dynamic c in listaCompetencias)
            {
                string dom = c.IdDominio == 1
                    ? "Básico"
                    : c.IdDominio == 2
                        ? "Intermedio"
                        : "Avanzado";

                desc.Add($"{c.Nombre} ({dom})");
            }

            return desc;
        }

        private List<string> GetDescripcionesReferencias()
        {
            var desc = new List<string>();

            foreach (dynamic r in listaReferencias)
            {
                string tipo = r.IdTipoRef == 1
                    ? "Personal"
                    : "Laboral";

                desc.Add(
                    $"{r.Nombre} - Tel: {r.Telefono} ({tipo})");
            }

            return desc;
        }

        // Mostrar las tarjetas

        private void RenderizarLista(
            TableLayoutPanel panel,
            List<string> desc)
        {
            panel.Controls.Clear();
            panel.RowStyles.Clear();
            panel.RowCount = 0;

            for (int i = 0; i < desc.Count; i++)
            {
                int idx = i;

                bool protegida = panel == tlpItemsExperiencia &&
                    idx < listaExperiencias.Count &&
                    ReferenceEquals(listaExperiencias[idx], experienciaAutomatica);

                var card = CrearTarjetaVisual(
                    desc[i],
                    protegida ? (Action)(() => { }) : () => EliminarItem(panel, idx),
                    protegida ? (Action)(() => { }) : () => EditarItem(panel, idx));

                if (protegida)
                {
                    card.Cursor = Cursors.Default;
                    foreach (Control control in card.Controls)
                    {
                        control.Cursor = Cursors.Default;
                        if (control is Button botonEliminar)
                            botonEliminar.Visible = false;
                    }
                }

                panel.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                panel.Controls.Add(
                    card,
                    0,
                    panel.RowCount++);
            }

            ActualizarBadges();
        }

        private void RenderizarChips(
            FlowLayoutPanel panel,
            List<string> desc)
        {
            panel.Controls.Clear();

            for (int i = 0; i < desc.Count; i++)
            {
                int idx = i;

                var chip = CrearChipVisual(
                    desc[i],
                    () => EliminarItem(panel, idx),
                    () => EditarItem(panel, idx));

                panel.Controls.Add(chip);
            }

            ActualizarBadges();
        }

        // Clic en la tarjeta: cargar los valores originales sin eliminarlos.
        private void EditarItem(Control p, int idx)
        {
            if (p == tlpItemsFormacion)
            {
                dynamic f = listaFormaciones[idx];
                editFormacion = idx;
                // Evitar que un diploma pendiente de otra formación sustituya al seleccionado.
                diplomaPendiente = null;
                diplomaNombrePendiente = null;
                diplomaMimePendiente = null;
                txtInstitucion.Text = f.Institucion;
                txtTituloAcademico.Text = f.Titulo;
                txtAnioInicioFormacion.Text = f.AnioInicio.ToString();
                txtAnioFinFormacion.Text = f.AnioFin.ToString();
                btnAdjuntarDiploma.Text = (string)f.Archivo ?? "Adjuntar diploma / certificado";
                txtInstitucion.Focus();
            }
            else if (p == tlpItemsExperiencia)
            {
                // La experiencia creada desde el cargo principal no se edita aquí.
                if (ReferenceEquals(listaExperiencias[idx], experienciaAutomatica))
                {
                    MessageBox.Show(
                        "Esta experiencia se genera automáticamente a partir del cargo seleccionado. Para cambiarla, modifique el cargo principal.",
                        "Experiencia automática",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                dynamic ex = listaExperiencias[idx];
                editExperiencia = idx;
                txtCargo.Text = ex.Cargo;
                txtEntidad.Text = ex.Entidad;
                txtAnioInicioExp.Text = ex.AnioInicio.ToString();
                txtAnioFinExp.Text = (bool)ex.EsActual ? "Actualidad" : ex.AnioFin.ToString();
                txtDescripcionExperiencia.Text = ex.Descripcion ?? "";
                txtCargo.Focus();
            }
            else if (p == flpHabilidades)
            {
                editHabilidad = idx;
                txtHabilidad.Text = listaHabilidades[idx].Nombre;
                cboTipoHabilidad.SelectedItem = listaHabilidades[idx].Tipo;
                btnAdjuntarCertificado.Text = listaHabilidades[idx].Archivo ?? "Adjuntar certificado";
                txtHabilidad.Focus();
            }
            else if (p == tlpItemsCompetencias)
            {
                dynamic co = listaCompetencias[idx];
                editCompetencia = idx;
                txtCompetencia.Text = co.Nombre;
                int nivel = (int)co.IdDominio;
                ToggleDominio(nivel == 1 ? btnBasico : nivel == 2 ? btnIntermedio : btnAvanzado, nivel);
                txtCompetencia.Focus();
            }
            else if (p == tlpItemsReferencias)
            {
                dynamic re = listaReferencias[idx];
                editReferencia = idx;
                txtNombreRef.Text = re.Nombre;
                txtTelefonoRef.Text = re.Telefono;
                int tipo = (int)re.IdTipoRef;
                ToggleTipoRef(tipo == 1 ? btnPersonal : btnLaboral,
                    tipo == 1 ? btnLaboral : btnPersonal, tipo);
                txtNombreRef.Focus();
            }
        }

        private static int AjustarIndiceEdicion(int actual, int eliminado)
        {
            if (actual == eliminado) return -1;
            return actual > eliminado ? actual - 1 : actual;
        }

        private void EliminarItem(Control p, int idx)
        {
            // Validar la tarjeta antes de mostrar la confirmación.
            if (p == tlpItemsFormacion && (idx < 0 || idx >= listaFormaciones.Count)) return;
            if (p == tlpItemsExperiencia)
            {
                if (idx < 0 || idx >= listaExperiencias.Count) return;
                if (ReferenceEquals(listaExperiencias[idx], experienciaAutomatica)) return;
            }
            if (p == flpHabilidades && (idx < 0 || idx >= listaHabilidades.Count)) return;
            if (p == tlpItemsCompetencias && (idx < 0 || idx >= listaCompetencias.Count)) return;
            if (p == tlpItemsReferencias && (idx < 0 || idx >= listaReferencias.Count)) return;
            if (p != tlpItemsFormacion && p != tlpItemsExperiencia &&
                p != flpHabilidades && p != tlpItemsCompetencias &&
                p != tlpItemsReferencias) return;

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea eliminar?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes)
                return;

            if (p == tlpItemsFormacion)
            {
                listaFormaciones.RemoveAt(idx);
                editFormacion = -1;
                LimpiarCamposFormacion();
                RenderizarLista(tlpItemsFormacion, GetDescripcionesFormaciones());
            }
            else if (p == tlpItemsExperiencia)
            {
                // La experiencia automática no se puede eliminar desde esta tarjeta.
                if (ReferenceEquals(listaExperiencias[idx], experienciaAutomatica))
                {
                    MessageBox.Show(
                        "La experiencia automática se actualiza al cambiar el cargo principal y no se puede eliminar desde aquí.",
                        "Experiencia automática",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                listaExperiencias.RemoveAt(idx);
                editExperiencia = -1;
                LimpiarCamposExperiencia();
                RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
            }
            else if (p == flpHabilidades)
            {
                listaHabilidades.RemoveAt(idx);
                editHabilidad = -1;
                txtHabilidad.Clear();
                RenderizarChips(flpHabilidades, GetDescripcionesHabilidades());
            }
            else if (p == tlpItemsCompetencias)
            {
                listaCompetencias.RemoveAt(idx);
                editCompetencia = -1;
                txtCompetencia.Clear();
                ToggleDominio(btnIntermedio, 2);
                RenderizarLista(tlpItemsCompetencias, GetDescripcionesCompetencias());
            }
            else if (p == tlpItemsReferencias)
            {
                listaReferencias.RemoveAt(idx);
                editReferencia = -1;
                LimpiarCamposReferencia();
                ToggleTipoRef(btnPersonal, btnLaboral, 1);
                RenderizarLista(tlpItemsReferencias, GetDescripcionesReferencias());
            }
        }

        private void ActualizarBadges()
        {
            lblBadgeFormacion.Text =
                listaFormaciones.Count.ToString();

            lblBadgeExperiencia.Text =
                listaExperiencias.Count.ToString();

            lblBadgeHabilidades.Text =
                listaHabilidades.Count.ToString();

            lblBadgeCompetencias.Text =
                listaCompetencias.Count.ToString();

            lblBadgeReferencias.Text =
                listaReferencias.Count.ToString();
        }

        private Control CrearTarjetaVisual(
            string t,
            Action r,
            Action editar)
        {
            var i = new Panel
            {
                Height = 42,
                BackColor = Color.FromArgb(245, 242, 234),
                Margin = new Padding(0, 0, 0, 6),
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            var etiqueta = new Label
            {
                Dock = DockStyle.Fill,
                Text = t,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(110, 110, 110),
                Padding = new Padding(12, 10, 0, 0),
                Cursor = Cursors.Hand
            };
            etiqueta.Click += (s, e) => editar();
            i.Click += (s, e) => editar();
            i.Cursor = Cursors.Hand;
            i.Controls.Add(etiqueta);

            var x = new Button
            {
                Dock = DockStyle.Right,
                Width = 36,
                FlatStyle = FlatStyle.Flat,
                Text = "\uE711",
                Font = new Font("Segoe MDL2 Assets", 9F),
                Cursor = Cursors.Hand
            };

            x.FlatAppearance.BorderSize = 0;
            x.Click += (s, e) => r();

            i.Controls.Add(x);

            i.Controls.Add(new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = Color.FromArgb(247, 201, 72)
            });

            return i;
        }

        private Control CrearChipVisual(
            string t,
            Action r,
            Action editar)
        {
            var c = new FlowLayoutPanel
            {
                AutoSize = true,
                BackColor = Color.FromArgb(253, 243, 205),
                Margin = new Padding(0, 0, 8, 8),
                Padding = new Padding(10, 0, 4, 0)
            };

            var etiquetaChip = new Label
            {
                AutoSize = true,
                Text = t,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 5, 4, 5),
                Cursor = Cursors.Hand
            };
            etiquetaChip.Click += (s, e) => editar();
            c.Click += (s, e) => editar();
            c.Cursor = Cursors.Hand;
            c.Controls.Add(etiquetaChip);

            var x = new Label
            {
                Size = new Size(22, 28),
                Text = "\uE711",
                Font = new Font("Segoe MDL2 Assets", 8F),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            x.Click += (s, e) => r();

            c.Controls.Add(x);

            return c;
        }

        // Fotografía del colaborador

        private void MostrarFoto(byte[] imagenBytes)
        {
            if (imagenBytes == null || imagenBytes.Length == 0)
                return;

            using (MemoryStream ms = new MemoryStream(imagenBytes))
            using (Image imagen = Image.FromStream(ms))
            {
                Image imagenAnterior =
                    btnSubirFoto.BackgroundImage;

                btnSubirFoto.BackgroundImage =
                    new Bitmap(imagen);

                btnSubirFoto.BackgroundImageLayout =
                    ImageLayout.Zoom;

                btnSubirFoto.Text = "";

                imagenAnterior?.Dispose();
            }
        }

        private void btnSubirFoto_Click(
            object s,
            EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter =
                    "Imágenes|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] nuevaFoto =
                            File.ReadAllBytes(ofd.FileName);

                        if (nuevaFoto.Length > 2 * 1024 * 1024)
                        {
                            MessageBox.Show(
                                "La fotografía no puede superar los 2 MB.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        // Mostrar la nueva fotografía
                        MostrarFoto(nuevaFoto);

                        // Conservar los bytes para guardar
                        fotoBytes = nuevaFoto;

                        lblFotoInfo.Text =
                            Path.GetFileName(ofd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "No se pudo cargar la fotografía: " +
                            ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Limpiar campos

        private void LimpiarCamposFormacion()
        {
            // Al limpiar la edición, desvincular también el documento pendiente.
            diplomaPendiente = null;
            diplomaNombrePendiente = null;
            diplomaMimePendiente = null;
            btnAdjuntarDiploma.Text = "Adjuntar diploma / certificado";
            txtInstitucion.Clear();
            txtTituloAcademico.Clear();
            txtAnioInicioFormacion.Clear();
            txtAnioFinFormacion.Clear();


        }

        private void LimpiarCamposExperiencia()
        {
            txtDescripcionExperiencia.Clear();
            txtCargo.Clear();
            txtEntidad.Clear();
            txtAnioInicioExp.Clear();
            txtAnioFinExp.Clear();
        }

        private void LimpiarCamposReferencia()
        {
            txtNombreRef.Clear();
            txtTelefonoRef.Clear();
        }

        // Guardar o actualizar

        // Comprueba que todas las secciones obligatorias tengan al menos un registro.
        private bool ValidarListasObligatorias()
        {
            if (listaFormaciones.Count == 0)
                return ErrorCampo(txtInstitucion, "Debe agregar al menos una formación académica.");

            if (listaExperiencias.Count == 0)
                return ErrorCampo(txtCargo, "Debe agregar al menos una experiencia profesional.");

            if (listaHabilidades.Count == 0)
                return ErrorCampo(txtHabilidad, "Debe agregar al menos una habilidad.");

            if (listaCompetencias.Count == 0)
                return ErrorCampo(txtCompetencia, "Debe agregar al menos una competencia.");

            if (listaReferencias.Count == 0)
                return ErrorCampo(txtNombreRef, "Debe agregar al menos una referencia.");

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Los campos escritos pero no agregados con (+) no se guardan.
            if (!string.IsNullOrWhiteSpace(txtHabilidad.Text))
            { ErrorCampo(txtHabilidad, "Tiene una habilidad pendiente. Presione + para agregarla o borre el texto."); return; }
            if (!string.IsNullOrWhiteSpace(txtCompetencia.Text))
            { ErrorCampo(txtCompetencia, "Tiene una competencia pendiente. Presione + para agregarla o borre el texto."); return; }
            if (!ValidarPrincipal() || !ValidarListasObligatorias() || !ValidarListas())
                return;

            int idUsuario = ControllerLogin.IdUsuario;
            if (idUsuario <= 0)
            {
                MessageBox.Show("La sesión no es válida.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!dtpFechaNacimiento.Checked)
            { MessageBox.Show(this, "La fecha de nacimiento es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); dtpFechaNacimiento.Focus(); return; }
            if (!dtpFechaInicioLaboral.Checked)
            { MessageBox.Show(this, "La fecha de inicio laboral es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); dtpFechaInicioLaboral.Focus(); return; }

            DateTime nacimiento = dtpFechaNacimiento.Value.Date;
            DateTime inicioLaboral = dtpFechaInicioLaboral.Value.Date;
            DateTime hoy = DateTime.Today;
            if (nacimiento > hoy)
            { MessageBox.Show(this, "La fecha de nacimiento no puede ser futura."); dtpFechaNacimiento.Focus(); return; }
            if (nacimiento > hoy.AddYears(-18))
            { MessageBox.Show(this, "El colaborador debe tener al menos 18 años cumplidos.", "Edad mínima", MessageBoxButtons.OK, MessageBoxIcon.Warning); dtpFechaNacimiento.Focus(); return; }
            if (inicioLaboral > hoy)
            { MessageBox.Show(this, "La fecha de inicio laboral no puede ser posterior a hoy."); dtpFechaInicioLaboral.Focus(); return; }
            if (inicioLaboral < nacimiento.AddYears(18))
            { MessageBox.Show(this, "El colaborador debe haber cumplido 18 años al iniciar labores."); dtpFechaInicioLaboral.Focus(); return; }
            try
            {
                var formaciones = new DataTable();
                formaciones.Columns.Add("Institucion", typeof(string));
                formaciones.Columns.Add("Titulo", typeof(string));
                formaciones.Columns.Add("Inicio", typeof(int));
                formaciones.Columns.Add("Fin", typeof(int));
                formaciones.Columns.Add("Archivo", typeof(string)); formaciones.Columns.Add("Mime", typeof(string)); formaciones.Columns.Add("Contenido", typeof(byte[]));
                foreach (dynamic f in listaFormaciones)
                    formaciones.Rows.Add(f.Institucion, f.Titulo, f.AnioInicio,
                        f.AnioFin, (object)f.Archivo ?? DBNull.Value, (object)f.Mime ?? DBNull.Value, (object)f.Contenido ?? DBNull.Value);

                var experiencias = new DataTable();
                experiencias.Columns.Add("Cargo", typeof(string));
                experiencias.Columns.Add("Entidad", typeof(string));
                experiencias.Columns.Add("Inicio", typeof(int));
                experiencias.Columns.Add("Fin", typeof(int));
                experiencias.Columns.Add("Descripcion", typeof(string));
                foreach (dynamic x in listaExperiencias)
                    experiencias.Rows.Add(x.Cargo, x.Entidad, x.AnioInicio,
                        x.AnioFin == null ? (object)DBNull.Value : (object)x.AnioFin,
                        (object)x.Descripcion ?? DBNull.Value);

                var habilidades = new DataTable();
                habilidades.Columns.Add("Nombre", typeof(string));
                habilidades.Columns.Add("Tipo", typeof(string)); habilidades.Columns.Add("Archivo", typeof(string));
                habilidades.Columns.Add("Mime", typeof(string)); habilidades.Columns.Add("Contenido", typeof(byte[]));
                foreach (var h in listaHabilidades)
                    habilidades.Rows.Add(h.Nombre, h.Tipo, (object)h.Archivo ?? DBNull.Value, (object)h.Mime ?? DBNull.Value, (object)h.Contenido ?? DBNull.Value);

                var competencias = new DataTable();
                competencias.Columns.Add("Nombre", typeof(string));
                competencias.Columns.Add("Dominio", typeof(int));
                foreach (dynamic c in listaCompetencias)
                    competencias.Rows.Add(c.Nombre, c.IdDominio);

                var referencias = new DataTable();
                referencias.Columns.Add("Nombre", typeof(string));
                referencias.Columns.Add("Telefono", typeof(string));
                referencias.Columns.Add("Tipo", typeof(int));
                foreach (dynamic r in listaReferencias)
                    referencias.Rows.Add(r.Nombre, r.Telefono, r.IdTipoRef);

                int estadoGuardado = modoEdicion == 1
                    ? ControllerColaboradores.ObtenerEstadoColaborador(idColaboradorActual)
                    : 1;
                bool cambioEstadoPendiente = modoEdicion == 1 && estadoSeleccionado != estadoGuardado;
                string claveAutorizacion = null;
                int idAdministrador = 0;
                if (cambioEstadoPendiente)
                {
                    idAdministrador = ControllerLogin.IdUsuario;
                    if (idAdministrador <= 0)
                        throw new UnauthorizedAccessException("La sesión del administrador no es válida.");

                    using (var autorizacion = new FrmAutorizarEstadoColaborador(
                        txtNombre.Text.Trim(), estadoSeleccionado == 1))
                    {
                        if (autorizacion.ShowDialog(this) != DialogResult.OK)
                            return;
                        claveAutorizacion = autorizacion.ClaveAdministrador;
                    }
                }

                int idGuardado = ControllerColaboradores.GuardarExpediente(
                    modoEdicion == 1,
                    idColaboradorActual,
                    txtNombre.Text.Trim(),
                    txtTelefono.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtDui.Text.Trim(),
                    Convert.ToInt32(cboCargo.SelectedValue),
                    txtObjetivo.Text.Trim(),
                    fotoBytes,
                    Convert.ToInt32(cboDepartamento.SelectedValue),
                    idUsuario,
                    formaciones, experiencias, habilidades, competencias, referencias,
                    modoEdicion == 1 ? estadoSeleccionado : 0,
                    idAdministrador, claveAutorizacion,
                    dtpFechaNacimiento.Checked ? (DateTime?)dtpFechaNacimiento.Value.Date : null,
                    dtpFechaInicioLaboral.Checked ? (DateTime?)dtpFechaInicioLaboral.Value.Date : null);

                if (idGuardado <= 0)
                    throw new InvalidOperationException("No se pudo guardar el expediente.");

                MessageBox.Show(modoEdicion == 1
                        ? "Colaborador actualizado y registrado en el historial."
                        : "Colaborador registrado en el historial correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                formularioPadre?.RefrescarTabla();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se guardaron los cambios.\n\n" + ex.Message,
                    "Operación cancelada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarTodo()
        {
            listaFormaciones.Clear();
            listaExperiencias.Clear();
            experienciaAutomatica = null;
            editFormacion = editExperiencia = editHabilidad = editCompetencia = editReferencia = -1;
            listaHabilidades.Clear();
            listaCompetencias.Clear();
            listaReferencias.Clear();

            ActualizarBadges();
        }

        private void btnCancelar_Click(
            object s,
            EventArgs e)
        {
            this.Hide();
        }
    }
}
