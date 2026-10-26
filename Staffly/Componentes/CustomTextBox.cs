using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class CustomTextBox : UserControl
    {
        // --- P/Invoke para ocultar el cursor de texto (caret) ---
        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr hWnd);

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
        private bool isReadOnly = false;

        // Colores para estado ReadOnly (deshabilitado visualmente)
        private Color readOnlyBackColor = Color.FromArgb(245, 245, 245);
        private Color readOnlyBorderColor = Color.FromArgb(210, 210, 210);
        private Color readOnlyForeColor = Color.FromArgb(120, 120, 120);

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

        [Category("Custom Entry Appearance")]
        [Description("Background color when ReadOnly")]
        public Color ReadOnlyBackColor
        {
            get => readOnlyBackColor;
            set { readOnlyBackColor = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Border color when ReadOnly")]
        public Color ReadOnlyBorderColor
        {
            get => readOnlyBorderColor;
            set { readOnlyBorderColor = value; Invalidate(); }
        }

        [Category("Custom Entry Appearance")]
        [Description("Text color when ReadOnly")]
        public Color ReadOnlyForeColor
        {
            get => readOnlyForeColor;
            set { readOnlyForeColor = value; Invalidate(); }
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

        [Category("Custom Entry")]
        [Description("Indicates whether the text can be changed by the user")]
        public bool ReadOnly
        {
            get => isReadOnly;
            set
            {
                if (isReadOnly != value)
                {
                    isReadOnly = value;
                    textBoxInput.ReadOnly = value;

                    // Cambiar cursor: flecha normal si es ReadOnly, IBeam si es editable
                    this.Cursor = value ? Cursors.Default : Cursors.IBeam;
                    textBoxInput.Cursor = value ? Cursors.Default : Cursors.IBeam;

                    // Si se activa ReadOnly, aplicar placeholder y ocultar caret
                    if (value)
                    {
                        ApplyPlaceholder();
                        HideCaret(textBoxInput.Handle);
                    }
                    else
                    {
                        RemovePlaceholder();
                    }

                    Invalidate();
                }
            }
        }

        public CustomTextBox()
        {
            this.Size = new Size(250, 40);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;
            this.Cursor = Cursors.IBeam;

            textBoxInput = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 160, 160),
                Text = placeholderText
            };

            textBoxInput.Enter += TextBoxInput_Enter;
            textBoxInput.Leave += TextBoxInput_Leave;
            textBoxInput.TextChanged += TextBoxInput_TextChanged;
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

            if (isReadOnly)
            {
                // Ocultar el cursor parpadeante (caret) inmediatamente
                HideCaret(textBoxInput.Handle);
                // Quitar el foco del TextBox para que no muestre el caret
                // pero mantener isFocused = true para el render
            }
            else
            {
                RemovePlaceholder();
            }

            Invalidate();
        }

        private void TextBoxInput_Leave(object sender, EventArgs e)
        {
            isFocused = false;
            ApplyPlaceholder();
            Invalidate();
        }

        private void TextBoxInput_TextChanged(object sender, EventArgs e)
        {
            if (!isReadOnly)
            {
                if (string.IsNullOrWhiteSpace(textBoxInput.Text) && !isFocused)
                {
                    isPlaceholderActive = true;
                }
                else if (textBoxInput.Text == placeholderText)
                {
                    isPlaceholderActive = true;
                }
                else
                {
                    isPlaceholderActive = false;
                }
            }
        }

        private void RemovePlaceholder()
        {
            if (isPlaceholderActive && !isReadOnly)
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
                textBoxInput.ForeColor = isReadOnly ? readOnlyForeColor : Color.FromArgb(170, 170, 170);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int m = glowSize;
            var area = new RectangleF(m + 1, m + 1, Width - (m * 2) - 3, Height - (m * 2) - 3);

            // Determinar colores según estado
            Color currentBg;
            Color currentBorder;
            float borderWidth;

            if (isReadOnly)
            {
                // Estado ReadOnly: colores grises/apagados
                currentBg = readOnlyBackColor;
                currentBorder = readOnlyBorderColor;
                borderWidth = 1.0F;
            }
            else if (isFocused)
            {
                currentBg = backColorFocus;
                currentBorder = borderColorFocus;
                borderWidth = 1.5F;
            }
            else
            {
                currentBg = backColorNormal;
                currentBorder = borderColor;
                borderWidth = 1.25F;
            }

            using (GraphicsPath path = Dibujo.Redondeado(area, borderRadius))
            {
                // Solo mostrar glow si está enfocado Y NO es ReadOnly
                if (isFocused && !isReadOnly)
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

            // Actualizar color de texto según estado
            if (isReadOnly)
            {
                textBoxInput.ForeColor = isPlaceholderActive ? readOnlyForeColor : readOnlyForeColor;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AjustarTextBox();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!this.Enabled)
            {
                HideCaret(textBoxInput.Handle);
            }
            Invalidate();
        }
    }
}