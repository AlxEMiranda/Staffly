namespace Staffly
{
    partial class FrmAdministrarEstadoUsuario
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUsuario, lblEstadoActual, lblNuevoEstado, lblContrasena;
        private System.Windows.Forms.ComboBox cmbNuevoEstado;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.CheckBox chkMostrar;
        private System.Windows.Forms.Button btnGuardar, btnEliminarDefinitivo;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblEstadoActual = new System.Windows.Forms.Label();
            this.lblNuevoEstado = new System.Windows.Forms.Label();
            this.lblContrasena = new System.Windows.Forms.Label();
            this.cmbNuevoEstado = new System.Windows.Forms.ComboBox();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.chkMostrar = new System.Windows.Forms.CheckBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminarDefinitivo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblUsuario.Location = new System.Drawing.Point(24, 20);
            this.lblUsuario.Size = new System.Drawing.Size(400, 26);
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEstadoActual.Location = new System.Drawing.Point(24, 52);
            this.lblEstadoActual.Size = new System.Drawing.Size(400, 22);
            this.lblEstadoActual.ForeColor = System.Drawing.Color.DimGray;
            this.lblNuevoEstado.Text = "Nuevo estado";
            this.lblNuevoEstado.Location = new System.Drawing.Point(24, 95);
            this.lblNuevoEstado.AutoSize = true;
            this.cmbNuevoEstado.Location = new System.Drawing.Point(24, 120);
            this.cmbNuevoEstado.Size = new System.Drawing.Size(400, 29);
            this.cmbNuevoEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lblContrasena.Text = "Contraseña del administrador";
            this.lblContrasena.Location = new System.Drawing.Point(24, 172);
            this.lblContrasena.AutoSize = true;
            this.txtContrasena.Location = new System.Drawing.Point(24, 197);
            this.txtContrasena.Size = new System.Drawing.Size(400, 29);
            this.txtContrasena.UseSystemPasswordChar = true;
            this.chkMostrar.Text = "Mostrar contraseña";
            this.chkMostrar.Location = new System.Drawing.Point(24, 238);
            this.chkMostrar.AutoSize = true;
            this.btnEliminarDefinitivo.Text = "Eliminar cuenta";
            this.btnEliminarDefinitivo.Location = new System.Drawing.Point(24, 295);
            this.btnEliminarDefinitivo.Size = new System.Drawing.Size(180, 40);
            this.btnEliminarDefinitivo.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnEliminarDefinitivo.ForeColor = System.Drawing.Color.White;
            this.btnEliminarDefinitivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarDefinitivo.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Text = "Guardar estado";
            this.btnGuardar.Location = new System.Drawing.Point(220, 295);
            this.btnGuardar.Size = new System.Drawing.Size(204, 40);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(251, 190, 47);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.ClientSize = new System.Drawing.Size(450, 365);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(255, 253, 246);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Text = "Administrar estado";
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblUsuario, this.lblEstadoActual,
                this.lblNuevoEstado, this.cmbNuevoEstado, this.lblContrasena, this.txtContrasena,
                this.chkMostrar, this.btnGuardar, this.btnEliminarDefinitivo });
            this.AcceptButton = this.btnGuardar;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
