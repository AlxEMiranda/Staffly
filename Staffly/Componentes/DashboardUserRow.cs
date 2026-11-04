using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(false)] // No se muestra en el cuadro de herramientas, es interno
    public class DashboardUserRow : Panel
    {
        public string Username { get; set; } = "Usuario";
        public string Role { get; set; } = "Rol";
        public string StatusText { get; set; } = "Activo";
        public bool IsOnline { get; set; } = true;
        public Color AvatarColor { get; set; } = Color.FromArgb(242, 175, 45);

        public DashboardUserRow()
        {
            this.Height = 54;
            this.BackColor = Color.Transparent;
            this.DoubleBuffered = true;
            // Al hacer hover, podrías cambiar el color de fondo si lo deseas en el futuro
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Font fontName = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (Font fontRole = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (Font fontStatus = new Font("Segoe UI", 7.5F, FontStyle.Regular))
            using (var brushDark = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var brushGray = new SolidBrush(Color.FromArgb(140, 140, 140)))
            using (var brushOnline = new SolidBrush(Color.FromArgb(46, 204, 113))) // Verde
            using (var brushOffline = new SolidBrush(Color.FromArgb(180, 180, 180))) // Gris
            {
                // 1. Dibujar Avatar (Círculo con inicial)
                float avatarSize = 36;
                float avatarX = 0;
                float avatarY = (this.Height - avatarSize) / 2f;

                using (var brushAvatar = new SolidBrush(AvatarColor))
                {
                    g.FillEllipse(brushAvatar, avatarX, avatarY, avatarSize, avatarSize);
                }

                // Inicial del usuario
                string initial = string.IsNullOrEmpty(Username) ? "?" : Username.Substring(0, 1).ToUpper();
                using (Font fontInitial = new Font("Segoe UI", 12F, FontStyle.Bold))
                using (var brushWhite = new SolidBrush(Color.White))
                {
                    var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(initial, fontInitial, brushWhite, new RectangleF(avatarX, avatarY, avatarSize, avatarSize), sfCenter);
                }

                // 2. Dibujar Nombre y Rol
                float textX = avatarX + avatarSize + 10;
                float nameY = avatarY + 4;
                float roleY = nameY + 16;

                g.DrawString(Username, fontName, brushDark, new PointF(textX, nameY));
                g.DrawString(Role, fontRole, brushGray, new PointF(textX, roleY));

                // 3. Dibujar Indicador de Estado y Texto
                float statusX = this.Width - 10; // Alineado a la derecha
                float statusY = (this.Height - 14) / 2f;

                // Punto de estado
                float dotSize = 8;
                using (var brushStatus = new SolidBrush(IsOnline ? brushOnline.Color : brushOffline.Color))
                {
                    g.FillEllipse(brushStatus, statusX - dotSize, statusY + 3, dotSize, dotSize);
                }

                // Texto de estado
                using (var sfFar = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(StatusText, fontStatus, IsOnline ? brushOnline : brushGray, new RectangleF(0, statusY, statusX - 15, 14), sfFar);
                }
            }
        }
    }
}