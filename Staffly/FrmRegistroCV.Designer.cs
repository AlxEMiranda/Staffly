namespace Staffly
{
    partial class FrmRegistroCV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistroCV));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.customTitleBar4 = new Staffly.Componentes.CustomTitleBar();
            this.formStepper1 = new Staffly.Componentes.FormStepper();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel1.Controls.Add(this.customTitleBar4, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.formStepper1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(877, 518);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // customTitleBar4
            // 
            this.customTitleBar4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.customTitleBar4.ButtonHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(218)))));
            this.tableLayoutPanel1.SetColumnSpan(this.customTitleBar4, 2);
            this.customTitleBar4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customTitleBar4.DotColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(27)))));
            this.customTitleBar4.FormRadius = 15;
            this.customTitleBar4.Location = new System.Drawing.Point(0, 0);
            this.customTitleBar4.Margin = new System.Windows.Forms.Padding(0);
            this.customTitleBar4.Name = "customTitleBar4";
            this.customTitleBar4.ShowCloseButton = true;
            this.customTitleBar4.ShowMaximizeButton = true;
            this.customTitleBar4.ShowMinimizeButton = true;
            this.customTitleBar4.Size = new System.Drawing.Size(877, 30);
            this.customTitleBar4.TabIndex = 0;
            // 
            // formStepper1
            // 
            this.formStepper1.BackColor = System.Drawing.Color.Transparent;
            this.formStepper1.ColorActive = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(175)))), ((int)(((byte)(45)))));
            this.formStepper1.ColorActiveBg = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(247)))), ((int)(((byte)(227)))));
            this.formStepper1.ColorCompleted = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(114)))), ((int)(((byte)(114)))));
            this.formStepper1.ColorPending = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(218)))), ((int)(((byte)(210)))));
            this.formStepper1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formStepper1.Location = new System.Drawing.Point(5, 50);
            this.formStepper1.Margin = new System.Windows.Forms.Padding(5, 20, 10, 20);
            this.formStepper1.Name = "formStepper1";
            this.tableLayoutPanel1.SetRowSpan(this.formStepper1, 2);
            this.formStepper1.Size = new System.Drawing.Size(291, 448);
            this.formStepper1.Steps = ((System.Collections.Generic.List<string>)(resources.GetObject("formStepper1.Steps")));
            this.formStepper1.TabIndex = 1;
            // 
            // FrmRegistroCV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(877, 518);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmRegistroCV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmRegistroCV";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Componentes.CustomTitleBar customTitleBar4;
        private Componentes.FormStepper formStepper1;
    }
}