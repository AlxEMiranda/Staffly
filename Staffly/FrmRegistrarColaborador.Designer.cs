using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    partial class FrmRegistrarColaborador
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tlpRaiz = new TableLayoutPanel();
            pnlScrollCuerpo = new Panel();
            tlpCuerpo = new TableLayoutPanel();
            pnlTarjetaContacto = new Panel();
            tlpContacto = new TableLayoutPanel();
            tlpEncContacto = new TableLayoutPanel();
            lblIconoContacto = new Label();
            lblTituloContacto = new Label();
            tlpFoto = new TableLayoutPanel();
            btnSubirFoto = new Button();
            lblFotoInfo = new Label();
            lblNombre = new Label();
            pnlCampoNombre = new Panel();
            txtNombre = new TextBox();
            tlpTelDepto = new TableLayoutPanel();
            lblTelefono = new Label();
            lblDui = new Label();
            pnlCampoTelefono = new Panel();
            txtTelefono = new TextBox();
            pnlCampoDui = new Panel();
            txtDui = new TextBox();
            lblDepartamento = new Label();
            pnlCampoDepartamento = new Panel();
            cboDepartamento = new ComboBox();
            lblEmail = new Label();
            pnlCampoEmail = new Panel();
            txtEmail = new TextBox();
            lblCargoColaborador = new Label();
            pnlCampoCargoColaborador = new Panel();
            cboCargo = new ComboBox();
            lblEstado = new Label();
            tlpEstado = new TableLayoutPanel();
            btnActivo = new Button();
            btnInactivo = new Button();
            lblObjetivo = new Label();
            pnlCampoObjetivo = new Panel();
            txtObjetivo = new TextBox();
            lblContador = new Label();
            tlpMedio = new TableLayoutPanel();
            pnlTarjetaFormacion = new Panel();
            tlpFormacion = new TableLayoutPanel();
            tlpEncFormacion = new TableLayoutPanel();
            lblIconoFormacion = new Label();
            lblTituloFormacion = new Label();
            lblBadgeFormacion = new Label();
            tlpFilaFormacionA = new TableLayoutPanel();
            lblInstitucion = new Label();
            lblTituloAcademico = new Label();
            pnlCampoInstitucion = new Panel();
            txtInstitucion = new TextBox();
            pnlCampoTituloAcademico = new Panel();
            txtTituloAcademico = new TextBox();
            tlpFilaFormacionB = new TableLayoutPanel();
            lblAnioInicioFormacion = new Label();
            lblAnioFinFormacion = new Label();
            pnlCampoAnioInicioFormacion = new Panel();
            txtAnioInicioFormacion = new TextBox();
            pnlCampoAnioFinFormacion = new Panel();
            txtAnioFinFormacion = new TextBox();
            btnAgregarFormacion = new Button();
            pnlListaFormacion = new Panel();
            tlpItemsFormacion = new TableLayoutPanel();
            pnlTarjetaExperiencia = new Panel();
            tlpExperiencia = new TableLayoutPanel();
            tlpEncExperiencia = new TableLayoutPanel();
            lblIconoExperiencia = new Label();
            lblTituloExperiencia = new Label();
            lblBadgeExperiencia = new Label();
            tlpFilaExperienciaA = new TableLayoutPanel();
            lblCargo = new Label();
            lblEntidad = new Label();
            pnlCampoCargo = new Panel();
            txtCargo = new TextBox();
            pnlCampoEntidad = new Panel();
            txtEntidad = new TextBox();
            tlpFilaExperienciaB = new TableLayoutPanel();
            lblAnioInicioExp = new Label();
            lblAnioFinExp = new Label();
            pnlCampoAnioInicioExp = new Panel();
            txtAnioInicioExp = new TextBox();
            pnlCampoAnioFinExp = new Panel();
            txtAnioFinExp = new TextBox();
            btnAgregarExperiencia = new Button();
            pnlListaExperiencia = new Panel();
            tlpItemsExperiencia = new TableLayoutPanel();
            tlpDerecha = new TableLayoutPanel();
            pnlTarjetaHabilidades = new Panel();
            tlpHabilidades = new TableLayoutPanel();
            tlpEncHabilidades = new TableLayoutPanel();
            lblIconoHabilidades = new Label();
            lblTituloHabilidades = new Label();
            lblBadgeHabilidades = new Label();
            tlpEntradaHabilidad = new TableLayoutPanel();
            pnlCampoHabilidad = new Panel();
            txtHabilidad = new TextBox();
            btnAgregarHabilidad = new Button();
            flpHabilidades = new FlowLayoutPanel();
            pnlTarjetaCompetencias = new Panel();
            tlpCompetencias = new TableLayoutPanel();
            tlpEncCompetencias = new TableLayoutPanel();
            lblIconoCompetencias = new Label();
            lblTituloCompetencias = new Label();
            lblBadgeCompetencias = new Label();
            tlpCamposCompetencia = new TableLayoutPanel();
            lblCompetencia = new Label();
            pnlCampoCompetencia = new Panel();
            txtCompetencia = new TextBox();
            lblDominio = new Label();
            tlpDominio = new TableLayoutPanel();
            btnBasico = new Button();
            btnIntermedio = new Button();
            btnAvanzado = new Button();
            btnAgregarCompetencia = new Button();
            pnlListaCompetencias = new Panel();
            tlpItemsCompetencias = new TableLayoutPanel();
            pnlTarjetaReferencias = new Panel();
            tlpReferencias = new TableLayoutPanel();
            tlpEncReferencias = new TableLayoutPanel();
            lblIconoReferencias = new Label();
            lblTituloReferencias = new Label();
            lblBadgeReferencias = new Label();
            tlpCamposReferencia = new TableLayoutPanel();
            lblNombreRef = new Label();
            lblTelefonoRef = new Label();
            pnlCampoNombreRef = new Panel();
            txtNombreRef = new TextBox();
            pnlCampoTelefonoRef = new Panel();
            txtTelefonoRef = new TextBox();
            lblTipo = new Label();
            tlpTipo = new TableLayoutPanel();
            btnPersonal = new Button();
            btnLaboral = new Button();
            btnAgregarReferencia = new Button();
            pnlListaReferencias = new Panel();
            tlpItemsReferencias = new TableLayoutPanel();
            pnlPie = new Panel();
            tlpPie = new TableLayoutPanel();
            lblIconoInfo = new Label();
            lblInfoPie = new Label();
            btnCancelar = new Button();
            btnGuardar = new Button();
            pnlLineaPie = new Panel();
            lblDescripcionExperiencia = new Label();
            pnlDescripcionExperiencia = new Panel();
            txtDescripcionExperiencia = new TextBox();
            tlpRaiz.SuspendLayout();
            pnlScrollCuerpo.SuspendLayout();
            tlpCuerpo.SuspendLayout();
            pnlTarjetaContacto.SuspendLayout();
            tlpContacto.SuspendLayout();
            tlpEncContacto.SuspendLayout();
            tlpFoto.SuspendLayout();
            pnlCampoNombre.SuspendLayout();
            tlpTelDepto.SuspendLayout();
            pnlCampoTelefono.SuspendLayout();
            pnlCampoDui.SuspendLayout();
            pnlCampoDepartamento.SuspendLayout();
            pnlCampoEmail.SuspendLayout();
            pnlCampoCargoColaborador.SuspendLayout();
            tlpEstado.SuspendLayout();
            pnlCampoObjetivo.SuspendLayout();
            tlpMedio.SuspendLayout();
            pnlTarjetaFormacion.SuspendLayout();
            tlpFormacion.SuspendLayout();
            tlpEncFormacion.SuspendLayout();
            tlpFilaFormacionA.SuspendLayout();
            pnlCampoInstitucion.SuspendLayout();
            pnlCampoTituloAcademico.SuspendLayout();
            tlpFilaFormacionB.SuspendLayout();
            pnlCampoAnioInicioFormacion.SuspendLayout();
            pnlCampoAnioFinFormacion.SuspendLayout();
            pnlListaFormacion.SuspendLayout();
            pnlTarjetaExperiencia.SuspendLayout();
            tlpExperiencia.SuspendLayout();
            tlpEncExperiencia.SuspendLayout();
            tlpFilaExperienciaA.SuspendLayout();
            pnlCampoCargo.SuspendLayout();
            pnlCampoEntidad.SuspendLayout();
            tlpFilaExperienciaB.SuspendLayout();
            pnlCampoAnioInicioExp.SuspendLayout();
            pnlCampoAnioFinExp.SuspendLayout();
            pnlListaExperiencia.SuspendLayout();
            tlpDerecha.SuspendLayout();
            pnlTarjetaHabilidades.SuspendLayout();
            tlpHabilidades.SuspendLayout();
            tlpEncHabilidades.SuspendLayout();
            tlpEntradaHabilidad.SuspendLayout();
            pnlCampoHabilidad.SuspendLayout();
            pnlTarjetaCompetencias.SuspendLayout();
            tlpCompetencias.SuspendLayout();
            tlpEncCompetencias.SuspendLayout();
            tlpCamposCompetencia.SuspendLayout();
            pnlCampoCompetencia.SuspendLayout();
            tlpDominio.SuspendLayout();
            pnlListaCompetencias.SuspendLayout();
            pnlTarjetaReferencias.SuspendLayout();
            tlpReferencias.SuspendLayout();
            tlpEncReferencias.SuspendLayout();
            tlpCamposReferencia.SuspendLayout();
            pnlCampoNombreRef.SuspendLayout();
            pnlCampoTelefonoRef.SuspendLayout();
            tlpTipo.SuspendLayout();
            pnlListaReferencias.SuspendLayout();
            pnlPie.SuspendLayout();
            tlpPie.SuspendLayout();
            pnlDescripcionExperiencia.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRaiz
            // 
            tlpRaiz.BackColor = Color.White;
            tlpRaiz.ColumnCount = 1;
            tlpRaiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRaiz.Controls.Add(pnlScrollCuerpo, 0, 0);
            tlpRaiz.Controls.Add(pnlPie, 0, 1);
            tlpRaiz.Dock = DockStyle.Fill;
            tlpRaiz.Location = new Point(0, 0);
            tlpRaiz.Margin = new Padding(0);
            tlpRaiz.Name = "tlpRaiz";
            tlpRaiz.RowCount = 2;
            tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tlpRaiz.Size = new Size(1284, 661);
            tlpRaiz.TabIndex = 0;
            // 
            // pnlScrollCuerpo
            // 
            pnlScrollCuerpo.AutoScroll = true;
            pnlScrollCuerpo.AutoScrollMinSize = new Size(1040, 1020);
            pnlScrollCuerpo.BackColor = Color.White;
            pnlScrollCuerpo.Controls.Add(tlpCuerpo);
            pnlScrollCuerpo.Dock = DockStyle.Fill;
            pnlScrollCuerpo.Location = new Point(0, 0);
            pnlScrollCuerpo.Margin = new Padding(0);
            pnlScrollCuerpo.Name = "pnlScrollCuerpo";
            pnlScrollCuerpo.Size = new Size(1284, 585);
            pnlScrollCuerpo.TabIndex = 1;
            // 
            // tlpCuerpo
            // 
            tlpCuerpo.ColumnCount = 3;
            tlpCuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpCuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tlpCuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
            tlpCuerpo.Controls.Add(pnlTarjetaContacto, 0, 0);
            tlpCuerpo.Controls.Add(tlpMedio, 1, 0);
            tlpCuerpo.Controls.Add(tlpDerecha, 2, 0);
            tlpCuerpo.Dock = DockStyle.Fill;
            tlpCuerpo.Location = new Point(0, 0);
            tlpCuerpo.Margin = new Padding(0);
            tlpCuerpo.MinimumSize = new Size(1040, 1020);
            tlpCuerpo.Name = "tlpCuerpo";
            tlpCuerpo.Padding = new Padding(28, 12, 28, 12);
            tlpCuerpo.RowCount = 1;
            tlpCuerpo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCuerpo.Size = new Size(1267, 1020);
            tlpCuerpo.TabIndex = 1;
            // 
            // pnlTarjetaContacto
            // 
            pnlTarjetaContacto.BackColor = Color.FromArgb(233, 228, 216);
            pnlTarjetaContacto.Controls.Add(tlpContacto);
            pnlTarjetaContacto.Dock = DockStyle.Fill;
            pnlTarjetaContacto.Location = new Point(28, 12);
            pnlTarjetaContacto.Margin = new Padding(0, 0, 8, 0);
            pnlTarjetaContacto.Name = "pnlTarjetaContacto";
            pnlTarjetaContacto.Padding = new Padding(1);
            pnlTarjetaContacto.Size = new Size(355, 996);
            pnlTarjetaContacto.TabIndex = 0;
            // 
            // tlpContacto
            // 
            tlpContacto.BackColor = Color.FromArgb(255, 254, 250);
            tlpContacto.ColumnCount = 1;
            tlpContacto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContacto.Controls.Add(tlpEncContacto, 0, 0);
            tlpContacto.Controls.Add(tlpFoto, 0, 1);
            tlpContacto.Controls.Add(lblNombre, 0, 2);
            tlpContacto.Controls.Add(pnlCampoNombre, 0, 3);
            tlpContacto.Controls.Add(tlpTelDepto, 0, 4);
            tlpContacto.Controls.Add(lblDepartamento, 0, 7);
            tlpContacto.Controls.Add(pnlCampoDepartamento, 0, 8);
            tlpContacto.Controls.Add(lblEmail, 0, 5);
            tlpContacto.Controls.Add(pnlCampoEmail, 0, 6);
            tlpContacto.Controls.Add(lblCargoColaborador, 0, 9);
            tlpContacto.Controls.Add(pnlCampoCargoColaborador, 0, 10);
            tlpContacto.Controls.Add(lblEstado, 0, 11);
            tlpContacto.Controls.Add(tlpEstado, 0, 12);
            tlpContacto.Controls.Add(lblObjetivo, 0, 13);
            tlpContacto.Controls.Add(pnlCampoObjetivo, 0, 14);
            tlpContacto.Controls.Add(lblContador, 0, 15);
            tlpContacto.Dock = DockStyle.Fill;
            tlpContacto.Location = new Point(1, 1);
            tlpContacto.Name = "tlpContacto";
            tlpContacto.Padding = new Padding(18, 12, 18, 8);
            tlpContacto.RowCount = 16;
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContacto.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpContacto.Size = new Size(353, 994);
            tlpContacto.TabIndex = 0;
            // 
            // tlpEncContacto
            // 
            tlpEncContacto.ColumnCount = 2;
            tlpEncContacto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpEncContacto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEncContacto.Controls.Add(lblIconoContacto, 0, 0);
            tlpEncContacto.Controls.Add(lblTituloContacto, 1, 0);
            tlpEncContacto.Dock = DockStyle.Fill;
            tlpEncContacto.Location = new Point(18, 12);
            tlpEncContacto.Margin = new Padding(0);
            tlpEncContacto.Name = "tlpEncContacto";
            tlpEncContacto.RowCount = 1;
            tlpEncContacto.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEncContacto.Size = new Size(317, 40);
            tlpEncContacto.TabIndex = 0;
            // 
            // lblIconoContacto
            // 
            lblIconoContacto.Anchor = AnchorStyles.None;
            lblIconoContacto.BackColor = Color.FromArgb(253, 243, 205);
            lblIconoContacto.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconoContacto.ForeColor = Color.FromArgb(176, 120, 0);
            lblIconoContacto.Location = new Point(5, 3);
            lblIconoContacto.Name = "lblIconoContacto";
            lblIconoContacto.Size = new Size(34, 34);
            lblIconoContacto.TabIndex = 0;
            lblIconoContacto.Text = "";
            lblIconoContacto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloContacto
            // 
            lblTituloContacto.Dock = DockStyle.Fill;
            lblTituloContacto.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTituloContacto.ForeColor = Color.FromArgb(34, 34, 34);
            lblTituloContacto.Location = new Point(44, 0);
            lblTituloContacto.Margin = new Padding(0);
            lblTituloContacto.Name = "lblTituloContacto";
            lblTituloContacto.Size = new Size(273, 40);
            lblTituloContacto.TabIndex = 1;
            lblTituloContacto.Text = "Información de contacto";
            lblTituloContacto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpFoto
            // 
            tlpFoto.ColumnCount = 2;
            tlpFoto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            tlpFoto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFoto.Controls.Add(btnSubirFoto, 0, 0);
            tlpFoto.Controls.Add(lblFotoInfo, 1, 0);
            tlpFoto.Dock = DockStyle.Fill;
            tlpFoto.Location = new Point(18, 52);
            tlpFoto.Margin = new Padding(0);
            tlpFoto.Name = "tlpFoto";
            tlpFoto.RowCount = 1;
            tlpFoto.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFoto.Size = new Size(317, 100);
            tlpFoto.TabIndex = 1;
            // 
            // btnSubirFoto
            // 
            btnSubirFoto.Anchor = AnchorStyles.Left;
            btnSubirFoto.BackColor = Color.FromArgb(255, 251, 235);
            btnSubirFoto.Cursor = Cursors.Hand;
            btnSubirFoto.FlatAppearance.BorderColor = Color.FromArgb(247, 201, 72);
            btnSubirFoto.FlatAppearance.BorderSize = 2;
            btnSubirFoto.FlatStyle = FlatStyle.Flat;
            btnSubirFoto.Font = new Font("Segoe UI", 9F);
            btnSubirFoto.ForeColor = Color.FromArgb(34, 34, 34);
            btnSubirFoto.Location = new Point(0, 4);
            btnSubirFoto.Margin = new Padding(0);
            btnSubirFoto.Name = "btnSubirFoto";
            btnSubirFoto.Size = new Size(92, 92);
            btnSubirFoto.TabIndex = 0;
            btnSubirFoto.Text = "\r\nSubir foto";
            btnSubirFoto.UseVisualStyleBackColor = false;
            btnSubirFoto.Click += btnSubirFoto_Click;
            // 
            // lblFotoInfo
            // 
            lblFotoInfo.Dock = DockStyle.Fill;
            lblFotoInfo.Font = new Font("Segoe UI", 8.5F);
            lblFotoInfo.ForeColor = Color.FromArgb(110, 110, 110);
            lblFotoInfo.Location = new Point(116, 0);
            lblFotoInfo.Margin = new Padding(8, 0, 0, 0);
            lblFotoInfo.Name = "lblFotoInfo";
            lblFotoInfo.Size = new Size(201, 100);
            lblFotoInfo.TabIndex = 1;
            lblFotoInfo.Text = "Foto del colaborador\r\nJPG o PNG, máx. 2 MB";
            lblFotoInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNombre
            // 
            lblNombre.Dock = DockStyle.Fill;
            lblNombre.Font = new Font("Segoe UI", 8.5F);
            lblNombre.ForeColor = Color.FromArgb(110, 110, 110);
            lblNombre.Location = new Point(18, 152);
            lblNombre.Margin = new Padding(0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(317, 22);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre completo *";
            lblNombre.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoNombre
            // 
            pnlCampoNombre.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoNombre.Controls.Add(txtNombre);
            pnlCampoNombre.Dock = DockStyle.Fill;
            pnlCampoNombre.Location = new Point(18, 174);
            pnlCampoNombre.Margin = new Padding(0, 0, 0, 12);
            pnlCampoNombre.Name = "pnlCampoNombre";
            pnlCampoNombre.Padding = new Padding(12, 10, 12, 0);
            pnlCampoNombre.Size = new Size(317, 38);
            pnlCampoNombre.TabIndex = 3;
            pnlCampoNombre.Tag = "campo";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(245, 242, 234);
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Dock = DockStyle.Fill;
            txtNombre.Font = new Font("Segoe UI", 10.5F);
            txtNombre.Location = new Point(12, 10);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Ej. María López Cruz";
            txtNombre.Size = new Size(293, 19);
            txtNombre.TabIndex = 0;
            // 
            // tlpTelDepto
            // 
            tlpTelDepto.ColumnCount = 2;
            tlpTelDepto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTelDepto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTelDepto.Controls.Add(lblTelefono, 0, 0);
            tlpTelDepto.Controls.Add(lblDui, 1, 0);
            tlpTelDepto.Controls.Add(pnlCampoTelefono, 0, 1);
            tlpTelDepto.Controls.Add(pnlCampoDui, 1, 1);
            tlpTelDepto.Dock = DockStyle.Fill;
            tlpTelDepto.Location = new Point(18, 224);
            tlpTelDepto.Margin = new Padding(0);
            tlpTelDepto.Name = "tlpTelDepto";
            tlpTelDepto.RowCount = 2;
            tlpTelDepto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpTelDepto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTelDepto.Size = new Size(317, 72);
            tlpTelDepto.TabIndex = 4;
            // 
            // lblTelefono
            // 
            lblTelefono.Dock = DockStyle.Fill;
            lblTelefono.Font = new Font("Segoe UI", 8.5F);
            lblTelefono.ForeColor = Color.FromArgb(110, 110, 110);
            lblTelefono.Location = new Point(0, 0);
            lblTelefono.Margin = new Padding(0);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(158, 22);
            lblTelefono.TabIndex = 0;
            lblTelefono.Text = "Teléfono móvil *";
            lblTelefono.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblDui
            // 
            lblDui.Dock = DockStyle.Fill;
            lblDui.Font = new Font("Segoe UI", 8.5F);
            lblDui.ForeColor = Color.FromArgb(110, 110, 110);
            lblDui.Location = new Point(166, 0);
            lblDui.Margin = new Padding(8, 0, 0, 0);
            lblDui.Name = "lblDui";
            lblDui.Size = new Size(151, 22);
            lblDui.TabIndex = 1;
            lblDui.Text = "DUI *";
            lblDui.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoTelefono
            // 
            pnlCampoTelefono.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoTelefono.Controls.Add(txtTelefono);
            pnlCampoTelefono.Dock = DockStyle.Fill;
            pnlCampoTelefono.Location = new Point(0, 22);
            pnlCampoTelefono.Margin = new Padding(0, 0, 8, 12);
            pnlCampoTelefono.Name = "pnlCampoTelefono";
            pnlCampoTelefono.Padding = new Padding(12, 10, 12, 0);
            pnlCampoTelefono.Size = new Size(150, 38);
            pnlCampoTelefono.TabIndex = 2;
            pnlCampoTelefono.Tag = "campo";
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.FromArgb(245, 242, 234);
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.Dock = DockStyle.Fill;
            txtTelefono.Font = new Font("Segoe UI", 10.5F);
            txtTelefono.Location = new Point(12, 10);
            txtTelefono.MaxLength = 9;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "7000-0000";
            txtTelefono.Size = new Size(126, 19);
            txtTelefono.TabIndex = 1;
            // 
            // pnlCampoDui
            // 
            pnlCampoDui.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoDui.Controls.Add(txtDui);
            pnlCampoDui.Dock = DockStyle.Fill;
            pnlCampoDui.Location = new Point(166, 22);
            pnlCampoDui.Margin = new Padding(8, 0, 0, 12);
            pnlCampoDui.Name = "pnlCampoDui";
            pnlCampoDui.Padding = new Padding(12, 10, 12, 0);
            pnlCampoDui.Size = new Size(151, 38);
            pnlCampoDui.TabIndex = 3;
            pnlCampoDui.Tag = "campo";
            // 
            // txtDui
            // 
            txtDui.BackColor = Color.FromArgb(245, 242, 234);
            txtDui.BorderStyle = BorderStyle.None;
            txtDui.Dock = DockStyle.Fill;
            txtDui.Font = new Font("Segoe UI", 10.5F);
            txtDui.Location = new Point(12, 10);
            txtDui.MaxLength = 10;
            txtDui.Name = "txtDui";
            txtDui.PlaceholderText = "00000000-0";
            txtDui.Size = new Size(127, 19);
            txtDui.TabIndex = 2;
            // 
            // lblDepartamento
            // 
            lblDepartamento.Dock = DockStyle.Fill;
            lblDepartamento.Font = new Font("Segoe UI", 8.5F);
            lblDepartamento.ForeColor = Color.FromArgb(110, 110, 110);
            lblDepartamento.Location = new Point(18, 368);
            lblDepartamento.Margin = new Padding(0);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(317, 22);
            lblDepartamento.TabIndex = 7;
            lblDepartamento.Text = "Departamento *";
            lblDepartamento.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoDepartamento
            // 
            pnlCampoDepartamento.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoDepartamento.Controls.Add(cboDepartamento);
            pnlCampoDepartamento.Dock = DockStyle.Fill;
            pnlCampoDepartamento.Location = new Point(18, 390);
            pnlCampoDepartamento.Margin = new Padding(0, 0, 0, 12);
            pnlCampoDepartamento.Name = "pnlCampoDepartamento";
            pnlCampoDepartamento.Padding = new Padding(8, 6, 6, 0);
            pnlCampoDepartamento.Size = new Size(317, 38);
            pnlCampoDepartamento.TabIndex = 8;
            pnlCampoDepartamento.Tag = "campo";
            // 
            // cboDepartamento
            // 
            cboDepartamento.BackColor = Color.FromArgb(245, 242, 234);
            cboDepartamento.Dock = DockStyle.Fill;
            cboDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartamento.FlatStyle = FlatStyle.Flat;
            cboDepartamento.Font = new Font("Segoe UI", 10.5F);
            cboDepartamento.Items.AddRange(new object[] { "Tecnología", "Recursos Humanos", "Finanzas", "Operaciones", "Ventas" });
            cboDepartamento.Location = new Point(8, 6);
            cboDepartamento.Name = "cboDepartamento";
            cboDepartamento.Size = new Size(303, 27);
            cboDepartamento.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 8.5F);
            lblEmail.ForeColor = Color.FromArgb(110, 110, 110);
            lblEmail.Location = new Point(18, 296);
            lblEmail.Margin = new Padding(0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(317, 22);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email *";
            lblEmail.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoEmail
            // 
            pnlCampoEmail.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoEmail.Controls.Add(txtEmail);
            pnlCampoEmail.Dock = DockStyle.Fill;
            pnlCampoEmail.Location = new Point(18, 318);
            pnlCampoEmail.Margin = new Padding(0, 0, 0, 12);
            pnlCampoEmail.Name = "pnlCampoEmail";
            pnlCampoEmail.Padding = new Padding(12, 10, 12, 0);
            pnlCampoEmail.Size = new Size(317, 38);
            pnlCampoEmail.TabIndex = 6;
            pnlCampoEmail.Tag = "campo";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(245, 242, 234);
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(12, 10);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "correo@empresa.com";
            txtEmail.Size = new Size(293, 19);
            txtEmail.TabIndex = 3;
            // 
            // lblCargoColaborador
            // 
            lblCargoColaborador.Dock = DockStyle.Fill;
            lblCargoColaborador.Font = new Font("Segoe UI", 8.5F);
            lblCargoColaborador.ForeColor = Color.FromArgb(110, 110, 110);
            lblCargoColaborador.Location = new Point(18, 440);
            lblCargoColaborador.Margin = new Padding(0);
            lblCargoColaborador.Name = "lblCargoColaborador";
            lblCargoColaborador.Size = new Size(317, 22);
            lblCargoColaborador.TabIndex = 9;
            lblCargoColaborador.Text = "Cargo *";
            lblCargoColaborador.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoCargoColaborador
            // 
            pnlCampoCargoColaborador.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoCargoColaborador.Controls.Add(cboCargo);
            pnlCampoCargoColaborador.Dock = DockStyle.Fill;
            pnlCampoCargoColaborador.Location = new Point(18, 462);
            pnlCampoCargoColaborador.Margin = new Padding(0, 0, 0, 12);
            pnlCampoCargoColaborador.Name = "pnlCampoCargoColaborador";
            pnlCampoCargoColaborador.Padding = new Padding(8, 6, 6, 0);
            pnlCampoCargoColaborador.Size = new Size(317, 38);
            pnlCampoCargoColaborador.TabIndex = 10;
            pnlCampoCargoColaborador.Tag = "campo";
            // 
            // cboCargo
            // 
            cboCargo.BackColor = Color.FromArgb(245, 242, 234);
            cboCargo.Dock = DockStyle.Fill;
            cboCargo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCargo.FlatStyle = FlatStyle.Flat;
            cboCargo.Font = new Font("Segoe UI", 10.5F);
            cboCargo.Items.AddRange(new object[] { "Gerente", "Analista", "Desarrollador", "Asistente", "Supervisor" });
            cboCargo.Location = new Point(8, 6);
            cboCargo.Name = "cboCargo";
            cboCargo.Size = new Size(303, 27);
            cboCargo.TabIndex = 5;
            // 
            // lblEstado
            // 
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Font = new Font("Segoe UI", 8.5F);
            lblEstado.ForeColor = Color.FromArgb(110, 110, 110);
            lblEstado.Location = new Point(18, 512);
            lblEstado.Margin = new Padding(0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(317, 22);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "Estado";
            lblEstado.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tlpEstado
            // 
            tlpEstado.BackColor = Color.FromArgb(240, 236, 224);
            tlpEstado.ColumnCount = 2;
            tlpEstado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpEstado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpEstado.Controls.Add(btnActivo, 0, 0);
            tlpEstado.Controls.Add(btnInactivo, 1, 0);
            tlpEstado.Dock = DockStyle.Fill;
            tlpEstado.Location = new Point(18, 534);
            tlpEstado.Margin = new Padding(0, 0, 0, 12);
            tlpEstado.Name = "tlpEstado";
            tlpEstado.Padding = new Padding(3);
            tlpEstado.RowCount = 1;
            tlpEstado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEstado.Size = new Size(317, 38);
            tlpEstado.TabIndex = 12;
            // 
            // btnActivo
            // 
            btnActivo.BackColor = Color.FromArgb(28, 28, 28);
            btnActivo.Cursor = Cursors.Hand;
            btnActivo.Dock = DockStyle.Fill;
            btnActivo.FlatAppearance.BorderSize = 0;
            btnActivo.FlatStyle = FlatStyle.Flat;
            btnActivo.Font = new Font("Segoe UI", 9.5F);
            btnActivo.ForeColor = Color.White;
            btnActivo.Location = new Point(3, 3);
            btnActivo.Margin = new Padding(0);
            btnActivo.Name = "btnActivo";
            btnActivo.Size = new Size(155, 32);
            btnActivo.TabIndex = 0;
            btnActivo.TabStop = false;
            btnActivo.Text = "Activo";
            btnActivo.UseVisualStyleBackColor = false;
            // 
            // btnInactivo
            // 
            btnInactivo.BackColor = Color.FromArgb(240, 236, 224);
            btnInactivo.Cursor = Cursors.Hand;
            btnInactivo.Dock = DockStyle.Fill;
            btnInactivo.FlatAppearance.BorderSize = 0;
            btnInactivo.FlatStyle = FlatStyle.Flat;
            btnInactivo.Font = new Font("Segoe UI", 9.5F);
            btnInactivo.ForeColor = Color.FromArgb(110, 110, 110);
            btnInactivo.Location = new Point(158, 3);
            btnInactivo.Margin = new Padding(0);
            btnInactivo.Name = "btnInactivo";
            btnInactivo.Size = new Size(156, 32);
            btnInactivo.TabIndex = 1;
            btnInactivo.TabStop = false;
            btnInactivo.Text = "Inactivo";
            btnInactivo.UseVisualStyleBackColor = false;
            // 
            // lblObjetivo
            // 
            lblObjetivo.Dock = DockStyle.Fill;
            lblObjetivo.Font = new Font("Segoe UI", 8.5F);
            lblObjetivo.ForeColor = Color.FromArgb(110, 110, 110);
            lblObjetivo.Location = new Point(18, 584);
            lblObjetivo.Margin = new Padding(0);
            lblObjetivo.Name = "lblObjetivo";
            lblObjetivo.Size = new Size(317, 22);
            lblObjetivo.TabIndex = 13;
            lblObjetivo.Text = "Objetivo";
            lblObjetivo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoObjetivo
            // 
            pnlCampoObjetivo.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoObjetivo.Controls.Add(txtObjetivo);
            pnlCampoObjetivo.Dock = DockStyle.Fill;
            pnlCampoObjetivo.Location = new Point(18, 606);
            pnlCampoObjetivo.Margin = new Padding(0);
            pnlCampoObjetivo.Name = "pnlCampoObjetivo";
            pnlCampoObjetivo.Padding = new Padding(12, 10, 12, 8);
            pnlCampoObjetivo.Size = new Size(317, 360);
            pnlCampoObjetivo.TabIndex = 14;
            pnlCampoObjetivo.Tag = "campo";
            // 
            // txtObjetivo
            // 
            txtObjetivo.BackColor = Color.FromArgb(245, 242, 234);
            txtObjetivo.BorderStyle = BorderStyle.None;
            txtObjetivo.Dock = DockStyle.Fill;
            txtObjetivo.Font = new Font("Segoe UI", 10.5F);
            txtObjetivo.Location = new Point(12, 10);
            txtObjetivo.MaxLength = 300;
            txtObjetivo.Multiline = true;
            txtObjetivo.Name = "txtObjetivo";
            txtObjetivo.PlaceholderText = "Describe el objetivo profesional";
            txtObjetivo.ScrollBars = ScrollBars.Vertical;
            txtObjetivo.Size = new Size(293, 342);
            txtObjetivo.TabIndex = 6;
            // 
            // lblContador
            // 
            lblContador.Dock = DockStyle.Fill;
            lblContador.Font = new Font("Segoe UI", 8F);
            lblContador.ForeColor = Color.FromArgb(110, 110, 110);
            lblContador.Location = new Point(18, 966);
            lblContador.Margin = new Padding(0);
            lblContador.Name = "lblContador";
            lblContador.Size = new Size(317, 20);
            lblContador.TabIndex = 15;
            lblContador.Text = "0 / 300";
            lblContador.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tlpMedio
            // 
            tlpMedio.ColumnCount = 1;
            tlpMedio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMedio.Controls.Add(pnlTarjetaFormacion, 0, 0);
            tlpMedio.Controls.Add(pnlTarjetaExperiencia, 0, 1);
            tlpMedio.Dock = DockStyle.Fill;
            tlpMedio.Location = new Point(399, 12);
            tlpMedio.Margin = new Padding(8, 0, 8, 0);
            tlpMedio.Name = "tlpMedio";
            tlpMedio.RowCount = 2;
            tlpMedio.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMedio.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMedio.Size = new Size(383, 996);
            tlpMedio.TabIndex = 1;
            // 
            // pnlTarjetaFormacion
            // 
            pnlTarjetaFormacion.BackColor = Color.FromArgb(233, 228, 216);
            pnlTarjetaFormacion.Controls.Add(tlpFormacion);
            pnlTarjetaFormacion.Dock = DockStyle.Fill;
            pnlTarjetaFormacion.Location = new Point(0, 0);
            pnlTarjetaFormacion.Margin = new Padding(0, 0, 0, 8);
            pnlTarjetaFormacion.Name = "pnlTarjetaFormacion";
            pnlTarjetaFormacion.Padding = new Padding(1);
            pnlTarjetaFormacion.Size = new Size(383, 490);
            pnlTarjetaFormacion.TabIndex = 0;
            // 
            // tlpFormacion
            // 
            tlpFormacion.BackColor = Color.FromArgb(255, 254, 250);
            tlpFormacion.ColumnCount = 1;
            tlpFormacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFormacion.Controls.Add(tlpEncFormacion, 0, 0);
            tlpFormacion.Controls.Add(tlpFilaFormacionA, 0, 1);
            tlpFormacion.Controls.Add(tlpFilaFormacionB, 0, 2);
            tlpFormacion.Controls.Add(btnAgregarFormacion, 0, 3);
            tlpFormacion.Controls.Add(pnlListaFormacion, 0, 4);
            tlpFormacion.Dock = DockStyle.Fill;
            tlpFormacion.Location = new Point(1, 1);
            tlpFormacion.Name = "tlpFormacion";
            tlpFormacion.Padding = new Padding(18, 12, 18, 8);
            tlpFormacion.RowCount = 5;
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpFormacion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFormacion.Size = new Size(381, 488);
            tlpFormacion.TabIndex = 0;
            // 
            // tlpEncFormacion
            // 
            tlpEncFormacion.ColumnCount = 4;
            tlpEncFormacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpEncFormacion.ColumnStyles.Add(new ColumnStyle());
            tlpEncFormacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpEncFormacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEncFormacion.Controls.Add(lblIconoFormacion, 0, 0);
            tlpEncFormacion.Controls.Add(lblTituloFormacion, 1, 0);
            tlpEncFormacion.Controls.Add(lblBadgeFormacion, 2, 0);
            tlpEncFormacion.Dock = DockStyle.Fill;
            tlpEncFormacion.Location = new Point(18, 12);
            tlpEncFormacion.Margin = new Padding(0);
            tlpEncFormacion.Name = "tlpEncFormacion";
            tlpEncFormacion.RowCount = 1;
            tlpEncFormacion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEncFormacion.Size = new Size(345, 40);
            tlpEncFormacion.TabIndex = 0;
            // 
            // lblIconoFormacion
            // 
            lblIconoFormacion.Anchor = AnchorStyles.None;
            lblIconoFormacion.BackColor = Color.FromArgb(253, 243, 205);
            lblIconoFormacion.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconoFormacion.ForeColor = Color.FromArgb(176, 120, 0);
            lblIconoFormacion.Location = new Point(5, 3);
            lblIconoFormacion.Name = "lblIconoFormacion";
            lblIconoFormacion.Size = new Size(34, 34);
            lblIconoFormacion.TabIndex = 0;
            lblIconoFormacion.Text = "";
            lblIconoFormacion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloFormacion
            // 
            lblTituloFormacion.Anchor = AnchorStyles.Left;
            lblTituloFormacion.AutoSize = true;
            lblTituloFormacion.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTituloFormacion.ForeColor = Color.FromArgb(34, 34, 34);
            lblTituloFormacion.Location = new Point(44, 10);
            lblTituloFormacion.Margin = new Padding(0);
            lblTituloFormacion.Name = "lblTituloFormacion";
            lblTituloFormacion.Size = new Size(158, 20);
            lblTituloFormacion.TabIndex = 1;
            lblTituloFormacion.Text = "Formación académica";
            // 
            // lblBadgeFormacion
            // 
            lblBadgeFormacion.Anchor = AnchorStyles.None;
            lblBadgeFormacion.BackColor = Color.FromArgb(253, 243, 205);
            lblBadgeFormacion.Font = new Font("Segoe UI", 8.5F);
            lblBadgeFormacion.Location = new Point(208, 10);
            lblBadgeFormacion.Name = "lblBadgeFormacion";
            lblBadgeFormacion.Size = new Size(28, 20);
            lblBadgeFormacion.TabIndex = 2;
            lblBadgeFormacion.Text = "0";
            lblBadgeFormacion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpFilaFormacionA
            // 
            tlpFilaFormacionA.ColumnCount = 2;
            tlpFilaFormacionA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaFormacionA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaFormacionA.Controls.Add(lblInstitucion, 0, 0);
            tlpFilaFormacionA.Controls.Add(lblTituloAcademico, 1, 0);
            tlpFilaFormacionA.Controls.Add(pnlCampoInstitucion, 0, 1);
            tlpFilaFormacionA.Controls.Add(pnlCampoTituloAcademico, 1, 1);
            tlpFilaFormacionA.Dock = DockStyle.Fill;
            tlpFilaFormacionA.Location = new Point(18, 52);
            tlpFilaFormacionA.Margin = new Padding(0);
            tlpFilaFormacionA.Name = "tlpFilaFormacionA";
            tlpFilaFormacionA.RowCount = 2;
            tlpFilaFormacionA.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpFilaFormacionA.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpFilaFormacionA.Size = new Size(345, 72);
            tlpFilaFormacionA.TabIndex = 1;
            // 
            // lblInstitucion
            // 
            lblInstitucion.Dock = DockStyle.Fill;
            lblInstitucion.Font = new Font("Segoe UI", 8.5F);
            lblInstitucion.ForeColor = Color.FromArgb(110, 110, 110);
            lblInstitucion.Location = new Point(0, 0);
            lblInstitucion.Margin = new Padding(0);
            lblInstitucion.Name = "lblInstitucion";
            lblInstitucion.Size = new Size(172, 22);
            lblInstitucion.TabIndex = 0;
            lblInstitucion.Text = "Institución";
            lblInstitucion.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblTituloAcademico
            // 
            lblTituloAcademico.Dock = DockStyle.Fill;
            lblTituloAcademico.Font = new Font("Segoe UI", 8.5F);
            lblTituloAcademico.ForeColor = Color.FromArgb(110, 110, 110);
            lblTituloAcademico.Location = new Point(180, 0);
            lblTituloAcademico.Margin = new Padding(8, 0, 0, 0);
            lblTituloAcademico.Name = "lblTituloAcademico";
            lblTituloAcademico.Size = new Size(165, 22);
            lblTituloAcademico.TabIndex = 1;
            lblTituloAcademico.Text = "Título";
            lblTituloAcademico.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoInstitucion
            // 
            pnlCampoInstitucion.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoInstitucion.Controls.Add(txtInstitucion);
            pnlCampoInstitucion.Dock = DockStyle.Fill;
            pnlCampoInstitucion.Location = new Point(0, 22);
            pnlCampoInstitucion.Margin = new Padding(0, 0, 8, 12);
            pnlCampoInstitucion.Name = "pnlCampoInstitucion";
            pnlCampoInstitucion.Padding = new Padding(12, 10, 12, 0);
            pnlCampoInstitucion.Size = new Size(164, 38);
            pnlCampoInstitucion.TabIndex = 2;
            pnlCampoInstitucion.Tag = "campo";
            // 
            // txtInstitucion
            // 
            txtInstitucion.BackColor = Color.FromArgb(245, 242, 234);
            txtInstitucion.BorderStyle = BorderStyle.None;
            txtInstitucion.Dock = DockStyle.Fill;
            txtInstitucion.Font = new Font("Segoe UI", 10.5F);
            txtInstitucion.Location = new Point(12, 10);
            txtInstitucion.Name = "txtInstitucion";
            txtInstitucion.PlaceholderText = "Universidad";
            txtInstitucion.Size = new Size(140, 19);
            txtInstitucion.TabIndex = 0;
            // 
            // pnlCampoTituloAcademico
            // 
            pnlCampoTituloAcademico.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoTituloAcademico.Controls.Add(txtTituloAcademico);
            pnlCampoTituloAcademico.Dock = DockStyle.Fill;
            pnlCampoTituloAcademico.Location = new Point(180, 22);
            pnlCampoTituloAcademico.Margin = new Padding(8, 0, 0, 12);
            pnlCampoTituloAcademico.Name = "pnlCampoTituloAcademico";
            pnlCampoTituloAcademico.Padding = new Padding(12, 10, 12, 0);
            pnlCampoTituloAcademico.Size = new Size(165, 38);
            pnlCampoTituloAcademico.TabIndex = 3;
            pnlCampoTituloAcademico.Tag = "campo";
            // 
            // txtTituloAcademico
            // 
            txtTituloAcademico.BackColor = Color.FromArgb(245, 242, 234);
            txtTituloAcademico.BorderStyle = BorderStyle.None;
            txtTituloAcademico.Dock = DockStyle.Fill;
            txtTituloAcademico.Font = new Font("Segoe UI", 10.5F);
            txtTituloAcademico.Location = new Point(12, 10);
            txtTituloAcademico.Name = "txtTituloAcademico";
            txtTituloAcademico.PlaceholderText = "Título obtenido";
            txtTituloAcademico.Size = new Size(141, 19);
            txtTituloAcademico.TabIndex = 1;
            // 
            // tlpFilaFormacionB
            // 
            tlpFilaFormacionB.ColumnCount = 2;
            tlpFilaFormacionB.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaFormacionB.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaFormacionB.Controls.Add(lblAnioInicioFormacion, 0, 0);
            tlpFilaFormacionB.Controls.Add(lblAnioFinFormacion, 1, 0);
            tlpFilaFormacionB.Controls.Add(pnlCampoAnioInicioFormacion, 0, 1);
            tlpFilaFormacionB.Controls.Add(pnlCampoAnioFinFormacion, 1, 1);
            tlpFilaFormacionB.Dock = DockStyle.Fill;
            tlpFilaFormacionB.Location = new Point(18, 124);
            tlpFilaFormacionB.Margin = new Padding(0);
            tlpFilaFormacionB.Name = "tlpFilaFormacionB";
            tlpFilaFormacionB.RowCount = 2;
            tlpFilaFormacionB.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpFilaFormacionB.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpFilaFormacionB.Size = new Size(345, 72);
            tlpFilaFormacionB.TabIndex = 2;
            // 
            // lblAnioInicioFormacion
            // 
            lblAnioInicioFormacion.Dock = DockStyle.Fill;
            lblAnioInicioFormacion.Font = new Font("Segoe UI", 8.5F);
            lblAnioInicioFormacion.ForeColor = Color.FromArgb(110, 110, 110);
            lblAnioInicioFormacion.Location = new Point(0, 0);
            lblAnioInicioFormacion.Margin = new Padding(0);
            lblAnioInicioFormacion.Name = "lblAnioInicioFormacion";
            lblAnioInicioFormacion.Size = new Size(172, 22);
            lblAnioInicioFormacion.TabIndex = 0;
            lblAnioInicioFormacion.Text = "Año inicio";
            lblAnioInicioFormacion.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblAnioFinFormacion
            // 
            lblAnioFinFormacion.Dock = DockStyle.Fill;
            lblAnioFinFormacion.Font = new Font("Segoe UI", 8.5F);
            lblAnioFinFormacion.ForeColor = Color.FromArgb(110, 110, 110);
            lblAnioFinFormacion.Location = new Point(180, 0);
            lblAnioFinFormacion.Margin = new Padding(8, 0, 0, 0);
            lblAnioFinFormacion.Name = "lblAnioFinFormacion";
            lblAnioFinFormacion.Size = new Size(165, 22);
            lblAnioFinFormacion.TabIndex = 1;
            lblAnioFinFormacion.Text = "Año fin";
            lblAnioFinFormacion.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoAnioInicioFormacion
            // 
            pnlCampoAnioInicioFormacion.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoAnioInicioFormacion.Controls.Add(txtAnioInicioFormacion);
            pnlCampoAnioInicioFormacion.Dock = DockStyle.Fill;
            pnlCampoAnioInicioFormacion.Location = new Point(0, 22);
            pnlCampoAnioInicioFormacion.Margin = new Padding(0, 0, 8, 12);
            pnlCampoAnioInicioFormacion.Name = "pnlCampoAnioInicioFormacion";
            pnlCampoAnioInicioFormacion.Padding = new Padding(12, 10, 12, 0);
            pnlCampoAnioInicioFormacion.Size = new Size(164, 38);
            pnlCampoAnioInicioFormacion.TabIndex = 4;
            pnlCampoAnioInicioFormacion.Tag = "campo";
            // 
            // txtAnioInicioFormacion
            // 
            txtAnioInicioFormacion.BackColor = Color.FromArgb(245, 242, 234);
            txtAnioInicioFormacion.BorderStyle = BorderStyle.None;
            txtAnioInicioFormacion.Dock = DockStyle.Fill;
            txtAnioInicioFormacion.Font = new Font("Segoe UI", 10.5F);
            txtAnioInicioFormacion.Location = new Point(12, 10);
            txtAnioInicioFormacion.MaxLength = 4;
            txtAnioInicioFormacion.Name = "txtAnioInicioFormacion";
            txtAnioInicioFormacion.PlaceholderText = "2020";
            txtAnioInicioFormacion.Size = new Size(140, 19);
            txtAnioInicioFormacion.TabIndex = 2;
            // 
            // pnlCampoAnioFinFormacion
            // 
            pnlCampoAnioFinFormacion.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoAnioFinFormacion.Controls.Add(txtAnioFinFormacion);
            pnlCampoAnioFinFormacion.Dock = DockStyle.Fill;
            pnlCampoAnioFinFormacion.Location = new Point(180, 22);
            pnlCampoAnioFinFormacion.Margin = new Padding(8, 0, 0, 12);
            pnlCampoAnioFinFormacion.Name = "pnlCampoAnioFinFormacion";
            pnlCampoAnioFinFormacion.Padding = new Padding(12, 10, 12, 0);
            pnlCampoAnioFinFormacion.Size = new Size(165, 38);
            pnlCampoAnioFinFormacion.TabIndex = 5;
            pnlCampoAnioFinFormacion.Tag = "campo";
            // 
            // txtAnioFinFormacion
            // 
            txtAnioFinFormacion.BackColor = Color.FromArgb(245, 242, 234);
            txtAnioFinFormacion.BorderStyle = BorderStyle.None;
            txtAnioFinFormacion.Dock = DockStyle.Fill;
            txtAnioFinFormacion.Font = new Font("Segoe UI", 10.5F);
            txtAnioFinFormacion.Location = new Point(12, 10);
            txtAnioFinFormacion.MaxLength = 4;
            txtAnioFinFormacion.Name = "txtAnioFinFormacion";
            txtAnioFinFormacion.PlaceholderText = "2024";
            txtAnioFinFormacion.Size = new Size(141, 19);
            txtAnioFinFormacion.TabIndex = 3;
            // 
            // btnAgregarFormacion
            // 
            btnAgregarFormacion.BackColor = Color.FromArgb(247, 201, 72);
            btnAgregarFormacion.Cursor = Cursors.Hand;
            btnAgregarFormacion.Dock = DockStyle.Fill;
            btnAgregarFormacion.FlatAppearance.BorderSize = 0;
            btnAgregarFormacion.FlatStyle = FlatStyle.Flat;
            btnAgregarFormacion.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAgregarFormacion.ForeColor = Color.FromArgb(34, 34, 34);
            btnAgregarFormacion.Location = new Point(18, 196);
            btnAgregarFormacion.Margin = new Padding(0, 0, 0, 6);
            btnAgregarFormacion.Name = "btnAgregarFormacion";
            btnAgregarFormacion.Size = new Size(345, 38);
            btnAgregarFormacion.TabIndex = 3;
            btnAgregarFormacion.Text = "+  Agregar formación";
            btnAgregarFormacion.UseVisualStyleBackColor = false;
            btnAgregarFormacion.Click += btnAgregarFormacion_Click;
            // 
            // pnlListaFormacion
            // 
            pnlListaFormacion.AutoScroll = true;
            pnlListaFormacion.Controls.Add(tlpItemsFormacion);
            pnlListaFormacion.Dock = DockStyle.Fill;
            pnlListaFormacion.Location = new Point(18, 246);
            pnlListaFormacion.Margin = new Padding(0, 6, 0, 0);
            pnlListaFormacion.Name = "pnlListaFormacion";
            pnlListaFormacion.Size = new Size(345, 234);
            pnlListaFormacion.TabIndex = 4;
            // 
            // tlpItemsFormacion
            // 
            tlpItemsFormacion.AutoSize = true;
            tlpItemsFormacion.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpItemsFormacion.ColumnCount = 1;
            tlpItemsFormacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpItemsFormacion.Dock = DockStyle.Top;
            tlpItemsFormacion.Location = new Point(0, 0);
            tlpItemsFormacion.Name = "tlpItemsFormacion";
            tlpItemsFormacion.Size = new Size(345, 0);
            tlpItemsFormacion.TabIndex = 0;
            // 
            // pnlTarjetaExperiencia
            // 
            pnlTarjetaExperiencia.BackColor = Color.FromArgb(233, 228, 216);
            pnlTarjetaExperiencia.Controls.Add(tlpExperiencia);
            pnlTarjetaExperiencia.Dock = DockStyle.Fill;
            pnlTarjetaExperiencia.Location = new Point(0, 506);
            pnlTarjetaExperiencia.Margin = new Padding(0, 8, 0, 0);
            pnlTarjetaExperiencia.Name = "pnlTarjetaExperiencia";
            pnlTarjetaExperiencia.Padding = new Padding(1);
            pnlTarjetaExperiencia.Size = new Size(383, 490);
            pnlTarjetaExperiencia.TabIndex = 1;
            // 
            // tlpExperiencia
            // 
            tlpExperiencia.BackColor = Color.FromArgb(255, 254, 250);
            tlpExperiencia.ColumnCount = 1;
            tlpExperiencia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpExperiencia.Controls.Add(tlpEncExperiencia, 0, 0);
            tlpExperiencia.Controls.Add(tlpFilaExperienciaA, 0, 1);
            tlpExperiencia.Controls.Add(tlpFilaExperienciaB, 0, 2);
            tlpExperiencia.Controls.Add(btnAgregarExperiencia, 0, 3);
            tlpExperiencia.Controls.Add(pnlListaExperiencia, 0, 4);
            tlpExperiencia.Dock = DockStyle.Fill;
            tlpExperiencia.Location = new Point(1, 1);
            tlpExperiencia.Name = "tlpExperiencia";
            tlpExperiencia.Padding = new Padding(18, 12, 18, 8);
            tlpExperiencia.RowCount = 5;
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpExperiencia.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpExperiencia.Size = new Size(381, 488);
            tlpExperiencia.TabIndex = 0;
            // 
            // tlpEncExperiencia
            // 
            tlpEncExperiencia.ColumnCount = 4;
            tlpEncExperiencia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpEncExperiencia.ColumnStyles.Add(new ColumnStyle());
            tlpEncExperiencia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpEncExperiencia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEncExperiencia.Controls.Add(lblIconoExperiencia, 0, 0);
            tlpEncExperiencia.Controls.Add(lblTituloExperiencia, 1, 0);
            tlpEncExperiencia.Controls.Add(lblBadgeExperiencia, 2, 0);
            tlpEncExperiencia.Dock = DockStyle.Fill;
            tlpEncExperiencia.Location = new Point(18, 12);
            tlpEncExperiencia.Margin = new Padding(0);
            tlpEncExperiencia.Name = "tlpEncExperiencia";
            tlpEncExperiencia.RowCount = 1;
            tlpEncExperiencia.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEncExperiencia.Size = new Size(345, 40);
            tlpEncExperiencia.TabIndex = 0;
            // 
            // lblIconoExperiencia
            // 
            lblIconoExperiencia.Anchor = AnchorStyles.None;
            lblIconoExperiencia.BackColor = Color.FromArgb(253, 243, 205);
            lblIconoExperiencia.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconoExperiencia.ForeColor = Color.FromArgb(176, 120, 0);
            lblIconoExperiencia.Location = new Point(5, 3);
            lblIconoExperiencia.Name = "lblIconoExperiencia";
            lblIconoExperiencia.Size = new Size(34, 34);
            lblIconoExperiencia.TabIndex = 0;
            lblIconoExperiencia.Text = "";
            lblIconoExperiencia.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloExperiencia
            // 
            lblTituloExperiencia.Anchor = AnchorStyles.Left;
            lblTituloExperiencia.AutoSize = true;
            lblTituloExperiencia.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTituloExperiencia.ForeColor = Color.FromArgb(34, 34, 34);
            lblTituloExperiencia.Location = new Point(44, 10);
            lblTituloExperiencia.Margin = new Padding(0);
            lblTituloExperiencia.Name = "lblTituloExperiencia";
            lblTituloExperiencia.Size = new Size(169, 20);
            lblTituloExperiencia.TabIndex = 1;
            lblTituloExperiencia.Text = "Experiencia profesional";
            // 
            // lblBadgeExperiencia
            // 
            lblBadgeExperiencia.Anchor = AnchorStyles.None;
            lblBadgeExperiencia.BackColor = Color.FromArgb(253, 243, 205);
            lblBadgeExperiencia.Font = new Font("Segoe UI", 8.5F);
            lblBadgeExperiencia.Location = new Point(219, 10);
            lblBadgeExperiencia.Name = "lblBadgeExperiencia";
            lblBadgeExperiencia.Size = new Size(28, 20);
            lblBadgeExperiencia.TabIndex = 2;
            lblBadgeExperiencia.Text = "0";
            lblBadgeExperiencia.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpFilaExperienciaA
            // 
            tlpFilaExperienciaA.ColumnCount = 2;
            tlpFilaExperienciaA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaExperienciaA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaExperienciaA.Controls.Add(lblCargo, 0, 0);
            tlpFilaExperienciaA.Controls.Add(lblEntidad, 1, 0);
            tlpFilaExperienciaA.Controls.Add(pnlCampoCargo, 0, 1);
            tlpFilaExperienciaA.Controls.Add(pnlCampoEntidad, 1, 1);
            tlpFilaExperienciaA.Dock = DockStyle.Fill;
            tlpFilaExperienciaA.Location = new Point(18, 52);
            tlpFilaExperienciaA.Margin = new Padding(0);
            tlpFilaExperienciaA.Name = "tlpFilaExperienciaA";
            tlpFilaExperienciaA.RowCount = 2;
            tlpFilaExperienciaA.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpFilaExperienciaA.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpFilaExperienciaA.Size = new Size(345, 72);
            tlpFilaExperienciaA.TabIndex = 1;
            // 
            // lblCargo
            // 
            lblCargo.Dock = DockStyle.Fill;
            lblCargo.Font = new Font("Segoe UI", 8.5F);
            lblCargo.ForeColor = Color.FromArgb(110, 110, 110);
            lblCargo.Location = new Point(0, 0);
            lblCargo.Margin = new Padding(0);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(172, 22);
            lblCargo.TabIndex = 0;
            lblCargo.Text = "Cargo u ocupación";
            lblCargo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblEntidad
            // 
            lblEntidad.Dock = DockStyle.Fill;
            lblEntidad.Font = new Font("Segoe UI", 8.5F);
            lblEntidad.ForeColor = Color.FromArgb(110, 110, 110);
            lblEntidad.Location = new Point(180, 0);
            lblEntidad.Margin = new Padding(8, 0, 0, 0);
            lblEntidad.Name = "lblEntidad";
            lblEntidad.Size = new Size(165, 22);
            lblEntidad.TabIndex = 1;
            lblEntidad.Text = "Institución o entidad";
            lblEntidad.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoCargo
            // 
            pnlCampoCargo.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoCargo.Controls.Add(txtCargo);
            pnlCampoCargo.Dock = DockStyle.Fill;
            pnlCampoCargo.Location = new Point(0, 22);
            pnlCampoCargo.Margin = new Padding(0, 0, 8, 12);
            pnlCampoCargo.Name = "pnlCampoCargo";
            pnlCampoCargo.Padding = new Padding(12, 10, 12, 0);
            pnlCampoCargo.Size = new Size(164, 38);
            pnlCampoCargo.TabIndex = 2;
            pnlCampoCargo.Tag = "campo";
            // 
            // txtCargo
            // 
            txtCargo.BackColor = Color.FromArgb(245, 242, 234);
            txtCargo.BorderStyle = BorderStyle.None;
            txtCargo.Dock = DockStyle.Fill;
            txtCargo.Font = new Font("Segoe UI", 10.5F);
            txtCargo.Location = new Point(12, 10);
            txtCargo.Name = "txtCargo";
            txtCargo.PlaceholderText = "Cargo";
            txtCargo.Size = new Size(140, 19);
            txtCargo.TabIndex = 0;
            // 
            // pnlCampoEntidad
            // 
            pnlCampoEntidad.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoEntidad.Controls.Add(txtEntidad);
            pnlCampoEntidad.Dock = DockStyle.Fill;
            pnlCampoEntidad.Location = new Point(180, 22);
            pnlCampoEntidad.Margin = new Padding(8, 0, 0, 12);
            pnlCampoEntidad.Name = "pnlCampoEntidad";
            pnlCampoEntidad.Padding = new Padding(12, 10, 12, 0);
            pnlCampoEntidad.Size = new Size(165, 38);
            pnlCampoEntidad.TabIndex = 3;
            pnlCampoEntidad.Tag = "campo";
            // 
            // txtEntidad
            // 
            txtEntidad.BackColor = Color.FromArgb(245, 242, 234);
            txtEntidad.BorderStyle = BorderStyle.None;
            txtEntidad.Dock = DockStyle.Fill;
            txtEntidad.Font = new Font("Segoe UI", 10.5F);
            txtEntidad.Location = new Point(12, 10);
            txtEntidad.Name = "txtEntidad";
            txtEntidad.PlaceholderText = "Empresa o entidad";
            txtEntidad.Size = new Size(141, 19);
            txtEntidad.TabIndex = 1;
            // 
            // tlpFilaExperienciaB
            // 
            tlpFilaExperienciaB.ColumnCount = 2;
            tlpFilaExperienciaB.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaExperienciaB.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilaExperienciaB.Controls.Add(lblAnioInicioExp, 0, 0);
            tlpFilaExperienciaB.Controls.Add(lblAnioFinExp, 1, 0);
            tlpFilaExperienciaB.Controls.Add(pnlCampoAnioInicioExp, 0, 1);
            tlpFilaExperienciaB.Controls.Add(pnlCampoAnioFinExp, 1, 1);
            tlpFilaExperienciaB.Dock = DockStyle.Fill;
            tlpFilaExperienciaB.Location = new Point(18, 124);
            tlpFilaExperienciaB.Margin = new Padding(0);
            tlpFilaExperienciaB.Name = "tlpFilaExperienciaB";
            tlpFilaExperienciaB.RowCount = 2;
            tlpFilaExperienciaB.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpFilaExperienciaB.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpFilaExperienciaB.Size = new Size(345, 72);
            tlpFilaExperienciaB.TabIndex = 2;
            // 
            // lblAnioInicioExp
            // 
            lblAnioInicioExp.Dock = DockStyle.Fill;
            lblAnioInicioExp.Font = new Font("Segoe UI", 8.5F);
            lblAnioInicioExp.ForeColor = Color.FromArgb(110, 110, 110);
            lblAnioInicioExp.Location = new Point(0, 0);
            lblAnioInicioExp.Margin = new Padding(0);
            lblAnioInicioExp.Name = "lblAnioInicioExp";
            lblAnioInicioExp.Size = new Size(172, 22);
            lblAnioInicioExp.TabIndex = 0;
            lblAnioInicioExp.Text = "Año inicio";
            lblAnioInicioExp.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblAnioFinExp
            // 
            lblAnioFinExp.Dock = DockStyle.Fill;
            lblAnioFinExp.Font = new Font("Segoe UI", 8.5F);
            lblAnioFinExp.ForeColor = Color.FromArgb(110, 110, 110);
            lblAnioFinExp.Location = new Point(180, 0);
            lblAnioFinExp.Margin = new Padding(8, 0, 0, 0);
            lblAnioFinExp.Name = "lblAnioFinExp";
            lblAnioFinExp.Size = new Size(165, 22);
            lblAnioFinExp.TabIndex = 1;
            lblAnioFinExp.Text = "Año fin";
            lblAnioFinExp.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoAnioInicioExp
            // 
            pnlCampoAnioInicioExp.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoAnioInicioExp.Controls.Add(txtAnioInicioExp);
            pnlCampoAnioInicioExp.Dock = DockStyle.Fill;
            pnlCampoAnioInicioExp.Location = new Point(0, 22);
            pnlCampoAnioInicioExp.Margin = new Padding(0, 0, 8, 12);
            pnlCampoAnioInicioExp.Name = "pnlCampoAnioInicioExp";
            pnlCampoAnioInicioExp.Padding = new Padding(12, 10, 12, 0);
            pnlCampoAnioInicioExp.Size = new Size(164, 38);
            pnlCampoAnioInicioExp.TabIndex = 2;
            pnlCampoAnioInicioExp.Tag = "campo";
            // 
            // txtAnioInicioExp
            // 
            txtAnioInicioExp.BackColor = Color.FromArgb(245, 242, 234);
            txtAnioInicioExp.BorderStyle = BorderStyle.None;
            txtAnioInicioExp.Dock = DockStyle.Fill;
            txtAnioInicioExp.Font = new Font("Segoe UI", 10.5F);
            txtAnioInicioExp.Location = new Point(12, 10);
            txtAnioInicioExp.MaxLength = 4;
            txtAnioInicioExp.Name = "txtAnioInicioExp";
            txtAnioInicioExp.PlaceholderText = "2020";
            txtAnioInicioExp.Size = new Size(140, 19);
            txtAnioInicioExp.TabIndex = 2;
            // 
            // pnlCampoAnioFinExp
            // 
            pnlCampoAnioFinExp.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoAnioFinExp.Controls.Add(txtAnioFinExp);
            pnlCampoAnioFinExp.Dock = DockStyle.Fill;
            pnlCampoAnioFinExp.Location = new Point(180, 22);
            pnlCampoAnioFinExp.Margin = new Padding(8, 0, 0, 12);
            pnlCampoAnioFinExp.Name = "pnlCampoAnioFinExp";
            pnlCampoAnioFinExp.Padding = new Padding(12, 10, 12, 0);
            pnlCampoAnioFinExp.Size = new Size(165, 38);
            pnlCampoAnioFinExp.TabIndex = 3;
            pnlCampoAnioFinExp.Tag = "campo";
            // 
            // txtAnioFinExp
            // 
            txtAnioFinExp.BackColor = Color.FromArgb(245, 242, 234);
            txtAnioFinExp.BorderStyle = BorderStyle.None;
            txtAnioFinExp.Dock = DockStyle.Fill;
            txtAnioFinExp.Font = new Font("Segoe UI", 10.5F);
            txtAnioFinExp.Location = new Point(12, 10);
            txtAnioFinExp.MaxLength = 4;
            txtAnioFinExp.Name = "txtAnioFinExp";
            txtAnioFinExp.PlaceholderText = "2024";
            txtAnioFinExp.Size = new Size(141, 19);
            txtAnioFinExp.TabIndex = 3;
            // 
            // btnAgregarExperiencia
            // 
            btnAgregarExperiencia.BackColor = Color.FromArgb(247, 201, 72);
            btnAgregarExperiencia.Cursor = Cursors.Hand;
            btnAgregarExperiencia.Dock = DockStyle.Fill;
            btnAgregarExperiencia.FlatAppearance.BorderSize = 0;
            btnAgregarExperiencia.FlatStyle = FlatStyle.Flat;
            btnAgregarExperiencia.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAgregarExperiencia.ForeColor = Color.FromArgb(34, 34, 34);
            btnAgregarExperiencia.Location = new Point(18, 196);
            btnAgregarExperiencia.Margin = new Padding(0, 0, 0, 6);
            btnAgregarExperiencia.Name = "btnAgregarExperiencia";
            btnAgregarExperiencia.Size = new Size(345, 38);
            btnAgregarExperiencia.TabIndex = 3;
            btnAgregarExperiencia.Text = "+  Agregar experiencia";
            btnAgregarExperiencia.UseVisualStyleBackColor = false;
            btnAgregarExperiencia.Click += btnAgregarExperiencia_Click;
            // 
            // pnlListaExperiencia
            // 
            pnlListaExperiencia.AutoScroll = true;
            pnlListaExperiencia.Controls.Add(tlpItemsExperiencia);
            pnlListaExperiencia.Dock = DockStyle.Fill;
            pnlListaExperiencia.Location = new Point(18, 246);
            pnlListaExperiencia.Margin = new Padding(0, 6, 0, 0);
            pnlListaExperiencia.Name = "pnlListaExperiencia";
            pnlListaExperiencia.Size = new Size(345, 234);
            pnlListaExperiencia.TabIndex = 4;
            // 
            // tlpItemsExperiencia
            // 
            tlpItemsExperiencia.AutoSize = true;
            tlpItemsExperiencia.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpItemsExperiencia.ColumnCount = 1;
            tlpItemsExperiencia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpItemsExperiencia.Dock = DockStyle.Top;
            tlpItemsExperiencia.Location = new Point(0, 0);
            tlpItemsExperiencia.Name = "tlpItemsExperiencia";
            tlpItemsExperiencia.Size = new Size(345, 0);
            tlpItemsExperiencia.TabIndex = 0;
            // 
            // tlpDerecha
            // 
            tlpDerecha.ColumnCount = 1;
            tlpDerecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDerecha.Controls.Add(pnlTarjetaHabilidades, 0, 0);
            tlpDerecha.Controls.Add(pnlTarjetaCompetencias, 0, 1);
            tlpDerecha.Controls.Add(pnlTarjetaReferencias, 0, 2);
            tlpDerecha.Dock = DockStyle.Fill;
            tlpDerecha.Location = new Point(798, 12);
            tlpDerecha.Margin = new Padding(8, 0, 0, 0);
            tlpDerecha.Name = "tlpDerecha";
            tlpDerecha.RowCount = 3;
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Percent, 22.85F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Percent, 39.07F));
            tlpDerecha.RowStyles.Add(new RowStyle(SizeType.Percent, 38.08F));
            tlpDerecha.Size = new Size(441, 996);
            tlpDerecha.TabIndex = 2;
            // 
            // pnlTarjetaHabilidades
            // 
            pnlTarjetaHabilidades.BackColor = Color.FromArgb(233, 228, 216);
            pnlTarjetaHabilidades.Controls.Add(tlpHabilidades);
            pnlTarjetaHabilidades.Dock = DockStyle.Fill;
            pnlTarjetaHabilidades.Location = new Point(0, 0);
            pnlTarjetaHabilidades.Margin = new Padding(0, 0, 0, 8);
            pnlTarjetaHabilidades.Name = "pnlTarjetaHabilidades";
            pnlTarjetaHabilidades.Padding = new Padding(1);
            pnlTarjetaHabilidades.Size = new Size(441, 219);
            pnlTarjetaHabilidades.TabIndex = 0;
            // 
            // tlpHabilidades
            // 
            tlpHabilidades.BackColor = Color.FromArgb(255, 254, 250);
            tlpHabilidades.ColumnCount = 1;
            tlpHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHabilidades.Controls.Add(tlpEncHabilidades, 0, 0);
            tlpHabilidades.Controls.Add(tlpEntradaHabilidad, 0, 1);
            tlpHabilidades.Controls.Add(flpHabilidades, 0, 2);
            tlpHabilidades.Dock = DockStyle.Fill;
            tlpHabilidades.Location = new Point(1, 1);
            tlpHabilidades.Name = "tlpHabilidades";
            tlpHabilidades.Padding = new Padding(18, 12, 18, 8);
            tlpHabilidades.RowCount = 3;
            tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpHabilidades.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHabilidades.Size = new Size(439, 217);
            tlpHabilidades.TabIndex = 0;
            // 
            // tlpEncHabilidades
            // 
            tlpEncHabilidades.ColumnCount = 4;
            tlpEncHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpEncHabilidades.ColumnStyles.Add(new ColumnStyle());
            tlpEncHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpEncHabilidades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEncHabilidades.Controls.Add(lblIconoHabilidades, 0, 0);
            tlpEncHabilidades.Controls.Add(lblTituloHabilidades, 1, 0);
            tlpEncHabilidades.Controls.Add(lblBadgeHabilidades, 2, 0);
            tlpEncHabilidades.Dock = DockStyle.Fill;
            tlpEncHabilidades.Location = new Point(18, 12);
            tlpEncHabilidades.Margin = new Padding(0, 0, 0, 8);
            tlpEncHabilidades.Name = "tlpEncHabilidades";
            tlpEncHabilidades.RowCount = 1;
            tlpEncHabilidades.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEncHabilidades.Size = new Size(403, 32);
            tlpEncHabilidades.TabIndex = 0;
            // 
            // lblIconoHabilidades
            // 
            lblIconoHabilidades.Anchor = AnchorStyles.None;
            lblIconoHabilidades.BackColor = Color.FromArgb(253, 243, 205);
            lblIconoHabilidades.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconoHabilidades.ForeColor = Color.FromArgb(176, 120, 0);
            lblIconoHabilidades.Location = new Point(5, 0);
            lblIconoHabilidades.Name = "lblIconoHabilidades";
            lblIconoHabilidades.Size = new Size(34, 32);
            lblIconoHabilidades.TabIndex = 0;
            lblIconoHabilidades.Text = "";
            lblIconoHabilidades.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloHabilidades
            // 
            lblTituloHabilidades.Anchor = AnchorStyles.Left;
            lblTituloHabilidades.AutoSize = true;
            lblTituloHabilidades.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTituloHabilidades.ForeColor = Color.FromArgb(34, 34, 34);
            lblTituloHabilidades.Location = new Point(44, 6);
            lblTituloHabilidades.Margin = new Padding(0);
            lblTituloHabilidades.Name = "lblTituloHabilidades";
            lblTituloHabilidades.Size = new Size(89, 20);
            lblTituloHabilidades.TabIndex = 1;
            lblTituloHabilidades.Text = "Habilidades";
            // 
            // lblBadgeHabilidades
            // 
            lblBadgeHabilidades.Anchor = AnchorStyles.None;
            lblBadgeHabilidades.BackColor = Color.FromArgb(253, 243, 205);
            lblBadgeHabilidades.Font = new Font("Segoe UI", 8.5F);
            lblBadgeHabilidades.Location = new Point(139, 6);
            lblBadgeHabilidades.Name = "lblBadgeHabilidades";
            lblBadgeHabilidades.Size = new Size(28, 20);
            lblBadgeHabilidades.TabIndex = 2;
            lblBadgeHabilidades.Text = "0";
            lblBadgeHabilidades.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpEntradaHabilidad
            // 
            tlpEntradaHabilidad.ColumnCount = 2;
            tlpEntradaHabilidad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEntradaHabilidad.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            tlpEntradaHabilidad.Controls.Add(pnlCampoHabilidad, 0, 0);
            tlpEntradaHabilidad.Controls.Add(btnAgregarHabilidad, 1, 0);
            tlpEntradaHabilidad.Dock = DockStyle.Fill;
            tlpEntradaHabilidad.Location = new Point(18, 52);
            tlpEntradaHabilidad.Margin = new Padding(0);
            tlpEntradaHabilidad.Name = "tlpEntradaHabilidad";
            tlpEntradaHabilidad.RowCount = 1;
            tlpEntradaHabilidad.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEntradaHabilidad.Size = new Size(403, 44);
            tlpEntradaHabilidad.TabIndex = 1;
            // 
            // pnlCampoHabilidad
            // 
            pnlCampoHabilidad.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoHabilidad.Controls.Add(txtHabilidad);
            pnlCampoHabilidad.Dock = DockStyle.Fill;
            pnlCampoHabilidad.Location = new Point(0, 0);
            pnlCampoHabilidad.Margin = new Padding(0, 0, 16, 6);
            pnlCampoHabilidad.Name = "pnlCampoHabilidad";
            pnlCampoHabilidad.Padding = new Padding(12, 10, 12, 0);
            pnlCampoHabilidad.Size = new Size(349, 38);
            pnlCampoHabilidad.TabIndex = 0;
            pnlCampoHabilidad.Tag = "campo";
            // 
            // txtHabilidad
            // 
            txtHabilidad.BackColor = Color.FromArgb(245, 242, 234);
            txtHabilidad.BorderStyle = BorderStyle.None;
            txtHabilidad.Dock = DockStyle.Fill;
            txtHabilidad.Font = new Font("Segoe UI", 10.5F);
            txtHabilidad.Location = new Point(12, 10);
            txtHabilidad.Name = "txtHabilidad";
            txtHabilidad.PlaceholderText = "Escribe una habilidad";
            txtHabilidad.Size = new Size(325, 19);
            txtHabilidad.TabIndex = 0;
            // 
            // btnAgregarHabilidad
            // 
            btnAgregarHabilidad.BackColor = Color.FromArgb(247, 201, 72);
            btnAgregarHabilidad.Cursor = Cursors.Hand;
            btnAgregarHabilidad.Dock = DockStyle.Fill;
            btnAgregarHabilidad.FlatAppearance.BorderSize = 0;
            btnAgregarHabilidad.FlatStyle = FlatStyle.Flat;
            btnAgregarHabilidad.Font = new Font("Segoe MDL2 Assets", 11F);
            btnAgregarHabilidad.ForeColor = Color.FromArgb(34, 34, 34);
            btnAgregarHabilidad.Location = new Point(365, 0);
            btnAgregarHabilidad.Margin = new Padding(0, 0, 0, 6);
            btnAgregarHabilidad.Name = "btnAgregarHabilidad";
            btnAgregarHabilidad.Size = new Size(38, 38);
            btnAgregarHabilidad.TabIndex = 1;
            btnAgregarHabilidad.Text = "";
            btnAgregarHabilidad.UseVisualStyleBackColor = false;
            btnAgregarHabilidad.Click += btnAgregarHabilidad_Click;
            // 
            // flpHabilidades
            // 
            flpHabilidades.AutoScroll = true;
            flpHabilidades.Dock = DockStyle.Fill;
            flpHabilidades.Location = new Point(18, 100);
            flpHabilidades.Margin = new Padding(0, 4, 0, 0);
            flpHabilidades.Name = "flpHabilidades";
            flpHabilidades.Size = new Size(403, 109);
            flpHabilidades.TabIndex = 2;
            // 
            // pnlTarjetaCompetencias
            // 
            pnlTarjetaCompetencias.BackColor = Color.FromArgb(233, 228, 216);
            pnlTarjetaCompetencias.Controls.Add(tlpCompetencias);
            pnlTarjetaCompetencias.Dock = DockStyle.Fill;
            pnlTarjetaCompetencias.Location = new Point(0, 235);
            pnlTarjetaCompetencias.Margin = new Padding(0, 8, 0, 8);
            pnlTarjetaCompetencias.Name = "pnlTarjetaCompetencias";
            pnlTarjetaCompetencias.Padding = new Padding(1);
            pnlTarjetaCompetencias.Size = new Size(441, 373);
            pnlTarjetaCompetencias.TabIndex = 1;
            // 
            // tlpCompetencias
            // 
            tlpCompetencias.BackColor = Color.FromArgb(255, 254, 250);
            tlpCompetencias.ColumnCount = 1;
            tlpCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCompetencias.Controls.Add(tlpEncCompetencias, 0, 0);
            tlpCompetencias.Controls.Add(tlpCamposCompetencia, 0, 1);
            tlpCompetencias.Controls.Add(pnlListaCompetencias, 0, 2);
            tlpCompetencias.Dock = DockStyle.Fill;
            tlpCompetencias.Location = new Point(1, 1);
            tlpCompetencias.Name = "tlpCompetencias";
            tlpCompetencias.Padding = new Padding(18, 12, 18, 8);
            tlpCompetencias.RowCount = 3;
            tlpCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpCompetencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
            tlpCompetencias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCompetencias.Size = new Size(439, 371);
            tlpCompetencias.TabIndex = 0;
            // 
            // tlpEncCompetencias
            // 
            tlpEncCompetencias.ColumnCount = 4;
            tlpEncCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpEncCompetencias.ColumnStyles.Add(new ColumnStyle());
            tlpEncCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpEncCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEncCompetencias.Controls.Add(lblIconoCompetencias, 0, 0);
            tlpEncCompetencias.Controls.Add(lblTituloCompetencias, 1, 0);
            tlpEncCompetencias.Controls.Add(lblBadgeCompetencias, 2, 0);
            tlpEncCompetencias.Dock = DockStyle.Fill;
            tlpEncCompetencias.Location = new Point(18, 12);
            tlpEncCompetencias.Margin = new Padding(0);
            tlpEncCompetencias.Name = "tlpEncCompetencias";
            tlpEncCompetencias.RowCount = 1;
            tlpEncCompetencias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEncCompetencias.Size = new Size(403, 40);
            tlpEncCompetencias.TabIndex = 0;
            // 
            // lblIconoCompetencias
            // 
            lblIconoCompetencias.Anchor = AnchorStyles.None;
            lblIconoCompetencias.BackColor = Color.FromArgb(253, 243, 205);
            lblIconoCompetencias.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconoCompetencias.ForeColor = Color.FromArgb(176, 120, 0);
            lblIconoCompetencias.Location = new Point(5, 3);
            lblIconoCompetencias.Name = "lblIconoCompetencias";
            lblIconoCompetencias.Size = new Size(34, 34);
            lblIconoCompetencias.TabIndex = 0;
            lblIconoCompetencias.Text = "";
            lblIconoCompetencias.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloCompetencias
            // 
            lblTituloCompetencias.Anchor = AnchorStyles.Left;
            lblTituloCompetencias.AutoSize = true;
            lblTituloCompetencias.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTituloCompetencias.ForeColor = Color.FromArgb(34, 34, 34);
            lblTituloCompetencias.Location = new Point(44, 10);
            lblTituloCompetencias.Margin = new Padding(0);
            lblTituloCompetencias.Name = "lblTituloCompetencias";
            lblTituloCompetencias.Size = new Size(104, 20);
            lblTituloCompetencias.TabIndex = 1;
            lblTituloCompetencias.Text = "Competencias";
            // 
            // lblBadgeCompetencias
            // 
            lblBadgeCompetencias.Anchor = AnchorStyles.None;
            lblBadgeCompetencias.BackColor = Color.FromArgb(253, 243, 205);
            lblBadgeCompetencias.Font = new Font("Segoe UI", 8.5F);
            lblBadgeCompetencias.Location = new Point(154, 10);
            lblBadgeCompetencias.Name = "lblBadgeCompetencias";
            lblBadgeCompetencias.Size = new Size(28, 20);
            lblBadgeCompetencias.TabIndex = 2;
            lblBadgeCompetencias.Text = "0";
            lblBadgeCompetencias.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpCamposCompetencia
            // 
            tlpCamposCompetencia.ColumnCount = 2;
            tlpCamposCompetencia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCamposCompetencia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            tlpCamposCompetencia.Controls.Add(lblCompetencia, 0, 0);
            tlpCamposCompetencia.Controls.Add(pnlCampoCompetencia, 0, 1);
            tlpCamposCompetencia.Controls.Add(lblDominio, 0, 2);
            tlpCamposCompetencia.Controls.Add(tlpDominio, 0, 3);
            tlpCamposCompetencia.Controls.Add(btnAgregarCompetencia, 1, 3);
            tlpCamposCompetencia.Dock = DockStyle.Fill;
            tlpCamposCompetencia.Location = new Point(18, 52);
            tlpCamposCompetencia.Margin = new Padding(0);
            tlpCamposCompetencia.Name = "tlpCamposCompetencia";
            tlpCamposCompetencia.RowCount = 4;
            tlpCamposCompetencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCamposCompetencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCamposCompetencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCamposCompetencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCamposCompetencia.Size = new Size(403, 140);
            tlpCamposCompetencia.TabIndex = 1;
            // 
            // lblCompetencia
            // 
            lblCompetencia.Dock = DockStyle.Fill;
            lblCompetencia.Font = new Font("Segoe UI", 8.5F);
            lblCompetencia.ForeColor = Color.FromArgb(110, 110, 110);
            lblCompetencia.Location = new Point(0, 0);
            lblCompetencia.Margin = new Padding(0);
            lblCompetencia.Name = "lblCompetencia";
            lblCompetencia.Size = new Size(365, 22);
            lblCompetencia.TabIndex = 0;
            lblCompetencia.Text = "Competencia";
            lblCompetencia.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoCompetencia
            // 
            pnlCampoCompetencia.BackColor = Color.FromArgb(245, 242, 234);
            tlpCamposCompetencia.SetColumnSpan(pnlCampoCompetencia, 2);
            pnlCampoCompetencia.Controls.Add(txtCompetencia);
            pnlCampoCompetencia.Dock = DockStyle.Fill;
            pnlCampoCompetencia.Location = new Point(0, 22);
            pnlCampoCompetencia.Margin = new Padding(0, 0, 0, 10);
            pnlCampoCompetencia.Name = "pnlCampoCompetencia";
            pnlCampoCompetencia.Padding = new Padding(12, 10, 12, 0);
            pnlCampoCompetencia.Size = new Size(403, 38);
            pnlCampoCompetencia.TabIndex = 2;
            pnlCampoCompetencia.Tag = "campo";
            // 
            // txtCompetencia
            // 
            txtCompetencia.BackColor = Color.FromArgb(245, 242, 234);
            txtCompetencia.BorderStyle = BorderStyle.None;
            txtCompetencia.Dock = DockStyle.Fill;
            txtCompetencia.Font = new Font("Segoe UI", 10.5F);
            txtCompetencia.Location = new Point(12, 10);
            txtCompetencia.Name = "txtCompetencia";
            txtCompetencia.PlaceholderText = "Ej. Liderazgo";
            txtCompetencia.Size = new Size(379, 19);
            txtCompetencia.TabIndex = 0;
            // 
            // lblDominio
            // 
            lblDominio.Dock = DockStyle.Fill;
            lblDominio.Font = new Font("Segoe UI", 8.5F);
            lblDominio.ForeColor = Color.FromArgb(110, 110, 110);
            lblDominio.Location = new Point(0, 70);
            lblDominio.Margin = new Padding(0);
            lblDominio.Name = "lblDominio";
            lblDominio.Size = new Size(365, 22);
            lblDominio.TabIndex = 1;
            lblDominio.Text = "Dominio";
            lblDominio.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tlpDominio
            // 
            tlpDominio.BackColor = Color.FromArgb(240, 236, 224);
            tlpDominio.ColumnCount = 3;
            tlpDominio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpDominio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpDominio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpDominio.Controls.Add(btnBasico, 0, 0);
            tlpDominio.Controls.Add(btnIntermedio, 1, 0);
            tlpDominio.Controls.Add(btnAvanzado, 2, 0);
            tlpDominio.Dock = DockStyle.Fill;
            tlpDominio.Location = new Point(0, 92);
            tlpDominio.Margin = new Padding(0, 0, 16, 10);
            tlpDominio.Name = "tlpDominio";
            tlpDominio.Padding = new Padding(3);
            tlpDominio.RowCount = 1;
            tlpDominio.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDominio.Size = new Size(349, 38);
            tlpDominio.TabIndex = 3;
            // 
            // btnBasico
            // 
            btnBasico.BackColor = Color.FromArgb(240, 236, 224);
            btnBasico.Cursor = Cursors.Hand;
            btnBasico.Dock = DockStyle.Fill;
            btnBasico.FlatAppearance.BorderSize = 0;
            btnBasico.FlatStyle = FlatStyle.Flat;
            btnBasico.Font = new Font("Segoe UI", 8.5F);
            btnBasico.ForeColor = Color.FromArgb(110, 110, 110);
            btnBasico.Location = new Point(3, 3);
            btnBasico.Margin = new Padding(0);
            btnBasico.Name = "btnBasico";
            btnBasico.Size = new Size(114, 32);
            btnBasico.TabIndex = 0;
            btnBasico.TabStop = false;
            btnBasico.Text = "Básico";
            btnBasico.UseVisualStyleBackColor = false;
            // 
            // btnIntermedio
            // 
            btnIntermedio.BackColor = Color.FromArgb(28, 28, 28);
            btnIntermedio.Cursor = Cursors.Hand;
            btnIntermedio.Dock = DockStyle.Fill;
            btnIntermedio.FlatAppearance.BorderSize = 0;
            btnIntermedio.FlatStyle = FlatStyle.Flat;
            btnIntermedio.Font = new Font("Segoe UI", 8.5F);
            btnIntermedio.ForeColor = Color.White;
            btnIntermedio.Location = new Point(117, 3);
            btnIntermedio.Margin = new Padding(0);
            btnIntermedio.Name = "btnIntermedio";
            btnIntermedio.Size = new Size(114, 32);
            btnIntermedio.TabIndex = 1;
            btnIntermedio.TabStop = false;
            btnIntermedio.Text = "Intermedio";
            btnIntermedio.UseVisualStyleBackColor = false;
            // 
            // btnAvanzado
            // 
            btnAvanzado.BackColor = Color.FromArgb(240, 236, 224);
            btnAvanzado.Cursor = Cursors.Hand;
            btnAvanzado.Dock = DockStyle.Fill;
            btnAvanzado.FlatAppearance.BorderSize = 0;
            btnAvanzado.FlatStyle = FlatStyle.Flat;
            btnAvanzado.Font = new Font("Segoe UI", 8.5F);
            btnAvanzado.ForeColor = Color.FromArgb(110, 110, 110);
            btnAvanzado.Location = new Point(231, 3);
            btnAvanzado.Margin = new Padding(0);
            btnAvanzado.Name = "btnAvanzado";
            btnAvanzado.Size = new Size(115, 32);
            btnAvanzado.TabIndex = 2;
            btnAvanzado.TabStop = false;
            btnAvanzado.Text = "Avanzado";
            btnAvanzado.UseVisualStyleBackColor = false;
            // 
            // btnAgregarCompetencia
            // 
            btnAgregarCompetencia.BackColor = Color.FromArgb(247, 201, 72);
            btnAgregarCompetencia.Cursor = Cursors.Hand;
            btnAgregarCompetencia.Dock = DockStyle.Fill;
            btnAgregarCompetencia.FlatAppearance.BorderSize = 0;
            btnAgregarCompetencia.FlatStyle = FlatStyle.Flat;
            btnAgregarCompetencia.Font = new Font("Segoe MDL2 Assets", 11F);
            btnAgregarCompetencia.ForeColor = Color.FromArgb(34, 34, 34);
            btnAgregarCompetencia.Location = new Point(365, 92);
            btnAgregarCompetencia.Margin = new Padding(0, 0, 0, 10);
            btnAgregarCompetencia.Name = "btnAgregarCompetencia";
            btnAgregarCompetencia.Size = new Size(38, 38);
            btnAgregarCompetencia.TabIndex = 4;
            btnAgregarCompetencia.Text = "";
            btnAgregarCompetencia.UseVisualStyleBackColor = false;
            btnAgregarCompetencia.Click += btnAgregarCompetencia_Click;
            // 
            // pnlListaCompetencias
            // 
            pnlListaCompetencias.AutoScroll = true;
            pnlListaCompetencias.Controls.Add(tlpItemsCompetencias);
            pnlListaCompetencias.Dock = DockStyle.Fill;
            pnlListaCompetencias.Location = new Point(18, 198);
            pnlListaCompetencias.Margin = new Padding(0, 6, 0, 0);
            pnlListaCompetencias.Name = "pnlListaCompetencias";
            pnlListaCompetencias.Size = new Size(403, 165);
            pnlListaCompetencias.TabIndex = 2;
            // 
            // tlpItemsCompetencias
            // 
            tlpItemsCompetencias.AutoSize = true;
            tlpItemsCompetencias.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpItemsCompetencias.ColumnCount = 1;
            tlpItemsCompetencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpItemsCompetencias.Dock = DockStyle.Top;
            tlpItemsCompetencias.Location = new Point(0, 0);
            tlpItemsCompetencias.Name = "tlpItemsCompetencias";
            tlpItemsCompetencias.Size = new Size(403, 0);
            tlpItemsCompetencias.TabIndex = 0;
            // 
            // pnlTarjetaReferencias
            // 
            pnlTarjetaReferencias.BackColor = Color.FromArgb(233, 228, 216);
            pnlTarjetaReferencias.Controls.Add(tlpReferencias);
            pnlTarjetaReferencias.Dock = DockStyle.Fill;
            pnlTarjetaReferencias.Location = new Point(0, 624);
            pnlTarjetaReferencias.Margin = new Padding(0, 8, 0, 0);
            pnlTarjetaReferencias.Name = "pnlTarjetaReferencias";
            pnlTarjetaReferencias.Padding = new Padding(1);
            pnlTarjetaReferencias.Size = new Size(441, 372);
            pnlTarjetaReferencias.TabIndex = 2;
            // 
            // tlpReferencias
            // 
            tlpReferencias.BackColor = Color.FromArgb(255, 254, 250);
            tlpReferencias.ColumnCount = 1;
            tlpReferencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReferencias.Controls.Add(tlpEncReferencias, 0, 0);
            tlpReferencias.Controls.Add(tlpCamposReferencia, 0, 1);
            tlpReferencias.Controls.Add(pnlListaReferencias, 0, 2);
            tlpReferencias.Dock = DockStyle.Fill;
            tlpReferencias.Location = new Point(1, 1);
            tlpReferencias.Name = "tlpReferencias";
            tlpReferencias.Padding = new Padding(18, 12, 18, 8);
            tlpReferencias.RowCount = 3;
            tlpReferencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpReferencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
            tlpReferencias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReferencias.Size = new Size(439, 370);
            tlpReferencias.TabIndex = 0;
            // 
            // tlpEncReferencias
            // 
            tlpEncReferencias.ColumnCount = 4;
            tlpEncReferencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpEncReferencias.ColumnStyles.Add(new ColumnStyle());
            tlpEncReferencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpEncReferencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEncReferencias.Controls.Add(lblIconoReferencias, 0, 0);
            tlpEncReferencias.Controls.Add(lblTituloReferencias, 1, 0);
            tlpEncReferencias.Controls.Add(lblBadgeReferencias, 2, 0);
            tlpEncReferencias.Dock = DockStyle.Fill;
            tlpEncReferencias.Location = new Point(18, 12);
            tlpEncReferencias.Margin = new Padding(0);
            tlpEncReferencias.Name = "tlpEncReferencias";
            tlpEncReferencias.RowCount = 1;
            tlpEncReferencias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEncReferencias.Size = new Size(403, 40);
            tlpEncReferencias.TabIndex = 0;
            // 
            // lblIconoReferencias
            // 
            lblIconoReferencias.Anchor = AnchorStyles.None;
            lblIconoReferencias.BackColor = Color.FromArgb(253, 243, 205);
            lblIconoReferencias.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconoReferencias.ForeColor = Color.FromArgb(176, 120, 0);
            lblIconoReferencias.Location = new Point(5, 3);
            lblIconoReferencias.Name = "lblIconoReferencias";
            lblIconoReferencias.Size = new Size(34, 34);
            lblIconoReferencias.TabIndex = 0;
            lblIconoReferencias.Text = "";
            lblIconoReferencias.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloReferencias
            // 
            lblTituloReferencias.Anchor = AnchorStyles.Left;
            lblTituloReferencias.AutoSize = true;
            lblTituloReferencias.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTituloReferencias.ForeColor = Color.FromArgb(34, 34, 34);
            lblTituloReferencias.Location = new Point(44, 10);
            lblTituloReferencias.Margin = new Padding(0);
            lblTituloReferencias.Name = "lblTituloReferencias";
            lblTituloReferencias.Size = new Size(87, 20);
            lblTituloReferencias.TabIndex = 1;
            lblTituloReferencias.Text = "Referencias";
            // 
            // lblBadgeReferencias
            // 
            lblBadgeReferencias.Anchor = AnchorStyles.None;
            lblBadgeReferencias.BackColor = Color.FromArgb(253, 243, 205);
            lblBadgeReferencias.Font = new Font("Segoe UI", 8.5F);
            lblBadgeReferencias.Location = new Point(137, 10);
            lblBadgeReferencias.Name = "lblBadgeReferencias";
            lblBadgeReferencias.Size = new Size(28, 20);
            lblBadgeReferencias.TabIndex = 2;
            lblBadgeReferencias.Text = "0";
            lblBadgeReferencias.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpCamposReferencia
            // 
            tlpCamposReferencia.ColumnCount = 3;
            tlpCamposReferencia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpCamposReferencia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpCamposReferencia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            tlpCamposReferencia.Controls.Add(lblNombreRef, 0, 0);
            tlpCamposReferencia.Controls.Add(lblTelefonoRef, 1, 0);
            tlpCamposReferencia.Controls.Add(pnlCampoNombreRef, 0, 1);
            tlpCamposReferencia.Controls.Add(pnlCampoTelefonoRef, 1, 1);
            tlpCamposReferencia.Controls.Add(lblTipo, 0, 2);
            tlpCamposReferencia.Controls.Add(tlpTipo, 0, 3);
            tlpCamposReferencia.Controls.Add(btnAgregarReferencia, 2, 3);
            tlpCamposReferencia.Dock = DockStyle.Fill;
            tlpCamposReferencia.Location = new Point(18, 52);
            tlpCamposReferencia.Margin = new Padding(0);
            tlpCamposReferencia.Name = "tlpCamposReferencia";
            tlpCamposReferencia.RowCount = 4;
            tlpCamposReferencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCamposReferencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCamposReferencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCamposReferencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCamposReferencia.Size = new Size(403, 140);
            tlpCamposReferencia.TabIndex = 1;
            // 
            // lblNombreRef
            // 
            lblNombreRef.Dock = DockStyle.Fill;
            lblNombreRef.Font = new Font("Segoe UI", 8.5F);
            lblNombreRef.ForeColor = Color.FromArgb(110, 110, 110);
            lblNombreRef.Location = new Point(0, 0);
            lblNombreRef.Margin = new Padding(0);
            lblNombreRef.Name = "lblNombreRef";
            lblNombreRef.Size = new Size(219, 22);
            lblNombreRef.TabIndex = 1;
            lblNombreRef.Text = "Nombre";
            lblNombreRef.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblTelefonoRef
            // 
            tlpCamposReferencia.SetColumnSpan(lblTelefonoRef, 2);
            lblTelefonoRef.Dock = DockStyle.Fill;
            lblTelefonoRef.Font = new Font("Segoe UI", 8.5F);
            lblTelefonoRef.ForeColor = Color.FromArgb(110, 110, 110);
            lblTelefonoRef.Location = new Point(219, 0);
            lblTelefonoRef.Margin = new Padding(0);
            lblTelefonoRef.Name = "lblTelefonoRef";
            lblTelefonoRef.Size = new Size(184, 22);
            lblTelefonoRef.TabIndex = 2;
            lblTelefonoRef.Text = "Teléfono";
            lblTelefonoRef.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlCampoNombreRef
            // 
            pnlCampoNombreRef.BackColor = Color.FromArgb(245, 242, 234);
            pnlCampoNombreRef.Controls.Add(txtNombreRef);
            pnlCampoNombreRef.Dock = DockStyle.Fill;
            pnlCampoNombreRef.Location = new Point(0, 22);
            pnlCampoNombreRef.Margin = new Padding(0, 0, 16, 10);
            pnlCampoNombreRef.Name = "pnlCampoNombreRef";
            pnlCampoNombreRef.Padding = new Padding(12, 10, 12, 0);
            pnlCampoNombreRef.Size = new Size(203, 38);
            pnlCampoNombreRef.TabIndex = 3;
            pnlCampoNombreRef.Tag = "campo";
            // 
            // txtNombreRef
            // 
            txtNombreRef.BackColor = Color.FromArgb(245, 242, 234);
            txtNombreRef.BorderStyle = BorderStyle.None;
            txtNombreRef.Dock = DockStyle.Fill;
            txtNombreRef.Font = new Font("Segoe UI", 10.5F);
            txtNombreRef.Location = new Point(12, 10);
            txtNombreRef.Name = "txtNombreRef";
            txtNombreRef.PlaceholderText = "Nombre";
            txtNombreRef.Size = new Size(179, 19);
            txtNombreRef.TabIndex = 0;
            // 
            // pnlCampoTelefonoRef
            // 
            pnlCampoTelefonoRef.BackColor = Color.FromArgb(245, 242, 234);
            tlpCamposReferencia.SetColumnSpan(pnlCampoTelefonoRef, 2);
            pnlCampoTelefonoRef.Controls.Add(txtTelefonoRef);
            pnlCampoTelefonoRef.Dock = DockStyle.Fill;
            pnlCampoTelefonoRef.Location = new Point(219, 22);
            pnlCampoTelefonoRef.Margin = new Padding(0, 0, 0, 10);
            pnlCampoTelefonoRef.Name = "pnlCampoTelefonoRef";
            pnlCampoTelefonoRef.Padding = new Padding(12, 10, 12, 0);
            pnlCampoTelefonoRef.Size = new Size(184, 38);
            pnlCampoTelefonoRef.TabIndex = 4;
            pnlCampoTelefonoRef.Tag = "campo";
            // 
            // txtTelefonoRef
            // 
            txtTelefonoRef.BackColor = Color.FromArgb(245, 242, 234);
            txtTelefonoRef.BorderStyle = BorderStyle.None;
            txtTelefonoRef.Dock = DockStyle.Fill;
            txtTelefonoRef.Font = new Font("Segoe UI", 10.5F);
            txtTelefonoRef.Location = new Point(12, 10);
            txtTelefonoRef.MaxLength = 9;
            txtTelefonoRef.Name = "txtTelefonoRef";
            txtTelefonoRef.PlaceholderText = "7000-0000";
            txtTelefonoRef.Size = new Size(160, 19);
            txtTelefonoRef.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.Dock = DockStyle.Fill;
            lblTipo.Font = new Font("Segoe UI", 8.5F);
            lblTipo.ForeColor = Color.FromArgb(110, 110, 110);
            lblTipo.Location = new Point(0, 70);
            lblTipo.Margin = new Padding(0);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(219, 22);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo";
            lblTipo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tlpTipo
            // 
            tlpTipo.BackColor = Color.FromArgb(240, 236, 224);
            tlpTipo.ColumnCount = 2;
            tlpCamposReferencia.SetColumnSpan(tlpTipo, 2);
            tlpTipo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTipo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTipo.Controls.Add(btnPersonal, 0, 0);
            tlpTipo.Controls.Add(btnLaboral, 1, 0);
            tlpTipo.Dock = DockStyle.Fill;
            tlpTipo.Location = new Point(0, 92);
            tlpTipo.Margin = new Padding(0, 0, 16, 10);
            tlpTipo.Name = "tlpTipo";
            tlpTipo.Padding = new Padding(3);
            tlpTipo.RowCount = 1;
            tlpTipo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTipo.Size = new Size(349, 38);
            tlpTipo.TabIndex = 5;
            // 
            // btnPersonal
            // 
            btnPersonal.BackColor = Color.FromArgb(28, 28, 28);
            btnPersonal.Cursor = Cursors.Hand;
            btnPersonal.Dock = DockStyle.Fill;
            btnPersonal.FlatAppearance.BorderSize = 0;
            btnPersonal.FlatStyle = FlatStyle.Flat;
            btnPersonal.Font = new Font("Segoe UI", 8.5F);
            btnPersonal.ForeColor = Color.White;
            btnPersonal.Location = new Point(3, 3);
            btnPersonal.Margin = new Padding(0);
            btnPersonal.Name = "btnPersonal";
            btnPersonal.Size = new Size(171, 32);
            btnPersonal.TabIndex = 0;
            btnPersonal.TabStop = false;
            btnPersonal.Text = "Personal";
            btnPersonal.UseVisualStyleBackColor = false;
            // 
            // btnLaboral
            // 
            btnLaboral.BackColor = Color.FromArgb(240, 236, 224);
            btnLaboral.Cursor = Cursors.Hand;
            btnLaboral.Dock = DockStyle.Fill;
            btnLaboral.FlatAppearance.BorderSize = 0;
            btnLaboral.FlatStyle = FlatStyle.Flat;
            btnLaboral.Font = new Font("Segoe UI", 8.5F);
            btnLaboral.ForeColor = Color.FromArgb(110, 110, 110);
            btnLaboral.Location = new Point(174, 3);
            btnLaboral.Margin = new Padding(0);
            btnLaboral.Name = "btnLaboral";
            btnLaboral.Size = new Size(172, 32);
            btnLaboral.TabIndex = 1;
            btnLaboral.TabStop = false;
            btnLaboral.Text = "Laboral";
            btnLaboral.UseVisualStyleBackColor = false;
            // 
            // btnAgregarReferencia
            // 
            btnAgregarReferencia.BackColor = Color.FromArgb(247, 201, 72);
            btnAgregarReferencia.Cursor = Cursors.Hand;
            btnAgregarReferencia.Dock = DockStyle.Fill;
            btnAgregarReferencia.FlatAppearance.BorderSize = 0;
            btnAgregarReferencia.FlatStyle = FlatStyle.Flat;
            btnAgregarReferencia.Font = new Font("Segoe MDL2 Assets", 11F);
            btnAgregarReferencia.ForeColor = Color.FromArgb(34, 34, 34);
            btnAgregarReferencia.Location = new Point(365, 92);
            btnAgregarReferencia.Margin = new Padding(0, 0, 0, 10);
            btnAgregarReferencia.Name = "btnAgregarReferencia";
            btnAgregarReferencia.Size = new Size(38, 38);
            btnAgregarReferencia.TabIndex = 6;
            btnAgregarReferencia.Text = "";
            btnAgregarReferencia.UseVisualStyleBackColor = false;
            btnAgregarReferencia.Click += btnAgregarReferencia_Click;
            // 
            // pnlListaReferencias
            // 
            pnlListaReferencias.AutoScroll = true;
            pnlListaReferencias.Controls.Add(tlpItemsReferencias);
            pnlListaReferencias.Dock = DockStyle.Fill;
            pnlListaReferencias.Location = new Point(18, 198);
            pnlListaReferencias.Margin = new Padding(0, 6, 0, 0);
            pnlListaReferencias.Name = "pnlListaReferencias";
            pnlListaReferencias.Size = new Size(403, 164);
            pnlListaReferencias.TabIndex = 2;
            // 
            // tlpItemsReferencias
            // 
            tlpItemsReferencias.AutoSize = true;
            tlpItemsReferencias.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpItemsReferencias.ColumnCount = 1;
            tlpItemsReferencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpItemsReferencias.Dock = DockStyle.Top;
            tlpItemsReferencias.Location = new Point(0, 0);
            tlpItemsReferencias.Name = "tlpItemsReferencias";
            tlpItemsReferencias.Size = new Size(403, 0);
            tlpItemsReferencias.TabIndex = 0;
            // 
            // pnlPie
            // 
            pnlPie.BackColor = Color.White;
            pnlPie.Controls.Add(tlpPie);
            pnlPie.Controls.Add(pnlLineaPie);
            pnlPie.Dock = DockStyle.Fill;
            pnlPie.Location = new Point(0, 585);
            pnlPie.Margin = new Padding(0);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(1284, 76);
            pnlPie.TabIndex = 2;
            // 
            // tlpPie
            // 
            tlpPie.ColumnCount = 4;
            tlpPie.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
            tlpPie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPie.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tlpPie.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
            tlpPie.Controls.Add(lblIconoInfo, 0, 0);
            tlpPie.Controls.Add(lblInfoPie, 1, 0);
            tlpPie.Controls.Add(btnCancelar, 2, 0);
            tlpPie.Controls.Add(btnGuardar, 3, 0);
            tlpPie.Dock = DockStyle.Fill;
            tlpPie.Location = new Point(0, 1);
            tlpPie.Name = "tlpPie";
            tlpPie.Padding = new Padding(28, 14, 28, 14);
            tlpPie.RowCount = 1;
            tlpPie.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPie.Size = new Size(1284, 75);
            tlpPie.TabIndex = 0;
            // 
            // lblIconoInfo
            // 
            lblIconoInfo.Dock = DockStyle.Fill;
            lblIconoInfo.Font = new Font("Segoe MDL2 Assets", 10F);
            lblIconoInfo.ForeColor = Color.FromArgb(245, 166, 35);
            lblIconoInfo.Location = new Point(28, 14);
            lblIconoInfo.Margin = new Padding(0);
            lblIconoInfo.Name = "lblIconoInfo";
            lblIconoInfo.Size = new Size(28, 47);
            lblIconoInfo.TabIndex = 0;
            lblIconoInfo.Text = "";
            lblIconoInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoPie
            // 
            lblInfoPie.AutoEllipsis = true;
            lblInfoPie.Dock = DockStyle.Fill;
            lblInfoPie.Font = new Font("Segoe UI", 9F);
            lblInfoPie.ForeColor = Color.FromArgb(110, 110, 110);
            lblInfoPie.Location = new Point(56, 14);
            lblInfoPie.Margin = new Padding(0);
            lblInfoPie.Name = "lblInfoPie";
            lblInfoPie.Size = new Size(820, 47);
            lblInfoPie.TabIndex = 1;
            lblInfoPie.Text = "Al guardar se registra el colaborador, se anota en el historial y se muestra la notificación de ingreso.";
            lblInfoPie.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.White;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(233, 228, 216);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.ForeColor = Color.FromArgb(34, 34, 34);
            btnCancelar.Location = new Point(876, 14);
            btnCancelar.Margin = new Padding(0, 0, 16, 0);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(124, 47);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(247, 201, 72);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Dock = DockStyle.Fill;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.FromArgb(34, 34, 34);
            btnGuardar.Location = new Point(1016, 14);
            btnGuardar.Margin = new Padding(0);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(240, 47);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "✓  Guardar colaborador";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // pnlLineaPie
            // 
            pnlLineaPie.BackColor = Color.FromArgb(233, 228, 216);
            pnlLineaPie.Dock = DockStyle.Top;
            pnlLineaPie.Location = new Point(0, 0);
            pnlLineaPie.Name = "pnlLineaPie";
            pnlLineaPie.Size = new Size(1284, 1);
            pnlLineaPie.TabIndex = 1;
            // 
            // lblDescripcionExperiencia
            // 
            lblDescripcionExperiencia.Dock = DockStyle.Fill;
            lblDescripcionExperiencia.Font = new Font("Segoe UI", 8.5F);
            lblDescripcionExperiencia.ForeColor = Color.FromArgb(110, 110, 110);
            lblDescripcionExperiencia.Location = new Point(0, 0);
            lblDescripcionExperiencia.Margin = new Padding(0);
            lblDescripcionExperiencia.Name = "lblDescripcionExperiencia";
            lblDescripcionExperiencia.Size = new Size(100, 23);
            lblDescripcionExperiencia.TabIndex = 0;
            lblDescripcionExperiencia.Text = "Descripción de responsabilidades";
            lblDescripcionExperiencia.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlDescripcionExperiencia
            // 
            pnlDescripcionExperiencia.BackColor = Color.FromArgb(245, 242, 234);
            pnlDescripcionExperiencia.Controls.Add(txtDescripcionExperiencia);
            pnlDescripcionExperiencia.Dock = DockStyle.Fill;
            pnlDescripcionExperiencia.Location = new Point(0, 0);
            pnlDescripcionExperiencia.Margin = new Padding(0, 0, 0, 5);
            pnlDescripcionExperiencia.Name = "pnlDescripcionExperiencia";
            pnlDescripcionExperiencia.Padding = new Padding(10, 5, 10, 5);
            pnlDescripcionExperiencia.Size = new Size(200, 100);
            pnlDescripcionExperiencia.TabIndex = 0;
            // 
            // txtDescripcionExperiencia
            // 
            txtDescripcionExperiencia.BackColor = Color.FromArgb(245, 242, 234);
            txtDescripcionExperiencia.BorderStyle = BorderStyle.None;
            txtDescripcionExperiencia.Dock = DockStyle.Fill;
            txtDescripcionExperiencia.Font = new Font("Segoe UI", 9.5F);
            txtDescripcionExperiencia.Location = new Point(10, 5);
            txtDescripcionExperiencia.MaxLength = 500;
            txtDescripcionExperiencia.Multiline = true;
            txtDescripcionExperiencia.Name = "txtDescripcionExperiencia";
            txtDescripcionExperiencia.PlaceholderText = "Describe las responsabilidades y funciones...";
            txtDescripcionExperiencia.ScrollBars = ScrollBars.Vertical;
            txtDescripcionExperiencia.Size = new Size(180, 90);
            txtDescripcionExperiencia.TabIndex = 0;
            // 
            // FrmRegistrarColaborador
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1284, 661);
            Controls.Add(tlpRaiz);
            Font = new Font("Segoe UI", 9F);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(1100, 700);
            Name = "FrmRegistrarColaborador";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar colaborador";
            tlpRaiz.ResumeLayout(false);
            pnlScrollCuerpo.ResumeLayout(false);
            tlpCuerpo.ResumeLayout(false);
            pnlTarjetaContacto.ResumeLayout(false);
            tlpContacto.ResumeLayout(false);
            tlpEncContacto.ResumeLayout(false);
            tlpFoto.ResumeLayout(false);
            pnlCampoNombre.ResumeLayout(false);
            pnlCampoNombre.PerformLayout();
            tlpTelDepto.ResumeLayout(false);
            pnlCampoTelefono.ResumeLayout(false);
            pnlCampoTelefono.PerformLayout();
            pnlCampoDui.ResumeLayout(false);
            pnlCampoDui.PerformLayout();
            pnlCampoDepartamento.ResumeLayout(false);
            pnlCampoEmail.ResumeLayout(false);
            pnlCampoEmail.PerformLayout();
            pnlCampoCargoColaborador.ResumeLayout(false);
            tlpEstado.ResumeLayout(false);
            pnlCampoObjetivo.ResumeLayout(false);
            pnlCampoObjetivo.PerformLayout();
            tlpMedio.ResumeLayout(false);
            pnlTarjetaFormacion.ResumeLayout(false);
            tlpFormacion.ResumeLayout(false);
            tlpEncFormacion.ResumeLayout(false);
            tlpEncFormacion.PerformLayout();
            tlpFilaFormacionA.ResumeLayout(false);
            pnlCampoInstitucion.ResumeLayout(false);
            pnlCampoInstitucion.PerformLayout();
            pnlCampoTituloAcademico.ResumeLayout(false);
            pnlCampoTituloAcademico.PerformLayout();
            tlpFilaFormacionB.ResumeLayout(false);
            pnlCampoAnioInicioFormacion.ResumeLayout(false);
            pnlCampoAnioInicioFormacion.PerformLayout();
            pnlCampoAnioFinFormacion.ResumeLayout(false);
            pnlCampoAnioFinFormacion.PerformLayout();
            pnlListaFormacion.ResumeLayout(false);
            pnlListaFormacion.PerformLayout();
            pnlTarjetaExperiencia.ResumeLayout(false);
            tlpExperiencia.ResumeLayout(false);
            tlpEncExperiencia.ResumeLayout(false);
            tlpEncExperiencia.PerformLayout();
            tlpFilaExperienciaA.ResumeLayout(false);
            pnlCampoCargo.ResumeLayout(false);
            pnlCampoCargo.PerformLayout();
            pnlCampoEntidad.ResumeLayout(false);
            pnlCampoEntidad.PerformLayout();
            tlpFilaExperienciaB.ResumeLayout(false);
            pnlCampoAnioInicioExp.ResumeLayout(false);
            pnlCampoAnioInicioExp.PerformLayout();
            pnlCampoAnioFinExp.ResumeLayout(false);
            pnlCampoAnioFinExp.PerformLayout();
            pnlListaExperiencia.ResumeLayout(false);
            pnlListaExperiencia.PerformLayout();
            tlpDerecha.ResumeLayout(false);
            pnlTarjetaHabilidades.ResumeLayout(false);
            tlpHabilidades.ResumeLayout(false);
            tlpEncHabilidades.ResumeLayout(false);
            tlpEncHabilidades.PerformLayout();
            tlpEntradaHabilidad.ResumeLayout(false);
            pnlCampoHabilidad.ResumeLayout(false);
            pnlCampoHabilidad.PerformLayout();
            pnlTarjetaCompetencias.ResumeLayout(false);
            tlpCompetencias.ResumeLayout(false);
            tlpEncCompetencias.ResumeLayout(false);
            tlpEncCompetencias.PerformLayout();
            tlpCamposCompetencia.ResumeLayout(false);
            pnlCampoCompetencia.ResumeLayout(false);
            pnlCampoCompetencia.PerformLayout();
            tlpDominio.ResumeLayout(false);
            pnlListaCompetencias.ResumeLayout(false);
            pnlListaCompetencias.PerformLayout();
            pnlTarjetaReferencias.ResumeLayout(false);
            tlpReferencias.ResumeLayout(false);
            tlpEncReferencias.ResumeLayout(false);
            tlpEncReferencias.PerformLayout();
            tlpCamposReferencia.ResumeLayout(false);
            pnlCampoNombreRef.ResumeLayout(false);
            pnlCampoNombreRef.PerformLayout();
            pnlCampoTelefonoRef.ResumeLayout(false);
            pnlCampoTelefonoRef.PerformLayout();
            tlpTipo.ResumeLayout(false);
            pnlListaReferencias.ResumeLayout(false);
            pnlListaReferencias.PerformLayout();
            pnlPie.ResumeLayout(false);
            tlpPie.ResumeLayout(false);
            pnlDescripcionExperiencia.ResumeLayout(false);
            pnlDescripcionExperiencia.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRaiz;
        private Panel pnlScrollCuerpo;
        private TableLayoutPanel tlpCuerpo;
        private Panel pnlTarjetaContacto;
        private TableLayoutPanel tlpContacto;
        private TableLayoutPanel tlpEncContacto;
        private Label lblIconoContacto;
        private Label lblTituloContacto;
        private TableLayoutPanel tlpFoto;
        private Button btnSubirFoto;
        private Label lblFotoInfo;
        private Label lblNombre;
        private Panel pnlCampoNombre;
        private TextBox txtNombre;
        private TableLayoutPanel tlpTelDepto;
        private Label lblTelefono;
        private Panel pnlCampoTelefono;
        private TextBox txtTelefono;
        private Label lblDui;
        private Panel pnlCampoDui;
        private TextBox txtDui;
        private Label lblDepartamento;
        private Panel pnlCampoDepartamento;
        private ComboBox cboDepartamento;
        private Label lblEmail;
        private Panel pnlCampoEmail;
        private TextBox txtEmail;
        private Label lblCargoColaborador;
        private Panel pnlCampoCargoColaborador;
        private ComboBox cboCargo;
        private Label lblEstado;
        private TableLayoutPanel tlpEstado;
        private Button btnActivo;
        private Button btnInactivo;
        private Label lblObjetivo;
        private Panel pnlCampoObjetivo;
        private TextBox txtObjetivo;
        private Label lblContador;
        private TableLayoutPanel tlpMedio;
        private Panel pnlTarjetaFormacion;
        private Label lblDescripcionExperiencia;
        private Panel pnlDescripcionExperiencia;
        private TextBox txtDescripcionExperiencia;
        private TableLayoutPanel tlpFormacion;
        private TableLayoutPanel tlpEncFormacion;
        private Label lblIconoFormacion;
        private Label lblTituloFormacion;
        private Label lblBadgeFormacion;
        private TableLayoutPanel tlpFilaFormacionA;
        private Label lblInstitucion;
        private Panel pnlCampoInstitucion;
        private TextBox txtInstitucion;
        private Label lblTituloAcademico;
        private Panel pnlCampoTituloAcademico;
        private TextBox txtTituloAcademico;
        private TableLayoutPanel tlpFilaFormacionB;
        private Label lblAnioInicioFormacion;
        private Panel pnlCampoAnioInicioFormacion;
        private TextBox txtAnioInicioFormacion;
        private Label lblAnioFinFormacion;
        private Panel pnlCampoAnioFinFormacion;
        private TextBox txtAnioFinFormacion;
        private Button btnAgregarFormacion;
        private Panel pnlListaFormacion;
        private TableLayoutPanel tlpItemsFormacion;
        private Panel pnlTarjetaExperiencia;
        private TableLayoutPanel tlpExperiencia;
        private TableLayoutPanel tlpEncExperiencia;
        private Label lblIconoExperiencia;
        private Label lblTituloExperiencia;
        private Label lblBadgeExperiencia;
        private TableLayoutPanel tlpFilaExperienciaA;
        private Label lblCargo;
        private Panel pnlCampoCargo;
        private TextBox txtCargo;
        private Label lblEntidad;
        private Panel pnlCampoEntidad;
        private TextBox txtEntidad;
        private TableLayoutPanel tlpFilaExperienciaB;
        private Label lblAnioInicioExp;
        private Panel pnlCampoAnioInicioExp;
        private TextBox txtAnioInicioExp;
        private Label lblAnioFinExp;
        private Panel pnlCampoAnioFinExp;
        private TextBox txtAnioFinExp;
        private Button btnAgregarExperiencia;
        private Panel pnlListaExperiencia;
        private TableLayoutPanel tlpItemsExperiencia;
        private TableLayoutPanel tlpDerecha;
        private Panel pnlTarjetaHabilidades;
        private TableLayoutPanel tlpHabilidades;
        private TableLayoutPanel tlpEncHabilidades;
        private Label lblIconoHabilidades;
        private Label lblTituloHabilidades;
        private Label lblBadgeHabilidades;
        private TableLayoutPanel tlpEntradaHabilidad;
        private Panel pnlCampoHabilidad;
        private TextBox txtHabilidad;
        private Button btnAgregarHabilidad;
        private FlowLayoutPanel flpHabilidades;
        private Panel pnlTarjetaCompetencias;
        private TableLayoutPanel tlpCompetencias;
        private TableLayoutPanel tlpEncCompetencias;
        private Label lblIconoCompetencias;
        private Label lblTituloCompetencias;
        private Label lblBadgeCompetencias;
        private TableLayoutPanel tlpCamposCompetencia;
        private Label lblCompetencia;
        private Label lblDominio;
        private Panel pnlCampoCompetencia;
        private TextBox txtCompetencia;
        private TableLayoutPanel tlpDominio;
        private Button btnBasico;
        private Button btnIntermedio;
        private Button btnAvanzado;
        private Button btnAgregarCompetencia;
        private Panel pnlListaCompetencias;
        private TableLayoutPanel tlpItemsCompetencias;
        private Panel pnlTarjetaReferencias;
        private TableLayoutPanel tlpReferencias;
        private TableLayoutPanel tlpEncReferencias;
        private Label lblIconoReferencias;
        private Label lblTituloReferencias;
        private Label lblBadgeReferencias;
        private TableLayoutPanel tlpCamposReferencia;
        private Label lblTipo;
        private Label lblNombreRef;
        private Label lblTelefonoRef;
        private TableLayoutPanel tlpTipo;
        private Button btnPersonal;
        private Button btnLaboral;
        private Panel pnlCampoNombreRef;
        private TextBox txtNombreRef;
        private Panel pnlCampoTelefonoRef;
        private TextBox txtTelefonoRef;
        private Button btnAgregarReferencia;
        private Panel pnlListaReferencias;
        private TableLayoutPanel tlpItemsReferencias;
        private Panel pnlPie;
        private TableLayoutPanel tlpPie;
        private Panel pnlLineaPie;
        private Label lblIconoInfo;
        private Label lblInfoPie;
        private Button btnCancelar;
        private DateTimePicker dtpFechaNacimiento;
        private DateTimePicker dtpFechaInicioLaboral;
        private ComboBox cboTipoHabilidad;
        private Button btnAdjuntarDiploma;
        private Button btnAdjuntarCertificado;
        private Button btnGuardar;
    }
}