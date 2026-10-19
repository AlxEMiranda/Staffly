using System;
using System.Drawing;

namespace Staffly.Componentes.Tablas
{
    public enum CellType
    {
        Text,            // Texto plano centrado
        TextWithSubtext, // Nombre en negrita con Avatar inicial y correo abajo
        ProgressBar,     // Barra de nivel/permisos responsiva
        StatusBadge,     // Óvalo redondeado estándar (Activo/Inactivo)
        ActionButtons,   // Bloque centrado con botones circulares de acciones
        ColoredBadge,    // Badge ovalado con color personalizado
        ChangeFlow,      // Celda con flecha intermedia (Valor anterior -> nuevo)
        TextLink         // Texto interactivo simple (ej: "Quitar")
    }

    public class TableCell
    {
        public CellType Type { get; set; } = CellType.Text;
        public string Text { get; set; } = "";
        public string Subtext { get; set; } = "";
        public int ProgressValue { get; set; } = 0;
        public int ProgressMax { get; set; } = 8;
        public Color CustomColor { get; set; } = Color.LightGray;

        // Acción opcional para TextLink o ActionButtons
        public Action OnClick { get; set; }
    }
}