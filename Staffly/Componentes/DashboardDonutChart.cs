using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class DashboardDonutChart : RoundedPanel
    {
        // ==========================================
        // PROPIEDADES DE CONTENIDO (TEXTOS)
        // ==========================================
        private string mainTitle = "Título del Gráfico";
        [Category("Donut Chart Generic")]
        [Description("Título principal de la tarjeta en la parte superior izquierda.")]
        public string MainTitle
        {
            get => mainTitle;
            set { mainTitle = value; Invalidate(); }
        }

        private string centerSubtext = "subtexto";
        [Category("Donut Chart Generic")]
        [Description("Texto central minúsculo abajo del porcentaje.")]
        public string CenterSubtext
        {
            get => centerSubtext;
            set { centerSubtext = value; Invalidate(); }
        }

        private string series1Label = "Serie 1";
        [Category("Donut Chart Generic")]
        [Description("Etiqueta para la primera serie de datos (Valor Activo).")]
        public string Series1Label
        {
            get => series1Label;
            set { series1Label = value; Invalidate(); }
        }

        private string series2Label = "Serie 2";
        [Category("Donut Chart Generic")]
        [Description("Etiqueta para la segunda serie de datos (Valor Restante).")]
        public string Series2Label
        {
            get => series2Label;
            set { series2Label = value; Invalidate(); }
        }

        private string bottomDescription = "descripción inferior";
        [Category("Donut Chart Generic")]
        [Description("Texto que aparece al final abajo de la línea divisoria.")]
        public string BottomDescription
        {
            get => bottomDescription;
            set { bottomDescription = value; Invalidate(); }
        }

        // ==========================================
        // PROPIEDADES DE DATOS Y APARIENCIA
        // ==========================================
        private int valueActive = 0;
        [Category("Donut Chart Data")]
        [Description("Valor de la serie activa (determina el porcentaje).")]
        public int ValueActive
        {
            get => valueActive;
            set { valueActive = Math.Max(0, value); Invalidate(); }
        }

        private int valueRest = 0;
        [Category("Donut Chart Data")]
        [Description("Valor de la serie restante.")]
        public int ValueRest
        {
            get => valueRest;
            set { valueRest = Math.Max(0, value); Invalidate(); }
        }

        private Color colorActive = Color.FromArgb(242, 175, 45);
        [Category("Donut Chart Appearance")]
        [Description("Color de la porción activa de la dona.")]
        public Color ColorActive
        {
            get => colorActive;
            set { colorActive = value; Invalidate(); }
        }

        private Color colorRest = Color.FromArgb(242, 241, 236);
        [Category("Donut Chart Appearance")]
        [Description("Color de la porción restante de la dona.")]
        public Color ColorRest
        {
            get => colorRest;
            set { colorRest = value; Invalidate(); }
        }

        // Datos opcionales de multiples departamentos. Si no se establecen,
        // el componente conserva el dibujo original de dos series.
        private List<KeyValuePair<string, int>> departamentos = null;
        private readonly Color[] coloresDepartamentos = new Color[]
        {
            Color.FromArgb(245, 183, 49), Color.FromArgb(38, 40, 43),
            Color.FromArgb(57, 172, 142), Color.FromArgb(105, 131, 225),
            Color.FromArgb(194, 125, 193), Color.FromArgb(231, 137, 91),
            Color.FromArgb(76, 157, 190), Color.FromArgb(173, 176, 89)
        };

        public void SetDepartamentos(IEnumerable<KeyValuePair<string, int>> datos)
        {
            departamentos = datos == null
                ? new List<KeyValuePair<string, int>>()
                : datos.Where(x => x.Value > 0).ToList();
            Invalidate();
        }

        public void LimpiarDepartamentos()
        {
            departamentos = null;
            Invalidate();
        }

        private void DibujarDepartamentos(Graphics g)
        {
            int total = departamentos.Sum(x => x.Value);
            using (var fuenteTitulo = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (var fuenteNumero = new Font("Segoe UI", 18f, FontStyle.Bold))
            using (var fuenteLeyenda = new Font("Segoe UI", 8f))
            using (var pincelTexto = new SolidBrush(Color.FromArgb(38, 40, 43)))
            using (var pincelSecundario = new SolidBrush(Color.FromArgb(115, 115, 115)))
            {
                g.DrawString(MainTitle, fuenteTitulo, pincelTexto,
                    new RectangleF(15, 13, Math.Max(10, Width - 85), 38));
                using (var alineacion = new StringFormat { Alignment = StringAlignment.Far })
                    g.DrawString(total.ToString(), fuenteLeyenda, pincelSecundario,
                        new RectangleF(Math.Max(0, Width - 65), 18, 50, 20), alineacion);

                float tamano = Math.Max(42, Math.Min(94, Math.Min(Width * .33f, Height - 85)));
                var rect = new RectangleF(19, 63, tamano, tamano);
                float grosor = Math.Max(8, tamano * .14f);
                using (var fondo = new Pen(Color.FromArgb(239, 238, 234), grosor))
                    g.DrawEllipse(fondo, rect);
                if (total > 0)
                {
                    float angulo = -90f;
                    for (int i = 0; i < departamentos.Count; i++)
                    {
                        float barrido = 360f * departamentos[i].Value / total;
                        using (var lapiz = new Pen(coloresDepartamentos[i % coloresDepartamentos.Length], grosor))
                            g.DrawArc(lapiz, rect, angulo, barrido);
                        angulo += barrido;
                    }
                }
                using (var centrado = new StringFormat
                { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(total.ToString(), fuenteNumero, pincelTexto, rect, centrado);
                }
                float inicioX = rect.Right + 19;
                float y = 56;
                for (int i = 0; i < departamentos.Count; i++)
                {
                    if (y + 21 > Height - 8) break;
                    var item = departamentos[i];
                    using (var color = new SolidBrush(coloresDepartamentos[i % coloresDepartamentos.Length]))
                        g.FillEllipse(color, inicioX, y + 5, 8, 8);
                    float anchoNombre = Math.Max(12, Width - inicioX - 54);
                    using (var formato = new StringFormat
                    { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                        g.DrawString(item.Key, fuenteLeyenda, pincelSecundario,
                            new RectangleF(inicioX + 13, y, anchoNombre, 19), formato);
                    using (var derecha = new StringFormat { Alignment = StringAlignment.Far })
                        g.DrawString(item.Value.ToString(), fuenteLeyenda, pincelTexto,
                            new RectangleF(Math.Max(0, Width - 39), y, 24, 19), derecha);
                    y += 23;
                }
                if (departamentos.Count == 0)
                    g.DrawString("Sin colaboradores", fuenteLeyenda, pincelSecundario,
                        new PointF(inicioX, 64));
            }
        }

        // ==========================================
        // CONSTRUCTOR
        // ==========================================
        public DashboardDonutChart()
        {
            // Valores por defecto heredados de RoundedPanel, pero los forzamos aquí por si acaso
            this.BorderRadius = 14;
            this.BorderThickness = 1;
            this.BorderColor = Color.FromArgb(235, 233, 225);
            this.FillColor = Color.FromArgb(254, 253, 250);

            this.Size = new Size(270, 200);
            this.DoubleBuffered = true;
        }

        // ==========================================
        // LÓGICA DE DIBUJO
        // ==========================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // Dibuja el fondo redondeado y el borde primero
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (departamentos != null)
            {
                DibujarDepartamentos(g);
                return;
            }

            int total = ValueActive + ValueRest;
            int percentage = total > 0 ? (int)Math.Round((double)ValueActive * 100 / total) : 0;

            using (Font fontTitle = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font fontTopRight = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (Font fontPercent = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (Font fontSubPercent = new Font("Segoe UI", 7.5F, FontStyle.Regular))
            using (Font fontRegular = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (Font fontBold = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var brushDark = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var brushGray = new SolidBrush(Color.FromArgb(140, 140, 140)))
            {
                // 1. Dibujar Título de la Tarjeta
                g.DrawString(MainTitle, fontTitle, brushDark, new PointF(15, 16));

                // 2. Dibujar el contador total dinámico arriba a la derecha
                using (var sfRight = new StringFormat { Alignment = StringAlignment.Far })
                {
                    g.DrawString(total.ToString(), fontTopRight, brushGray, new RectangleF(Width - 115, 18, 100, 20), sfRight);
                }

                // 3. Geometría de la Dona
                float donutSize = 82;
                float donutX = 20;
                float donutY = 55;
                var donutRect = new RectangleF(donutX, donutY, donutSize, donutSize);
                float strokeWidth = 10;
                var arcRect = RectangleF.Inflate(donutRect, -strokeWidth / 2f, -strokeWidth / 2f);

                if (total == 0)
                {
                    using (var penEmpty = new Pen(ColorRest, strokeWidth))
                        g.DrawEllipse(penEmpty, arcRect);
                }
                else
                {
                    float completedAngle = (float)ValueActive / total * 360f;
                    float incompleteAngle = 360f - completedAngle;

                    using (var penIncomplete = new Pen(ColorRest, strokeWidth))
                    {
                        penIncomplete.StartCap = LineCap.Round;
                        penIncomplete.EndCap = LineCap.Round;
                        g.DrawArc(penIncomplete, arcRect, -90 + completedAngle, incompleteAngle);
                    }

                    if (completedAngle > 0)
                    {
                        using (var penCompleted = new Pen(ColorActive, strokeWidth))
                        {
                            penCompleted.StartCap = LineCap.Round;
                            penCompleted.EndCap = LineCap.Round;
                            g.DrawArc(penCompleted, arcRect, -90, completedAngle);
                        }
                    }
                }

                // 4. Dibujar Textos Centrales de la Dona
                using (var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    var rectPercentText = new RectangleF(donutX, donutY + 16, donutSize, 24);
                    g.DrawString($"{percentage}%", fontPercent, brushDark, rectPercentText, sfCenter);

                    var rectSubPercentText = new RectangleF(donutX, donutY + 38, donutSize, 14);
                    g.DrawString(CenterSubtext, fontSubPercent, brushGray, rectSubPercentText, sfCenter);
                }

                // 5. Dibujar Leyendas y Totales de la Derecha
                float labelStartX = donutX + donutSize + 20;
                float labelY = 66;

                // Fila 1 (Activo)
                using (var brushC = new SolidBrush(ColorActive))
                    g.FillEllipse(brushC, labelStartX, labelY + 4, 8, 8);

                g.DrawString(Series1Label, fontRegular, brushGray, new PointF(labelStartX + 16, labelY));

                using (var sfRight = new StringFormat { Alignment = StringAlignment.Far })
                {
                    // RectangleF dinámico para evitar que números largos se salgan del control
                    RectangleF rectValue = new RectangleF(labelStartX + 30, labelY, Width - (labelStartX + 30) - 15, 20);
                    g.DrawString(ValueActive.ToString(), fontBold, brushDark, rectValue, sfRight);
                }

                // Fila 2 (Restante)
                labelY += 24;
                using (var brushI = new SolidBrush(ColorRest))
                    g.FillEllipse(brushI, labelStartX, labelY + 4, 8, 8);

                g.DrawString(Series2Label, fontRegular, brushGray, new PointF(labelStartX + 16, labelY));

                using (var sfRight = new StringFormat { Alignment = StringAlignment.Far })
                {
                    RectangleF rectValue = new RectangleF(labelStartX + 30, labelY, Width - (labelStartX + 30) - 15, 20);
                    g.DrawString(ValueRest.ToString(), fontBold, brushDark, rectValue, sfRight);
                }

                // 6. Línea Divisoria Fina Inferior
                labelY += 26;
                using (var penSeparator = new Pen(Color.FromArgb(240, 239, 234), 1F))
                    g.DrawLine(penSeparator, labelStartX, labelY, Width - 15, labelY);

                // 7. Texto descriptivo inferior
                labelY += 10;
                g.DrawString(BottomDescription, fontRegular, brushGray, new PointF(labelStartX, labelY));
            }
        }
    }
}
