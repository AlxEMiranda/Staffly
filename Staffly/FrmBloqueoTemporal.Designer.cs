namespace Staffly
{
    partial class FrmBloqueoTemporal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Timer temporizador;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.temporizador = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(38, 40, 43);
            this.lblTitulo.Location = new System.Drawing.Point(15, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(400, 42);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Cuenta bloqueada temporalmente";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblContador
            this.lblContador.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold);
            this.lblContador.ForeColor = System.Drawing.Color.FromArgb(245, 158, 27);
            this.lblContador.Location = new System.Drawing.Point(15, 76);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(400, 72);
            this.lblContador.TabIndex = 1;
            this.lblContador.Text = "Consultando...";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblMensaje
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(65, 65, 65);
            this.lblMensaje.Location = new System.Drawing.Point(24, 160);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(382, 68);
            this.lblMensaje.TabIndex = 2;
            this.lblMensaje.Text = "Espera a que termine el bloqueo.\nUn administrador también puede desbloquear tu cuenta.";
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // temporizador
            this.temporizador.Interval = 1000;
            this.temporizador.Tick += new System.EventHandler(this.temporizador_Tick);
            // FrmBloqueoTemporal
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 253, 246);
            this.ClientSize = new System.Drawing.Size(430, 260);
            this.ControlBox = true;
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.lblContador);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "FrmBloqueoTemporal";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Protección de cuenta - Staffly";
            this.TopMost = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmBloqueoTemporal_FormClosing);
            this.Shown += new System.EventHandler(this.FrmBloqueoTemporal_Shown);
            this.ResumeLayout(false);
        }
    }
}
