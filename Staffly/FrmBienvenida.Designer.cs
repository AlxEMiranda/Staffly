
namespace Staffly
{
    partial class FrmBienvenida
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel layoutPrincipal;
        private System.Windows.Forms.TableLayoutPanel layoutTarjeta;
        private System.Windows.Forms.TableLayoutPanel layoutContenido;
        private System.Windows.Forms.Panel panelTarjeta;
        private System.Windows.Forms.Panel panelAcento;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblEtiqueta;
        private System.Windows.Forms.Label lblIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;
        private Componentes.RoundedButton btnBienvenida;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPrincipal = new System.Windows.Forms.TableLayoutPanel();
            panelTarjeta = new System.Windows.Forms.Panel();
            layoutTarjeta = new System.Windows.Forms.TableLayoutPanel();
            lblMarca = new System.Windows.Forms.Label();
            layoutContenido = new System.Windows.Forms.TableLayoutPanel();
            lblEtiqueta = new System.Windows.Forms.Label();
            lblIcono = new System.Windows.Forms.Label();
            lblTitulo = new System.Windows.Forms.Label();
            lblDescripcion = new System.Windows.Forms.Label();
            btnBienvenida = new Staffly.Componentes.RoundedButton();
            panelAcento = new System.Windows.Forms.Panel();
            layoutPrincipal.SuspendLayout();
            panelTarjeta.SuspendLayout();
            layoutTarjeta.SuspendLayout();
            layoutContenido.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.BackColor = System.Drawing.Color.Transparent;
            layoutPrincipal.ColumnCount = 3;
            layoutPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            layoutPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 650F));
            layoutPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            layoutPrincipal.Controls.Add(panelTarjeta, 1, 1);
            layoutPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutPrincipal.Location = new System.Drawing.Point(0, 0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Padding = new System.Windows.Forms.Padding(20);
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            layoutPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            layoutPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            layoutPrincipal.Size = new System.Drawing.Size(751, 478);
            layoutPrincipal.TabIndex = 0;
            // 
            // panelTarjeta
            // 
            panelTarjeta.BackColor = System.Drawing.Color.White;
            panelTarjeta.Controls.Add(layoutTarjeta);
            panelTarjeta.Controls.Add(panelAcento);
            panelTarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            panelTarjeta.Location = new System.Drawing.Point(50, 49);
            panelTarjeta.Margin = new System.Windows.Forms.Padding(0);
            panelTarjeta.Name = "panelTarjeta";
            panelTarjeta.Size = new System.Drawing.Size(650, 380);
            panelTarjeta.TabIndex = 0;
            // 
            // layoutTarjeta
            // 
            layoutTarjeta.ColumnCount = 1;
            layoutTarjeta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            layoutTarjeta.Controls.Add(lblMarca, 0, 0);
            layoutTarjeta.Controls.Add(layoutContenido, 0, 1);
            layoutTarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutTarjeta.Location = new System.Drawing.Point(0, 6);
            layoutTarjeta.Name = "layoutTarjeta";
            layoutTarjeta.Padding = new System.Windows.Forms.Padding(25, 20, 25, 20);
            layoutTarjeta.RowCount = 2;
            layoutTarjeta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            layoutTarjeta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layoutTarjeta.Size = new System.Drawing.Size(650, 374);
            layoutTarjeta.TabIndex = 0;
            // 
            // lblMarca
            // 
            lblMarca.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMarca.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            lblMarca.ForeColor = System.Drawing.Color.FromArgb(38, 40, 43);
            lblMarca.Location = new System.Drawing.Point(28, 20);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new System.Drawing.Size(594, 45);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Staffly";
            lblMarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // layoutContenido
            // 
            layoutContenido.ColumnCount = 1;
            layoutContenido.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layoutContenido.Controls.Add(lblEtiqueta, 0, 0);
            layoutContenido.Controls.Add(lblIcono, 0, 1);
            layoutContenido.Controls.Add(lblTitulo, 0, 2);
            layoutContenido.Controls.Add(lblDescripcion, 0, 3);
            layoutContenido.Controls.Add(btnBienvenida, 0, 4);
            layoutContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutContenido.Location = new System.Drawing.Point(28, 68);
            layoutContenido.Name = "layoutContenido";
            layoutContenido.RowCount = 5;
            layoutContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            layoutContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            layoutContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            layoutContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            layoutContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            layoutContenido.Size = new System.Drawing.Size(594, 283);
            layoutContenido.TabIndex = 1;
            // 
            // lblEtiqueta
            // 
            lblEtiqueta.Dock = System.Windows.Forms.DockStyle.Fill;
            lblEtiqueta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblEtiqueta.ForeColor = System.Drawing.Color.FromArgb(149, 101, 13);
            lblEtiqueta.Location = new System.Drawing.Point(3, 0);
            lblEtiqueta.Name = "lblEtiqueta";
            lblEtiqueta.Size = new System.Drawing.Size(588, 35);
            lblEtiqueta.TabIndex = 0;
            lblEtiqueta.Text = "GESTIÓN DE TALENTO";
            lblEtiqueta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIcono
            // 
            lblIcono.Dock = System.Windows.Forms.DockStyle.Fill;
            lblIcono.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            lblIcono.ForeColor = System.Drawing.Color.FromArgb(245, 183, 49);
            lblIcono.Location = new System.Drawing.Point(3, 35);
            lblIcono.Name = "lblIcono";
            lblIcono.Size = new System.Drawing.Size(588, 55);
            lblIcono.TabIndex = 1;
            lblIcono.Text = "✓";
            lblIcono.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(38, 40, 43);
            lblTitulo.Location = new System.Drawing.Point(3, 90);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(588, 65);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Bienvenido a Staffly";
            lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(119, 115, 111);
            lblDescripcion.Location = new System.Drawing.Point(3, 155);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new System.Drawing.Size(588, 65);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Todo lo que necesitas para gestionar tu equipo,\r\norganizado en un solo lugar.";
            lblDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBienvenida
            // 
            btnBienvenida.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnBienvenida.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnBienvenida.BorderColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnBienvenida.BorderRadius = 12;
            btnBienvenida.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBienvenida.FlatAppearance.BorderSize = 0;
            btnBienvenida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBienvenida.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnBienvenida.ForeColor = System.Drawing.Color.FromArgb(38, 40, 43);
            btnBienvenida.HoverBackColor = System.Drawing.Color.FromArgb(225, 163, 29);
            btnBienvenida.Location = new System.Drawing.Point(187, 228);
            btnBienvenida.Name = "btnBienvenida";
            btnBienvenida.PressedBackColor = System.Drawing.Color.FromArgb(194, 137, 18);
            btnBienvenida.Size = new System.Drawing.Size(220, 46);
            btnBienvenida.TabIndex = 4;
            btnBienvenida.Text = "Comenzar  →";
            btnBienvenida.UseVisualStyleBackColor = false;
            btnBienvenida.Click += btnBienvenida_Click;
            // 
            // panelAcento
            // 
            panelAcento.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            panelAcento.Dock = System.Windows.Forms.DockStyle.Top;
            panelAcento.Location = new System.Drawing.Point(0, 0);
            panelAcento.Name = "panelAcento";
            panelAcento.Size = new System.Drawing.Size(650, 6);
            panelAcento.TabIndex = 1;
            // 
            // FrmBienvenida
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(246, 245, 242);
            ClientSize = new System.Drawing.Size(751, 478);
            Controls.Add(layoutPrincipal);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(650, 420);
            Name = "FrmBienvenida";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Staffly | Bienvenida";
            layoutPrincipal.ResumeLayout(false);
            panelTarjeta.ResumeLayout(false);
            layoutTarjeta.ResumeLayout(false);
            layoutContenido.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
