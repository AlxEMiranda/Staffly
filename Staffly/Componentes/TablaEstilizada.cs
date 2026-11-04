using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    // DataGridView con el estilo de Staffly: encabezado blanco, filas limpias,
    // tarjeta redondeada, barra de desplazamiento fina y columna opcional en forma de badge.
    //
    // Uso en cualquier formulario:
    //   1. Cambiar el tipo del grid a TablaEstilizada (en el Designer.cs).
    //   2. (opcional) tabla.ColumnaBadge = "NombreDeLaColumna";
    //   3. tabla.EnvolverEnTarjeta();   // después de InitializeComponent()
    public class TablaEstilizada : DataGridView
    {
        private ScrollbarFina scrollbar;
        private bool sincronizandoScroll = false;

        // ---------- apariencia ----------

        [Category("Appearance Custom")]
        [Description("Radio de las esquinas de la tarjeta que envuelve la tabla")]
        [DefaultValue(14)]
        public int RadioEsquinas { get; set; } = 14;

        [Category("Appearance Custom")]
        [Description("Espacio a la izquierda del contenido de cada celda")]
        [DefaultValue(12)]
        public int MargenLateral { get; set; } = 12;

        [Category("Appearance Custom")]
        [Description("Nombre (Name) de la columna que se dibuja como badge. Vacío = ninguna")]
        [DefaultValue("")]
        public string ColumnaBadge { get; set; } = "";

        [Category("Appearance Custom")]
        [Description("Color del borde de la tarjeta")]
        public Color ColorBordeTarjeta { get; set; } = Color.FromArgb(235, 233, 225);

        // ---------- constructor ----------

        public TablaEstilizada()
        {
            AutoGenerateColumns = true;
            ReadOnly = true;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            MultiSelect = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            RowHeadersVisible = false;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // fondo y bordes: todo blanco, solo una línea fina entre filas
            BackgroundColor = Color.White;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            GridColor = Color.FromArgb(235, 233, 225);
            EnableHeadersVisualStyles = false;

            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(40, 40, 40),
                Font = new Font("Segoe UI", 9.5F),
                SelectionBackColor = Color.FromArgb(249, 248, 244),
                SelectionForeColor = Color.FromArgb(40, 40, 40),
                Padding = new Padding(12, 0, 0, 0)
            };

            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 44;
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(100, 100, 100),
                SelectionBackColor = Color.White,
                SelectionForeColor = Color.FromArgb(100, 100, 100),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };

            RowTemplate.Height = 44;
        }

        // ---------- tarjeta redondeada + barra fina ----------

        // mete la tabla dentro de un RoundedPanel y cambia la barra nativa por la fina
        public void EnvolverEnTarjeta()
        {
            if (DesignMode || Parent == null || Parent is RoundedPanel) return;

            Control padre = Parent;
            Padding margenOriginal = Margin;

            RoundedPanel tarjeta = new RoundedPanel
            {
                Name = "tarjeta" + Name,
                Margin = margenOriginal,
                Padding = new Padding(1),
                BorderRadius = RadioEsquinas,
                BorderThickness = 1,
                BorderColor = ColorBordeTarjeta,
                FillColor = Color.White
            };

            if (padre is TableLayoutPanel layout)
            {
                TableLayoutPanelCellPosition posicion = layout.GetPositionFromControl(this);
                int filas = layout.GetRowSpan(this);
                int columnas = layout.GetColumnSpan(this);

                tarjeta.Dock = DockStyle.Fill;
                layout.Controls.Remove(this);
                layout.Controls.Add(tarjeta, posicion.Column, posicion.Row);
                layout.SetRowSpan(tarjeta, filas);
                layout.SetColumnSpan(tarjeta, columnas);
            }
            else
            {
                // otro contenedor: la tarjeta ocupa el mismo lugar que tenía la tabla
                int indice = padre.Controls.GetChildIndex(this);
                tarjeta.Dock = Dock;
                tarjeta.Anchor = Anchor;
                tarjeta.Bounds = Bounds;
                padre.Controls.Remove(this);
                padre.Controls.Add(tarjeta);
                padre.Controls.SetChildIndex(tarjeta, indice);
            }

            Margin = Padding.Empty;
            Dock = DockStyle.Fill;
            ScrollBars = ScrollBars.None;

            scrollbar = new ScrollbarFina
            {
                Name = "scrollbar" + Name,
                Dock = DockStyle.Right,
                Width = 16,
                MargenSuperior = ColumnHeadersHeight + 4,
                MargenInferior = 12,
                Visible = false
            };
            scrollbar.ValorCambiado += Scrollbar_ValorCambiado;

            tarjeta.Controls.Add(this);
            tarjeta.Controls.Add(scrollbar);
            BringToFront(); // el grid se acopla de último (Fill)

            AplicarEsquinasRedondas();
            SincronizarScrollbar();
        }

        private void AplicarEsquinasRedondas()
        {
            if (!(Parent is RoundedPanel) || Width <= 0 || Height <= 0) return;

            using (GraphicsPath path = Dibujo.Redondeado(
                new RectangleF(0, 0, Width, Height), Math.Max(0, RadioEsquinas - 1)))
            {
                Region anterior = Region;
                Region = new Region(path);
                anterior?.Dispose();
            }
        }

        private void Scrollbar_ValorCambiado(object sender, EventArgs e)
        {
            if (sincronizandoScroll) return;

            int fila = scrollbar.Valor;
            if (fila >= 0 && fila < RowCount)
                FirstDisplayedScrollingRowIndex = fila;
        }

        private void SincronizarScrollbar()
        {
            if (scrollbar == null) return;

            if (RowCount == 0)
            {
                scrollbar.Visible = false;
                return;
            }

            int total = RowCount;
            int visibles = Math.Max(1, DisplayedRowCount(false));
            bool hayDesborde = total > visibles;

            sincronizandoScroll = true;
            try
            {
                scrollbar.Visible = hayDesborde;
                if (hayDesborde)
                {
                    int primera = Math.Max(0, FirstDisplayedScrollingRowIndex);
                    scrollbar.Configurar(total, visibles, primera);
                }
            }
            finally
            {
                sincronizandoScroll = false;
            }
        }

        // ---------- eventos ----------

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AplicarEsquinasRedondas();
            SincronizarScrollbar();
        }

        protected override void OnScroll(ScrollEventArgs e)
        {
            base.OnScroll(e);
            SincronizarScrollbar();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            // con la barra fina activa: una fila por cada paso de la rueda
            if (scrollbar != null)
            {
                if (scrollbar.Visible) scrollbar.Valor += e.Delta > 0 ? -1 : 1;
                if (e is HandledMouseEventArgs manejado) manejado.Handled = true;
                return;
            }

            base.OnMouseWheel(e);
        }

        protected override void OnDataBindingComplete(DataGridViewBindingCompleteEventArgs e)
        {
            base.OnDataBindingComplete(e);

            // evita que la primera fila salga seleccionada al cargar
            ClearSelection();
            CurrentCell = null;
            SincronizarScrollbar();
        }

        // ---------- badge ----------

        // colores del badge según el texto; se puede sobrescribir en una clase hija
        protected virtual void ObtenerColoresBadge(string valor, out Color fondo, out Color texto)
        {
            bool activo = valor.Equals("Activo", StringComparison.OrdinalIgnoreCase);
            fondo = activo ? Color.FromArgb(209, 250, 229) : Color.FromArgb(254, 226, 226);
            texto = activo ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);
        }

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            if (!string.IsNullOrEmpty(ColumnaBadge) &&
                e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.Value != null &&
                Columns.Contains(ColumnaBadge) &&
                e.ColumnIndex == Columns[ColumnaBadge].Index)
            {
                PintarBadge(e);
                return;
            }

            base.OnCellPainting(e);
        }

        private void PintarBadge(DataGridViewCellPaintingEventArgs e)
        {
            string texto = e.Value.ToString();
            ObtenerColoresBadge(texto, out Color fondoBadge, out Color colorTexto);

            // fondo de la celda y línea inferior
            bool seleccionada = (e.State & DataGridViewElementStates.Selected) != 0;
            Color fondoCelda = seleccionada ? e.CellStyle.SelectionBackColor : e.CellStyle.BackColor;
            using (SolidBrush brush = new SolidBrush(fondoCelda))
                e.Graphics.FillRectangle(brush, e.CellBounds);
            using (Pen pen = new Pen(GridColor))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                                         e.CellBounds.Right, e.CellBounds.Bottom - 1);

            using (Font fuente = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            {
                Size tam = TextRenderer.MeasureText(texto, fuente);
                int alto = 24;
                Rectangle badge = new Rectangle(
                    e.CellBounds.X + MargenLateral,
                    e.CellBounds.Y + (e.CellBounds.Height - alto) / 2,
                    tam.Width + 20,
                    alto);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RectanguloRedondeado(badge, alto / 2))
                using (SolidBrush brush = new SolidBrush(fondoBadge))
                    e.Graphics.FillPath(brush, path);

                TextRenderer.DrawText(e.Graphics, texto, fuente, badge, colorTexto,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            e.Handled = true;
        }

        private static GraphicsPath RectanguloRedondeado(Rectangle r, int radio)
        {
            int d = radio * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}