using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class LoginHeroPanel : Panel
    {
        private Color heroBackgroundColor = Color.FromArgb(255, 248, 222);
        private Color decorativeCircleColor = Color.FromArgb(254, 237, 187);

        [Category("Appearance Custom")]
        [Description("Color de fondo crema suave general del panel.")]
        public Color HeroBackgroundColor
        {
            get => heroBackgroundColor;
            set
            {
                heroBackgroundColor = value;
                base.BackColor = value; // Sincroniza con el BackColor base de WinForms
                Invalidate();
            }
        }

        [Category("Appearance Custom")]
        [Description("Color de los círculos decorativos de fondo.")]
        public Color DecorativeCircleColor
        {
            get => decorativeCircleColor;
            set { decorativeCircleColor = value; Invalidate(); }
        }

        public LoginHeroPanel()
        {
            this.Size = new Size(400, 600);
            this.DoubleBuffered = true;
            this.BackColor = heroBackgroundColor;

            // Estilos clave para un renderizado suave, sin parpadeos y con redibujado al cambiar tamaño
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // DIBUJAR LAS FORMAS CIRCULARES DECORATIVAS DE FONDO
            using (var brushCircleBg = new SolidBrush(decorativeCircleColor))
            {
                // Círculo decorativo superior derecho 
                // (Ajustado ligeramente para que se vea mejor en diferentes tamaños)
                g.FillEllipse(brushCircleBg, Width - 120, -80, 240, 240);

                // Círculo decorativo inferior izquierdo
                g.FillEllipse(brushCircleBg, -80, Height - 120, 240, 240);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // Fuerza al panel a recalcular y reposicionar las formas en las esquinas al estirar la ventana
            Invalidate();
        }
    }
}