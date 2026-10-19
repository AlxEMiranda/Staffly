using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class FormStepper : UserControl
    {
        private int currentStep = 1;
        private List<string> steps = new List<string>
        {
            "Información de contacto",
            "Formación académica",
            "Experiencia profesional",
            "Habilidades",
            "Competencias",
            "Referencias"
        };

        private Color colorCompleted = Color.FromArgb(34, 114, 114);
        private Color colorActive = Color.FromArgb(242, 175, 45);
        private Color colorActiveBg = Color.FromArgb(254, 247, 227);
        private Color colorPending = Color.FromArgb(220, 218, 210);

        [Category("Stepper Data")]
        [Description("Paso actual en el que se encuentra el formulario (1 a N).")]
        [DefaultValue(1)]
        public int CurrentStep
        {
            get => currentStep;
            set
            {
                currentStep = Math.Max(1, Math.Min(steps.Count, value));
                Invalidate();
            }
        }

        [Category("Stepper Data")]
        [Description("Lista de pasos a mostrar en el stepper.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Browsable(false)]
        public List<string> Steps
        {
            get => steps;
            set
            {
                steps = value != null ? new List<string>(value) : new List<string>();
                if (currentStep > steps.Count)
                {
                    currentStep = Math.Max(1, steps.Count);
                }
                Invalidate();
            }
        }

        [Category("Appearance Custom")]
        [Description("Color del paso completado.")]
        public Color ColorCompleted
        {
            get => colorCompleted;
            set { colorCompleted = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Color del círculo del paso activo.")]
        public Color ColorActive
        {
            get => colorActive;
            set { colorActive = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Color de fondo resaltado para la fila del paso activo.")]
        public Color ColorActiveBg
        {
            get => colorActiveBg;
            set { colorActiveBg = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Color del paso pendiente.")]
        public Color ColorPending
        {
            get => colorPending;
            set { colorPending = value; Invalidate(); }
        }

        public FormStepper()
        {
            // ✅ Tamaño reducido
            this.Size = new Size(280, 450);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;
            this.SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (steps.Count == 0) return;

            // ✅ Dimensiones reducidas
            float startY = 20;
            float rowHeight = 60; // Reducido de 75 a 60
            float circleSize = 30; // Reducido de 36 a 30
            float circleX = 20;

            // 1. DIBUJAR LAS LÍNEAS VERTICALES
            for (int i = 0; i < steps.Count - 1; i++)
            {
                float lineX = circleX + (circleSize / 2f);
                float lineY1 = startY + (i * rowHeight) + circleSize;
                float lineY2 = startY + ((i + 1) * rowHeight);

                bool isLineCompleted = (i + 1) < currentStep;
                using (var penLine = new Pen(isLineCompleted ? colorCompleted : colorPending, 2F))
                {
                    g.DrawLine(penLine, lineX, lineY1, lineX, lineY2);
                }
            }

            // 2. DIBUJAR LOS PASOS
            using (Font fontBold = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (Font fontRegular = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (Font fontSub = new Font("Segoe UI", 7.5F, FontStyle.Regular))
            using (Font fontNum = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (Font fontNumPending = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (var brushDark = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var brushGray = new SolidBrush(Color.FromArgb(140, 140, 140)))
            {
                var textFlags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding;
                var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                for (int i = 0; i < steps.Count; i++)
                {
                    int stepNumber = i + 1;
                    float currentY = startY + (i * rowHeight);
                    var rectCircle = new RectangleF(circleX, currentY, circleSize, circleSize);

                    float circleCenterY = currentY + (circleSize / 2f);

                    // ✅ Rectángulo de texto más pequeño
                    int textHeight = 20;
                    var textRect = new Rectangle(
                        (int)(circleX + circleSize + 12),
                        (int)(circleCenterY - textHeight / 2),
                        (int)(Width - circleX - circleSize - 25),
                        textHeight
                    );

                    // ESTADO A: PASO ACTUAL
                    if (stepNumber == currentStep)
                    {
                        // ✅ Cuadro amarillo más pequeño
                        float bgHeight = 38;
                        var rectBg = new RectangleF(10, circleCenterY - bgHeight / 2, Width - 20, bgHeight);

                        using (GraphicsPath pathBg = Dibujo.Redondeado(rectBg, 8))
                        using (var brushBg = new SolidBrush(colorActiveBg))
                            g.FillPath(brushBg, pathBg);

                        using (var brushCircle = new SolidBrush(colorActive))
                            g.FillEllipse(brushCircle, rectCircle);

                        using (var brushWhite = new SolidBrush(Color.White))
                            g.DrawString(stepNumber.ToString(), fontNum, brushWhite, rectCircle, sfCenter);

                        TextRenderer.DrawText(g, steps[i], fontBold, textRect, Color.FromArgb(40, 40, 40), textFlags);
                    }
                    // ESTADO B: PASO COMPLETADO
                    else if (stepNumber < currentStep)
                    {
                        using (var brushCircle = new SolidBrush(colorCompleted))
                            g.FillEllipse(brushCircle, rectCircle);

                        using (var penCheck = new Pen(Color.White, 2F))
                        {
                            penCheck.LineJoin = LineJoin.Round;
                            penCheck.StartCap = LineCap.Round;
                            penCheck.EndCap = LineCap.Round;

                            PointF p1 = new PointF(rectCircle.X + (rectCircle.Width * 0.32f), rectCircle.Y + (rectCircle.Height * 0.50f));
                            PointF p2 = new PointF(rectCircle.X + (rectCircle.Width * 0.46f), rectCircle.Y + (rectCircle.Height * 0.66f));
                            PointF p3 = new PointF(rectCircle.X + (rectCircle.Width * 0.68f), rectCircle.Y + (rectCircle.Height * 0.36f));

                            g.DrawLine(penCheck, p1, p2);
                            g.DrawLine(penCheck, p2, p3);
                        }

                        TextRenderer.DrawText(g, steps[i], fontBold, textRect, Color.FromArgb(40, 40, 40), textFlags);

                        using (var brushCompleted = new SolidBrush(colorCompleted))
                            g.DrawString("Completo", fontSub, brushCompleted,
                                new PointF(circleX + circleSize + 12, circleCenterY + 11));
                    }
                    // ESTADO C: PASO PENDIENTE
                    else
                    {
                        using (var penCircle = new Pen(colorPending, 1.5F))
                            g.DrawEllipse(penCircle, rectCircle);

                        using (var brushPendingText = new SolidBrush(Color.FromArgb(120, 118, 110)))
                            g.DrawString(stepNumber.ToString(), fontNumPending, brushPendingText, rectCircle, sfCenter);

                        TextRenderer.DrawText(g, steps[i], fontRegular, textRect, Color.FromArgb(140, 140, 140), textFlags);
                    }
                }

                // 3. BARRA DE PROGRESO INFERIOR
                float progressY = Height - 50;

                g.DrawString("Progreso", fontBold, brushDark, new PointF(15, progressY));

                float barX = 15;
                float barY = progressY + 20;
                float barW = Width - 30;
                float barH = 6;

                var rectBarBg = new RectangleF(barX, barY, barW, barH);
                using (GraphicsPath pathBarBg = Dibujo.Redondeado(rectBarBg, barH / 2f))
                using (var brushBarBg = new SolidBrush(Color.FromArgb(242, 241, 236)))
                    g.FillPath(brushBarBg, pathBarBg);

                float pct = (float)currentStep / steps.Count;
                float activeBarW = barW * pct;

                if (activeBarW > 0)
                {
                    var rectBarAct = new RectangleF(barX, barY, activeBarW, barH);
                    using (GraphicsPath pathBarAct = Dibujo.Redondeado(rectBarAct, barH / 2f))
                    using (var brushBarAct = new SolidBrush(colorActive))
                        g.FillPath(brushBarAct, pathBarAct);
                }

                g.DrawString($"Paso {currentStep} de {steps.Count}", fontRegular, brushGray, new PointF(15, barY + 12));
            }
        }
    }
}