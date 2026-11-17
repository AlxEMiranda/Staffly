using Controlador;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmPerfil : Form
    {
        private byte[] fotoNueva;
        private bool reemplazarFoto;
        private int nacimiento = 1950;
        private string tipoHabilidad = "Blanda";
        private int habilidadEnEdicion;
        private int habilidadCatalogoEnEdicion;
        private Button btnTipoBlandaPerfil, btnTipoTecnicaPerfil, btnAdjuntarCertificadoPerfil;
        private Label lblTipoHabilidadPerfil;
        private byte[] certificadoHabilidadPendiente;
        private string nombreCertificadoHabilidadPendiente, mimeCertificadoHabilidadPendiente;
        private int tipoReferencia = 1;
        private int dominio = -1;
        private bool cargando;
        private byte[] diplomaPendiente;
        private string nombreDiplomaPendiente;
        private string mimeDiplomaPendiente;
        private Button btnAdjuntarDiplomaPerfil;
        private Button btnVerDiplomaPerfil;
        private Label lblDiplomaPerfil;
        private TextBox txtDescripcionExperienciaPerfil;
        private Label lblDescripcionExperienciaPerfil;
        private int diplomaFormacionSeleccionada;

        private int formacionEnEdicion;
        private int experienciaEnEdicion;
        private int competenciaEnEdicion;
        private int referenciaEnEdicion;
        private readonly System.Collections.Generic.Dictionary<string, string> valoresInicialesEdicion = new();
        private FiltroClickPerfil filtroClickPerfil;

        private sealed class FiltroClickPerfil : IMessageFilter
        {
            private readonly FrmPerfil formulario;
            public FiltroClickPerfil(FrmPerfil formulario) { this.formulario = formulario; }
            public bool PreFilterMessage(ref Message mensaje)
            {
                if (mensaje.Msg != 0x0201 || formulario.IsDisposed || !formulario.Visible) return false;
                Control pulsado = Control.FromChildHandle(mensaje.HWnd);
                if (pulsado == null || pulsado.FindForm() != formulario) return false;
                formulario.CancelarEdicionesSinCambiosFuera(pulsado);
                return false;
            }
        }

        private static bool DentroDe(Control control, Control contenedor)
        {
            while (control != null)
            {
                if (control == contenedor) return true;
                control = control.Parent;
            }
            return false;
        }

        private string FirmaEdicion(string tipo)
        {
            switch (tipo)
            {
                case "Formaciones":
                    return string.Join("\u001f", txtInstitucion.Text, txtTituloAcademico.Text,
                    txtAnioInicioFormacion.Text, txtAnioFinFormacion.Text, diplomaPendiente == null ? "" : "documento-nuevo");
                case "Experiencias":
                    return string.Join("\u001f", txtCargo.Text, txtEntidad.Text,
                    txtAnioInicioExp.Text, txtAnioFinExp.Text, txtDescripcionExperienciaPerfil?.Text ?? "");
                case "Competencias": return txtCompetencia.Text + "\u001f" + dominio;
                case "Referencias": return txtNombreRef.Text + "\u001f" + txtTelefonoRef.Text + "\u001f" + tipoReferencia;
                default: return "";
            }
        }

        private bool EdicionSinCambios(string tipo)
        {
            return valoresInicialesEdicion.TryGetValue(tipo, out string firma) && firma == FirmaEdicion(tipo);
        }

        private void RegistrarEdicion(string tipo) => valoresInicialesEdicion[tipo] = FirmaEdicion(tipo);

        private void EstiloExperienciaProtegida(bool protegida)
        {
            foreach (TextBox campo in new[] { txtCargo, txtEntidad, txtAnioInicioExp, txtAnioFinExp })
            {
                campo.ReadOnly = protegida;
                campo.TabStop = !protegida;
                campo.Cursor = protegida ? Cursors.Default : Cursors.IBeam;
                campo.BackColor = protegida ? Color.FromArgb(229, 230, 228) : Color.FromArgb(245, 242, 234);
                campo.ForeColor = protegida ? Color.FromArgb(105, 109, 108) : Color.FromArgb(40, 40, 40);
            }
        }

        private void LimpiarEdicion(string tipo)
        {
            valoresInicialesEdicion.Remove(tipo);
            switch (tipo)
            {
                case "Formaciones":
                    formacionEnEdicion = 0;
                    txtInstitucion.Clear(); txtTituloAcademico.Clear();
                    txtAnioInicioFormacion.Clear(); txtAnioFinFormacion.Clear();
                    diplomaPendiente = null; nombreDiplomaPendiente = mimeDiplomaPendiente = null;
                    diplomaFormacionSeleccionada = 0;
                    ActualizarIndicadorDiploma(null);
                    btnAgregarFormacion.Text = "+ Agregar formación";
                    break;
                case "Experiencias":
                    experienciaEnEdicion = 0;
                    EstiloExperienciaProtegida(false);
                    txtCargo.Clear(); txtEntidad.Clear(); txtAnioInicioExp.Clear(); txtAnioFinExp.Clear();
                    txtDescripcionExperienciaPerfil?.Clear();
                    btnAgregarExperiencia.Text = "+ Agregar experiencia";
                    break;
                case "Competencias": LimpiarEdicionCompetencia(); break;
                case "Referencias": LimpiarEdicionReferencia(); break;
            }
        }

        private void CancelarEdicionesSinCambiosFuera(Control pulsado)
        {
            if (cargando) return;
            foreach (string tipo in new[] { "Formaciones", "Experiencias", "Competencias", "Referencias" })
            {
                Control[] campos = tipo switch
                {
                    "Formaciones" => new Control[] { txtInstitucion, txtTituloAcademico, txtAnioInicioFormacion,
                        txtAnioFinFormacion, btnAdjuntarDiplomaPerfil, btnVerDiplomaPerfil, btnAgregarFormacion },
                    "Experiencias" => new Control[] { txtCargo, txtEntidad, txtAnioInicioExp, txtAnioFinExp,
                        txtDescripcionExperienciaPerfil, btnAgregarExperiencia },
                    "Competencias" => new Control[] { txtCompetencia, btnBasico, btnIntermedio, btnAvanzado,
                        btnAgregarCompetencia },
                    _ => new Control[] { txtNombreRef, txtTelefonoRef, btnPersonal, btnLaboral,
                        btnAgregarReferencia }
                };
                if (!campos.Any(c => c != null && DentroDe(pulsado, c)) && EdicionSinCambios(tipo))
                    LimpiarEdicion(tipo);
            }
        }

        private bool PrepararCambioTarjeta(string tipo, int id)
        {
            int actual = tipo switch
            {
                "Formaciones" => formacionEnEdicion,
                "Experiencias" => experienciaEnEdicion,
                "Competencias" => competenciaEnEdicion,
                "Referencias" => referenciaEnEdicion,
                _ => 0
            };
            if (actual > 0 && actual != id && !EdicionSinCambios(tipo))
            {
                if (MessageBox.Show(this, "Hay cambios sin guardar. ¿Desea descartarlos para abrir otra tarjeta?",
                    "Cambios pendientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return false;
            }
            if (actual > 0 && actual != id) LimpiarEdicion(tipo);
            return true;
        }


        public FrmPerfil()
        {
            InitializeComponent();
            Text = "Mi perfil | Staffly";
            StartPosition = FormStartPosition.CenterParent;
            pnlScrollCuerpo.AutoScroll = true;
            ConfigurarTarjetasVista();
            ConfigurarCamposLaboralesSoloLectura();
            ActivarDobleBuffer();
            ConfigurarDocumentosYExperiencia();
            ConfigurarPanelHabilidades();
            btnActivo.Enabled = btnInactivo.Enabled = false; // El estado requiere autorización administrativa.
            btnAgregarFormacion.Click += (s, e) => Ejecutar(AgregarFormacion);
            btnAgregarExperiencia.Click += (s, e) => Ejecutar(AgregarExperiencia);
            btnAgregarHabilidad.Click += (s, e) => Ejecutar(AgregarHabilidad);
            btnAgregarCompetencia.Click += (s, e) => Ejecutar(AgregarCompetencia);
            btnAgregarReferencia.Click += (s, e) => Ejecutar(AgregarReferencia);
            btnGuardar.Click += (s, e) => Ejecutar(GuardarPersonales);
            btnCancelar.Click += (s, e) => Close();
            btnSubirFoto.Click += (s, e) => ElegirFoto();
            btnPersonal.Click += (s, e) => SeleccionarTipo(1);
            btnLaboral.Click += (s, e) => SeleccionarTipo(2);
            SeleccionarTipo(1);
            btnBasico.Click += (s, e) => SeleccionarDominio(0);
            btnIntermedio.Click += (s, e) => SeleccionarDominio(1);
            btnAvanzado.Click += (s, e) => SeleccionarDominio(2);
            SeleccionarTipoHabilidad("Blanda");
            ConfigurarValidacionesYBusquedas();
            // Registrar Colaborador inicia con dominio Intermedio.
            // Se resuelve por nombre para respetar los IDs reales del catálogo.
            Shown += (s, e) => Ejecutar(() => { if (dominio <= 0) SeleccionarDominio(1); });
            txtObjetivo.MaxLength = 300;
            txtDui.MaxLength = 10;
            txtTelefono.MaxLength = txtTelefonoRef.MaxLength = 9;
            foreach (var campo in new[] { txtAnioInicioFormacion, txtAnioFinFormacion, txtAnioInicioExp, txtAnioFinExp })
            {
                campo.MaxLength = campo == txtAnioFinExp ? 10 : 4;
                campo.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && (!char.IsDigit(e.KeyChar) || e.KeyChar > '9')) e.Handled = true; };
            }
            ActualizarIndicadorDiploma(null);
            Shown += (s, e) => Ejecutar(Cargar);
            Shown += (s, e) =>
            {
                if (filtroClickPerfil == null)
                {
                    filtroClickPerfil = new FiltroClickPerfil(this);
                    Application.AddMessageFilter(filtroClickPerfil);
                }
            };
            FormClosed += (s, e) =>
            {
                if (filtroClickPerfil != null) Application.RemoveMessageFilter(filtroClickPerfil);
                filtroClickPerfil = null;
            };
        }

        // Controles WinForms nativos. No modifica los eventos ni nombres existentes del Designer.
        private void ConfigurarDocumentosYExperiencia()
        {
            tlpFormacion.SuspendLayout();
            try
            {
                // Insertar fila de documentos antes del botón Agregar.
                tlpFormacion.RowStyles.Insert(3, new RowStyle(SizeType.Absolute, 60F));
                tlpFormacion.RowCount = 6;
                tlpFormacion.SetRow(btnAgregarFormacion, 4);
                tlpFormacion.SetRow(pnlListaFormacion, 5);
                var barra = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 2,
                    Margin = new Padding(0, 3, 0, 4)
                };
                barra.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
                barra.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                barra.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
                barra.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                btnAdjuntarDiplomaPerfil = new Button
                {
                    Text = "Adjuntar diploma / certificado",
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(245, 242, 234),
                    ForeColor = Color.FromArgb(45, 45, 45),
                    Font = new Font("Segoe UI", 8.5F),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 5, 0)
                };
                btnAdjuntarDiplomaPerfil.FlatAppearance.BorderColor = Color.FromArgb(220, 213, 198);
                btnAdjuntarDiplomaPerfil.Click += (s, e) => Ejecutar(SeleccionarDiploma);
                btnVerDiplomaPerfil = new Button
                {
                    Text = "Ver diploma",
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(255, 245, 210),
                    Font = new Font("Segoe UI", 8.5F),
                    Cursor = Cursors.Hand,
                    Margin = Padding.Empty,
                    CausesValidation = false
                };
                btnVerDiplomaPerfil.FlatAppearance.BorderSize = 0;
                btnVerDiplomaPerfil.Click += (s, e) => Ejecutar(VerDiploma);
                lblDiplomaPerfil = new Label
                {
                    Text = "PDF, JPG o PNG · máximo 5 MB",
                    Dock = DockStyle.Fill,
                    ForeColor = Color.FromArgb(110, 110, 110),
                    Font = new Font("Segoe UI", 7.5F),
                    AutoEllipsis = true,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                barra.Controls.Add(btnAdjuntarDiplomaPerfil, 0, 0);
                barra.Controls.Add(btnVerDiplomaPerfil, 1, 0);
                barra.Controls.Add(lblDiplomaPerfil, 0, 1);
                barra.SetColumnSpan(lblDiplomaPerfil, 2);
                tlpFormacion.Controls.Add(barra, 0, 3);
            }
            finally { tlpFormacion.ResumeLayout(true); }

            tlpExperiencia.SuspendLayout();
            try
            {
                int filaBoton = tlpExperiencia.GetRow(btnAgregarExperiencia);
                tlpExperiencia.RowStyles.Insert(filaBoton, new RowStyle(SizeType.Absolute, 86F));
                tlpExperiencia.RowCount += 1;
                foreach (Control control in tlpExperiencia.Controls.Cast<Control>().ToArray())
                    if (control != btnAgregarExperiencia && tlpExperiencia.GetRow(control) >= filaBoton)
                        tlpExperiencia.SetRow(control, tlpExperiencia.GetRow(control) + 1);
                tlpExperiencia.SetRow(btnAgregarExperiencia, filaBoton + 1);
                var bloque = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Margin = Padding.Empty };
                bloque.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
                bloque.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                bloque.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                lblDescripcionExperienciaPerfil = new Label { Text = "Descripción (opcional, máximo 500 caracteres)", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8F), ForeColor = Color.FromArgb(100, 100, 100) };
                txtDescripcionExperienciaPerfil = new TextBox { Dock = DockStyle.Fill, Multiline = true, MaxLength = 500, ScrollBars = ScrollBars.Vertical, BackColor = Color.FromArgb(245, 242, 234), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9F) };
                bloque.Controls.Add(lblDescripcionExperienciaPerfil, 0, 0);
                bloque.Controls.Add(txtDescripcionExperienciaPerfil, 0, 1);
                tlpExperiencia.Controls.Add(bloque, 0, filaBoton);
            }
            finally { tlpExperiencia.ResumeLayout(true); }
        }


        private void SeleccionarTipoHabilidad(string tipo)
        {
            tipoHabilidad = tipo;
            if (btnTipoBlandaPerfil == null || btnTipoTecnicaPerfil == null) return;
            foreach (var opcion in new[] { (Boton: btnTipoBlandaPerfil, Activo: tipo == "Blanda"),
                                           (Boton: btnTipoTecnicaPerfil, Activo: tipo == "Tecnica") })
            {
                opcion.Boton.BackColor = opcion.Activo ? Color.FromArgb(32, 32, 32) : Color.FromArgb(238, 234, 224);
                opcion.Boton.ForeColor = opcion.Activo ? Color.White : Color.FromArgb(100, 100, 100);
            }
        }

        private void ConfigurarPanelHabilidades()
        {
            tlpHabilidades.SuspendLayout();
            try
            {
                tlpHabilidades.RowStyles.Clear();
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
                tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                tlpHabilidades.RowCount = 6;
                tlpHabilidades.SetRow(flpHabilidades, 5);
                lblTipoHabilidadPerfil = new Label
                {
                    Text = "Tipo de habilidad",
                    Dock = DockStyle.Fill,
                    ForeColor = Color.FromArgb(110, 110, 110),
                    Font = new Font("Segoe UI", 8.5F),
                    TextAlign = ContentAlignment.BottomLeft
                };
                var opciones = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 1,
                    Margin = new Padding(0, 2, 0, 2)
                };
                opciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                opciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                btnTipoBlandaPerfil = new Button { Text = "Blanda", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, Margin = Padding.Empty };
                btnTipoTecnicaPerfil = new Button { Text = "Técnica", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, Margin = Padding.Empty };
                btnTipoBlandaPerfil.FlatAppearance.BorderSize = btnTipoTecnicaPerfil.FlatAppearance.BorderSize = 0;
                btnTipoBlandaPerfil.Click += (s, e) => SeleccionarTipoHabilidad("Blanda");
                btnTipoTecnicaPerfil.Click += (s, e) => SeleccionarTipoHabilidad("Tecnica");
                opciones.Controls.Add(btnTipoBlandaPerfil, 0, 0);
                opciones.Controls.Add(btnTipoTecnicaPerfil, 1, 0);
                btnAdjuntarCertificadoPerfil = new Button
                {
                    Text = "Adjuntar certificado (opcional)",
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(0, 2, 0, 2),
                    BackColor = Color.FromArgb(245, 242, 234),
                    ForeColor = Color.FromArgb(70, 70, 70)
                };
                btnAdjuntarCertificadoPerfil.FlatAppearance.BorderSize = 0;
                btnAdjuntarCertificadoPerfil.Click += (s, e) => Ejecutar(SeleccionarCertificadoHabilidad);
                tlpHabilidades.Controls.Add(lblTipoHabilidadPerfil, 0, 2);
                tlpHabilidades.Controls.Add(opciones, 0, 3);
                tlpHabilidades.Controls.Add(btnAdjuntarCertificadoPerfil, 0, 4);
                SeleccionarTipoHabilidad("Blanda");
            }
            finally { tlpHabilidades.ResumeLayout(true); }
        }

        private void SeleccionarCertificadoHabilidad()
        {
            using (var dialogo = new OpenFileDialog
            {
                Title = "Adjuntar certificado de habilidad",
                Filter = "PDF e imágenes|*.pdf;*.png;*.jpg;*.jpeg"
            })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                var info = new FileInfo(dialogo.FileName);
                if (info.Length == 0 || info.Length > 5L * 1024 * 1024)
                    throw new ArgumentException("El certificado debe tener contenido y no superar 5 MB.");
                byte[] bytes = File.ReadAllBytes(dialogo.FileName);
                string ext = info.Extension.ToLowerInvariant();
                bool valido = ext == ".pdf" ? bytes.Length >= 5 && bytes[0] == 37 && bytes[1] == 80 && bytes[2] == 68 && bytes[3] == 70 && bytes[4] == 45
                    : ext == ".png" ? bytes.Length >= 8 && bytes[0] == 137 && bytes[1] == 80 && bytes[2] == 78 && bytes[3] == 71
                    : bytes.Length >= 3 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255;
                if (!valido) throw new ArgumentException("El certificado no corresponde a un PDF o imagen válida.");
                certificadoHabilidadPendiente = bytes;
                nombreCertificadoHabilidadPendiente = info.Name;
                mimeCertificadoHabilidadPendiente = ext == ".pdf" ? "application/pdf" : ext == ".png" ? "image/png" : "image/jpeg";
                btnAdjuntarCertificadoPerfil.Text = "Certificado: " + info.Name;
            }
        }

        private void VerCertificadoHabilidad(int id)
        {
            string nombre;
            byte[] contenido = ControllerMiPerfil.ObtenerCertificadoHabilidad(id, out nombre);
            string extension = Path.GetExtension(nombre ?? "").ToLowerInvariant();
            if (extension != ".pdf" && extension != ".png" && extension != ".jpg" && extension != ".jpeg")
                throw new ArgumentException("Formato de certificado no admitido.");
            string ruta = Path.Combine(Path.GetTempPath(), "Staffly_Certificado_" + Guid.NewGuid().ToString("N") + extension);
            File.WriteAllBytes(ruta, contenido);
            Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
        }

        private void ActualizarIndicadorDiploma(string nombre)
        {
            if (lblDiplomaPerfil == null) return;
            lblDiplomaPerfil.Text = string.IsNullOrWhiteSpace(nombre) ? "PDF, JPG o PNG · máximo 5 MB" : "Documento: " + nombre;
            btnVerDiplomaPerfil.Enabled = diplomaPendiente != null ||
                (diplomaFormacionSeleccionada > 0 && !string.IsNullOrWhiteSpace(nombre));
        }

        private void SeleccionarDiploma()
        {
            using (var dialogo = new OpenFileDialog
            {
                Title = "Seleccionar diploma o certificado",
                Filter = "PDF e imágenes|*.pdf;*.png;*.jpg;*.jpeg"
            })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                var info = new FileInfo(dialogo.FileName);
                if (info.Length == 0 || info.Length > 5L * 1024 * 1024)
                    throw new ArgumentException("El documento debe tener contenido y no superar 5 MB.");
                string ext = info.Extension.ToLowerInvariant();
                string mime = ext == ".pdf" ? "application/pdf" : ext == ".png" ? "image/png" : "image/jpeg";
                byte[] bytes = File.ReadAllBytes(dialogo.FileName);
                // Comprobación mínima de firma: no confiar únicamente en la extensión.
                bool valido = ext == ".pdf" ? bytes.Length >= 5 && bytes[0] == 37 && bytes[1] == 80 && bytes[2] == 68 && bytes[3] == 70 && bytes[4] == 45
                    : ext == ".png" ? bytes.Length >= 8 && bytes[0] == 137 && bytes[1] == 80 && bytes[2] == 78 && bytes[3] == 71
                    : bytes.Length >= 3 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255;
                if (!valido) throw new ArgumentException("El archivo no corresponde a un PDF o imagen válida.");
                diplomaPendiente = bytes;
                nombreDiplomaPendiente = info.Name;
                mimeDiplomaPendiente = mime;
                ActualizarIndicadorDiploma(info.Name);
            }
        }

        private void VerDiploma()
        {
            byte[] contenido = diplomaPendiente;
            string nombre = nombreDiplomaPendiente;
            if (contenido == null)
            {
                if (diplomaFormacionSeleccionada <= 0)
                    throw new InvalidOperationException("Seleccione una formación con diploma o adjunte un documento.");
                contenido = ControllerMiPerfil.ObtenerDiploma(diplomaFormacionSeleccionada, out nombre);
            }
            string extension = Path.GetExtension(nombre ?? "").ToLowerInvariant();
            if (extension != ".pdf" && extension != ".png" && extension != ".jpg" && extension != ".jpeg")
                throw new ArgumentException("Formato de documento no admitido.");
            string ruta = Path.Combine(Path.GetTempPath(), "Staffly_Diploma_" + Guid.NewGuid().ToString("N") + extension);
            File.WriteAllBytes(ruta, contenido);
            Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
        }

        private void Ejecutar(Action accion)
        {
            try { if (!cargando) accion(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private static string Valor(DataRow r, string campo) => r.Table.Columns.Contains(campo) && r[campo] != DBNull.Value ? Convert.ToString(r[campo]) : "";
        private static int Entero(DataRow r, string campo)
        {
            if (r.Table.Columns.Contains(campo) && r[campo] != DBNull.Value && r[campo] is bool valorBooleano)
                return valorBooleano ? 1 : 0;
            return int.TryParse(Valor(r, campo), out int n) ? n : 0;
        }
        private static void Vincular(ComboBox combo, DataTable tabla, string id, string texto)
        {
            combo.DisplayMember = texto; combo.ValueMember = id; combo.DataSource = tabla;
            combo.DropDownStyle = ComboBoxStyle.DropDown;
            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            combo.AutoCompleteSource = AutoCompleteSource.ListItems;
            combo.SelectedIndex = -1;
        }
        private static int IdCombo(ComboBox combo)
        {
            if (combo.SelectedItem is DataRowView fila &&
                string.Equals(combo.Text.Trim(), Convert.ToString(fila[combo.DisplayMember])?.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                int.TryParse(Convert.ToString(fila[combo.ValueMember]), out int id)) return id;
            return 0;
        }
        // Apariencia de campos informativos: el usuario no puede cambiar cargo,
        // departamento ni estado desde Mi Perfil.
        private void ConfigurarCamposLaboralesSoloLectura()
        {
            // Nombre y DUI son datos identificativos: se muestran pero no se editan desde Mi Perfil.
            foreach (TextBox campo in new[] { txtNombre, txtDui })
            {
                campo.ReadOnly = true;
                campo.TabStop = false;
                campo.Cursor = Cursors.Default;
                campo.BackColor = Color.FromArgb(235, 235, 232);
                campo.ForeColor = Color.FromArgb(100, 100, 100);
                campo.ShortcutsEnabled = false;
            }

            foreach (ComboBox combo in new[] { cboDepartamento, cboCargo })
            {
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
                combo.TabStop = false;
                combo.Cursor = Cursors.Default;
                combo.BackColor = Color.FromArgb(235, 235, 232);
                combo.ForeColor = Color.FromArgb(100, 100, 100);
                combo.FlatStyle = FlatStyle.Flat;
                combo.KeyDown += (sender, e) => { e.SuppressKeyPress = true; e.Handled = true; };
                combo.MouseWheel += (sender, e) => { if (e is HandledMouseEventArgs rueda) rueda.Handled = true; };
                combo.DropDown += (sender, e) => combo.DroppedDown = false;
                combo.Enter += (sender, e) => { if (btnGuardar.CanFocus) btnGuardar.Focus(); };
            }
            foreach (Button boton in new[] { btnActivo, btnInactivo })
            {
                boton.Enabled = false;
                boton.TabStop = false;
                boton.Cursor = Cursors.Default;
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 0;
            }
        }

        private void ActualizarEstadoVisual(int estado)
        {
            bool activo = estado == 1;
            btnActivo.BackColor = activo ? Color.FromArgb(45, 45, 45) : Color.FromArgb(235, 235, 232);
            btnInactivo.BackColor = activo ? Color.FromArgb(235, 235, 232) : Color.FromArgb(45, 45, 45);
            btnActivo.ForeColor = activo ? Color.White : Color.FromArgb(110, 110, 110);
            btnInactivo.ForeColor = activo ? Color.FromArgb(110, 110, 110) : Color.White;
            lblEstado.Text = activo ? "Activo · Solo lectura" : "Inactivo · Solo lectura";
        }

        private void Cargar()
        {
            cargando = true;
            try
            {
                Vincular(cboDepartamento, ControllerMiPerfil.ObtenerDepartamentos(), "id_departamento", "departamento");
                Vincular(cboCargo, ControllerMiPerfil.ObtenerCargos(), "id_cargo", "cargo");
                PrepararCombo(cboDepartamento, "Seleccione un departamento...");
                PrepararCombo(cboCargo, "Seleccione un cargo...");
                ConfigurarCamposLaboralesSoloLectura();
                DataTable tabla = ControllerMiPerfil.Obtener();
                DataRow r = tabla.Rows[0];
                if (r["id_colaborador"] == DBNull.Value)
                    throw new InvalidOperationException("Tu cuenta no está vinculada a un colaborador. Solicita al administrador que la vincule.");
                txtNombre.Text = Valor(r, "nombre"); txtEmail.Text = Valor(r, "correo");
                txtTelefono.Text = Valor(r, "telefono"); txtDui.Text = Valor(r, "dui");
                txtObjetivo.Text = Valor(r, "biografia");
                cboDepartamento.SelectedValue = Entero(r, "id_departamento");
                cboCargo.SelectedValue = Entero(r, "id_cargo");
                if (r.Table.Columns.Contains("fecha_nacimiento") && r["fecha_nacimiento"] != DBNull.Value)
                    nacimiento = Convert.ToDateTime(r["fecha_nacimiento"]).Year;
                if (r.Table.Columns.Contains("foto") && r["foto"] != DBNull.Value)
                    lblFotoInfo.Text = "Fotografía registrada";
                ActualizarEstadoVisual(Entero(r, "id_estado_colaborador"));
                RefrescarListas();
            }
            finally { cargando = false; }
        }
        private void RefrescarListas()
        {
            MostrarLista(tlpItemsFormacion, ControllerMiPerfil.ObtenerFormaciones(), "Formaciones", "Institucion", "Titulo");
            MostrarLista(tlpItemsExperiencia, ControllerMiPerfil.ObtenerExperiencias(), "Experiencias", "Cargo", "Entidad");
            MostrarHabilidades();
            MostrarLista(tlpItemsCompetencias, ControllerMiPerfil.ObtenerCompetencias(), "Competencias", "Nombre", "Dominio");
            MostrarLista(tlpItemsReferencias, ControllerMiPerfil.ObtenerReferencias(), "Referencias", "Nombre", "Telefono");
        }
        private void ActivarDobleBuffer()
        {
            foreach (Control control in new Control[] { pnlScrollCuerpo, tlpCuerpo, tlpMedio,
                tlpDerecha, tlpItemsFormacion, tlpItemsExperiencia,
                tlpItemsCompetencias, tlpItemsReferencias, flpHabilidades })
            {
                var propiedad = typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                propiedad?.SetValue(control, true);
            }
        }
        // Solo reconstruir la lista que cambió; las demás conservan sus controles.
        private void RefrescarSeccion(string tipo)
        {
            int scrollAnterior = pnlScrollCuerpo.VerticalScroll.Value;
            pnlScrollCuerpo.SuspendLayout();
            try
            {
                switch (tipo)
                {
                    case "Formaciones":
                        MostrarLista(tlpItemsFormacion, ControllerMiPerfil.ObtenerFormaciones(), "Formaciones", "Institucion", "Titulo");
                        break;
                    case "Experiencias":
                        MostrarLista(tlpItemsExperiencia, ControllerMiPerfil.ObtenerExperiencias(), "Experiencias", "Cargo", "Entidad");
                        break;
                    case "Habilidades":
                        MostrarHabilidades();
                        AjustarAlturasTarjetas();
                        break;
                    case "Competencias":
                        MostrarLista(tlpItemsCompetencias, ControllerMiPerfil.ObtenerCompetencias(), "Competencias", "Nombre", "Dominio");
                        break;
                    case "Referencias":
                        MostrarLista(tlpItemsReferencias, ControllerMiPerfil.ObtenerReferencias(), "Referencias", "Nombre", "Telefono");
                        break;
                }
            }
            finally
            {
                pnlScrollCuerpo.ResumeLayout(true);
                if (pnlScrollCuerpo.IsHandleCreated)
                {
                    int maximo = Math.Max(0, pnlScrollCuerpo.VerticalScroll.Maximum - pnlScrollCuerpo.VerticalScroll.LargeChange + 1);
                    pnlScrollCuerpo.AutoScrollPosition = new Point(0, Math.Min(scrollAnterior, maximo));
                }
            }
        }
        // Tarjetas nativas con la misma estructura visual de Registrar Colaboradores.
        private void ConfigurarTarjetasVista()
        {
            foreach (var lista in new[] { tlpItemsFormacion, tlpItemsExperiencia, tlpItemsCompetencias, tlpItemsReferencias })
            {
                lista.Dock = DockStyle.Top;
                lista.AutoSize = true;
                lista.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                lista.Padding = new Padding(0, 4, 0, 4);
                lista.BackColor = Color.White;
            }
            // Un solo scroll vertical en el cuerpo; evita tarjetas cortadas dentro de listas.
            foreach (Panel zona in new[] { pnlListaFormacion, pnlListaExperiencia, pnlListaCompetencias, pnlListaReferencias })
            {
                zona.AutoScroll = false;
                zona.Padding = Padding.Empty;
            }
            flpHabilidades.AutoScroll = false;
            flpHabilidades.WrapContents = true;
            flpHabilidades.BackColor = Color.White;
            tlpCuerpo.AutoScroll = false;
            pnlScrollCuerpo.AutoScroll = true;
            tlpCuerpo.Dock = DockStyle.Top;
            tlpCuerpo.AutoSize = false;
            tlpCuerpo.RowStyles[0].SizeType = SizeType.Percent;
            tlpCuerpo.RowStyles[0].Height = 100F;
            tlpMedio.RowStyles[0] = new RowStyle(SizeType.Absolute, 490F);
            tlpMedio.RowStyles[1] = new RowStyle(SizeType.Absolute, 490F);
            tlpDerecha.RowStyles[0] = new RowStyle(SizeType.Absolute, 310F);
            tlpDerecha.RowStyles[1] = new RowStyle(SizeType.Absolute, 380F);
            tlpDerecha.RowStyles[2] = new RowStyle(SizeType.Absolute, 380F);
        }

        private void AjustarAlturasTarjetas()
        {
            if (IsDisposed || Disposing) return;
            int formacion = Math.Max(410, 315 + tlpItemsFormacion.Controls.Count * 57);
            int experiencia = Math.Max(450, 345 + tlpItemsExperiencia.Controls.Count * 57);
            int habilidades = Math.Max(300, 215 + (int)Math.Ceiling(flpHabilidades.Controls.Count / 2.0) * 40);
            int competencias = Math.Max(285, 215 + tlpItemsCompetencias.Controls.Count * 57);
            int referencias = Math.Max(285, 215 + tlpItemsReferencias.Controls.Count * 57);
            tlpMedio.RowStyles[0].Height = formacion + 8;
            tlpMedio.RowStyles[1].Height = experiencia + 8;
            tlpDerecha.RowStyles[0].Height = habilidades + 8;
            tlpDerecha.RowStyles[1].Height = competencias + 8;
            tlpDerecha.RowStyles[2].Height = referencias + 8;
            int alto = Math.Max(1030, Math.Max(formacion + experiencia + 32, habilidades + competencias + referencias + 40) + 24);
            tlpCuerpo.MinimumSize = new Size(1040, alto);
            tlpCuerpo.Height = alto;
            pnlScrollCuerpo.AutoScrollMinSize = new Size(1040, alto);
        }

        private void MostrarLista(TableLayoutPanel panel, DataTable tabla, string tipo, string campo1, string campo2)
        {
            panel.SuspendLayout();
            try
            {
                panel.Controls.Clear();
                panel.RowStyles.Clear();
                panel.RowCount = 0;
                panel.ColumnCount = 1;
                if (panel.ColumnStyles.Count == 0)
                    panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                foreach (DataRow r in tabla.Rows)
                {
                    int id = Entero(r, "Id");
                    bool experienciaProtegida = tipo == "Experiencias" && Entero(r, "EsAutomatica") == 1;
                    string descripcion = Valor(r, campo1) + " · " + Valor(r, campo2);
                    if (tipo == "Referencias")
                        descripcion += " · " + (Entero(r, "Tipo") == 2 ? "Laboral" : "Personal");
                    var tarjeta = new TableLayoutPanel
                    {
                        ColumnCount = 3,
                        RowCount = 1,
                        Height = 46,
                        MinimumSize = new Size(0, 46),
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0, 0, 0, 8),
                        BackColor = Color.FromArgb(245, 242, 234),
                        Cursor = Cursors.Hand
                    };
                    tarjeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                    tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4));
                    tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                    tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 43));
                    tarjeta.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(247, 201, 72), Margin = Padding.Empty }, 0, 0);
                    var titulo = new Label
                    {
                        Text = descripcion,
                        Dock = DockStyle.Fill,
                        AutoEllipsis = true,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(12, 0, 4, 0),
                        Font = new Font("Segoe UI", 9F),
                        ForeColor = Color.FromArgb(50, 50, 50),
                        Cursor = Cursors.Hand
                    };
                    Action editar = () =>
                    {
                        if (!PrepararCambioTarjeta(tipo, id)) return;
                        if (tipo == "Formaciones")
                        {
                            formacionEnEdicion = id;
                            txtInstitucion.Text = Valor(r, "Institucion");
                            txtTituloAcademico.Text = Valor(r, "Titulo");
                            txtAnioInicioFormacion.Text = Valor(r, "Inicio");
                            txtAnioFinFormacion.Text = Valor(r, "Fin");
                            diplomaPendiente = null;
                            nombreDiplomaPendiente = mimeDiplomaPendiente = null;
                            diplomaFormacionSeleccionada = id;
                            ActualizarIndicadorDiploma(Valor(r, "Diploma"));
                            btnAgregarFormacion.Text = "✓ Actualizar formación";
                            RegistrarEdicion("Formaciones");
                            txtInstitucion.Focus();
                        }
                        else if (tipo == "Experiencias")
                        {
                            experienciaEnEdicion = id;
                            txtCargo.Text = Valor(r, "Cargo");
                            txtEntidad.Text = Valor(r, "Entidad");
                            txtAnioInicioExp.Text = Valor(r, "Inicio");
                            txtAnioFinExp.Text = Valor(r, "Fin");
                            if (txtDescripcionExperienciaPerfil != null)
                                txtDescripcionExperienciaPerfil.Text = Valor(r, "Descripcion");
                            btnAgregarExperiencia.Text = experienciaProtegida ? "✓ Guardar descripción" : "✓ Actualizar experiencia";
                            EstiloExperienciaProtegida(experienciaProtegida);
                            RegistrarEdicion("Experiencias");
                            if (experienciaProtegida) txtDescripcionExperienciaPerfil.Focus();
                            else txtCargo.Focus();
                        }
                        else if (tipo == "Competencias")
                        {
                            competenciaEnEdicion = id;
                            txtCompetencia.Text = Valor(r, "Nombre");
                            int idDominio = Entero(r, "IdDominio");
                            SeleccionarDominioPorId(idDominio);
                            btnAgregarCompetencia.Text = "✓ Actualizar competencia";
                            RegistrarEdicion("Competencias");
                            txtCompetencia.Focus();
                        }
                        else if (tipo == "Referencias")
                        {
                            referenciaEnEdicion = id;
                            txtNombreRef.Text = Valor(r, "Nombre");
                            txtTelefonoRef.Text = Valor(r, "Telefono");
                            SeleccionarTipo(Entero(r, "Tipo") == 2 ? 2 : 1);
                            btnAgregarReferencia.Text = "✓ Actualizar referencia";
                            RegistrarEdicion("Referencias");
                            txtNombreRef.Focus();
                        }
                    };
                    if (tipo == "Formaciones" || tipo == "Experiencias" || tipo == "Competencias" || tipo == "Referencias")
                    {
                        titulo.Click += (s, e) => editar();
                        tarjeta.Click += (s, e) => editar();
                    }
                    tarjeta.Controls.Add(titulo, 1, 0);
                    var quitar = new Button
                    {
                        Text = "×",
                        Dock = DockStyle.Fill,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 15F),
                        BackColor = Color.FromArgb(245, 242, 234),
                        ForeColor = Color.FromArgb(95, 95, 95),
                        Cursor = Cursors.Hand,
                        Margin = Padding.Empty
                    };
                    quitar.FlatAppearance.BorderSize = 0;
                    quitar.Click += (s, e) => Ejecutar(() =>
                    {
                        if (MessageBox.Show(this, "¿Eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                        if (tipo == "Referencias") ControllerMiPerfil.EliminarReferencia(id);
                        else ControllerMiPerfil.Eliminar(tipo, id);
                        if (tipo == "Competencias" && competenciaEnEdicion == id) LimpiarEdicionCompetencia();
                        if (tipo == "Referencias" && referenciaEnEdicion == id) LimpiarEdicionReferencia();
                        RefrescarSeccion(tipo);
                    });
                    if (experienciaProtegida)
                    {
                        quitar.Enabled = false;
                        quitar.Visible = false;
                        quitar.TabStop = false;
                    }
                    tarjeta.Controls.Add(quitar, 2, 0);
                    panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 57));
                    panel.Controls.Add(tarjeta, 0, panel.RowCount++);
                }
                if (tabla.Rows.Count == 0)
                {
                    panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
                    panel.Controls.Add(new Label
                    {
                        Text = "Todavía no hay registros agregados.",
                        Dock = DockStyle.Fill,
                        ForeColor = Color.FromArgb(130, 130, 130),
                        TextAlign = ContentAlignment.MiddleCenter
                    }, 0, panel.RowCount++);
                }
                ActualizarContadoresVista();
            }
            finally { panel.ResumeLayout(true); }
            AjustarAlturasTarjetas();
        }

        private void LimpiarEdicionHabilidad()
        {
            habilidadEnEdicion = 0;
            habilidadCatalogoEnEdicion = 0;
            nombreHabilidadInicialEdicion = "";
            txtHabilidad.ReadOnly = false;
            txtHabilidad.TabStop = true;
            txtHabilidad.BackColor = Color.FromArgb(245, 242, 234);
            txtHabilidad.Clear();
            certificadoHabilidadPendiente = null;
            nombreCertificadoHabilidadPendiente = mimeCertificadoHabilidadPendiente = null;
            btnAdjuntarCertificadoPerfil.Text = "Adjuntar certificado (opcional)";
            btnAgregarHabilidad.Text = "+";
            SeleccionarTipoHabilidad("Blanda");
        }

        private void EditarHabilidad(DataRow fila)
        {
            int id = Entero(fila, "Id");
            if (habilidadEnEdicion == id) { LimpiarEdicionHabilidad(); return; }
            if (habilidadEnEdicion != 0 &&
                (certificadoHabilidadPendiente != null ||
                 !string.Equals(tipoHabilidad, tipoHabilidadInicialEdicion, StringComparison.Ordinal) ||
                 !string.Equals(txtHabilidad.Text.Trim(), nombreHabilidadInicialEdicion, StringComparison.Ordinal)))
            {
                if (MessageBox.Show(this, "Hay cambios de habilidad sin guardar. ¿Descartarlos?",
                    "Cambios pendientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }
            LimpiarEdicionHabilidad();
            habilidadEnEdicion = id;
            habilidadCatalogoEnEdicion = Entero(fila, "IdCatalogo");
            txtHabilidad.Text = Valor(fila, "Nombre");
            // Se permite elegir otra habilidad del catálogo sin renombrar la compartida.
            txtHabilidad.ReadOnly = false;
            txtHabilidad.TabStop = true;
            txtHabilidad.BackColor = Color.FromArgb(245, 242, 234);
            nombreHabilidadInicialEdicion = txtHabilidad.Text.Trim();
            SeleccionarTipoHabilidad(Valor(fila, "Tipo") == "Tecnica" ? "Tecnica" : "Blanda");
            tipoHabilidadInicialEdicion = tipoHabilidad;
            btnAgregarHabilidad.Text = "✓";
            btnAdjuntarCertificadoPerfil.Text = string.IsNullOrWhiteSpace(Valor(fila, "Certificado"))
                ? "Adjuntar certificado (opcional)" : "Reemplazar certificado (opcional)";
        }

        private string tipoHabilidadInicialEdicion = "Blanda";
        private string nombreHabilidadInicialEdicion = "";

        private void MostrarHabilidades()
        {
            flpHabilidades.SuspendLayout();
            try
            {
                flpHabilidades.Controls.Clear();
                foreach (DataRow r in ControllerMiPerfil.ObtenerHabilidades().Rows)
                {
                    int id = Entero(r, "Id");
                    var chip = new FlowLayoutPanel
                    {
                        AutoSize = true,
                        WrapContents = false,
                        BackColor = Color.FromArgb(253, 243, 205),
                        Margin = new Padding(0, 2, 8, 8),
                        Padding = new Padding(10, 3, 4, 3)
                    };
                    var etiquetaHabilidad = new Label
                    {
                        Text = Valor(r, "Nombre") + " · " + (Valor(r, "Tipo") == "Tecnica" ? "Técnica" : "Blanda"),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 9F),
                        Margin = new Padding(0, 5, 5, 4),
                        Cursor = Cursors.Hand
                    };
                    etiquetaHabilidad.Click += (s, e) => EditarHabilidad(r);
                    chip.Cursor = Cursors.Hand;
                    chip.Click += (s, e) => EditarHabilidad(r);
                    chip.Controls.Add(etiquetaHabilidad);
                    var quitar = new Button
                    {
                        Text = "×",
                        Size = new Size(24, 25),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(253, 243, 205),
                        Cursor = Cursors.Hand,
                        Margin = Padding.Empty
                    };
                    quitar.FlatAppearance.BorderSize = 0;
                    quitar.Click += (s, e) => Ejecutar(() =>
                    {
                        if (MessageBox.Show(this, "¿Eliminar habilidad?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            ControllerMiPerfil.Eliminar("Habilidades", id);
                            if (habilidadEnEdicion == id) LimpiarEdicionHabilidad();
                            RefrescarSeccion("Habilidades");
                        }
                    });
                    if (!string.IsNullOrWhiteSpace(Valor(r, "Certificado")))
                    {
                        var ver = new Button
                        {
                            Text = "Ver certificado",
                            AutoSize = true,
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.FromArgb(245, 242, 234),
                            ForeColor = Color.FromArgb(45, 45, 45),
                            Margin = Padding.Empty
                        };
                        ver.FlatAppearance.BorderSize = 0;
                        ver.Click += (s, e) => Ejecutar(() => VerCertificadoHabilidad(id));
                        chip.Controls.Add(ver);
                    }
                    chip.Controls.Add(quitar);
                    flpHabilidades.Controls.Add(chip);
                }
                ActualizarContadoresVista();
            }
            finally { flpHabilidades.ResumeLayout(true); }
        }

        private void ActualizarContadoresVista()
        {
            lblBadgeFormacion.Text = tlpItemsFormacion.Controls.Count.ToString();
            lblBadgeExperiencia.Text = tlpItemsExperiencia.Controls.Count.ToString();
            lblBadgeHabilidades.Text = flpHabilidades.Controls.Count.ToString();
            lblBadgeCompetencias.Text = tlpItemsCompetencias.Controls.Count.ToString();
            lblBadgeReferencias.Text = tlpItemsReferencias.Controls.Count.ToString();
            // El ajuste se hace al finalizar la actualización, sin invocaciones repetidas.
        }
        private int Anio(TextBox caja, string nombre)
        {
            if (caja.Text.Length != 4 || !int.TryParse(caja.Text, out int n) || n < 1950 || n > DateTime.Now.Year || n < nacimiento)
                throw new ArgumentException(nombre + ": debe ser un año válido entre " + Math.Max(1950, nacimiento) + " y " + DateTime.Now.Year + ".");
            return n;
        }
        private static string TextoValido(string valor, string nombre, int maximo)
        {
            valor = Regex.Replace((valor ?? "").Trim(), @"\s+", " ");
            if (valor.Length < 2 || valor.Length > maximo || !Regex.IsMatch(valor, @"\p{L}") ||
                Regex.IsMatch(valor, @"[\p{Cc}<>]"))
                throw new ArgumentException($"{nombre} debe contener entre 2 y {maximo} caracteres válidos.");
            return valor;
        }

        private void AgregarFormacion()
        {
            string institucion = TextoValido(txtInstitucion.Text, "La institución", 120);
            string titulo = TextoValido(txtTituloAcademico.Text, "El título", 120);
            int inicio = Anio(txtAnioInicioFormacion, "Inicio de formación");
            int fin = Anio(txtAnioFinFormacion, "Fin de formación");
            if (fin < inicio) throw new ArgumentException("El año final debe ser mayor o igual al inicial.");
            bool cambiar = diplomaPendiente != null;
            ControllerMiPerfil.GuardarFormacion(formacionEnEdicion, institucion, titulo, inicio, fin,
                diplomaPendiente, nombreDiplomaPendiente, mimeDiplomaPendiente, cambiar);
            valoresInicialesEdicion.Remove("Formaciones");
            formacionEnEdicion = 0;
            diplomaFormacionSeleccionada = 0;
            diplomaPendiente = null;
            nombreDiplomaPendiente = mimeDiplomaPendiente = null;
            ActualizarIndicadorDiploma(null);
            btnAgregarFormacion.Text = "+ Agregar formación";
            txtInstitucion.Clear(); txtTituloAcademico.Clear(); txtAnioInicioFormacion.Clear(); txtAnioFinFormacion.Clear();
            RefrescarSeccion("Formaciones");
        }

        private void AgregarExperiencia()
        {
            string descripcion = (txtDescripcionExperienciaPerfil?.Text ?? "").Trim();
            if (descripcion.Length > 500) throw new ArgumentException("La descripción no puede superar 500 caracteres.");
            bool protegida = experienciaEnEdicion > 0 &&
                ControllerMiPerfil.ObtenerExperiencias().Rows.Cast<DataRow>().Any(r =>
                    Entero(r, "Id") == experienciaEnEdicion && Entero(r, "EsAutomatica") == 1);
            if (protegida)
                ControllerMiPerfil.GuardarDescripcionExperiencia(experienciaEnEdicion, descripcion);
            else
            {
                string cargo = TextoValido(txtCargo.Text, "El cargo", 120);
                string entidad = TextoValido(txtEntidad.Text, "La empresa o entidad", 150);
                int inicio = Anio(txtAnioInicioExp, "Inicio de experiencia");
                string textoFin = (txtAnioFinExp.Text ?? "").Trim();
                int? fin = string.IsNullOrEmpty(textoFin) ||
                    string.Equals(textoFin, "Actualidad", StringComparison.OrdinalIgnoreCase)
                    ? (int?)null : Anio(txtAnioFinExp, "Fin de experiencia");
                if (fin.HasValue && fin.Value < inicio)
                    throw new ArgumentException("El año final no puede ser anterior al inicial.");
                ControllerMiPerfil.GuardarExperiencia(experienciaEnEdicion, cargo, entidad, inicio, fin, descripcion);
            }
            valoresInicialesEdicion.Remove("Experiencias");
            experienciaEnEdicion = 0;
            btnAgregarExperiencia.Text = "+ Agregar experiencia";
            EstiloExperienciaProtegida(false);
            txtCargo.Clear(); txtEntidad.Clear(); txtAnioInicioExp.Clear(); txtAnioFinExp.Clear();
            txtDescripcionExperienciaPerfil?.Clear();
            RefrescarSeccion("Experiencias");
        }

        // Misma equivalencia que Registrar: ignora tildes, mayúsculas y espacios repetidos.
        private static bool CoincideNombreCatalogo(string a, string b)
        {
            Func<string, string> normalizar = valor =>
            {
                string limpio = Regex.Replace((valor ?? "").Trim(), @"\s+", " ")
                    .Normalize(NormalizationForm.FormD);
                return new string(limpio.Where(c =>
                    CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    .ToArray()).Normalize(NormalizationForm.FormC);
            };
            return string.Equals(normalizar(a), normalizar(b), StringComparison.OrdinalIgnoreCase);
        }

        private int BuscarOCrear(string tipo, string nombre)
        {
            nombre = (nombre ?? "").Trim();
            if (nombre.Length < 2) throw new ArgumentException("Escriba un nombre válido.");
            DataTable tabla = ControllerMiPerfil.Catalogo(tipo);
            foreach (DataRow r in tabla.Rows)
                if (CoincideNombreCatalogo(Valor(r, "Nombre"), nombre)) return Entero(r, "Id");
            if (MessageBox.Show(this, "'" + nombre + "' no existe en el catálogo. ¿Desea agregarlo?", "Nuevo elemento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return 0; // Cancelación normal: no se guarda ni se muestra error.
            return ControllerMiPerfil.CrearElementoCatalogo(tipo, nombre);
        }
        private void AgregarHabilidad()
        {
            int id;
            id = BuscarOCrear("Habilidades", txtHabilidad.Text);
            if (id <= 0) { LimpiarEdicionHabilidad(); return; }
            if (habilidadEnEdicion > 0)
                ControllerMiPerfil.ActualizarHabilidadPerfil(habilidadEnEdicion, id, tipoHabilidad,
                    certificadoHabilidadPendiente, nombreCertificadoHabilidadPendiente, mimeCertificadoHabilidadPendiente);
            else
                ControllerMiPerfil.GuardarHabilidadConCertificado(id, tipoHabilidad, certificadoHabilidadPendiente,
                    nombreCertificadoHabilidadPendiente, mimeCertificadoHabilidadPendiente);
            LimpiarEdicionHabilidad();
            ConfigurarSugerencias(txtHabilidad, () => ControllerMiPerfil.ObtenerCatalogoHabilidades());
            RefrescarSeccion("Habilidades");
        }

        private void SeleccionarDominioPorId(int id)
        {
            var tabla = ControllerMiPerfil.ObtenerCatalogoDominios();
            DataRow fila = tabla.Rows.Cast<DataRow>().FirstOrDefault(r => Entero(r, "Id") == id);
            if (fila == null) throw new ArgumentException("El dominio no existe en el catálogo.");
            dominio = id;
            string nombre = Valor(fila, "Nombre").Trim();
            bool basico = nombre.Equals("Básico", StringComparison.OrdinalIgnoreCase) || nombre.Equals("Basico", StringComparison.OrdinalIgnoreCase);
            bool intermedio = nombre.Equals("Intermedio", StringComparison.OrdinalIgnoreCase);
            bool avanzado = nombre.Equals("Avanzado", StringComparison.OrdinalIgnoreCase);
            foreach (var opcion in new[] { (Boton: btnBasico, Seleccionado: basico),
                                          (Boton: btnIntermedio, Seleccionado: intermedio),
                                          (Boton: btnAvanzado, Seleccionado: avanzado) })
            {
                opcion.Boton.BackColor = opcion.Seleccionado ? Color.FromArgb(32, 32, 32) : Color.FromArgb(238, 234, 224);
                opcion.Boton.ForeColor = opcion.Seleccionado ? Color.White : Color.FromArgb(100, 100, 100);
                opcion.Boton.FlatStyle = FlatStyle.Flat;
                opcion.Boton.FlatAppearance.BorderSize = 0;
            }
        }
        private void SeleccionarDominio(int posicion)
        {
            string esperado = posicion == 0 ? "Basico" : posicion == 1 ? "Intermedio" : "Avanzado";
            var tabla = ControllerMiPerfil.ObtenerCatalogoDominios();
            var fila = tabla.Rows.Cast<DataRow>().FirstOrDefault(r =>
            {
                string nombre = Valor(r, "Nombre").Trim().Normalize(NormalizationForm.FormD);
                nombre = new string(nombre.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
                return nombre.Equals(esperado, StringComparison.OrdinalIgnoreCase);
            });
            if (fila == null) throw new ArgumentException("No se encontró el dominio " + esperado + " en el catálogo.");
            SeleccionarDominioPorId(Entero(fila, "Id"));
        }
        private void AgregarCompetencia()
        {
            if (dominio <= 0) throw new ArgumentException("Seleccione el dominio de la competencia.");
            int id = BuscarOCrear("Competencias", txtCompetencia.Text);
            if (id <= 0) { LimpiarEdicionCompetencia(); return; }
            if (competenciaEnEdicion > 0)
                ControllerMiPerfil.ActualizarCompetencia(competenciaEnEdicion, id, dominio);
            else
                ControllerMiPerfil.GuardarCatalogo("Competencias", id, "", dominio);
            LimpiarEdicionCompetencia(); ConfigurarSugerencias(txtCompetencia, () => ControllerMiPerfil.ObtenerCatalogoCompetencias()); RefrescarSeccion("Competencias");
        }
        private void SeleccionarTipo(int tipo)
        {
            tipoReferencia = tipo;
            foreach (var opcion in new[] { (Boton: btnPersonal, Seleccionado: tipo == 1),
                                           (Boton: btnLaboral, Seleccionado: tipo == 2) })
            {
                opcion.Boton.FlatStyle = FlatStyle.Flat;
                opcion.Boton.FlatAppearance.BorderSize = 0;
                opcion.Boton.BackColor = opcion.Seleccionado ? Color.FromArgb(32, 32, 32) : Color.FromArgb(238, 234, 224);
                opcion.Boton.ForeColor = opcion.Seleccionado ? Color.White : Color.FromArgb(100, 100, 100);
            }
        }
        private void AgregarReferencia()
        {
            if (!Regex.IsMatch(txtNombreRef.Text.Trim(), @"^[\p{L}][\p{L} '\-]{2,99}$")) throw new ArgumentException("Nombre de referencia inválido.");
            if (!Regex.IsMatch(txtTelefonoRef.Text.Trim(), @"^[267]\d{3}-\d{4}$")) throw new ArgumentException("Teléfono de referencia inválido (0000-0000).");
            if (referenciaEnEdicion > 0)
                ControllerMiPerfil.ActualizarReferencia(referenciaEnEdicion, txtNombreRef.Text, txtTelefonoRef.Text, tipoReferencia);
            else
                ControllerMiPerfil.GuardarReferencia(txtNombreRef.Text, txtTelefonoRef.Text, tipoReferencia);
            LimpiarEdicionReferencia(); RefrescarSeccion("Referencias");
        }
        private void LimpiarEdicionCompetencia()
        {
            valoresInicialesEdicion.Remove("Competencias");
            competenciaEnEdicion = 0;
            txtCompetencia.Clear();
            btnAgregarCompetencia.Text = "+ Agregar competencia";
            dominio = 0;
            SeleccionarDominio(1);
        }
        private void LimpiarEdicionReferencia()
        {
            valoresInicialesEdicion.Remove("Referencias");
            referenciaEnEdicion = 0;
            txtNombreRef.Clear(); txtTelefonoRef.Clear();
            btnAgregarReferencia.Text = "+ Agregar referencia";
        }
        private void ElegirFoto()
        {
            using (var d = new OpenFileDialog { Filter = "Imágenes|*.jpg;*.jpeg;*.png", Title = "Seleccionar fotografía" })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                var info = new FileInfo(d.FileName);
                if (info.Length > 2 * 1024 * 1024) throw new ArgumentException("La foto no debe superar 2 MB.");
                fotoNueva = File.ReadAllBytes(d.FileName); reemplazarFoto = true;
                lblFotoInfo.Text = info.Name;
            }
        }
        // Validaciones nativas equivalentes a Registrar Colaborador.
        private void ConfigurarValidacionesYBusquedas()
        {
            txtNombre.MaxLength = 100;
            txtEmail.MaxLength = 254;
            txtInstitucion.MaxLength = 120;
            txtTituloAcademico.MaxLength = 120;
            txtCargo.MaxLength = 120;
            txtEntidad.MaxLength = 150;
            txtNombre.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '\'') e.Handled = true;
            };
            ConfigurarMascara(txtTelefono, 4);
            ConfigurarMascara(txtTelefonoRef, 4);
            ConfigurarMascara(txtDui, 8);
            ConfigurarSugerencias(txtHabilidad, () => ControllerMiPerfil.ObtenerCatalogoHabilidades());
            ConfigurarSugerencias(txtCompetencia, () => ControllerMiPerfil.ObtenerCatalogoCompetencias());
            txtAnioFinExp.PlaceholderText = "Actualidad";
            foreach (TextBox campo in new[] { txtAnioInicioFormacion, txtAnioFinFormacion, txtAnioInicioExp, txtAnioFinExp })
            {
                campo.MaxLength = 4;
                campo.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9')) e.Handled = true; };
                campo.TextChanged += (s, e) =>
                {
                    string limpio = new string(campo.Text.Where(c => c >= '0' && c <= '9').Take(4).ToArray());
                    if (campo.Text != limpio) { int cursor = campo.SelectionStart; campo.Text = limpio; campo.SelectionStart = Math.Min(cursor, campo.TextLength); }
                };
            }
        }

        private void ConfigurarMascara(TextBox campo, int guion)
        {
            campo.MaxLength = guion == 4 ? 9 : 10;
            campo.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9')) e.Handled = true; };
            campo.TextChanged += (s, e) =>
            {
                int cursor = campo.SelectionStart;
                int digitosAntes = campo.Text.Take(Math.Min(cursor, campo.Text.Length)).Count(char.IsDigit);
                string digitos = new string(campo.Text.Where(c => c >= '0' && c <= '9').Take(guion + (guion == 4 ? 4 : 1)).ToArray());
                string nuevo = digitos.Length > guion ? digitos.Insert(guion, "-") : digitos;
                if (nuevo == campo.Text) return;
                campo.Text = nuevo;
                campo.SelectionStart = Math.Min(nuevo.Length, digitosAntes + (digitosAntes > guion ? 1 : 0));
            };
        }

        private void PrepararCombo(ComboBox combo, string marcador)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDown;
            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            combo.AutoCompleteSource = AutoCompleteSource.ListItems;
            combo.Leave -= ValidarComboAlSalir;
            combo.Leave += ValidarComboAlSalir;
            combo.Tag = marcador;
        }

        private void ValidarComboAlSalir(object sender, EventArgs e)
        {
            ComboBox combo = (ComboBox)sender;
            string escrito = combo.Text.Trim();
            if (string.IsNullOrEmpty(escrito)) { combo.SelectedIndex = -1; combo.Text = Convert.ToString(combo.Tag); return; }
            for (int i = 0; i < combo.Items.Count; i++)
                if (combo.Items[i] is DataRowView fila && string.Equals(Convert.ToString(fila[combo.DisplayMember]), escrito, StringComparison.CurrentCultureIgnoreCase))
                { combo.SelectedIndex = i; return; }
            if (escrito != Convert.ToString(combo.Tag))
                MessageBox.Show(this, "No se encontró '" + escrito + "'. Seleccione una opción existente.", "Opción no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            combo.SelectedIndex = -1;
            combo.Text = Convert.ToString(combo.Tag);
        }

        private void ConfigurarSugerencias(TextBox caja, Func<DataTable> obtener)
        {
            try
            {
                var datos = obtener();
                var sugerencias = new AutoCompleteStringCollection();
                foreach (DataRow fila in datos.Rows)
                {
                    string nombre = datos.Columns.Contains("Nombre") ? Convert.ToString(fila["Nombre"]) : Convert.ToString(fila[1]);
                    if (!string.IsNullOrWhiteSpace(nombre)) sugerencias.Add(nombre);
                }
                caja.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                caja.AutoCompleteSource = AutoCompleteSource.CustomSource;
                caja.AutoCompleteCustomSource = sugerencias;
            }
            catch (Exception) { /* La carga de sugerencias no debe impedir abrir Mi Perfil. */ }
        }

        private void GuardarPersonales()
        {
            if (!Regex.IsMatch(txtNombre.Text.Trim(), @"^[\p{L}][\p{L} '\-]{2,99}$")) throw new ArgumentException("Nombre inválido: 3 a 100 caracteres, solo letras, espacios, guiones y apóstrofes.");
            if (!Regex.IsMatch(txtDui.Text.Trim(), @"^\d{8}-\d$")) throw new ArgumentException("DUI inválido (00000000-0).");
            if (!Regex.IsMatch(txtTelefono.Text.Trim(), @"^[267]\d{3}-\d{4}$")) throw new ArgumentException("Teléfono inválido: 0000-0000, debe comenzar por 2, 6 o 7.");
            if (txtEmail.Text.Trim().Length > 254 || !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^\s@]+@[^\s@]+\.[^\s@]+$")) throw new ArgumentException("Correo electrónico inválido.");
            if (IdCombo(cboDepartamento) <= 0 || IdCombo(cboCargo) <= 0) throw new ArgumentException("Seleccione un departamento y un cargo válidos del catálogo.");
            ControllerMiPerfil.GuardarDatosPerfil(txtNombre.Text, txtEmail.Text, txtTelefono.Text,
                txtObjetivo.Text, fotoNueva, reemplazarFoto, txtDui.Text,
                IdCombo(cboDepartamento), IdCombo(cboCargo));
            reemplazarFoto = false; fotoNueva = null;
            MessageBox.Show(this, "Datos personales actualizados.", "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Cargar();
        }
    }
}
