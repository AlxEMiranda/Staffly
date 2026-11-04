using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class DashboardUserList : RoundedPanel
    {
        private Panel scrollContainer;

        // ==========================================
        // PROPIEDADES DE CONTENIDO
        // ==========================================
        private string mainTitle = "Usuarios del sistema";
        [Category("User List Custom")]
        [Description("Título principal de la lista")]
        public string MainTitle
        {
            get => mainTitle;
            set { mainTitle = value; Invalidate(); }
        }

        private string topRightText = "2 en línea";
        [Category("User List Custom")]
        [Description("Texto informativo en la esquina superior derecha")]
        public string TopRightText
        {
            get => topRightText;
            set { topRightText = value; Invalidate(); }
        }

        private string bottomDescription = "1 administrador y 6 operadores";
        [Category("User List Custom")]
        [Description("Descripción o resumen en la parte inferior")]
        public string BottomDescription
        {
            get => bottomDescription;
            set { bottomDescription = value; Invalidate(); }
        }

        // ==========================================
        // CONSTRUCTOR
        // ==========================================
        public DashboardUserList()
        {
            this.BorderRadius = 14;
            this.BorderThickness = 1;
            this.BorderColor = Color.FromArgb(235, 233, 225);
            this.FillColor = Color.FromArgb(254, 253, 250);
            this.Size = new Size(270, 420);

            // Margen protector: 12px lados, 52px arriba (para título), 45px abajo (para footer)
            this.Padding = new Padding(12, 52, 12, 45);

            scrollContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = false // Lo manejaremos dinámicamente
            };

            this.Controls.Add(scrollContainer);
            this.Resize += (s, e) => RecalculateRows();
        }

        // ==========================================
        // MÉTODOS PÚBLICOS
        // ==========================================
        public void ClearUsers()
        {
            if (scrollContainer == null) return;
            scrollContainer.Controls.Clear();
            RecalculateRows();
        }

        public void AddUser(string username, string role, string statusText, bool isOnline, Color avatarColor)
        {
            var row = new DashboardUserRow
            {
                Username = username,
                Role = role,
                StatusText = statusText,
                IsOnline = isOnline,
                AvatarColor = avatarColor,
                Height = 54 // Altura fija para el cálculo
            };

            scrollContainer.Controls.Add(row);
            RecalculateRows();
        }

        private void RecalculateRows()
        {
            if (scrollContainer == null) return;

            float rowHeight = 56; // 54px de alto + 2px de separación
            float totalRequiredHeight = scrollContainer.Controls.Count * rowHeight;

            // Activar scroll solo si es necesario
            if (totalRequiredHeight > scrollContainer.Height)
            {
                scrollContainer.AutoScroll = true;
            }
            else
            {
                scrollContainer.AutoScroll = false;
                scrollContainer.VerticalScroll.Value = 0;
            }

            int scrollbarWidth = scrollContainer.AutoScroll ? SystemInformation.VerticalScrollBarWidth : 0;
            int usableWidth = scrollContainer.Width - scrollbarWidth - 4; // -4 de colchón

            int index = 0;
            // Recorremos hacia atrás porque WinForms agrega los nuevos controles al índice 0.
            // Así, el primer usuario agregado queda arriba (Y=0) y el más reciente abajo.
            for (int i = scrollContainer.Controls.Count - 1; i >= 0; i--)
            {
                if (scrollContainer.Controls[i] is DashboardUserRow row)
                {
                    row.Width = usableWidth;
                    row.Location = new Point(0, (int)(index * rowHeight));
                    row.Invalidate();
                    index++;
                }
            }
        }

        // ==========================================
        // LÓGICA DE DIBUJO (ENCABEZADO Y PIE)
        // ==========================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // Dibuja el fondo redondeado primero
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Font fontTitle = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font fontTopRight = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (Font fontStatus = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (var brushDark = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var brushGray = new SolidBrush(Color.FromArgb(140, 140, 140)))
            {
                // 1. Título principal
                g.DrawString(MainTitle, fontTitle, brushDark, new PointF(15, 16));

                // 2. Texto superior derecho
                using (var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(TopRightText, fontTopRight, brushGray, new RectangleF(Width - 115, 18, 100, 20), sfRight);
                }

                // 3. Línea divisoria y texto inferior (Footer)
                float footerY = Height - 42;
                using (var penSeparator = new Pen(Color.FromArgb(235, 233, 225), 1F))
                {
                    g.DrawLine(penSeparator, 15, footerY, Width - 15, footerY);
                }

                g.DrawString(BottomDescription, fontStatus, brushGray, new PointF(15, footerY + 12));
            }
        }
    }
}