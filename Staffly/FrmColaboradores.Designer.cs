namespace Staffly
{
    partial class FrmColaboradores
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            dgvColaboradores = new Staffly.Componentes.TablaEstilizada();
            roundedPanel1 = new Staffly.Componentes.RoundedPanel();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            customComboBox2 = new Staffly.Componentes.CustomComboBox();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            roundedButton1 = new Staffly.Componentes.RoundedButton();
            btnBuscar = new Staffly.Componentes.RoundedButton();
            txtBuscar = new Staffly.Componentes.CustomTextBox();
            cmbDepartamento = new Staffly.Componentes.CustomComboBox();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            btnGenerarPdf = new Staffly.Componentes.RoundedButton();
            btnEliminar = new Staffly.Componentes.RoundedButton();
            roundedButton2 = new Staffly.Componentes.RoundedButton();
            btnActualizar = new Staffly.Componentes.RoundedButton();
            dashboardDonutChart1 = new Staffly.Componentes.DashboardDonutChart();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).BeginInit();
            roundedPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = System.Drawing.Color.WhiteSmoke;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(dgvColaboradores, 0, 2);
            tableLayoutPanel1.Controls.Add(roundedPanel1, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel4, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel5, 1, 3);
            tableLayoutPanel1.Controls.Add(dashboardDonutChart1, 1, 2);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(18, 17, 18, 17);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 69F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 121F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 69.93007F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.06993F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1364, 653);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvColaboradores
            // 
            dgvColaboradores.AllowUserToAddRows = false;
            dgvColaboradores.AllowUserToDeleteRows = false;
            dgvColaboradores.AllowUserToResizeRows = false;
            dgvColaboradores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvColaboradores.BackgroundColor = System.Drawing.Color.White;
            dgvColaboradores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvColaboradores.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvColaboradores.ColorBordeTarjeta = System.Drawing.Color.FromArgb(235, 233, 225);
            dgvColaboradores.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            dgvColaboradores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvColaboradores.ColumnHeadersHeight = 44;
            dgvColaboradores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(249, 248, 244);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvColaboradores.DefaultCellStyle = dataGridViewCellStyle2;
            dgvColaboradores.EnableHeadersVisualStyles = false;
            dgvColaboradores.GridColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dgvColaboradores.Location = new System.Drawing.Point(18, 222);
            dgvColaboradores.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            dgvColaboradores.MultiSelect = false;
            dgvColaboradores.Name = "dgvColaboradores";
            dgvColaboradores.ReadOnly = true;
            dgvColaboradores.RowHeadersVisible = false;
            tableLayoutPanel1.SetRowSpan(dgvColaboradores, 2);
            dgvColaboradores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvColaboradores.Size = new System.Drawing.Size(996, 414);
            dgvColaboradores.TabIndex = 6;
            dgvColaboradores.CellClick += dgvColaboradores_CellClick;
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = System.Drawing.Color.Transparent;
            roundedPanel1.BorderColor = System.Drawing.Color.FromArgb(232, 228, 214);
            tableLayoutPanel1.SetColumnSpan(roundedPanel1, 2);
            roundedPanel1.Controls.Add(tableLayoutPanel2);
            roundedPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            roundedPanel1.FillColor = System.Drawing.Color.White;
            roundedPanel1.Location = new System.Drawing.Point(18, 98);
            roundedPanel1.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new System.Windows.Forms.Padding(18, 17, 18, 17);
            roundedPanel1.Size = new System.Drawing.Size(1328, 109);
            roundedPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 5;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.69316F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.86678F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.1950474F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.5510836F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.597524F));
            tableLayoutPanel2.Controls.Add(customComboBox2, 2, 1);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label2, 1, 0);
            tableLayoutPanel2.Controls.Add(label3, 2, 0);
            tableLayoutPanel2.Controls.Add(roundedButton1, 3, 1);
            tableLayoutPanel2.Controls.Add(btnBuscar, 4, 1);
            tableLayoutPanel2.Controls.Add(txtBuscar, 0, 1);
            tableLayoutPanel2.Controls.Add(cmbDepartamento, 1, 1);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(18, 17);
            tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            tableLayoutPanel2.Size = new System.Drawing.Size(1292, 75);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // customComboBox2
            // 
            customComboBox2.BackColor = System.Drawing.Color.Transparent;
            customComboBox2.BackColorFocus = System.Drawing.Color.FromArgb(254, 252, 243);
            customComboBox2.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            customComboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            customComboBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            customComboBox2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            customComboBox2.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            customComboBox2.GlowSize = 3;
            customComboBox2.ItemHoverColor = System.Drawing.Color.FromArgb(253, 240, 210);
            customComboBox2.ItemSelectedColor = System.Drawing.Color.FromArgb(250, 238, 205);
            customComboBox2.Location = new System.Drawing.Point(734, 29);
            customComboBox2.Margin = new System.Windows.Forms.Padding(4, 3, 0, 3);
            customComboBox2.MaxDropDownItems = 8;
            customComboBox2.MenuBackColor = System.Drawing.Color.FromArgb(255, 251, 240);
            customComboBox2.MenuBorderColor = System.Drawing.Color.FromArgb(242, 175, 45);
            customComboBox2.Name = "customComboBox2";
            customComboBox2.PlaceholderText = "Seleccione una opción";
            customComboBox2.ReadOnly = false;
            customComboBox2.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            customComboBox2.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            customComboBox2.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            customComboBox2.Size = new System.Drawing.Size(244, 43);
            customComboBox2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(4, 0);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(42, 15);
            label1.TabIndex = 3;
            label1.Text = "Buscar";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(491, 0);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(83, 15);
            label2.TabIndex = 4;
            label2.Text = "Departamento";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(734, 0);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(42, 15);
            label3.TabIndex = 5;
            label3.Text = "Estado";
            // 
            // roundedButton1
            // 
            roundedButton1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            roundedButton1.BackColor = System.Drawing.Color.White;
            roundedButton1.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            roundedButton1.BorderRadius = 25;
            roundedButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            roundedButton1.FlatAppearance.BorderSize = 0;
            roundedButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            roundedButton1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            roundedButton1.ForeColor = System.Drawing.Color.FromArgb(170, 170, 170);
            roundedButton1.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            roundedButton1.Location = new System.Drawing.Point(1041, 29);
            roundedButton1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            roundedButton1.Name = "roundedButton1";
            roundedButton1.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            roundedButton1.Size = new System.Drawing.Size(121, 43);
            roundedButton1.TabIndex = 6;
            roundedButton1.Text = "Limpiar filtros";
            roundedButton1.UseVisualStyleBackColor = false;
            roundedButton1.Click += roundedButton1_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnBuscar.BackColor = System.Drawing.Color.Black;
            btnBuscar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnBuscar.BorderRadius = 25;
            btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBuscar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = System.Drawing.Color.White;
            btnBuscar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnBuscar.Location = new System.Drawing.Point(1171, 29);
            btnBuscar.Margin = new System.Windows.Forms.Padding(4, 3, 0, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnBuscar.Size = new System.Drawing.Size(121, 43);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = System.Drawing.Color.Transparent;
            txtBuscar.BackColorFocus = System.Drawing.Color.White;
            txtBuscar.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtBuscar.Dock = System.Windows.Forms.DockStyle.Fill;
            txtBuscar.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtBuscar.GlowSize = 3;
            txtBuscar.InputMask = "";
            txtBuscar.Location = new System.Drawing.Point(3, 29);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Por ejemplo trabajo en equipo";
            txtBuscar.ReadOnly = false;
            txtBuscar.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtBuscar.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtBuscar.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtBuscar.Size = new System.Drawing.Size(481, 43);
            txtBuscar.TabIndex = 8;
            txtBuscar.UseSystemPasswordChar = false;
            // 
            // cmbDepartamento
            // 
            cmbDepartamento.BackColor = System.Drawing.Color.Transparent;
            cmbDepartamento.BackColorFocus = System.Drawing.Color.White;
            cmbDepartamento.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbDepartamento.Dock = System.Windows.Forms.DockStyle.Fill;
            cmbDepartamento.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cmbDepartamento.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbDepartamento.GlowSize = 3;
            cmbDepartamento.ItemHoverColor = System.Drawing.Color.FromArgb(253, 240, 210);
            cmbDepartamento.ItemSelectedColor = System.Drawing.Color.FromArgb(250, 238, 205);
            cmbDepartamento.Location = new System.Drawing.Point(490, 29);
            cmbDepartamento.MaxDropDownItems = 8;
            cmbDepartamento.MenuBackColor = System.Drawing.Color.FromArgb(255, 251, 240);
            cmbDepartamento.MenuBorderColor = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbDepartamento.Name = "cmbDepartamento";
            cmbDepartamento.PlaceholderText = "Seleccione una opción";
            cmbDepartamento.ReadOnly = false;
            cmbDepartamento.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            cmbDepartamento.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            cmbDepartamento.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            cmbDepartamento.Size = new System.Drawing.Size(237, 43);
            cmbDepartamento.TabIndex = 9;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(label4, 0, 1);
            tableLayoutPanel3.Controls.Add(label5, 0, 0);
            tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(22, 20);
            tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new System.Drawing.Size(988, 63);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            label4.Location = new System.Drawing.Point(4, 31);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(292, 17);
            label4.TabIndex = 0;
            label4.Text = "Consulta, actualiza y administra las hojas de vida";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            label5.Location = new System.Drawing.Point(4, 0);
            label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(168, 31);
            label5.TabIndex = 1;
            label5.Text = "Colaboradores";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43.82716F));
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56.17284F));
            tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel4.Location = new System.Drawing.Point(1018, 20);
            tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            tableLayoutPanel4.Size = new System.Drawing.Size(324, 63);
            tableLayoutPanel4.TabIndex = 5;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(btnGenerarPdf, 1, 1);
            tableLayoutPanel5.Controls.Add(btnEliminar, 0, 1);
            tableLayoutPanel5.Controls.Add(roundedButton2, 0, 0);
            tableLayoutPanel5.Controls.Add(btnActualizar, 1, 0);
            tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel5.Location = new System.Drawing.Point(1029, 522);
            tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(15, 15, 0, 0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new System.Drawing.Size(317, 114);
            tableLayoutPanel5.TabIndex = 7;
            // 
            // btnGenerarPdf
            // 
            btnGenerarPdf.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnGenerarPdf.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnGenerarPdf.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnGenerarPdf.BorderRadius = 25;
            btnGenerarPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGenerarPdf.FlatAppearance.BorderSize = 0;
            btnGenerarPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGenerarPdf.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnGenerarPdf.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnGenerarPdf.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnGenerarPdf.Location = new System.Drawing.Point(162, 69);
            btnGenerarPdf.Margin = new System.Windows.Forms.Padding(4, 3, 4, 0);
            btnGenerarPdf.Name = "btnGenerarPdf";
            btnGenerarPdf.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnGenerarPdf.Size = new System.Drawing.Size(150, 45);
            btnGenerarPdf.TabIndex = 3;
            btnGenerarPdf.Text = "Generar pdf";
            btnGenerarPdf.UseVisualStyleBackColor = false;
            btnGenerarPdf.Click += btnGenerarPdf_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnEliminar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnEliminar.BorderRadius = 25;
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnEliminar.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnEliminar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnEliminar.Location = new System.Drawing.Point(4, 69);
            btnEliminar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 0);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnEliminar.Size = new System.Drawing.Size(150, 45);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // roundedButton2
            // 
            roundedButton2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            roundedButton2.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            roundedButton2.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            roundedButton2.BorderRadius = 25;
            roundedButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            roundedButton2.FlatAppearance.BorderSize = 0;
            roundedButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            roundedButton2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            roundedButton2.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            roundedButton2.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            roundedButton2.Location = new System.Drawing.Point(4, 9);
            roundedButton2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            roundedButton2.Name = "roundedButton2";
            roundedButton2.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            roundedButton2.Size = new System.Drawing.Size(150, 45);
            roundedButton2.TabIndex = 1;
            roundedButton2.Text = "Agregar";
            roundedButton2.UseVisualStyleBackColor = false;
            roundedButton2.Click += roundedButton2_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnActualizar.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnActualizar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnActualizar.BorderRadius = 25;
            btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnActualizar.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnActualizar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnActualizar.Location = new System.Drawing.Point(162, 9);
            btnActualizar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnActualizar.Size = new System.Drawing.Size(151, 45);
            btnActualizar.TabIndex = 0;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // dashboardDonutChart1
            // 
            dashboardDonutChart1.BackColor = System.Drawing.Color.Transparent;
            dashboardDonutChart1.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dashboardDonutChart1.BottomDescription = "descripción inferior";
            dashboardDonutChart1.CenterSubtext = "subtexto";
            dashboardDonutChart1.ColorActive = System.Drawing.Color.FromArgb(242, 175, 45);
            dashboardDonutChart1.ColorRest = System.Drawing.Color.FromArgb(242, 241, 236);
            dashboardDonutChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardDonutChart1.FillColor = System.Drawing.Color.FromArgb(254, 253, 250);
            dashboardDonutChart1.Location = new System.Drawing.Point(1029, 222);
            dashboardDonutChart1.MainTitle = "Título del Gráfico";
            dashboardDonutChart1.Margin = new System.Windows.Forms.Padding(15, 15, 0, 0);
            dashboardDonutChart1.Name = "dashboardDonutChart1";
            dashboardDonutChart1.Series1Label = "Serie 1";
            dashboardDonutChart1.Series2Label = "Serie 2";
            dashboardDonutChart1.Size = new System.Drawing.Size(317, 285);
            dashboardDonutChart1.TabIndex = 8;
            dashboardDonutChart1.ValueActive = 0;
            dashboardDonutChart1.ValueRest = 0;
            // 
            // FrmColaboradores
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1364, 653);
            Controls.Add(tableLayoutPanel1);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "FrmColaboradores";
            Text = "FrmColaboradores";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).EndInit();
            roundedPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Componentes.RoundedPanel roundedPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private Componentes.CustomComboBox customComboBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Componentes.RoundedButton roundedButton1;
        private Componentes.RoundedButton btnBuscar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private Componentes.RoundedButton btnActualizar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private Componentes.CustomTextBox txtBuscar;
        private Componentes.TablaEstilizada dgvColaboradores;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private Componentes.RoundedButton btnGenerarPdf;
        private Componentes.RoundedButton btnEliminar;
        private Componentes.RoundedButton roundedButton2;
        private Componentes.CustomComboBox cmbDepartamento;
        private Componentes.DashboardDonutChart dashboardDonutChart1;
    }
}