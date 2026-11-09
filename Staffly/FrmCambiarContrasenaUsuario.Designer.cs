namespace Staffly
{
    partial class FrmCambiarContrasenaUsuario
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.Label lblClaveAdministrador;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.TextBox txtClaveAdministrador;
        private System.Windows.Forms.Button btnGuardar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblClaveAdministrador = new System.Windows.Forms.Label();
            this.lblAviso = new System.Windows.Forms.Label();
            this.txtClaveAdministrador = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblUsuario.Location = new System.Drawing.Point(24, 24);
            this.lblUsuario.Size = new System.Drawing.Size(410, 27);
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.Text = "Usuario:";

            this.lblCorreo.Location = new System.Drawing.Point(24, 56);
            this.lblCorreo.Size = new System.Drawing.Size(410, 25);
            this.lblCorreo.ForeColor = System.Drawing.Color.DimGray;
            this.lblCorreo.Text = "Correo:";

            this.lblClaveAdministrador.Location = new System.Drawing.Point(24, 105);
            this.lblClaveAdministrador.AutoSize = true;
            this.lblClaveAdministrador.Text = "Contraseña del administrador *";

            this.txtClaveAdministrador.Location = new System.Drawing.Point(24, 133);
            this.txtClaveAdministrador.Size = new System.Drawing.Size(410, 29);
            this.txtClaveAdministrador.UseSystemPasswordChar = true;
            this.txtClaveAdministrador.TabIndex = 0;

            this.lblAviso.Location = new System.Drawing.Point(24, 178);
            this.lblAviso.Size = new System.Drawing.Size(410, 44);
            this.lblAviso.ForeColor = System.Drawing.Color.DimGray;
            this.lblAviso.Text = "Se generará una contraseña temporal automáticamente y se notificará al correo registrado.";

            this.btnGuardar.Location = new System.Drawing.Point(24, 237);
            this.btnGuardar.Size = new System.Drawing.Size(410, 43);
            this.btnGuardar.Text = "Restablecer contraseña";
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(251, 190, 47);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.TabIndex = 1;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 310);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.FromArgb(255, 253, 246);
            this.Text = "Restablecer contraseña";
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblCorreo);
            this.Controls.Add(this.lblClaveAdministrador);
            this.Controls.Add(this.txtClaveAdministrador);
            this.Controls.Add(this.lblAviso);
            this.Controls.Add(this.btnGuardar);
            this.AcceptButton = this.btnGuardar;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
