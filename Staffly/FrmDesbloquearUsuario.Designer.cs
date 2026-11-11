using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmDesbloquearUsuario
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblEncabezado;
        private Label lblSubtitulo;
        private Panel pnlDatos;
        private Label lblTituloUsuario;
        private Label lblTituloIntentos;
        private Label lblTituloEstado;
        private Label lblTituloFecha;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblEncabezado = new Label();
            lblSubtitulo = new Label();
            pnlDatos = new Panel();
            lblTituloUsuario = new Label();
            lblTituloIntentos = new Label();
            lblTituloEstado = new Label();
            lblTituloFecha = new Label();
            lblUsuario = new Label();
            lblIntentos = new Label();
            lblEstado = new Label();
            lblFecha = new Label();
            btnCancelar = new Button();
            btnDesbloquear = new Button();
            pnlDatos.SuspendLayout();
            SuspendLayout();

            // lblEncabezado
            lblEncabezado.AutoSize = true;
            lblEncabezado.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblEncabezado.ForeColor = Color.FromArgb(35, 35, 35);
            lblEncabezado.Location = new Point(30, 24);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Text = "Desbloquear cuenta";

            // lblSubtitulo
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.Gray;
            lblSubtitulo.Location = new Point(32, 72);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Revisa el estado antes de autorizar el desbloqueo.";

            // pnlDatos
            pnlDatos.BackColor = Color.White;
            pnlDatos.Location = new Point(28, 110);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(454, 187);
            pnlDatos.Controls.Add(lblTituloUsuario);
            pnlDatos.Controls.Add(lblTituloIntentos);
            pnlDatos.Controls.Add(lblTituloEstado);
            pnlDatos.Controls.Add(lblTituloFecha);
            pnlDatos.Controls.Add(lblUsuario);
            pnlDatos.Controls.Add(lblIntentos);
            pnlDatos.Controls.Add(lblEstado);
            pnlDatos.Controls.Add(lblFecha);

            // lblTituloUsuario
            lblTituloUsuario.ForeColor = Color.Gray;
            lblTituloUsuario.Location = new Point(17, 18);
            lblTituloUsuario.Name = "lblTituloUsuario";
            lblTituloUsuario.Size = new Size(145, 25);
            lblTituloUsuario.Text = "Usuario:";

            // lblTituloIntentos
            lblTituloIntentos.ForeColor = Color.Gray;
            lblTituloIntentos.Location = new Point(17, 58);
            lblTituloIntentos.Name = "lblTituloIntentos";
            lblTituloIntentos.Size = new Size(145, 25);
            lblTituloIntentos.Text = "Intentos fallidos:";

            // lblTituloEstado
            lblTituloEstado.ForeColor = Color.Gray;
            lblTituloEstado.Location = new Point(17, 98);
            lblTituloEstado.Name = "lblTituloEstado";
            lblTituloEstado.Size = new Size(145, 25);
            lblTituloEstado.Text = "Estado:";

            // lblTituloFecha
            lblTituloFecha.ForeColor = Color.Gray;
            lblTituloFecha.Location = new Point(17, 138);
            lblTituloFecha.Name = "lblTituloFecha";
            lblTituloFecha.Size = new Size(145, 25);
            lblTituloFecha.Text = "Bloqueado hasta:";

            // lblUsuario
            lblUsuario.AutoEllipsis = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblUsuario.Location = new Point(164, 18);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(275, 25);
            lblUsuario.Text = "—";

            // lblIntentos
            lblIntentos.AutoEllipsis = true;
            lblIntentos.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblIntentos.Location = new Point(164, 58);
            lblIntentos.Name = "lblIntentos";
            lblIntentos.Size = new Size(275, 25);
            lblIntentos.Text = "—";

            // lblEstado
            lblEstado.AutoEllipsis = true;
            lblEstado.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblEstado.Location = new Point(164, 98);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(275, 25);
            lblEstado.Text = "—";

            // lblFecha
            lblFecha.AutoEllipsis = true;
            lblFecha.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblFecha.Location = new Point(164, 138);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(275, 25);
            lblFecha.Text = "—";

            // btnCancelar
            btnCancelar.BackColor = Color.White;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Location = new Point(244, 320);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(105, 38);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;

            // btnDesbloquear
            btnDesbloquear.BackColor = Color.FromArgb(250, 190, 51);
            btnDesbloquear.Cursor = Cursors.Hand;
            btnDesbloquear.FlatAppearance.BorderSize = 0;
            btnDesbloquear.FlatStyle = FlatStyle.Flat;
            btnDesbloquear.ForeColor = Color.Black;
            btnDesbloquear.Location = new Point(359, 320);
            btnDesbloquear.Name = "btnDesbloquear";
            btnDesbloquear.Size = new Size(123, 38);
            btnDesbloquear.Text = "Desbloquear";
            btnDesbloquear.UseVisualStyleBackColor = false;
            btnDesbloquear.Click += Desbloquear_Click;

            // FrmDesbloquearUsuario
            AcceptButton = btnDesbloquear;
            CancelButton = btnCancelar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 249, 246);
            ClientSize = new Size(510, 385);
            Controls.Add(lblEncabezado);
            Controls.Add(lblSubtitulo);
            Controls.Add(pnlDatos);
            Controls.Add(btnCancelar);
            Controls.Add(btnDesbloquear);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDesbloquearUsuario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Staffly | Desbloquear usuario";
            pnlDatos.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
