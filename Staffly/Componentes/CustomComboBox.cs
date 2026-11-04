using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    [DefaultEvent("SelectedIndexChanged")]
    public class CustomComboBox : UserControl
    {
        // Lista interna: nos da Items, DataSource, DisplayMember y ValueMember gratis
        private readonly ListBox listBox;
        private readonly ToolStripDropDown dropDown;
        private readonly ToolStripControlHost host;

        private int borderRadius = 10;
        private int glowSize = 3;
        private Color borderColor = Color.FromArgb(230, 228, 220);
        private Color backColorNormal = Color.White;
        private Color borderColorFocus = Color.FromArgb(242, 175, 45);
        private Color backColorFocus = Color.White;
        private Color glowColor = Color.FromArgb(242, 175, 45);
        private Color itemHoverColor = Color.FromArgb(253, 228, 165);
        private Color itemSelectedColor = Color.FromArgb(250, 238, 205);
        private Color menuBackColor = Color.FromArgb(255, 251, 240);
        private Color menuBorderColor = Color.FromArgb(242, 175, 45);
        private Color textColor = Color.FromArgb(40, 40, 40);
        private Color placeholderColor = Color.FromArgb(170, 170, 170);
        private string placeholderText = "Seleccione una opción";
        private bool isFocused = false;
        private bool isReadOnly = false;
        private bool isOpen = false;
        private int hoverIndex = -1;
        private int maxDropDownItems = 8;
        private DateTime lastClosed = DateTime.MinValue;

        private Color readOnlyBackColor = Color.FromArgb(245, 245, 245);
        private Color readOnlyBorderColor = Color.FromArgb(210, 210, 210);
        private Color readOnlyForeColor = Color.FromArgb(120, 120, 120);

        // Eventos equivalentes a los del ComboBox normal
        public event EventHandler SelectedIndexChanged;
        public event EventHandler SelectedValueChanged;
        public event EventHandler SelectionChangeCommitted;

        // ───────────── Apariencia ─────────────
        [Category("Custom Entry Appearance")]
        public Color BorderColorFocus { get => borderColorFocus; set { borderColorFocus = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color BackColorFocus { get => backColorFocus; set { backColorFocus = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color GlowColor { get => glowColor; set { glowColor = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public int GlowSize { get => glowSize; set { glowSize = Math.Max(0, value); Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ItemHoverColor { get => itemHoverColor; set { itemHoverColor = value; listBox.Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ItemSelectedColor { get => itemSelectedColor; set { itemSelectedColor = value; listBox.Invalidate(); } }

        [Category("Custom Entry Appearance")]
        [Description("Color de fondo del menú desplegable")]
        public Color MenuBackColor { get => menuBackColor; set { menuBackColor = value; listBox.BackColor = value; listBox.Invalidate(); } }

        [Category("Custom Entry Appearance")]
        [Description("Color del borde del menú desplegable")]
        public Color MenuBorderColor { get => menuBorderColor; set { menuBorderColor = value; dropDown.Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ReadOnlyBackColor { get => readOnlyBackColor; set { readOnlyBackColor = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ReadOnlyBorderColor { get => readOnlyBorderColor; set { readOnlyBorderColor = value; Invalidate(); } }

        [Category("Custom Entry Appearance")]
        public Color ReadOnlyForeColor { get => readOnlyForeColor; set { readOnlyForeColor = value; Invalidate(); } }

        // ───────────── Comportamiento ─────────────
        [Category("Custom Entry")]
        [Description("Texto que se muestra cuando no hay nada seleccionado")]
        public string PlaceholderText { get => placeholderText; set { placeholderText = value; Invalidate(); } }

        [Category("Custom Entry")]
        public int MaxDropDownItems { get => maxDropDownItems; set => maxDropDownItems = Math.Max(1, value); }

        [Category("Custom Entry")]
        public bool ReadOnly
        {
            get => isReadOnly;
            set
            {
                if (isReadOnly == value) return;
                isReadOnly = value;
                if (value) CloseDropDown();
                Cursor = value ? Cursors.Default : Cursors.Hand;
                Invalidate();
            }
        }

        [Category("Custom Entry")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design",
                typeof(System.Drawing.Design.UITypeEditor))]
        public ListBox.ObjectCollection Items => listBox.Items;

        [Category("Custom Entry")]
        [DefaultValue(null)]
        public object DataSource
        {
            get => listBox.DataSource;
            set
            {
                listBox.DataSource = value;
                // Al enlazar, ListBox selecciona el primero; lo quitamos para ver el placeholder
                listBox.SelectedIndex = -1;
                Invalidate();
            }
        }

        [Category("Custom Entry")]
        [DefaultValue("")]
        public string DisplayMember { get => listBox.DisplayMember; set { listBox.DisplayMember = value; Invalidate(); } }

        [Category("Custom Entry")]
        [DefaultValue("")]
        public string ValueMember { get => listBox.ValueMember; set => listBox.ValueMember = value; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => listBox.SelectedIndex;
            set { listBox.SelectedIndex = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedItem
        {
            get => listBox.SelectedItem;
            set { listBox.SelectedItem = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedValue
        {
            get => listBox.SelectedValue;
            set { listBox.SelectedValue = value; Invalidate(); }
        }

        [Category("Custom Entry")]
        public new string Text
        {
            get => listBox.SelectedIndex >= 0 ? listBox.GetItemText(listBox.SelectedItem) : "";
            set
            {
                int i = listBox.FindStringExact(value ?? "");
                listBox.SelectedIndex = i;
                Invalidate();
            }
        }

        // ───────────── Constructor ─────────────
        public CustomComboBox()
        {
            SetStyle(ControlStyles.Selectable | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            TabStop = true;
            Size = new Size(250, 40);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            listBox = new ListBox
            {
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 28,
                IntegralHeight = false,
                Font = Font,
                BackColor = menuBackColor
            };
            listBox.DrawItem += ListBox_DrawItem;
            listBox.MouseMove += ListBox_MouseMove;
            listBox.MouseLeave += (s, e) => { hoverIndex = -1; listBox.Invalidate(); };
            listBox.MouseUp += ListBox_MouseUp;
            listBox.SelectedIndexChanged += (s, e) =>
            {
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
                SelectedValueChanged?.Invoke(this, EventArgs.Empty);
                OnTextChanged(EventArgs.Empty);   // para quien filtre con TextChanged
            };

            host = new ToolStripControlHost(listBox)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false
            };

            dropDown = new ToolStripDropDown
            {
                AutoSize = false,
                Padding = Padding.Empty,
                Margin = Padding.Empty,
                DropShadowEnabled = true,
                BackColor = Color.White
            };
            dropDown.Items.Add(host);
            dropDown.Paint += (s, e) =>
            {
                e.Graphics.Clear(menuBorderColor);
                using (var pen = new Pen(menuBorderColor, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, dropDown.Width - 1, dropDown.Height - 1);
            };
            dropDown.Closed += (s, e) =>
            {
                isOpen = false;
                lastClosed = DateTime.Now;
                Invalidate();
            };
        }

        // ───────────── Desplegable ─────────────
        private void OpenDropDown()
        {
            if (isReadOnly || isOpen || listBox.Items.Count == 0) return;

            int w = Math.Max(10, Width - glowSize * 2 - 2);
            int h = Math.Min(listBox.Items.Count, maxDropDownItems) * listBox.ItemHeight + 2;

            // 1px de margen alrededor para dibujar el borde de color
            host.Margin = new Padding(1);
            listBox.Size = new Size(w - 2, h - 2);
            host.Size = new Size(w - 2, h - 2);
            dropDown.Size = new Size(w, h);

            hoverIndex = listBox.SelectedIndex;
            isOpen = true;
            dropDown.Show(this, new Point(glowSize + 1, Height - glowSize));
            Invalidate();
        }

        private void CloseDropDown()
        {
            if (isOpen) dropDown.Close();
        }

        private void ListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            bool selected = e.Index == listBox.SelectedIndex;
            bool hover = e.Index == hoverIndex;
            Color bg = hover ? itemHoverColor : (selected ? itemSelectedColor : menuBackColor);

            using (var b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, e.Bounds);

            Rectangle textRect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, listBox.GetItemText(listBox.Items[e.Index]), listBox.Font,
                textRect, textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private void ListBox_MouseMove(object sender, MouseEventArgs e)
        {
            int i = listBox.IndexFromPoint(e.Location);
            if (i != hoverIndex) { hoverIndex = i; listBox.Invalidate(); }
        }

        private void ListBox_MouseUp(object sender, MouseEventArgs e)
        {
            int i = listBox.IndexFromPoint(e.Location);
            if (i >= 0)
            {
                listBox.SelectedIndex = i;
                CloseDropDown();
                Focus();
                SelectionChangeCommitted?.Invoke(this, EventArgs.Empty);
            }
        }

        // ───────────── Eventos del control ─────────────
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (isReadOnly) return;

            if (isOpen) CloseDropDown();
            // Evita reabrir justo después de que un clic fuera lo cerró
            else if ((DateTime.Now - lastClosed).TotalMilliseconds > 200) OpenDropDown();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (isReadOnly) return;

            switch (e.KeyCode)
            {
                case Keys.Down:
                    if (listBox.SelectedIndex < listBox.Items.Count - 1)
                    {
                        listBox.SelectedIndex++;
                        SelectionChangeCommitted?.Invoke(this, EventArgs.Empty);
                    }
                    e.Handled = true;
                    break;
                case Keys.Up:
                    if (listBox.SelectedIndex > 0)
                    {
                        listBox.SelectedIndex--;
                        SelectionChangeCommitted?.Invoke(this, EventArgs.Empty);
                    }
                    e.Handled = true;
                    break;
                case Keys.Enter:
                case Keys.Space:
                    if (isOpen) CloseDropDown(); else OpenDropDown();
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    CloseDropDown();
                    break;
            }
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); isFocused = true; Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); isFocused = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); if (!Enabled) CloseDropDown(); Invalidate(); }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (listBox != null) listBox.Font = Font;
            Invalidate();
        }

        // ───────────── Dibujo ─────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Fondo del padre, porque BackColor es transparente
            if (Parent != null)
                using (var b = new SolidBrush(Parent.BackColor)) g.FillRectangle(b, ClientRectangle);

            bool active = isFocused || isOpen;
            int m = glowSize;
            var area = new RectangleF(m + 1, m + 1, Width - (m * 2) - 3, Height - (m * 2) - 3);

            Color currentBg = isReadOnly ? readOnlyBackColor : (active ? backColorFocus : backColorNormal);
            Color currentBorder = isReadOnly ? readOnlyBorderColor : (active ? borderColorFocus : borderColor);
            float borderWidth = isReadOnly ? 1.0F : (active ? 1.5F : 1.25F);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(area.X, area.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(area.Right - borderRadius, area.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(area.Right - borderRadius, area.Bottom - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(area.X, area.Bottom - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                if (active && !isReadOnly)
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

            // Texto (o placeholder)
            bool hasSelection = listBox.SelectedIndex >= 0;
            string text = hasSelection ? Text : placeholderText;
            Color fore = isReadOnly ? readOnlyForeColor : (hasSelection ? textColor : placeholderColor);

            int x = 12 + glowSize;
            int arrowSpace = 28;
            var textRect = new Rectangle(x, 0, Width - x - arrowSpace - glowSize, Height);
            TextRenderer.DrawText(g, text, Font, textRect, fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            // Flecha (chevron)
            float cx = Width - glowSize - 18;
            float cy = Height / 2f;
            Color arrowColor = isReadOnly ? readOnlyForeColor : Color.FromArgb(120, 120, 120);
            using (var pen = new Pen(arrowColor, 1.6F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                float dy = isOpen ? -1.5F : 1.5F;   // se invierte al abrir
                float s = isOpen ? -3.5F : 3.5F;
                g.DrawLines(pen, new[]
                {
                    new PointF(cx - 4, cy - s / 2 + dy),
                    new PointF(cx,     cy + s / 2 + dy),
                    new PointF(cx + 4, cy - s / 2 + dy)
                });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                dropDown?.Dispose();
                listBox?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}