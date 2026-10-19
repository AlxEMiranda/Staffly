using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Staffly.Componentes; // Necesario para usar RoundedPanel y Dibujo

namespace Staffly.Componentes.Tablas
{
    [ToolboxItem(true)]
    public class UniversalTable : RoundedPanel
    {
        private FlowLayoutPanel container;
        private string[] headers = new string[] { "Columna 1", "Columna 2" };
        private float[] widths = new float[] { 0.5f, 0.5f };

        [Category("Table Pagination")]
        public string PaginationText { get; set; } = "Mostrando 1-7 de 128";

        public event EventHandler<Tuple<int, int>> RowActionClicked;

        public void ConfigureColumns(string[] newHeaders, float[] percentages)
        {
            if (newHeaders.Length != percentages.Length)
                throw new ArgumentException("Encabezados y porcentajes deben coincidir.");

            headers = newHeaders;
            widths = percentages;
            RecalculateRowSizes();
            Invalidate();
        }

        public UniversalTable()
        {
            this.BorderRadius = 14;
            this.BorderThickness = 1;
            this.BorderColor = Color.FromArgb(235, 233, 225);
            this.FillColor = Color.FromArgb(254, 253, 250);
            this.Size = new Size(850, 450);
            this.Padding = new Padding(10, 62, 10, 65);

            container = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            this.Controls.Add(container);

            this.Resize += UniversalTable_Resize;
        }

        private void UniversalTable_Resize(object sender, EventArgs e)
        {
            RecalculateRowSizes();
            Invalidate();
        }

        private void RecalculateRowSizes()
        {
            if (container == null) return;
            int usableWidth = container.Width - 6;

            foreach (Control control in container.Controls)
            {
                if (control is DynamicTableRow row)
                {
                    row.Width = usableWidth;
                    row.ColumnWidthPercentages = widths;
                    row.Invalidate();
                }
            }
        }

        public void ClearRows() => container.Controls.Clear();

        public void AddRow(List<TableCell> cellData)
        {
            if (container == null) return;

            var row = new DynamicTableRow
            {
                Cells = cellData,
                ColumnWidthPercentages = widths,
                Width = container.Width - 6
            };

            int rowIndex = container.Controls.Count;
            row.CellClicked += (sender, actionIndex) =>
            {
                RowActionClicked?.Invoke(this, new Tuple<int, int>(rowIndex, actionIndex));
            };

            container.Controls.Add(row);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (headers == null || widths == null) return;

            float usableWidth = Width - 30;

            using (Font fontHeader = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (SolidBrush brushHeader = new SolidBrush(Color.FromArgb(140, 140, 140)))
            {
                float currentX = 15;
                float headerY = 26;

                for (int i = 0; i < headers.Length; i++)
                {
                    float colWidth = usableWidth * widths[i];
                    RectangleF headerArea = new RectangleF(currentX, headerY, colWidth, 16);

                    StringFormat sfHeader = new StringFormat();
                    if (i == 0)
                    {
                        sfHeader.Alignment = StringAlignment.Near;
                        sfHeader.LineAlignment = StringAlignment.Center;
                        RectangleF leftArea = new RectangleF(headerArea.X + 5, headerArea.Y, headerArea.Width - 5, headerArea.Height);
                        g.DrawString(headers[i], fontHeader, brushHeader, leftArea, sfHeader);
                    }
                    else
                    {
                        sfHeader.Alignment = StringAlignment.Center;
                        sfHeader.LineAlignment = StringAlignment.Center;
                        g.DrawString(headers[i], fontHeader, brushHeader, headerArea, sfHeader);
                    }
                    currentX += colWidth;
                }

                using (Pen penSeparador = new Pen(Color.FromArgb(235, 233, 225), 1F))
                    g.DrawLine(penSeparador, 15, 54, Width - 15, 54);
            }

            float paginationY = Height - 52;
            using (Pen penSeparadorPag = new Pen(Color.FromArgb(235, 233, 225), 1F))
                g.DrawLine(penSeparadorPag, 15, paginationY, Width - 15, paginationY);

            using (Font fontPagination = new Font("Segoe UI", 9F, FontStyle.Regular))
            using (SolidBrush brushText = new SolidBrush(Color.FromArgb(130, 130, 130)))
            {
                g.DrawString(PaginationText, fontPagination, brushText, new PointF(20, paginationY + 16));

                float btnSize = 28;
                float spacing = 8;
                string[] pages = { "‹", "1", "2", "3", "...", "19", "›" };
                float totalPagWidth = (btnSize * pages.Length) + (spacing * (pages.Length - 1));
                float startX = Width - 20 - totalPagWidth;
                float btnY = paginationY + 12;

                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                for (int p = 0; p < pages.Length; p++)
                {
                    RectangleF btnArea = new RectangleF(startX + (p * (btnSize + spacing)), btnY, btnSize, btnSize);
                    bool isCurrent = (pages[p] == "1");

                    using (SolidBrush bBtn = new SolidBrush(isCurrent ? Color.Black : Color.FromArgb(250, 249, 245)))
                        g.FillEllipse(bBtn, btnArea);

                    if (!isCurrent)
                    {
                        using (Pen pBtn = new Pen(Color.FromArgb(230, 228, 220), 1f))
                            g.DrawEllipse(pBtn, btnArea);
                    }

                    using (Font fBtn = new Font("Segoe UI", 9F, isCurrent ? FontStyle.Bold : FontStyle.Regular))
                    using (SolidBrush bTxt = new SolidBrush(isCurrent ? Color.White : Color.FromArgb(60, 60, 60)))
                        g.DrawString(pages[p], fBtn, bTxt, btnArea, sf);
                }
            }
        }
    }
}