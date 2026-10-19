#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    [ToolboxItem(true)]
    public class CustomFilterCard : Panel
    {
        // Elemento genérico del filtro (editable desde el diseñador)
        public class FilterItem : INotifyPropertyChanged
        {
            private string _nombre = string.Empty;
            private int _cantidad;

            [Description("Text shown in the row.")]
            [DefaultValue("")]
            public string Nombre
            {
                get => _nombre;
                set
                {
                    _nombre = value ?? string.Empty;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Nombre)));
                }
            }

            [Description("Number shown at the right of the row.")]
            [DefaultValue(0)]
            public int Cantidad
            {
                get => _cantidad;
                set
                {
                    _cantidad = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cantidad)));
                }
            }

            // Dato libre en código (por ejemplo el Id de la base de datos)
            [Browsable(false)]
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public object? Tag { get; set; }

            public event PropertyChangedEventHandler? PropertyChanged;

            public override string ToString() => $"{Nombre} ({Cantidad})";
        }

        // Panel interno con doble buffer (evita parpadeo al hacer scroll)
        private class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        // Campos privados
        private Panel _scrollContainer = null!;
        private Rectangle _rectActionText;
        private int _selectedIndex = -1;
        private Color _fillColor = Color.FromArgb(249, 248, 244);
        private readonly BindingList<FilterItem> _items = new BindingList<FilterItem>();

        private const int AltoFila = 28;

        // Contenido
        [Category("Card Content")]
        [Description("Title shown at the top of the card.")]
        public string CardTitle { get; set; } = "Filtrar";

        [Category("Card Content")]
        [Description("Text of the clear button in the header.")]
        public string ActionText { get; set; } = "Limpiar";

        [Category("Card Content")]
        [Description("Index of the selected item (-1 for none).")]
        [DefaultValue(-1)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                _selectedIndex = value;
                _scrollContainer?.Invalidate();
            }
        }

        // Elemento seleccionado (null si no hay ninguno)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FilterItem? SelectedItem =>
            (_selectedIndex >= 0 && _selectedIndex < _items.Count) ? _items[_selectedIndex] : null;

        // Colección editable desde el diseñador
        [Category("Card Content")]
        [Description("Items shown in the list.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public BindingList<FilterItem> Items => _items;

        // Apariencia
        [Category("Card Appearance")]
        [Description("Corner radius of the card.")]
        public int BorderRadius { get; set; } = 14;

        [Category("Card Appearance")]
        [Description("Color of the card border.")]
        public Color BorderColor { get; set; } = Color.FromArgb(235, 233, 225);

        [Category("Card Appearance")]
        [Description("Thickness of the card border.")]
        public int BorderThickness { get; set; } = 1;

        [Category("Card Appearance")]
        [Description("Background color of the card.")]
        public Color FillColor
        {
            get => _fillColor;
            set
            {
                _fillColor = value;
                if (_scrollContainer != null) _scrollContainer.BackColor = value;
                Invalidate();
            }
        }

        [Category("Card Appearance")]
        [Description("Color of the main texts.")]
        public Color TextColor { get; set; } = Color.FromArgb(30, 30, 30);

        [Category("Card Appearance")]
        [Description("Color of the clear button text.")]
        public Color ActionTextColor { get; set; } = Color.FromArgb(24, 107, 95);

        [Category("Card Appearance")]
        [Description("Background color of the selected row.")]
        public Color SelectionColor { get; set; } = Color.FromArgb(254, 243, 226);

        // Eventos
        public event EventHandler<int>? ItemSelected;
        public event EventHandler? FilterCleared;

        public CustomFilterCard()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            this.BackColor = Color.Transparent;
            this.Size = new Size(320, 245);

            InicializarContenedorScroll();

            // Repintar cuando cambia la lista o un elemento
            _items.ListChanged += (s, e) => AjustarAlturaLienzo();
        }

        private void InicializarContenedorScroll()
        {
            // Panel que maneja el scroll nativo
            _scrollContainer = new DoubleBufferedPanel();
            _scrollContainer.Location = new Point(4, 52);
            _scrollContainer.Width = this.Width - 8;
            _scrollContainer.Height = this.Height - 56;
            _scrollContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _scrollContainer.AutoScroll = true;

            // Fondo sólido para que no queden rastros al hacer scroll
            _scrollContainer.BackColor = FillColor;

            _scrollContainer.Paint += DibujarFilas;
            _scrollContainer.MouseClick += CapturarClicFilas;

            // Repintar al mover el scroll
            _scrollContainer.Scroll += (s, e) => _scrollContainer.Invalidate();
            _scrollContainer.MouseWheel += (s, e) => _scrollContainer.Invalidate();

            this.Controls.Add(_scrollContainer);
        }

        private void AjustarAlturaLienzo()
        {
            if (_scrollContainer == null) return;

            // Alto total de las filas para que aparezca el scroll
            int altoTotal = (_items.Count * AltoFila) + 8;
            _scrollContainer.AutoScrollMinSize = new Size(0, altoTotal);
            _scrollContainer.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float mitad = BorderThickness / 2f;
            var area = new RectangleF(mitad, mitad, Width - BorderThickness, Height - BorderThickness);

            // Fondo de la tarjeta
            using (GraphicsPath path = Dibujo.Redondeado(area, BorderRadius))
            {
                using (var pincelFondo = new SolidBrush(FillColor))
                    g.FillPath(pincelFondo, path);

                if (BorderThickness > 0 && BorderColor.A > 0)
                {
                    using (var lapizBorde = new Pen(BorderColor, BorderThickness))
                        g.DrawPath(lapizBorde, path);
                }
            }

            // Cabecera fija (título y botón Limpiar)
            using (var fontTitle = new Font("Segoe UI", 11.5F, FontStyle.Bold))
            using (var fontAction = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, CardTitle, fontTitle, new Point(18, 14), TextColor, TextFormatFlags.NoPadding);

                Size sizeAction = TextRenderer.MeasureText(ActionText, fontAction);
                int actionX = Width - 18 - sizeAction.Width;
                _rectActionText = new Rectangle(actionX, 16, sizeAction.Width, sizeAction.Height);
                TextRenderer.DrawText(g, ActionText, fontAction, _rectActionText.Location, ActionTextColor, TextFormatFlags.NoPadding);
            }
        }

        private void DibujarFilas(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Desplazamiento actual del scroll
            int scrollOffset = _scrollContainer.AutoScrollPosition.Y;

            using (var fontNormal = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (var fontBold = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                int margenLateral = 12;

                for (int i = 0; i < _items.Count; i++)
                {
                    int filaY = (i * AltoFila) + scrollOffset + 4;
                    bool estaSeleccionado = (i == _selectedIndex);

                    // Fondo de la fila seleccionada
                    if (estaSeleccionado)
                    {
                        var rectSeleccion = new RectangleF(margenLateral, filaY - 3, _scrollContainer.ClientSize.Width - (margenLateral * 2), AltoFila - 2);
                        using (GraphicsPath pathSeleccion = Dibujo.Redondeado(rectSeleccion, 8))
                        using (var pincelSeleccion = new SolidBrush(SelectionColor))
                        {
                            g.FillPath(pincelSeleccion, pathSeleccion);
                        }
                    }

                    Font fontFila = estaSeleccionado ? fontBold : fontNormal;

                    // Texto de la fila
                    TextRenderer.DrawText(g, _items[i].Nombre, fontFila, new Point(14, filaY), TextColor, TextFormatFlags.NoPadding);

                    // Cantidad alineada a la derecha
                    string cantidadStr = _items[i].Cantidad.ToString();
                    Size sizeCantidad = TextRenderer.MeasureText(cantidadStr, fontFila);
                    TextRenderer.DrawText(g, cantidadStr, fontFila, new Point(_scrollContainer.ClientSize.Width - 14 - sizeCantidad.Width, filaY), TextColor, TextFormatFlags.NoPadding);
                }
            }
        }

        private void CapturarClicFilas(object? sender, MouseEventArgs e)
        {
            int scrollOffset = _scrollContainer.AutoScrollPosition.Y;

            for (int i = 0; i < _items.Count; i++)
            {
                int filaY = (i * AltoFila) + scrollOffset + 4;
                var rectFila = new Rectangle(12, filaY - 3, _scrollContainer.ClientSize.Width - 24, AltoFila - 2);

                if (rectFila.Contains(e.Location))
                {
                    _selectedIndex = i;
                    _scrollContainer.Invalidate();
                    ItemSelected?.Invoke(this, i);
                    break;
                }
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            // Clic en "Limpiar"
            if (_rectActionText.Contains(e.Location))
            {
                SelectedIndex = -1;
                FilterCleared?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (_scrollContainer != null)
            {
                _scrollContainer.Width = this.Width - 8;
                _scrollContainer.Height = this.Height - 56;
            }
        }
    }
}