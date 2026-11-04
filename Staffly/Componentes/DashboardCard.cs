using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class DashboardCard : Panel
    {
        // ... (todas tus propiedades de contenido igual) ...
        private string title = "Título";
        [Category("Card Content")]
        public string Title
        {
            get => title;
            set { title = value; Invalidate(); }
        }

        private string mainValue = "0";
        [Category("Card Content")]
        public string MainValue
        {
            get => mainValue;
            set { mainValue = value; Invalidate(); }
        }

        private string secondaryText = "texto secundario";
        [Category("Card Content")]
        public string SecondaryText
        {
            get => secondaryText;
            set { secondaryText = value; Invalidate(); }
        }

        // ... (propiedades de apariencia) ...
        private int borderRadius = 15;
        [Category("Card Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        private Color borderColor = Color.FromArgb(230, 230, 230);
        [Category("Card Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        private int borderThickness = 0;
        [Category("Card Appearance")]
        public int BorderThickness
        {
            get => borderThickness;
            set { borderThickness = Math.Max(0, value); Invalidate(); }
        }

        // === AGREGA ESTO ===
        private bool showBorder = false;
        [Category("Card Appearance")]
        [Description("Indica si se debe mostrar el borde")]
        [DefaultValue(false)]
        public bool ShowBorder
        {
            get => showBorder;
            set
            {
                showBorder = value;
                if (!value && borderThickness > 0)
                {
                    borderThickness = 0;
                }
                Invalidate();
            }
        }
        // ===================

        private Color fillColor = Color.FromArgb(0, 120, 215);
        [Category("Card Appearance")]
        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; Invalidate(); }
        }

        private Color titleColor = Color.White;
        [Category("Card Appearance")]
        public Color TitleColor
        {
            get => titleColor;
            set { titleColor = value; Invalidate(); }
        }

        private Color mainValueColor = Color.White;
        [Category("Card Appearance")]
        public Color MainValueColor
        {
            get => mainValueColor;
            set { mainValueColor = value; Invalidate(); }
        }

        private Color secondaryTextColor = Color.LightGray;
        [Category("Card Appearance")]
        public Color SecondaryTextColor
        {
            get => secondaryTextColor;
            set { secondaryTextColor = value; Invalidate(); }
        }

        public DashboardCard()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            this.BackColor = Color.Transparent;
            this.Size = new Size(250, 100);
            this.UpdateStyles();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float mitad = BorderThickness / 2f;
            var area = new RectangleF(mitad, mitad, Width - BorderThickness, Height - BorderThickness);

            using (GraphicsPath path = CreateRoundedPath(area, BorderRadius))
            {
                using (var pincel = new SolidBrush(FillColor))
                {
                    g.FillPath(pincel, path);
                }

                // === MODIFICA ESTA CONDICIÓN ===
                if (ShowBorder && BorderThickness > 0 && BorderColor.A > 0)
                {
                    using (var lapiz = new Pen(BorderColor, BorderThickness))
                    {
                        lapiz.LineJoin = LineJoin.Round;
                        g.DrawPath(lapiz, path);
                    }
                }
            }

            // ... (resto del código de texto igual) ...
            using (Font fontTitle = new Font("Segoe UI", 9F, FontStyle.Regular))
            using (SolidBrush brushTitle = new SolidBrush(TitleColor))
            {
                g.DrawString(Title, fontTitle, brushTitle, new PointF(15, 12));
            }

            using (Font fontValue = new Font("Segoe UI", 24F, FontStyle.Bold))
            using (SolidBrush brushValue = new SolidBrush(MainValueColor))
            {
                g.DrawString(MainValue, fontValue, brushValue, new PointF(15, 32));
                SizeF valueSize = g.MeasureString(MainValue, fontValue);

                using (Font fontSecondary = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (SolidBrush brushSecondary = new SolidBrush(SecondaryTextColor))
                {
                    float secondaryX = 15 + valueSize.Width + 5;
                    float secondaryY = 46;
                    g.DrawString(SecondaryText, fontSecondary, brushSecondary, new PointF(secondaryX, secondaryY));
                }
            }
        }

        private GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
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