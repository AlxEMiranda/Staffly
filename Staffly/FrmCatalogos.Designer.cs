using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    public sealed partial class FrmCatalogos
    {
        private Panel panelScroll;
        private TableLayoutPanel raiz;
        private TableLayoutPanel cabecera;
        private TableLayoutPanel tarjetas;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnActualizar;
        private Panel card0;
        private TableLayoutPanel interior0;
        private Label encabezado0;
        private Label descripcion0;
        private TextBox txtBuscar0;
        private DataGridView tabla0;
        private TableLayoutPanel editor0;
        private TextBox txtNombre0;
        private Button btnNuevo0;
        private Button btnGuardar0;
        private Button btnEliminar0;
        private Panel card1;
        private TableLayoutPanel interior1;
        private Label encabezado1;
        private Label descripcion1;
        private TextBox txtBuscar1;
        private DataGridView tabla1;
        private TableLayoutPanel editor1;
        private TextBox txtNombre1;
        private Button btnNuevo1;
        private Button btnGuardar1;
        private Button btnEliminar1;
        private Panel card2;
        private TableLayoutPanel interior2;
        private Label encabezado2;
        private Label descripcion2;
        private TextBox txtBuscar2;
        private DataGridView tabla2;
        private TableLayoutPanel editor2;
        private TextBox txtNombre2;
        private Button btnNuevo2;
        private Button btnGuardar2;
        private Button btnEliminar2;
        private Panel card3;
        private TableLayoutPanel interior3;
        private Label encabezado3;
        private Label descripcion3;
        private TextBox txtBuscar3;
        private DataGridView tabla3;
        private TableLayoutPanel editor3;
        private TextBox txtNombre3;
        private Button btnNuevo3;
        private Button btnGuardar3;
        private Button btnEliminar3;

        private void InitializeComponent()
        {
            panelScroll = new Panel();
            raiz = new TableLayoutPanel();
            cabecera = new TableLayoutPanel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnActualizar = new Button();
            tarjetas = new TableLayoutPanel();
            card0 = new Panel();
            interior0 = new TableLayoutPanel();
            encabezado0 = new Label();
            descripcion0 = new Label();
            txtBuscar0 = new TextBox();
            tabla0 = new DataGridView();
            editor0 = new TableLayoutPanel();
            txtNombre0 = new TextBox();
            btnNuevo0 = new Button();
            btnGuardar0 = new Button();
            btnEliminar0 = new Button();
            card1 = new Panel();
            interior1 = new TableLayoutPanel();
            encabezado1 = new Label();
            descripcion1 = new Label();
            txtBuscar1 = new TextBox();
            tabla1 = new DataGridView();
            editor1 = new TableLayoutPanel();
            txtNombre1 = new TextBox();
            btnNuevo1 = new Button();
            btnGuardar1 = new Button();
            btnEliminar1 = new Button();
            card2 = new Panel();
            interior2 = new TableLayoutPanel();
            encabezado2 = new Label();
            descripcion2 = new Label();
            txtBuscar2 = new TextBox();
            tabla2 = new DataGridView();
            editor2 = new TableLayoutPanel();
            txtNombre2 = new TextBox();
            btnNuevo2 = new Button();
            btnGuardar2 = new Button();
            btnEliminar2 = new Button();
            card3 = new Panel();
            interior3 = new TableLayoutPanel();
            encabezado3 = new Label();
            descripcion3 = new Label();
            txtBuscar3 = new TextBox();
            tabla3 = new DataGridView();
            editor3 = new TableLayoutPanel();
            txtNombre3 = new TextBox();
            btnNuevo3 = new Button();
            btnGuardar3 = new Button();
            btnEliminar3 = new Button();
            panelScroll.SuspendLayout();
            raiz.SuspendLayout();
            cabecera.SuspendLayout();
            tarjetas.SuspendLayout();
            card0.SuspendLayout();
            interior0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabla0).BeginInit();
            editor0.SuspendLayout();
            card1.SuspendLayout();
            interior1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabla1).BeginInit();
            editor1.SuspendLayout();
            card2.SuspendLayout();
            interior2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabla2).BeginInit();
            editor2.SuspendLayout();
            card3.SuspendLayout();
            interior3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabla3).BeginInit();
            editor3.SuspendLayout();
            SuspendLayout();
            // 
            // panelScroll
            // 
            panelScroll.AutoScroll = true;
            panelScroll.BackColor = Color.FromArgb(247, 248, 250);
            panelScroll.Controls.Add(raiz);
            panelScroll.Dock = DockStyle.Fill;
            panelScroll.Location = new Point(0, 0);
            panelScroll.Name = "panelScroll";
            panelScroll.Size = new Size(1180, 730);
            panelScroll.TabIndex = 0;
            // 
            // raiz
            // 
            raiz.ColumnCount = 1;
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.Controls.Add(cabecera, 0, 0);
            raiz.Controls.Add(tarjetas, 0, 1);
            raiz.Dock = DockStyle.Top;
            raiz.Location = new Point(0, 0);
            raiz.Name = "raiz";
            raiz.Padding = new Padding(28, 22, 28, 22);
            raiz.RowCount = 2;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            raiz.Size = new Size(1163, 865);
            raiz.TabIndex = 0;
            // 
            // cabecera
            // 
            cabecera.ColumnCount = 2;
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            cabecera.Controls.Add(lblTitulo, 0, 0);
            cabecera.Controls.Add(lblSubtitulo, 0, 1);
            cabecera.Controls.Add(btnActualizar, 1, 0);
            cabecera.Dock = DockStyle.Fill;
            cabecera.Location = new Point(31, 25);
            cabecera.Name = "cabecera";
            cabecera.RowCount = 2;
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            cabecera.Size = new Size(1101, 82);
            cabecera.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(32, 36, 42);
            lblTitulo.Location = new Point(3, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(963, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Configuración · Catálogos";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Dock = DockStyle.Fill;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(106, 113, 123);
            lblSubtitulo.Location = new Point(3, 46);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(963, 36);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Administra las opciones disponibles para los colaboradores.";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.White;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Dock = DockStyle.Fill;
            btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(220, 224, 230);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Location = new Point(975, 16);
            btnActualizar.Margin = new Padding(6, 16, 0, 18);
            btnActualizar.Name = "btnActualizar";
            cabecera.SetRowSpan(btnActualizar, 2);
            btnActualizar.Size = new Size(126, 48);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar listas";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // tarjetas
            // 
            tarjetas.ColumnCount = 2;
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tarjetas.Controls.Add(card0, 0, 0);
            tarjetas.Controls.Add(card1, 1, 0);
            tarjetas.Controls.Add(card2, 0, 1);
            tarjetas.Controls.Add(card3, 1, 1);
            tarjetas.Dock = DockStyle.Fill;
            tarjetas.Location = new Point(31, 113);
            tarjetas.Name = "tarjetas";
            tarjetas.RowCount = 2;
            tarjetas.RowStyles.Add(new RowStyle(SizeType.Absolute, 365F));
            tarjetas.RowStyles.Add(new RowStyle(SizeType.Absolute, 365F));
            tarjetas.Size = new Size(1101, 727);
            tarjetas.TabIndex = 1;
            // 
            // card0
            // 
            card0.BackColor = Color.White;
            card0.BorderStyle = BorderStyle.FixedSingle;
            card0.Controls.Add(interior0);
            card0.Dock = DockStyle.Fill;
            card0.Location = new Point(0, 0);
            card0.Margin = new Padding(0, 0, 9, 9);
            card0.Name = "card0";
            card0.Padding = new Padding(16, 12, 16, 12);
            card0.Size = new Size(541, 356);
            card0.TabIndex = 0;
            // 
            // interior0
            // 
            interior0.ColumnCount = 1;
            interior0.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            interior0.Controls.Add(encabezado0, 0, 0);
            interior0.Controls.Add(descripcion0, 0, 1);
            interior0.Controls.Add(txtBuscar0, 0, 2);
            interior0.Controls.Add(tabla0, 0, 3);
            interior0.Controls.Add(editor0, 0, 4);
            interior0.Dock = DockStyle.Fill;
            interior0.Location = new Point(16, 12);
            interior0.Name = "interior0";
            interior0.RowCount = 5;
            interior0.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            interior0.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            interior0.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            interior0.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            interior0.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            interior0.Size = new Size(507, 330);
            interior0.TabIndex = 0;
            // 
            // encabezado0
            // 
            encabezado0.Dock = DockStyle.Fill;
            encabezado0.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            encabezado0.ForeColor = Color.FromArgb(35, 39, 44);
            encabezado0.Location = new Point(3, 0);
            encabezado0.Name = "encabezado0";
            encabezado0.Size = new Size(501, 34);
            encabezado0.TabIndex = 0;
            encabezado0.Text = "Departamentos";
            // 
            // descripcion0
            // 
            descripcion0.Dock = DockStyle.Fill;
            descripcion0.Font = new Font("Segoe UI", 9F);
            descripcion0.ForeColor = Color.FromArgb(113, 120, 130);
            descripcion0.Location = new Point(3, 34);
            descripcion0.Name = "descripcion0";
            descripcion0.Size = new Size(501, 27);
            descripcion0.TabIndex = 1;
            descripcion0.Text = "Áreas de la organización";
            // 
            // txtBuscar0
            // 
            txtBuscar0.AccessibleName = "Buscar en departamentos";
            txtBuscar0.Dock = DockStyle.Fill;
            txtBuscar0.Location = new Point(0, 65);
            txtBuscar0.Margin = new Padding(0, 4, 0, 8);
            txtBuscar0.Name = "txtBuscar0";
            txtBuscar0.PlaceholderText = "Buscar por nombre...";
            txtBuscar0.Size = new Size(507, 24);
            txtBuscar0.TabIndex = 2;
            // 
            // tabla0
            // 
            tabla0.AllowUserToAddRows = false;
            tabla0.AllowUserToDeleteRows = false;
            tabla0.AllowUserToResizeRows = false;
            tabla0.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla0.BackgroundColor = Color.White;
            tabla0.BorderStyle = BorderStyle.None;
            tabla0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabla0.Dock = DockStyle.Fill;
            tabla0.Location = new Point(0, 105);
            tabla0.Margin = new Padding(0, 2, 0, 7);
            tabla0.MultiSelect = false;
            tabla0.Name = "tabla0";
            tabla0.ReadOnly = true;
            tabla0.RowHeadersVisible = false;
            tabla0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla0.Size = new Size(507, 172);
            tabla0.TabIndex = 3;
            // 
            // editor0
            // 
            editor0.ColumnCount = 4;
            editor0.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editor0.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            editor0.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor0.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor0.Controls.Add(txtNombre0, 0, 0);
            editor0.Controls.Add(btnNuevo0, 1, 0);
            editor0.Controls.Add(btnGuardar0, 2, 0);
            editor0.Controls.Add(btnEliminar0, 3, 0);
            editor0.Dock = DockStyle.Fill;
            editor0.Location = new Point(3, 287);
            editor0.Name = "editor0";
            editor0.RowCount = 1;
            editor0.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editor0.Size = new Size(501, 40);
            editor0.TabIndex = 4;
            // 
            // txtNombre0
            // 
            txtNombre0.Dock = DockStyle.Fill;
            txtNombre0.Location = new Point(0, 8);
            txtNombre0.Margin = new Padding(0, 8, 6, 6);
            txtNombre0.MaxLength = 120;
            txtNombre0.Name = "txtNombre0";
            txtNombre0.Size = new Size(263, 24);
            txtNombre0.TabIndex = 0;
            // 
            // btnNuevo0
            // 
            btnNuevo0.BackColor = Color.FromArgb(237, 240, 244);
            btnNuevo0.Cursor = Cursors.Hand;
            btnNuevo0.Dock = DockStyle.Fill;
            btnNuevo0.FlatAppearance.BorderSize = 0;
            btnNuevo0.FlatStyle = FlatStyle.Flat;
            btnNuevo0.Location = new Point(271, 4);
            btnNuevo0.Margin = new Padding(2, 4, 2, 4);
            btnNuevo0.Name = "btnNuevo0";
            btnNuevo0.Size = new Size(64, 32);
            btnNuevo0.TabIndex = 1;
            btnNuevo0.Text = "Nuevo";
            btnNuevo0.UseVisualStyleBackColor = false;
            // 
            // btnGuardar0
            // 
            btnGuardar0.BackColor = Color.FromArgb(36, 40, 45);
            btnGuardar0.Cursor = Cursors.Hand;
            btnGuardar0.Dock = DockStyle.Fill;
            btnGuardar0.FlatAppearance.BorderSize = 0;
            btnGuardar0.FlatStyle = FlatStyle.Flat;
            btnGuardar0.ForeColor = Color.White;
            btnGuardar0.Location = new Point(339, 4);
            btnGuardar0.Margin = new Padding(2, 4, 2, 4);
            btnGuardar0.Name = "btnGuardar0";
            btnGuardar0.Size = new Size(78, 32);
            btnGuardar0.TabIndex = 2;
            btnGuardar0.Text = "Guardar";
            btnGuardar0.UseVisualStyleBackColor = false;
            // 
            // btnEliminar0
            // 
            btnEliminar0.BackColor = Color.FromArgb(164, 48, 53);
            btnEliminar0.Cursor = Cursors.Hand;
            btnEliminar0.Dock = DockStyle.Fill;
            btnEliminar0.FlatAppearance.BorderSize = 0;
            btnEliminar0.FlatStyle = FlatStyle.Flat;
            btnEliminar0.ForeColor = Color.White;
            btnEliminar0.Location = new Point(421, 4);
            btnEliminar0.Margin = new Padding(2, 4, 0, 4);
            btnEliminar0.Name = "btnEliminar0";
            btnEliminar0.Size = new Size(80, 32);
            btnEliminar0.TabIndex = 3;
            btnEliminar0.Text = "Eliminar";
            btnEliminar0.UseVisualStyleBackColor = false;
            // 
            // card1
            // 
            card1.BackColor = Color.White;
            card1.BorderStyle = BorderStyle.FixedSingle;
            card1.Controls.Add(interior1);
            card1.Dock = DockStyle.Fill;
            card1.Location = new Point(559, 0);
            card1.Margin = new Padding(9, 0, 0, 9);
            card1.Name = "card1";
            card1.Padding = new Padding(16, 12, 16, 12);
            card1.Size = new Size(542, 356);
            card1.TabIndex = 1;
            // 
            // interior1
            // 
            interior1.ColumnCount = 1;
            interior1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            interior1.Controls.Add(encabezado1, 0, 0);
            interior1.Controls.Add(descripcion1, 0, 1);
            interior1.Controls.Add(txtBuscar1, 0, 2);
            interior1.Controls.Add(tabla1, 0, 3);
            interior1.Controls.Add(editor1, 0, 4);
            interior1.Dock = DockStyle.Fill;
            interior1.Location = new Point(16, 12);
            interior1.Name = "interior1";
            interior1.RowCount = 5;
            interior1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            interior1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            interior1.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            interior1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            interior1.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            interior1.Size = new Size(508, 330);
            interior1.TabIndex = 0;
            // 
            // encabezado1
            // 
            encabezado1.Dock = DockStyle.Fill;
            encabezado1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            encabezado1.ForeColor = Color.FromArgb(35, 39, 44);
            encabezado1.Location = new Point(3, 0);
            encabezado1.Name = "encabezado1";
            encabezado1.Size = new Size(502, 34);
            encabezado1.TabIndex = 0;
            encabezado1.Text = "Cargos";
            // 
            // descripcion1
            // 
            descripcion1.Dock = DockStyle.Fill;
            descripcion1.Font = new Font("Segoe UI", 9F);
            descripcion1.ForeColor = Color.FromArgb(113, 120, 130);
            descripcion1.Location = new Point(3, 34);
            descripcion1.Name = "descripcion1";
            descripcion1.Size = new Size(502, 27);
            descripcion1.TabIndex = 1;
            descripcion1.Text = "Puestos de trabajo";
            // 
            // txtBuscar1
            // 
            txtBuscar1.AccessibleName = "Buscar en cargos";
            txtBuscar1.Dock = DockStyle.Fill;
            txtBuscar1.Location = new Point(0, 65);
            txtBuscar1.Margin = new Padding(0, 4, 0, 8);
            txtBuscar1.Name = "txtBuscar1";
            txtBuscar1.PlaceholderText = "Buscar por nombre...";
            txtBuscar1.Size = new Size(508, 24);
            txtBuscar1.TabIndex = 2;
            // 
            // tabla1
            // 
            tabla1.AllowUserToAddRows = false;
            tabla1.AllowUserToDeleteRows = false;
            tabla1.AllowUserToResizeRows = false;
            tabla1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla1.BackgroundColor = Color.White;
            tabla1.BorderStyle = BorderStyle.None;
            tabla1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabla1.Dock = DockStyle.Fill;
            tabla1.Location = new Point(0, 105);
            tabla1.Margin = new Padding(0, 2, 0, 7);
            tabla1.MultiSelect = false;
            tabla1.Name = "tabla1";
            tabla1.ReadOnly = true;
            tabla1.RowHeadersVisible = false;
            tabla1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla1.Size = new Size(508, 172);
            tabla1.TabIndex = 3;
            // 
            // editor1
            // 
            editor1.ColumnCount = 4;
            editor1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editor1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            editor1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor1.Controls.Add(txtNombre1, 0, 0);
            editor1.Controls.Add(btnNuevo1, 1, 0);
            editor1.Controls.Add(btnGuardar1, 2, 0);
            editor1.Controls.Add(btnEliminar1, 3, 0);
            editor1.Dock = DockStyle.Fill;
            editor1.Location = new Point(3, 287);
            editor1.Name = "editor1";
            editor1.RowCount = 1;
            editor1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editor1.Size = new Size(502, 40);
            editor1.TabIndex = 4;
            // 
            // txtNombre1
            // 
            txtNombre1.Dock = DockStyle.Fill;
            txtNombre1.Location = new Point(0, 8);
            txtNombre1.Margin = new Padding(0, 8, 6, 6);
            txtNombre1.MaxLength = 80;
            txtNombre1.Name = "txtNombre1";
            txtNombre1.Size = new Size(264, 24);
            txtNombre1.TabIndex = 0;
            // 
            // btnNuevo1
            // 
            btnNuevo1.BackColor = Color.FromArgb(237, 240, 244);
            btnNuevo1.Cursor = Cursors.Hand;
            btnNuevo1.Dock = DockStyle.Fill;
            btnNuevo1.FlatAppearance.BorderSize = 0;
            btnNuevo1.FlatStyle = FlatStyle.Flat;
            btnNuevo1.Location = new Point(272, 4);
            btnNuevo1.Margin = new Padding(2, 4, 2, 4);
            btnNuevo1.Name = "btnNuevo1";
            btnNuevo1.Size = new Size(64, 32);
            btnNuevo1.TabIndex = 1;
            btnNuevo1.Text = "Nuevo";
            btnNuevo1.UseVisualStyleBackColor = false;
            // 
            // btnGuardar1
            // 
            btnGuardar1.BackColor = Color.FromArgb(36, 40, 45);
            btnGuardar1.Cursor = Cursors.Hand;
            btnGuardar1.Dock = DockStyle.Fill;
            btnGuardar1.FlatAppearance.BorderSize = 0;
            btnGuardar1.FlatStyle = FlatStyle.Flat;
            btnGuardar1.ForeColor = Color.White;
            btnGuardar1.Location = new Point(340, 4);
            btnGuardar1.Margin = new Padding(2, 4, 2, 4);
            btnGuardar1.Name = "btnGuardar1";
            btnGuardar1.Size = new Size(78, 32);
            btnGuardar1.TabIndex = 2;
            btnGuardar1.Text = "Guardar";
            btnGuardar1.UseVisualStyleBackColor = false;
            // 
            // btnEliminar1
            // 
            btnEliminar1.BackColor = Color.FromArgb(164, 48, 53);
            btnEliminar1.Cursor = Cursors.Hand;
            btnEliminar1.Dock = DockStyle.Fill;
            btnEliminar1.FlatAppearance.BorderSize = 0;
            btnEliminar1.FlatStyle = FlatStyle.Flat;
            btnEliminar1.ForeColor = Color.White;
            btnEliminar1.Location = new Point(422, 4);
            btnEliminar1.Margin = new Padding(2, 4, 0, 4);
            btnEliminar1.Name = "btnEliminar1";
            btnEliminar1.Size = new Size(80, 32);
            btnEliminar1.TabIndex = 3;
            btnEliminar1.Text = "Eliminar";
            btnEliminar1.UseVisualStyleBackColor = false;
            // 
            // card2
            // 
            card2.BackColor = Color.White;
            card2.BorderStyle = BorderStyle.FixedSingle;
            card2.Controls.Add(interior2);
            card2.Dock = DockStyle.Fill;
            card2.Location = new Point(0, 374);
            card2.Margin = new Padding(0, 9, 9, 0);
            card2.Name = "card2";
            card2.Padding = new Padding(16, 12, 16, 12);
            card2.Size = new Size(541, 356);
            card2.TabIndex = 2;
            // 
            // interior2
            // 
            interior2.ColumnCount = 1;
            interior2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            interior2.Controls.Add(encabezado2, 0, 0);
            interior2.Controls.Add(descripcion2, 0, 1);
            interior2.Controls.Add(txtBuscar2, 0, 2);
            interior2.Controls.Add(tabla2, 0, 3);
            interior2.Controls.Add(editor2, 0, 4);
            interior2.Dock = DockStyle.Fill;
            interior2.Location = new Point(16, 12);
            interior2.Name = "interior2";
            interior2.RowCount = 5;
            interior2.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            interior2.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            interior2.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            interior2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            interior2.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            interior2.Size = new Size(507, 330);
            interior2.TabIndex = 0;
            // 
            // encabezado2
            // 
            encabezado2.Dock = DockStyle.Fill;
            encabezado2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            encabezado2.ForeColor = Color.FromArgb(35, 39, 44);
            encabezado2.Location = new Point(3, 0);
            encabezado2.Name = "encabezado2";
            encabezado2.Size = new Size(501, 34);
            encabezado2.TabIndex = 0;
            encabezado2.Text = "Habilidades";
            // 
            // descripcion2
            // 
            descripcion2.Dock = DockStyle.Fill;
            descripcion2.Font = new Font("Segoe UI", 9F);
            descripcion2.ForeColor = Color.FromArgb(113, 120, 130);
            descripcion2.Location = new Point(3, 34);
            descripcion2.Name = "descripcion2";
            descripcion2.Size = new Size(501, 27);
            descripcion2.TabIndex = 1;
            descripcion2.Text = "Conocimientos y destrezas";
            // 
            // txtBuscar2
            // 
            txtBuscar2.AccessibleName = "Buscar en habilidades";
            txtBuscar2.Dock = DockStyle.Fill;
            txtBuscar2.Location = new Point(0, 65);
            txtBuscar2.Margin = new Padding(0, 4, 0, 8);
            txtBuscar2.Name = "txtBuscar2";
            txtBuscar2.PlaceholderText = "Buscar por nombre...";
            txtBuscar2.Size = new Size(507, 24);
            txtBuscar2.TabIndex = 2;
            // 
            // tabla2
            // 
            tabla2.AllowUserToAddRows = false;
            tabla2.AllowUserToDeleteRows = false;
            tabla2.AllowUserToResizeRows = false;
            tabla2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla2.BackgroundColor = Color.White;
            tabla2.BorderStyle = BorderStyle.None;
            tabla2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabla2.Dock = DockStyle.Fill;
            tabla2.Location = new Point(0, 105);
            tabla2.Margin = new Padding(0, 2, 0, 7);
            tabla2.MultiSelect = false;
            tabla2.Name = "tabla2";
            tabla2.ReadOnly = true;
            tabla2.RowHeadersVisible = false;
            tabla2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla2.Size = new Size(507, 172);
            tabla2.TabIndex = 3;
            // 
            // editor2
            // 
            editor2.ColumnCount = 4;
            editor2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editor2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            editor2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor2.Controls.Add(txtNombre2, 0, 0);
            editor2.Controls.Add(btnNuevo2, 1, 0);
            editor2.Controls.Add(btnGuardar2, 2, 0);
            editor2.Controls.Add(btnEliminar2, 3, 0);
            editor2.Dock = DockStyle.Fill;
            editor2.Location = new Point(3, 287);
            editor2.Name = "editor2";
            editor2.RowCount = 1;
            editor2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editor2.Size = new Size(501, 40);
            editor2.TabIndex = 4;
            // 
            // txtNombre2
            // 
            txtNombre2.Dock = DockStyle.Fill;
            txtNombre2.Location = new Point(0, 8);
            txtNombre2.Margin = new Padding(0, 8, 6, 6);
            txtNombre2.MaxLength = 60;
            txtNombre2.Name = "txtNombre2";
            txtNombre2.Size = new Size(263, 24);
            txtNombre2.TabIndex = 0;
            // 
            // btnNuevo2
            // 
            btnNuevo2.BackColor = Color.FromArgb(237, 240, 244);
            btnNuevo2.Cursor = Cursors.Hand;
            btnNuevo2.Dock = DockStyle.Fill;
            btnNuevo2.FlatAppearance.BorderSize = 0;
            btnNuevo2.FlatStyle = FlatStyle.Flat;
            btnNuevo2.Location = new Point(271, 4);
            btnNuevo2.Margin = new Padding(2, 4, 2, 4);
            btnNuevo2.Name = "btnNuevo2";
            btnNuevo2.Size = new Size(64, 32);
            btnNuevo2.TabIndex = 1;
            btnNuevo2.Text = "Nuevo";
            btnNuevo2.UseVisualStyleBackColor = false;
            // 
            // btnGuardar2
            // 
            btnGuardar2.BackColor = Color.FromArgb(36, 40, 45);
            btnGuardar2.Cursor = Cursors.Hand;
            btnGuardar2.Dock = DockStyle.Fill;
            btnGuardar2.FlatAppearance.BorderSize = 0;
            btnGuardar2.FlatStyle = FlatStyle.Flat;
            btnGuardar2.ForeColor = Color.White;
            btnGuardar2.Location = new Point(339, 4);
            btnGuardar2.Margin = new Padding(2, 4, 2, 4);
            btnGuardar2.Name = "btnGuardar2";
            btnGuardar2.Size = new Size(78, 32);
            btnGuardar2.TabIndex = 2;
            btnGuardar2.Text = "Guardar";
            btnGuardar2.UseVisualStyleBackColor = false;
            // 
            // btnEliminar2
            // 
            btnEliminar2.BackColor = Color.FromArgb(164, 48, 53);
            btnEliminar2.Cursor = Cursors.Hand;
            btnEliminar2.Dock = DockStyle.Fill;
            btnEliminar2.FlatAppearance.BorderSize = 0;
            btnEliminar2.FlatStyle = FlatStyle.Flat;
            btnEliminar2.ForeColor = Color.White;
            btnEliminar2.Location = new Point(421, 4);
            btnEliminar2.Margin = new Padding(2, 4, 0, 4);
            btnEliminar2.Name = "btnEliminar2";
            btnEliminar2.Size = new Size(80, 32);
            btnEliminar2.TabIndex = 3;
            btnEliminar2.Text = "Eliminar";
            btnEliminar2.UseVisualStyleBackColor = false;
            // 
            // card3
            // 
            card3.BackColor = Color.White;
            card3.BorderStyle = BorderStyle.FixedSingle;
            card3.Controls.Add(interior3);
            card3.Dock = DockStyle.Fill;
            card3.Location = new Point(559, 374);
            card3.Margin = new Padding(9, 9, 0, 0);
            card3.Name = "card3";
            card3.Padding = new Padding(16, 12, 16, 12);
            card3.Size = new Size(542, 356);
            card3.TabIndex = 3;
            // 
            // interior3
            // 
            interior3.ColumnCount = 1;
            interior3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            interior3.Controls.Add(encabezado3, 0, 0);
            interior3.Controls.Add(descripcion3, 0, 1);
            interior3.Controls.Add(txtBuscar3, 0, 2);
            interior3.Controls.Add(tabla3, 0, 3);
            interior3.Controls.Add(editor3, 0, 4);
            interior3.Dock = DockStyle.Fill;
            interior3.Location = new Point(16, 12);
            interior3.Name = "interior3";
            interior3.RowCount = 5;
            interior3.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            interior3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            interior3.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            interior3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            interior3.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            interior3.Size = new Size(508, 330);
            interior3.TabIndex = 0;
            // 
            // encabezado3
            // 
            encabezado3.Dock = DockStyle.Fill;
            encabezado3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            encabezado3.ForeColor = Color.FromArgb(35, 39, 44);
            encabezado3.Location = new Point(3, 0);
            encabezado3.Name = "encabezado3";
            encabezado3.Size = new Size(502, 34);
            encabezado3.TabIndex = 0;
            encabezado3.Text = "Competencias";
            // 
            // descripcion3
            // 
            descripcion3.Dock = DockStyle.Fill;
            descripcion3.Font = new Font("Segoe UI", 9F);
            descripcion3.ForeColor = Color.FromArgb(113, 120, 130);
            descripcion3.Location = new Point(3, 34);
            descripcion3.Name = "descripcion3";
            descripcion3.Size = new Size(502, 27);
            descripcion3.TabIndex = 1;
            descripcion3.Text = "Capacidades del colaborador";
            // 
            // txtBuscar3
            // 
            txtBuscar3.AccessibleName = "Buscar en competencias";
            txtBuscar3.Dock = DockStyle.Fill;
            txtBuscar3.Location = new Point(0, 65);
            txtBuscar3.Margin = new Padding(0, 4, 0, 8);
            txtBuscar3.Name = "txtBuscar3";
            txtBuscar3.PlaceholderText = "Buscar por nombre...";
            txtBuscar3.Size = new Size(508, 24);
            txtBuscar3.TabIndex = 2;
            // 
            // tabla3
            // 
            tabla3.AllowUserToAddRows = false;
            tabla3.AllowUserToDeleteRows = false;
            tabla3.AllowUserToResizeRows = false;
            tabla3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla3.BackgroundColor = Color.White;
            tabla3.BorderStyle = BorderStyle.None;
            tabla3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabla3.Dock = DockStyle.Fill;
            tabla3.Location = new Point(0, 105);
            tabla3.Margin = new Padding(0, 2, 0, 7);
            tabla3.MultiSelect = false;
            tabla3.Name = "tabla3";
            tabla3.ReadOnly = true;
            tabla3.RowHeadersVisible = false;
            tabla3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla3.Size = new Size(508, 172);
            tabla3.TabIndex = 3;
            // 
            // editor3
            // 
            editor3.ColumnCount = 4;
            editor3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editor3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            editor3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            editor3.Controls.Add(txtNombre3, 0, 0);
            editor3.Controls.Add(btnNuevo3, 1, 0);
            editor3.Controls.Add(btnGuardar3, 2, 0);
            editor3.Controls.Add(btnEliminar3, 3, 0);
            editor3.Dock = DockStyle.Fill;
            editor3.Location = new Point(3, 287);
            editor3.Name = "editor3";
            editor3.RowCount = 1;
            editor3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editor3.Size = new Size(502, 40);
            editor3.TabIndex = 4;
            // 
            // txtNombre3
            // 
            txtNombre3.Dock = DockStyle.Fill;
            txtNombre3.Location = new Point(0, 8);
            txtNombre3.Margin = new Padding(0, 8, 6, 6);
            txtNombre3.MaxLength = 60;
            txtNombre3.Name = "txtNombre3";
            txtNombre3.Size = new Size(264, 24);
            txtNombre3.TabIndex = 0;
            // 
            // btnNuevo3
            // 
            btnNuevo3.BackColor = Color.FromArgb(237, 240, 244);
            btnNuevo3.Cursor = Cursors.Hand;
            btnNuevo3.Dock = DockStyle.Fill;
            btnNuevo3.FlatAppearance.BorderSize = 0;
            btnNuevo3.FlatStyle = FlatStyle.Flat;
            btnNuevo3.Location = new Point(272, 4);
            btnNuevo3.Margin = new Padding(2, 4, 2, 4);
            btnNuevo3.Name = "btnNuevo3";
            btnNuevo3.Size = new Size(64, 32);
            btnNuevo3.TabIndex = 1;
            btnNuevo3.Text = "Nuevo";
            btnNuevo3.UseVisualStyleBackColor = false;
            // 
            // btnGuardar3
            // 
            btnGuardar3.BackColor = Color.FromArgb(36, 40, 45);
            btnGuardar3.Cursor = Cursors.Hand;
            btnGuardar3.Dock = DockStyle.Fill;
            btnGuardar3.FlatAppearance.BorderSize = 0;
            btnGuardar3.FlatStyle = FlatStyle.Flat;
            btnGuardar3.ForeColor = Color.White;
            btnGuardar3.Location = new Point(340, 4);
            btnGuardar3.Margin = new Padding(2, 4, 2, 4);
            btnGuardar3.Name = "btnGuardar3";
            btnGuardar3.Size = new Size(78, 32);
            btnGuardar3.TabIndex = 2;
            btnGuardar3.Text = "Guardar";
            btnGuardar3.UseVisualStyleBackColor = false;
            // 
            // btnEliminar3
            // 
            btnEliminar3.BackColor = Color.FromArgb(164, 48, 53);
            btnEliminar3.Cursor = Cursors.Hand;
            btnEliminar3.Dock = DockStyle.Fill;
            btnEliminar3.FlatAppearance.BorderSize = 0;
            btnEliminar3.FlatStyle = FlatStyle.Flat;
            btnEliminar3.ForeColor = Color.White;
            btnEliminar3.Location = new Point(422, 4);
            btnEliminar3.Margin = new Padding(2, 4, 0, 4);
            btnEliminar3.Name = "btnEliminar3";
            btnEliminar3.Size = new Size(80, 32);
            btnEliminar3.TabIndex = 3;
            btnEliminar3.Text = "Eliminar";
            btnEliminar3.UseVisualStyleBackColor = false;
            // 
            // FrmCatalogos
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 248, 250);
            ClientSize = new Size(1180, 730);
            Controls.Add(panelScroll);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(900, 620);
            Name = "FrmCatalogos";
            Text = "Configuración · Catálogos";
            panelScroll.ResumeLayout(false);
            raiz.ResumeLayout(false);
            cabecera.ResumeLayout(false);
            tarjetas.ResumeLayout(false);
            card0.ResumeLayout(false);
            interior0.ResumeLayout(false);
            interior0.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabla0).EndInit();
            editor0.ResumeLayout(false);
            editor0.PerformLayout();
            card1.ResumeLayout(false);
            interior1.ResumeLayout(false);
            interior1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabla1).EndInit();
            editor1.ResumeLayout(false);
            editor1.PerformLayout();
            card2.ResumeLayout(false);
            interior2.ResumeLayout(false);
            interior2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabla2).EndInit();
            editor2.ResumeLayout(false);
            editor2.PerformLayout();
            card3.ResumeLayout(false);
            interior3.ResumeLayout(false);
            interior3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabla3).EndInit();
            editor3.ResumeLayout(false);
            editor3.PerformLayout();
            ResumeLayout(false);
        }
    }
}
