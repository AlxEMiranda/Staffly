using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Staffly.Componentes; // Necesario para usar la clase Dibujo

namespace Staffly.Componentes.Tablas
{
    public class DynamicTableRow : Control
    {
        public List<TableCell> Cells { get; set; } = new List<TableCell>();
        public float[] ColumnWidthPercentages { get; set; } = new float[] { 1f };

        public event EventHandler<int> CellClicked;

        public DynamicTableRow()
        {
            this.Height = 50;
            this.Cursor = Cursors.Default;
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float currentX = 0;
            float usableWidth = this.Width;

            for (int i = 0; i < Cells.Count && i < ColumnWidthPercentages.Length; i++)
            {
                float colWidth = usableWidth * ColumnWidthPercentages[i];
                RectangleF cellBounds = new RectangleF(currentX, 0, colWidth, this.Height);
                TableCell cell = Cells[i];

                DrawCell(g, cell, cellBounds, i);
                currentX += colWidth;
            }
        }

        private void DrawCell(Graphics g, TableCell cell, RectangleF bounds, int index)
        {
            switch (cell.Type)
            {
                case CellType.Text:
                    TextRenderer.DrawText(g, cell.Text, new Font("Segoe UI", 9F), Rectangle.Round(bounds), Color.FromArgb(60, 60, 60), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    break;

                case CellType.TextWithSubtext:
                    Rectangle avatarRect = new Rectangle((int)bounds.X + 10, (int)bounds.Y + 10, 30, 30);
                    using (Brush brush = new SolidBrush(cell.CustomColor))
                    using (GraphicsPath path = Dibujo.Redondeado(avatarRect, 15))
                        g.FillPath(brush, path);

                    string initial = string.IsNullOrEmpty(cell.Text) ? "?" : cell.Text.Substring(0, 1).ToUpper();
                    TextRenderer.DrawText(g, initial, new Font("Segoe UI", 10F, FontStyle.Bold), avatarRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                    Rectangle textRect = new Rectangle((int)bounds.X + 50, (int)bounds.Y + 8, (int)bounds.Width - 60, 16);
                    TextRenderer.DrawText(g, cell.Text, new Font("Segoe UI Semibold", 9F), textRect, Color.FromArgb(38, 40, 43), TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                    Rectangle subRect = new Rectangle((int)bounds.X + 50, (int)bounds.Y + 26, (int)bounds.Width - 60, 16);
                    TextRenderer.DrawText(g, cell.Subtext, new Font("Segoe UI", 8F), subRect, Color.FromArgb(140, 140, 140), TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                    break;

                case CellType.StatusBadge:
                    bool isActive = cell.Text.Equals("Activo", StringComparison.OrdinalIgnoreCase) || cell.Text.Equals("true", StringComparison.OrdinalIgnoreCase);
                    Color badgeColor = isActive ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);
                    Color badgeBg = isActive ? Color.FromArgb(209, 250, 229) : Color.FromArgb(254, 226, 226);
                    string badgeText = isActive ? "Activo" : "Inactivo";

                    Rectangle badgeRect = new Rectangle((int)bounds.X + (int)((bounds.Width - 80) / 2), (int)bounds.Y + 12, 80, 26);
                    using (Brush bgBrush = new SolidBrush(badgeBg))
                    using (GraphicsPath path = Dibujo.Redondeado(badgeRect, 13))
                        g.FillPath(bgBrush, path);

                    TextRenderer.DrawText(g, badgeText, new Font("Segoe UI", 8.5F, FontStyle.Regular), badgeRect, badgeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    break;

                case CellType.ActionButtons:
                    int btnSize = 28;
                    int spacing = 6;
                    int totalWidth = (btnSize * 3) + (spacing * 2);
                    int startX = (int)bounds.X + (int)((bounds.Width - totalWidth) / 2);

                    DrawActionBtn(g, startX, (int)bounds.Y + 11, btnSize, "👁", Color.FromArgb(59, 130, 246));
                    DrawActionBtn(g, startX + btnSize + spacing, (int)bounds.Y + 11, btnSize, "✏", Color.FromArgb(245, 158, 27));
                    DrawActionBtn(g, startX + (btnSize + spacing) * 2, (int)bounds.Y + 11, btnSize, "🗑", Color.FromArgb(239, 68, 68));

                    this.Tag = new Rectangle[] {
                        new Rectangle(startX, (int)bounds.Y + 11, btnSize, btnSize),
                        new Rectangle(startX + btnSize + spacing, (int)bounds.Y + 11, btnSize, btnSize),
                        new Rectangle(startX + (btnSize + spacing) * 2, (int)bounds.Y + 11, btnSize, btnSize)
                    };
                    break;

                case CellType.ProgressBar:
                    float percentage = cell.ProgressMax > 0 ? (float)cell.ProgressValue / cell.ProgressMax : 0;
                    Rectangle barBg = new Rectangle((int)bounds.X + 10, (int)bounds.Y + 20, (int)bounds.Width - 20, 8);
                    using (Brush bgBrush = new SolidBrush(Color.FromArgb(235, 233, 225)))
                    using (GraphicsPath bgPath = Dibujo.Redondeado(barBg, 4))
                        g.FillPath(bgBrush, bgPath);

                    Rectangle barFill = new Rectangle(barBg.X, barBg.Y, (int)(barBg.Width * percentage), barBg.Height);
                    using (Brush fillBrush = new SolidBrush(cell.CustomColor == Color.LightGray ? Color.FromArgb(245, 158, 27) : cell.CustomColor))
                    using (GraphicsPath fillPath = Dibujo.Redondeado(barFill, 4))
                        g.FillPath(fillBrush, fillPath);

                    TextRenderer.DrawText(g, $"{cell.ProgressValue}/{cell.ProgressMax}", new Font("Segoe UI", 8F), new Rectangle((int)bounds.X, (int)bounds.Y, (int)bounds.Width, 18), Color.FromArgb(100, 100, 100), TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
                    break;

                default:
                    TextRenderer.DrawText(g, cell.Text, new Font("Segoe UI", 9F), Rectangle.Round(bounds), Color.FromArgb(60, 60, 60), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    break;
            }
        }

        private void DrawActionBtn(Graphics g, int x, int y, int size, string icon, Color color)
        {
            Rectangle rect = new Rectangle(x, y, size, size);
            using (Brush brush = new SolidBrush(Color.FromArgb(250, 249, 245)))
            using (GraphicsPath path = Dibujo.Redondeado(rect, size / 2))
                g.FillPath(brush, path);

            TextRenderer.DrawText(g, icon, new Font("Segoe UI", 10F), rect, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (this.Tag is Rectangle[] btnRects)
            {
                for (int i = 0; i < btnRects.Length; i++)
                {
                    if (btnRects[i].Contains(e.Location))
                    {
                        CellClicked?.Invoke(this, i);
                        return;
                    }
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.BackColor = Color.FromArgb(250, 248, 243);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.BackColor = Color.Transparent;
        }
    }
}