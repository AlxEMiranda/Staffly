using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class LoginHeroElementsPanel : Panel
    {
        private string totalCollaborators = "128";
        private string heroCompanyName = "Staffly";

        [Category("Hero Design Data")]
        [Description("Número total de colaboradores a mostrar en la tarjeta principal.")]
        [DefaultValue("128")]
        public string TotalCollaborators
        {
            get => totalCollaborators;
            set { totalCollaborators = value; Invalidate(); }
        }

        [Category("Hero Design Data")]
        [Description("Nombre de la empresa a mostrar en la pastilla superior.")]
        [DefaultValue("Staffly")]
        public string HeroCompanyName
        {
            get => heroCompanyName;
            set { heroCompanyName = value; Invalidate(); }
        }

        public LoginHeroElementsPanel()
        {
            this.Size = new Size(380, 560);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;

            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // ---- PARTE 1: TEXTOS SUPERIORES ----

            float logoX = 25, logoY = 15;
            var logoRect = new RectangleF(logoX, logoY, 85, 30);
            using (GraphicsPath pathLogo = Dibujo.Redondeado(logoRect, 15))
            using (var brushWhite = new SolidBrush(Color.White))
                g.FillPath(brushWhite, pathLogo);

            using (Font fontLogo = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (var brushLogoText = new SolidBrush(Color.FromArgb(40, 40, 40)))
            {
                var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(heroCompanyName, fontLogo, brushLogoText, logoRect, sfCenter);
            }

            // Título principal
            using (Font fontTitle = new Font("Segoe UI", 24F, FontStyle.Bold))
            using (Font fontSub = new Font("Segoe UI", 10F, FontStyle.Regular))
            using (var brushTextDark = new SolidBrush(Color.FromArgb(40, 35, 25)))
            using (var brushTextGray = new SolidBrush(Color.FromArgb(120, 110, 90)))
            {
                g.DrawString("Hojas de vida", fontTitle, brushTextDark, new PointF(25, 70));
                g.DrawString("claras y al día", fontTitle, brushTextDark, new PointF(25, 105));

                var rectDesc = new RectangleF(25, 175, Width - 50, 45);
                g.DrawString("Administra la información de todos los colaboradores de la institución.", fontSub, brushTextGray, rectDesc);
            }

            // ---- PARTE 2: TARJETAS DECORATIVAS ----

            float startCardsY = 240;

            // 1. TARJETA AMARILLA
            float card1X = 25, card1Y = startCardsY, card1W = 220, card1H = 75;
            var rectCard1 = new RectangleF(card1X, card1Y, card1W, card1H);

            using (GraphicsPath pathCard1 = Dibujo.Redondeado(rectCard1, 14))
            using (var brushOrange = new SolidBrush(Color.FromArgb(242, 175, 45)))
                g.FillPath(brushOrange, pathCard1);

            using (Font fontNum = new Font("Segoe UI", 20F, FontStyle.Bold))
            using (Font fontLabel = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (var brushDark = new SolidBrush(Color.FromArgb(40, 40, 40)))
            {
                g.DrawString(totalCollaborators, fontNum, brushDark, new PointF(card1X + 15, card1Y + 12));

                SizeF numSize = g.MeasureString(totalCollaborators, fontNum);
                float gapOffset = card1X + 15 + numSize.Width - 2;

                g.DrawString("colaboradores", fontLabel, brushDark, new PointF(gapOffset, card1Y + 23));

                // Barra de progreso
                float barY = card1Y + 50;
                var rectBarBg = new RectangleF(card1X + 15, barY, card1W - 30, 6);
                using (GraphicsPath pathBarBg = Dibujo.Redondeado(rectBarBg, 3))
                using (var brushBarBg = new SolidBrush(Color.FromArgb(45, 45, 45)))
                    g.FillPath(brushBarBg, pathBarBg);

                var rectBarEnd = new RectangleF(card1X + card1W - 25, barY, 10, 6);
                using (GraphicsPath pathBarEnd = Dibujo.Redondeado(rectBarEnd, 3))
                using (var brushBarEnd = new SolidBrush(Color.FromArgb(254, 230, 170)))
                    g.FillPath(brushBarEnd, pathBarEnd);
            }

            // 2. TARJETA BLANCA ("Por departamento")
            float card2X = Width - 250, card2Y = startCardsY + 95, card2W = 225, card2H = 105;
            var rectCard2 = new RectangleF(card2X, card2Y, card2W, card2H);

            using (GraphicsPath pathCard2 = Dibujo.Redondeado(rectCard2, 14))
            using (var brushWhite = new SolidBrush(Color.White))
            {
                g.FillPath(brushWhite, pathCard2);
                using (var penBorder = new Pen(Color.FromArgb(242, 240, 232), 1F))
                    g.DrawPath(penBorder, pathCard2);
            }

            using (Font fontCardTitle = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (Font fontRow = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (Font fontRowVal = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var brushDark2 = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var brushGray = new SolidBrush(Color.FromArgb(140, 140, 140)))
            {
                g.DrawString("Por departamento", fontCardTitle, brushDark2, new PointF(card2X + 15, card2Y + 12));

                string[] deptoLabels = { "Tecnología", "Finanzas", "Marketing" };
                int[] deptoValues = { 38, 28, 22 };
                float[] deptoPcts = { 1.0f, 0.70f, 0.50f };
                float rowY = card2Y + 36;

                for (int i = 0; i < 3; i++)
                {
                    g.DrawString(deptoLabels[i], fontRow, brushGray, new PointF(card2X + 15, rowY));

                    float bX = card2X + 75;
                    float maxBW = 90;
                    float bY = rowY + 5;

                    var rBarBg = new RectangleF(bX, bY, maxBW, 4);
                    using var brBg = new SolidBrush(Color.FromArgb(245, 244, 240));
                    g.FillRectangle(brBg, rBarBg);

                    var rBarAct = new RectangleF(bX, bY, maxBW * deptoPcts[i], 4);
                    using var brAct = new SolidBrush(Color.FromArgb(242, 175, 45));
                    g.FillRectangle(brAct, rBarAct);

                    g.DrawString(deptoValues[i].ToString(), fontRowVal, brushDark2, new PointF(card2X + card2W - 25, rowY));
                    rowY += 20;
                }
            }

            // 3. TARJETA INFERIOR BLANCA ("María López")
            float card3X = 25, card3Y = startCardsY + 220, card3W = 245, card3H = 75;
            var rectCard3 = new RectangleF(card3X, card3Y, card3W, card3H);

            using (GraphicsPath pathCard3 = Dibujo.Redondeado(rectCard3, 14))
            using (var brushWhite2 = new SolidBrush(Color.White))
            {
                g.FillPath(brushWhite2, pathCard3);
                using (var penBorder = new Pen(Color.FromArgb(242, 240, 232), 1F))
                    g.DrawPath(penBorder, pathCard3);
            }

            float avX = card3X + 15, avY = card3Y + 16, avSize = 42;
            var rectAv = new RectangleF(avX, avY, avSize, avSize);
            using (var brushAv = new SolidBrush(Color.FromArgb(242, 175, 45)))
                g.FillEllipse(brushAv, rectAv);

            using (Font fontAv = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (var brushAvText = new SolidBrush(Color.FromArgb(60, 40, 0)))
            {
                var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("ML", fontAv, brushAvText, rectAv, sfCenter);
            }

            using (Font fontName = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font fontJob = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (var brushDark3 = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var brushGray2 = new SolidBrush(Color.FromArgb(140, 140, 140)))
            {
                g.DrawString("María López", fontName, brushDark3, new PointF(card3X + 68, card3Y + 18));
                g.DrawString("Desarrolladora", fontJob, brushGray2, new PointF(card3X + 68, card3Y + 38));
            }

            float bBadgeW = 48, bBadgeH = 22;
            float bBadgeX = card3X + card3W - 65;
            float bBadgeY = card3Y + (card3H - bBadgeH) / 2f;
            var rectBadge = new RectangleF(bBadgeX, bBadgeY, bBadgeW, bBadgeH);

            using (GraphicsPath pBadge = Dibujo.Redondeado(rectBadge, bBadgeH / 2f))
            using (var bBadgeBg = new SolidBrush(Color.FromArgb(223, 246, 235)))
                g.FillPath(bBadgeBg, pBadge);

            using (Font fBadge = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var bBadgeFg = new SolidBrush(Color.FromArgb(34, 139, 90)))
            {
                var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Activo", fBadge, bBadgeFg, rectBadge, sfCenter);
            }
        }
    }
}