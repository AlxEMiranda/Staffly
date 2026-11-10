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
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            customTitleBar1 = new Staffly.Componentes.CustomTitleBar();
            customHeaderBar1 = new Staffly.Componentes.CustomHeaderBar();
            panelContenido = new System.Windows.Forms.Panel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(customTitleBar1, 0, 0);
            tableLayoutPanel1.Controls.Add(customHeaderBar1, 0, 1);
            tableLayoutPanel1.Controls.Add(panelContenido, 0, 2);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1380, 788);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // customTitleBar1
            // 
            customTitleBar1.BackColor = System.Drawing.Color.WhiteSmoke;
            customTitleBar1.ButtonHoverColor = System.Drawing.Color.FromArgb(235, 230, 218);
            customTitleBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            customTitleBar1.DotColor = System.Drawing.Color.FromArgb(245, 158, 27);
            customTitleBar1.FormRadius = 15;
            customTitleBar1.Location = new System.Drawing.Point(0, 0);
            customTitleBar1.Margin = new System.Windows.Forms.Padding(0);
            customTitleBar1.Name = "customTitleBar1";
            customTitleBar1.ShowCloseButton = true;
            customTitleBar1.ShowMaximizeButton = true;
            customTitleBar1.ShowMinimizeButton = true;
            customTitleBar1.Size = new System.Drawing.Size(1380, 35);
            customTitleBar1.TabIndex = 0;
            // 
            // customHeaderBar1
            // 
            customHeaderBar1.AvatarColor = System.Drawing.Color.FromArgb(38, 40, 43);
            customHeaderBar1.AvatarTextColor = System.Drawing.Color.FromArgb(251, 201, 74);
            customHeaderBar1.BackColor = System.Drawing.Color.White;
            customHeaderBar1.BadgeColor = System.Drawing.Color.FromArgb(245, 158, 27);
            customHeaderBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            customHeaderBar1.HoverColor = System.Drawing.Color.FromArgb(245, 241, 230);
            customHeaderBar1.Items = new string[]
    {
    "Inicio",
    "Colaboradores",
    "Búsqueda",
    "Usuarios",
    "Historial"
    };
            customHeaderBar1.Location = new System.Drawing.Point(0, 35);
            customHeaderBar1.Margin = new System.Windows.Forms.Padding(0);
            customHeaderBar1.Name = "customHeaderBar1";
            customHeaderBar1.NavBarBorderColor = System.Drawing.Color.FromArgb(233, 228, 214);
            customHeaderBar1.NavBarFillColor = System.Drawing.Color.White;
            customHeaderBar1.NavButtonColor = System.Drawing.Color.Transparent;
            customHeaderBar1.NavHoverColor = System.Drawing.Color.FromArgb(245, 241, 230);
            customHeaderBar1.NavTextColor = System.Drawing.Color.FromArgb(38, 40, 43);
            customHeaderBar1.PillBorderColor = System.Drawing.Color.FromArgb(233, 228, 214);
            customHeaderBar1.PillFillColor = System.Drawing.Color.White;
            customHeaderBar1.SelectedFillColor = System.Drawing.Color.FromArgb(38, 40, 43);
            customHeaderBar1.SelectedTextColor = System.Drawing.Color.White;
            customHeaderBar1.SidePadding = 15;
            customHeaderBar1.Size = new System.Drawing.Size(1380, 81);
            customHeaderBar1.SubTextColor = System.Drawing.Color.FromArgb(107, 111, 118);
            customHeaderBar1.TabIndex = 1;
            customHeaderBar1.TextColor = System.Drawing.Color.FromArgb(38, 40, 43);
            // 
            // panelContenido
            // 
            panelContenido.BackColor = System.Drawing.Color.White;
            panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            panelContenido.Location = new System.Drawing.Point(0, 116);
            panelContenido.Margin = new System.Windows.Forms.Padding(0);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new System.Drawing.Size(1380, 672);
            panelContenido.TabIndex = 2;
            // 
            // FrmContenedor
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1380, 788);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "FrmContenedor";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Componentes.CustomTitleBar customTitleBar1;
        private Componentes.CustomHeaderBar customHeaderBar1;
        private System.Windows.Forms.Panel panelContenido;
    }
}

