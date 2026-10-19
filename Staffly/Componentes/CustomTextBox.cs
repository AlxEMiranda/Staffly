using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class CustomTextBox : UserControl
    {
        private TextBox textBoxInput;
        private int borderRadius = 10;
        private int glowSize = 3;
        private Color borderColor = Color.FromArgb(230, 228, 220);
        private Color backColorNormal = Color.White;
        private Color borderColorFocus = Color.FromArgb(242, 175, 45);
        private Color backColorFocus = Color.White;
        private Color glowColor = Color.FromArgb(242, 175, 45);
        private string placeholderText = "Por ejemplo trabajo en equipo";
        private bool isPlaceholderActive = true;
        private bool isFocused = false;

        [Category("Custom Entry Appearance")]
        [Description("Border color when the control has focus")]
        public Color BorderColorFocus
        {
            get => borderColorFocus;
            set { borderColorFocus = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Background color when the control has focus")]
        public Color BackColorFocus
        {
            get => backColorFocus;
            set { backColorFocus = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Color of the soft glow around the border when focused")]
        public Color GlowColor
        {
            get => glowColor;
            set { glowColor = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Thickness in pixels of the focus glow")]
        public int GlowSize
        {
            get => glowSize;
            set { glowSize = Math.Max(0, value); AjustarTextBox(); Invalidate(); }
        }

        [Category("Custom Entry")]
        [Description("Text shown when the box is empty")]
        public string PlaceholderText
        {
            get => placeholderText;
            set { placeholderText = value; RemovePlaceholder(); ApplyPlaceholder(); }
        }

        [Category("Custom Entry")]
        [Description("Text typed by the user")]
        public new string Text
        {
            get => isPlaceholderActive ? "" : textBoxInput.Text;
            set { textBoxInput.Text = value ?? ""; if (string.IsNullOrEmpty(value)) ApplyPlaceholder(); else RemovePlaceholder(); }
        }

        public CustomTextBox()
        {
            this.Size = new Size(250, 40);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;

            textBoxInput = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 160, 160),
                Text = placeholderText
            };

            textBoxInput.Enter += TextBoxInput_Enter;
            textBoxInput.Leave += TextBoxInput_Leave;
            this.Controls.Add(textBoxInput);
            AjustarTextBox();
        }

        private void AjustarTextBox()
        {
            if (textBoxInput == null) return;

            int x = 12 + glowSize;
            textBoxInput.Width = Math.Max(0, Width - (x * 2));
            textBoxInput.Location = new Point(x, (Height - textBoxInput.Height) / 2);
        }

        private void TextBoxInput_Enter(object sender, EventArgs e)
        {
            isFocused = true;
            RemovePlaceholder();
            Invalidate();
        }

        private void TextBoxInput_Leave(object sender, EventArgs e)
        {
            isFocused = false;
            ApplyPlaceholder();
            Invalidate();
        }

        private void RemovePlaceholder()
        {
            if (isPlaceholderActive)
            {
                isPlaceholderActive = false;
                textBoxInput.Text = "";
                textBoxInput.ForeColor = Color.FromArgb(40, 40, 40);
            }
        }

        private void ApplyPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(textBoxInput.Text))
            {
                isPlaceholderActive = true;
                textBoxInput.Text = placeholderText;
                textBoxInput.ForeColor = Color.FromArgb(170, 170, 170);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int m = glowSize;
            var area = new RectangleF(m + 1, m + 1, Width - (m * 2) - 3, Height - (m * 2) - 3);

            Color currentBg = isFocused ? backColorFocus : backColorNormal;
            Color currentBorder = isFocused ? borderColorFocus : borderColor;
            float borderWidth = isFocused ? 1.5F : 1.25F;

            using (GraphicsPath path = Dibujo.Redondeado(area, borderRadius))
            {
                if (isFocused)
                {
                    for (int i = glowSize; i >= 1; i--)
                    {
                        using (var penGlow = new Pen(Color.FromArgb(35, glowColor), i * 2))
                        {
                            penGlow.LineJoin = LineJoin.Round;
                            g.DrawPath(penGlow, path);
                        }
                    }
                }

                using (var brushBg = new SolidBrush(currentBg))
                    g.FillPath(brushBg, path);

                using (var penBorder = new Pen(currentBorder, borderWidth))
                    g.DrawPath(penBorder, path);
            }

            textBoxInput.BackColor = currentBg;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AjustarTextBox();
        }
    }
}