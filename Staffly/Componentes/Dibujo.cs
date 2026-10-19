using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Staffly.Componentes
{
    public static class Dibujo
    {
        public static GraphicsPath Redondeado(RectangleF rect, float radio)
        {
            float diametro = Math.Min(radio * 2f, Math.Min(rect.Width, rect.Height));
            var path = new GraphicsPath();

            if (diametro <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, diametro, diametro, 180, 90);
            path.AddArc(rect.Right - diametro, rect.Y, diametro, diametro, 270, 90);
            path.AddArc(rect.Right - diametro, rect.Bottom - diametro, diametro, diametro, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diametro, diametro, diametro, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Size AjustarIcono(Image icono, int lado)
        {
            if (icono == null) return Size.Empty;
            if (lado <= 0) return icono.Size;

            float escala = (float)lado / Math.Max(icono.Width, icono.Height);
            return new Size(
                Math.Max(1, (int)Math.Round(icono.Width * escala)),
                Math.Max(1, (int)Math.Round(icono.Height * escala)));
        }

        public static ImageAttributes Tinte(Color color)
        {
            var matriz = new ColorMatrix(new float[][]
            {
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { color.R / 255f, color.G / 255f, color.B / 255f, 0, 1 }
            });

            var atributos = new ImageAttributes();
            atributos.SetColorMatrix(matriz);
            atributos.SetWrapMode(WrapMode.TileFlipXY);
            return atributos;
        }
    }
}