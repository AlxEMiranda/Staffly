using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmRegistrarColaborador : Form
    {
        public FrmRegistrarColaborador()
        {
            InitializeComponent();
            CargarEjemplosVisuales();
        }


        // ====== PRUEBA VISUAL (puedes borrar todo este bloque después) ======

        private void EjAgregarFila(TableLayoutPanel lista, Control item)
        {
            lista.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            lista.RowCount = lista.RowStyles.Count;
            lista.Controls.Add(item, 0, lista.RowCount - 1);
        }

        private Control EjTarjeta(string titulo, string detalle, string etiqueta)
        {
            var item = new Panel
            {
                Height = 42,
                BackColor = Color.FromArgb(245, 242, 234),
                Margin = new Padding(0, 0, 0, 6),
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            var pnlTexto = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 5, 8, 3) };
            pnlTexto.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = detalle,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(110, 110, 110),
                AutoEllipsis = true
            });
            pnlTexto.Controls.Add(new Label
            {
                Dock = DockStyle.Top,
                Height = 19,
                Text = titulo,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 34, 34),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            });
            item.Controls.Add(pnlTexto);

            if (!string.IsNullOrEmpty(etiqueta))
            {
                int ancho = TextRenderer.MeasureText(etiqueta, new Font("Segoe UI", 8.5F)).Width + 16;
                var pnlPil = new Panel { Dock = DockStyle.Right, Width = ancho + 10 };
                pnlPil.Controls.Add(new Label
                {
                    Text = etiqueta,
                    Font = new Font("Segoe UI", 8.5F),
                    BackColor = Color.FromArgb(253, 243, 205),
                    ForeColor = Color.FromArgb(176, 120, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(ancho, 22),
                    Location = new Point(0, 10)
                });
                item.Controls.Add(pnlPil);
            }

            var btnQuitar = new Button
            {
                Dock = DockStyle.Right,
                Width = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 242, 234),
                ForeColor = Color.FromArgb(110, 110, 110),
                Font = new Font("Segoe MDL2 Assets", 9F),
                Text = "\uE711",
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnQuitar.FlatAppearance.BorderSize = 0;
            btnQuitar.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 228, 216);
            item.Controls.Add(btnQuitar);

            item.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 4, BackColor = Color.FromArgb(247, 201, 72) });
            return item;
        }

        private Control EjChip(string texto)
        {
            var chip = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                BackColor = Color.FromArgb(253, 243, 205),
                Margin = new Padding(0, 0, 8, 8),
                Padding = new Padding(10, 0, 4, 0)
            };
            chip.Controls.Add(new Label
            {
                AutoSize = true,
                Text = texto,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(34, 34, 34),
                Margin = new Padding(0, 5, 4, 5)
            });
            chip.Controls.Add(new Label
            {
                AutoSize = false,
                Size = new Size(22, 28),
                Text = "\uE711",
                Font = new Font("Segoe MDL2 Assets", 8F),
                ForeColor = Color.FromArgb(176, 120, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            });
            return chip;
        }

        private void CargarEjemplosVisuales()
        {
            // Formación
            EjAgregarFila(tlpItemsFormacion, EjTarjeta("Licenciatura en Administración de Empresas", "Universidad Nacional  ·  2016 – 2020", "Finanzas"));
            EjAgregarFila(tlpItemsFormacion, EjTarjeta("Técnico en Contabilidad", "Instituto Técnico Regional  ·  2013 – 2015", "Finanzas"));
            EjAgregarFila(tlpItemsFormacion, EjTarjeta("Diplomado en Gestión del Talento", "Centro de Capacitación  ·  2021 – 2021", "Recursos Humanos"));
            EjAgregarFila(tlpItemsFormacion, EjTarjeta("Diplomado en Gestión del Talento", "Centro de Capacitación  ·  2021 – 2021", "Recursos Humanos"));
            EjAgregarFila(tlpItemsFormacion, EjTarjeta("Diplomado en Gestión del Talento", "Centro de Capacitación  ·  2021 – 2021", "Recursos Humanos"));
            lblBadgeFormacion.Text = "3";

            // Experiencia
            EjAgregarFila(tlpItemsExperiencia, EjTarjeta("Analista de Recursos Humanos", "Distribuidora Centro  ·  2022 – 2024", null));
            EjAgregarFila(tlpItemsExperiencia, EjTarjeta("Asistente Administrativo", "Servicios Integrales S.A.  ·  2020 – 2022", null));
            EjAgregarFila(tlpItemsExperiencia, EjTarjeta("Auxiliar de Oficina", "Comercial El Progreso  ·  2018 – 2020", null));
            EjAgregarFila(tlpItemsExperiencia, EjTarjeta("Auxiliar de Oficina", "Comercial El Progreso  ·  2018 – 2020", null));
            EjAgregarFila(tlpItemsExperiencia, EjTarjeta("Auxiliar de Oficina", "Comercial El Progreso  ·  2018 – 2020", null));
            lblBadgeExperiencia.Text = "3";

            // Habilidades
            foreach (var h in new[] { "Excel avanzado", "Atención al cliente", "Nómina", "Inglés intermedio", "Gestión de personal", "Facturación" })
                flpHabilidades.Controls.Add(EjChip(h));
            lblBadgeHabilidades.Text = "6";

            // Competencias
            EjAgregarFila(tlpItemsCompetencias, EjTarjeta("Liderazgo", "Dominio del nivel", "Avanzado"));
            EjAgregarFila(tlpItemsCompetencias, EjTarjeta("Comunicación", "Dominio del nivel", "Intermedio"));
            EjAgregarFila(tlpItemsCompetencias, EjTarjeta("Trabajo en equipo", "Dominio del nivel", "Básico"));
            lblBadgeCompetencias.Text = "3";

            // Referencias
            EjAgregarFila(tlpItemsReferencias, EjTarjeta("María López Cruz", "Tel. 7123-4567", "Personal"));
            EjAgregarFila(tlpItemsReferencias, EjTarjeta("Carlos Hernández", "Tel. 7890-1234", "Laboral"));
            EjAgregarFila(tlpItemsReferencias, EjTarjeta("Ana Martínez", "Tel. 6234-5678", "Laboral"));
            lblBadgeReferencias.Text = "3";
        }

    }
}
