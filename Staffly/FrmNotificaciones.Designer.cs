
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    partial class FrmNotificaciones
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlMain;
        private Panel pnlSidebar;
        private Panel pnlFilters;
        private Panel pnlList;
        private Panel pnlSummary;
        private Panel pnlPrefs;
        private Panel pnlSidebarGap;

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblResumenTitulo;
        private Label lblResumenTotal;
        private Label lblPrefTitulo;
        private Label lblEmpty;
        private Label lblColaboradores;
        private Label lblUsuarios;
        private Label lblSistema;

        private Button btnTodas;
        private Button btnSinLeer;
        private Button btnColaboradores;
        private Button btnUsuarios;
        private Button btnSistema;
        private Button btnMarcarTodas;
        private Button btnConfigurar;
        private Button btnMasOpciones;
        private Button btnVerAnteriores;

        private FlowLayoutPanel flpNotificaciones;

        private CheckBox chkEmergentes;
        private CheckBox chkSonido;
        private CheckBox chkSolicitudes;

        private ProgressBar prgColaboradores;
        private ProgressBar prgUsuarios;
        private ProgressBar prgSistema;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnMarcarTodas = new Button();
            btnConfigurar = new Button();
            pnlBody = new Panel();
            pnlMain = new Panel();
            pnlList = new Panel();
            flpNotificaciones = new FlowLayoutPanel();
            lblEmpty = new Label();
            btnVerAnteriores = new Button();
            pnlFilters = new Panel();
            btnTodas = new Button();
            btnSinLeer = new Button();
            btnColaboradores = new Button();
            btnUsuarios = new Button();
            btnSistema = new Button();
            pnlSidebar = new Panel();
            pnlPrefs = new Panel();
            lblPrefTitulo = new Label();
            chkEmergentes = new CheckBox();
            chkSonido = new CheckBox();
            chkSolicitudes = new CheckBox();
            btnMasOpciones = new Button();
            pnlSidebarGap = new Panel();
            pnlSummary = new Panel();
            lblResumenTitulo = new Label();
            lblResumenTotal = new Label();
            lblColaboradores = new Label();
            prgColaboradores = new ProgressBar();
            lblUsuarios = new Label();
            prgUsuarios = new ProgressBar();
            lblSistema = new Label();
            prgSistema = new ProgressBar();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlList.SuspendLayout();
            flpNotificaciones.SuspendLayout();
            pnlFilters.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlPrefs.SuspendLayout();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(250, 249, 246);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSubtitulo);
            pnlHeader.Controls.Add(btnMarcarTodas);
            pnlHeader.Controls.Add(btnConfigurar);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(28, 22, 28, 12);
            pnlHeader.Size = new Size(934, 110);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 23F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(35, 35, 35);
            lblTitulo.Location = new Point(30, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(219, 42);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Notificaciones";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(120, 120, 120);
            lblSubtitulo.Location = new Point(32, 65);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(201, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Avisos de lo que ocurre en el sistema";
            // 
            // btnMarcarTodas
            // 
            btnMarcarTodas.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMarcarTodas.BackColor = Color.White;
            btnMarcarTodas.Cursor = Cursors.Hand;
            btnMarcarTodas.FlatAppearance.BorderColor = Color.FromArgb(230, 226, 218);
            btnMarcarTodas.FlatStyle = FlatStyle.Flat;
            btnMarcarTodas.ForeColor = Color.FromArgb(55, 55, 55);
            btnMarcarTodas.Location = new Point(1504, 26);
            btnMarcarTodas.Name = "btnMarcarTodas";
            btnMarcarTodas.Size = new Size(180, 36);
            btnMarcarTodas.TabIndex = 2;
            btnMarcarTodas.Text = "Marcar todas como leídas";
            btnMarcarTodas.UseVisualStyleBackColor = false;
            // 
            // btnConfigurar
            // 
            btnConfigurar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfigurar.BackColor = Color.White;
            btnConfigurar.Cursor = Cursors.Hand;
            btnConfigurar.FlatAppearance.BorderColor = Color.FromArgb(230, 226, 218);
            btnConfigurar.FlatStyle = FlatStyle.Flat;
            btnConfigurar.ForeColor = Color.FromArgb(55, 55, 55);
            btnConfigurar.Location = new Point(1694, 26);
            btnConfigurar.Name = "btnConfigurar";
            btnConfigurar.Size = new Size(156, 36);
            btnConfigurar.TabIndex = 3;
            btnConfigurar.Text = "Configurar avisos";
            btnConfigurar.UseVisualStyleBackColor = false;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(250, 249, 246);
            pnlBody.Controls.Add(pnlMain);
            pnlBody.Controls.Add(pnlSidebar);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 110);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(28, 0, 28, 24);
            pnlBody.Size = new Size(934, 501);
            pnlBody.TabIndex = 0;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.White;
            pnlMain.Controls.Add(pnlList);
            pnlMain.Controls.Add(btnVerAnteriores);
            pnlMain.Controls.Add(pnlFilters);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(28, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(16);
            pnlMain.Size = new Size(608, 477);
            pnlMain.TabIndex = 0;
            // 
            // pnlList
            // 
            pnlList.BackColor = Color.White;
            pnlList.Controls.Add(flpNotificaciones);
            pnlList.Dock = DockStyle.Fill;
            pnlList.Location = new Point(16, 78);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(576, 349);
            pnlList.TabIndex = 0;
            // 
            // flpNotificaciones
            // 
            flpNotificaciones.AutoScroll = true;
            flpNotificaciones.BackColor = Color.White;
            flpNotificaciones.Controls.Add(lblEmpty);
            flpNotificaciones.Dock = DockStyle.Fill;
            flpNotificaciones.FlowDirection = FlowDirection.TopDown;
            flpNotificaciones.Location = new Point(0, 0);
            flpNotificaciones.Name = "flpNotificaciones";
            flpNotificaciones.Padding = new Padding(0, 8, 3, 4);
            flpNotificaciones.Size = new Size(576, 349);
            flpNotificaciones.TabIndex = 0;
            flpNotificaciones.WrapContents = false;
            // 
            // lblEmpty
            // 
            lblEmpty.AutoSize = true;
            lblEmpty.ForeColor = Color.Gray;
            lblEmpty.Location = new Point(12, 20);
            lblEmpty.Margin = new Padding(12);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Size = new Size(195, 15);
            lblEmpty.TabIndex = 0;
            lblEmpty.Text = "No hay notificaciones para mostrar.";
            lblEmpty.Visible = false;
            // 
            // btnVerAnteriores
            // 
            btnVerAnteriores.BackColor = Color.White;
            btnVerAnteriores.Cursor = Cursors.Hand;
            btnVerAnteriores.Dock = DockStyle.Bottom;
            btnVerAnteriores.FlatAppearance.BorderSize = 0;
            btnVerAnteriores.FlatStyle = FlatStyle.Flat;
            btnVerAnteriores.ForeColor = Color.FromArgb(35, 120, 111);
            btnVerAnteriores.Location = new Point(16, 427);
            btnVerAnteriores.Name = "btnVerAnteriores";
            btnVerAnteriores.Size = new Size(576, 34);
            btnVerAnteriores.TabIndex = 1;
            btnVerAnteriores.Text = "Ver notificaciones anteriores";
            btnVerAnteriores.UseVisualStyleBackColor = false;
            // 
            // pnlFilters
            // 
            pnlFilters.BackColor = Color.White;
            pnlFilters.Controls.Add(btnTodas);
            pnlFilters.Controls.Add(btnSinLeer);
            pnlFilters.Controls.Add(btnColaboradores);
            pnlFilters.Controls.Add(btnUsuarios);
            pnlFilters.Controls.Add(btnSistema);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(16, 16);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Size = new Size(576, 62);
            pnlFilters.TabIndex = 2;
            // 
            // btnTodas
            // 
            btnTodas.BackColor = Color.FromArgb(32, 32, 32);
            btnTodas.Cursor = Cursors.Hand;
            btnTodas.FlatAppearance.BorderSize = 0;
            btnTodas.FlatStyle = FlatStyle.Flat;
            btnTodas.ForeColor = Color.White;
            btnTodas.Location = new Point(0, 10);
            btnTodas.Name = "btnTodas";
            btnTodas.Size = new Size(90, 35);
            btnTodas.TabIndex = 0;
            btnTodas.Text = "Todas";
            btnTodas.UseVisualStyleBackColor = false;
            // 
            // btnSinLeer
            // 
            btnSinLeer.BackColor = Color.White;
            btnSinLeer.Cursor = Cursors.Hand;
            btnSinLeer.FlatAppearance.BorderColor = Color.FromArgb(230, 226, 218);
            btnSinLeer.FlatStyle = FlatStyle.Flat;
            btnSinLeer.ForeColor = Color.FromArgb(105, 105, 105);
            btnSinLeer.Location = new Point(96, 10);
            btnSinLeer.Name = "btnSinLeer";
            btnSinLeer.Size = new Size(90, 35);
            btnSinLeer.TabIndex = 1;
            btnSinLeer.Text = "Sin leer";
            btnSinLeer.UseVisualStyleBackColor = false;
            // 
            // btnColaboradores
            // 
            btnColaboradores.BackColor = Color.White;
            btnColaboradores.Cursor = Cursors.Hand;
            btnColaboradores.FlatAppearance.BorderColor = Color.FromArgb(230, 226, 218);
            btnColaboradores.FlatStyle = FlatStyle.Flat;
            btnColaboradores.ForeColor = Color.FromArgb(105, 105, 105);
            btnColaboradores.Location = new Point(192, 10);
            btnColaboradores.Name = "btnColaboradores";
            btnColaboradores.Size = new Size(125, 35);
            btnColaboradores.TabIndex = 2;
            btnColaboradores.Text = "Colaboradores";
            btnColaboradores.UseVisualStyleBackColor = false;
            // 
            // btnUsuarios
            // 
            btnUsuarios.BackColor = Color.White;
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.FlatAppearance.BorderColor = Color.FromArgb(230, 226, 218);
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.ForeColor = Color.FromArgb(105, 105, 105);
            btnUsuarios.Location = new Point(323, 10);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(95, 35);
            btnUsuarios.TabIndex = 3;
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.UseVisualStyleBackColor = false;
            // 
            // btnSistema
            // 
            btnSistema.BackColor = Color.White;
            btnSistema.Cursor = Cursors.Hand;
            btnSistema.FlatAppearance.BorderColor = Color.FromArgb(230, 226, 218);
            btnSistema.FlatStyle = FlatStyle.Flat;
            btnSistema.ForeColor = Color.FromArgb(105, 105, 105);
            btnSistema.Location = new Point(424, 10);
            btnSistema.Name = "btnSistema";
            btnSistema.Size = new Size(95, 35);
            btnSistema.TabIndex = 4;
            btnSistema.Text = "Sistema";
            btnSistema.UseVisualStyleBackColor = false;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(250, 249, 246);
            pnlSidebar.Controls.Add(pnlPrefs);
            pnlSidebar.Controls.Add(pnlSidebarGap);
            pnlSidebar.Controls.Add(pnlSummary);
            pnlSidebar.Dock = DockStyle.Right;
            pnlSidebar.Location = new Point(636, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(10, 0, 0, 0);
            pnlSidebar.Size = new Size(270, 477);
            pnlSidebar.TabIndex = 1;
            // 
            // pnlPrefs
            // 
            pnlPrefs.BackColor = Color.White;
            pnlPrefs.Controls.Add(lblPrefTitulo);
            pnlPrefs.Controls.Add(chkEmergentes);
            pnlPrefs.Controls.Add(chkSonido);
            pnlPrefs.Controls.Add(chkSolicitudes);
            pnlPrefs.Controls.Add(btnMasOpciones);
            pnlPrefs.Dock = DockStyle.Top;
            pnlPrefs.Location = new Point(10, 247);
            pnlPrefs.Name = "pnlPrefs";
            pnlPrefs.Padding = new Padding(16);
            pnlPrefs.Size = new Size(260, 245);
            pnlPrefs.TabIndex = 0;
            // 
            // lblPrefTitulo
            // 
            lblPrefTitulo.AutoSize = true;
            lblPrefTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblPrefTitulo.Location = new Point(17, 18);
            lblPrefTitulo.Name = "lblPrefTitulo";
            lblPrefTitulo.Size = new Size(147, 20);
            lblPrefTitulo.TabIndex = 0;
            lblPrefTitulo.Text = "Preferencias rápidas";
            // 
            // chkEmergentes
            // 
            chkEmergentes.AutoSize = true;
            chkEmergentes.Checked = true;
            chkEmergentes.CheckState = CheckState.Checked;
            chkEmergentes.ForeColor = Color.FromArgb(65, 65, 65);
            chkEmergentes.Location = new Point(18, 62);
            chkEmergentes.Name = "chkEmergentes";
            chkEmergentes.Size = new Size(167, 19);
            chkEmergentes.TabIndex = 1;
            chkEmergentes.Text = "Mostrar avisos emergentes";
            // 
            // chkSonido
            // 
            chkSonido.AutoSize = true;
            chkSonido.ForeColor = Color.FromArgb(65, 65, 65);
            chkSonido.Location = new Point(18, 104);
            chkSonido.Name = "chkSonido";
            chkSonido.Size = new Size(145, 19);
            chkSonido.TabIndex = 2;
            chkSonido.Text = "Sonido de notificación";
            // 
            // chkSolicitudes
            // 
            chkSolicitudes.AutoSize = true;
            chkSolicitudes.Checked = true;
            chkSolicitudes.CheckState = CheckState.Checked;
            chkSolicitudes.ForeColor = Color.FromArgb(65, 65, 65);
            chkSolicitudes.Location = new Point(18, 146);
            chkSolicitudes.Name = "chkSolicitudes";
            chkSolicitudes.Size = new Size(210, 19);
            chkSolicitudes.TabIndex = 3;
            chkSolicitudes.Text = "Avisar de solicitudes de contraseña";
            // 
            // btnMasOpciones
            // 
            btnMasOpciones.BackColor = Color.White;
            btnMasOpciones.Cursor = Cursors.Hand;
            btnMasOpciones.FlatAppearance.BorderSize = 0;
            btnMasOpciones.FlatStyle = FlatStyle.Flat;
            btnMasOpciones.ForeColor = Color.FromArgb(35, 120, 111);
            btnMasOpciones.Location = new Point(14, 192);
            btnMasOpciones.Name = "btnMasOpciones";
            btnMasOpciones.Size = new Size(230, 36);
            btnMasOpciones.TabIndex = 4;
            btnMasOpciones.Text = "Más opciones en Configuración";
            btnMasOpciones.UseVisualStyleBackColor = false;
            // 
            // pnlSidebarGap
            // 
            pnlSidebarGap.BackColor = Color.FromArgb(250, 249, 246);
            pnlSidebarGap.Dock = DockStyle.Top;
            pnlSidebarGap.Location = new Point(10, 235);
            pnlSidebarGap.Name = "pnlSidebarGap";
            pnlSidebarGap.Size = new Size(260, 12);
            pnlSidebarGap.TabIndex = 1;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.White;
            pnlSummary.Controls.Add(lblResumenTitulo);
            pnlSummary.Controls.Add(lblResumenTotal);
            pnlSummary.Controls.Add(lblColaboradores);
            pnlSummary.Controls.Add(prgColaboradores);
            pnlSummary.Controls.Add(lblUsuarios);
            pnlSummary.Controls.Add(prgUsuarios);
            pnlSummary.Controls.Add(lblSistema);
            pnlSummary.Controls.Add(prgSistema);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(10, 0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(16);
            pnlSummary.Size = new Size(260, 235);
            pnlSummary.TabIndex = 2;
            // 
            // lblResumenTitulo
            // 
            lblResumenTitulo.AutoSize = true;
            lblResumenTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblResumenTitulo.Location = new Point(17, 17);
            lblResumenTitulo.Name = "lblResumenTitulo";
            lblResumenTitulo.Size = new Size(119, 20);
            lblResumenTitulo.TabIndex = 0;
            lblResumenTitulo.Text = "Sin leer por tipo";
            // 
            // lblResumenTotal
            // 
            lblResumenTotal.AutoSize = true;
            lblResumenTotal.ForeColor = Color.Gray;
            lblResumenTotal.Location = new Point(225, 19);
            lblResumenTotal.Name = "lblResumenTotal";
            lblResumenTotal.Size = new Size(13, 15);
            lblResumenTotal.TabIndex = 1;
            lblResumenTotal.Text = "0";
            // 
            // lblColaboradores
            // 
            lblColaboradores.AutoSize = true;
            lblColaboradores.Location = new Point(18, 64);
            lblColaboradores.Name = "lblColaboradores";
            lblColaboradores.Size = new Size(84, 15);
            lblColaboradores.TabIndex = 2;
            lblColaboradores.Text = "Colaboradores";
            // 
            // prgColaboradores
            // 
            prgColaboradores.ForeColor = Color.FromArgb(250, 190, 51);
            prgColaboradores.Location = new Point(18, 91);
            prgColaboradores.Name = "prgColaboradores";
            prgColaboradores.Size = new Size(220, 8);
            prgColaboradores.Style = ProgressBarStyle.Continuous;
            prgColaboradores.TabIndex = 3;
            // 
            // lblUsuarios
            // 
            lblUsuarios.AutoSize = true;
            lblUsuarios.Location = new Point(18, 117);
            lblUsuarios.Name = "lblUsuarios";
            lblUsuarios.Size = new Size(52, 15);
            lblUsuarios.TabIndex = 4;
            lblUsuarios.Text = "Usuarios";
            // 
            // prgUsuarios
            // 
            prgUsuarios.ForeColor = Color.FromArgb(39, 136, 126);
            prgUsuarios.Location = new Point(18, 144);
            prgUsuarios.Name = "prgUsuarios";
            prgUsuarios.Size = new Size(220, 8);
            prgUsuarios.Style = ProgressBarStyle.Continuous;
            prgUsuarios.TabIndex = 5;
            // 
            // lblSistema
            // 
            lblSistema.AutoSize = true;
            lblSistema.Location = new Point(18, 170);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(48, 15);
            lblSistema.TabIndex = 6;
            lblSistema.Text = "Sistema";
            // 
            // prgSistema
            // 
            prgSistema.ForeColor = Color.FromArgb(108, 107, 103);
            prgSistema.Location = new Point(18, 197);
            prgSistema.Name = "prgSistema";
            prgSistema.Size = new Size(220, 8);
            prgSistema.Style = ProgressBarStyle.Continuous;
            prgSistema.TabIndex = 7;
            // 
            // FrmNotificaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 249, 246);
            ClientSize = new Size(934, 611);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(950, 650);
            Name = "FrmNotificaciones";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Staffly | Notificaciones";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            flpNotificaciones.ResumeLayout(false);
            flpNotificaciones.PerformLayout();
            pnlFilters.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlPrefs.ResumeLayout(false);
            pnlPrefs.PerformLayout();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);
        }
    }
}
