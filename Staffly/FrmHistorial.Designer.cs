
using System;
using System.Drawing;
using System.Windows.Forms;
using Staffly.Componentes;

namespace Staffly
{
    partial class FrmHistorial
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel raiz;
        private TableLayoutPanel encabezado;
        private TableLayoutPanel filtros;
        private TableLayoutPanel contenido;
        private TableLayoutPanel lateral;
        private TableLayoutPanel pie;
        private TableLayoutPanel tablaLayout;
        private TableLayoutPanel tipos;
        private TableLayoutPanel usuarios;

        private FlowLayoutPanel barra;

        private RoundedPanel panelFiltros;
        private RoundedPanel panelTabla;
        private RoundedPanel panelTipos;
        private RoundedPanel panelUsuarios;

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblTotal;
        private Label lblPaginacion;
        private Label lblPagina;

        private Label lblIngresos;
        private Label lblActualizaciones;
        private Label lblEstados;
        private Label lblBusquedas;
        private Label lblSesiones;

        private Label lblBuscarFiltro;
        private Label lblAccionFiltro;
        private Label lblUsuarioFiltro;
        private Label lblFechaFiltro;
        private Label lblEspacio1;
        private Label lblEspacio2;

        private Label lblTodasActividades;
        private Label lblTituloTipos;
        private Label lblTituloUsuarios;
        private Label lblSinUsuarios;

        private TextBox txtBuscar;

        private ComboBox cmbAccion;
        private ComboBox cmbUsuario;
        private ComboBox cmbFecha;

        private RoundedButton btnBuscar;
        private RoundedButton btnLimpiar;
        private RoundedButton btnAnterior;
        private RoundedButton btnSiguiente;

        private TablaEstilizada dgvHistorial;

        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colAccion;
        private DataGridViewTextBoxColumn colDetalle;
        private DataGridViewButtonColumn colVerDetalle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            raiz = new TableLayoutPanel();
            encabezado = new TableLayoutPanel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            panelFiltros = new RoundedPanel();
            filtros = new TableLayoutPanel();
            lblBuscarFiltro = new Label();
            lblAccionFiltro = new Label();
            lblUsuarioFiltro = new Label();
            lblFechaFiltro = new Label();
            lblEspacio1 = new Label();
            lblEspacio2 = new Label();
            txtBuscar = new TextBox();
            cmbAccion = new ComboBox();
            cmbUsuario = new ComboBox();
            cmbFecha = new ComboBox();
            btnLimpiar = new RoundedButton();
            btnBuscar = new RoundedButton();
            contenido = new TableLayoutPanel();
            panelTabla = new RoundedPanel();
            tablaLayout = new TableLayoutPanel();
            barra = new FlowLayoutPanel();
            lblTodasActividades = new Label();
            lblTotal = new Label();
            dgvHistorial = new TablaEstilizada();
            colFecha = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();
            colAccion = new DataGridViewTextBoxColumn();
            colDetalle = new DataGridViewTextBoxColumn();
            colVerDetalle = new DataGridViewButtonColumn();
            pie = new TableLayoutPanel();
            lblPaginacion = new Label();
            btnAnterior = new RoundedButton();
            lblPagina = new Label();
            btnSiguiente = new RoundedButton();
            lateral = new TableLayoutPanel();
            panelTipos = new RoundedPanel();
            tipos = new TableLayoutPanel();
            lblTituloTipos = new Label();
            lblIngresos = new Label();
            lblActualizaciones = new Label();
            lblEstados = new Label();
            lblBusquedas = new Label();
            lblSesiones = new Label();
            panelUsuarios = new RoundedPanel();
            usuarios = new TableLayoutPanel();
            lblTituloUsuarios = new Label();
            lblSinUsuarios = new Label();
            raiz.SuspendLayout();
            encabezado.SuspendLayout();
            panelFiltros.SuspendLayout();
            filtros.SuspendLayout();
            contenido.SuspendLayout();
            panelTabla.SuspendLayout();
            tablaLayout.SuspendLayout();
            barra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            pie.SuspendLayout();
            lateral.SuspendLayout();
            panelTipos.SuspendLayout();
            tipos.SuspendLayout();
            panelUsuarios.SuspendLayout();
            usuarios.SuspendLayout();
            SuspendLayout();
            // 
            // raiz
            // 
            raiz.BackColor = Color.FromArgb(250, 249, 246);
            raiz.ColumnCount = 1;
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.Controls.Add(encabezado, 0, 0);
            raiz.Controls.Add(panelFiltros, 0, 1);
            raiz.Controls.Add(contenido, 0, 2);
            raiz.Dock = DockStyle.Fill;
            raiz.Location = new Point(0, 0);
            raiz.Margin = new Padding(0);
            raiz.Name = "raiz";
            raiz.Padding = new Padding(18, 16, 18, 16);
            raiz.RowCount = 3;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 106F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            raiz.Size = new Size(1364, 653);
            raiz.TabIndex = 0;
            // 
            // encabezado
            // 
            encabezado.ColumnCount = 1;
            encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            encabezado.Controls.Add(lblTitulo, 0, 0);
            encabezado.Controls.Add(lblSubtitulo, 0, 1);
            encabezado.Dock = DockStyle.Fill;
            encabezado.Location = new Point(18, 16);
            encabezado.Margin = new Padding(0);
            encabezado.Name = "encabezado";
            encabezado.RowCount = 2;
            encabezado.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            encabezado.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            encabezado.Size = new Size(1328, 70);
            encabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(43, 43, 43);
            lblTitulo.Location = new Point(3, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1322, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Historial de actividades";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Dock = DockStyle.Fill;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(110, 110, 110);
            lblSubtitulo.Location = new Point(3, 40);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(1322, 30);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registro de las acciones realizadas en el sistema";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelFiltros
            // 
            panelFiltros.BackColor = Color.Transparent;
            panelFiltros.BorderColor = Color.FromArgb(232, 228, 214);
            panelFiltros.Controls.Add(filtros);
            panelFiltros.Dock = DockStyle.Fill;
            panelFiltros.FillColor = Color.White;
            panelFiltros.Location = new Point(18, 86);
            panelFiltros.Margin = new Padding(0, 0, 0, 12);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Padding = new Padding(15);
            panelFiltros.Size = new Size(1328, 94);
            panelFiltros.TabIndex = 1;
            // 
            // filtros
            // 
            filtros.ColumnCount = 6;
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            filtros.Controls.Add(lblBuscarFiltro, 0, 0);
            filtros.Controls.Add(lblAccionFiltro, 1, 0);
            filtros.Controls.Add(lblUsuarioFiltro, 2, 0);
            filtros.Controls.Add(lblFechaFiltro, 3, 0);
            filtros.Controls.Add(lblEspacio1, 4, 0);
            filtros.Controls.Add(lblEspacio2, 5, 0);
            filtros.Controls.Add(txtBuscar, 0, 1);
            filtros.Controls.Add(cmbAccion, 1, 1);
            filtros.Controls.Add(cmbUsuario, 2, 1);
            filtros.Controls.Add(cmbFecha, 3, 1);
            filtros.Controls.Add(btnLimpiar, 4, 1);
            filtros.Controls.Add(btnBuscar, 5, 1);
            filtros.Dock = DockStyle.Fill;
            filtros.Location = new Point(15, 15);
            filtros.Margin = new Padding(0);
            filtros.Name = "filtros";
            filtros.RowCount = 2;
            filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            filtros.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            filtros.Size = new Size(1298, 64);
            filtros.TabIndex = 0;
            // 
            // lblBuscarFiltro
            // 
            lblBuscarFiltro.Dock = DockStyle.Fill;
            lblBuscarFiltro.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblBuscarFiltro.ForeColor = Color.FromArgb(43, 43, 43);
            lblBuscarFiltro.Location = new Point(3, 0);
            lblBuscarFiltro.Name = "lblBuscarFiltro";
            lblBuscarFiltro.Size = new Size(370, 22);
            lblBuscarFiltro.TabIndex = 0;
            lblBuscarFiltro.Text = "Buscar";
            lblBuscarFiltro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAccionFiltro
            // 
            lblAccionFiltro.Dock = DockStyle.Fill;
            lblAccionFiltro.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblAccionFiltro.ForeColor = Color.FromArgb(43, 43, 43);
            lblAccionFiltro.Location = new Point(379, 0);
            lblAccionFiltro.Name = "lblAccionFiltro";
            lblAccionFiltro.Size = new Size(201, 22);
            lblAccionFiltro.TabIndex = 1;
            lblAccionFiltro.Text = "Acción";
            lblAccionFiltro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUsuarioFiltro
            // 
            lblUsuarioFiltro.Dock = DockStyle.Fill;
            lblUsuarioFiltro.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblUsuarioFiltro.ForeColor = Color.FromArgb(43, 43, 43);
            lblUsuarioFiltro.Location = new Point(586, 0);
            lblUsuarioFiltro.Name = "lblUsuarioFiltro";
            lblUsuarioFiltro.Size = new Size(188, 22);
            lblUsuarioFiltro.TabIndex = 2;
            lblUsuarioFiltro.Text = "Usuario";
            lblUsuarioFiltro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFechaFiltro
            // 
            lblFechaFiltro.Dock = DockStyle.Fill;
            lblFechaFiltro.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblFechaFiltro.ForeColor = Color.FromArgb(43, 43, 43);
            lblFechaFiltro.Location = new Point(780, 0);
            lblFechaFiltro.Name = "lblFechaFiltro";
            lblFechaFiltro.Size = new Size(214, 22);
            lblFechaFiltro.TabIndex = 3;
            lblFechaFiltro.Text = "Fecha";
            lblFechaFiltro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEspacio1
            // 
            lblEspacio1.Dock = DockStyle.Fill;
            lblEspacio1.Location = new Point(1000, 0);
            lblEspacio1.Name = "lblEspacio1";
            lblEspacio1.Size = new Size(136, 22);
            lblEspacio1.TabIndex = 4;
            // 
            // lblEspacio2
            // 
            lblEspacio2.Dock = DockStyle.Fill;
            lblEspacio2.Location = new Point(1142, 0);
            lblEspacio2.Name = "lblEspacio2";
            lblEspacio2.Size = new Size(153, 22);
            lblEspacio2.TabIndex = 5;
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(4, 27);
            txtBuscar.Margin = new Padding(4, 5, 4, 5);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Usuario o detalle de la acción";
            txtBuscar.Size = new Size(368, 25);
            txtBuscar.TabIndex = 6;
            // 
            // cmbAccion
            // 
            cmbAccion.BackColor = Color.White;
            cmbAccion.Dock = DockStyle.Fill;
            cmbAccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccion.FlatStyle = FlatStyle.Flat;
            cmbAccion.Font = new Font("Segoe UI", 9F);
            cmbAccion.Items.AddRange(new object[] { "Todas", "Ingreso", "Actualización", "Cambio de estado", "Búsqueda", "Sesión" });
            cmbAccion.Location = new Point(380, 25);
            cmbAccion.Margin = new Padding(4, 3, 4, 3);
            cmbAccion.Name = "cmbAccion";
            cmbAccion.Size = new Size(199, 23);
            cmbAccion.TabIndex = 7;
            // 
            // cmbUsuario
            // 
            cmbUsuario.BackColor = Color.White;
            cmbUsuario.Dock = DockStyle.Fill;
            cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsuario.FlatStyle = FlatStyle.Flat;
            cmbUsuario.Font = new Font("Segoe UI", 9F);
            cmbUsuario.Items.AddRange(new object[] { "Todos" });
            cmbUsuario.Location = new Point(587, 25);
            cmbUsuario.Margin = new Padding(4, 3, 4, 3);
            cmbUsuario.Name = "cmbUsuario";
            cmbUsuario.Size = new Size(186, 23);
            cmbUsuario.TabIndex = 8;
            // 
            // cmbFecha
            // 
            cmbFecha.BackColor = Color.White;
            cmbFecha.Dock = DockStyle.Fill;
            cmbFecha.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFecha.FlatStyle = FlatStyle.Flat;
            cmbFecha.Font = new Font("Segoe UI", 9F);
            cmbFecha.Items.AddRange(new object[] { "Todas las fechas", "Últimas 24 horas", "Últimos 7 días", "Últimos 30 días" });
            cmbFecha.Location = new Point(781, 25);
            cmbFecha.Margin = new Padding(4, 3, 4, 3);
            cmbFecha.Name = "cmbFecha";
            cmbFecha.Size = new Size(212, 23);
            cmbFecha.TabIndex = 9;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.BorderColor = Color.FromArgb(232, 228, 214);
            btnLimpiar.BorderRadius = 22;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Dock = DockStyle.Fill;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(55, 55, 55);
            btnLimpiar.HoverBackColor = Color.FromArgb(245, 244, 240);
            btnLimpiar.Location = new Point(1001, 24);
            btnLimpiar.Margin = new Padding(4, 2, 4, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.PressedBackColor = Color.FromArgb(230, 228, 220);
            btnLimpiar.Size = new Size(134, 38);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(34, 34, 34);
            btnBuscar.BorderColor = Color.FromArgb(34, 34, 34);
            btnBuscar.BorderRadius = 22;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.Dock = DockStyle.Fill;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.HoverBackColor = Color.FromArgb(65, 65, 65);
            btnBuscar.Location = new Point(1143, 24);
            btnBuscar.Margin = new Padding(4, 2, 4, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.PressedBackColor = Color.FromArgb(20, 20, 20);
            btnBuscar.Size = new Size(151, 38);
            btnBuscar.TabIndex = 11;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // contenido
            // 
            contenido.ColumnCount = 2;
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            contenido.Controls.Add(panelTabla, 0, 0);
            contenido.Controls.Add(lateral, 1, 0);
            contenido.Dock = DockStyle.Fill;
            contenido.Location = new Point(18, 192);
            contenido.Margin = new Padding(0);
            contenido.Name = "contenido";
            contenido.RowCount = 1;
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contenido.Size = new Size(1328, 445);
            contenido.TabIndex = 2;
            // 
            // panelTabla
            // 
            panelTabla.BackColor = Color.Transparent;
            panelTabla.BorderColor = Color.FromArgb(232, 228, 214);
            panelTabla.Controls.Add(tablaLayout);
            panelTabla.Dock = DockStyle.Fill;
            panelTabla.FillColor = Color.White;
            panelTabla.Location = new Point(0, 0);
            panelTabla.Margin = new Padding(0, 0, 12, 0);
            panelTabla.Name = "panelTabla";
            panelTabla.Padding = new Padding(15);
            panelTabla.Size = new Size(984, 445);
            panelTabla.TabIndex = 0;
            // 
            // tablaLayout
            // 
            tablaLayout.ColumnCount = 1;
            tablaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaLayout.Controls.Add(barra, 0, 0);
            tablaLayout.Controls.Add(dgvHistorial, 0, 1);
            tablaLayout.Controls.Add(pie, 0, 2);
            tablaLayout.Dock = DockStyle.Fill;
            tablaLayout.Location = new Point(15, 15);
            tablaLayout.Margin = new Padding(0);
            tablaLayout.Name = "tablaLayout";
            tablaLayout.RowCount = 3;
            tablaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tablaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tablaLayout.Size = new Size(954, 415);
            tablaLayout.TabIndex = 0;
            // 
            // barra
            // 
            barra.Controls.Add(lblTodasActividades);
            barra.Controls.Add(lblTotal);
            barra.Dock = DockStyle.Fill;
            barra.Location = new Point(0, 0);
            barra.Margin = new Padding(0);
            barra.Name = "barra";
            barra.Size = new Size(954, 48);
            barra.TabIndex = 0;
            barra.WrapContents = false;
            // 
            // lblTodasActividades
            // 
            lblTodasActividades.AutoSize = true;
            lblTodasActividades.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTodasActividades.ForeColor = Color.FromArgb(43, 43, 43);
            lblTodasActividades.Location = new Point(4, 8);
            lblTodasActividades.Margin = new Padding(4, 8, 14, 4);
            lblTodasActividades.Name = "lblTodasActividades";
            lblTodasActividades.Size = new Size(155, 20);
            lblTodasActividades.TabIndex = 0;
            lblTodasActividades.Text = "Todas las actividades";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(190, 124, 14);
            lblTotal.Location = new Point(173, 8);
            lblTotal.Margin = new Padding(0, 8, 0, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(18, 20);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "0";
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.BackgroundColor = Color.White;
            dgvHistorial.BorderStyle = BorderStyle.None;
            dgvHistorial.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistorial.ColorBordeTarjeta = Color.FromArgb(235, 233, 225);
            dgvHistorial.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(90, 90, 90);
            dataGridViewCellStyle1.Padding = new Padding(12, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(100, 100, 100);
            dgvHistorial.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHistorial.ColumnHeadersHeight = 42;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHistorial.Columns.AddRange(new DataGridViewColumn[] { colFecha, colUsuario, colAccion, colDetalle, colVerDetalle });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.Padding = new Padding(12, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(249, 248, 244);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHistorial.DefaultCellStyle = dataGridViewCellStyle2;
            dgvHistorial.Dock = DockStyle.Fill;
            dgvHistorial.EnableHeadersVisualStyles = false;
            dgvHistorial.GridColor = Color.FromArgb(232, 228, 214);
            dgvHistorial.Location = new Point(3, 51);
            dgvHistorial.MultiSelect = false;
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.RowTemplate.Height = 42;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(948, 315);
            dgvHistorial.TabIndex = 1;
            // 
            // colFecha
            // 
            colFecha.FillWeight = 18F;
            colFecha.HeaderText = "Fecha y hora";
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            // 
            // colUsuario
            // 
            colUsuario.FillWeight = 16F;
            colUsuario.HeaderText = "Usuario";
            colUsuario.Name = "colUsuario";
            colUsuario.ReadOnly = true;
            // 
            // colAccion
            // 
            colAccion.FillWeight = 18F;
            colAccion.HeaderText = "Acción";
            colAccion.Name = "colAccion";
            colAccion.ReadOnly = true;
            // 
            // colDetalle
            // 
            colDetalle.FillWeight = 35F;
            colDetalle.HeaderText = "Detalle";
            colDetalle.Name = "colDetalle";
            colDetalle.ReadOnly = true;
            // 
            // colVerDetalle
            // 
            colVerDetalle.FillWeight = 13F;
            colVerDetalle.FlatStyle = FlatStyle.Flat;
            colVerDetalle.HeaderText = "";
            colVerDetalle.Name = "colVerDetalle";
            colVerDetalle.ReadOnly = true;
            colVerDetalle.Text = "Ver detalle";
            colVerDetalle.UseColumnTextForButtonValue = true;
            // 
            // pie
            // 
            pie.ColumnCount = 4;
            pie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pie.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            pie.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            pie.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            pie.Controls.Add(lblPaginacion, 0, 0);
            pie.Controls.Add(btnAnterior, 1, 0);
            pie.Controls.Add(lblPagina, 2, 0);
            pie.Controls.Add(btnSiguiente, 3, 0);
            pie.Dock = DockStyle.Fill;
            pie.Location = new Point(0, 369);
            pie.Margin = new Padding(0);
            pie.Name = "pie";
            pie.RowCount = 1;
            pie.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pie.Size = new Size(954, 46);
            pie.TabIndex = 2;
            // 
            // lblPaginacion
            // 
            lblPaginacion.Dock = DockStyle.Fill;
            lblPaginacion.Font = new Font("Segoe UI", 9F);
            lblPaginacion.ForeColor = Color.FromArgb(120, 120, 120);
            lblPaginacion.Location = new Point(3, 0);
            lblPaginacion.Name = "lblPaginacion";
            lblPaginacion.Size = new Size(826, 46);
            lblPaginacion.TabIndex = 0;
            lblPaginacion.Text = "Sin actividades";
            lblPaginacion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAnterior
            // 
            btnAnterior.BackColor = Color.White;
            btnAnterior.BorderColor = Color.FromArgb(232, 228, 214);
            btnAnterior.BorderRadius = 20;
            btnAnterior.Cursor = Cursors.Hand;
            btnAnterior.Dock = DockStyle.Fill;
            btnAnterior.FlatStyle = FlatStyle.Flat;
            btnAnterior.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAnterior.ForeColor = Color.FromArgb(55, 55, 55);
            btnAnterior.HoverBackColor = Color.FromArgb(245, 244, 240);
            btnAnterior.Location = new Point(836, 2);
            btnAnterior.Margin = new Padding(4, 2, 4, 2);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.PressedBackColor = Color.FromArgb(230, 228, 220);
            btnAnterior.Size = new Size(34, 42);
            btnAnterior.TabIndex = 1;
            btnAnterior.Text = "‹";
            btnAnterior.UseVisualStyleBackColor = false;
            // 
            // lblPagina
            // 
            lblPagina.Dock = DockStyle.Fill;
            lblPagina.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPagina.Location = new Point(877, 0);
            lblPagina.Name = "lblPagina";
            lblPagina.Size = new Size(32, 46);
            lblPagina.TabIndex = 2;
            lblPagina.Text = "1";
            lblPagina.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSiguiente
            // 
            btnSiguiente.BackColor = Color.White;
            btnSiguiente.BorderColor = Color.FromArgb(232, 228, 214);
            btnSiguiente.BorderRadius = 20;
            btnSiguiente.Cursor = Cursors.Hand;
            btnSiguiente.Dock = DockStyle.Fill;
            btnSiguiente.FlatStyle = FlatStyle.Flat;
            btnSiguiente.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSiguiente.ForeColor = Color.FromArgb(55, 55, 55);
            btnSiguiente.HoverBackColor = Color.FromArgb(245, 244, 240);
            btnSiguiente.Location = new Point(916, 2);
            btnSiguiente.Margin = new Padding(4, 2, 4, 2);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.PressedBackColor = Color.FromArgb(230, 228, 220);
            btnSiguiente.Size = new Size(34, 42);
            btnSiguiente.TabIndex = 3;
            btnSiguiente.Text = "›";
            btnSiguiente.UseVisualStyleBackColor = false;
            // 
            // lateral
            // 
            lateral.ColumnCount = 1;
            lateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            lateral.Controls.Add(panelTipos, 0, 0);
            lateral.Controls.Add(panelUsuarios, 0, 1);
            lateral.Dock = DockStyle.Fill;
            lateral.Location = new Point(996, 0);
            lateral.Margin = new Padding(0);
            lateral.Name = "lateral";
            lateral.RowCount = 2;
            lateral.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            lateral.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            lateral.Size = new Size(332, 445);
            lateral.TabIndex = 1;
            // 
            // panelTipos
            // 
            panelTipos.BackColor = Color.Transparent;
            panelTipos.BorderColor = Color.FromArgb(232, 228, 214);
            panelTipos.Controls.Add(tipos);
            panelTipos.Dock = DockStyle.Fill;
            panelTipos.FillColor = Color.White;
            panelTipos.Location = new Point(0, 0);
            panelTipos.Margin = new Padding(0, 0, 0, 8);
            panelTipos.Name = "panelTipos";
            panelTipos.Padding = new Padding(15);
            panelTipos.Size = new Size(332, 223);
            panelTipos.TabIndex = 0;
            // 
            // tipos
            // 
            tipos.ColumnCount = 1;
            tipos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tipos.Controls.Add(lblTituloTipos, 0, 0);
            tipos.Controls.Add(lblIngresos, 0, 1);
            tipos.Controls.Add(lblActualizaciones, 0, 2);
            tipos.Controls.Add(lblEstados, 0, 3);
            tipos.Controls.Add(lblBusquedas, 0, 4);
            tipos.Controls.Add(lblSesiones, 0, 5);
            tipos.Dock = DockStyle.Fill;
            tipos.Location = new Point(15, 15);
            tipos.Margin = new Padding(0);
            tipos.Name = "tipos";
            tipos.RowCount = 6;
            tipos.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tipos.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tipos.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tipos.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tipos.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tipos.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tipos.Size = new Size(302, 193);
            tipos.TabIndex = 0;
            // 
            // lblTituloTipos
            // 
            lblTituloTipos.Dock = DockStyle.Fill;
            lblTituloTipos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloTipos.ForeColor = Color.FromArgb(43, 43, 43);
            lblTituloTipos.Location = new Point(3, 0);
            lblTituloTipos.Name = "lblTituloTipos";
            lblTituloTipos.Size = new Size(296, 36);
            lblTituloTipos.TabIndex = 0;
            lblTituloTipos.Text = "Acciones por tipo";
            lblTituloTipos.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIngresos
            // 
            lblIngresos.Dock = DockStyle.Fill;
            lblIngresos.Font = new Font("Segoe UI", 9F);
            lblIngresos.ForeColor = Color.FromArgb(43, 43, 43);
            lblIngresos.Location = new Point(3, 36);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Size = new Size(296, 31);
            lblIngresos.TabIndex = 1;
            lblIngresos.Text = "Ingresos                         0";
            lblIngresos.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblActualizaciones
            // 
            lblActualizaciones.Dock = DockStyle.Fill;
            lblActualizaciones.Font = new Font("Segoe UI", 9F);
            lblActualizaciones.ForeColor = Color.FromArgb(43, 43, 43);
            lblActualizaciones.Location = new Point(3, 67);
            lblActualizaciones.Name = "lblActualizaciones";
            lblActualizaciones.Size = new Size(296, 31);
            lblActualizaciones.TabIndex = 2;
            lblActualizaciones.Text = "Actualizaciones             0";
            lblActualizaciones.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstados
            // 
            lblEstados.Dock = DockStyle.Fill;
            lblEstados.Font = new Font("Segoe UI", 9F);
            lblEstados.ForeColor = Color.FromArgb(43, 43, 43);
            lblEstados.Location = new Point(3, 98);
            lblEstados.Name = "lblEstados";
            lblEstados.Size = new Size(296, 31);
            lblEstados.TabIndex = 3;
            lblEstados.Text = "Cambios de estado          0";
            lblEstados.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBusquedas
            // 
            lblBusquedas.Dock = DockStyle.Fill;
            lblBusquedas.Font = new Font("Segoe UI", 9F);
            lblBusquedas.ForeColor = Color.FromArgb(43, 43, 43);
            lblBusquedas.Location = new Point(3, 129);
            lblBusquedas.Name = "lblBusquedas";
            lblBusquedas.Size = new Size(296, 31);
            lblBusquedas.TabIndex = 4;
            lblBusquedas.Text = "Búsquedas                      0";
            lblBusquedas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSesiones
            // 
            lblSesiones.Dock = DockStyle.Fill;
            lblSesiones.Font = new Font("Segoe UI", 9F);
            lblSesiones.ForeColor = Color.FromArgb(43, 43, 43);
            lblSesiones.Location = new Point(3, 160);
            lblSesiones.Name = "lblSesiones";
            lblSesiones.Size = new Size(296, 33);
            lblSesiones.TabIndex = 5;
            lblSesiones.Text = "Sesiones                          0";
            lblSesiones.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelUsuarios
            // 
            panelUsuarios.BackColor = Color.Transparent;
            panelUsuarios.BorderColor = Color.FromArgb(232, 228, 214);
            panelUsuarios.Controls.Add(usuarios);
            panelUsuarios.Dock = DockStyle.Fill;
            panelUsuarios.FillColor = Color.White;
            panelUsuarios.Location = new Point(0, 239);
            panelUsuarios.Margin = new Padding(0, 8, 0, 0);
            panelUsuarios.Name = "panelUsuarios";
            panelUsuarios.Padding = new Padding(15);
            panelUsuarios.Size = new Size(332, 206);
            panelUsuarios.TabIndex = 1;
            // 
            // usuarios
            // 
            usuarios.ColumnCount = 1;
            usuarios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            usuarios.Controls.Add(lblTituloUsuarios, 0, 0);
            usuarios.Controls.Add(lblSinUsuarios, 0, 1);
            usuarios.Dock = DockStyle.Fill;
            usuarios.Location = new Point(15, 15);
            usuarios.Margin = new Padding(0);
            usuarios.Name = "usuarios";
            usuarios.RowCount = 2;
            usuarios.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            usuarios.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            usuarios.Size = new Size(302, 176);
            usuarios.TabIndex = 0;
            // 
            // lblTituloUsuarios
            // 
            lblTituloUsuarios.Dock = DockStyle.Fill;
            lblTituloUsuarios.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloUsuarios.ForeColor = Color.FromArgb(43, 43, 43);
            lblTituloUsuarios.Location = new Point(3, 0);
            lblTituloUsuarios.Name = "lblTituloUsuarios";
            lblTituloUsuarios.Size = new Size(296, 38);
            lblTituloUsuarios.TabIndex = 0;
            lblTituloUsuarios.Text = "Usuarios más activos";
            lblTituloUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSinUsuarios
            // 
            lblSinUsuarios.Dock = DockStyle.Fill;
            lblSinUsuarios.Font = new Font("Segoe UI", 9F);
            lblSinUsuarios.ForeColor = Color.FromArgb(120, 120, 120);
            lblSinUsuarios.Location = new Point(3, 38);
            lblSinUsuarios.Name = "lblSinUsuarios";
            lblSinUsuarios.Size = new Size(296, 138);
            lblSinUsuarios.TabIndex = 1;
            lblSinUsuarios.Text = "Se mostrarán al conectar los datos del historial.";
            lblSinUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmHistorial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 249, 246);
            ClientSize = new Size(1364, 653);
            Controls.Add(raiz);
            Font = new Font("Segoe UI", 9F);
            Name = "FrmHistorial";
            Text = "Historial de actividades";
            raiz.ResumeLayout(false);
            encabezado.ResumeLayout(false);
            panelFiltros.ResumeLayout(false);
            filtros.ResumeLayout(false);
            filtros.PerformLayout();
            contenido.ResumeLayout(false);
            panelTabla.ResumeLayout(false);
            tablaLayout.ResumeLayout(false);
            barra.ResumeLayout(false);
            barra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            pie.ResumeLayout(false);
            lateral.ResumeLayout(false);
            panelTipos.ResumeLayout(false);
            tipos.ResumeLayout(false);
            panelUsuarios.ResumeLayout(false);
            usuarios.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
