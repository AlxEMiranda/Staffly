using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class CustomSearchBox : UserControl
    {
        private TextBox textBoxInput;
        private int borderRadius = 10;
        private Color borderColor = Color.FromArgb(230, 228, 220);
        private Color backColorNormal = Color.White;

        // Colores de foco reactivos editables
        private Color borderColorFocus = Color.FromArgb(242, 175, 45);
        private Color backColorFocus = Color.FromArgb(254, 252, 243);

        private string placeholderText = "Nombre, correo o cargo";
        private bool isPlaceholderActive = true;
        private bool isFocused = false;

        [Category("Custom SearchBox Appearance")]
        [Description("Border color when the control has focus")]
        public Color BorderColorFocus
        {
            get => borderColorFocus;
            set { borderColorFocus = value; Invalidate(); }
        }

        [Category("Custom SearchBox Appearance")]
        [Description("Background color when the control has focus")]
        public Color BackColorFocus
        {
            get => backColorFocus;
            set { backColorFocus = value; Invalidate(); }
        }

        [Category("Custom SearchBox")]
        [Description("Text shown when the box is empty")]
        public string PlaceholderText
        {
            get => placeholderText;
            set { placeholderText = value; RemovePlaceholder(); ApplyPlaceholder(); }
        }

        [Category("Custom SearchBox")]
        [Description("Text typed by the user")]
        public new string Text
        {
            get => isPlaceholderActive ? "" : textBoxInput.Text;
            set
            {
                textBoxInput.Text = value ?? "";
                if (string.IsNullOrEmpty(value)) ApplyPlaceholder(); else RemovePlaceholder();
                Invalidate();
            }
        }

        public CustomSearchBox()
        {
            this.Size = new Size(350, 36);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;
            this.Padding = new Padding(38, 8, 12, 8);

            textBoxInput = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 160, 160),
                Text = placeholderText
            };

            // Eventos de control de foco interactivo
            textBoxInput.Enter += TextBoxInput_Enter;
            textBoxInput.Leave += TextBoxInput_Leave;

            this.Controls.Add(textBoxInput);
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
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var area = new RectangleF(1, 1, Width - 2, Height - 2);

            // Alternar los pinceles en base al estado de foco
            Color currentBg = isFocused ? backColorFocus : backColorNormal;
            Color currentBorder = isFocused ? borderColorFocus : borderColor;

            using (GraphicsPath path = Dibujo.Redondeado(area, borderRadius))
            {
                using (var brushBg = new SolidBrush(currentBg))
                    g.FillPath(brushBg, path);

                using (var penBorder = new Pen(currentBorder, 1.25F))
                    g.DrawPath(penBorder, path);
            }

            // La lupa mantiene su gris neutral
            using (var penLupa = new Pen(Color.FromArgb(140, 140, 140), 1.75F))
            {
                float centroY = Height / 2f;
                float radioOjo = 4.5f;
                float lupaX = 14;
                float lupaY = centroY - 1f;

                g.DrawEllipse(penLupa, lupaX, lupaY - radioOjo, radioOjo * 2, radioOjo * 2);

                float mangoX1 = lupaX + (radioOjo * 1.70f);
                float mangoY1 = lupaY + (radioOjo * 0.70f);
                float mangoX2 = mangoX1 + 4f;
                float mangoY2 = mangoY1 + 4f;

                g.DrawLine(penLupa, mangoX1, mangoY1, mangoX2, mangoY2);
            }

            textBoxInput.BackColor = currentBg;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (textBoxInput != null)
            {
                textBoxInput.Location = new Point(38, (Height - textBoxInput.Height) / 2);
                textBoxInput.Width = Width - 50;
            }
        }
    }
}