using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    // barra de desplazamiento vertical fina: solo el "pulgar" redondeado sobre fondo transparente
    public class ScrollbarFina : Control
    {
        private int total = 1;
        private int visibles = 1;
        private int valor = 0;
        private bool arrastrando = false;
        private int desfaseArrastre = 0;
        private bool encima = false;

        public event EventHandler ValorCambiado;

        public int MargenSuperior { get; set; } = 8;
        public int MargenInferior { get; set; } = 8;
        public int GrosorPulgar { get; set; } = 6;
        public Color ColorPulgar { get; set; } = Color.FromArgb(205, 202, 192);
        public Color ColorPulgarActivo { get; set; } = Color.FromArgb(150, 147, 138);

        private int Maximo => Math.Max(0, total - visibles);

        // primera fila visible; al cambiarlo desde el mouse se avisa con ValorCambiado
        public int Valor
        {
            get => valor;
            set
            {
                int nuevo = Math.Max(0, Math.Min(Maximo, value));
                if (nuevo == valor) return;

                valor = nuevo;
                Invalidate();
                ValorCambiado?.Invoke(this, EventArgs.Empty);
            }
        }

        public ScrollbarFina()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            Width = 16;
        }

        // actualiza los datos sin disparar ValorCambiado
        public void Configurar(int totalFilas, int filasVisibles, int primeraFila)
        {
            total = Math.Max(1, totalFilas);
            visibles = Math.Max(1, filasVisibles);
            valor = Math.Max(0, Math.Min(Maximo, primeraFila));
            Invalidate();
        }

        private Rectangle AreaPista =>
            new Rectangle(0, MargenSuperior, Width, Math.Max(1, Height - MargenSuperior - MargenInferior));

        private Rectangle RectPulgar()
        {
            Rectangle pista = AreaPista;
            int alto = Math.Max(30, (int)((long)pista.Height * visibles / total));
            alto = Math.Min(alto, pista.Height);

            int recorrido = pista.Height - alto;
            int y = Maximo == 0 ? pista.Y : pista.Y + (int)((long)recorrido * valor / Maximo);
            int x = (Width - GrosorPulgar) / 2;

            return new Rectangle(x, y, GrosorPulgar, alto);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || total <= visibles) return;

            Rectangle pulgar = RectPulgar();
            // zona de agarre más ancha que el pulgar dibujado
            Rectangle zonaAgarre = new Rectangle(0, pulgar.Y, Width, pulgar.Height);

            if (zonaAgarre.Contains(e.Location))
            {
                arrastrando = true;
                desfaseArrastre = e.Y - pulgar.Y;
                Capture = true;
            }
            else
            {
                // clic en la pista: salta una página
                Valor += e.Y < pulgar.Y ? -visibles : visibles;
            }

            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!arrastrando) return;

            Rectangle pista = AreaPista;
            int recorrido = pista.Height - RectPulgar().Height;
            if (recorrido <= 0) return;

            int y = Math.Max(0, Math.Min(recorrido, e.Y - desfaseArrastre - pista.Y));
            Valor = (int)Math.Round((double)y * Maximo / recorrido);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            arrastrando = false;
            Capture = false;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            encima = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            encima = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (total <= visibles) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle p = RectPulgar();

            using (GraphicsPath path = Dibujo.Redondeado(
                new RectangleF(p.X, p.Y, p.Width, p.Height), p.Width / 2))
            using (SolidBrush brush = new SolidBrush(encima || arrastrando ? ColorPulgarActivo : ColorPulgar))
            {
                e.Graphics.FillPath(brush, path);
            }
        }
    }
}