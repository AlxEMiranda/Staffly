namespace Staffly
{
    partial class FrmRecuperarCorreo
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
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            customTitleBar1 = new Staffly.Componentes.CustomTitleBar();
            panel1 = new System.Windows.Forms.Panel();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            btnEnviarPin = new Staffly.Componentes.RoundedButton();
            txtUsuario = new Staffly.Componentes.CustomTextBox();
            requiredLabel3 = new Staffly.Componentes.RequiredLabel();
            tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            label4 = new System.Windows.Forms.Label();
            roundedButton2 = new Staffly.Componentes.RoundedButton();
            lblVolverInicioSesion = new System.Windows.Forms.Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            tableLayoutPanel1.Controls.Add(customTitleBar1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 1);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new System.Drawing.Size(569, 617);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // customTitleBar1
            // 
            customTitleBar1.BackColor = System.Drawing.Color.FromArgb(235, 230, 218);
            customTitleBar1.ButtonHoverColor = System.Drawing.Color.WhiteSmoke;
            customTitleBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            customTitleBar1.DotColor = System.Drawing.Color.FromArgb(245, 158, 27);
            customTitleBar1.FormRadius = 15;
            customTitleBar1.Location = new System.Drawing.Point(0, 0);
            customTitleBar1.Margin = new System.Windows.Forms.Padding(0);
            customTitleBar1.Name = "customTitleBar1";
            customTitleBar1.ShowCloseButton = true;
            customTitleBar1.ShowMaximizeButton = true;
            customTitleBar1.ShowMinimizeButton = true;
            customTitleBar1.Size = new System.Drawing.Size(569, 35);
            customTitleBar1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.White;
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(0, 35);
            panel1.Margin = new System.Windows.Forms.Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(569, 582);
            panel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(btnEnviarPin, 0, 4);
            tableLayoutPanel2.Controls.Add(txtUsuario, 0, 3);
            tableLayoutPanel2.Controls.Add(requiredLabel3, 0, 2);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Controls.Add(lblVolverInicioSesion, 0, 5);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Padding = new System.Windows.Forms.Padding(76, 58, 76, 46);
            tableLayoutPanel2.RowCount = 7;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            tableLayoutPanel2.Size = new System.Drawing.Size(569, 582);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // btnEnviarPin
            // 
            btnEnviarPin.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnEnviarPin.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            btnEnviarPin.BorderRadius = 30;
            btnEnviarPin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEnviarPin.FlatAppearance.BorderSize = 0;
            btnEnviarPin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEnviarPin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnEnviarPin.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            btnEnviarPin.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            btnEnviarPin.Location = new System.Drawing.Point(76, 416);
            btnEnviarPin.Margin = new System.Windows.Forms.Padding(0, 52, 0, 0);
            btnEnviarPin.Name = "btnEnviarPin";
            btnEnviarPin.NormalBackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            btnEnviarPin.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            btnEnviarPin.Size = new System.Drawing.Size(417, 58);
            btnEnviarPin.TabIndex = 15;
            btnEnviarPin.Text = "Enviar PIN";
            btnEnviarPin.UseVisualStyleBackColor = false;
            btnEnviarPin.Click += btnEnviarPin_Click;
            // 
            // txtUsuario
            // 
            txtUsuario.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtUsuario.BackColor = System.Drawing.Color.Transparent;
            txtUsuario.BackColorFocus = System.Drawing.Color.White;
            txtUsuario.BorderColorFocus = System.Drawing.Color.FromArgb(242, 175, 45);
            txtUsuario.Cursor = System.Windows.Forms.Cursors.IBeam;
            txtUsuario.GlowColor = System.Drawing.Color.FromArgb(242, 175, 45);
            txtUsuario.GlowSize = 3;
            txtUsuario.InputMask = "";
            txtUsuario.Location = new System.Drawing.Point(76, 303);
            txtUsuario.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "";
            txtUsuario.ReadOnly = false;
            txtUsuario.ReadOnlyBackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            txtUsuario.ReadOnlyBorderColor = System.Drawing.Color.FromArgb(210, 210, 210);
            txtUsuario.ReadOnlyForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            txtUsuario.Size = new System.Drawing.Size(417, 58);
            txtUsuario.TabIndex = 12;
            txtUsuario.UseSystemPasswordChar = false;
            txtUsuario.KeyPress += txtUsuario_KeyPress;
            // 
            // requiredLabel3
            // 
            requiredLabel3.AsteriskColor = System.Drawing.Color.FromArgb(215, 59, 62);
            requiredLabel3.AutoSize = true;
            requiredLabel3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            requiredLabel3.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            requiredLabel3.Location = new System.Drawing.Point(76, 283);
            requiredLabel3.Margin = new System.Windows.Forms.Padding(0, 52, 0, 0);
            requiredLabel3.Name = "requiredLabel3";
            requiredLabel3.Padding = new System.Windows.Forms.Padding(0, 0, 9, 0);
            requiredLabel3.Size = new System.Drawing.Size(76, 17);
            requiredLabel3.TabIndex = 11;
            requiredLabel3.Text = "Usuario";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(label1, 0, 0);
            tableLayoutPanel4.Controls.Add(label2, 0, 1);
            tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel4.Location = new System.Drawing.Point(76, 150);
            tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel4.Size = new System.Drawing.Size(417, 81);
            tableLayoutPanel4.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            label1.Location = new System.Drawing.Point(0, 0);
            label1.Margin = new System.Windows.Forms.Padding(0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(263, 32);
            label1.TabIndex = 0;
            label1.Text = "Recuperar contraseña";
            // 
            // label2
            // 
            label2.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            label2.Location = new System.Drawing.Point(0, 39);
            label2.Margin = new System.Windows.Forms.Padding(0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(417, 34);
            label2.TabIndex = 1;
            label2.Text = "Escribe tu usuario y te enviaremos un PIN de 6 dígitos al correo registrado.";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(label4, 1, 0);
            tableLayoutPanel3.Controls.Add(roundedButton2, 0, 0);
            tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(76, 58);
            tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 35);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel3.Size = new System.Drawing.Size(417, 57);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // label4
            // 
            label4.Anchor = System.Windows.Forms.AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            label4.ForeColor = System.Drawing.SystemColors.ControlDark;
            label4.Location = new System.Drawing.Point(341, 20);
            label4.Margin = new System.Windows.Forms.Padding(0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(76, 17);
            label4.TabIndex = 2;
            label4.Text = "Paso 1 de 3";
            // 
            // roundedButton2
            // 
            roundedButton2.BackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            roundedButton2.BorderColor = System.Drawing.Color.FromArgb(233, 230, 222);
            roundedButton2.BorderRadius = 30;
            roundedButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            roundedButton2.FlatAppearance.BorderSize = 0;
            roundedButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            roundedButton2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            roundedButton2.ForeColor = System.Drawing.Color.FromArgb(31, 29, 26);
            roundedButton2.HoverBackColor = System.Drawing.Color.FromArgb(217, 154, 20);
            roundedButton2.Location = new System.Drawing.Point(4, 3);
            roundedButton2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            roundedButton2.Name = "roundedButton2";
            roundedButton2.NormalBackColor = System.Drawing.Color.FromArgb(245, 183, 49);
            roundedButton2.PressedBackColor = System.Drawing.Color.FromArgb(184, 138, 16);
            roundedButton2.Size = new System.Drawing.Size(52, 52);
            roundedButton2.TabIndex = 3;
            roundedButton2.UseVisualStyleBackColor = false;
            // 
            // lblVolverInicioSesion
            // 
            lblVolverInicioSesion.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            lblVolverInicioSesion.AutoSize = true;
            lblVolverInicioSesion.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblVolverInicioSesion.ForeColor = System.Drawing.Color.Teal;
            lblVolverInicioSesion.Location = new System.Drawing.Point(203, 506);
            lblVolverInicioSesion.Margin = new System.Windows.Forms.Padding(0, 32, 0, 0);
            lblVolverInicioSesion.Name = "lblVolverInicioSesion";
            lblVolverInicioSesion.Size = new System.Drawing.Size(162, 17);
            lblVolverInicioSesion.TabIndex = 14;
            lblVolverInicioSesion.Text = "Volver al inicio de sesión\r\n";
            lblVolverInicioSesion.Click += lblVolverInicioSesion_Click;
            // 
            // FrmRecuperarCorreo
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(569, 617);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "FrmRecuperarCorreo";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "FrmRecuperarCorreo";
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private Componentes.CustomTitleBar customTitleBar1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Componentes.RequiredLabel requiredLabel3;
        private Componentes.CustomTextBox txtUsuario;
        private System.Windows.Forms.Label lblVolverInicioSesion;
        private Componentes.RoundedButton btnEnviarPin;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label4;
        private Componentes.RoundedButton roundedButton2;
    }
}