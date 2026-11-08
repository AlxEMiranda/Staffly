using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Staffly
{
    partial class FrmUsuarios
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvUsuarios = new Staffly.Componentes.TablaEstilizada();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            roundedPanel1 = new Staffly.Componentes.RoundedPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            cmbEstado = new Staffly.Componentes.CustomComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnLimpiar = new Staffly.Componentes.RoundedButton();
            btnBuscar = new Staffly.Componentes.RoundedButton();
            txtBuscar = new Staffly.Componentes.CustomTextBox();
            cmbRol = new Staffly.Componentes.CustomComboBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            label4 = new Label();
            label5 = new Label();
            customProgressCard1 = new Staffly.Componentes.CustomProgressCard();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            btnRestablecer = new Staffly.Componentes.RoundedButton();
            btnEliminar = new Staffly.Componentes.RoundedButton();
            btnAgregar = new Staffly.Componentes.RoundedButton();
            btnActualizar = new Staffly.Componentes.RoundedButton();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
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
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(dgvUsuarios, 0, 2);
            tableLayoutPanel1.Controls.Add(roundedPanel1, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel1.Controls.Add(customProgressCard1, 1, 2);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel4, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel5, 1, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(18, 17, 18, 17);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 121F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 65.26807F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 34.7319336F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1364, 653);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AllowUserToResizeRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = System.Drawing.Color.White;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsuarios.ColorBordeTarjeta = System.Drawing.Color.FromArgb(235, 233, 225);
            dgvUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.Padding = new Padding(12, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            dgvUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUsuarios.ColumnHeadersHeight = 44;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.Padding = new Padding(12, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(249, 248, 244);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvUsuarios.DefaultCellStyle = dataGridViewCellStyle2;
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.GridColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dgvUsuarios.Location = new System.Drawing.Point(18, 222);
            dgvUsuarios.Margin = new Padding(0, 15, 0, 0);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            tableLayoutPanel1.SetRowSpan(dgvUsuarios, 2);
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new System.Drawing.Size(996, 414);
            dgvUsuarios.TabIndex = 6;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = System.Drawing.Color.Transparent;
            roundedPanel1.BorderColor = System.Drawing.Color.FromArgb(232, 228, 214);
            tableLayoutPanel1.SetColumnSpan(roundedPanel1, 2);
            roundedPanel1.Controls.Add(tableLayoutPanel2);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.FillColor = System.Drawing.Color.White;
            roundedPanel1.Location = new System.Drawing.Point(18, 98);
            roundedPanel1.Margin = new Padding(0, 12, 0, 0);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new Padding(18, 17, 18, 17);
            roundedPanel1.Size = new System.Drawing.Size(1328, 109);
            roundedPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 5;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37.69316F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.86678F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19.1950474F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.5510836F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.597524F));
            tableLayoutPanel2.Controls.Add(cmbEstado, 2, 1);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label2, 1, 0);
            tableLayoutPanel2.Controls.Add(label3, 2, 0);
            tableLayoutPanel2.Controls.Add(btnLimpiar, 3, 1);
            tableLayoutPanel2.Controls.Add(btnBuscar, 4, 1);
            tableLayoutPanel2.Controls.Add(txtBuscar, 0, 1);
            tableLayoutPanel2.Controls.Add(cmbRol, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(18, 17);
            tableLayoutPanel2.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            tableLayoutPanel2.Size = new System.Drawing.Size(1292, 75);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = System.Drawing.Color.Transparent;
            cmbEstado.BackColorFocus = System.Drawing.Color.FromArgb(254, 252, 243);
            cmbEstado.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbEstado.Cursor = Cursors.Hand;
            cmbEstado.Dock = DockStyle.Fill;
            cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cmbEstado.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbEstado.GlowSize = 3;
            cmbEstado.ItemHoverColor = System.Drawing.Color.FromArgb(253, 240, 210);
            cmbEstado.ItemSelectedColor = System.Drawing.Color.FromArgb(250, 238, 205);
            cmbEstado.Location = new System.Drawing.Point(734, 29);
            cmbEstado.Margin = new Padding(4, 3, 0, 3);
            cmbEstado.MaxDropDownItems = 8;
            cmbEstado.MenuBackColor = System.Drawing.Color.FromArgb(255, 251, 240);
            cmbEstado.MenuBorderColor = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.PlaceholderText = "Seleccione una opción";
            cmbEstado.ReadOnly = false;
            cmbEstado.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            cmbEstado.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            cmbEstado.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            cmbEstado.Size = new System.Drawing.Size(244, 43);
            cmbEstado.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(4, 0);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(42, 15);
            label1.TabIndex = 3;
            label1.Text = "Buscar";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(491, 0);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(24, 15);
            label2.TabIndex = 4;
            label2.Text = "Rol";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(734, 0);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(42, 15);
            label3.TabIndex = 5;
            label3.Text = "Estado";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimpiar.BackColor = System.Drawing.Color.White;
            btnLimpiar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnLimpiar.BorderRadius = 25;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(170, 170, 170);
            btnLimpiar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnLimpiar.Location = new System.Drawing.Point(1041, 29);
            btnLimpiar.Margin = new Padding(4, 3, 4, 3);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnLimpiar.Size = new System.Drawing.Size(121, 43);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar filtros";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuscar.BackColor = System.Drawing.Color.Black;
            btnBuscar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnBuscar.BorderRadius = 25;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = System.Drawing.Color.White;
            btnBuscar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnBuscar.Location = new System.Drawing.Point(1171, 29);
            btnBuscar.Margin = new Padding(4, 3, 0, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnBuscar.Size = new System.Drawing.Size(121, 43);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = System.Drawing.Color.Transparent;
            txtBuscar.BackColorFocus = System.Drawing.Color.White;
            txtBuscar.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtBuscar.GlowSize = 3;
            txtBuscar.InputMask = "";
            txtBuscar.Location = new System.Drawing.Point(3, 29);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por usuario o colaborador";
            txtBuscar.ReadOnly = false;
            txtBuscar.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtBuscar.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtBuscar.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtBuscar.Size = new System.Drawing.Size(481, 43);
            txtBuscar.TabIndex = 8;
            txtBuscar.UseSystemPasswordChar = false;
            // 
            // cmbRol
            // 
            cmbRol.BackColor = System.Drawing.Color.Transparent;
            cmbRol.BackColorFocus = System.Drawing.Color.White;
            cmbRol.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbRol.Dock = DockStyle.Fill;
            cmbRol.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cmbRol.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbRol.GlowSize = 3;
            cmbRol.ItemHoverColor = System.Drawing.Color.FromArgb(253, 240, 210);
            cmbRol.ItemSelectedColor = System.Drawing.Color.FromArgb(250, 238, 205);
            cmbRol.Location = new System.Drawing.Point(490, 29);
            cmbRol.MaxDropDownItems = 8;
            cmbRol.MenuBackColor = System.Drawing.Color.FromArgb(255, 251, 240);
            cmbRol.MenuBorderColor = System.Drawing.Color.FromArgb(242, 175, 45);
            cmbRol.Name = "cmbRol";
            cmbRol.PlaceholderText = "Seleccione una opción";
            cmbRol.ReadOnly = false;
            cmbRol.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            cmbRol.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            cmbRol.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            cmbRol.Size = new System.Drawing.Size(237, 43);
            cmbRol.TabIndex = 9;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(label4, 0, 1);
            tableLayoutPanel3.Controls.Add(label5, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(22, 20);
            tableLayoutPanel3.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new System.Drawing.Size(988, 63);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            label4.Location = new System.Drawing.Point(4, 31);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(334, 17);
            label4.TabIndex = 0;
            label4.Text = "Consulta, actualiza y administra los usuarios del sistema";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            label5.Location = new System.Drawing.Point(4, 0);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(104, 31);
            label5.TabIndex = 1;
            label5.Text = "Usuarios";
            // 
            // customProgressCard1
            // 
            customProgressCard1.BackColor = System.Drawing.Color.Transparent;
            customProgressCard1.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            customProgressCard1.BorderRadius = 14;
            customProgressCard1.BorderThickness = 1;
            customProgressCard1.CardTitle = "Estado general";
            customProgressCard1.Dock = DockStyle.Fill;
            customProgressCard1.FillColor = System.Drawing.Color.White;
            customProgressCard1.FooterText = "Calculado sobre el total";
            customProgressCard1.LabelColor = System.Drawing.Color.FromArgb(120, 120, 120);
            customProgressCard1.Location = new System.Drawing.Point(1029, 222);
            customProgressCard1.Margin = new Padding(15, 15, 0, 0);
            customProgressCard1.Name = "customProgressCard1";
            customProgressCard1.ReferenceMaxValue = 100;
            customProgressCard1.Size = new System.Drawing.Size(317, 265);
            customProgressCard1.TabIndex = 3;
            customProgressCard1.TextColor = System.Drawing.Color.FromArgb(30, 30, 30);
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43.82716F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56.17284F));
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new System.Drawing.Point(1018, 20);
            tableLayoutPanel4.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tableLayoutPanel4.Size = new System.Drawing.Size(324, 63);
            tableLayoutPanel4.TabIndex = 5;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(btnRestablecer, 1, 1);
            tableLayoutPanel5.Controls.Add(btnEliminar, 0, 1);
            tableLayoutPanel5.Controls.Add(btnAgregar, 0, 0);
            tableLayoutPanel5.Controls.Add(btnActualizar, 1, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new System.Drawing.Point(1029, 502);
            tableLayoutPanel5.Margin = new Padding(15, 15, 0, 0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new System.Drawing.Size(317, 134);
            tableLayoutPanel5.TabIndex = 7;
            // 
            // btnRestablecer
            // 
            btnRestablecer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRestablecer.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnRestablecer.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnRestablecer.BorderRadius = 25;
            btnRestablecer.Cursor = Cursors.Hand;
            btnRestablecer.FlatAppearance.BorderSize = 0;
            btnRestablecer.FlatStyle = FlatStyle.Flat;
            btnRestablecer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnRestablecer.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnRestablecer.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnRestablecer.Location = new System.Drawing.Point(162, 91);
            btnRestablecer.Margin = new Padding(4, 3, 4, 0);
            btnRestablecer.Name = "btnRestablecer";
            btnRestablecer.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnRestablecer.Size = new System.Drawing.Size(150, 43);
            btnRestablecer.TabIndex = 3;
            btnRestablecer.Text = "Restablecer";
            btnRestablecer.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnEliminar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnEliminar.BorderRadius = 25;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnEliminar.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnEliminar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnEliminar.Location = new System.Drawing.Point(4, 91);
            btnEliminar.Margin = new Padding(4, 3, 4, 0);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnEliminar.Size = new System.Drawing.Size(150, 43);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregar.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnAgregar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnAgregar.BorderRadius = 25;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnAgregar.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnAgregar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnAgregar.Location = new System.Drawing.Point(4, 21);
            btnAgregar.Margin = new Padding(4, 3, 4, 3);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnAgregar.Size = new System.Drawing.Size(150, 43);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Asignar usuario";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnActualizar.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnActualizar.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnActualizar.BorderRadius = 25;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnActualizar.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnActualizar.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnActualizar.Location = new System.Drawing.Point(162, 21);
            btnActualizar.Margin = new Padding(4, 3, 4, 3);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnActualizar.Size = new System.Drawing.Size(151, 43);
            btnActualizar.TabIndex = 0;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1364, 653);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmUsuarios";
            Text = "FrmUsuarios";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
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
        private Componentes.CustomComboBox cmbEstado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Componentes.RoundedButton btnLimpiar;
        private Componentes.RoundedButton btnBuscar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private Componentes.RoundedButton btnActualizar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private Componentes.CustomTextBox txtBuscar;
        private Componentes.TablaEstilizada dgvUsuarios;
        private Componentes.CustomProgressCard customProgressCard1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private Componentes.RoundedButton btnRestablecer;
        private Componentes.RoundedButton btnEliminar;
        private Componentes.RoundedButton btnAgregar;
        private Componentes.CustomComboBox cmbRol;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}