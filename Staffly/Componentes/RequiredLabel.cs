using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class RequiredLabel : Label
    {
        private bool showAsterisk = true;
        private Color asteriskColor = Color.FromArgb(215, 59, 62);

        [Category("Custom Label")]
        [DefaultValue(true)]
        [Description("Muestra un asterisco al final del texto para indicar campo obligatorio.")]
        public bool ShowAsterisk
        {
            get => showAsterisk;
            set { showAsterisk = value; Invalidate(); }
        }

        [Category("Custom Label")]
        [Description("Color del asterisco de campo obligatorio.")]
        public Color AsteriskColor
        {
            get => asteriskColor;
            set { asteriskColor = value; Invalidate(); }
        }

        public RequiredLabel()
        {
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.ForeColor = Color.FromArgb(40, 40, 40);
            this.AutoSize = true;

            // Agregamos un pequeño padding derecho para asegurar que el asterisco no se corte visualmente
            this.Padding = new Padding(0, 0, 8, 0);
        }

        // Sobrescribimos para que AutoSize reserve espacio extra para el asterisco
        public override Size GetPreferredSize(Size proposedSize)
        {
            Size size = base.GetPreferredSize(proposedSize);
            if (showAsterisk && !string.IsNullOrEmpty(this.Text))
            {
                size.Width += 12; // Espacio extra garantizado para el asterisco
            }
            return size;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // No llamamos a base.OnPaint para tener control total del dibujo
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            string textToDraw = this.Text ?? "";

            // Rectángulo de dibujo respetando el Padding
            Rectangle textRect = new Rectangle(
                this.Padding.Left,
                this.Padding.Top,
                this.ClientSize.Width - this.Padding.Horizontal,
                this.ClientSize.Height - this.Padding.Vertical
            );

            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;

            // 1. Dibujar el texto base con el color normal
            using (var brushText = new SolidBrush(this.ForeColor))
            {
                TextRenderer.DrawText(g, textToDraw, this.Font, textRect, this.ForeColor, flags);
            }

            // 2. Dibujar el asterisco
            if (showAsterisk && !string.IsNullOrEmpty(textToDraw))
            {
                // Medimos el texto base para saber exactamente dónde termina
                Size textSize = TextRenderer.MeasureText(g, textToDraw, this.Font, textRect.Size, flags);

                using (Font fontAsterisk = new Font(this.Font.FontFamily, this.Font.Size - 1f, FontStyle.Bold))
                using (var brushAsterisk = new SolidBrush(asteriskColor))
                {
                    // ✅ Posición X: después del texto base + 2 píxeles de separación (sin superponerse)
                    float asteriskX = textSize.Width + 2;

                    // ✅ Medimos el asterisco para centrarlo verticalmente con el texto base
                    Size asteriskSize = TextRenderer.MeasureText(g, "*", fontAsterisk, textRect.Size, flags);
                    float asteriskY = (textRect.Height - asteriskSize.Height) / 2f;

                    g.DrawString("*", fontAsterisk, brushAsterisk, new PointF(asteriskX, asteriskY));
                }
            }
        }
    }
}