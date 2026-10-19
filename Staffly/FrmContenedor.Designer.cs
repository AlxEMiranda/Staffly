namespace Staffly
{
    partial class FrmContenedor
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.customTitleBar1 = new Staffly.Componentes.CustomTitleBar();
            this.customHeaderBar1 = new Staffly.Componentes.CustomHeaderBar();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.customTitleBar1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.customHeaderBar1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panelContenido, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1280, 705);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // customTitleBar1
            // 
            this.customTitleBar1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.customTitleBar1.ButtonHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(218)))));
            this.customTitleBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customTitleBar1.DotColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(27)))));
            this.customTitleBar1.FormRadius = 15;
            this.customTitleBar1.Location = new System.Drawing.Point(0, 0);
            this.customTitleBar1.Margin = new System.Windows.Forms.Padding(0);
            this.customTitleBar1.Name = "customTitleBar1";
            this.customTitleBar1.ShowCloseButton = true;
            this.customTitleBar1.ShowMaximizeButton = true;
            this.customTitleBar1.ShowMinimizeButton = true;
            this.customTitleBar1.Size = new System.Drawing.Size(1280, 30);
            this.customTitleBar1.TabIndex = 0;
            // 
            // customHeaderBar1
            // 
            this.customHeaderBar1.AvatarColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            this.customHeaderBar1.AvatarTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(201)))), ((int)(((byte)(74)))));
            this.customHeaderBar1.BackColor = System.Drawing.Color.White;
            this.customHeaderBar1.BadgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(27)))));
            this.customHeaderBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customHeaderBar1.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(230)))));
            this.customHeaderBar1.Items = new string[] {
        "Inicio",
        "Colaboradores",
        "Búsqueda",
        "Usuarios",
        "Historial"};
            this.customHeaderBar1.Location = new System.Drawing.Point(0, 30);
            this.customHeaderBar1.Margin = new System.Windows.Forms.Padding(0);
            this.customHeaderBar1.Name = "customHeaderBar1";
            this.customHeaderBar1.NavBarBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(228)))), ((int)(((byte)(214)))));
            this.customHeaderBar1.NavBarFillColor = System.Drawing.Color.White;
            this.customHeaderBar1.NavButtonColor = System.Drawing.Color.Transparent;
            this.customHeaderBar1.NavHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(230)))));
            this.customHeaderBar1.NavTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            this.customHeaderBar1.PillBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(228)))), ((int)(((byte)(214)))));
            this.customHeaderBar1.PillFillColor = System.Drawing.Color.White;
            this.customHeaderBar1.SelectedFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            this.customHeaderBar1.SelectedTextColor = System.Drawing.Color.White;
            this.customHeaderBar1.SidePadding = 15;
            this.customHeaderBar1.Size = new System.Drawing.Size(1280, 70);
            this.customHeaderBar1.SubTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(111)))), ((int)(((byte)(118)))));
            this.customHeaderBar1.TabIndex = 1;
            this.customHeaderBar1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            // 
            // panelContenido
            // 
            this.panelContenido.BackColor = System.Drawing.Color.White;
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(0, 100);
            this.panelContenido.Margin = new System.Windows.Forms.Padding(0);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(1280, 605);
            this.panelContenido.TabIndex = 2;
            // 
            // FrmContenedor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 705);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmContenedor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Componentes.CustomTitleBar customTitleBar1;
        private Componentes.CustomHeaderBar customHeaderBar1;
        private System.Windows.Forms.Panel panelContenido;
    }
}

