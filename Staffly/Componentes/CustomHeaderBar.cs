using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    public enum HeaderShape
    {
        Pill,
        Rounded,
        Square
    }

    [Flags]
    public enum HeaderBorderSides
    {
        None = 0,
        Left = 1,
        Top = 2,
        Right = 4,
        Bottom = 8,
        All = 15
    }

    public class HeaderMenuItemEventArgs : EventArgs
    {
        public int Index { get; }
        public string Text { get; }

        public HeaderMenuItemEventArgs(int index, string text)
        {
            Index = index;
            Text = text;
        }
    }

    [DefaultEvent("SettingsClick")]
    public class CustomHeaderBar : UserControl
    {
        private const string GearGlyph = "\uE713";
        private const string BellGlyph = "\uE7ED";
        private const string MoreGlyph = "\uE712";

        private enum Part { None, Settings, Bell, User, NavItem, Overflow }

        private const int PillHeight = 40;
        private const int BrandHeight = 36;
        private const int Gap = 10;
        private const int NavGap = 16;
        private const int NavHeight = 40;
        private const int NavInset = 4;
        private const int NavItemGap = 2;
        private const int OverflowWidth = 36;

        private string brandText = "Staffly";
        private string userName = "admin";
        private string userRole = "Administrador";
        private string userInitials = string.Empty;
        private string settingsText = "Configuración";
        private string[] items = { "Inicio", "Colaboradores", "Usuarios", "Historial" };
        private string[] userMenuItems = new string[0];
        private int selectedIndex = 0;
        private bool settingsSelected = false;

        private bool responsive = true;
        private bool showSettingsButton = true;
        private bool showBellBadge = true;
        private bool showBellButton = true;
        private int sidePadding = 24;

        private HeaderShape navShape = HeaderShape.Pill;
        private int navCornerRadius = 12;
        private HeaderShape elementShape = HeaderShape.Pill;
        private int elementCornerRadius = 12;
        private int navButtonPadding = 18;
        private bool showNavBar = true;

        private Color pillFillColor = Color.White;
        private Color pillBorderColor = Color.FromArgb(233, 228, 214);
        private Color hoverColor = Color.FromArgb(245, 241, 230);
        private Color textColor = Color.FromArgb(38, 40, 43);
        private Color subTextColor = Color.FromArgb(107, 111, 118);
        private Color avatarColor = Color.FromArgb(38, 40, 43);
        private Color avatarTextColor = Color.FromArgb(251, 201, 74);
        private Color badgeColor = Color.FromArgb(245, 158, 27);

        private HeaderBorderSides borderSides = HeaderBorderSides.None;
        private int borderThickness = 1;
        private Color borderColor = Color.FromArgb(233, 228, 214);

        private Color navBarFillColor = Color.White;
        private Color navBarBorderColor = Color.FromArgb(233, 228, 214);
        private Color navButtonColor = Color.Transparent;
        private Color navTextColor = Color.FromArgb(38, 40, 43);
        private Color navHoverColor = Color.FromArgb(245, 241, 230);
        private Color selectedFillColor = Color.FromArgb(38, 40, 43);
        private Color selectedTextColor = Color.White;

        private Rectangle brandRect;
        private Rectangle settingsRect;
        private Rectangle bellRect;
        private Rectangle userRect;
        private Rectangle navRect;
        private Rectangle overflowRect;
        private Rectangle[] navItemRects = new Rectangle[0];
        private int visibleCount;
        private bool settingsIconOnly;
        private bool userCompact;
        private int rightLeft;

        private Part hover = Part.None;
        private int hoverNav = -1;
        private ContextMenuStrip menu;

        private readonly Font fontBrand = new Font("Segoe UI Semibold", 14f, FontStyle.Regular, GraphicsUnit.Pixel);
        private Font fontNav = new Font("Segoe UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel);
        private Font fontNavBold = new Font("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font fontButton = new Font("Segoe UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontIcon = new Font("Segoe MDL2 Assets", 14f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontBell = new Font("Segoe MDL2 Assets", 15f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontName = new Font("Segoe UI Semibold", 13f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontRole = new Font("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontInitials = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Pixel);

        [Category("Behavior Custom")]
        [Description("Se produce al hacer clic en el botón Configuración.")]
        public event EventHandler SettingsClick;

        [Category("Behavior Custom")]
        [Description("Se produce al hacer clic en la campana de notificaciones.")]
        public event EventHandler BellClick;

        [Category("Behavior Custom")]
        [Description("Se produce al hacer clic en el chip del usuario.")]
        public event EventHandler UserClick;

        [Category("Behavior Custom")]
        [Description("Se produce al elegir una opción del menú desplegable del usuario.")]
        public event EventHandler<HeaderMenuItemEventArgs> UserMenuItemClick;

        [Category("Behavior Custom")]
        [Description("Se produce cuando el usuario cambia de botón en el menú central.")]
        public event EventHandler SelectedIndexChanged;

        [Category("Appearance Custom")]
        [Description("Texto de la pastilla de la izquierda (nombre de la aplicación).")]
        [DefaultValue("Staffly")]
        public string BrandText
        {
            get => brandText;
            set { brandText = value ?? string.Empty; Relayout(); }
        }

        [Category("Appearance Custom")]
        [Description("Nombre del usuario que inició sesión.")]
        [DefaultValue("admin")]
        public string UserName
        {
            get => userName;
            set { userName = value ?? string.Empty; Relayout(); }
        }

        [Category("Appearance Custom")]
        [Description("Rol del usuario.")]
        [DefaultValue("Administrador")]
        public string UserRole
        {
            get => userRole;
            set { userRole = value ?? string.Empty; Relayout(); }
        }

        [Category("Appearance Custom")]
        [Description("Iniciales del avatar.")]
        [DefaultValue("")]
        public string UserInitials
        {
            get => userInitials;
            set { userInitials = value ?? string.Empty; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Texto del botón de configuración.")]
        [DefaultValue("Configuración")]
        public string SettingsText
        {
            get => settingsText;
            set { settingsText = value ?? string.Empty; Relayout(); }
        }

        [Category("Behavior Custom")]
        [Description("Textos de los botones del menú central.")]
        [Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        public string[] Items
        {
            get => items;
            set
            {
                items = value ?? new string[0];
                if (selectedIndex >= items.Length) selectedIndex = items.Length > 0 ? items.Length - 1 : -1;
                Relayout();
            }
        }

        [Category("Behavior Custom")]
        [Description("Indica si Configuración es la sección activa.")]
        [DefaultValue(false)]
        public bool SettingsSelected
        {
            get => settingsSelected;
            set
            {
                if (settingsSelected == value) return;
                settingsSelected = value;
                Invalidate();
            }
        }

        [Category("Behavior Custom")]
        [Description("Índice del botón seleccionado del menú.")]
        [DefaultValue(0)]
        public int SelectedIndex
        {
            get => selectedIndex;
            set
            {
                if (value < -1 || value >= items.Length || value == selectedIndex) return;
                selectedIndex = value;
                if (value >= 0) settingsSelected = false;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Behavior Custom")]
        [Description("Opciones del menú desplegable del usuario.")]
        [Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        public string[] UserMenuItems
        {
            get => userMenuItems;
            set { userMenuItems = value ?? new string[0]; }
        }

        private bool ShouldSerializeUserMenuItems() => userMenuItems.Length > 0;
        private void ResetUserMenuItems() => userMenuItems = new string[0];

        public void SelectItem(string text)
        {
            int index = Array.IndexOf(items, text);
            if (index >= 0) SelectedIndex = index;
        }

        public void AddItem(string text)
        {
            var list = new List<string>(items);
            list.Add(text ?? string.Empty);
            Items = list.ToArray();
        }

        public void RemoveItem(string text)
        {
            var list = new List<string>(items);
            int index = list.IndexOf(text);
            if (index < 0) return;

            list.RemoveAt(index);
            if (index < selectedIndex) selectedIndex--;
            Items = list.ToArray();
        }

        public void SetItemText(int index, string text)
        {
            if (index < 0 || index >= items.Length) return;
            var copy = (string[])items.Clone();
            copy[index] = text ?? string.Empty;
            Items = copy;
        }

        [Category("Behavior Custom")]
        [Description("Reacomoda la barra cuando el ancho no alcanza.")]
        [DefaultValue(true)]
        public bool Responsive
        {
            get => responsive;
            set { responsive = value; Relayout(); }
        }

        [Category("Behavior Custom")]
        [Description("Muestra u oculta el botón de configuración.")]
        [DefaultValue(true)]
        public bool ShowSettingsButton
        {
            get => showSettingsButton;
            set { showSettingsButton = value; Relayout(); }
        }

        [Category("Behavior Custom")]
        [Description("Muestra el puntito de notificaciones pendientes.")]
        [DefaultValue(true)]
        public bool ShowBellBadge
        {
            get => showBellBadge;
            set { showBellBadge = value; Invalidate(); }
        }

        [Category("Behavior Custom")]
        [Description("Muestra u oculta completamente la campana de notificaciones.")]
        [DefaultValue(true)]
        public bool ShowBellButton
        {
            get => showBellButton;
            set { showBellButton = value; Relayout(); }
        }

        [Category("Appearance Custom")]
        [Description("Margen entre los bordes de la barra y los elementos.")]
        [DefaultValue(24)]
        public int SidePadding
        {
            get => sidePadding;
            set { sidePadding = Math.Max(0, value); Relayout(); }
        }

        [Category("Appearance Custom")]
        [Description("Forma de los botones del menú central.")]
        [DefaultValue(HeaderShape.Pill)]
        public HeaderShape NavShape
        {
            get => navShape;
            set { navShape = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Radio de las esquinas de los botones del menú.")]
        [DefaultValue(12)]
        public int NavCornerRadius
        {
            get => navCornerRadius;
            set { navCornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Forma del logo, configuración, campana y usuario.")]
        [DefaultValue(HeaderShape.Pill)]
        public HeaderShape ElementShape
        {
            get => elementShape;
            set { elementShape = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Radio de las esquinas de esos elementos.")]
        [DefaultValue(12)]
        public int ElementCornerRadius
        {
            get => elementCornerRadius;
            set { elementCornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Espacio a cada lado del texto de los botones del menú.")]
        [DefaultValue(18)]
        public int NavButtonPadding
        {
            get => navButtonPadding;
            set { navButtonPadding = Math.Max(0, value); Relayout(); }
        }

        [Category("Appearance Custom")]
        [Description("Dibuja la barra que envuelve los botones del menú.")]
        [DefaultValue(true)]
        public bool ShowNavBar
        {
            get => showNavBar;
            set { showNavBar = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Fuente de los botones del menú.")]
        public Font NavFont
        {
            get => fontNav;
            set
            {
                if (value == null) return;
                Font regular = new Font(value, value.Style);
                Font bold = new Font(value, value.Style | FontStyle.Bold);

                if (fontNav != null) fontNav.Dispose();
                if (fontNavBold != null) fontNavBold.Dispose();

                fontNav = regular;
                fontNavBold = bold;
                Relayout();
            }
        }

        private bool ShouldSerializeNavFont()
        {
            return !(fontNav.Name == "Segoe UI" && fontNav.Unit == GraphicsUnit.Pixel &&
                     Math.Abs(fontNav.Size - 13f) < 0.01f && fontNav.Style == FontStyle.Regular);
        }

        private void ResetNavFont()
        {
            NavFont = new Font("Segoe UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        [Category("Appearance Custom")]
        public Color NavBarFillColor
        {
            get => navBarFillColor;
            set { navBarFillColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color NavBarBorderColor
        {
            get => navBarBorderColor;
            set { navBarBorderColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color NavButtonColor
        {
            get => navButtonColor;
            set { navButtonColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color NavTextColor
        {
            get => navTextColor;
            set { navTextColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color NavHoverColor
        {
            get => navHoverColor;
            set { navHoverColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color SelectedFillColor
        {
            get => selectedFillColor;
            set { selectedFillColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color SelectedTextColor
        {
            get => selectedTextColor;
            set { selectedTextColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color PillFillColor
        {
            get => pillFillColor;
            set { pillFillColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color PillBorderColor
        {
            get => pillBorderColor;
            set { pillBorderColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color HoverColor
        {
            get => hoverColor;
            set { hoverColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color TextColor
        {
            get => textColor;
            set { textColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color SubTextColor
        {
            get => subTextColor;
            set { subTextColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color AvatarColor
        {
            get => avatarColor;
            set { avatarColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color AvatarTextColor
        {
            get => avatarTextColor;
            set { avatarTextColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color BadgeColor
        {
            get => badgeColor;
            set { badgeColor = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [DefaultValue(HeaderBorderSides.None)]
        public HeaderBorderSides BorderSides
        {
            get => borderSides;
            set { borderSides = value; Invalidate(); }
        }

        [Category("Appearance Custom")]
        [DefaultValue(1)]
        public int BorderThickness
        {
            get => borderThickness;
            set { borderThickness = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance Custom")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        private bool ShouldSerializeBorderColor() => borderColor != Color.FromArgb(233, 228, 214);
        private void ResetBorderColor()
        {
            borderColor = Color.FromArgb(233, 228, 214);
            Invalidate();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get => base.Text;
            set => base.Text = value;
        }

        public CustomHeaderBar()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            BackColor = Color.FromArgb(255, 253, 246);
            Dock = DockStyle.Top;
            Height = 64;

            CalculateLayout();
        }

        private void Relayout()
        {
            CalculateLayout();
            Invalidate();
        }

        private void CalculateLayout()
        {
            int h = Height;

            Size brand = Measure(brandText, fontBrand);
            brandRect = new Rectangle(sidePadding, (h - BrandHeight) / 2, brand.Width + 36, BrandHeight);

            int count = items.Length;
            var widths = new int[count];
            for (int i = 0; i < count; i++)
                widths[i] = Measure(items[i], fontNavBold).Width + navButtonPadding * 2;

            settingsIconOnly = false;
            userCompact = false;
            PlaceRightGroup();

            int fullNav = NavWidthFor(widths, count, false);

            if (responsive && showSettingsButton && fullNav > NavSpace())
            {
                settingsIconOnly = true;
                PlaceRightGroup();
            }

            if (responsive && fullNav > NavSpace())
            {
                userCompact = true;
                PlaceRightGroup();
            }

            int visible = count;
            bool overflow = false;

            if (responsive && fullNav > NavSpace())
            {
                overflow = true;
                int space = NavSpace();
                while (visible > 0 && NavWidthFor(widths, visible, true) > space) visible--;
            }

            visibleCount = visible;

            int navWidth = NavWidthFor(widths, visible, overflow);
            int x = (Width - navWidth) / 2;
            int limit = rightLeft - NavGap - navWidth;
            if (x > limit) x = limit;
            x = Math.Max(x, brandRect.Right + NavGap);

            navRect = new Rectangle(x, (h - NavHeight) / 2, navWidth, NavHeight);

            navItemRects = new Rectangle[visible];
            int itemX = navRect.X + NavInset;
            for (int i = 0; i < visible; i++)
            {
                navItemRects[i] = new Rectangle(itemX, navRect.Y + NavInset, widths[i], NavHeight - NavInset * 2);
                itemX += widths[i] + NavItemGap;
            }

            overflowRect = overflow
                ? new Rectangle(itemX, navRect.Y + NavInset, OverflowWidth, NavHeight - NavInset * 2)
                : Rectangle.Empty;
        }

        private void PlaceRightGroup()
        {
            int pillTop = (Height - PillHeight) / 2;
            int right = Width - sidePadding;

            int chipWidth = userCompact
                ? PillHeight
                : 6 + 28 + 10 + Math.Max(Measure(userName, fontName).Width, Measure(userRole, fontRole).Width) + 18;
            userRect = new Rectangle(right - chipWidth, pillTop, chipWidth, PillHeight);
            right = userRect.Left - Gap;

            if (showBellButton)
            {
                bellRect = new Rectangle(right - PillHeight, pillTop, PillHeight, PillHeight);
                right = bellRect.Left - Gap;
            }
            else bellRect = Rectangle.Empty;

            if (showSettingsButton)
            {
                int width = settingsIconOnly
                    ? PillHeight
                    : 16 + 16 + 8 + Measure(settingsText, fontButton).Width + 18;
                settingsRect = new Rectangle(right - width, pillTop, width, PillHeight);
                right = settingsRect.Left - Gap;
            }
            else
            {
                settingsRect = Rectangle.Empty;
            }

            rightLeft = right + Gap;
        }

        private int NavSpace()
        {
            return rightLeft - NavGap - (brandRect.Right + NavGap);
        }

        private int NavWidthFor(int[] widths, int visible, bool overflow)
        {
            if (visible == 0 && !overflow) return 0;

            int total = NavInset * 2;
            for (int i = 0; i < visible; i++)
                total += widths[i] + (i > 0 ? NavItemGap : 0);

            if (overflow)
                total += (visible > 0 ? NavItemGap : 0) + OverflowWidth;

            return total;
        }

        private string GetInitials()
        {
            if (!string.IsNullOrWhiteSpace(userInitials)) return userInitials.Trim().ToUpper();

            string[] words = (userName ?? string.Empty).Split(new[] { ' ', '.', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return string.Empty;

            if (words.Length == 1) return words[0].Substring(0, Math.Min(2, words[0].Length)).ToUpper();
            return (words[0][0].ToString() + words[1][0]).ToUpper();
        }

        private Part HitTest(Point point, out int navIndex)
        {
            navIndex = -1;

            if (showSettingsButton && settingsRect.Contains(point)) return Part.Settings;
            if (showBellButton && bellRect.Contains(point)) return Part.Bell;
            if (userRect.Contains(point)) return Part.User;
            if (!overflowRect.IsEmpty && overflowRect.Contains(point)) return Part.Overflow;

            for (int i = 0; i < navItemRects.Length; i++)
            {
                if (navItemRects[i].Contains(point))
                {
                    navIndex = i;
                    return Part.NavItem;
                }
            }

            return Part.None;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int navIndex;
            Part part = HitTest(e.Location, out navIndex);

            if (part != hover || navIndex != hoverNav)
            {
                hover = part;
                hoverNav = navIndex;
                Cursor = part != Part.None ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hover != Part.None)
            {
                hover = Part.None;
                hoverNav = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            int navIndex;
            switch (HitTest(e.Location, out navIndex))
            {
                case Part.Settings:
                    SettingsClick?.Invoke(this, EventArgs.Empty);
                    break;
                case Part.Bell:
                    BellClick?.Invoke(this, EventArgs.Empty);
                    break;
                case Part.User:
                    UserClick?.Invoke(this, EventArgs.Empty);
                    ShowUserMenu();
                    break;
                case Part.NavItem:
                    SelectedIndex = navIndex;
                    break;
                case Part.Overflow:
                    ShowOverflowMenu();
                    break;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CalculateLayout();
            Invalidate();
        }

        private void ShowOverflowMenu()
        {
            var texts = new List<string>();
            var ids = new List<int>();

            for (int i = visibleCount; i < items.Length; i++)
            {
                texts.Add(items[i]);
                ids.Add(i);
            }

            if (texts.Count == 0) return;

            ShowMenu(overflowRect, ToolStripDropDownDirection.BelowRight, texts, ids, selectedIndex,
                id => SelectedIndex = id);
        }

        private void ShowUserMenu()
        {
            if (userMenuItems.Length == 0) return;

            var texts = new List<string>(userMenuItems);
            var ids = new List<int>();
            for (int i = 0; i < texts.Count; i++) ids.Add(i);

            ShowMenu(userRect, ToolStripDropDownDirection.BelowLeft, texts, ids, -1,
                id => UserMenuItemClick?.Invoke(this, new HeaderMenuItemEventArgs(id, userMenuItems[id])));
        }

        private void ShowMenu(Rectangle anchor, ToolStripDropDownDirection direction,
                              IList<string> texts, IList<int> ids, int checkedId, Action<int> onPick)
        {
            if (menu == null)
            {
                menu = new ContextMenuStrip();
                menu.ShowImageMargin = false;
                menu.ShowCheckMargin = true;
            }

            menu.Items.Clear();

            for (int i = 0; i < texts.Count; i++)
            {
                int id = ids[i];
                var item = new ToolStripMenuItem(texts[i]);
                item.Checked = id == checkedId;
                item.Click += (s, ev) => onPick(id);
                menu.Items.Add(item);
            }

            int x = direction == ToolStripDropDownDirection.BelowLeft ? anchor.Right : anchor.Left;
            menu.Show(this, new Point(x, anchor.Bottom + 4), direction);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const TextFormatFlags center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
            const TextFormatFlags left = TextFormatFlags.Left | TextFormatFlags.VerticalCenter;

            DrawShape(g, brandRect, pillFillColor, pillBorderColor, ElementRadius(brandRect.Height));
            DrawText(g, brandText, fontBrand, textColor, brandRect, center, true);

            if (navRect.Width > 0)
            {
                if (showNavBar)
                    DrawShape(g, navRect, navBarFillColor, navBarBorderColor,
                        RadiusFor(navShape, navCornerRadius + NavInset, navRect.Height));

                for (int i = 0; i < navItemRects.Length && i < items.Length; i++)
                {
                    Rectangle rect = navItemRects[i];
                    bool selected = i == selectedIndex;
                    int radius = RadiusFor(navShape, navCornerRadius, rect.Height);

                    if (selected)
                        FillShape(g, rect, selectedFillColor, radius);
                    else if (hover == Part.NavItem && i == hoverNav)
                        FillShape(g, rect, navHoverColor, radius);
                    else if (navButtonColor.A > 0)
                        FillShape(g, rect, navButtonColor, radius);

                    DrawText(g, items[i], selected ? fontNavBold : fontNav,
                        selected ? selectedTextColor : navTextColor, rect, center, true);
                }

                if (!overflowRect.IsEmpty)
                {
                    bool hiddenSelected = selectedIndex >= visibleCount;
                    int radius = RadiusFor(navShape, navCornerRadius, overflowRect.Height);

                    if (hiddenSelected)
                        FillShape(g, overflowRect, selectedFillColor, radius);
                    else if (hover == Part.Overflow)
                        FillShape(g, overflowRect, navHoverColor, radius);

                    DrawText(g, MoreGlyph, fontIcon, hiddenSelected ? selectedTextColor : navTextColor,
                        overflowRect, center, false);
                }
            }

            if (showSettingsButton)
            {
                Color settingsFill = settingsSelected ? selectedFillColor
                    : (hover == Part.Settings ? hoverColor : pillFillColor);
                Color settingsForeground = settingsSelected ? selectedTextColor : textColor;
                DrawShape(g, settingsRect, settingsFill,
                    settingsSelected ? selectedFillColor : pillBorderColor,
                    ElementRadius(settingsRect.Height));

                if (settingsIconOnly)
                {
                    DrawText(g, GearGlyph, fontIcon, settingsForeground, settingsRect, center, false);
                }
                else
                {
                    var gear = new Rectangle(settingsRect.X + 16, settingsRect.Y, 16, settingsRect.Height);
                    DrawText(g, GearGlyph, fontIcon, settingsForeground, gear, center, false);

                    var text = new Rectangle(gear.Right + 8, settingsRect.Y,
                        Math.Max(0, settingsRect.Right - 12 - (gear.Right + 8)), settingsRect.Height);
                    DrawText(g, settingsText, fontButton, settingsForeground, text, left, true);
                }
            }

            if (showBellButton)
            {
                Color bellFill = hover == Part.Bell ? hoverColor : pillFillColor;
                DrawShape(g, bellRect, bellFill, pillBorderColor, ElementRadius(bellRect.Height));
                DrawText(g, BellGlyph, fontBell, textColor, bellRect, center, false);

                if (showBellBadge)
                {
                    var dot = new Rectangle(bellRect.Right - 15, bellRect.Y + 9, 9, 9);
                    using (var ring = new SolidBrush(bellFill))
                        g.FillEllipse(ring, dot.X - 2, dot.Y - 2, dot.Width + 4, dot.Height + 4);
                    using (var brush = new SolidBrush(badgeColor))
                        g.FillEllipse(brush, dot);
                }
            }

            DrawShape(g, userRect, hover == Part.User ? hoverColor : pillFillColor,
                pillBorderColor, ElementRadius(userRect.Height));

            var avatar = new Rectangle(userRect.X + 6, userRect.Y + 6, 28, 28);
            FillShape(g, avatar, avatarColor, ElementRadius(avatar.Height));
            DrawText(g, GetInitials(), fontInitials, avatarTextColor, avatar, center, false);

            if (!userCompact)
            {
                int textX = avatar.Right + 10;
                int textWidth = Math.Max(0, userRect.Right - 12 - textX);
                int nameHeight = Measure(userName, fontName).Height;
                int roleHeight = Measure(userRole, fontRole).Height;
                int textY = userRect.Y + (userRect.Height - (nameHeight + roleHeight)) / 2;

                DrawText(g, userName, fontName, textColor, new Rectangle(textX, textY, textWidth, nameHeight), left, true);
                DrawText(g, userRole, fontRole, subTextColor, new Rectangle(textX, textY + nameHeight, textWidth, roleHeight), left, true);
            }

            DrawBorders(g);
        }

        private void DrawBorders(Graphics g)
        {
            if (borderSides == HeaderBorderSides.None || borderThickness <= 0 || borderColor.A == 0) return;

            int t = borderThickness;
            using (var brush = new SolidBrush(borderColor))
            {
                if ((borderSides & HeaderBorderSides.Top) != 0)
                    g.FillRectangle(brush, 0, 0, Width, t);
                if ((borderSides & HeaderBorderSides.Bottom) != 0)
                    g.FillRectangle(brush, 0, Height - t, Width, t);
                if ((borderSides & HeaderBorderSides.Left) != 0)
                    g.FillRectangle(brush, 0, 0, t, Height);
                if ((borderSides & HeaderBorderSides.Right) != 0)
                    g.FillRectangle(brush, Width - t, 0, t, Height);
            }
        }

        private static int RadiusFor(HeaderShape shape, int radius, int height)
        {
            switch (shape)
            {
                case HeaderShape.Pill: return height / 2;
                case HeaderShape.Square: return 0;
                default: return Math.Max(0, Math.Min(radius, height / 2));
            }
        }

        private int ElementRadius(int height)
        {
            return RadiusFor(elementShape, elementCornerRadius, height);
        }

        private void DrawShape(Graphics g, Rectangle bounds, Color fill, Color border, int radius)
        {
            var area = new RectangleF(bounds.X + 0.5f, bounds.Y + 0.5f, bounds.Width - 1, bounds.Height - 1);

            using (GraphicsPath path = Dibujo.Redondeado(area, radius))
            using (var brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
                if (border.A > 0)
                    using (var pen = new Pen(border, 1f))
                        g.DrawPath(pen, path);
            }
        }

        private void FillShape(Graphics g, Rectangle bounds, Color fill, int radius)
        {
            using (GraphicsPath path = Dibujo.Redondeado(bounds, radius))
            using (var brush = new SolidBrush(fill))
                g.FillPath(brush, path);
        }

        private static Size Measure(string text, Font font)
        {
            if (string.IsNullOrEmpty(text)) return Size.Empty;
            return TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        private static void DrawText(Graphics g, string text, Font font, Color color, Rectangle bounds,
                                     TextFormatFlags align, bool ellipsis)
        {
            if (string.IsNullOrEmpty(text)) return;

            TextFormatFlags flags = align | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            if (ellipsis) flags |= TextFormatFlags.EndEllipsis;

            TextRenderer.DrawText(g, text, font, bounds, color, flags);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                fontBrand.Dispose();
                fontNav.Dispose();
                fontNavBold.Dispose();
                fontButton.Dispose();
                fontIcon.Dispose();
                fontBell.Dispose();
                fontName.Dispose();
                fontRole.Dispose();
                fontInitials.Dispose();

                if (menu != null) menu.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}