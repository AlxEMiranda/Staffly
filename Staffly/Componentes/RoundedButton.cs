using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    public enum IconPlacement
    {
        Left,
        Right
    }

    [DefaultEvent("Click")]
    public class RoundedButton : Button
    {
        private int borderRadius = 10;
        private Color normalBackColor = Color.FromArgb(233, 179, 64);
        private Color hoverBackColor = Color.FromArgb(213, 159, 44);
        private Color pressedBackColor = ColorTranslator.FromHtml("#B88A10");
        private Color normalForeColor = Color.White;
        private Color borderColor = Color.Transparent;
        private int borderSize = 1;
        private Image icon = null;
        private IconPlacement iconPosition = IconPlacement.Left;
        private int iconSize = 18;
        private int iconSpacing = 8;
        private bool tintIcon = false;

        // ==========================================================
        // PROPIEDAD BACKCOLOR (Oculta la del base)
        // ==========================================================
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("Appearance Custom")]
        [Description("Color de fondo del botón en estado normal")]
        public new Color BackColor
        {
            get => normalBackColor;
            set
            {
                normalBackColor = value;
                base.BackColor = value;
                Invalidate();
            }
        }

        // ==========================================================
        // PROPIEDAD NORMALBACKCOLOR (Para compatibilidad con Designer)
        // ==========================================================
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Category("Appearance Custom")]
        [Description("Color de fondo del botón en estado normal")]
        public Color NormalBackColor
        {
            get => normalBackColor;
            set
            {
                normalBackColor = value;
                BackColor = value; // Usamos la propiedad BackColor que ya actualiza todo
            }
        }

        [Category("Appearance Custom")]
        [Description("Radio de las esquinas redondeadas")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Color del borde del botón")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Grosor del borde en píxeles")]
        [DefaultValue(1)]
        public int BorderSize
        {
            get => borderSize;
            set { borderSize = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Color de fondo cuando el mouse está encima")]
        public Color HoverBackColor
        {
            get => hoverBackColor;
            set => hoverBackColor = value;
        }

        [Category("Appearance Custom")]
        [Description("Color de fondo cuando el botón está presionado")]
        public Color PressedBackColor
        {
            get => pressedBackColor;
            set => pressedBackColor = value;
        }

        [Category("Appearance Custom")]
        [Description("Icono que se muestra junto al texto")]
        [DefaultValue(null)]
        public Image Icon
        {
            get => icon;
            set { icon = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Posición del icono: Izquierda o Derecha")]
        [DefaultValue(IconPlacement.Left)]
        public IconPlacement IconPosition
        {
            get => iconPosition;
            set { iconPosition = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Tamaño máximo del icono en píxeles")]
        [DefaultValue(18)]
        public int IconSize
        {
            get => iconSize;
            set { iconSize = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Espacio en píxeles entre el icono y el texto")]
        [DefaultValue(8)]
        public int IconSpacing
        {
            get => iconSpacing;
            set { iconSpacing = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Aplica el color del texto al icono (útil para iconos monocromáticos)")]
        [DefaultValue(false)]
        public bool TintIcon
        {
            get => tintIcon;
            set { tintIcon = value; Invalidate(); }
        }

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            SetStyle(ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            Region = null;
            Size = new Size(150, 40);
            BackColor = normalBackColor;
            ForeColor = normalForeColor;
            Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            base.BackColor = hoverBackColor;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            base.BackColor = normalBackColor;
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            base.BackColor = pressedBackColor;
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            if (ClientRectangle.Contains(mevent.Location))
                base.BackColor = hoverBackColor;
            else
                base.BackColor = normalBackColor;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            ButtonRenderer.DrawParentBackground(g, ClientRectangle, this);

            bool hasBorder = borderSize > 0 && borderColor.A > 0;
            float b = hasBorder ? borderSize : 0;

            var area = new RectangleF(b / 2f, b / 2f, Width - 1 - b, Height - 1 - b);

            using (GraphicsPath path = Dibujo.Redondeado(area, borderRadius))
            {
                using (var brush = new SolidBrush(base.BackColor))
                    g.FillPath(brush, path);

                if (hasBorder)
                {
                    using (var pen = new Pen(borderColor, borderSize))
                    {
                        pen.LineJoin = LineJoin.Round;
                        g.DrawPath(pen, path);
                    }
                }
            }

            DrawContent(g, ClientRectangle);
        }

        private void DrawContent(Graphics g, Rectangle bounds)
        {
            const TextFormatFlags flags = TextFormatFlags.NoPadding |
                                          TextFormatFlags.SingleLine |
                                          TextFormatFlags.VerticalCenter;

            bool hasText = !string.IsNullOrEmpty(Text);
            bool hasIcon = icon != null;

            int textWidth = hasText
                ? TextRenderer.MeasureText(g, Text, Font, new Size(int.MaxValue, int.MaxValue), flags).Width
                : 0;

            Size iconBox = Size.Empty;
            if (hasIcon)
            {
                iconBox = Dibujo.AjustarIcono(icon, iconSize);
            }

            int gap = (hasIcon && hasText) ? iconSpacing : 0;
            int total = iconBox.Width + gap + textWidth;
            int x = bounds.X + Math.Max(0, (bounds.Width - total) / 2);

            int iconX, textX;
            if (iconPosition == IconPlacement.Left)
            {
                iconX = x;
                textX = x + iconBox.Width + gap;
            }
            else
            {
                textX = x;
                iconX = x + textWidth + gap;
            }

            if (hasIcon)
            {
                var dest = new Rectangle(iconX, bounds.Y + (bounds.Height - iconBox.Height) / 2,
                                         iconBox.Width, iconBox.Height);

                if (tintIcon)
                {
                    using (ImageAttributes attrs = Dibujo.Tinte(ForeColor))
                        g.DrawImage(icon, dest, 0, 0, icon.Width, icon.Height, GraphicsUnit.Pixel, attrs);
                }
                else
                {
                    g.DrawImage(icon, dest);
                }
            }

            if (hasText)
            {
                var textRect = new Rectangle(textX, bounds.Y, textWidth + 2, bounds.Height);
                TextRenderer.DrawText(g, Text, Font, textRect, ForeColor, flags | TextFormatFlags.Left);
            }
        }
    }
}