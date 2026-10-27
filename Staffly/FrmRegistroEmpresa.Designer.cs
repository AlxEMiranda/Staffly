namespace Staffly
{
    partial class FrmRegistroEmpresa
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
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            customTitleBar1 = new Staffly.Componentes.CustomTitleBar();
            panel1 = new System.Windows.Forms.Panel();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            btnSiguiente = new Staffly.Componentes.RoundedButton();
            btnAtras = new Staffly.Componentes.RoundedButton();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            requiredLabel1 = new Staffly.Componentes.RequiredLabel();
            txtNombreEmpresa = new Staffly.Componentes.CustomTextBox();
            tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            requiredLabel2 = new Staffly.Componentes.RequiredLabel();
            requiredLabel3 = new Staffly.Componentes.RequiredLabel();
            txtNIT = new Staffly.Componentes.CustomTextBox();
            txtNRC = new Staffly.Componentes.CustomTextBox();
            tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            requiredLabel4 = new Staffly.Componentes.RequiredLabel();
            requiredLabel5 = new Staffly.Componentes.RequiredLabel();
            txtCorreo = new Staffly.Componentes.CustomTextBox();
            txtTelefono = new Staffly.Componentes.CustomTextBox();
            requiredLabel6 = new Staffly.Componentes.RequiredLabel();
            txtDireccion = new Staffly.Componentes.CustomTextBox();
            loginHeroPanel1 = new Staffly.Componentes.LoginHeroPanel();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 378F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(customTitleBar1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 1, 1);
            tableLayoutPanel1.Controls.Add(loginHeroPanel1, 0, 1);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1071, 647);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // customTitleBar1
            // 
            customTitleBar1.BackColor = System.Drawing.Color.WhiteSmoke;
            customTitleBar1.ButtonHoverColor = System.Drawing.Color.FromArgb(235, 230, 218);
            tableLayoutPanel1.SetColumnSpan(customTitleBar1, 2);
            customTitleBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            customTitleBar1.DotColor = System.Drawing.Color.FromArgb(245, 158, 27);
            customTitleBar1.FormRadius = 15;
            customTitleBar1.Location = new System.Drawing.Point(0, 0);
            customTitleBar1.Margin = new System.Windows.Forms.Padding(0);
            customTitleBar1.Name = "customTitleBar1";
            customTitleBar1.ShowCloseButton = true;
            customTitleBar1.ShowMaximizeButton = true;
            customTitleBar1.ShowMinimizeButton = true;
            customTitleBar1.Size = new System.Drawing.Size(1071, 35);
            customTitleBar1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.White;
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(378, 35);
            panel1.Margin = new System.Windows.Forms.Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(693, 612);
            panel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel6, 0, 7);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Controls.Add(requiredLabel1, 0, 1);
            tableLayoutPanel2.Controls.Add(txtNombreEmpresa, 0, 2);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 3);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel5, 0, 4);
            tableLayoutPanel2.Controls.Add(requiredLabel6, 0, 5);
            tableLayoutPanel2.Controls.Add(txtDireccion, 0, 6);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Padding = new System.Windows.Forms.Padding(76, 58, 76, 46);
            tableLayoutPanel2.RowCount = 9;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.Size = new System.Drawing.Size(693, 612);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.Anchor = System.Windows.Forms.AnchorStyles.None;
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64.22414F));
            tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.77586F));
            tableLayoutPanel6.Controls.Add(btnSiguiente, 1, 0);
            tableLayoutPanel6.Controls.Add(btnAtras, 0, 0);
            tableLayoutPanel6.Location = new System.Drawing.Point(76, 494);
            tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0, 23, 0, 0);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel6.Size = new System.Drawing.Size(541, 54);
            tableLayoutPanel6.TabIndex = 7;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Anchor = System.Windows.Forms.AnchorStyles.Right;
            btnSiguiente.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnSiguiente.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnSiguiente.BorderRadius = 25;
            btnSiguiente.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSiguiente.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnSiguiente.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnSiguiente.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnSiguiente.Location = new System.Drawing.Point(385, 3);
            btnSiguiente.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.NormalBackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnSiguiente.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnSiguiente.Size = new System.Drawing.Size(152, 52);
            btnSiguiente.TabIndex = 0;
            btnSiguiente.Text = "Siguiente";
            btnSiguiente.UseVisualStyleBackColor = false;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // btnAtras
            // 
            btnAtras.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnAtras.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnAtras.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnAtras.BorderRadius = 25;
            btnAtras.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAtras.FlatAppearance.BorderSize = 0;
            btnAtras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAtras.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnAtras.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnAtras.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnAtras.Location = new System.Drawing.Point(4, 3);
            btnAtras.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAtras.Name = "btnAtras";
            btnAtras.NormalBackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnAtras.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnAtras.Size = new System.Drawing.Size(152, 52);
            btnAtras.TabIndex = 1;
            btnAtras.Text = "Atrás";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += btnAtras_Click;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(label1, 0, 0);
            tableLayoutPanel3.Controls.Add(label2, 0, 1);
            tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(76, 58);
            tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel3.Size = new System.Drawing.Size(541, 72);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            label1.Location = new System.Drawing.Point(0, 0);
            label1.Margin = new System.Windows.Forms.Padding(0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(283, 38);
            label1.TabIndex = 0;
            label1.Text = "Datos de la empresa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            label2.Location = new System.Drawing.Point(0, 38);
            label2.Margin = new System.Windows.Forms.Padding(0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(341, 17);
            label2.TabIndex = 1;
            label2.Text = "Esta información aparecerá en los reportes y en la app.";
            // 
            // requiredLabel1
            // 
            requiredLabel1.AsteriskColor = System.Drawing.Color.FromArgb(215, 59, 62);
            requiredLabel1.AutoSize = true;
            requiredLabel1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            requiredLabel1.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            requiredLabel1.Location = new System.Drawing.Point(76, 165);
            requiredLabel1.Margin = new System.Windows.Forms.Padding(0, 35, 0, 0);
            requiredLabel1.Name = "requiredLabel1";
            requiredLabel1.Padding = new System.Windows.Forms.Padding(0, 0, 9, 0);
            requiredLabel1.Size = new System.Drawing.Size(169, 17);
            requiredLabel1.TabIndex = 1;
            requiredLabel1.Text = "Nombre de la empresa";
            // 
            // txtNombreEmpresa
            // 
            txtNombreEmpresa.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtNombreEmpresa.BackColor = System.Drawing.Color.Transparent;
            txtNombreEmpresa.BackColorFocus = System.Drawing.Color.White;
            txtNombreEmpresa.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtNombreEmpresa.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtNombreEmpresa.GlowSize = 3;
            txtNombreEmpresa.InputMask = "";
            txtNombreEmpresa.Location = new System.Drawing.Point(76, 182);
            txtNombreEmpresa.Margin = new System.Windows.Forms.Padding(0);
            txtNombreEmpresa.Name = "txtNombreEmpresa";
            txtNombreEmpresa.PlaceholderText = "";
            txtNombreEmpresa.ReadOnly = false;
            txtNombreEmpresa.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtNombreEmpresa.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtNombreEmpresa.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtNombreEmpresa.Size = new System.Drawing.Size(541, 50);
            txtNombreEmpresa.TabIndex = 4;
            txtNombreEmpresa.KeyPress += txtNombreEmpresa_KeyPress;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(requiredLabel2, 0, 0);
            tableLayoutPanel4.Controls.Add(requiredLabel3, 1, 0);
            tableLayoutPanel4.Controls.Add(txtNIT, 0, 1);
            tableLayoutPanel4.Controls.Add(txtNRC, 1, 1);
            tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel4.Location = new System.Drawing.Point(76, 241);
            tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel4.Size = new System.Drawing.Size(541, 75);
            tableLayoutPanel4.TabIndex = 2;
            // 
            // requiredLabel2
            // 
            requiredLabel2.AsteriskColor = System.Drawing.Color.FromArgb(215, 59, 62);
            requiredLabel2.AutoSize = true;
            requiredLabel2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            requiredLabel2.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            requiredLabel2.Location = new System.Drawing.Point(4, 0);
            requiredLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            requiredLabel2.Name = "requiredLabel2";
            requiredLabel2.Padding = new System.Windows.Forms.Padding(0, 0, 9, 0);
            requiredLabel2.Size = new System.Drawing.Size(51, 17);
            requiredLabel2.TabIndex = 0;
            requiredLabel2.Text = "NIT";
            // 
            // requiredLabel3
            // 
            requiredLabel3.AsteriskColor = System.Drawing.Color.FromArgb(215, 59, 62);
            requiredLabel3.AutoSize = true;
            requiredLabel3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            requiredLabel3.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            requiredLabel3.Location = new System.Drawing.Point(274, 0);
            requiredLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            requiredLabel3.Name = "requiredLabel3";
            requiredLabel3.Padding = new System.Windows.Forms.Padding(0, 0, 9, 0);
            requiredLabel3.Size = new System.Drawing.Size(55, 17);
            requiredLabel3.TabIndex = 1;
            requiredLabel3.Text = "NRC";
            // 
            // txtNIT
            // 
            txtNIT.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtNIT.BackColor = System.Drawing.Color.Transparent;
            txtNIT.BackColorFocus = System.Drawing.Color.White;
            txtNIT.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtNIT.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtNIT.GlowSize = 3;
            txtNIT.InputMask = "0000-0000-000000-000-0";
            txtNIT.Location = new System.Drawing.Point(0, 21);
            txtNIT.Margin = new System.Windows.Forms.Padding(0);
            txtNIT.Name = "txtNIT";
            txtNIT.PlaceholderText = "";
            txtNIT.ReadOnly = false;
            txtNIT.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtNIT.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtNIT.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtNIT.Size = new System.Drawing.Size(270, 50);
            txtNIT.TabIndex = 2;
            txtNIT.KeyPress += txtNIT_KeyPress;
            // 
            // txtNRC
            // 
            txtNRC.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtNRC.BackColor = System.Drawing.Color.Transparent;
            txtNRC.BackColorFocus = System.Drawing.Color.White;
            txtNRC.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtNRC.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtNRC.GlowSize = 3;
            txtNRC.InputMask = "000000-0";
            txtNRC.Location = new System.Drawing.Point(270, 21);
            txtNRC.Margin = new System.Windows.Forms.Padding(0);
            txtNRC.Name = "txtNRC";
            txtNRC.PlaceholderText = "";
            txtNRC.ReadOnly = false;
            txtNRC.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtNRC.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtNRC.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtNRC.Size = new System.Drawing.Size(271, 50);
            txtNRC.TabIndex = 3;
            txtNRC.KeyPress += txtNRC_KeyPress;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(requiredLabel4, 0, 0);
            tableLayoutPanel5.Controls.Add(requiredLabel5, 1, 0);
            tableLayoutPanel5.Controls.Add(txtCorreo, 0, 1);
            tableLayoutPanel5.Controls.Add(txtTelefono, 1, 1);
            tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel5.Location = new System.Drawing.Point(76, 325);
            tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel5.Size = new System.Drawing.Size(541, 74);
            tableLayoutPanel5.TabIndex = 3;
            // 
            // requiredLabel4
            // 
            requiredLabel4.AsteriskColor = System.Drawing.Color.FromArgb(215, 59, 62);
            requiredLabel4.AutoSize = true;
            requiredLabel4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            requiredLabel4.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            requiredLabel4.Location = new System.Drawing.Point(4, 0);
            requiredLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            requiredLabel4.Name = "requiredLabel4";
            requiredLabel4.Padding = new System.Windows.Forms.Padding(0, 0, 9, 0);
            requiredLabel4.Size = new System.Drawing.Size(146, 17);
            requiredLabel4.TabIndex = 0;
            requiredLabel4.Text = "Correo de contacto";
            // 
            // requiredLabel5
            // 
            requiredLabel5.AsteriskColor = System.Drawing.Color.FromArgb(215, 59, 62);
            requiredLabel5.AutoSize = true;
            requiredLabel5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            requiredLabel5.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            requiredLabel5.Location = new System.Drawing.Point(274, 0);
            requiredLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            requiredLabel5.Name = "requiredLabel5";
            requiredLabel5.Padding = new System.Windows.Forms.Padding(0, 0, 9, 0);
            requiredLabel5.Size = new System.Drawing.Size(83, 17);
            requiredLabel5.TabIndex = 1;
            requiredLabel5.Text = "Teléfono";
            // 
            // txtCorreo
            // 
            txtCorreo.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtCorreo.BackColor = System.Drawing.Color.Transparent;
            txtCorreo.BackColorFocus = System.Drawing.Color.White;
            txtCorreo.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtCorreo.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtCorreo.GlowSize = 3;
            txtCorreo.InputMask = "";
            txtCorreo.Location = new System.Drawing.Point(0, 20);
            txtCorreo.Margin = new System.Windows.Forms.Padding(0);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "";
            txtCorreo.ReadOnly = false;
            txtCorreo.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtCorreo.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtCorreo.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtCorreo.Size = new System.Drawing.Size(270, 50);
            txtCorreo.TabIndex = 2;
            // 
            // txtTelefono
            // 
            txtTelefono.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtTelefono.BackColor = System.Drawing.Color.Transparent;
            txtTelefono.BackColorFocus = System.Drawing.Color.White;
            txtTelefono.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtTelefono.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtTelefono.GlowSize = 3;
            txtTelefono.InputMask = "0000-0000";
            txtTelefono.Location = new System.Drawing.Point(270, 20);
            txtTelefono.Margin = new System.Windows.Forms.Padding(0);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "";
            txtTelefono.ReadOnly = false;
            txtTelefono.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtTelefono.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtTelefono.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtTelefono.Size = new System.Drawing.Size(271, 50);
            txtTelefono.TabIndex = 3;
            txtTelefono.KeyPress += txtTelefono_KeyPress;
            // 
            // requiredLabel6
            // 
            requiredLabel6.AsteriskColor = System.Drawing.Color.FromArgb(215, 59, 62);
            requiredLabel6.AutoSize = true;
            requiredLabel6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            requiredLabel6.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            requiredLabel6.Location = new System.Drawing.Point(76, 408);
            requiredLabel6.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            requiredLabel6.Name = "requiredLabel6";
            requiredLabel6.Padding = new System.Windows.Forms.Padding(0, 0, 9, 0);
            requiredLabel6.Size = new System.Drawing.Size(87, 17);
            requiredLabel6.TabIndex = 8;
            requiredLabel6.Text = "Dirección";
            // 
            // txtDireccion
            // 
            txtDireccion.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtDireccion.BackColor = System.Drawing.Color.Transparent;
            txtDireccion.BackColorFocus = System.Drawing.Color.White;
            txtDireccion.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtDireccion.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtDireccion.GlowSize = 3;
            txtDireccion.InputMask = "";
            txtDireccion.Location = new System.Drawing.Point(76, 425);
            txtDireccion.Margin = new System.Windows.Forms.Padding(0);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.PlaceholderText = "";
            txtDireccion.ReadOnly = false;
            txtDireccion.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtDireccion.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtDireccion.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtDireccion.Size = new System.Drawing.Size(541, 46);
            txtDireccion.TabIndex = 9;
            // 
            // loginHeroPanel1
            // 
            loginHeroPanel1.BackColor = System.Drawing.Color.FromArgb(255, 248, 222);
            loginHeroPanel1.DecorativeCircleColor = System.Drawing.Color.FromArgb(254, 237, 187);
            loginHeroPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            loginHeroPanel1.HeroBackgroundColor = System.Drawing.Color.FromArgb(255, 248, 222);
            loginHeroPanel1.Location = new System.Drawing.Point(0, 35);
            loginHeroPanel1.Margin = new System.Windows.Forms.Padding(0);
            loginHeroPanel1.Name = "loginHeroPanel1";
            loginHeroPanel1.Size = new System.Drawing.Size(378, 612);
            loginHeroPanel1.TabIndex = 2;
            // 
            // FrmRegistroEmpresa
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1071, 647);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "FrmRegistroEmpresa";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "FrmRegistroEmpresa";
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Componentes.CustomTitleBar customTitleBar1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private Componentes.RequiredLabel requiredLabel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private Componentes.RequiredLabel requiredLabel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private Componentes.CustomTextBox txtNombreEmpresa;
        private Componentes.RequiredLabel requiredLabel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private Componentes.RequiredLabel requiredLabel4;
        private Componentes.RequiredLabel requiredLabel5;
        private Componentes.RequiredLabel requiredLabel6;
        private Componentes.CustomTextBox txtNIT;
        private Componentes.CustomTextBox txtNRC;
        private Componentes.CustomTextBox txtCorreo;
        private Componentes.CustomTextBox txtTelefono;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Componentes.RoundedButton btnSiguiente;
        private Componentes.RoundedButton btnAtras;
        private Componentes.CustomTextBox txtDireccion;
        private Componentes.LoginHeroPanel loginHeroPanel1;
    }
}