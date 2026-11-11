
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
        // ==========================================
        // VARIABLES
        // ==========================================

        private readonly Panel scrollContainer;

        private const int RowHeight = 54;
        private const int RowSpacing = 4;

        private const int HeaderHeight = 58;
        private const int FooterHeight = 48;

        private bool actualizando = false;

        // ==========================================
        // PROPIEDADES
        // ==========================================

        private string mainTitle = "Usuarios del sistema";

        [Category("User List Custom")]
        [Description("Título principal de la lista")]
        public string MainTitle
        {
            get => mainTitle;
            set
            {
                mainTitle = value ?? "";
                Invalidate();
            }
        }

        private string topRightText = "0 usuarios";

        [Category("User List Custom")]
        [Description("Texto informativo superior")]
        public string TopRightText
        {
            get => topRightText;
            set
            {
                topRightText = value ?? "";
                Invalidate();
            }
        }

        private string bottomDescription =
            "Sin usuarios registrados";

        [Category("User List Custom")]
        [Description("Resumen inferior de usuarios")]
        public string BottomDescription
        {
            get => bottomDescription;
            set
            {
                bottomDescription = value ?? "";
                Invalidate();
            }
        }

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public DashboardUserList()
        {
            BorderRadius = 14;
            BorderThickness = 1;

            BorderColor =
                Color.FromArgb(235, 233, 225);

            FillColor =
                Color.FromArgb(254, 253, 250);

            Size = new Size(270, 420);

            MinimumSize = new Size(190, 150);

            Padding = new Padding(
                12,
                HeaderHeight,
                12,
                FooterHeight);

            scrollContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                TabStop = false
            };

            Controls.Add(scrollContainer);

            scrollContainer.Resize += (s, e) =>
            {
                RecalculateRows();
            };

            Resize += (s, e) =>
            {
                Invalidate();
            };
        }

        // ==========================================
        // INICIAR ACTUALIZACIÓN
        // ==========================================

        public void BeginUpdate()
        {
            if (actualizando)
                return;

            actualizando = true;

            scrollContainer.SuspendLayout();
        }

        // ==========================================
        // FINALIZAR ACTUALIZACIÓN
        // ==========================================

        public void EndUpdate()
        {
            if (!actualizando)
                return;

            actualizando = false;

            RecalculateRows();

            scrollContainer.ResumeLayout(true);

            Invalidate();
        }

        // ==========================================
        // LIMPIAR USUARIOS
        // ==========================================

        public void ClearUsers()
        {
            if (scrollContainer.IsDisposed)
                return;

            scrollContainer.SuspendLayout();

            try
            {
                while (scrollContainer.Controls.Count > 0)
                {
                    Control control =
                        scrollContainer.Controls[0];

                    scrollContainer.Controls.RemoveAt(0);

                    control.Dispose();
                }

                scrollContainer.AutoScrollMinSize =
                    Size.Empty;

                scrollContainer.AutoScrollPosition =
                    Point.Empty;
            }
            finally
            {
                scrollContainer.ResumeLayout(false);
            }

            if (!actualizando)
                RecalculateRows();
        }

        // ==========================================
        // AGREGAR USUARIO
        // ==========================================

        public void AddUser(
            string username,
            string role,
            string statusText,
            bool isOnline,
            Color avatarColor)
        {
            if (scrollContainer.IsDisposed)
                return;

            DashboardUserRow row =
                new DashboardUserRow
                {
                    Username =
                        string.IsNullOrWhiteSpace(username)
                            ? "Sin usuario"
                            : username,

                    Role =
                        string.IsNullOrWhiteSpace(role)
                            ? "Sin rol"
                            : role,

                    StatusText =
                        string.IsNullOrWhiteSpace(statusText)
                            ? "Sin estado"
                            : statusText,

                    IsOnline = isOnline,

                    AvatarColor = avatarColor,

                    Height = RowHeight,

                    Margin = Padding.Empty
                };

            scrollContainer.Controls.Add(row);

            if (!actualizando)
                RecalculateRows();
        }

        // ==========================================
        // ORGANIZAR FILAS
        // ==========================================

        private void RecalculateRows()
        {
            if (actualizando ||
                scrollContainer.IsDisposed ||
                scrollContainer.Width <= 0)
            {
                return;
            }

            scrollContainer.SuspendLayout();

            try
            {
                int cantidad =
                    scrollContainer.Controls.Count;

                int altoTotal = cantidad > 0
                    ? cantidad * (RowHeight + RowSpacing)
                      - RowSpacing
                    : 0;

                int anchoDisponible =
                    scrollContainer.ClientSize.Width;

                bool necesitaScroll =
                    altoTotal > scrollContainer.ClientSize.Height;

                if (necesitaScroll)
                {
                    anchoDisponible -=
                        SystemInformation.VerticalScrollBarWidth;
                }

                anchoDisponible =
                    Math.Max(20, anchoDisponible - 4);

                // Restablecer la posición antes de
                // distribuir nuevamente las filas.
                scrollContainer.AutoScrollPosition =
                    Point.Empty;

                for (int i = 0; i < cantidad; i++)
                {
                    // WinForms coloca el último control
                    // agregado en el índice cero.
                    int indiceControl =
                        cantidad - 1 - i;

                    if (scrollContainer.Controls[indiceControl]
                        is DashboardUserRow row)
                    {
                        row.SetBounds(
                            0,
                            i * (RowHeight + RowSpacing),
                            anchoDisponible,
                            RowHeight);
                    }
                }

                scrollContainer.AutoScrollMinSize =
                    new Size(0, altoTotal);
            }
            finally
            {
                scrollContainer.ResumeLayout(false);
            }
        }

        // ==========================================
        // DIBUJAR COMPONENTE
        // ==========================================

        protected override void OnPaint(
            PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            g.TextRenderingHint =
                System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Font fontTitle =
                new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font fontInfo =
                new Font("Segoe UI", 8.5F))
            using (Font fontFooter =
                new Font("Segoe UI", 8.5F))
            using (SolidBrush brushDark =
                new SolidBrush(
                    Color.FromArgb(40, 40, 40)))
            using (SolidBrush brushGray =
                new SolidBrush(
                    Color.FromArgb(125, 125, 125)))
            using (Pen penSeparator =
                new Pen(
                    Color.FromArgb(235, 233, 225)))
            {
                // ==================================
                // ENCABEZADO
                // ==================================

                RectangleF titleRect =
                    new RectangleF(
                        15,
                        14,
                        Math.Max(0, Width - 30),
                        22);

                g.DrawString(
                    MainTitle,
                    fontTitle,
                    brushDark,
                    titleRect);

                // Información secundaria en una
                // segunda línea para evitar
                // superposición con el título.

                RectangleF infoRect =
                    new RectangleF(
                        15,
                        36,
                        Math.Max(0, Width - 30),
                        17);

                using (StringFormat format =
                    new StringFormat())
                {
                    format.Alignment =
                        StringAlignment.Near;

                    format.LineAlignment =
                        StringAlignment.Center;

                    format.Trimming =
                        StringTrimming.EllipsisCharacter;

                    g.DrawString(
                        TopRightText,
                        fontInfo,
                        brushGray,
                        infoRect,
                        format);
                }

                // ==================================
                // PIE DEL COMPONENTE
                // ==================================

                float footerY =
                    Height - FooterHeight + 6;

                g.DrawLine(
                    penSeparator,
                    15,
                    footerY,
                    Width - 15,
                    footerY);

                RectangleF footerRect =
                    new RectangleF(
                        15,
                        footerY + 10,
                        Math.Max(0, Width - 30),
                        25);

                using (StringFormat format =
                    new StringFormat())
                {
                    format.Trimming =
                        StringTrimming.EllipsisCharacter;

                    format.FormatFlags =
                        StringFormatFlags.NoWrap;

                    g.DrawString(
                        BottomDescription,
                        fontFooter,
                        brushGray,
                        footerRect,
                        format);
                }
            }
        }
    }
}
