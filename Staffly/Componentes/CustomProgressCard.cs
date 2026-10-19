using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class CustomProgressCard : Panel
    {
        private List<ProgressItem> items = new List<ProgressItem>();

        [Category("Card Content")]
        [Description("Título principal de la tarjeta")]
        public string CardTitle { get; set; } = "Estado general";

        [Category("Card Content")]
        [Description("Texto informativo en la parte inferior")]
        public string FooterText { get; set; } = "Calculado sobre el total";

        [Category("Card Content")]
        [Description("Valor máximo de referencia para calcular el porcentaje (ej: 128)")]
        public int ReferenceMaxValue { get; set; } = 100;

        [Category("Card Appearance")]
        public int BorderRadius { get; set; } = 14;

        [Category("Card Appearance")]
        public Color BorderColor { get; set; } = Color.FromArgb(235, 233, 225);

        [Category("Card Appearance")]
        public int BorderThickness { get; set; } = 1;

        [Category("Card Appearance")]
        public Color FillColor { get; set; } = Color.FromArgb(249, 248, 244);

        [Category("Card Appearance")]
        public Color TextColor { get; set; } = Color.FromArgb(30, 30, 30);

        [Category("Card Appearance")]
        public Color LabelColor { get; set; } = Color.FromArgb(120, 120, 120);

        public CustomProgressCard()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            Size = new Size(320, 195);
        }

        /// <summary>
        /// Configura los elementos a mostrar en la tarjeta.
        /// </summary>
        public void SetItems(List<ProgressItem> newItems)
        {
            items = newItems ?? new List<ProgressItem>();
            Invalidate(); // Redibuja el control con los nuevos datos
        }

        /// <summary>
        /// Agrega un solo elemento a la tarjeta.
        /// </summary>
        public void AddItem(string label, int value, Color color)
        {
            items.Add(new ProgressItem { Label = label, Value = value, Color = color });
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float mitad = BorderThickness / 2f;
            var area = new RectangleF(mitad, mitad, Width - BorderThickness, Height - BorderThickness);

            // 1. Fondo y borde contenedor
            using (GraphicsPath path = Dibujo.Redondeado(area, BorderRadius))
            {
                using (var pincelFondo = new SolidBrush(FillColor))
                    g.FillPath(pincelFondo, path);

                if (BorderThickness > 0 && BorderColor.A > 0)
                {
                    using (var lapizBorde = new Pen(BorderColor, BorderThickness))
                        g.DrawPath(lapizBorde, path);
                }
            }

            // 2. Fuentes
            using (Font fontTitle = new Font("Segoe UI", 11.5F, FontStyle.Bold))
            using (Font fontText = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (Font fontNumber = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (Font fontFooter = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            {
                // Título principal
                TextRenderer.DrawText(g, CardTitle, fontTitle, new Point(18, 14), TextColor, TextFormatFlags.NoPadding);

                // 3. Cálculo dinámico de espacio vertical
                int topMargin = 45;      // Espacio debajo del título
                int bottomMargin = 25;   // Espacio para el footer
                int availableHeight = Height - topMargin - bottomMargin;

                int rowCount = items.Count > 0 ? items.Count : 1;
                int rowHeight = availableHeight / rowCount;

                int trackWidth = Width - 36;
                int trackX = 18;
                int trackHeight = 8;
                int textToTrackSpacing = 16;
                Color trackBgColor = Color.FromArgb(238, 237, 231);

                // 4. Dibujar cada elemento dinámicamente
                for (int i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    int currentY = topMargin + (i * rowHeight);

                    // Etiqueta (Izquierda)
                    TextRenderer.DrawText(g, item.Label, fontText, new Point(18, currentY), LabelColor, TextFormatFlags.NoPadding);

                    // Valor numérico (Derecha)
                    string valStr = item.Value.ToString();
                    Size sizeVal = TextRenderer.MeasureText(valStr, fontNumber);
                    TextRenderer.DrawText(g, valStr, fontNumber, new Point(Width - 18 - sizeVal.Width, currentY), TextColor, TextFormatFlags.NoPadding);

                    // Barra de progreso
                    DrawCardProgressBar(g, trackX, currentY + textToTrackSpacing, trackWidth, trackHeight, item.Value, ReferenceMaxValue, item.Color, trackBgColor);
                }

                // 5. Pie de página
                TextRenderer.DrawText(g, FooterText, fontFooter, new Point(18, Height - 18), Color.Gray, TextFormatFlags.NoPadding);
            }
        }

        private void DrawCardProgressBar(Graphics g, int x, int y, int width, int height, int val, int max, Color progressColor, Color trackColor)
        {
            // Fondo de la barra (track)
            RectangleF trackRect = new RectangleF(x, y, width, height);
            using (GraphicsPath trackPath = Dibujo.Redondeado(trackRect, height / 2f))
            using (SolidBrush trackBrush = new SolidBrush(trackColor))
            {
                g.FillPath(trackBrush, trackPath);
            }

            // Cálculo del porcentaje
            if (max <= 0) max = 1;
            float percent = (float)val / max;
            if (percent > 1) percent = 1; // Tope al 100%
            if (percent < 0) percent = 0;

            int fillWidth = (int)(width * percent);

            // Relleno de la barra (con progreso)
            if (fillWidth > height)
            {
                RectangleF fillRect = new RectangleF(x, y, fillWidth, height);
                using (GraphicsPath fillPath = Dibujo.Redondeado(fillRect, height / 2f))
                using (SolidBrush fillBrush = new SolidBrush(progressColor))
                {
                    g.FillPath(fillBrush, fillPath);
                }
            }
            else if (fillWidth > 0)
            {
                // Si el valor es muy pequeño, dibujamos al menos un círculo para que se vea
                RectangleF fillRect = new RectangleF(x, y, height, height);
                using (GraphicsPath fillPath = Dibujo.Redondeado(fillRect, height / 2f))
                using (SolidBrush fillBrush = new SolidBrush(progressColor))
                {
                    g.FillPath(fillBrush, fillPath);
                }
            }
        }
    }
}