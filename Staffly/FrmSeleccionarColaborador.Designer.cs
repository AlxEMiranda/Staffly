namespace Staffly
{
    partial class FrmSeleccionarColaborador
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel principal, filtros;
        private System.Windows.Forms.Label lblNombre, lblDepartamento;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.ComboBox cmbDepartamento;
        private System.Windows.Forms.DataGridView dgvColaboradores;
        private System.Windows.Forms.Button btnSeleccionar;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            principal = new System.Windows.Forms.TableLayoutPanel();
            filtros = new System.Windows.Forms.TableLayoutPanel();
            lblNombre = new System.Windows.Forms.Label();
            lblDepartamento = new System.Windows.Forms.Label();
            txtBuscar = new System.Windows.Forms.TextBox();
            cmbDepartamento = new System.Windows.Forms.ComboBox();
            dgvColaboradores = new System.Windows.Forms.DataGridView();
            btnSeleccionar = new System.Windows.Forms.Button();
            principal.SuspendLayout();
            filtros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).BeginInit();
            SuspendLayout();
            // 
            // principal
            // 
            principal.BackColor = System.Drawing.Color.White;
            principal.ColumnCount = 1;
            principal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            principal.Controls.Add(filtros, 0, 0);
            principal.Controls.Add(dgvColaboradores, 0, 1);
            principal.Controls.Add(btnSeleccionar, 0, 2);
            principal.Dock = System.Windows.Forms.DockStyle.Fill;
            principal.Location = new System.Drawing.Point(0, 0);
            principal.Name = "principal";
            principal.Padding = new System.Windows.Forms.Padding(16);
            principal.RowCount = 3;
            principal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            principal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            principal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            principal.Size = new System.Drawing.Size(850, 550);
            principal.TabIndex = 0;
            // 
            // filtros
            // 
            filtros.ColumnCount = 2;
            filtros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            filtros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            filtros.Controls.Add(lblNombre, 0, 0);
            filtros.Controls.Add(lblDepartamento, 1, 0);
            filtros.Controls.Add(txtBuscar, 0, 1);
            filtros.Controls.Add(cmbDepartamento, 1, 1);
            filtros.Dock = System.Windows.Forms.DockStyle.Fill;
            filtros.Location = new System.Drawing.Point(19, 19);
            filtros.Name = "filtros";
            filtros.RowCount = 2;
            filtros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            filtros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            filtros.Size = new System.Drawing.Size(812, 74);
            filtros.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            lblNombre.Location = new System.Drawing.Point(3, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(440, 27);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Buscar por nombre";
            // 
            // lblDepartamento
            // 
            lblDepartamento.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDepartamento.Location = new System.Drawing.Point(449, 0);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new System.Drawing.Size(360, 27);
            lblDepartamento.TabIndex = 1;
            lblDepartamento.Text = "Departamento";
            // 
            // txtBuscar
            // 
            txtBuscar.Dock = System.Windows.Forms.DockStyle.Fill;
            txtBuscar.Location = new System.Drawing.Point(0, 27);
            txtBuscar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 7);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new System.Drawing.Size(434, 23);
            txtBuscar.TabIndex = 2;
            // 
            // cmbDepartamento
            // 
            cmbDepartamento.Dock = System.Windows.Forms.DockStyle.Fill;
            cmbDepartamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbDepartamento.Location = new System.Drawing.Point(446, 27);
            cmbDepartamento.Margin = new System.Windows.Forms.Padding(0, 0, 0, 7);
            cmbDepartamento.Name = "cmbDepartamento";
            cmbDepartamento.Size = new System.Drawing.Size(366, 23);
            cmbDepartamento.TabIndex = 3;
            // 
            // dgvColaboradores
            // 
            dgvColaboradores.AllowUserToAddRows = false;
            dgvColaboradores.AllowUserToDeleteRows = false;
            dgvColaboradores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvColaboradores.BackgroundColor = System.Drawing.Color.White;
            dgvColaboradores.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvColaboradores.Location = new System.Drawing.Point(19, 99);
            dgvColaboradores.MultiSelect = false;
            dgvColaboradores.Name = "dgvColaboradores";
            dgvColaboradores.ReadOnly = true;
            dgvColaboradores.RowHeadersVisible = false;
            dgvColaboradores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvColaboradores.Size = new System.Drawing.Size(812, 374);
            dgvColaboradores.TabIndex = 1;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackColor = System.Drawing.Color.FromArgb(251, 190, 47);
            btnSeleccionar.Dock = System.Windows.Forms.DockStyle.Fill;
            btnSeleccionar.FlatAppearance.BorderSize = 0;
            btnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSeleccionar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSeleccionar.Location = new System.Drawing.Point(19, 479);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new System.Drawing.Size(812, 52);
            btnSeleccionar.TabIndex = 2;
            btnSeleccionar.Text = "Seleccionar colaborador";
            btnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // FrmSeleccionarColaborador
            // 
            ClientSize = new System.Drawing.Size(850, 550);
            Controls.Add(principal);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(650, 450);
            Name = "FrmSeleccionarColaborador";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Seleccionar colaborador";
            principal.ResumeLayout(false);
            filtros.ResumeLayout(false);
            filtros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).EndInit();
            ResumeLayout(false);
        }
    }
}
