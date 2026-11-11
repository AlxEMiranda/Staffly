using System;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    partial class Frmregistrarusuario
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblDepartamento;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblDepartamento = new Label();
            tlpPie = new TableLayoutPanel();
            lblObligatorio = new Label();
            tlpBotones = new TableLayoutPanel();
            btnCancelar = new Button();
            btnGuardar = new Button();
            tlpContenido = new TableLayoutPanel();
            pnlIzquierda = new Panel();
            tlpIzquierda = new TableLayoutPanel();
            tlpFicha = new TableLayoutPanel();
            lblAvatar = new Label();
            lblNombreColaborador = new Label();
            lblDatosColaborador = new Label();
            tlpEtiquetas = new TableLayoutPanel();
            lblArea = new Label();
            lblCargo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            txtContrasena = new TextBox();
            chkMostrarContrasena = new CheckBox();
            lblConfirmar = new Label();
            txtConfirmar = new TextBox();
            pnlDerecha = new Panel();
            tlpDerecha = new TableLayoutPanel();
            lblRol = new Label();
            tlpRoles = new TableLayoutPanel();
            btnAdministrador = new Button();
            btnOperador = new Button();
            lblRolInfo = new Label();
            tlpCabeceraPermisos = new TableLayoutPanel();
            lblPermisos = new Label();
            btnRestablecer = new Button();
            tlpPermisos = new TableLayoutPanel();
            tlpColaboradores = new TableLayoutPanel();
            lblConteoColaboradores = new Label();
            chkGrupoColaboradores = new CheckBox();
            chkVerColaboradores = new CheckBox();
            chkRegistrarColaboradores = new CheckBox();
            chkActualizarColaboradores = new CheckBox();
            chkDarDeBajaColaboradores = new CheckBox();
            chkGenerarPdfColaboradores = new CheckBox();
            pnlSeparadorColaboradores = new Panel();
            tlpBusquedas = new TableLayoutPanel();
            lblConteoBusquedas = new Label();
            chkGrupoBusquedas = new CheckBox();
            chkRealizarBúsquedas = new CheckBox();
            pnlSeparadorBusquedas = new Panel();
            tlpSistema = new TableLayoutPanel();
            lblSoloAdministrador = new Label();
            chkGrupoSistema = new CheckBox();
            chkVerHistorialDeActividades = new CheckBox();
            chkGestionarUsuarios = new CheckBox();
            tlpRaiz = new TableLayoutPanel();
            tlpPie.SuspendLayout();
            tlpBotones.SuspendLayout();
            tlpContenido.SuspendLayout();
            pnlIzquierda.SuspendLayout();
            tlpIzquierda.SuspendLayout();
            tlpFicha.SuspendLayout();
            tlpEtiquetas.SuspendLayout();
            pnlDerecha.SuspendLayout();
            tlpDerecha.SuspendLayout();
            tlpRoles.SuspendLayout();
            tlpCabeceraPermisos.SuspendLayout();
            tlpPermisos.SuspendLayout();
            tlpColaboradores.SuspendLayout();
            tlpBusquedas.SuspendLayout();
            tlpSistema.SuspendLayout();
            tlpRaiz.SuspendLayout();
            SuspendLayout();
            // 
            // lblDepartamento
            // 
            lblDepartamento.BackColor = Color.FromArgb(242, 239, 232);
            lblDepartamento.Dock = DockStyle.Fill;
            lblDepartamento.Font = new Font("Segoe UI", 8F);
            lblDepartamento.ForeColor = Color.FromArgb(98, 94, 85);
            lblDepartamento.Location = new Point(0, 0);
            lblDepartamento.Margin = new Padding(7, 3, 2, 3);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(100, 23);
            lblDepartamento.TabIndex = 0;
            lblDepartamento.Text = "  Tecnología     •     Desarrolladora  ";
            lblDepartamento.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpPie
            // 
            tlpPie.BackColor = Color.White;
            tlpPie.ColumnCount = 2;
            tlpPie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPie.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
            tlpPie.Controls.Add(lblObligatorio, 0, 0);
            tlpPie.Controls.Add(tlpBotones, 1, 0);
            tlpPie.Dock = DockStyle.Fill;
            tlpPie.Location = new Point(0, 602);
            tlpPie.Margin = new Padding(0);
            tlpPie.Name = "tlpPie";
            tlpPie.Padding = new Padding(24, 13, 24, 13);
            tlpPie.RowCount = 1;
            tlpPie.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPie.Size = new Size(1004, 70);
            tlpPie.TabIndex = 2;
            // 
            // lblObligatorio
            // 
            lblObligatorio.Dock = DockStyle.Fill;
            lblObligatorio.Font = new Font("Segoe UI", 8F);
            lblObligatorio.ForeColor = Color.Gray;
            lblObligatorio.Location = new Point(24, 13);
            lblObligatorio.Margin = new Padding(0);
            lblObligatorio.Name = "lblObligatorio";
            lblObligatorio.Size = new Size(676, 44);
            lblObligatorio.TabIndex = 0;
            lblObligatorio.Text = "* Campo obligatorio";
            lblObligatorio.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBotones
            // 
            tlpBotones.BackColor = Color.White;
            tlpBotones.ColumnCount = 2;
            tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
            tlpBotones.Controls.Add(btnCancelar, 0, 0);
            tlpBotones.Controls.Add(btnGuardar, 1, 0);
            tlpBotones.Dock = DockStyle.Fill;
            tlpBotones.Location = new Point(700, 13);
            tlpBotones.Margin = new Padding(0);
            tlpBotones.Name = "tlpBotones";
            tlpBotones.RowCount = 1;
            tlpBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBotones.Size = new Size(280, 44);
            tlpBotones.TabIndex = 1;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.White;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 220);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.Black;
            btnCancelar.Location = new Point(3, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(114, 38);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(249, 187, 47);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Dock = DockStyle.Fill;
            btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 220);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.Black;
            btnGuardar.Location = new Point(123, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(154, 38);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar usuario";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // tlpContenido
            // 
            tlpContenido.BackColor = Color.FromArgb(238, 237, 233);
            tlpContenido.ColumnCount = 2;
            tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
            tlpContenido.Controls.Add(pnlIzquierda, 0, 0);
            tlpContenido.Controls.Add(pnlDerecha, 1, 0);
            tlpContenido.Dock = DockStyle.Fill;
            tlpContenido.Location = new Point(0, 0);
            tlpContenido.Margin = new Padding(0);
            tlpContenido.Name = "tlpContenido";
            tlpContenido.RowCount = 1;
            tlpContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContenido.Size = new Size(1004, 602);
            tlpContenido.TabIndex = 1;
            // 
            // pnlIzquierda
            // 
            pnlIzquierda.AutoScroll = true;
            pnlIzquierda.BackColor = Color.White;
            pnlIzquierda.Controls.Add(tlpIzquierda);
            pnlIzquierda.Dock = DockStyle.Fill;
            pnlIzquierda.Location = new Point(1, 1);
            pnlIzquierda.Margin = new Padding(1, 1, 0, 0);
            pnlIzquierda.Name = "pnlIzquierda";
            pnlIzquierda.Size = new Size(430, 601);
            pnlIzquierda.TabIndex = 0;
            // 
            // tlpIzquierda
            // 
            tlpIzquierda.AutoSize = true;
            tlpIzquierda.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpIzquierda.BackColor = Color.White;
            tlpIzquierda.ColumnCount = 1;
            tlpIzquierda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpIzquierda.Controls.Add(tlpFicha, 0, 0);
            tlpIzquierda.Controls.Add(lblUsuario, 0, 1);
            tlpIzquierda.Controls.Add(txtUsuario, 0, 2);
            tlpIzquierda.Controls.Add(lblContrasena, 0, 3);
            tlpIzquierda.Controls.Add(txtContrasena, 0, 4);
            tlpIzquierda.Controls.Add(chkMostrarContrasena, 0, 7);
            tlpIzquierda.Controls.Add(lblConfirmar, 0, 5);
            tlpIzquierda.Controls.Add(txtConfirmar, 0, 6);
            tlpIzquierda.Dock = DockStyle.Top;
            tlpIzquierda.Location = new Point(0, 0);
            tlpIzquierda.Margin = new Padding(0);
            tlpIzquierda.Name = "tlpIzquierda";
            tlpIzquierda.Padding = new Padding(23, 13, 23, 10);
            tlpIzquierda.RowCount = 8;
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 152F));
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpIzquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpIzquierda.Size = new Size(430, 443);
            tlpIzquierda.TabIndex = 0;
            // 
            // tlpFicha
            // 
            tlpFicha.BackColor = Color.FromArgb(250, 249, 246);
            tlpFicha.ColumnCount = 2;
            tlpFicha.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            tlpFicha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFicha.Controls.Add(lblAvatar, 0, 0);
            tlpFicha.Controls.Add(lblNombreColaborador, 1, 0);
            tlpFicha.Controls.Add(lblDatosColaborador, 1, 1);
            tlpFicha.Controls.Add(tlpEtiquetas, 1, 2);
            tlpFicha.Dock = DockStyle.Fill;
            tlpFicha.Location = new Point(23, 13);
            tlpFicha.Margin = new Padding(0, 0, 0, 20);
            tlpFicha.Name = "tlpFicha";
            tlpFicha.Padding = new Padding(12, 16, 12, 16);
            tlpFicha.RowCount = 3;
            tlpFicha.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            tlpFicha.RowStyles.Add(new RowStyle(SizeType.Percent, 29F));
            tlpFicha.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tlpFicha.Size = new Size(384, 132);
            tlpFicha.TabIndex = 3;
            // 
            // lblAvatar
            // 
            lblAvatar.BackColor = Color.FromArgb(250, 188, 48);
            lblAvatar.Dock = DockStyle.Fill;
            lblAvatar.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAvatar.ForeColor = Color.FromArgb(117, 78, 5);
            lblAvatar.Location = new Point(12, 21);
            lblAvatar.Margin = new Padding(0, 5, 12, 5);
            lblAvatar.Name = "lblAvatar";
            tlpFicha.SetRowSpan(lblAvatar, 3);
            lblAvatar.Size = new Size(66, 90);
            lblAvatar.TabIndex = 0;
            lblAvatar.Text = "ML";
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombreColaborador
            // 
            lblNombreColaborador.Dock = DockStyle.Fill;
            lblNombreColaborador.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombreColaborador.ForeColor = Color.FromArgb(45, 45, 45);
            lblNombreColaborador.Location = new Point(93, 16);
            lblNombreColaborador.Margin = new Padding(3, 0, 0, 0);
            lblNombreColaborador.Name = "lblNombreColaborador";
            lblNombreColaborador.Size = new Size(279, 38);
            lblNombreColaborador.TabIndex = 1;
            lblNombreColaborador.Text = "María López";
            lblNombreColaborador.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDatosColaborador
            // 
            lblDatosColaborador.Dock = DockStyle.Fill;
            lblDatosColaborador.Font = new Font("Segoe UI", 9F);
            lblDatosColaborador.ForeColor = Color.Gray;
            lblDatosColaborador.Location = new Point(93, 54);
            lblDatosColaborador.Margin = new Padding(3, 0, 0, 0);
            lblDatosColaborador.Name = "lblDatosColaborador";
            lblDatosColaborador.Size = new Size(279, 29);
            lblDatosColaborador.TabIndex = 2;
            lblDatosColaborador.Text = "maria.lopez@correo.com";
            lblDatosColaborador.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpEtiquetas
            // 
            tlpEtiquetas.ColumnCount = 2;
            tlpEtiquetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            tlpEtiquetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
            tlpEtiquetas.Controls.Add(lblArea, 0, 0);
            tlpEtiquetas.Controls.Add(lblCargo, 1, 0);
            tlpEtiquetas.Dock = DockStyle.Fill;
            tlpEtiquetas.Location = new Point(93, 85);
            tlpEtiquetas.Margin = new Padding(3, 2, 0, 0);
            tlpEtiquetas.Name = "tlpEtiquetas";
            tlpEtiquetas.RowCount = 1;
            tlpEtiquetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEtiquetas.Size = new Size(279, 31);
            tlpEtiquetas.TabIndex = 3;
            // 
            // lblArea
            // 
            lblArea.BackColor = Color.FromArgb(243, 239, 230);
            lblArea.Dock = DockStyle.Fill;
            lblArea.Font = new Font("Segoe UI", 8F);
            lblArea.ForeColor = Color.FromArgb(89, 83, 72);
            lblArea.Location = new Point(0, 1);
            lblArea.Margin = new Padding(0, 1, 6, 1);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(113, 29);
            lblArea.TabIndex = 0;
            lblArea.Text = "Tecnología";
            lblArea.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCargo
            // 
            lblCargo.BackColor = Color.FromArgb(243, 239, 230);
            lblCargo.Dock = DockStyle.Fill;
            lblCargo.Font = new Font("Segoe UI", 8F);
            lblCargo.ForeColor = Color.FromArgb(89, 83, 72);
            lblCargo.Location = new Point(119, 1);
            lblCargo.Margin = new Padding(0, 1, 0, 1);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(160, 29);
            lblCargo.TabIndex = 1;
            lblCargo.Text = "Desarrolladora";
            lblCargo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsuario
            // 
            lblUsuario.Dock = DockStyle.Fill;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(45, 45, 45);
            lblUsuario.Location = new Point(23, 165);
            lblUsuario.Margin = new Padding(0);
            lblUsuario.MinimumSize = new Size(0, 30);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(384, 30);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Usuario *";
            lblUsuario.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtUsuario
            // 
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Dock = DockStyle.Fill;
            txtUsuario.Font = new Font("Segoe UI", 10F);
            txtUsuario.Location = new Point(23, 199);
            txtUsuario.Margin = new Padding(0, 4, 0, 8);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "maria.l";
            txtUsuario.Size = new Size(384, 25);
            txtUsuario.TabIndex = 5;
            // 
            // lblContrasena
            // 
            lblContrasena.Dock = DockStyle.Fill;
            lblContrasena.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblContrasena.ForeColor = Color.FromArgb(45, 45, 45);
            lblContrasena.Location = new Point(23, 243);
            lblContrasena.Margin = new Padding(0);
            lblContrasena.MinimumSize = new Size(0, 30);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(384, 30);
            lblContrasena.TabIndex = 6;
            lblContrasena.Text = "Contraseña *";
            lblContrasena.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtContrasena
            // 
            txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            txtContrasena.Dock = DockStyle.Fill;
            txtContrasena.Font = new Font("Segoe UI", 10F);
            txtContrasena.Location = new Point(23, 277);
            txtContrasena.Margin = new Padding(0, 4, 0, 8);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(384, 25);
            txtContrasena.TabIndex = 7;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // chkMostrarContrasena
            // 
            chkMostrarContrasena.AutoSize = true;
            chkMostrarContrasena.Dock = DockStyle.Fill;
            chkMostrarContrasena.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkMostrarContrasena.FlatStyle = FlatStyle.Flat;
            chkMostrarContrasena.Font = new Font("Segoe UI", 8.5F);
            chkMostrarContrasena.ForeColor = Color.FromArgb(94, 94, 94);
            chkMostrarContrasena.Location = new Point(23, 401);
            chkMostrarContrasena.Margin = new Padding(0, 2, 0, 0);
            chkMostrarContrasena.Name = "chkMostrarContrasena";
            chkMostrarContrasena.Size = new Size(384, 32);
            chkMostrarContrasena.TabIndex = 8;
            chkMostrarContrasena.TabStop = false;
            chkMostrarContrasena.Text = "Mostrar contraseña";
            // 
            // lblConfirmar
            // 
            lblConfirmar.Dock = DockStyle.Fill;
            lblConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConfirmar.ForeColor = Color.FromArgb(45, 45, 45);
            lblConfirmar.Location = new Point(23, 321);
            lblConfirmar.Margin = new Padding(0);
            lblConfirmar.MinimumSize = new Size(0, 30);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(384, 30);
            lblConfirmar.TabIndex = 8;
            lblConfirmar.Text = "Confirmar contraseña *";
            lblConfirmar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtConfirmar
            // 
            txtConfirmar.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmar.Dock = DockStyle.Fill;
            txtConfirmar.Font = new Font("Segoe UI", 10F);
            txtConfirmar.Location = new Point(23, 355);
            txtConfirmar.Margin = new Padding(0, 4, 0, 8);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.PlaceholderText = "Repite la contraseña";
            txtConfirmar.Size = new Size(384, 25);
            txtConfirmar.TabIndex = 9;
            txtConfirmar.UseSystemPasswordChar = true;
            // 
            // pnlDerecha
            // 
            pnlDerecha.AutoScroll = true;
            pnlDerecha.BackColor = Color.FromArgb(252, 251, 248);
            pnlDerecha.Controls.Add(tlpDerecha);
            pnlDerecha.Dock = DockStyle.Fill;
            pnlDerecha.Location = new Point(432, 1);
            pnlDerecha.Margin = new Padding(1, 1, 0, 0);
            pnlDerecha.Name = "pnlDerecha";
            pnlDerecha.Size = new Size(572, 601);
            pnlDerecha.TabIndex = 1;
            // 
            // tlpDerecha
            // 
            tlpDerecha.AutoSize = true;
            tlpDerecha.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpDerecha.BackColor = Color.FromArgb(252, 251, 248);
            tlpDerecha.ColumnCount = 1;
            tlpDerecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDerecha.Controls.Add(lblRol, 0, 0);
            tlpDerecha.Controls.Add(tlpRoles, 0, 1);
            tlpDerecha.Controls.Add(lblRolInfo, 0, 2);
            tlpDerecha.Controls.Add(tlpCabeceraPermisos, 0, 3);
            tlpDerecha.Controls.Add(tlpPermisos, 0, 4);
            tlpDerecha.Dock = DockStyle.Top;
            tlpDerecha.Location = new Point(0, 0);
            tlpDerecha.Margin = new Padding(0);
            tlpDerecha.Name = "tlpDerecha";
            tlpDerecha.Padding = new Padding(22, 13, 22, 10);
            tlpDerecha.RowCount = 5;
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 449F));
            tlpDerecha.Size = new Size(555, 624);
            tlpDerecha.TabIndex = 0;
            // 
            // lblRol
            // 
            lblRol.Dock = DockStyle.Fill;
            lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRol.ForeColor = Color.FromArgb(45, 45, 45);
            lblRol.Location = new Point(22, 13);
            lblRol.Margin = new Padding(0);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(511, 28);
            lblRol.TabIndex = 0;
            lblRol.Text = "Rol *";
            lblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpRoles
            // 
            tlpRoles.BackColor = Color.FromArgb(240, 239, 235);
            tlpRoles.ColumnCount = 2;
            tlpRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoles.Controls.Add(btnAdministrador, 0, 0);
            tlpRoles.Controls.Add(btnOperador, 1, 0);
            tlpRoles.Dock = DockStyle.Fill;
            tlpRoles.Location = new Point(22, 41);
            tlpRoles.Margin = new Padding(0);
            tlpRoles.Name = "tlpRoles";
            tlpRoles.Padding = new Padding(3);
            tlpRoles.RowCount = 1;
            tlpRoles.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoles.Size = new Size(511, 40);
            tlpRoles.TabIndex = 1;
            // 
            // btnAdministrador
            // 
            btnAdministrador.BackColor = Color.White;
            btnAdministrador.Cursor = Cursors.Hand;
            btnAdministrador.Dock = DockStyle.Fill;
            btnAdministrador.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 220);
            btnAdministrador.FlatStyle = FlatStyle.Flat;
            btnAdministrador.ForeColor = Color.Black;
            btnAdministrador.Location = new Point(6, 6);
            btnAdministrador.Name = "btnAdministrador";
            btnAdministrador.Size = new Size(246, 28);
            btnAdministrador.TabIndex = 0;
            btnAdministrador.Text = "Administrador";
            btnAdministrador.UseVisualStyleBackColor = false;
            // 
            // btnOperador
            // 
            btnOperador.BackColor = Color.FromArgb(29, 29, 29);
            btnOperador.Cursor = Cursors.Hand;
            btnOperador.Dock = DockStyle.Fill;
            btnOperador.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 220);
            btnOperador.FlatStyle = FlatStyle.Flat;
            btnOperador.ForeColor = Color.White;
            btnOperador.Location = new Point(258, 6);
            btnOperador.Name = "btnOperador";
            btnOperador.Size = new Size(247, 28);
            btnOperador.TabIndex = 1;
            btnOperador.Text = "Operador";
            btnOperador.UseVisualStyleBackColor = false;
            // 
            // lblRolInfo
            // 
            lblRolInfo.Dock = DockStyle.Fill;
            lblRolInfo.Font = new Font("Segoe UI", 8F);
            lblRolInfo.ForeColor = Color.Gray;
            lblRolInfo.Location = new Point(22, 81);
            lblRolInfo.Margin = new Padding(0);
            lblRolInfo.Name = "lblRolInfo";
            lblRolInfo.Size = new Size(511, 42);
            lblRolInfo.TabIndex = 2;
            lblRolInfo.Text = "El operador ingresa, actualiza y busca hojas de vida";
            lblRolInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpCabeceraPermisos
            // 
            tlpCabeceraPermisos.BackColor = Color.White;
            tlpCabeceraPermisos.ColumnCount = 2;
            tlpCabeceraPermisos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpCabeceraPermisos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpCabeceraPermisos.Controls.Add(lblPermisos, 0, 0);
            tlpCabeceraPermisos.Controls.Add(btnRestablecer, 1, 0);
            tlpCabeceraPermisos.Dock = DockStyle.Fill;
            tlpCabeceraPermisos.Location = new Point(22, 123);
            tlpCabeceraPermisos.Margin = new Padding(0);
            tlpCabeceraPermisos.Name = "tlpCabeceraPermisos";
            tlpCabeceraPermisos.RowCount = 1;
            tlpCabeceraPermisos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCabeceraPermisos.Size = new Size(511, 42);
            tlpCabeceraPermisos.TabIndex = 3;
            // 
            // lblPermisos
            // 
            lblPermisos.Dock = DockStyle.Fill;
            lblPermisos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPermisos.ForeColor = Color.FromArgb(45, 45, 45);
            lblPermisos.Location = new Point(0, 0);
            lblPermisos.Margin = new Padding(0);
            lblPermisos.Name = "lblPermisos";
            lblPermisos.Size = new Size(281, 42);
            lblPermisos.TabIndex = 0;
            lblPermisos.Text = "Permisos    4 de 9 seleccionados";
            lblPermisos.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnRestablecer
            // 
            btnRestablecer.BackColor = Color.White;
            btnRestablecer.Cursor = Cursors.Hand;
            btnRestablecer.Dock = DockStyle.Fill;
            btnRestablecer.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 220);
            btnRestablecer.FlatStyle = FlatStyle.Flat;
            btnRestablecer.Font = new Font("Segoe UI", 7.5F);
            btnRestablecer.ForeColor = Color.Teal;
            btnRestablecer.Location = new Point(284, 3);
            btnRestablecer.Name = "btnRestablecer";
            btnRestablecer.Size = new Size(224, 36);
            btnRestablecer.TabIndex = 1;
            btnRestablecer.Text = "Restablecer según el rol";
            btnRestablecer.UseVisualStyleBackColor = false;
            // 
            // tlpPermisos
            // 
            tlpPermisos.BackColor = Color.White;
            tlpPermisos.ColumnCount = 1;
            tlpPermisos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPermisos.Controls.Add(tlpColaboradores, 0, 0);
            tlpPermisos.Controls.Add(pnlSeparadorColaboradores, 0, 1);
            tlpPermisos.Controls.Add(tlpBusquedas, 0, 2);
            tlpPermisos.Controls.Add(pnlSeparadorBusquedas, 0, 3);
            tlpPermisos.Controls.Add(tlpSistema, 0, 4);
            tlpPermisos.Dock = DockStyle.Fill;
            tlpPermisos.Location = new Point(22, 165);
            tlpPermisos.Margin = new Padding(0);
            tlpPermisos.Name = "tlpPermisos";
            tlpPermisos.Padding = new Padding(14, 12, 14, 12);
            tlpPermisos.RowCount = 5;
            tlpPermisos.RowStyles.Add(new RowStyle(SizeType.Absolute, 202F));
            tlpPermisos.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpPermisos.RowStyles.Add(new RowStyle(SizeType.Absolute, 77F));
            tlpPermisos.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpPermisos.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
            tlpPermisos.Size = new Size(511, 449);
            tlpPermisos.TabIndex = 4;
            // 
            // tlpColaboradores
            // 
            tlpColaboradores.BackColor = Color.White;
            tlpColaboradores.ColumnCount = 2;
            tlpColaboradores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpColaboradores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpColaboradores.Controls.Add(lblConteoColaboradores, 1, 0);
            tlpColaboradores.Controls.Add(chkGrupoColaboradores, 0, 0);
            tlpColaboradores.Controls.Add(chkVerColaboradores, 0, 1);
            tlpColaboradores.Controls.Add(chkRegistrarColaboradores, 0, 2);
            tlpColaboradores.Controls.Add(chkActualizarColaboradores, 0, 3);
            tlpColaboradores.Controls.Add(chkDarDeBajaColaboradores, 0, 4);
            tlpColaboradores.Controls.Add(chkGenerarPdfColaboradores, 0, 5);
            tlpColaboradores.Dock = DockStyle.Fill;
            tlpColaboradores.Location = new Point(14, 12);
            tlpColaboradores.Margin = new Padding(0, 0, 0, 8);
            tlpColaboradores.Name = "tlpColaboradores";
            tlpColaboradores.Padding = new Padding(9, 6, 9, 5);
            tlpColaboradores.RowCount = 6;
            tlpColaboradores.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tlpColaboradores.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpColaboradores.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpColaboradores.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpColaboradores.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpColaboradores.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpColaboradores.Size = new Size(483, 194);
            tlpColaboradores.TabIndex = 0;
            // 
            // lblConteoColaboradores
            // 
            lblConteoColaboradores.Dock = DockStyle.Fill;
            lblConteoColaboradores.Font = new Font("Segoe UI", 8F);
            lblConteoColaboradores.ForeColor = Color.Gray;
            lblConteoColaboradores.Location = new Point(315, 6);
            lblConteoColaboradores.Margin = new Padding(0, 0, 6, 0);
            lblConteoColaboradores.Name = "lblConteoColaboradores";
            lblConteoColaboradores.Size = new Size(153, 33);
            lblConteoColaboradores.TabIndex = 0;
            lblConteoColaboradores.Text = "3 de 5";
            lblConteoColaboradores.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chkGrupoColaboradores
            // 
            chkGrupoColaboradores.AutoEllipsis = true;
            chkGrupoColaboradores.Checked = true;
            chkGrupoColaboradores.CheckState = CheckState.Checked;
            chkGrupoColaboradores.Dock = DockStyle.Fill;
            chkGrupoColaboradores.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkGrupoColaboradores.FlatStyle = FlatStyle.Flat;
            chkGrupoColaboradores.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkGrupoColaboradores.ForeColor = Color.FromArgb(48, 48, 48);
            chkGrupoColaboradores.Location = new Point(14, 6);
            chkGrupoColaboradores.Margin = new Padding(5, 0, 0, 0);
            chkGrupoColaboradores.Name = "chkGrupoColaboradores";
            chkGrupoColaboradores.Size = new Size(301, 33);
            chkGrupoColaboradores.TabIndex = 0;
            chkGrupoColaboradores.TabStop = false;
            chkGrupoColaboradores.Text = "Colaboradores";
            // 
            // chkVerColaboradores
            // 
            chkVerColaboradores.AutoEllipsis = true;
            chkVerColaboradores.Checked = true;
            chkVerColaboradores.CheckState = CheckState.Checked;
            tlpColaboradores.SetColumnSpan(chkVerColaboradores, 2);
            chkVerColaboradores.Dock = DockStyle.Fill;
            chkVerColaboradores.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkVerColaboradores.FlatStyle = FlatStyle.Flat;
            chkVerColaboradores.Font = new Font("Segoe UI", 9F);
            chkVerColaboradores.ForeColor = Color.FromArgb(48, 48, 48);
            chkVerColaboradores.Location = new Point(36, 39);
            chkVerColaboradores.Margin = new Padding(27, 0, 0, 0);
            chkVerColaboradores.Name = "chkVerColaboradores";
            chkVerColaboradores.Size = new Size(438, 29);
            chkVerColaboradores.TabIndex = 1;
            chkVerColaboradores.TabStop = false;
            chkVerColaboradores.Text = "Ver colaboradores";
            // 
            // chkRegistrarColaboradores
            // 
            chkRegistrarColaboradores.AutoEllipsis = true;
            chkRegistrarColaboradores.Checked = true;
            chkRegistrarColaboradores.CheckState = CheckState.Checked;
            tlpColaboradores.SetColumnSpan(chkRegistrarColaboradores, 2);
            chkRegistrarColaboradores.Dock = DockStyle.Fill;
            chkRegistrarColaboradores.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkRegistrarColaboradores.FlatStyle = FlatStyle.Flat;
            chkRegistrarColaboradores.Font = new Font("Segoe UI", 9F);
            chkRegistrarColaboradores.ForeColor = Color.FromArgb(48, 48, 48);
            chkRegistrarColaboradores.Location = new Point(36, 68);
            chkRegistrarColaboradores.Margin = new Padding(27, 0, 0, 0);
            chkRegistrarColaboradores.Name = "chkRegistrarColaboradores";
            chkRegistrarColaboradores.Size = new Size(438, 29);
            chkRegistrarColaboradores.TabIndex = 2;
            chkRegistrarColaboradores.TabStop = false;
            chkRegistrarColaboradores.Text = "Registrar colaboradores";
            // 
            // chkActualizarColaboradores
            // 
            chkActualizarColaboradores.AutoEllipsis = true;
            chkActualizarColaboradores.Checked = true;
            chkActualizarColaboradores.CheckState = CheckState.Checked;
            tlpColaboradores.SetColumnSpan(chkActualizarColaboradores, 2);
            chkActualizarColaboradores.Dock = DockStyle.Fill;
            chkActualizarColaboradores.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkActualizarColaboradores.FlatStyle = FlatStyle.Flat;
            chkActualizarColaboradores.Font = new Font("Segoe UI", 9F);
            chkActualizarColaboradores.ForeColor = Color.FromArgb(48, 48, 48);
            chkActualizarColaboradores.Location = new Point(36, 97);
            chkActualizarColaboradores.Margin = new Padding(27, 0, 0, 0);
            chkActualizarColaboradores.Name = "chkActualizarColaboradores";
            chkActualizarColaboradores.Size = new Size(438, 29);
            chkActualizarColaboradores.TabIndex = 3;
            chkActualizarColaboradores.TabStop = false;
            chkActualizarColaboradores.Text = "Actualizar colaboradores";
            // 
            // chkDarDeBajaColaboradores
            // 
            chkDarDeBajaColaboradores.AutoEllipsis = true;
            tlpColaboradores.SetColumnSpan(chkDarDeBajaColaboradores, 2);
            chkDarDeBajaColaboradores.Dock = DockStyle.Fill;
            chkDarDeBajaColaboradores.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkDarDeBajaColaboradores.FlatStyle = FlatStyle.Flat;
            chkDarDeBajaColaboradores.Font = new Font("Segoe UI", 9F);
            chkDarDeBajaColaboradores.ForeColor = Color.FromArgb(48, 48, 48);
            chkDarDeBajaColaboradores.Location = new Point(36, 126);
            chkDarDeBajaColaboradores.Margin = new Padding(27, 0, 0, 0);
            chkDarDeBajaColaboradores.Name = "chkDarDeBajaColaboradores";
            chkDarDeBajaColaboradores.Size = new Size(438, 29);
            chkDarDeBajaColaboradores.TabIndex = 4;
            chkDarDeBajaColaboradores.TabStop = false;
            chkDarDeBajaColaboradores.Text = "Dar de baja colaboradores";
            // 
            // chkGenerarPdfColaboradores
            // 
            chkGenerarPdfColaboradores.AutoEllipsis = true;
            tlpColaboradores.SetColumnSpan(chkGenerarPdfColaboradores, 2);
            chkGenerarPdfColaboradores.Dock = DockStyle.Fill;
            chkGenerarPdfColaboradores.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkGenerarPdfColaboradores.FlatStyle = FlatStyle.Flat;
            chkGenerarPdfColaboradores.Font = new Font("Segoe UI", 9F);
            chkGenerarPdfColaboradores.ForeColor = Color.FromArgb(48, 48, 48);
            chkGenerarPdfColaboradores.Location = new Point(36, 155);
            chkGenerarPdfColaboradores.Margin = new Padding(27, 0, 0, 0);
            chkGenerarPdfColaboradores.Name = "chkGenerarPdfColaboradores";
            chkGenerarPdfColaboradores.Size = new Size(438, 34);
            chkGenerarPdfColaboradores.TabIndex = 5;
            chkGenerarPdfColaboradores.TabStop = false;
            chkGenerarPdfColaboradores.Text = "Generar PDF";
            // 
            // pnlSeparadorColaboradores
            // 
            pnlSeparadorColaboradores.BackColor = Color.FromArgb(235, 235, 232);
            pnlSeparadorColaboradores.Dock = DockStyle.Fill;
            pnlSeparadorColaboradores.Location = new Point(22, 214);
            pnlSeparadorColaboradores.Margin = new Padding(8, 0, 8, 0);
            pnlSeparadorColaboradores.Name = "pnlSeparadorColaboradores";
            pnlSeparadorColaboradores.Size = new Size(467, 1);
            pnlSeparadorColaboradores.TabIndex = 1;
            // 
            // tlpBusquedas
            // 
            tlpBusquedas.BackColor = Color.White;
            tlpBusquedas.ColumnCount = 2;
            tlpBusquedas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpBusquedas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpBusquedas.Controls.Add(lblConteoBusquedas, 1, 0);
            tlpBusquedas.Controls.Add(chkGrupoBusquedas, 0, 0);
            tlpBusquedas.Controls.Add(chkRealizarBúsquedas, 0, 1);
            tlpBusquedas.Dock = DockStyle.Fill;
            tlpBusquedas.Location = new Point(14, 215);
            tlpBusquedas.Margin = new Padding(0, 0, 0, 8);
            tlpBusquedas.Name = "tlpBusquedas";
            tlpBusquedas.Padding = new Padding(9, 6, 9, 5);
            tlpBusquedas.RowCount = 2;
            tlpBusquedas.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tlpBusquedas.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpBusquedas.Size = new Size(483, 69);
            tlpBusquedas.TabIndex = 1;
            // 
            // lblConteoBusquedas
            // 
            lblConteoBusquedas.Dock = DockStyle.Fill;
            lblConteoBusquedas.Font = new Font("Segoe UI", 8F);
            lblConteoBusquedas.ForeColor = Color.Gray;
            lblConteoBusquedas.Location = new Point(315, 6);
            lblConteoBusquedas.Margin = new Padding(0, 0, 6, 0);
            lblConteoBusquedas.Name = "lblConteoBusquedas";
            lblConteoBusquedas.Size = new Size(153, 33);
            lblConteoBusquedas.TabIndex = 0;
            lblConteoBusquedas.Text = "1 de 1";
            lblConteoBusquedas.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chkGrupoBusquedas
            // 
            chkGrupoBusquedas.AutoEllipsis = true;
            chkGrupoBusquedas.Checked = true;
            chkGrupoBusquedas.CheckState = CheckState.Checked;
            chkGrupoBusquedas.Dock = DockStyle.Fill;
            chkGrupoBusquedas.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkGrupoBusquedas.FlatStyle = FlatStyle.Flat;
            chkGrupoBusquedas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkGrupoBusquedas.ForeColor = Color.FromArgb(48, 48, 48);
            chkGrupoBusquedas.Location = new Point(14, 6);
            chkGrupoBusquedas.Margin = new Padding(5, 0, 0, 0);
            chkGrupoBusquedas.Name = "chkGrupoBusquedas";
            chkGrupoBusquedas.Size = new Size(301, 33);
            chkGrupoBusquedas.TabIndex = 0;
            chkGrupoBusquedas.TabStop = false;
            chkGrupoBusquedas.Text = "Búsquedas";
            // 
            // chkRealizarBúsquedas
            // 
            chkRealizarBúsquedas.AutoEllipsis = true;
            chkRealizarBúsquedas.Checked = true;
            chkRealizarBúsquedas.CheckState = CheckState.Checked;
            tlpBusquedas.SetColumnSpan(chkRealizarBúsquedas, 2);
            chkRealizarBúsquedas.Dock = DockStyle.Fill;
            chkRealizarBúsquedas.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkRealizarBúsquedas.FlatStyle = FlatStyle.Flat;
            chkRealizarBúsquedas.Font = new Font("Segoe UI", 9F);
            chkRealizarBúsquedas.ForeColor = Color.FromArgb(48, 48, 48);
            chkRealizarBúsquedas.Location = new Point(36, 39);
            chkRealizarBúsquedas.Margin = new Padding(27, 0, 0, 0);
            chkRealizarBúsquedas.Name = "chkRealizarBúsquedas";
            chkRealizarBúsquedas.Size = new Size(438, 29);
            chkRealizarBúsquedas.TabIndex = 1;
            chkRealizarBúsquedas.TabStop = false;
            chkRealizarBúsquedas.Text = "Realizar búsquedas";
            // 
            // pnlSeparadorBusquedas
            // 
            pnlSeparadorBusquedas.BackColor = Color.FromArgb(235, 235, 232);
            pnlSeparadorBusquedas.Dock = DockStyle.Fill;
            pnlSeparadorBusquedas.Location = new Point(22, 292);
            pnlSeparadorBusquedas.Margin = new Padding(8, 0, 8, 0);
            pnlSeparadorBusquedas.Name = "pnlSeparadorBusquedas";
            pnlSeparadorBusquedas.Size = new Size(467, 1);
            pnlSeparadorBusquedas.TabIndex = 2;
            // 
            // tlpSistema
            // 
            tlpSistema.BackColor = Color.White;
            tlpSistema.ColumnCount = 2;
            tlpSistema.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpSistema.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpSistema.Controls.Add(lblSoloAdministrador, 1, 0);
            tlpSistema.Controls.Add(chkGrupoSistema, 0, 0);
            tlpSistema.Controls.Add(chkVerHistorialDeActividades, 0, 1);
            tlpSistema.Controls.Add(chkGestionarUsuarios, 0, 2);
            tlpSistema.Dock = DockStyle.Fill;
            tlpSistema.Location = new Point(14, 293);
            tlpSistema.Margin = new Padding(0, 0, 0, 8);
            tlpSistema.Name = "tlpSistema";
            tlpSistema.Padding = new Padding(9, 6, 9, 5);
            tlpSistema.RowCount = 3;
            tlpSistema.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tlpSistema.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpSistema.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpSistema.Size = new Size(483, 136);
            tlpSistema.TabIndex = 2;
            // 
            // lblSoloAdministrador
            // 
            lblSoloAdministrador.Dock = DockStyle.Fill;
            lblSoloAdministrador.Font = new Font("Segoe UI", 8F);
            lblSoloAdministrador.ForeColor = Color.Gray;
            lblSoloAdministrador.Location = new Point(315, 6);
            lblSoloAdministrador.Margin = new Padding(0, 0, 6, 0);
            lblSoloAdministrador.Name = "lblSoloAdministrador";
            lblSoloAdministrador.Size = new Size(153, 33);
            lblSoloAdministrador.TabIndex = 0;
            lblSoloAdministrador.Text = "Solo administrador";
            lblSoloAdministrador.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chkGrupoSistema
            // 
            chkGrupoSistema.AutoEllipsis = true;
            chkGrupoSistema.Dock = DockStyle.Fill;
            chkGrupoSistema.Enabled = false;
            chkGrupoSistema.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkGrupoSistema.FlatStyle = FlatStyle.Flat;
            chkGrupoSistema.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkGrupoSistema.ForeColor = Color.FromArgb(48, 48, 48);
            chkGrupoSistema.Location = new Point(14, 6);
            chkGrupoSistema.Margin = new Padding(5, 0, 0, 0);
            chkGrupoSistema.Name = "chkGrupoSistema";
            chkGrupoSistema.Size = new Size(301, 33);
            chkGrupoSistema.TabIndex = 0;
            chkGrupoSistema.TabStop = false;
            chkGrupoSistema.Text = "Sistema";
            // 
            // chkVerHistorialDeActividades
            // 
            chkVerHistorialDeActividades.AutoEllipsis = true;
            tlpSistema.SetColumnSpan(chkVerHistorialDeActividades, 2);
            chkVerHistorialDeActividades.Dock = DockStyle.Fill;
            chkVerHistorialDeActividades.Enabled = false;
            chkVerHistorialDeActividades.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkVerHistorialDeActividades.FlatStyle = FlatStyle.Flat;
            chkVerHistorialDeActividades.Font = new Font("Segoe UI", 9F);
            chkVerHistorialDeActividades.ForeColor = Color.FromArgb(48, 48, 48);
            chkVerHistorialDeActividades.Location = new Point(36, 39);
            chkVerHistorialDeActividades.Margin = new Padding(27, 0, 0, 0);
            chkVerHistorialDeActividades.Name = "chkVerHistorialDeActividades";
            chkVerHistorialDeActividades.Size = new Size(438, 29);
            chkVerHistorialDeActividades.TabIndex = 1;
            chkVerHistorialDeActividades.TabStop = false;
            chkVerHistorialDeActividades.Text = "Ver historial de actividades";
            // 
            // chkGestionarUsuarios
            // 
            chkGestionarUsuarios.AutoEllipsis = true;
            tlpSistema.SetColumnSpan(chkGestionarUsuarios, 2);
            chkGestionarUsuarios.Dock = DockStyle.Fill;
            chkGestionarUsuarios.Enabled = false;
            chkGestionarUsuarios.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 184);
            chkGestionarUsuarios.FlatStyle = FlatStyle.Flat;
            chkGestionarUsuarios.Font = new Font("Segoe UI", 9F);
            chkGestionarUsuarios.ForeColor = Color.FromArgb(48, 48, 48);
            chkGestionarUsuarios.Location = new Point(36, 68);
            chkGestionarUsuarios.Margin = new Padding(27, 0, 0, 0);
            chkGestionarUsuarios.Name = "chkGestionarUsuarios";
            chkGestionarUsuarios.Size = new Size(438, 29);
            chkGestionarUsuarios.TabIndex = 2;
            chkGestionarUsuarios.TabStop = false;
            chkGestionarUsuarios.Text = "Gestionar usuarios";
            // 
            // tlpRaiz
            // 
            tlpRaiz.BackColor = Color.White;
            tlpRaiz.ColumnCount = 1;
            tlpRaiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRaiz.Controls.Add(tlpContenido, 0, 0);
            tlpRaiz.Controls.Add(tlpPie, 0, 1);
            tlpRaiz.Dock = DockStyle.Fill;
            tlpRaiz.Location = new Point(0, 0);
            tlpRaiz.Margin = new Padding(0);
            tlpRaiz.Name = "tlpRaiz";
            tlpRaiz.RowCount = 2;
            tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tlpRaiz.Size = new Size(1004, 672);
            tlpRaiz.TabIndex = 0;
            // 
            // Frmregistrarusuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1004, 672);
            Controls.Add(tlpRaiz);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(720, 600);
            Name = "Frmregistrarusuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nuevo usuario - Staffly";
            tlpPie.ResumeLayout(false);
            tlpBotones.ResumeLayout(false);
            tlpContenido.ResumeLayout(false);
            pnlIzquierda.ResumeLayout(false);
            pnlIzquierda.PerformLayout();
            tlpIzquierda.ResumeLayout(false);
            tlpIzquierda.PerformLayout();
            tlpFicha.ResumeLayout(false);
            tlpEtiquetas.ResumeLayout(false);
            pnlDerecha.ResumeLayout(false);
            pnlDerecha.PerformLayout();
            tlpDerecha.ResumeLayout(false);
            tlpRoles.ResumeLayout(false);
            tlpCabeceraPermisos.ResumeLayout(false);
            tlpPermisos.ResumeLayout(false);
            tlpColaboradores.ResumeLayout(false);
            tlpBusquedas.ResumeLayout(false);
            tlpSistema.ResumeLayout(false);
            tlpRaiz.ResumeLayout(false);
            ResumeLayout(false);
        }
        private TableLayoutPanel tlpPie;
        private Label lblObligatorio;
        private TableLayoutPanel tlpBotones;
        private Button btnCancelar;
        private Button btnGuardar;
        private TableLayoutPanel tlpContenido;
        private Panel pnlIzquierda;
        private TableLayoutPanel tlpIzquierda;
        private TableLayoutPanel tlpFicha;
        private TableLayoutPanel tlpEtiquetas;
        private Label lblArea;
        private Label lblCargo;
        private Label lblAvatar;
        private Label lblNombreColaborador;
        private Label lblDatosColaborador;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Label lblConfirmar;
        private TextBox txtConfirmar;
        private Panel pnlDerecha;
        private TableLayoutPanel tlpDerecha;
        private Label lblRol;
        private TableLayoutPanel tlpRoles;
        private Button btnAdministrador;
        private Button btnOperador;
        private Label lblRolInfo;
        private TableLayoutPanel tlpCabeceraPermisos;
        private Label lblPermisos;
        private Button btnRestablecer;
        private TableLayoutPanel tlpPermisos;
        private Panel pnlSeparadorColaboradores;
        private Panel pnlSeparadorBusquedas;
        private TableLayoutPanel tlpColaboradores;
        private Label lblConteoColaboradores;
        private CheckBox chkGrupoColaboradores;
        private CheckBox chkVerColaboradores;
        private CheckBox chkRegistrarColaboradores;
        private CheckBox chkActualizarColaboradores;
        private CheckBox chkDarDeBajaColaboradores;
        private CheckBox chkGenerarPdfColaboradores;
        private TableLayoutPanel tlpBusquedas;
        private Label lblConteoBusquedas;
        private CheckBox chkGrupoBusquedas;
        private CheckBox chkRealizarBúsquedas;
        private TableLayoutPanel tlpSistema;
        private Label lblSoloAdministrador;
        private CheckBox chkGrupoSistema;
        private CheckBox chkVerHistorialDeActividades;
        private CheckBox chkGestionarUsuarios;
        private TableLayoutPanel tlpRaiz;
        private CheckBox chkMostrarContrasena;
    }
}
