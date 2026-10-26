using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class SetupStepper : UserControl
    {
        private int currentStep = 1;
        private List<StepInfo> steps = new List<StepInfo>
        {
            new StepInfo { Number = 1, Title = "Configuración de conexión", Description = "Debemos de establecer conexión con el servidor de base de datos, el cual te permitirá guardar toda tu información" },
            new StepInfo { Number = 2, Title = "Registrar empresa", Description = "Para brindarte una mejor experiencia primero debemos de registrar los datos iniciales de tu empresa" },
            new StepInfo { Number = 3, Title = "Registrar empleado", Description = "Para empezar a utilizar DevLine debes de registrar tu primer usuario" }
        };

        private Color colorBackground = Color.FromArgb(68, 114, 136);
        private Color colorCircleCompleted = Color.FromArgb(120, 160, 170);
        private Color colorCircleActive = Color.FromArgb(255, 255, 255);
        private Color colorCirclePending = Color.FromArgb(255, 255, 255);
        private Color colorTextTitle = Color.FromArgb(255, 255, 255);
        private Color colorTextDescription = Color.FromArgb(220, 230, 235);
        private Color colorLine = Color.FromArgb(255, 255, 255);
        private Color colorNumberCompleted = Color.FromArgb(255, 255, 255);
        private Color colorNumberActive = Color.FromArgb(68, 114, 136);
        private Color colorNumberPending = Color.FromArgb(180, 190, 200);

        [Category("Stepper Data")]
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
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Browsable(false)]
        public List<StepInfo> Steps
        {
            get => steps;
            set
            {
                steps = value != null ? new List<StepInfo>(value) : new List<StepInfo>();
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color ColorBackground
        {
            get => colorBackground;
            set { colorBackground = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color ColorCircleCompleted
        {
            get => colorCircleCompleted;
            set { colorCircleCompleted = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color ColorTextTitle
        {
            get => colorTextTitle;
            set { colorTextTitle = value; Invalidate(); }
        }

        public SetupStepper()
        {
            this.Size = new Size(320, 500);
            this.DoubleBuffered = true;
            this.BackColor = colorBackground;
            this.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (steps.Count == 0) return;

            float startY = 40;
            float rowHeight = 140;
            float circleSize = 50;
            float circleX = 40;
            float textStartX = circleX + circleSize + 20;

            // DIBUJAR LÍNEAS CONECTORAS
            for (int i = 0; i < steps.Count - 1; i++)
            {
                float lineX = circleX + (circleSize / 2f);
                float lineY1 = startY + (i * rowHeight) + circleSize;
                float lineY2 = startY + ((i + 1) * rowHeight);

                bool isLineCompleted = (i + 1) < currentStep;
                float lineWidth = isLineCompleted ? 3f : 2f;
                Color lineColor = isLineCompleted ? colorCircleCompleted : Color.FromArgb(150, 170, 180);

                using (var penLine = new Pen(lineColor, lineWidth))
                {
                    g.DrawLine(penLine, lineX, lineY1, lineX, lineY2);
                }
            }

            // DIBUJAR PASOS
            for (int i = 0; i < steps.Count; i++)
            {
                int stepNumber = i + 1;
                float currentY = startY + (i * rowHeight);
                var rectCircle = new RectangleF(circleX, currentY, circleSize, circleSize);
                float circleCenterY = currentY + (circleSize / 2f);

                // Determinar estado
                bool isCompleted = stepNumber < currentStep;
                bool isActive = stepNumber == currentStep;
                bool isPending = stepNumber > currentStep;

                // Dibujar círculo
                Color circleColor;
                Color numberColor;

                if (isCompleted)
                {
                    circleColor = colorCircleCompleted;
                    numberColor = colorNumberCompleted;
                }
                else if (isActive)
                {
                    circleColor = colorCircleActive;
                    numberColor = colorNumberActive;
                }
                else
                {
                    circleColor = colorCirclePending;
                    numberColor = colorNumberPending;
                }

                using (var brushCircle = new SolidBrush(circleColor))
                {
                    g.FillEllipse(brushCircle, rectCircle);
                }

                // Dibujar número o check
                if (isCompleted)
                {
                    // Dibujar check
                    using (var penCheck = new Pen(colorNumberCompleted, 2.5F))
                    {
                        penCheck.LineJoin = LineJoin.Round;
                        penCheck.StartCap = LineCap.Round;
                        penCheck.EndCap = LineCap.Round;

                        float checkX = rectCircle.X + (rectCircle.Width * 0.3f);
                        float checkY = rectCircle.Y + (rectCircle.Height * 0.45f);

                        PointF p1 = new PointF(checkX, rectCircle.Y + (rectCircle.Height * 0.55f));
                        PointF p2 = new PointF(checkX + (rectCircle.Width * 0.2f), rectCircle.Y + (rectCircle.Height * 0.7f));
                        PointF p3 = new PointF(checkX + (rectCircle.Width * 0.5f), rectCircle.Y + (rectCircle.Height * 0.3f));

                        g.DrawLine(penCheck, p1, p2);
                        g.DrawLine(penCheck, p2, p3);
                    }
                }
                else
                {
                    // Dibujar número
                    using (Font fontNum = new Font("Segoe UI", 18F, FontStyle.Bold))
                    using (var brushNum = new SolidBrush(numberColor))
                    {
                        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(stepNumber.ToString(), fontNum, brushNum, rectCircle, sfCenter);
                    }
                }

                // Dibujar título
                Rectangle titleRect = new Rectangle(
                    (int)textStartX,
                    (int)currentY,
                    (int)(Width - textStartX - 20),
                    30
                );

                using (Font fontTitle = new Font("Segoe UI", 14F, FontStyle.Bold))
                using (var brushTitle = new SolidBrush(colorTextTitle))
                {
                    TextRenderer.DrawText(g, steps[i].Title, fontTitle, titleRect, colorTextTitle,
                        TextFormatFlags.WordBreak | TextFormatFlags.Left);
                }

                // Dibujar descripción
                Rectangle descRect = new Rectangle(
                    (int)textStartX,
                    (int)(currentY + 35),
                    (int)(Width - textStartX - 20),
                    90
                );

                using (Font fontDesc = new Font("Segoe UI", 10F, FontStyle.Regular))
                using (var brushDesc = new SolidBrush(colorTextDescription))
                {
                    TextRenderer.DrawText(g, steps[i].Description, fontDesc, descRect, colorTextDescription,
                        TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.TextBoxControl);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.BackColor = colorBackground;
        }
    }

    [Serializable]
    public class StepInfo
    {
        public int Number { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}