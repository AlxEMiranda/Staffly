namespace Staffly
{
    partial class FrmDashboard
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            dashboardCard3 = new Staffly.Componentes.DashboardCard();
            dashboardCard2 = new Staffly.Componentes.DashboardCard();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            dashboardCard1 = new Staffly.Componentes.DashboardCard();
            dashboardDonutChart1 = new Staffly.Componentes.DashboardDonutChart();
            dashboardUserList1 = new Staffly.Componentes.DashboardUserList();
            dashboardBarList1 = new Staffly.Componentes.DashboardBarList();
            dashboardBarList2 = new Staffly.Componentes.DashboardBarList();
            panel1 = new System.Windows.Forms.Panel();
            dgvColaboradores = new Staffly.Componentes.TablaEstilizada();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.81F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.81F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.81F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.57F));
            tableLayoutPanel1.Controls.Add(dashboardCard3, 2, 1);
            tableLayoutPanel1.Controls.Add(dashboardCard2, 1, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(dashboardCard1, 0, 1);
            tableLayoutPanel1.Controls.Add(dashboardDonutChart1, 2, 2);
            tableLayoutPanel1.Controls.Add(dashboardUserList1, 3, 1);
            tableLayoutPanel1.Controls.Add(dashboardBarList1, 1, 2);
            tableLayoutPanel1.Controls.Add(dashboardBarList2, 0, 2);
            tableLayoutPanel1.Controls.Add(panel1, 0, 3);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(15, 0, 15, 15);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1364, 653);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dashboardCard3
            // 
            dashboardCard3.BackColor = System.Drawing.Color.Transparent;
            dashboardCard3.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dashboardCard3.BorderRadius = 15;
            dashboardCard3.BorderThickness = 1;
            dashboardCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardCard3.FillColor = System.Drawing.Color.WhiteSmoke;
            dashboardCard3.Location = new System.Drawing.Point(649, 70);
            dashboardCard3.MainValue = "0";
            dashboardCard3.MainValueColor = System.Drawing.Color.Black;
            dashboardCard3.Margin = new System.Windows.Forms.Padding(0, 10, 15, 0);
            dashboardCard3.Name = "dashboardCard3";
            dashboardCard3.SecondaryText = "registrados";
            dashboardCard3.SecondaryTextColor = System.Drawing.Color.Black;
            dashboardCard3.ShowBorder = true;
            dashboardCard3.Size = new System.Drawing.Size(302, 90);
            dashboardCard3.TabIndex = 2;
            dashboardCard3.Title = "Inactivos";
            dashboardCard3.TitleColor = System.Drawing.Color.Black;
            // 
            // dashboardCard2
            // 
            dashboardCard2.BackColor = System.Drawing.Color.Transparent;
            dashboardCard2.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dashboardCard2.BorderRadius = 15;
            dashboardCard2.BorderThickness = 1;
            dashboardCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardCard2.FillColor = System.Drawing.Color.WhiteSmoke;
            dashboardCard2.Location = new System.Drawing.Point(332, 70);
            dashboardCard2.MainValue = "0";
            dashboardCard2.MainValueColor = System.Drawing.Color.Black;
            dashboardCard2.Margin = new System.Windows.Forms.Padding(0, 10, 15, 0);
            dashboardCard2.Name = "dashboardCard2";
            dashboardCard2.SecondaryText = "registrados";
            dashboardCard2.SecondaryTextColor = System.Drawing.Color.Black;
            dashboardCard2.ShowBorder = true;
            dashboardCard2.Size = new System.Drawing.Size(302, 90);
            dashboardCard2.TabIndex = 1;
            dashboardCard2.Title = "Activos";
            dashboardCard2.TitleColor = System.Drawing.Color.Black;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel2, 2);
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label2, 0, 1);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(15, 0);
            tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.Size = new System.Drawing.Size(634, 60);
            tableLayoutPanel2.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.Location = new System.Drawing.Point(0, 0);
            label1.Margin = new System.Windows.Forms.Padding(0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(634, 31);
            label1.TabIndex = 0;
            label1.Text = "Panel principal";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = System.Windows.Forms.DockStyle.Fill;
            label2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            label2.Location = new System.Drawing.Point(3, 31);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(628, 29);
            label2.TabIndex = 1;
            label2.Text = "Resumen de la gestión de hojas de vida";
            // 
            // dashboardCard1
            // 
            dashboardCard1.BackColor = System.Drawing.Color.Transparent;
            dashboardCard1.BorderColor = System.Drawing.Color.FromArgb(230, 230, 230);
            dashboardCard1.BorderRadius = 15;
            dashboardCard1.BorderThickness = 0;
            dashboardCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardCard1.FillColor = System.Drawing.Color.FromArgb(245, 183, 49);
            dashboardCard1.Location = new System.Drawing.Point(15, 70);
            dashboardCard1.MainValue = "0";
            dashboardCard1.MainValueColor = System.Drawing.Color.Black;
            dashboardCard1.Margin = new System.Windows.Forms.Padding(0, 10, 15, 0);
            dashboardCard1.Name = "dashboardCard1";
            dashboardCard1.SecondaryText = "registrados";
            dashboardCard1.SecondaryTextColor = System.Drawing.Color.Black;
            dashboardCard1.Size = new System.Drawing.Size(302, 90);
            dashboardCard1.TabIndex = 0;
            dashboardCard1.Title = "Total de colaboradores";
            dashboardCard1.TitleColor = System.Drawing.Color.Black;
            // 
            // dashboardDonutChart1
            // 
            dashboardDonutChart1.BackColor = System.Drawing.Color.Transparent;
            dashboardDonutChart1.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dashboardDonutChart1.BottomDescription = "descripción inferior";
            dashboardDonutChart1.CenterSubtext = "subtexto";
            dashboardDonutChart1.ColorActive = System.Drawing.Color.FromArgb(242, 175, 45);
            dashboardDonutChart1.ColorRest = System.Drawing.Color.FromArgb(242, 241, 236);
            dashboardDonutChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardDonutChart1.FillColor = System.Drawing.Color.WhiteSmoke;
            dashboardDonutChart1.Location = new System.Drawing.Point(649, 175);
            dashboardDonutChart1.MainTitle = "";
            dashboardDonutChart1.Margin = new System.Windows.Forms.Padding(0, 15, 15, 0);
            dashboardDonutChart1.Name = "dashboardDonutChart1";
            dashboardDonutChart1.Series1Label = "Serie 1";
            dashboardDonutChart1.Series2Label = "Serie 2";
            dashboardDonutChart1.Size = new System.Drawing.Size(302, 175);
            dashboardDonutChart1.TabIndex = 10;
            dashboardDonutChart1.ValueActive = 0;
            dashboardDonutChart1.ValueRest = 0;
            // 
            // dashboardUserList1
            // 
            dashboardUserList1.BackColor = System.Drawing.Color.Transparent;
            dashboardUserList1.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dashboardUserList1.BottomDescription = "1 administrador y 6 operadores";
            dashboardUserList1.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardUserList1.FillColor = System.Drawing.Color.WhiteSmoke;
            dashboardUserList1.Location = new System.Drawing.Point(969, 63);
            dashboardUserList1.MainTitle = "Usuarios del sistema";
            dashboardUserList1.Name = "dashboardUserList1";
            dashboardUserList1.Padding = new System.Windows.Forms.Padding(12, 52, 12, 45);
            tableLayoutPanel1.SetRowSpan(dashboardUserList1, 3);
            dashboardUserList1.Size = new System.Drawing.Size(377, 572);
            dashboardUserList1.TabIndex = 11;
            dashboardUserList1.TopRightText = "2 en línea";
            // 
            // dashboardBarList1
            // 
            dashboardBarList1.BackColor = System.Drawing.Color.Transparent;
            dashboardBarList1.BarColor = System.Drawing.Color.FromArgb(242, 175, 45);
            dashboardBarList1.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dashboardBarList1.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardBarList1.FillColor = System.Drawing.Color.WhiteSmoke;
            dashboardBarList1.Location = new System.Drawing.Point(332, 175);
            dashboardBarList1.Margin = new System.Windows.Forms.Padding(0, 15, 15, 0);
            dashboardBarList1.MaxValue = 50;
            dashboardBarList1.Name = "dashboardBarList1";
            dashboardBarList1.Size = new System.Drawing.Size(302, 175);
            dashboardBarList1.TabIndex = 12;
            dashboardBarList1.Title = "Título del Gráfico";
            dashboardBarList1.TopRightLabel = "128";
            // 
            // dashboardBarList2
            // 
            dashboardBarList2.BackColor = System.Drawing.Color.Transparent;
            dashboardBarList2.BarColor = System.Drawing.Color.FromArgb(242, 175, 45);
            dashboardBarList2.BorderColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dashboardBarList2.Dock = System.Windows.Forms.DockStyle.Fill;
            dashboardBarList2.FillColor = System.Drawing.Color.WhiteSmoke;
            dashboardBarList2.Location = new System.Drawing.Point(15, 175);
            dashboardBarList2.Margin = new System.Windows.Forms.Padding(0, 15, 15, 0);
            dashboardBarList2.MaxValue = 50;
            dashboardBarList2.Name = "dashboardBarList2";
            dashboardBarList2.Size = new System.Drawing.Size(302, 175);
            dashboardBarList2.TabIndex = 13;
            dashboardBarList2.Title = "Título del Gráfico";
            dashboardBarList2.TopRightLabel = "128";
            // 
            // panel1
            // 
            tableLayoutPanel1.SetColumnSpan(panel1, 3);
            panel1.Controls.Add(dgvColaboradores);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(15, 365);
            panel1.Margin = new System.Windows.Forms.Padding(0, 15, 15, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(936, 273);
            panel1.TabIndex = 14;
            // 
            // dgvColaboradores
            // 
            dgvColaboradores.AllowUserToAddRows = false;
            dgvColaboradores.AllowUserToDeleteRows = false;
            dgvColaboradores.AllowUserToResizeRows = false;
            dgvColaboradores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvColaboradores.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dgvColaboradores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvColaboradores.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvColaboradores.ColorBordeTarjeta = System.Drawing.Color.FromArgb(235, 233, 225);
            dgvColaboradores.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            dgvColaboradores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvColaboradores.ColumnHeadersHeight = 44;
            dgvColaboradores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(249, 248, 244);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvColaboradores.DefaultCellStyle = dataGridViewCellStyle2;
            dgvColaboradores.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvColaboradores.EnableHeadersVisualStyles = false;
            dgvColaboradores.GridColor = System.Drawing.Color.FromArgb(235, 233, 225);
            dgvColaboradores.Location = new System.Drawing.Point(0, 0);
            dgvColaboradores.Margin = new System.Windows.Forms.Padding(0);
            dgvColaboradores.MultiSelect = false;
            dgvColaboradores.Name = "dgvColaboradores";
            dgvColaboradores.ReadOnly = true;
            dgvColaboradores.RowHeadersVisible = false;
            dgvColaboradores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvColaboradores.Size = new System.Drawing.Size(936, 273);
            dgvColaboradores.TabIndex = 7;
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1364, 653);
            Controls.Add(tableLayoutPanel1);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "FrmDashboard";
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvColaboradores).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Componentes.DashboardCard dashboardCard1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Componentes.DashboardCard dashboardCard3;
        private Componentes.DashboardCard dashboardCard2;
        private Componentes.DashboardDonutChart dashboardDonutChart1;
        private Componentes.DashboardUserList dashboardUserList1;
        private Componentes.DashboardBarList dashboardBarList1;
        private Componentes.DashboardBarList dashboardBarList2;
        private System.Windows.Forms.Panel panel1;
        private Componentes.TablaEstilizada dgvColaboradores;
    }
}