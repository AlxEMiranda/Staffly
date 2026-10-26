using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    [DefaultEvent("CheckedChanged")]
    public class CustomCheckBox : Control
    {
        private bool isChecked = false;
        private bool isHover = false;
        private int boxSize = 20;
        private int borderRadius = 6;
        private int textGap = 8;

        private Color borderColor = Color.FromArgb(230, 228, 220);
        private Color backColorNormal = Color.White;
        private Color borderColorFocus = Color.FromArgb(242, 175, 45);
        private Color backColorFocus = Color.FromArgb(254, 252, 243);
        private Color checkedColor = Color.FromArgb(242, 175, 45);
        private Color checkMarkColor = Color.White;

        public event EventHandler CheckedChanged;

        [Category("Custom Entry")]
        [DefaultValue(false)]
        [Description("Indicates whether the check box is checked")]
        public bool Checked
        {
            get => isChecked;
            set
            {
                if (isChecked == value) return;
                isChecked = value;
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Custom Entry Appearance")]
        [Description("Color of the border when the control has focus or the mouse is over it")]
        public Color BorderColorFocus
        {
            get => borderColorFocus;
            set { borderColorFocus = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Background color of the box when the control has focus")]
        public Color BackColorFocus
        {
            get => backColorFocus;
            set { backColorFocus = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Fill color of the box when it is checked")]
        public Color CheckedColor
        {
            get => checkedColor;
            set { checkedColor = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Color of the check mark")]
        public Color CheckMarkColor
        {
            get => checkMarkColor;
            set { checkMarkColor = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Corner radius of the box")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Size in pixels of the box")]
        public int BoxSize
        {
            get => boxSize;
            set { boxSize = Math.Max(10, Math.Min(30, value)); Invalidate(); }
        }

        public CustomCheckBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);

            this.Size = new Size(200, 26);
            this.BackColor = Color.Transparent;
            this.ForeColor = Color.FromArgb(40, 40, 40);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.Cursor = Cursors.Hand;
            this.TabStop = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool active = isHover || Focused;

            // Colores según el estado actual
            Color currentBg = isChecked ? checkedColor : (Focused ? backColorFocus : backColorNormal);
            Color currentBorder = (isChecked || active) ? borderColorFocus : borderColor;

            if (!Enabled)
            {
                currentBg = Color.FromArgb(240, 240, 240);
                currentBorder = Color.FromArgb(215, 215, 215);
            }

            // Caja centrada verticalmente
            var box = new RectangleF(1, (Height - boxSize) / 2f, boxSize - 2, boxSize - 2);

            using (GraphicsPath path = Dibujo.Redondeado(box, borderRadius))
            {
                using (var brushBg = new SolidBrush(currentBg))
                    g.FillPath(brushBg, path);

                using (var penBorder = new Pen(currentBorder, 1.25F))
                    g.DrawPath(penBorder, path);
            }

            // Palomita
            if (isChecked)
            {
                using (var penCheck = new Pen(checkMarkColor, 2F))
                {
                    penCheck.StartCap = LineCap.Round;
                    penCheck.EndCap = LineCap.Round;
                    penCheck.LineJoin = LineJoin.Round;

                    PointF[] puntos =
                    {
                        new PointF(box.X + box.Width * 0.24F, box.Y + box.Height * 0.52F),
                        new PointF(box.X + box.Width * 0.43F, box.Y + box.Height * 0.72F),
                        new PointF(box.X + box.Width * 0.77F, box.Y + box.Height * 0.30F)
                    };
                    g.DrawLines(penCheck, puntos);
                }
            }

            // Texto a la derecha de la caja
            var textRect = new Rectangle(boxSize + textGap, 0, Width - boxSize - textGap, Height);
            Color textColor = Enabled ? ForeColor : Color.FromArgb(160, 160, 160);

            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Focus();
            Checked = !Checked;
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (e.KeyCode == Keys.Space)
                Checked = !Checked;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHover = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }
    }
}