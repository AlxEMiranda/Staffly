using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes // <-- ASEGÚRATE DE QUE SEA "Staffly", NO "Stafty_copy"
{
    [ToolboxItem(true)]
    public partial class DashboardBarList : RoundedPanel
    {
        // ==========================================
        // ESTRUCTURA INTERNA DE DATOS
        // ==========================================
        public class BarItem
        {
            public string Label { get; set; } = "";
            public int Value { get; set; } = 0;
        }

        // ==========================================
        // PROPIEDADES DE CONTENIDO
        // ==========================================
        private string title = "Título del Gráfico";
        [Category("Custom Chart")]
        [Description("Título principal del gráfico de barras")]
        public string Title
        {
            get => title;
            set { title = value; Invalidate(); }
        }

        private string topRightLabel = "128";
        [Category("Custom Chart")]
        [Description("Texto que aparece en la esquina superior derecha")]
        public string TopRightLabel
        {
            get => topRightLabel;
            set { topRightLabel = value; Invalidate(); }
        }

        private Color barColor = Color.FromArgb(242, 175, 45);
        [Category("Custom Chart")]
        [Description("Color de relleno de las barras")]
        public Color BarColor
        {
            get => barColor;
            set { barColor = value; Invalidate(); }
        }

        private int maxValue = 50;
        [Category("Custom Chart")]
        [Description("Valor máximo de referencia para calcular el porcentaje de las barras (100%)")]
        public int MaxValue
        {
            get => maxValue;
            set { maxValue = Math.Max(1, value); Invalidate(); }
        }

        private List<BarItem> _items = new List<BarItem>();

        // ==========================================
        // CONSTRUCTOR
        // ==========================================
        public DashboardBarList()
        {
            // Estas propiedades ya existen en RoundedPanel, las inicializamos aquí por comodidad
            this.BorderRadius = 14;
            this.BorderThickness = 1;
            this.BorderColor = Color.FromArgb(232, 228, 214);
            this.FillColor = Color.White;

            this.Size = new Size(260, 200);
            this.DoubleBuffered = true;
        }

        // ==========================================
        // MÉTODOS PÚBLICOS PARA GESTIONAR ITEMS
        // ==========================================
        public void ClearItems()
        {
            _items.Clear();
            Invalidate();
        }

        public void AddItem(string label, int value)
        {
            _items.Add(new BarItem { Label = label, Value = value });
            Invalidate();
        }

        public void RemoveItemAt(int index)
        {
            if (index >= 0 && index < _items.Count)
            {
                _items.RemoveAt(index);
                Invalidate();
            }
        }

        public void SetItems(List<BarItem> items)
        {
            _items = items ?? new List<BarItem>();
            Invalidate();
        }

        // ==========================================
        // LÓGICA DE DIBUJO
        // ==========================================
        protected override void OnPaint(PaintEventArgs e)
        {
            // Llama a base.OnPaint(e) para que RoundedPanel dibuje el fondo y borde primero
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Font fontTitle = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font fontSub = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (Font fontValue = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brushDark = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var brushGray = new SolidBrush(Color.FromArgb(150, 150, 150)))
            {
                // 1. Dibujar Encabezados Superiores
                g.DrawString(Title, fontTitle, brushDark, new PointF(15, 16));

                using (var sfRight = new StringFormat { Alignment = StringAlignment.Far })
                {
                    g.DrawString(TopRightLabel, fontSub, brushGray, new RectangleF(Width - 115, 18, 100, 20), sfRight);
                }

                // 2. Dibujar Filas de Barras
                float startY = 48;
                float rowHeight = 28;
                float maxBarWidth = Width - 145;

                for (int i = 0; i < _items.Count; i++)
                {
                    if (startY + (i * rowHeight) + rowHeight > Height - 10) break;

                    BarItem item = _items[i];
                    float currentY = startY + (i * rowHeight);

                    // Etiqueta izquierda
                    var rectLabel = new RectangleF(15, currentY, maxBarWidth - 10, 20);
                    using (var sfLeft = new StringFormat { Trimming = StringTrimming.EllipsisCharacter })
                    {
                        g.DrawString(item.Label, fontSub, brushDark, rectLabel, sfLeft);
                    }

                    // Calcular porcentaje y ancho de la barra
                    float pct = MaxValue > 0 ? (float)item.Value / MaxValue : 0f;
                    if (pct > 1f) pct = 1f;
                    if (pct < 0f) pct = 0f;

                    float currentBarWidth = maxBarWidth * pct;
                    float barH = 6;
                    float barX = Width - maxBarWidth - 35;
                    float barY = currentY + ((20 - barH) / 2f);

                    // Fondo gris sutil de la pista de la barra
                    var rectBg = new RectangleF(barX, barY, maxBarWidth, barH);
                    using (GraphicsPath pathBg = CreateRoundedRectangle(rectBg, barH / 2f))
                    using (var brushBg = new SolidBrush(Color.FromArgb(242, 241, 236)))
                        g.FillPath(brushBg, pathBg);

                    // Relleno activo con color
                    if (currentBarWidth > 0)
                    {
                        var rectActive = new RectangleF(barX, barY, currentBarWidth, barH);
                        using (GraphicsPath pathAct = CreateRoundedRectangle(rectActive, barH / 2f))
                        using (var brushAct = new SolidBrush(BarColor))
                            g.FillPath(brushAct, pathAct);
                    }

                    // Número del extremo derecho en negrita
                    var rectVal = new RectangleF(Width - 35, currentY, 30, 20);
                    using (var sfRight = new StringFormat { Alignment = StringAlignment.Far })
                    {
                        g.DrawString(item.Value.ToString(), fontValue, brushDark, rectVal, sfRight);
                    }
                }
            }
        }

        // ==========================================
        // MÉTODO AUXILIAR PARA CREAR RECTÁNGULOS REDONDEADOS (Solo para las barras)
        // ==========================================
        private GraphicsPath CreateRoundedRectangle(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            float diameter = radius * 2;
            if (radius > rect.Width / 2) radius = rect.Width / 2;
            if (radius > rect.Height / 2) radius = rect.Height / 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}