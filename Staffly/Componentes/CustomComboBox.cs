using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class CustomComboBox : UserControl
    {
        private ContextMenuStrip itemMenu;
        private int borderRadius = 10;
        private Color borderColor = Color.FromArgb(230, 228, 220);
        private string selectedText = "Selecciona";
        private int selectedIndex = -1;

        private Color borderColorFocus = Color.FromArgb(242, 175, 45);
        private Color backColorFocus = Color.FromArgb(254, 252, 243);
        private bool isFocused = false;

        [Category("Custom Dropdown Appearance")]
        [Description("Border color when the control has focus")]
        public Color BorderColorFocus
        {
            get => borderColorFocus;
            set { borderColorFocus = value; Invalidate(); }
        }

        [Category("Custom Dropdown Appearance")]
        [Description("Background color when the control has focus")]
        public Color BackColorFocus
        {
            get => backColorFocus;
            set { backColorFocus = value; Invalidate(); }
        }

        [Category("Custom Dropdown")]
        [Description("List of items available for selection")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<string> Items { get; set; } = new List<string>();

        [Category("Custom Dropdown")]
        [Description("Index of the currently selected item (-1 if none)")]
        public int SelectedIndex
        {
            get => selectedIndex;
            set
            {
                if (value >= 0 && value < Items.Count)
                {
                    selectedIndex = value;
                    selectedText = Items[value];
                }
                else
                {
                    selectedIndex = -1;
                    selectedText = "Selecciona";
                }
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Custom Dropdown")]
        [Description("Currently selected item text")]
        public string SelectedItem
        {
            get => selectedIndex >= 0 ? Items[selectedIndex] : "";
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    SelectedIndex = -1;
                }
                else
                {
                    int index = Items.IndexOf(value);
                    if (index >= 0) SelectedIndex = index;
                }
            }
        }

        public event EventHandler SelectedIndexChanged;

        public CustomComboBox()
        {
            this.Size = new Size(180, 36);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;
            this.Cursor = Cursors.Hand;

            itemMenu = new ContextMenuStrip
            {
                RenderMode = ToolStripRenderMode.Professional,
                ShowImageMargin = false
            };

            // Control de foco interactivo mediante la apertura del menú contextual
            itemMenu.Opened += (s, e) => { isFocused = true; Invalidate(); };
            itemMenu.Closed += (s, e) => { isFocused = false; Invalidate(); };

            this.MouseClick += (s, e) => ShowDropdown();
        }

        private void ShowDropdown()
        {
            itemMenu.Items.Clear();
            if (Items.Count == 0) return;

            foreach (string item in Items)
            {
                var menuItem = new ToolStripMenuItem(item)
                {
                    AutoSize = false,
                    Height = 28,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(40, 40, 40)
                };

                menuItem.Click += (s, e) =>
                {
                    if (s is ToolStripMenuItem clickedItem)
                    {
                        SelectedIndex = Items.IndexOf(clickedItem.Text ?? "");
                    }
                };

                itemMenu.Items.Add(menuItem);
            }

            itemMenu.Show(this, new Point(0, Height));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var area = new RectangleF(1, 1, Width - 2, Height - 2);

            Color currentBg = isFocused ? backColorFocus : Color.White;
            Color currentBorder = isFocused ? borderColorFocus : borderColor;

            using (GraphicsPath path = Dibujo.Redondeado(area, borderRadius))
            {
                using (var brushBg = new SolidBrush(currentBg))
                    g.FillPath(brushBg, path);

                using (var penBorder = new Pen(currentBorder, 1.25F))
                    g.DrawPath(penBorder, path);
            }

            bool hasSelection = selectedIndex >= 0;
            Color textColor = hasSelection ? Color.FromArgb(40, 40, 40) : Color.FromArgb(170, 170, 170);

            using (Font fontText = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (var brushText = new SolidBrush(textColor))
            {
                var textRect = new RectangleF(12, 0, Width - 45, Height);
                var sf = new StringFormat { LineAlignment = StringAlignment.Center };
                g.DrawString(selectedText, fontText, brushText, textRect, sf);
            }

            float arrowWidth = 10;
            float arrowHeight = 6;
            float arrowX = Width - 24;
            float arrowY = (Height - arrowHeight) / 2f + 1;

            using (var penArrow = new Pen(Color.FromArgb(120, 120, 120), 2F))
            {
                penArrow.StartCap = LineCap.Round;
                penArrow.EndCap = LineCap.Round;
                penArrow.LineJoin = LineJoin.Round;

                PointF p1 = new PointF(arrowX, arrowY);
                PointF p2 = new PointF(arrowX + (arrowWidth / 2f), arrowY + arrowHeight);
                PointF p3 = new PointF(arrowX + arrowWidth, arrowY);

                g.DrawLine(penArrow, p1, p2);
                g.DrawLine(penArrow, p2, p3);
            }
        }
    }
}