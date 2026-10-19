using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    public class RoundedPanel : Panel
    {
        private int borderRadius = 14;
        private int borderThickness = 1;
        private Color borderColor = Color.FromArgb(232, 228, 214);
        private Color fillColor = Color.White;

        [Category("Appearance Custom")]
        [Description("Radio de las esquinas (un valor mayor da esquinas más redondas).")]
        [DefaultValue(14)]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Grosor del borde en píxeles. Con 0 la tarjeta no tiene borde.")]
        [DefaultValue(1)]
        public int BorderThickness
        {
            get => borderThickness;
            set { borderThickness = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Color del borde.")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Color de relleno de la tarjeta.")]
        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; Invalidate(); }
        }

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            Size = new Size(200, 120);
        }

        protected virtual Color ResolveFillColor() => fillColor;
        protected virtual Color ResolveBorderColor() => borderColor;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float mitad = borderThickness / 2f;
            var area = new RectangleF(mitad, mitad, Width - borderThickness, Height - borderThickness);

            using (GraphicsPath path = Dibujo.Redondeado(area, borderRadius))
            {
                using (var pincel = new SolidBrush(ResolveFillColor()))
                    g.FillPath(pincel, path);

                Color colorBorde = ResolveBorderColor();
                if (borderThickness > 0 && colorBorde.A > 0)
                {
                    using (var lapiz = new Pen(colorBorde, borderThickness))
                        g.DrawPath(lapiz, path);
                }
            }
        }
    }
}