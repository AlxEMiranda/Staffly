using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Staffly
{
    public sealed partial class FrmMiPerfil
    {
        private System.ComponentModel.IContainer components = null;
        private Panel dashboard, panelEditor, cabecera, resumen, tarjetas, editorBar;
        private TableLayoutPanel layoutDashboard, layoutResumen, layoutTarjetas, layoutEditor, layoutCabecera;
        private Label lblTitulo, lblSubtitulo, lblNombrePerfil, lblCorreoPerfil, lblAvatar, lblEstado;
        private Button btnEditarPerfil, btnVolverPerfil, btnFormacionCard, btnExperienciaCard, btnHabilidadesCard, btnCompetenciasCard;
        private TabControl tabs;
        private MaskedTextBox txtTelefono;
        private TextBox txtNombre, txtCorreo, txtBio, txtInstitucion, txtTitulo, txtCargo, txtEntidad, txtDescripcion;
        private MaskedTextBox txtInicioF, txtFinF, txtInicioE, txtFinE;
        private DataGridView gridFormaciones, gridExperiencias, gridHabilidades, gridCompetencias;
        private ComboBox cboHabilidades, cboCompetencias, cboTipo, cboDominio;
        private Button btnGuardarDatos, btnGuardarFormaciones, btnGuardarExperiencias, btnGuardarHabilidades, btnGuardarCompetencias;
        private Button btnEliminarFormaciones, btnNuevoFormaciones, btnEliminarExperiencias, btnNuevoExperiencias, btnEliminarHabilidades, btnNuevoHabilidades, btnEliminarCompetencias, btnNuevoCompetencias;
        private Button btnDiploma, btnVerDiploma, btnFoto;
        private PictureBox picFoto;
        private Label lblArchivo;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        // Personalización visual de Mi perfil. Se mantiene fuera de InitializeComponent
        // para que el diseñador de Windows Forms pueda procesar el formulario.
        private Label tituloEditor;
        private Label badgeFormacion, badgeExperiencia, badgeHabilidades, badgeCompetencias;
        private Label lblContadorObjetivo, lblContadorDescripcion, lblAyudaTelefono;
        private readonly Color colorCrema = Color.FromArgb(255, 254, 250);
        private readonly Color colorBorde = Color.FromArgb(233, 228, 216);
        private readonly Color colorAmarillo = Color.FromArgb(247, 201, 72);


        // Secciones independientes: reutilizamos únicamente los controles del perfil.
        // No se abre FrmRegistrarColaborador ni se crean formularios ocultos.
        private void MejorarInterfaz()
        {
            Color tinta = Color.FromArgb(34, 34, 34);
            Color suave = Color.FromArgb(110, 110, 110);
            Color fondo = Color.White;
            BackColor = fondo;
            dashboard.BackColor = fondo;
            panelEditor.BackColor = fondo;

            // El encabezado de pestañas no se muestra: solo se navega desde las tarjetas.
            tabs.Appearance = TabAppearance.FlatButtons;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(0, 1);
            tabs.Multiline = true;
            tabs.Margin = new Padding(20, 0, 20, 20);

            // Barra del editor: volver a resumen + título de la sección activa.
            editorBar.Padding = new Padding(22, 8, 22, 8);
            editorBar.BackColor = fondo;
            btnVolverPerfil.Dock = DockStyle.Left;
            btnVolverPerfil.Width = 182;
            btnVolverPerfil.Text = "←  Volver a Mi perfil";
            btnVolverPerfil.Margin = new Padding(0, 2, 16, 2);
            tituloEditor = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Datos personales",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = tinta,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Padding = new Padding(18, 0, 0, 0)
            };
            editorBar.Controls.Add(tituloEditor);
            tituloEditor.BringToFront();

            // Botones de acción uniformes y legibles en las seis tarjetas.
            EstilizarBotonTarjeta(btnFormacionCard, "Administrar formación  →");
            EstilizarBotonTarjeta(btnExperienciaCard, "Administrar experiencia  →");
            EstilizarBotonTarjeta(btnHabilidadesCard, "Administrar habilidades  →");
            EstilizarBotonTarjeta(btnCompetenciasCard, "Administrar competencias  →");

            btnEditarPerfil.Dock = DockStyle.None;
            btnEditarPerfil.Anchor = AnchorStyles.Left;
            btnEditarPerfil.Width = 175;
            btnEditarPerfil.Height = 36;
            btnEditarPerfil.Cursor = Cursors.Hand;
            btnEditarPerfil.BackColor = Color.FromArgb(247, 201, 72);
            btnEditarPerfil.ForeColor = Color.FromArgb(34, 34, 34);
            btnEditarPerfil.FlatAppearance.BorderSize = 0;

            // Evita campos y botones gigantes al cambiar el tamaño de la ventana.
            foreach (TextBoxBase campo in new TextBoxBase[] { txtNombre, txtCorreo, txtTelefono, txtInstitucion, txtTitulo, txtInicioF, txtFinF, txtCargo, txtEntidad, txtInicioE, txtFinE })
            {
                campo.Dock = DockStyle.None;
                campo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                campo.Height = 31;
                campo.Margin = new Padding(8, 7, 12, 7);
                campo.BackColor = Color.White;
            }
            txtBio.Multiline = true;
            txtBio.Dock = DockStyle.Fill;
            txtBio.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Multiline = true;
            txtDescripcion.ScrollBars = ScrollBars.Vertical;

            foreach (ComboBox combo in new[] { cboHabilidades, cboCompetencias, cboTipo, cboDominio })
            {
                combo.Dock = DockStyle.None;
                combo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                combo.Height = 32;
                combo.Margin = new Padding(8, 7, 12, 7);
            }

            foreach (DataGridView tabla in new[] { gridFormaciones, gridExperiencias,
                gridHabilidades, gridCompetencias })
            {
                tabla.BackgroundColor = Color.White;
                tabla.BorderStyle = BorderStyle.None;
                tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                tabla.EnableHeadersVisualStyles = false;
                tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 236, 224);
                tabla.ColumnHeadersDefaultCellStyle.ForeColor = tinta;
                tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                tabla.ColumnHeadersHeight = 39;
                tabla.RowTemplate.Height = 33;
                tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 243, 205);
                tabla.DefaultCellStyle.SelectionForeColor = Color.FromArgb(38, 38, 38);
                tabla.DefaultCellStyle.ForeColor = tinta;
                tabla.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
                tabla.ClearSelection();
                tabla.CurrentCell = null;
            }

            // El panel principal se desplaza; las secciones editables tienen scroll.
            dashboard.AutoScroll = true;
            foreach (TabPage pagina in tabs.TabPages)
            {
                pagina.BackColor = fondo;
                pagina.Padding = new Padding(16);
                pagina.AutoScroll = true;
            }
            lblSubtitulo.ForeColor = suave;
            lblEstado.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            lblEstado.BackColor = Color.FromArgb(236, 247, 239);
            lblEstado.ForeColor = Color.FromArgb(39, 113, 72);
            lblEstado.Margin = new Padding(6, 5, 6, 5);
            lblEstado.Padding = new Padding(9, 2, 9, 2);
            resumen.BackColor = colorCrema;
            resumen.Padding = new Padding(1);
            resumen.Margin = new Padding(9, 6, 9, 10);
            cabecera.BackColor = fondo;
            layoutTarjetas.BackColor = fondo;
            layoutTarjetas.Padding = new Padding(4, 3, 4, 3);
            foreach (Control tarjeta in layoutTarjetas.Controls)
            {
                if (!(tarjeta is Panel panel)) continue;
                panel.BackColor = colorCrema;
                panel.Padding = new Padding(19, 17, 19, 15);
                panel.Margin = new Padding(10, 9, 10, 9);
                panel.BorderStyle = BorderStyle.FixedSingle;
            }
            badgeFormacion = CrearBadgeTarjeta(btnFormacionCard, "0 registros");
            badgeExperiencia = CrearBadgeTarjeta(btnExperienciaCard, "0 registros");
            badgeHabilidades = CrearBadgeTarjeta(btnHabilidadesCard, "0 habilidades");
            badgeCompetencias = CrearBadgeTarjeta(btnCompetenciasCard, "0 competencias");
            foreach (var boton in new[] { btnGuardarDatos, btnGuardarFormaciones, btnGuardarExperiencias,
                btnGuardarHabilidades, btnGuardarCompetencias })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 0;
                boton.BackColor = Color.FromArgb(247, 201, 72);
                boton.ForeColor = Color.FromArgb(34, 34, 34);
                boton.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
                boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 166, 35);
                boton.Cursor = Cursors.Hand;
                boton.MinimumSize = new Size(115, 37);
            }
            foreach (var boton in new[] { btnNuevoFormaciones, btnNuevoExperiencias, btnNuevoHabilidades,
                btnNuevoCompetencias, btnEliminarFormaciones, btnEliminarExperiencias,
                btnEliminarHabilidades, btnEliminarCompetencias, btnDiploma, btnVerDiploma, btnFoto })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 0;
                boton.BackColor = Color.FromArgb(245, 242, 234);
                boton.ForeColor = tinta;
                boton.Cursor = Cursors.Hand;
                boton.MinimumSize = new Size(100, 36);
            }
            foreach (var boton in new[] { btnEliminarFormaciones, btnEliminarExperiencias,
                btnEliminarHabilidades, btnEliminarCompetencias })
                boton.ForeColor = Color.FromArgb(163, 57, 43);

            txtNombre.MaxLength = 100;
            txtCorreo.MaxLength = 120;

            txtBio.MaxLength = 300;
            txtInstitucion.MaxLength = 120;
            txtTitulo.MaxLength = 120;
            txtCargo.MaxLength = 80;
            txtEntidad.MaxLength = 120;
            txtDescripcion.MaxLength = 500;
            txtInicioF.MaxLength = txtFinF.MaxLength = txtInicioE.MaxLength = txtFinE.MaxLength = 4;

            // txtFinE: vacío indica Actualidad (el año de fin es opcional).
            txtBio.PlaceholderText = "Describe brevemente tu objetivo profesional";
            txtDescripcion.PlaceholderText = "Responsabilidades y logros principales (opcional)";
            foreach (TextBoxBase campo in new TextBoxBase[] { txtNombre, txtCorreo, txtBio, txtInstitucion, txtTitulo, txtCargo, txtEntidad, txtDescripcion, txtInicioF, txtFinF, txtInicioE, txtFinE })
            {
                campo.Font = new Font("Segoe UI", 10F);
            }
            foreach (DataGridView tabla in new[] { gridFormaciones, gridExperiencias, gridHabilidades, gridCompetencias })
            {
                tabla.ReadOnly = true;
                tabla.MultiSelect = false;
                tabla.AllowUserToAddRows = false;
                tabla.AllowUserToDeleteRows = false;
                tabla.AllowUserToResizeRows = false;
                tabla.RowHeadersVisible = false;
                tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                tabla.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 254, 250);
                tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 243, 205);
                tabla.DefaultCellStyle.SelectionForeColor = Color.FromArgb(38, 38, 38);
                tabla.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 243, 205);
                tabla.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(38, 38, 38);
                tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 236, 224);
                tabla.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(38, 38, 38);
                tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                tabla.GridColor = Color.FromArgb(233, 228, 216);
                tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 236, 224);
            }
            lblContadorObjetivo = CrearContador(txtBio, "0/300");
            lblContadorDescripcion = CrearContador(txtDescripcion, "0/500");
            lblAyudaTelefono = new Label
            {
                Text = "Formato: 7000-0000",
                AutoSize = true,
                ForeColor = suave,
                Font = new Font("Segoe UI", 8F),
                BackColor = Color.Transparent
            };
            // Etiquetas informativas fuera del flujo de edición, sin tapar controles.
            txtTelefono.AccessibleDescription = "Teléfono de 8 dígitos; inicia con 2, 6 o 7";

        }

        private static Label CrearBadgeTarjeta(Button boton, string texto)
        {
            // El badge se ubica en la tarjeta, no sobre el botón de acción.
            Control tarjeta = boton.Parent == null ? null : boton.Parent.Parent;
            var badge = new Label
            {
                Text = texto,
                AutoSize = false,
                Size = new Size(110, 25),
                BackColor = Color.FromArgb(253, 243, 205),
                ForeColor = Color.FromArgb(176, 120, 0),
                Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            if (tarjeta != null)
            {
                tarjeta.Controls.Add(badge);
                badge.Location = new Point(Math.Max(0, tarjeta.ClientSize.Width - badge.Width - 14), 12);
                tarjeta.SizeChanged += (s, e) =>
                    badge.Left = Math.Max(0, tarjeta.ClientSize.Width - badge.Width - 14);
                badge.BringToFront();
            }
            return badge;
        }

        private static Label CrearContador(TextBox campo, string texto)
        {
            // El contador aparece como ayuda contextual (tooltip), sin desplazar el layout.
            var etiqueta = new Label { Text = texto, Visible = false, AutoSize = true };
            campo.AccessibleDescription = "Máximo " + texto.Split('/')[1] + " caracteres";
            return etiqueta;
        }

        private static void EstilizarBotonTarjeta(Button boton, string texto)
        {
            if (boton == null) return;

            boton.Text = texto;
            boton.AutoSize = false;
            boton.Dock = DockStyle.None;
            boton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boton.Size = new Size(180, 44);
            boton.MinimumSize = new Size(0, 44);
            boton.Margin = new Padding(0, 4, 0, 0);
            boton.Padding = new Padding(8, 0, 8, 0);
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 63, 70);
            boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 25, 29);
            boton.BackColor = Color.FromArgb(28, 28, 28);
            boton.ForeColor = Color.White;
            boton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            boton.TextAlign = ContentAlignment.MiddleCenter;
            boton.UseVisualStyleBackColor = false;
            boton.Cursor = Cursors.Hand;
            boton.TabStop = true;
        }


        // Layout de dos columnas con tarjetas de campo y adaptación a ventanas estrechas.
        // Solo reorganiza controles existentes; no altera eventos ni acceso a datos.
        private void DistribuirSeccionesPerfil()
        {
            var general = tabs.TabPages[0];

            CrearDistribucionPerfil(general, new[] {
        CampoPerfil("Nombre completo", txtNombre), CampoPerfil("Correo electrónico", txtCorreo),
        CampoPerfil("Teléfono", txtTelefono), CampoPerfil("Objetivo profesional", txtBio, 110),
        CampoPerfil("Fotografía", picFoto, 120), CampoPerfil("Cambiar fotografía", btnFoto),
        CampoPerfil("", btnGuardarDatos, 54)
    }, 3, 6);

            btnNuevoFormaciones.Text = "Limpiar";
            btnNuevoExperiencias.Text = "Limpiar";
            btnNuevoHabilidades.Text = "Limpiar";
            btnNuevoCompetencias.Text = "Limpiar";

            CrearSeccionPerfil(tabs.TabPages[1], gridFormaciones, "Estudios registrados",
                new[] { "Institucion", "Titulo" }, "Datos del estudio",
                new[] {
            new[] { CampoPerfil("Institución", txtInstitucion, 46), CampoPerfil("Título académico", txtTitulo, 46) },
            new[] { CampoPerfil("Año de inicio", txtInicioF, 46), CampoPerfil("Año de finalización", txtFinF, 46) },
            new[] { CampoPerfil("Diploma o certificado", CrearFilaDocumento(), 46) }
                },
                new[] { btnGuardarFormaciones, btnEliminarFormaciones, btnNuevoFormaciones });

            CrearSeccionPerfil(tabs.TabPages[2], gridExperiencias, "Experiencias registradas",
                new[] { "Cargo", "Entidad" }, "Datos del puesto",
                new[] {
            new[] { CampoPerfil("Cargo desempeñado", txtCargo, 46), CampoPerfil("Empresa o entidad", txtEntidad, 46) },
            new[] { CampoPerfil("Año de inicio", txtInicioE, 46), CampoPerfil("Año de finalización (opcional)", txtFinE, 46) },
            new[] { CampoPerfil("Descripción de responsabilidades", txtDescripcion, 90) }
                },
                new[] { btnGuardarExperiencias, btnEliminarExperiencias, btnNuevoExperiencias });

            CrearSeccionPerfil(tabs.TabPages[3], gridHabilidades, "Habilidades registradas",
                new[] { "Habilidad", "Nombre", "Tipo" }, "Datos de la habilidad",
                new[] {
            new[] { CampoPerfil("Habilidad", cboHabilidades, 46), CampoPerfil("Tipo de habilidad", cboTipo, 46) }
                },
                new[] { btnGuardarHabilidades, btnEliminarHabilidades, btnNuevoHabilidades });

            CrearSeccionPerfil(tabs.TabPages[4], gridCompetencias, "Competencias registradas",
                new[] { "Competencia", "Nombre", "Dominio" }, "Datos de la competencia",
                new[] {
            new[] { CampoPerfil("Competencia", cboCompetencias, 46), CampoPerfil("Nivel de dominio", cboDominio, 46) }
                },
                new[] { btnGuardarCompetencias, btnEliminarCompetencias, btnNuevoCompetencias });
        }


        private sealed class CampoDistribucion
        {
            public string Titulo;
            public Control[] Controles;
            public int Altura;
        }

        private static CampoDistribucion CampoPerfil(string titulo, Control control, int altura = 78)
            => new CampoDistribucion { Titulo = titulo, Controles = new[] { control }, Altura = altura };

        private static CampoDistribucion CampoPerfil(string titulo, Button nuevo, Button guardar, Button eliminar)
            => new CampoDistribucion { Titulo = titulo, Controles = new Control[] { nuevo, guardar, eliminar }, Altura = 90 };

        private void CrearDistribucionPerfil(TabPage pagina, CampoDistribucion[] campos,
            int indiceAncho, int indiceBotones)
        {
            // El DataGridView de cada sección se conserva en la parte superior.
            var contenedor = pagina.Controls.OfType<TableLayoutPanel>().FirstOrDefault();
            ScrollableControl zona = contenedor == null ? null : contenedor.Controls.OfType<Panel>().FirstOrDefault();
            if (zona == null && pagina == tabs.TabPages[0])
            {
                zona = pagina;
            }
            if (zona == null) return;

            var anterior = zona.Controls.OfType<TableLayoutPanel>().FirstOrDefault();
            if (anterior != null) zona.Controls.Remove(anterior);
            var layout = new TableLayoutPanel
            {
                Name = "tlpPerfil_" + pagina.Text.Replace(" ", ""),
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(14, 14, 14, 20),
                BackColor = Color.White,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            zona.Controls.Add(layout);
            layout.BringToFront();
            var tarjetas = new System.Collections.Generic.List<Panel>();
            foreach (var campo in campos)
            {
                var tarjeta = new Panel
                {
                    BackColor = Color.FromArgb(255, 254, 250),
                    Padding = new Padding(14, 10, 14, 10),
                    Margin = new Padding(7),
                    Height = campo.Altura,
                    BorderStyle = BorderStyle.FixedSingle
                };
                var interior = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 2,
                    Margin = new Padding(0),
                    BackColor = Color.Transparent
                };
                interior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                interior.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
                interior.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                var titulo = new Label
                {
                    Text = campo.Titulo,
                    Dock = DockStyle.Fill,
                    ForeColor = Color.FromArgb(110, 110, 110),
                    Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                interior.Controls.Add(titulo, 0, 0);
                if (campo.Controles.Length == 1)
                {
                    Control entrada = campo.Controles[0];
                    entrada.Parent?.Controls.Remove(entrada);
                    entrada.Dock = DockStyle.Fill;
                    entrada.Margin = new Padding(0, 3, 0, 1);
                    if (entrada is TextBoxBase caja)
                    {
                        caja.BorderStyle = BorderStyle.FixedSingle;
                        caja.BackColor = Color.White;
                    }
                    interior.Controls.Add(entrada, 0, 1);
                }
                else
                {
                    var acciones = new FlowLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        WrapContents = true,
                        Margin = new Padding(0),
                        AutoScroll = false
                    };
                    foreach (Control boton in campo.Controles)
                    {
                        boton.Parent?.Controls.Remove(boton);
                        boton.Dock = DockStyle.None;
                        boton.Width = 112;
                        boton.Height = 36;
                        boton.Margin = new Padding(0, 2, 8, 2);
                        acciones.Controls.Add(boton);
                    }
                    interior.Controls.Add(acciones, 0, 1);
                }
                tarjeta.Controls.Add(interior);
                tarjetas.Add(tarjeta);
            }

            bool compacto = false;
            void Reorganizar()
            {
                bool estrecho = zona.ClientSize.Width < 740;
                if (estrecho == compacto && layout.Controls.Count > 0) return;
                compacto = estrecho;
                layout.SuspendLayout();
                layout.Controls.Clear();
                layout.ColumnStyles.Clear();
                layout.ColumnCount = estrecho ? 1 : 2;
                for (int i = 0; i < layout.ColumnCount; i++)
                    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / layout.ColumnCount));
                layout.RowStyles.Clear();
                layout.RowCount = (tarjetas.Count + layout.ColumnCount - 1) / layout.ColumnCount;
                for (int i = 0; i < layout.RowCount; i++)
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, tarjetas.Skip(i * layout.ColumnCount).Take(layout.ColumnCount).Max(t => t.Height) + 14));
                for (int i = 0; i < tarjetas.Count; i++)
                {
                    tarjetas[i].Dock = DockStyle.Fill;
                    layout.Controls.Add(tarjetas[i], i % layout.ColumnCount, i / layout.ColumnCount);
                }
                layout.ResumeLayout(true);
            }
            zona.Resize += (s, e) => Reorganizar();
            Reorganizar();
        }

        private Panel CrearTarjetaSeccion(Padding relleno)
        {
            var tarjeta = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = colorCrema,
                Padding = relleno,
                Margin = new Padding(0)
            };
            tarjeta.Paint += (s, e) =>
            {
                using (var lapiz = new Pen(colorBorde))
                    e.Graphics.DrawRectangle(lapiz, 0, 0, tarjeta.Width - 1, tarjeta.Height - 1);
            };
            tarjeta.Resize += (s, e) => tarjeta.Invalidate();
            return tarjeta;
        }

        // Fila del diploma: nombre del archivo + Ver documento + Adjuntar
        private Control CrearFilaDocumento()
        {
            var fila = new TableLayoutPanel
            {
                Name = "tlpDocumentoFormacion",
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            fila.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblArchivo.Dock = DockStyle.Fill;
            lblArchivo.Margin = new Padding(8, 7, 8, 7);
            lblArchivo.Padding = new Padding(8, 0, 0, 0);
            lblArchivo.AutoEllipsis = true;
            lblArchivo.BorderStyle = BorderStyle.FixedSingle;
            lblArchivo.BackColor = Color.White;
            lblArchivo.ForeColor = Color.FromArgb(88, 92, 98);
            lblArchivo.TextAlign = ContentAlignment.MiddleLeft;
            lblArchivo.Text = "Sin documento adjunto";

            btnVerDiploma.Dock = DockStyle.Fill;
            btnVerDiploma.Margin = new Padding(0, 5, 8, 5);
            btnVerDiploma.Text = "Ver documento";
            btnDiploma.Dock = DockStyle.Fill;
            btnDiploma.Margin = new Padding(0, 5, 12, 5);
            btnDiploma.Text = "Adjuntar diploma";

            fila.Controls.Add(lblArchivo, 0, 0);
            fila.Controls.Add(btnVerDiploma, 1, 0);
            fila.Controls.Add(btnDiploma, 2, 0);
            return fila;
        }

        // Arma una sección: tarjeta con la tabla arriba y tarjeta con el formulario abajo.
        // Reutiliza los controles que ya existen; solo cambia su contenedor.
        private void CrearSeccionPerfil(TabPage pagina, DataGridView grid, string tituloLista, string[] columnasBusqueda,
            string tituloForm, CampoDistribucion[][] filas, Button[] acciones)
        {
            Color tinta = Color.FromArgb(34, 34, 34);
            Color suave = Color.FromArgb(110, 110, 110);

            // Tarjeta de la lista
            var cardLista = CrearTarjetaSeccion(new Padding(14, 10, 14, 12));
            cardLista.Margin = new Padding(0, 0, 0, 12);

            var lblLista = new Label
            {
                Text = tituloLista,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = tinta,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var txtBuscar = new TextBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 8, 0, 0),
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Buscar en la lista"
            };
            var encabezado = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            encabezado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            encabezado.Controls.Add(lblLista, 0, 0);
            encabezado.Controls.Add(txtBuscar, 1, 0);

            // El filtro se vuelve a aplicar cada vez que la tabla se recarga
            void Filtrar()
            {
                var tabla = grid.DataSource as System.Data.DataTable;
                if (tabla == null) return;
                string texto = txtBuscar.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
                var partes = columnasBusqueda
                    .Where(c => tabla.Columns.Contains(c) && tabla.Columns[c].DataType == typeof(string))
                    .Select(c => "[" + c + "] like '%" + texto + "%'")
                    .ToArray();
                string filtro = texto.Length == 0 || partes.Length == 0 ? "" : string.Join(" or ", partes);
                if (tabla.DefaultView.RowFilter != filtro) tabla.DefaultView.RowFilter = filtro;
            }
            txtBuscar.TextChanged += (s, e) => Filtrar();
            grid.DataBindingComplete += (s, e) =>
            {
                Filtrar();
                lblLista.Text = tituloLista + "  ·  " + grid.Rows.Count;
            };

            grid.Dock = DockStyle.Fill;
            cardLista.Controls.Add(grid);
            cardLista.Controls.Add(encabezado);

            // Tarjeta del formulario
            var formulario = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            int alto = 34;
            formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            var lblForm = new Label
            {
                Text = tituloForm,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = tinta,
                TextAlign = ContentAlignment.MiddleLeft
            };
            formulario.Controls.Add(lblForm, 0, 0);
            formulario.SetColumnSpan(lblForm, 2);

            int numFila = 1;
            foreach (var par in filas)
            {
                formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
                formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, par[0].Altura));
                alto += 22 + par[0].Altura;
                for (int i = 0; i < par.Length; i++)
                {
                    var etiqueta = new Label
                    {
                        Text = par[i].Titulo,
                        Dock = DockStyle.Fill,
                        ForeColor = suave,
                        Font = new Font("Segoe UI", 9F),
                        TextAlign = ContentAlignment.BottomLeft,
                        Padding = new Padding(8, 0, 0, 2)
                    };
                    Control entrada = par[i].Controles[0];
                    formulario.Controls.Add(etiqueta, i, numFila);
                    formulario.Controls.Add(entrada, i, numFila + 1);
                    if (!(entrada is TableLayoutPanel) && entrada != txtDescripcion)
                    {
                        entrada.Dock = DockStyle.None;
                        entrada.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                        entrada.Margin = new Padding(8, 5, 12, 5);
                    }
                    if (par.Length == 1)
                    {
                        formulario.SetColumnSpan(etiqueta, 2);
                        formulario.SetColumnSpan(entrada, 2);
                    }
                    // Los campos de una línea los ajusta MejorarInterfaz; los anchos se acomodan aquí
                    if (entrada == txtDescripcion)
                    {
                        txtDescripcion.Multiline = true;
                        txtDescripcion.Dock = DockStyle.Fill;
                        txtDescripcion.Margin = new Padding(8, 6, 12, 6);
                    }
                    else if (entrada is TableLayoutPanel)
                    {
                        entrada.Dock = DockStyle.Fill;
                        entrada.Margin = new Padding(0);
                    }
                }
                numFila += 2;
            }

            // Acciones a la derecha: Limpiar, Eliminar, Guardar
            formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            alto += 54;
            var flujo = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0, 6, 0, 0)
            };
            foreach (Button boton in acciones)
            {
                boton.Dock = DockStyle.None;
                boton.Size = new Size(115, 37);
                boton.Margin = new Padding(8, 0, 0, 0);
                flujo.Controls.Add(boton);
            }
            formulario.Controls.Add(flujo, 0, numFila);
            formulario.SetColumnSpan(flujo, 2);
            formulario.RowCount = numFila + 1;

            var cardForm = CrearTarjetaSeccion(new Padding(18, 12, 18, 12));
            cardForm.Controls.Add(formulario);
            alto += cardForm.Padding.Vertical + 2;

            // Scroll vertical real: el contenido mantiene su altura y nunca se recorta.
            const int altoLista = 245;
            int altoFormulario = alto + 18;
            var raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = altoLista + altoFormulario + 18,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0, 0, 0, 12)
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, altoLista));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, altoFormulario));
            raiz.Controls.Add(cardLista, 0, 0);
            raiz.Controls.Add(cardForm, 0, 1);

            // Un Panel con AutoScroll debe contener un layout Dock=Top, no Dock=Fill.
            // Así WinForms calcula correctamente AutoScrollMinSize.
            var zonaScroll = new Panel
            {
                Name = "scrollPerfil_" + pagina.Name,
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 16)
            };

            Control anterior = pagina.Controls.OfType<TableLayoutPanel>().FirstOrDefault();
            pagina.Controls.Add(zonaScroll);
            zonaScroll.Controls.Add(raiz);
            zonaScroll.Resize += (s, e) =>
            {
                // El ancho sigue el área visible, sin barra horizontal innecesaria.
                raiz.Width = Math.Max(260, zonaScroll.ClientSize.Width - zonaScroll.Padding.Horizontal - 2);
            };
            raiz.Width = Math.Max(260, zonaScroll.ClientSize.Width - zonaScroll.Padding.Horizontal - 2);
            pagina.AutoScroll = false;
            if (anterior != null)
            {
                pagina.Controls.Remove(anterior);
                anterior.Dispose();
            }

        }
        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Mi perfil"; BackColor = Color.White; this.Font = new Font("Segoe UI", 9F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; ClientSize = new Size(1100, 760);
            dashboard = new Panel();
            dashboard.Dock = DockStyle.Fill;
            dashboard.AutoScroll = true;
            dashboard.BackColor = Color.White;
            this.Controls.Add(dashboard);
            layoutDashboard = new TableLayoutPanel();
            layoutDashboard.Dock = DockStyle.Fill;
            layoutDashboard.ColumnCount = 1;
            layoutDashboard.RowCount = 3;
            layoutDashboard.BackColor = Color.Transparent;
            dashboard.Controls.Add(layoutDashboard);
            layoutDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layoutDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 166F));
            layoutDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 360F));
            layoutDashboard.Padding = new Padding(25, 18, 25, 18);
            layoutDashboard.AutoSize = true; layoutDashboard.AutoSizeMode = AutoSizeMode.GrowAndShrink; layoutDashboard.Dock = DockStyle.Top;
            cabecera = new Panel();
            cabecera.Dock = DockStyle.Fill;
            layoutDashboard.Controls.Add(cabecera, 0, 0);
            layoutCabecera = new TableLayoutPanel();
            layoutCabecera.Dock = DockStyle.Fill;
            layoutCabecera.ColumnCount = 1;
            layoutCabecera.RowCount = 2;
            layoutCabecera.BackColor = Color.Transparent;
            cabecera.Controls.Add(layoutCabecera);
            layoutCabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutCabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layoutCabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            lblTitulo = new Label();
            lblTitulo.Text = "Mi perfil";
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(34, 34, 34);
            lblTitulo.AutoSize = false;
            layoutCabecera.Controls.Add(lblTitulo, 0, 0);
            lblSubtitulo = new Label();
            lblSubtitulo.Text = "Gestiona tus datos personales y tu trayectoria profesional.";
            lblSubtitulo.Dock = DockStyle.Fill;
            lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitulo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.Gray;
            lblSubtitulo.AutoSize = false;
            layoutCabecera.Controls.Add(lblSubtitulo, 0, 1);
            resumen = new Panel();
            resumen.Dock = DockStyle.Fill;
            resumen.BackColor = Color.White;
            resumen.BorderStyle = BorderStyle.FixedSingle;
            resumen.Padding = new Padding(16);
            resumen.Margin = new Padding(5);
            layoutDashboard.Controls.Add(resumen, 0, 1);
            layoutResumen = new TableLayoutPanel();
            layoutResumen.Dock = DockStyle.Fill;
            layoutResumen.ColumnCount = 4;
            layoutResumen.RowCount = 3;
            layoutResumen.BackColor = Color.Transparent;
            resumen.Controls.Add(layoutResumen);
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0F));
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0F));
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0F));
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0F));
            layoutResumen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutResumen.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layoutResumen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutResumen.ColumnStyles.Clear();
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutResumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            lblAvatar = new Label();
            lblAvatar.Text = "MP";
            lblAvatar.Dock = DockStyle.Fill;
            lblAvatar.TextAlign = ContentAlignment.MiddleLeft;
            lblAvatar.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblAvatar.ForeColor = Color.White;
            lblAvatar.AutoSize = false;
            lblAvatar.BackColor = Color.FromArgb(28, 28, 28); lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            layoutResumen.Controls.Add(lblAvatar, 0, 0);
            lblNombrePerfil = new Label();
            lblNombrePerfil.Text = "Mi perfil";
            lblNombrePerfil.Dock = DockStyle.Fill;
            lblNombrePerfil.TextAlign = ContentAlignment.MiddleLeft;
            lblNombrePerfil.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblNombrePerfil.ForeColor = Color.FromArgb(34, 34, 34);
            lblNombrePerfil.AutoSize = false;
            layoutResumen.Controls.Add(lblNombrePerfil, 1, 0);
            lblEstado = new Label();
            lblEstado.Text = "Cuenta de usuario";
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblEstado.ForeColor = Color.FromArgb(50, 135, 90);
            lblEstado.AutoSize = false;
            layoutResumen.Controls.Add(lblEstado, 2, 0);
            lblCorreoPerfil = new Label();
            lblCorreoPerfil.Text = "";
            lblCorreoPerfil.Dock = DockStyle.Fill;
            lblCorreoPerfil.TextAlign = ContentAlignment.MiddleLeft;
            lblCorreoPerfil.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblCorreoPerfil.ForeColor = Color.Gray;
            lblCorreoPerfil.AutoSize = false;
            layoutResumen.Controls.Add(lblCorreoPerfil, 1, 1);
            layoutResumen.SetColumnSpan(lblCorreoPerfil, 2);
            btnEditarPerfil = new Button();
            btnEditarPerfil.Text = "Editar mis datos";
            btnEditarPerfil.Dock = DockStyle.Fill;
            btnEditarPerfil.FlatStyle = FlatStyle.Flat;
            btnEditarPerfil.BackColor = Color.FromArgb(28, 28, 28);
            btnEditarPerfil.ForeColor = Color.White;
            btnEditarPerfil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditarPerfil.Margin = new Padding(6);
            btnEditarPerfil.FlatAppearance.BorderSize = 0;
            layoutResumen.Controls.Add(btnEditarPerfil, 1, 2);
            layoutResumen.SetColumnSpan(btnEditarPerfil, 2);
            tarjetas = new Panel();
            tarjetas.Dock = DockStyle.Fill;
            layoutDashboard.Controls.Add(tarjetas, 0, 2);
            layoutTarjetas = new TableLayoutPanel();
            layoutTarjetas.Dock = DockStyle.Fill;
            layoutTarjetas.ColumnCount = 2;
            layoutTarjetas.RowCount = 2;
            layoutTarjetas.BackColor = Color.Transparent;
            tarjetas.Controls.Add(layoutTarjetas);
            layoutTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            layoutTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            layoutTarjetas.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            layoutTarjetas.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            var cardFormacion = new Panel();
            cardFormacion.Dock = DockStyle.Fill;
            cardFormacion.BackColor = Color.White;
            cardFormacion.Margin = new Padding(9);
            cardFormacion.Padding = new Padding(17);
            cardFormacion.BorderStyle = BorderStyle.FixedSingle;
            layoutTarjetas.Controls.Add(cardFormacion, 0, 0);
            var layoutcardFormacion = new TableLayoutPanel();
            layoutcardFormacion.Dock = DockStyle.Fill;
            layoutcardFormacion.ColumnCount = 1;
            layoutcardFormacion.RowCount = 3;
            layoutcardFormacion.BackColor = Color.Transparent;
            cardFormacion.Controls.Add(layoutcardFormacion);
            layoutcardFormacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutcardFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutcardFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layoutcardFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            var lblcardFormacion = new Label();
            lblcardFormacion.Text = "Formación académica";
            lblcardFormacion.Dock = DockStyle.Fill;
            lblcardFormacion.TextAlign = ContentAlignment.MiddleLeft;
            lblcardFormacion.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblcardFormacion.ForeColor = Color.FromArgb(34, 34, 34);
            lblcardFormacion.AutoSize = false;
            layoutcardFormacion.Controls.Add(lblcardFormacion, 0, 0);
            var subcardFormacion = new Label();
            subcardFormacion.Text = "Estudios, títulos y diplomas";
            subcardFormacion.Dock = DockStyle.Fill;
            subcardFormacion.TextAlign = ContentAlignment.MiddleLeft;
            subcardFormacion.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            subcardFormacion.ForeColor = Color.FromArgb(110, 110, 110);
            subcardFormacion.AutoSize = false;
            layoutcardFormacion.Controls.Add(subcardFormacion, 0, 1);
            btnFormacionCard = new Button();
            btnFormacionCard.Text = "Abrir sección  ›";
            btnFormacionCard.Dock = DockStyle.Fill;
            btnFormacionCard.FlatStyle = FlatStyle.Flat;
            btnFormacionCard.BackColor = Color.FromArgb(245, 242, 234);
            btnFormacionCard.ForeColor = Color.FromArgb(28, 28, 28);
            btnFormacionCard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFormacionCard.Margin = new Padding(6);
            btnFormacionCard.FlatAppearance.BorderSize = 0;
            layoutcardFormacion.Controls.Add(btnFormacionCard, 0, 2);
            var cardExperiencia = new Panel();
            cardExperiencia.Dock = DockStyle.Fill;
            cardExperiencia.BackColor = Color.White;
            cardExperiencia.Margin = new Padding(9);
            cardExperiencia.Padding = new Padding(17);
            cardExperiencia.BorderStyle = BorderStyle.FixedSingle;
            layoutTarjetas.Controls.Add(cardExperiencia, 1, 0);
            var layoutcardExperiencia = new TableLayoutPanel();
            layoutcardExperiencia.Dock = DockStyle.Fill;
            layoutcardExperiencia.ColumnCount = 1;
            layoutcardExperiencia.RowCount = 3;
            layoutcardExperiencia.BackColor = Color.Transparent;
            cardExperiencia.Controls.Add(layoutcardExperiencia);
            layoutcardExperiencia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutcardExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutcardExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layoutcardExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            var lblcardExperiencia = new Label();
            lblcardExperiencia.Text = "Experiencia laboral";
            lblcardExperiencia.Dock = DockStyle.Fill;
            lblcardExperiencia.TextAlign = ContentAlignment.MiddleLeft;
            lblcardExperiencia.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblcardExperiencia.ForeColor = Color.FromArgb(34, 34, 34);
            lblcardExperiencia.AutoSize = false;
            layoutcardExperiencia.Controls.Add(lblcardExperiencia, 0, 0);
            var subcardExperiencia = new Label();
            subcardExperiencia.Text = "Cargos, empresas y períodos";
            subcardExperiencia.Dock = DockStyle.Fill;
            subcardExperiencia.TextAlign = ContentAlignment.MiddleLeft;
            subcardExperiencia.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            subcardExperiencia.ForeColor = Color.FromArgb(110, 110, 110);
            subcardExperiencia.AutoSize = false;
            layoutcardExperiencia.Controls.Add(subcardExperiencia, 0, 1);
            btnExperienciaCard = new Button();
            btnExperienciaCard.Text = "Abrir sección  ›";
            btnExperienciaCard.Dock = DockStyle.Fill;
            btnExperienciaCard.FlatStyle = FlatStyle.Flat;
            btnExperienciaCard.BackColor = Color.FromArgb(245, 242, 234);
            btnExperienciaCard.ForeColor = Color.FromArgb(28, 28, 28);
            btnExperienciaCard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExperienciaCard.Margin = new Padding(6);
            btnExperienciaCard.FlatAppearance.BorderSize = 0;
            layoutcardExperiencia.Controls.Add(btnExperienciaCard, 0, 2);
            var cardHabilidades = new Panel();
            cardHabilidades.Dock = DockStyle.Fill;
            cardHabilidades.BackColor = Color.White;
            cardHabilidades.Margin = new Padding(9);
            cardHabilidades.Padding = new Padding(17);
            cardHabilidades.BorderStyle = BorderStyle.FixedSingle;
            layoutTarjetas.Controls.Add(cardHabilidades, 0, 1);
            var layoutcardHabilidades = new TableLayoutPanel();
            layoutcardHabilidades.Dock = DockStyle.Fill;
            layoutcardHabilidades.ColumnCount = 1;
            layoutcardHabilidades.RowCount = 3;
            layoutcardHabilidades.BackColor = Color.Transparent;
            cardHabilidades.Controls.Add(layoutcardHabilidades);
            layoutcardHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutcardHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutcardHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layoutcardHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            var lblcardHabilidades = new Label();
            lblcardHabilidades.Text = "Habilidades";
            lblcardHabilidades.Dock = DockStyle.Fill;
            lblcardHabilidades.TextAlign = ContentAlignment.MiddleLeft;
            lblcardHabilidades.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblcardHabilidades.ForeColor = Color.FromArgb(34, 34, 34);
            lblcardHabilidades.AutoSize = false;
            layoutcardHabilidades.Controls.Add(lblcardHabilidades, 0, 0);
            var subcardHabilidades = new Label();
            subcardHabilidades.Text = "Habilidades técnicas y blandas";
            subcardHabilidades.Dock = DockStyle.Fill;
            subcardHabilidades.TextAlign = ContentAlignment.MiddleLeft;
            subcardHabilidades.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            subcardHabilidades.ForeColor = Color.FromArgb(110, 110, 110);
            subcardHabilidades.AutoSize = false;
            layoutcardHabilidades.Controls.Add(subcardHabilidades, 0, 1);
            btnHabilidadesCard = new Button();
            btnHabilidadesCard.Text = "Abrir sección  ›";
            btnHabilidadesCard.Dock = DockStyle.Fill;
            btnHabilidadesCard.FlatStyle = FlatStyle.Flat;
            btnHabilidadesCard.BackColor = Color.FromArgb(245, 242, 234);
            btnHabilidadesCard.ForeColor = Color.FromArgb(28, 28, 28);
            btnHabilidadesCard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHabilidadesCard.Margin = new Padding(6);
            btnHabilidadesCard.FlatAppearance.BorderSize = 0;
            layoutcardHabilidades.Controls.Add(btnHabilidadesCard, 0, 2);
            var cardCompetencias = new Panel();
            cardCompetencias.Dock = DockStyle.Fill;
            cardCompetencias.BackColor = Color.White;
            cardCompetencias.Margin = new Padding(9);
            cardCompetencias.Padding = new Padding(17);
            cardCompetencias.BorderStyle = BorderStyle.FixedSingle;
            layoutTarjetas.Controls.Add(cardCompetencias, 1, 1);
            var layoutcardCompetencias = new TableLayoutPanel();
            layoutcardCompetencias.Dock = DockStyle.Fill;
            layoutcardCompetencias.ColumnCount = 1;
            layoutcardCompetencias.RowCount = 3;
            layoutcardCompetencias.BackColor = Color.Transparent;
            cardCompetencias.Controls.Add(layoutcardCompetencias);
            layoutcardCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutcardCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutcardCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layoutcardCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            var lblcardCompetencias = new Label();
            lblcardCompetencias.Text = "Competencias";
            lblcardCompetencias.Dock = DockStyle.Fill;
            lblcardCompetencias.TextAlign = ContentAlignment.MiddleLeft;
            lblcardCompetencias.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblcardCompetencias.ForeColor = Color.FromArgb(34, 34, 34);
            lblcardCompetencias.AutoSize = false;
            layoutcardCompetencias.Controls.Add(lblcardCompetencias, 0, 0);
            var subcardCompetencias = new Label();
            subcardCompetencias.Text = "Competencias y niveles de dominio";
            subcardCompetencias.Dock = DockStyle.Fill;
            subcardCompetencias.TextAlign = ContentAlignment.MiddleLeft;
            subcardCompetencias.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            subcardCompetencias.ForeColor = Color.FromArgb(110, 110, 110);
            subcardCompetencias.AutoSize = false;
            layoutcardCompetencias.Controls.Add(subcardCompetencias, 0, 1);
            btnCompetenciasCard = new Button();
            btnCompetenciasCard.Text = "Abrir sección  ›";
            btnCompetenciasCard.Dock = DockStyle.Fill;
            btnCompetenciasCard.FlatStyle = FlatStyle.Flat;
            btnCompetenciasCard.BackColor = Color.FromArgb(245, 242, 234);
            btnCompetenciasCard.ForeColor = Color.FromArgb(28, 28, 28);
            btnCompetenciasCard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCompetenciasCard.Margin = new Padding(6);
            btnCompetenciasCard.FlatAppearance.BorderSize = 0;
            layoutcardCompetencias.Controls.Add(btnCompetenciasCard, 0, 2);
            panelEditor = new Panel();
            panelEditor.Dock = DockStyle.Fill;
            panelEditor.Visible = false;
            panelEditor.BackColor = Color.White;
            this.Controls.Add(panelEditor);
            layoutEditor = new TableLayoutPanel();
            layoutEditor.Dock = DockStyle.Fill;
            layoutEditor.ColumnCount = 1;
            layoutEditor.RowCount = 2;
            layoutEditor.BackColor = Color.Transparent;
            panelEditor.Controls.Add(layoutEditor);
            layoutEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layoutEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editorBar = new Panel();
            editorBar.Dock = DockStyle.Fill;
            editorBar.Padding = new Padding(15);
            layoutEditor.Controls.Add(editorBar, 0, 0);
            btnVolverPerfil = new Button();
            btnVolverPerfil.Text = "‹  Volver a Mi perfil";
            btnVolverPerfil.Dock = DockStyle.Fill;
            btnVolverPerfil.FlatStyle = FlatStyle.Flat;
            btnVolverPerfil.BackColor = Color.FromArgb(245, 242, 234);
            btnVolverPerfil.ForeColor = Color.FromArgb(28, 28, 28);
            btnVolverPerfil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVolverPerfil.Margin = new Padding(6);
            editorBar.Controls.Add(btnVolverPerfil);
            btnVolverPerfil.FlatAppearance.BorderSize = 0;
            btnVolverPerfil.Dock = DockStyle.Left; btnVolverPerfil.Width = 180;
            tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI", 10F);
            layoutEditor.Controls.Add(tabs, 0, 1);
            var pageGeneral = new TabPage();
            pageGeneral.Text = "Datos personales";
            pageGeneral.BackColor = Color.White;
            pageGeneral.Padding = new Padding(18);
            tabs.Controls.Add(pageGeneral);
            var pageFormaciones = new TabPage();
            pageFormaciones.Text = "Formaciones";
            pageFormaciones.BackColor = Color.White;
            pageFormaciones.Padding = new Padding(18);
            tabs.Controls.Add(pageFormaciones);
            var pageExperiencias = new TabPage();
            pageExperiencias.Text = "Experiencias";
            pageExperiencias.BackColor = Color.White;
            pageExperiencias.Padding = new Padding(18);
            tabs.Controls.Add(pageExperiencias);
            var pageHabilidades = new TabPage();
            pageHabilidades.Text = "Habilidades";
            pageHabilidades.BackColor = Color.White;
            pageHabilidades.Padding = new Padding(18);
            tabs.Controls.Add(pageHabilidades);
            var pageCompetencias = new TabPage();
            pageCompetencias.Text = "Competencias";
            pageCompetencias.BackColor = Color.White;
            pageCompetencias.Padding = new Padding(18);
            tabs.Controls.Add(pageCompetencias);
            var editorGeneral = new TableLayoutPanel();
            editorGeneral.Dock = DockStyle.Top;
            editorGeneral.AutoSize = true;
            editorGeneral.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            editorGeneral.Padding = new Padding(12, 14, 12, 12);
            pageGeneral.AutoScroll = true;
            editorGeneral.ColumnCount = 2;
            editorGeneral.RowCount = 7;
            editorGeneral.BackColor = Color.Transparent;
            pageGeneral.Controls.Add(editorGeneral);
            editorGeneral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editorGeneral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editorGeneral.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            editorGeneral.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            editorGeneral.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            editorGeneral.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            editorGeneral.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            editorGeneral.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            editorGeneral.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            editorGeneral.ColumnStyles.Clear();
            editorGeneral.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            editorGeneral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            var lbltxtNombre = new Label();
            lbltxtNombre.Text = "Nombre completo";
            lbltxtNombre.Dock = DockStyle.Fill;
            lbltxtNombre.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtNombre.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtNombre.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtNombre.AutoSize = false;
            editorGeneral.Controls.Add(lbltxtNombre, 0, 0);
            txtNombre = new TextBox();
            txtNombre.Dock = DockStyle.None;
            txtNombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Height = 30;
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Margin = new Padding(8, 7, 8, 7);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            editorGeneral.Controls.Add(txtNombre, 1, 0);
            var lbltxtCorreo = new Label();
            lbltxtCorreo.Text = "Correo electrónico";
            lbltxtCorreo.Dock = DockStyle.Fill;
            lbltxtCorreo.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtCorreo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtCorreo.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtCorreo.AutoSize = false;
            editorGeneral.Controls.Add(lbltxtCorreo, 0, 1);
            txtCorreo = new TextBox();
            txtCorreo.Dock = DockStyle.None;
            txtCorreo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCorreo.Height = 30;
            txtCorreo.Font = new Font("Segoe UI", 10F);
            txtCorreo.Margin = new Padding(8, 7, 8, 7);
            txtCorreo.BorderStyle = BorderStyle.FixedSingle;
            editorGeneral.Controls.Add(txtCorreo, 1, 1);
            var lbltxtTelefono = new Label();
            lbltxtTelefono.Text = "Teléfono";
            lbltxtTelefono.Dock = DockStyle.Fill;
            lbltxtTelefono.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtTelefono.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtTelefono.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtTelefono.AutoSize = false;
            editorGeneral.Controls.Add(lbltxtTelefono, 0, 2);
            txtTelefono = new MaskedTextBox();
            txtTelefono.Mask = "0000-0000";
            txtTelefono.PromptChar = '_';
            txtTelefono.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtTelefono.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtTelefono.HidePromptOnLeave = false;
            txtTelefono.ResetOnPrompt = true;
            txtTelefono.ResetOnSpace = true;
            txtTelefono.BeepOnError = false;
            txtTelefono.Dock = DockStyle.None;
            txtTelefono.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTelefono.Height = 30;
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Margin = new Padding(8, 7, 8, 7);
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            editorGeneral.Controls.Add(txtTelefono, 1, 2);
            var lbltxtBio = new Label();
            lbltxtBio.Text = "Biografía";
            lbltxtBio.Dock = DockStyle.Fill;
            lbltxtBio.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtBio.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtBio.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtBio.AutoSize = false;
            editorGeneral.Controls.Add(lbltxtBio, 0, 3);
            txtBio = new TextBox();
            txtBio.Dock = DockStyle.None;
            txtBio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtBio.Height = 30;
            txtBio.Font = new Font("Segoe UI", 10F);
            txtBio.Margin = new Padding(8, 7, 8, 7);
            txtBio.BorderStyle = BorderStyle.FixedSingle;
            editorGeneral.Controls.Add(txtBio, 1, 3);
            var lblFoto = new Label();
            lblFoto.Text = "Foto de perfil";
            lblFoto.Dock = DockStyle.Fill;
            lblFoto.TextAlign = ContentAlignment.MiddleLeft;
            lblFoto.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblFoto.ForeColor = Color.FromArgb(34, 34, 34);
            lblFoto.AutoSize = false;
            editorGeneral.Controls.Add(lblFoto, 0, 4);
            picFoto = new PictureBox();
            picFoto.Dock = DockStyle.Left;
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto.Width = 110;
            picFoto.BackColor = Color.FromArgb(240, 242, 245);
            editorGeneral.Controls.Add(picFoto, 1, 4);
            btnFoto = new Button();
            btnFoto.Text = "Seleccionar fotografía";
            btnFoto.Dock = DockStyle.None;
            btnFoto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnFoto.Height = 36;
            btnFoto.FlatStyle = FlatStyle.Flat;
            btnFoto.BackColor = Color.FromArgb(245, 242, 234);
            btnFoto.ForeColor = Color.FromArgb(28, 28, 28);
            btnFoto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFoto.Margin = new Padding(6);
            btnFoto.FlatAppearance.BorderSize = 0;
            editorGeneral.Controls.Add(btnFoto, 1, 5);
            btnGuardarDatos = new Button();
            btnGuardarDatos.Text = "Guardar mis datos";
            btnGuardarDatos.Dock = DockStyle.None;
            btnGuardarDatos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnGuardarDatos.Height = 36;
            btnGuardarDatos.FlatStyle = FlatStyle.Flat;
            btnGuardarDatos.BackColor = Color.FromArgb(28, 28, 28);
            btnGuardarDatos.ForeColor = Color.White;
            btnGuardarDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarDatos.Margin = new Padding(6);
            btnGuardarDatos.FlatAppearance.BorderSize = 0;
            editorGeneral.Controls.Add(btnGuardarDatos, 1, 6);
            var layoutFormaciones = new TableLayoutPanel();
            layoutFormaciones.Dock = DockStyle.Fill;
            layoutFormaciones.ColumnCount = 1;
            layoutFormaciones.RowCount = 2;
            layoutFormaciones.BackColor = Color.Transparent;
            pageFormaciones.Controls.Add(layoutFormaciones);
            layoutFormaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            layoutFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 330F));
            layoutFormaciones.RowStyles.Clear(); layoutFormaciones.RowStyles.Add(new RowStyle(SizeType.Percent, 46F)); layoutFormaciones.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            gridFormaciones = new DataGridView();
            gridFormaciones.Dock = DockStyle.Fill;
            gridFormaciones.BackgroundColor = Color.White;
            gridFormaciones.ReadOnly = true;
            gridFormaciones.AllowUserToAddRows = false;
            gridFormaciones.AllowUserToDeleteRows = false;
            gridFormaciones.RowHeadersVisible = false;
            gridFormaciones.MultiSelect = false;
            gridFormaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFormaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridFormaciones.BorderStyle = BorderStyle.None;
            layoutFormaciones.Controls.Add(gridFormaciones, 0, 0);
            var panelFormaciones = new Panel();
            panelFormaciones.Dock = DockStyle.Fill;
            panelFormaciones.AutoScroll = true;
            layoutFormaciones.Controls.Add(panelFormaciones, 0, 1);
            var layoutExperiencias = new TableLayoutPanel();
            layoutExperiencias.Dock = DockStyle.Fill;
            layoutExperiencias.ColumnCount = 1;
            layoutExperiencias.RowCount = 2;
            layoutExperiencias.BackColor = Color.Transparent;
            pageExperiencias.Controls.Add(layoutExperiencias);
            layoutExperiencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            layoutExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 330F));
            layoutExperiencias.RowStyles.Clear(); layoutExperiencias.RowStyles.Add(new RowStyle(SizeType.Percent, 46F)); layoutExperiencias.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            gridExperiencias = new DataGridView();
            gridExperiencias.Dock = DockStyle.Fill;
            gridExperiencias.BackgroundColor = Color.White;
            gridExperiencias.ReadOnly = true;
            gridExperiencias.AllowUserToAddRows = false;
            gridExperiencias.AllowUserToDeleteRows = false;
            gridExperiencias.RowHeadersVisible = false;
            gridExperiencias.MultiSelect = false;
            gridExperiencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridExperiencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridExperiencias.BorderStyle = BorderStyle.None;
            layoutExperiencias.Controls.Add(gridExperiencias, 0, 0);
            var panelExperiencias = new Panel();
            panelExperiencias.Dock = DockStyle.Fill;
            panelExperiencias.AutoScroll = true;
            layoutExperiencias.Controls.Add(panelExperiencias, 0, 1);
            var layoutHabilidades = new TableLayoutPanel();
            layoutHabilidades.Dock = DockStyle.Fill;
            layoutHabilidades.ColumnCount = 1;
            layoutHabilidades.RowCount = 2;
            layoutHabilidades.BackColor = Color.Transparent;
            pageHabilidades.Controls.Add(layoutHabilidades);
            layoutHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            layoutHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 330F));
            layoutHabilidades.RowStyles.Clear(); layoutHabilidades.RowStyles.Add(new RowStyle(SizeType.Percent, 46F)); layoutHabilidades.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            gridHabilidades = new DataGridView();
            gridHabilidades.Dock = DockStyle.Fill;
            gridHabilidades.BackgroundColor = Color.White;
            gridHabilidades.ReadOnly = true;
            gridHabilidades.AllowUserToAddRows = false;
            gridHabilidades.AllowUserToDeleteRows = false;
            gridHabilidades.RowHeadersVisible = false;
            gridHabilidades.MultiSelect = false;
            gridHabilidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridHabilidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHabilidades.BorderStyle = BorderStyle.None;
            layoutHabilidades.Controls.Add(gridHabilidades, 0, 0);
            var panelHabilidades = new Panel();
            panelHabilidades.Dock = DockStyle.Fill;
            panelHabilidades.AutoScroll = true;
            layoutHabilidades.Controls.Add(panelHabilidades, 0, 1);
            var layoutCompetencias = new TableLayoutPanel();
            layoutCompetencias.Dock = DockStyle.Fill;
            layoutCompetencias.ColumnCount = 1;
            layoutCompetencias.RowCount = 2;
            layoutCompetencias.BackColor = Color.Transparent;
            pageCompetencias.Controls.Add(layoutCompetencias);
            layoutCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0F));
            layoutCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            layoutCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 330F));
            layoutCompetencias.RowStyles.Clear(); layoutCompetencias.RowStyles.Add(new RowStyle(SizeType.Percent, 46F)); layoutCompetencias.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            gridCompetencias = new DataGridView();
            gridCompetencias.Dock = DockStyle.Fill;
            gridCompetencias.BackgroundColor = Color.White;
            gridCompetencias.ReadOnly = true;
            gridCompetencias.AllowUserToAddRows = false;
            gridCompetencias.AllowUserToDeleteRows = false;
            gridCompetencias.RowHeadersVisible = false;
            gridCompetencias.MultiSelect = false;
            gridCompetencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCompetencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCompetencias.BorderStyle = BorderStyle.None;
            layoutCompetencias.Controls.Add(gridCompetencias, 0, 0);
            var panelCompetencias = new Panel();
            panelCompetencias.Dock = DockStyle.Fill;
            panelCompetencias.AutoScroll = true;
            layoutCompetencias.Controls.Add(panelCompetencias, 0, 1);
            var editFormaciones = new TableLayoutPanel();
            editFormaciones.Dock = DockStyle.Fill;
            editFormaciones.ColumnCount = 2;
            editFormaciones.RowCount = 7;
            editFormaciones.BackColor = Color.Transparent;
            panelFormaciones.Controls.Add(editFormaciones);
            editFormaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editFormaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editFormaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editFormaciones.Dock = DockStyle.Top; editFormaciones.Height = 315; editFormaciones.ColumnStyles.Clear(); editFormaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180)); editFormaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lbltxtInstitucion = new Label();
            lbltxtInstitucion.Text = "Institución";
            lbltxtInstitucion.Dock = DockStyle.Fill;
            lbltxtInstitucion.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtInstitucion.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtInstitucion.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtInstitucion.AutoSize = false;
            editFormaciones.Controls.Add(lbltxtInstitucion, 0, 0);
            txtInstitucion = new TextBox();
            txtInstitucion.Dock = DockStyle.None;
            txtInstitucion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtInstitucion.Height = 30;
            txtInstitucion.Font = new Font("Segoe UI", 10F);
            txtInstitucion.Margin = new Padding(8, 7, 8, 7);
            txtInstitucion.BorderStyle = BorderStyle.FixedSingle;
            editFormaciones.Controls.Add(txtInstitucion, 1, 0);
            var lbltxtTitulo = new Label();
            lbltxtTitulo.Text = "Título";
            lbltxtTitulo.Dock = DockStyle.Fill;
            lbltxtTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtTitulo.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtTitulo.AutoSize = false;
            editFormaciones.Controls.Add(lbltxtTitulo, 0, 1);
            txtTitulo = new TextBox();
            txtTitulo.Dock = DockStyle.None;
            txtTitulo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTitulo.Height = 30;
            txtTitulo.Font = new Font("Segoe UI", 10F);
            txtTitulo.Margin = new Padding(8, 7, 8, 7);
            txtTitulo.BorderStyle = BorderStyle.FixedSingle;
            editFormaciones.Controls.Add(txtTitulo, 1, 1);
            var lbltxtInicioF = new Label();
            lbltxtInicioF.Text = "Año de inicio";
            lbltxtInicioF.Dock = DockStyle.Fill;
            lbltxtInicioF.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtInicioF.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtInicioF.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtInicioF.AutoSize = false;
            editFormaciones.Controls.Add(lbltxtInicioF, 0, 2);
            txtInicioF = new MaskedTextBox();
            txtInicioF.Mask = "0000";
            txtInicioF.PromptChar = '_';
            txtInicioF.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            txtInicioF.HidePromptOnLeave = false;
            txtInicioF.BeepOnError = false;
            txtInicioF.Dock = DockStyle.None;
            txtInicioF.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtInicioF.Height = 30;
            txtInicioF.Font = new Font("Segoe UI", 10F);
            txtInicioF.Margin = new Padding(8, 7, 8, 7);
            txtInicioF.BorderStyle = BorderStyle.FixedSingle;
            editFormaciones.Controls.Add(txtInicioF, 1, 2);
            var lbltxtFinF = new Label();
            lbltxtFinF.Text = "Año de finalización";
            lbltxtFinF.Dock = DockStyle.Fill;
            lbltxtFinF.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtFinF.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtFinF.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtFinF.AutoSize = false;
            editFormaciones.Controls.Add(lbltxtFinF, 0, 3);
            txtFinF = new MaskedTextBox();
            txtFinF.Mask = "0000";
            txtFinF.PromptChar = '_';
            txtFinF.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            txtFinF.HidePromptOnLeave = false;
            txtFinF.BeepOnError = false;
            txtFinF.Dock = DockStyle.None;
            txtFinF.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFinF.Height = 30;
            txtFinF.Font = new Font("Segoe UI", 10F);
            txtFinF.Margin = new Padding(8, 7, 8, 7);
            txtFinF.BorderStyle = BorderStyle.FixedSingle;
            editFormaciones.Controls.Add(txtFinF, 1, 3);
            btnDiploma = new Button();
            btnDiploma.Text = "Adjuntar diploma (PDF o imagen)";
            btnDiploma.Dock = DockStyle.None;
            btnDiploma.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnDiploma.Height = 36;
            btnDiploma.FlatStyle = FlatStyle.Flat;
            btnDiploma.BackColor = Color.FromArgb(245, 242, 234);
            btnDiploma.ForeColor = Color.FromArgb(28, 28, 28);
            btnDiploma.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDiploma.Margin = new Padding(6);
            btnDiploma.FlatAppearance.BorderSize = 0;
            editFormaciones.Controls.Add(btnDiploma, 1, 4);
            lblArchivo = new Label();
            lblArchivo.Text = "Sin archivo nuevo";
            lblArchivo.Dock = DockStyle.Fill;
            lblArchivo.TextAlign = ContentAlignment.MiddleLeft;
            lblArchivo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblArchivo.ForeColor = Color.FromArgb(34, 34, 34);
            lblArchivo.AutoSize = false;
            editFormaciones.Controls.Add(lblArchivo, 0, 5);
            btnVerDiploma = new Button();
            btnVerDiploma.Text = "Ver diploma guardado";
            btnVerDiploma.Dock = DockStyle.None;
            btnVerDiploma.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnVerDiploma.Height = 36;
            btnVerDiploma.FlatStyle = FlatStyle.Flat;
            btnVerDiploma.BackColor = Color.FromArgb(245, 242, 234);
            btnVerDiploma.ForeColor = Color.FromArgb(28, 28, 28);
            btnVerDiploma.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerDiploma.Margin = new Padding(6);
            btnVerDiploma.FlatAppearance.BorderSize = 0;
            editFormaciones.Controls.Add(btnVerDiploma, 1, 5);
            var actionsFormaciones = new FlowLayoutPanel();
            actionsFormaciones.Dock = DockStyle.Fill;
            actionsFormaciones.FlowDirection = FlowDirection.LeftToRight;
            actionsFormaciones.WrapContents = false;
            editFormaciones.Controls.Add(actionsFormaciones, 1, 6);
            btnNuevoFormaciones = new Button();
            btnNuevoFormaciones.Text = "Nuevo";
            btnNuevoFormaciones.Dock = DockStyle.Fill;
            btnNuevoFormaciones.FlatStyle = FlatStyle.Flat;
            btnNuevoFormaciones.BackColor = Color.FromArgb(245, 242, 234);
            btnNuevoFormaciones.ForeColor = Color.FromArgb(28, 28, 28);
            btnNuevoFormaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevoFormaciones.Margin = new Padding(6);
            actionsFormaciones.Controls.Add(btnNuevoFormaciones);
            btnNuevoFormaciones.FlatAppearance.BorderSize = 0;
            btnNuevoFormaciones.Dock = DockStyle.None; btnNuevoFormaciones.Width = 112; btnNuevoFormaciones.Height = 35;
            btnGuardarFormaciones = new Button();
            btnGuardarFormaciones.Text = "Guardar";
            btnGuardarFormaciones.Dock = DockStyle.Fill;
            btnGuardarFormaciones.FlatStyle = FlatStyle.Flat;
            btnGuardarFormaciones.BackColor = Color.FromArgb(28, 28, 28);
            btnGuardarFormaciones.ForeColor = Color.White;
            btnGuardarFormaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarFormaciones.Margin = new Padding(6);
            actionsFormaciones.Controls.Add(btnGuardarFormaciones);
            btnGuardarFormaciones.FlatAppearance.BorderSize = 0;
            btnGuardarFormaciones.Dock = DockStyle.None; btnGuardarFormaciones.Width = 112; btnGuardarFormaciones.Height = 35;
            btnEliminarFormaciones = new Button();
            btnEliminarFormaciones.Text = "Eliminar";
            btnEliminarFormaciones.Dock = DockStyle.Fill;
            btnEliminarFormaciones.FlatStyle = FlatStyle.Flat;
            btnEliminarFormaciones.BackColor = Color.FromArgb(245, 242, 234);
            btnEliminarFormaciones.ForeColor = Color.FromArgb(28, 28, 28);
            btnEliminarFormaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminarFormaciones.Margin = new Padding(6);
            actionsFormaciones.Controls.Add(btnEliminarFormaciones);
            btnEliminarFormaciones.FlatAppearance.BorderSize = 0;
            btnEliminarFormaciones.Dock = DockStyle.None; btnEliminarFormaciones.Width = 112; btnEliminarFormaciones.Height = 35;
            var editExperiencias = new TableLayoutPanel();
            editExperiencias.Dock = DockStyle.Fill;
            editExperiencias.ColumnCount = 2;
            editExperiencias.RowCount = 6;
            editExperiencias.BackColor = Color.Transparent;
            panelExperiencias.Controls.Add(editExperiencias);
            editExperiencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editExperiencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editExperiencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editExperiencias.Dock = DockStyle.Top; editExperiencias.Height = 270; editExperiencias.ColumnStyles.Clear(); editExperiencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180)); editExperiencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lbltxtCargo = new Label();
            lbltxtCargo.Text = "Cargo";
            lbltxtCargo.Dock = DockStyle.Fill;
            lbltxtCargo.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtCargo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtCargo.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtCargo.AutoSize = false;
            editExperiencias.Controls.Add(lbltxtCargo, 0, 0);
            txtCargo = new TextBox();
            txtCargo.Dock = DockStyle.None;
            txtCargo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCargo.Height = 30;
            txtCargo.Font = new Font("Segoe UI", 10F);
            txtCargo.Margin = new Padding(8, 7, 8, 7);
            txtCargo.BorderStyle = BorderStyle.FixedSingle;
            editExperiencias.Controls.Add(txtCargo, 1, 0);
            var lbltxtEntidad = new Label();
            lbltxtEntidad.Text = "Entidad";
            lbltxtEntidad.Dock = DockStyle.Fill;
            lbltxtEntidad.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtEntidad.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtEntidad.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtEntidad.AutoSize = false;
            editExperiencias.Controls.Add(lbltxtEntidad, 0, 1);
            txtEntidad = new TextBox();
            txtEntidad.Dock = DockStyle.None;
            txtEntidad.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEntidad.Height = 30;
            txtEntidad.Font = new Font("Segoe UI", 10F);
            txtEntidad.Margin = new Padding(8, 7, 8, 7);
            txtEntidad.BorderStyle = BorderStyle.FixedSingle;
            editExperiencias.Controls.Add(txtEntidad, 1, 1);
            var lbltxtInicioE = new Label();
            lbltxtInicioE.Text = "Año de inicio";
            lbltxtInicioE.Dock = DockStyle.Fill;
            lbltxtInicioE.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtInicioE.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtInicioE.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtInicioE.AutoSize = false;
            editExperiencias.Controls.Add(lbltxtInicioE, 0, 2);
            txtInicioE = new MaskedTextBox();
            txtInicioE.Mask = "0000";
            txtInicioE.PromptChar = '_';
            txtInicioE.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            txtInicioE.HidePromptOnLeave = false;
            txtInicioE.BeepOnError = false;
            txtInicioE.Dock = DockStyle.None;
            txtInicioE.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtInicioE.Height = 30;
            txtInicioE.Font = new Font("Segoe UI", 10F);
            txtInicioE.Margin = new Padding(8, 7, 8, 7);
            txtInicioE.BorderStyle = BorderStyle.FixedSingle;
            editExperiencias.Controls.Add(txtInicioE, 1, 2);
            var lbltxtFinE = new Label();
            lbltxtFinE.Text = "Año de finalización";
            lbltxtFinE.Dock = DockStyle.Fill;
            lbltxtFinE.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtFinE.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtFinE.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtFinE.AutoSize = false;
            editExperiencias.Controls.Add(lbltxtFinE, 0, 3);
            txtFinE = new MaskedTextBox();
            txtFinE.Mask = "0000";
            txtFinE.PromptChar = '_';
            txtFinE.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            txtFinE.HidePromptOnLeave = false;
            txtFinE.BeepOnError = false;
            txtFinE.Dock = DockStyle.None;
            txtFinE.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFinE.Height = 30;
            txtFinE.Font = new Font("Segoe UI", 10F);
            txtFinE.Margin = new Padding(8, 7, 8, 7);
            txtFinE.BorderStyle = BorderStyle.FixedSingle;
            editExperiencias.Controls.Add(txtFinE, 1, 3);
            var lbltxtDescripcion = new Label();
            lbltxtDescripcion.Text = "Descripción";
            lbltxtDescripcion.Dock = DockStyle.Fill;
            lbltxtDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            lbltxtDescripcion.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lbltxtDescripcion.ForeColor = Color.FromArgb(34, 34, 34);
            lbltxtDescripcion.AutoSize = false;
            editExperiencias.Controls.Add(lbltxtDescripcion, 0, 4);
            txtDescripcion = new TextBox();
            txtDescripcion.Dock = DockStyle.None;
            txtDescripcion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.Height = 30;
            txtDescripcion.Font = new Font("Segoe UI", 10F);
            txtDescripcion.Margin = new Padding(8, 7, 8, 7);
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            editExperiencias.Controls.Add(txtDescripcion, 1, 4);
            var actionsExperiencias = new FlowLayoutPanel();
            actionsExperiencias.Dock = DockStyle.Fill;
            actionsExperiencias.FlowDirection = FlowDirection.LeftToRight;
            actionsExperiencias.WrapContents = false;
            editExperiencias.Controls.Add(actionsExperiencias, 1, 5);
            btnNuevoExperiencias = new Button();
            btnNuevoExperiencias.Text = "Nuevo";
            btnNuevoExperiencias.Dock = DockStyle.Fill;
            btnNuevoExperiencias.FlatStyle = FlatStyle.Flat;
            btnNuevoExperiencias.BackColor = Color.FromArgb(245, 242, 234);
            btnNuevoExperiencias.ForeColor = Color.FromArgb(28, 28, 28);
            btnNuevoExperiencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevoExperiencias.Margin = new Padding(6);
            actionsExperiencias.Controls.Add(btnNuevoExperiencias);
            btnNuevoExperiencias.FlatAppearance.BorderSize = 0;
            btnNuevoExperiencias.Dock = DockStyle.None; btnNuevoExperiencias.Width = 112; btnNuevoExperiencias.Height = 35;
            btnGuardarExperiencias = new Button();
            btnGuardarExperiencias.Text = "Guardar";
            btnGuardarExperiencias.Dock = DockStyle.Fill;
            btnGuardarExperiencias.FlatStyle = FlatStyle.Flat;
            btnGuardarExperiencias.BackColor = Color.FromArgb(28, 28, 28);
            btnGuardarExperiencias.ForeColor = Color.White;
            btnGuardarExperiencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarExperiencias.Margin = new Padding(6);
            actionsExperiencias.Controls.Add(btnGuardarExperiencias);
            btnGuardarExperiencias.FlatAppearance.BorderSize = 0;
            btnGuardarExperiencias.Dock = DockStyle.None; btnGuardarExperiencias.Width = 112; btnGuardarExperiencias.Height = 35;
            btnEliminarExperiencias = new Button();
            btnEliminarExperiencias.Text = "Eliminar";
            btnEliminarExperiencias.Dock = DockStyle.Fill;
            btnEliminarExperiencias.FlatStyle = FlatStyle.Flat;
            btnEliminarExperiencias.BackColor = Color.FromArgb(245, 242, 234);
            btnEliminarExperiencias.ForeColor = Color.FromArgb(28, 28, 28);
            btnEliminarExperiencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminarExperiencias.Margin = new Padding(6);
            actionsExperiencias.Controls.Add(btnEliminarExperiencias);
            btnEliminarExperiencias.FlatAppearance.BorderSize = 0;
            btnEliminarExperiencias.Dock = DockStyle.None; btnEliminarExperiencias.Width = 112; btnEliminarExperiencias.Height = 35;
            var editHabilidades = new TableLayoutPanel();
            editHabilidades.Dock = DockStyle.Fill;
            editHabilidades.ColumnCount = 2;
            editHabilidades.RowCount = 3;
            editHabilidades.BackColor = Color.Transparent;
            panelHabilidades.Controls.Add(editHabilidades);
            editHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            editHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            editHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            editHabilidades.Dock = DockStyle.Top; editHabilidades.Height = 170; editHabilidades.ColumnStyles.Clear(); editHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180)); editHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lblcboHabilidades = new Label();
            lblcboHabilidades.Text = "Habilidad";
            lblcboHabilidades.Dock = DockStyle.Fill;
            lblcboHabilidades.TextAlign = ContentAlignment.MiddleLeft;
            lblcboHabilidades.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblcboHabilidades.ForeColor = Color.FromArgb(34, 34, 34);
            lblcboHabilidades.AutoSize = false;
            editHabilidades.Controls.Add(lblcboHabilidades, 0, 0);
            cboHabilidades = new ComboBox();
            cboHabilidades.Dock = DockStyle.Fill;
            cboHabilidades.DropDownStyle = ComboBoxStyle.DropDown;
            cboHabilidades.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboHabilidades.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboHabilidades.MaxDropDownItems = 12;
            cboHabilidades.Margin = new Padding(8);
            editHabilidades.Controls.Add(cboHabilidades, 1, 0);
            var lblcboTipo = new Label();
            lblcboTipo.Text = "Tipo";
            lblcboTipo.Dock = DockStyle.Fill;
            lblcboTipo.TextAlign = ContentAlignment.MiddleLeft;
            lblcboTipo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblcboTipo.ForeColor = Color.FromArgb(34, 34, 34);
            lblcboTipo.AutoSize = false;
            editHabilidades.Controls.Add(lblcboTipo, 0, 1);
            cboTipo = new ComboBox();
            cboTipo.Dock = DockStyle.Fill;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Margin = new Padding(8);
            editHabilidades.Controls.Add(cboTipo, 1, 1);
            var actionsHabilidades = new FlowLayoutPanel();
            actionsHabilidades.Dock = DockStyle.Fill;
            actionsHabilidades.WrapContents = false;
            editHabilidades.Controls.Add(actionsHabilidades, 1, 2);
            btnNuevoHabilidades = new Button();
            btnNuevoHabilidades.Text = "Nuevo";
            btnNuevoHabilidades.Dock = DockStyle.Fill;
            btnNuevoHabilidades.FlatStyle = FlatStyle.Flat;
            btnNuevoHabilidades.BackColor = Color.FromArgb(245, 242, 234);
            btnNuevoHabilidades.ForeColor = Color.FromArgb(28, 28, 28);
            btnNuevoHabilidades.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevoHabilidades.Margin = new Padding(6);
            actionsHabilidades.Controls.Add(btnNuevoHabilidades);
            btnNuevoHabilidades.FlatAppearance.BorderSize = 0;
            btnNuevoHabilidades.Dock = DockStyle.None; btnNuevoHabilidades.Width = 112; btnNuevoHabilidades.Height = 35;
            btnGuardarHabilidades = new Button();
            btnGuardarHabilidades.Text = "Guardar";
            btnGuardarHabilidades.Dock = DockStyle.Fill;
            btnGuardarHabilidades.FlatStyle = FlatStyle.Flat;
            btnGuardarHabilidades.BackColor = Color.FromArgb(28, 28, 28);
            btnGuardarHabilidades.ForeColor = Color.White;
            btnGuardarHabilidades.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarHabilidades.Margin = new Padding(6);
            actionsHabilidades.Controls.Add(btnGuardarHabilidades);
            btnGuardarHabilidades.FlatAppearance.BorderSize = 0;
            btnGuardarHabilidades.Dock = DockStyle.None; btnGuardarHabilidades.Width = 112; btnGuardarHabilidades.Height = 35;
            btnEliminarHabilidades = new Button();
            btnEliminarHabilidades.Text = "Eliminar";
            btnEliminarHabilidades.Dock = DockStyle.Fill;
            btnEliminarHabilidades.FlatStyle = FlatStyle.Flat;
            btnEliminarHabilidades.BackColor = Color.FromArgb(245, 242, 234);
            btnEliminarHabilidades.ForeColor = Color.FromArgb(28, 28, 28);
            btnEliminarHabilidades.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminarHabilidades.Margin = new Padding(6);
            actionsHabilidades.Controls.Add(btnEliminarHabilidades);
            btnEliminarHabilidades.FlatAppearance.BorderSize = 0;
            btnEliminarHabilidades.Dock = DockStyle.None; btnEliminarHabilidades.Width = 112; btnEliminarHabilidades.Height = 35;
            var editCompetencias = new TableLayoutPanel();
            editCompetencias.Dock = DockStyle.Fill;
            editCompetencias.ColumnCount = 2;
            editCompetencias.RowCount = 3;
            editCompetencias.BackColor = Color.Transparent;
            panelCompetencias.Controls.Add(editCompetencias);
            editCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            editCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            editCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            editCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            editCompetencias.Dock = DockStyle.Top; editCompetencias.Height = 170; editCompetencias.ColumnStyles.Clear(); editCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180)); editCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lblcboCompetencias = new Label();
            lblcboCompetencias.Text = "Competencia";
            lblcboCompetencias.Dock = DockStyle.Fill;
            lblcboCompetencias.TextAlign = ContentAlignment.MiddleLeft;
            lblcboCompetencias.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblcboCompetencias.ForeColor = Color.FromArgb(34, 34, 34);
            lblcboCompetencias.AutoSize = false;
            editCompetencias.Controls.Add(lblcboCompetencias, 0, 0);
            cboCompetencias = new ComboBox();
            cboCompetencias.Dock = DockStyle.Fill;
            cboCompetencias.DropDownStyle = ComboBoxStyle.DropDown;
            cboCompetencias.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboCompetencias.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboCompetencias.MaxDropDownItems = 12;
            cboCompetencias.Margin = new Padding(8);
            editCompetencias.Controls.Add(cboCompetencias, 1, 0);
            var lblcboDominio = new Label();
            lblcboDominio.Text = "Dominio";
            lblcboDominio.Dock = DockStyle.Fill;
            lblcboDominio.TextAlign = ContentAlignment.MiddleLeft;
            lblcboDominio.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblcboDominio.ForeColor = Color.FromArgb(34, 34, 34);
            lblcboDominio.AutoSize = false;
            editCompetencias.Controls.Add(lblcboDominio, 0, 1);
            cboDominio = new ComboBox();
            cboDominio.Dock = DockStyle.Fill;
            cboDominio.DropDownStyle = ComboBoxStyle.DropDown;
            cboDominio.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboDominio.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboDominio.MaxDropDownItems = 12;
            cboDominio.Margin = new Padding(8);
            editCompetencias.Controls.Add(cboDominio, 1, 1);
            var actionsCompetencias = new FlowLayoutPanel();
            actionsCompetencias.Dock = DockStyle.Fill;
            actionsCompetencias.WrapContents = false;
            editCompetencias.Controls.Add(actionsCompetencias, 1, 2);
            btnNuevoCompetencias = new Button();
            btnNuevoCompetencias.Text = "Nuevo";
            btnNuevoCompetencias.Dock = DockStyle.Fill;
            btnNuevoCompetencias.FlatStyle = FlatStyle.Flat;
            btnNuevoCompetencias.BackColor = Color.FromArgb(245, 242, 234);
            btnNuevoCompetencias.ForeColor = Color.FromArgb(28, 28, 28);
            btnNuevoCompetencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevoCompetencias.Margin = new Padding(6);
            actionsCompetencias.Controls.Add(btnNuevoCompetencias);
            btnNuevoCompetencias.FlatAppearance.BorderSize = 0;
            btnNuevoCompetencias.Dock = DockStyle.None; btnNuevoCompetencias.Width = 112; btnNuevoCompetencias.Height = 35;
            btnGuardarCompetencias = new Button();
            btnGuardarCompetencias.Text = "Guardar";
            btnGuardarCompetencias.Dock = DockStyle.Fill;
            btnGuardarCompetencias.FlatStyle = FlatStyle.Flat;
            btnGuardarCompetencias.BackColor = Color.FromArgb(28, 28, 28);
            btnGuardarCompetencias.ForeColor = Color.White;
            btnGuardarCompetencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarCompetencias.Margin = new Padding(6);
            actionsCompetencias.Controls.Add(btnGuardarCompetencias);
            btnGuardarCompetencias.FlatAppearance.BorderSize = 0;
            btnGuardarCompetencias.Dock = DockStyle.None; btnGuardarCompetencias.Width = 112; btnGuardarCompetencias.Height = 35;
            btnEliminarCompetencias = new Button();
            btnEliminarCompetencias.Text = "Eliminar";
            btnEliminarCompetencias.Dock = DockStyle.Fill;
            btnEliminarCompetencias.FlatStyle = FlatStyle.Flat;
            btnEliminarCompetencias.BackColor = Color.FromArgb(245, 242, 234);
            btnEliminarCompetencias.ForeColor = Color.FromArgb(28, 28, 28);
            btnEliminarCompetencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminarCompetencias.Margin = new Padding(6);
            actionsCompetencias.Controls.Add(btnEliminarCompetencias);
            btnEliminarCompetencias.FlatAppearance.BorderSize = 0;
            btnEliminarCompetencias.Dock = DockStyle.None; btnEliminarCompetencias.Width = 112; btnEliminarCompetencias.Height = 35;
            cboTipo.Items.AddRange(new object[] { "Seleccione...", "Blanda", "Tecnica" });
            cboTipo.SelectedIndex = 0;
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            ResumeLayout(false);
            DistribuirSeccionesPerfil();
        }
    }
}
