using System;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>Controla la navegación entre formularios del asistente.</summary>
    internal static class NavegacionPrimerUso
    {
        /// <summary>
        /// Muestra la siguiente pantalla y mantiene oculta la anterior.
        /// Al cerrar la siguiente, también cierra la anterior, evitando
        /// formularios ocultos que impidan terminar la aplicación.
        /// </summary>
        internal static void Avanzar(Form actual, Form siguiente)
        {
            if (actual == null || siguiente == null) return;
            // Registrar antes de mostrar para no perder el cierre.
            siguiente.FormClosed += (sender, e) =>
            {
                if (!actual.IsDisposed) actual.Close();
            };
            siguiente.Show();
            actual.Hide();
        }

        /// <summary>
        /// Regresa al formulario anterior, si todavía existe.
        /// Si no existe, crea uno nuevo con la fábrica proporcionada.
        /// </summary>
        internal static void Regresar(Form actual, Func<Form> crearAnterior)
        {
            if (actual == null || crearAnterior == null) return;
            // La navegación de retorno utiliza una nueva instancia para
            // mantener independencia de los formularios ya ocultos.
            Avanzar(actual, crearAnterior());
        }
    }
}
