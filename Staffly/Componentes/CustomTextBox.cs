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
        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr hWnd);

        // CAMBIO: Ahora usamos MaskedTextBox para soportar formatos
        private MaskedTextBox textBoxInput;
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
        private string inputMask = ""; // Nueva propiedad para la máscara

        private Color readOnlyBackColor = Color.FromArgb(245, 245, 245);
        private Color readOnlyBorderColor = Color.FromArgb(210, 210, 210);
        private Color readOnlyForeColor = Color.FromArgb(120, 120, 120);

        [Category("Custom Entry Appearance")]
        public Color BorderColorFocus { get => borderColorFocus; set { borderColorFocus = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color BackColorFocus { get => backColorFocus; set { backColorFocus = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color GlowColor { get => glowColor; set { glowColor = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public int GlowSize { get => glowSize; set { glowSize = Math.Max(0, value); AjustarTextBox(); Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ReadOnlyBackColor { get => readOnlyBackColor; set { readOnlyBackColor = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ReadOnlyBorderColor { get => readOnlyBorderColor; set { readOnlyBorderColor = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ReadOnlyForeColor { get => readOnlyForeColor; set { readOnlyForeColor = value; Invalidate(); } }

        [Category("Custom Entry")]
        [Description("Texto de ayuda cuando no hay máscara activa")]
        public string PlaceholderText
        {
            get => placeholderText;
            set { placeholderText = value; if (string.IsNullOrEmpty(inputMask)) { RemovePlaceholder(); ApplyPlaceholder(); } }
        }

        [Category("Custom Entry")]
        [Description("Máscara de formato (ej: '0000-0000'). Dejar vacío para texto libre.")]
        public string InputMask
        {
            get => inputMask;
            set
            {
                inputMask = value;
                if (textBoxInput != null)
                {
                    textBoxInput.Mask = value;
                    // Si hay máscara, usamos el comportamiento nativo de MaskedTextBox
                    if (!string.IsNullOrEmpty(value))
                    {
                        textBoxInput.HidePromptOnLeave = true;
                        textBoxInput.PromptChar = '_';
                        textBoxInput.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
                        isPlaceholderActive = false;
                    }
                    else
                    {
                        ApplyPlaceholder();
                    }
                }
            }
        }

        [Category("Custom Entry")]
        [Description("Número máximo de caracteres permitidos cuando no hay máscara.")]
        [DefaultValue(32767)]
        public int MaxLength
        {
            get => textBoxInput.MaxLength;
            set => textBoxInput.MaxLength = value;
        }

        [Category("Custom Entry")]
        public new string Text
        {
            get => textBoxInput.Text;
            set { textBoxInput.Text = value ?? ""; }
        }

        [Category("Custom Entry")]
        public bool ReadOnly
        {
            get => isReadOnly;
            set
            {
                if (isReadOnly != value)
                {
                    isReadOnly = value;
                    textBoxInput.ReadOnly = value;
                    this.Cursor = value ? Cursors.Default : Cursors.IBeam;
                    textBoxInput.Cursor = value ? Cursors.Default : Cursors.IBeam;
                    if (value) HideCaret(textBoxInput.Handle);
                    Invalidate();
                }
            }
        }
        // Variable privada para almacenar el estado
        private bool useSystemPasswordChar = false;

        [Category("Custom Entry")]
        [Description("Indica si se debe ocultar el texto con caracteres de contraseña")]
        public bool UseSystemPasswordChar
        {
            get => useSystemPasswordChar;
            set
            {
                useSystemPasswordChar = value;

                // Solo aplicar PasswordChar si NO hay placeholder activo
                if (!isPlaceholderActive)
                {
                    if (useSystemPasswordChar)
                    {
                        textBoxInput.PasswordChar = '*';
                    }
                    else
                    {
                        textBoxInput.PasswordChar = '\0';
                    }
                }

                Invalidate();
            }
        }

        public CustomTextBox()
        {
            this.Size = new Size(250, 40);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;
            this.Cursor = Cursors.IBeam;

            textBoxInput = new MaskedTextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 160, 160),
                TextMaskFormat = MaskFormat.ExcludePromptAndLiterals,
                HidePromptOnLeave = true,
                PromptChar = '_'
            };

            textBoxInput.Enter += TextBoxInput_Enter;
            textBoxInput.Leave += TextBoxInput_Leave;
            textBoxInput.TextChanged += TextBoxInput_TextChanged;
            // NO agregues nada más aquí

            this.Controls.Add(textBoxInput);
            AjustarTextBox();
        }

        public void Clear()
        {
            textBoxInput.Clear();
            if (string.IsNullOrEmpty(inputMask)) ApplyPlaceholder();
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
                HideCaret(textBoxInput.Handle);
            }
            else if (string.IsNullOrEmpty(inputMask))
            {
                RemovePlaceholder();

                // Si está en modo contraseña y hay texto, activar el enmascaramiento
                if (useSystemPasswordChar && !string.IsNullOrEmpty(textBoxInput.Text))
                {
                    textBoxInput.PasswordChar = '*';
                }
            }

            Invalidate();
        }

        private void TextBoxInput_Leave(object sender, EventArgs e)
        {
            isFocused = false;

            if (string.IsNullOrEmpty(inputMask))
            {
                ApplyPlaceholder();
                // ApplyPlaceholder() ya maneja el PasswordChar automáticamente
            }

            Invalidate();
        }

        private void TextBoxInput_TextChanged(object sender, EventArgs e)
        {
            if (!isReadOnly && string.IsNullOrEmpty(inputMask))
            {
                isPlaceholderActive = string.IsNullOrWhiteSpace(textBoxInput.Text) || textBoxInput.Text == placeholderText;
            }
        }

        private void RemovePlaceholder()
        {
            if (isPlaceholderActive && !isReadOnly && string.IsNullOrEmpty(inputMask))
            {
                isPlaceholderActive = false;
                textBoxInput.Text = "";
                textBoxInput.ForeColor = Color.FromArgb(40, 40, 40);

                // IMPORTANTE: Cuando se quita el placeholder, activar enmascaramiento si es modo contraseña
                if (useSystemPasswordChar)
                {
                    textBoxInput.PasswordChar = '*';
                }
                else
                {
                    textBoxInput.PasswordChar = '\0';
                }
            }
        }

        private void ApplyPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(textBoxInput.Text) && string.IsNullOrEmpty(inputMask))
            {
                isPlaceholderActive = true;
                textBoxInput.Text = placeholderText;
                textBoxInput.ForeColor = isReadOnly ? readOnlyForeColor : Color.FromArgb(170, 170, 170);

                // IMPORTANTE: Cuando el placeholder está activo, SIEMPRE quitar el enmascaramiento
                textBoxInput.PasswordChar = '\0';
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int m = glowSize;
            var area = new RectangleF(m + 1, m + 1, Width - (m * 2) - 3, Height - (m * 2) - 3);

            Color currentBg = isReadOnly ? readOnlyBackColor : (isFocused ? backColorFocus : backColorNormal);
            Color currentBorder = isReadOnly ? readOnlyBorderColor : (isFocused ? borderColorFocus : borderColor);
            float borderWidth = isReadOnly ? 1.0F : (isFocused ? 1.5F : 1.25F);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(area.X, area.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(area.Right - borderRadius, area.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(area.Right - borderRadius, area.Bottom - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(area.X, area.Bottom - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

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

                using (var brushBg = new SolidBrush(currentBg)) g.FillPath(brushBg, path);
                using (var penBorder = new Pen(currentBorder, borderWidth)) g.DrawPath(penBorder, path);
            }

            textBoxInput.BackColor = currentBg;
            if (isReadOnly) textBoxInput.ForeColor = readOnlyForeColor;
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); AjustarTextBox(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); if (!this.Enabled) HideCaret(textBoxInput.Handle); Invalidate(); }
    }
}