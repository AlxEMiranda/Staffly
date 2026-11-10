namespace Staffly
{
    partial class FrmAutorizarEstadoColaborador
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnConfirmar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblAviso = new System.Windows.Forms.Label();
            this.lblClave = new System.Windows.Forms.Label();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTitulo
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(26, 22);
            this.lblTitulo.Size = new System.Drawing.Size(410, 38);
            this.lblTitulo.Text = "Autorizar cambio de estado";
            // lblNombre
            this.lblNombre.Location = new System.Drawing.Point(26, 68);
            this.lblNombre.Size = new System.Drawing.Size(410, 25);
            this.lblNombre.Text = "Colaborador";
            // lblAviso
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(105, 105, 105);
            this.lblAviso.Location = new System.Drawing.Point(26, 102);
            this.lblAviso.Size = new System.Drawing.Size(410, 48);
            // lblClave
            this.lblClave.AutoSize = true;
            this.lblClave.Location = new System.Drawing.Point(26, 163);
            this.lblClave.Text = "Contraseña del administrador";
            // txtClave
            this.txtClave.Location = new System.Drawing.Point(26, 189);
            this.txtClave.Size = new System.Drawing.Size(408, 25);
            this.txtClave.UseSystemPasswordChar = true;
            // btnCancelar
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(215, 241);
            this.btnCancelar.Size = new System.Drawing.Size(104, 38);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // btnConfirmar
            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(251, 201, 74);
            this.btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmar.Location = new System.Drawing.Point(327, 241);
            this.btnConfirmar.Size = new System.Drawing.Size(107, 38);
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.UseVisualStyleBackColor = false;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // FrmAutorizarEstadoColaborador
            this.AcceptButton = this.btnConfirmar;
            this.CancelButton = this.btnCancelar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(462, 307);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblAviso);
            this.Controls.Add(this.lblClave);
            this.Controls.Add(this.txtClave);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnConfirmar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAutorizarEstadoColaborador";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Autorización de administrador";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
