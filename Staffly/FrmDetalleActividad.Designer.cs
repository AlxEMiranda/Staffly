using System;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    partial class FrmDetalleActividad
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tablePrincipal;
        private Panel panelEncabezado;
        private Panel panelInformacion;
        private Panel panelCambios;
        private Panel panelInferior;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblInformacion;
        private Label lblUsuarioValor;
        private Label lblFechaValor;
        private Label lblAccionValor;
        private Label lblDetalleValor;
        private Label lblCambios;
        private Label lblCantidadCambios;
        private DataGridView dgvCambios;
        private Staffly.Componentes.RoundedButton btnCerrar;
        private Staffly.Componentes.RoundedButton btnVerColaborador;
        private TableLayoutPanel tablaCabeceraCambios;
        private FlowLayoutPanel panelBotones;
        private Panel lineaSeparadora;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tablePrincipal = new TableLayoutPanel();
            panelEncabezado = new Panel();
            panelInformacion = new Panel();
            panelCambios = new Panel();
            panelInferior = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblInformacion = new Label();
            lblUsuarioValor = new Label();
            lblFechaValor = new Label();
            lblAccionValor = new Label();
            lblDetalleValor = new Label();
            lblCambios = new Label();
            lblCantidadCambios = new Label();
            dgvCambios = new DataGridView();
            btnCerrar = new Staffly.Componentes.RoundedButton();
            btnVerColaborador = new Staffly.Componentes.RoundedButton();
            tablaCabeceraCambios = new TableLayoutPanel();
            panelBotones = new FlowLayoutPanel();
            lineaSeparadora = new Panel();

            SuspendLayout();
            tablePrincipal.SuspendLayout();
            panelEncabezado.SuspendLayout();
            panelInformacion.SuspendLayout();
            panelCambios.SuspendLayout();
            panelInferior.SuspendLayout();
            tablaCabeceraCambios.SuspendLayout();
            panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCambios).BeginInit();

            // Ventana
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 253, 249);
            ClientSize = new Size(820, 580);
            MinimumSize = new Size(690, 500);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ShowIcon = false;
            Name = "FrmDetalleActividad";
            Text = "Staffly - Detalle de actividad";

            // Contenedor principal adaptable
            tablePrincipal.Dock = DockStyle.Fill;
            tablePrincipal.Padding = new Padding(28, 22, 28, 18);
            tablePrincipal.BackColor = Color.FromArgb(255, 253, 249);
            tablePrincipal.ColumnCount = 1;
            tablePrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablePrincipal.RowCount = 3;
            tablePrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            tablePrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
            tablePrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablePrincipal.Controls.Add(panelEncabezado, 0, 0);
            tablePrincipal.Controls.Add(panelInformacion, 0, 1);
            tablePrincipal.Controls.Add(panelCambios, 0, 2);
            Controls.Add(tablePrincipal);

            // Encabezado
            panelEncabezado.Dock = DockStyle.Fill;
            panelEncabezado.Margin = Padding.Empty;
            panelEncabezado.BackColor = Color.Transparent;
            lblTitulo.Text = "Detalle de la actividad";
            lblTitulo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(35, 37, 40);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Size = new Size(650, 42);
            lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitulo.AutoEllipsis = true;
            lblSubtitulo.Text = "Actividad";
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(125, 128, 134);
            lblSubtitulo.Location = new Point(2, 46);
            lblSubtitulo.Size = new Size(650, 25);
            lblSubtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Controls.Add(lblSubtitulo);

            // Tarjeta de información con etiquetas separadas
            panelInformacion.Dock = DockStyle.Fill;
            panelInformacion.Margin = new Padding(0, 0, 0, 12);
            panelInformacion.Padding = new Padding(18, 10, 18, 10);
            panelInformacion.BackColor = Color.FromArgb(247, 246, 243);

            var tablaInfo = new TableLayoutPanel();
            tablaInfo.Dock = DockStyle.Fill;
            tablaInfo.BackColor = Color.Transparent;
            tablaInfo.ColumnCount = 2;
            tablaInfo.RowCount = 3;
            tablaInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablaInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablaInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            tablaInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tablaInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var etiquetaUsuario = CrearEtiquetaInfo("USUARIO");
            var etiquetaFecha = CrearEtiquetaInfo("FECHA Y HORA");
            tablaInfo.Controls.Add(etiquetaUsuario, 0, 0);
            tablaInfo.Controls.Add(etiquetaFecha, 1, 0);

            PrepararValorInfo(lblUsuarioValor, "—", true);
            PrepararValorInfo(lblFechaValor, "—", true);
            tablaInfo.Controls.Add(lblUsuarioValor, 0, 1);
            tablaInfo.Controls.Add(lblFechaValor, 1, 1);

            var bloqueAccion = new TableLayoutPanel();
            bloqueAccion.Dock = DockStyle.Fill;
            bloqueAccion.ColumnCount = 1;
            bloqueAccion.RowCount = 2;
            bloqueAccion.RowStyles.Add(new RowStyle(SizeType.Absolute, 17F));
            bloqueAccion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bloqueAccion.Controls.Add(CrearEtiquetaInfo("ACCIÓN"), 0, 0);
            PrepararValorInfo(lblAccionValor, "—", true);
            lblAccionValor.ForeColor = Color.FromArgb(145, 95, 14);
            bloqueAccion.Controls.Add(lblAccionValor, 0, 1);
            tablaInfo.Controls.Add(bloqueAccion, 0, 2);


            var bloqueDetalle = new TableLayoutPanel();
            bloqueDetalle.Dock = DockStyle.Fill;
            bloqueDetalle.ColumnCount = 1;
            bloqueDetalle.RowCount = 2;
            bloqueDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 17F));
            bloqueDetalle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bloqueDetalle.Controls.Add(CrearEtiquetaInfo("DESCRIPCIÓN"), 0, 0);
            PrepararValorInfo(lblDetalleValor, "—", false);
            lblDetalleValor.AutoEllipsis = false;
            lblDetalleValor.TextAlign = ContentAlignment.TopLeft;
            lblDetalleValor.Padding = new Padding(0, 3, 4, 0);
            bloqueDetalle.Controls.Add(lblDetalleValor, 0, 1);
            tablaInfo.Controls.Add(bloqueDetalle, 1, 2);

            panelInformacion.Controls.Add(tablaInfo);

            // Mantener el control original como fuente de datos.
            // MostrarDetalle() puede seguir asignando lblInformacion.Text.
            lblInformacion.Visible = false;
            lblInformacion.TextChanged += ActualizarTarjetaInformacion;
            panelInformacion.Controls.Add(lblInformacion);

            // Cambios: cabecera independiente de la tabla, sin superposición
            panelCambios.Dock = DockStyle.Fill;
            panelCambios.Margin = Padding.Empty;
            panelCambios.Padding = new Padding(0, 0, 0, 8);
            panelCambios.BackColor = Color.Transparent;

            tablaCabeceraCambios.Dock = DockStyle.Top;
            tablaCabeceraCambios.Height = 49;
            tablaCabeceraCambios.ColumnCount = 2;
            tablaCabeceraCambios.RowCount = 1;
            tablaCabeceraCambios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaCabeceraCambios.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tablaCabeceraCambios.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablaCabeceraCambios.Margin = Padding.Empty;
            tablaCabeceraCambios.Padding = Padding.Empty;

            lblCambios.Text = "Cambios realizados";
            lblCambios.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblCambios.ForeColor = Color.FromArgb(38, 40, 44);
            lblCambios.Dock = DockStyle.Fill;
            lblCambios.TextAlign = ContentAlignment.MiddleLeft;
            lblCambios.Margin = Padding.Empty;

            lblCantidadCambios.Text = "0 campos modificados";
            lblCantidadCambios.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblCantidadCambios.ForeColor = Color.FromArgb(125, 85, 19);
            lblCantidadCambios.BackColor = Color.FromArgb(255, 244, 210);
            lblCantidadCambios.TextAlign = ContentAlignment.MiddleCenter;
            lblCantidadCambios.AutoSize = true;
            lblCantidadCambios.MinimumSize = new Size(135, 29);
            lblCantidadCambios.Padding = new Padding(10, 5, 10, 5);
            lblCantidadCambios.Anchor = AnchorStyles.Right;
            lblCantidadCambios.Margin = new Padding(6, 0, 0, 0);
            tablaCabeceraCambios.Controls.Add(lblCambios, 0, 0);
            tablaCabeceraCambios.Controls.Add(lblCantidadCambios, 1, 0);

            dgvCambios.Dock = DockStyle.Fill;
            dgvCambios.BackgroundColor = Color.White;
            dgvCambios.BorderStyle = BorderStyle.None;
            dgvCambios.AllowUserToAddRows = false;
            dgvCambios.AllowUserToDeleteRows = false;
            dgvCambios.AllowUserToResizeRows = false;
            dgvCambios.AllowUserToOrderColumns = false;
            dgvCambios.ReadOnly = true;
            dgvCambios.MultiSelect = false;
            dgvCambios.RowHeadersVisible = false;
            dgvCambios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCambios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCambios.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCambios.ColumnHeadersHeight = 46;
            dgvCambios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCambios.RowTemplate.MinimumHeight = 46;
            dgvCambios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCambios.GridColor = Color.FromArgb(238, 236, 230);
            dgvCambios.EnableHeadersVisualStyles = false;
            dgvCambios.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(246, 245, 242),
                ForeColor = Color.FromArgb(85, 88, 92),
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 8, 0),
                SelectionBackColor = Color.FromArgb(246, 245, 242),
                SelectionForeColor = Color.FromArgb(85, 88, 92)
            };
            dgvCambios.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(49, 51, 55),
                SelectionBackColor = Color.FromArgb(255, 245, 217),
                SelectionForeColor = Color.FromArgb(35, 35, 35),
                Padding = new Padding(14, 10, 8, 10),
                Font = new Font("Segoe UI", 9F),
                WrapMode = DataGridViewTriState.True,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            dgvCambios.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(253, 252, 249),
                SelectionBackColor = Color.FromArgb(255, 245, 217),
                SelectionForeColor = Color.FromArgb(35, 35, 35),
                WrapMode = DataGridViewTriState.True
            };
            dgvCambios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Campo",
                HeaderText = "Campo",
                FillWeight = 30,
                MinimumWidth = 130,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            dgvCambios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Anterior",
                HeaderText = "Valor anterior",
                FillWeight = 35,
                MinimumWidth = 150,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            dgvCambios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nuevo",
                HeaderText = "Valor nuevo",
                FillWeight = 35,
                MinimumWidth = 150,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            // Dock Fill primero, Top después (orden Z correcto)
            panelCambios.Controls.Add(dgvCambios);
            panelCambios.Controls.Add(tablaCabeceraCambios);

            // Pie fijo y botones alineados a la derecha
            panelInferior.Dock = DockStyle.Fill;
            panelInferior.Margin = Padding.Empty;
            panelInferior.BackColor = Color.Transparent;
            lineaSeparadora.Dock = DockStyle.Top;
            lineaSeparadora.Height = 1;
            lineaSeparadora.BackColor = Color.FromArgb(234, 232, 226);
            panelInferior.Controls.Add(lineaSeparadora);

            panelBotones.Dock = DockStyle.Fill;
            panelBotones.FlowDirection = FlowDirection.RightToLeft;
            panelBotones.WrapContents = false;
            panelBotones.Padding = new Padding(0, 14, 0, 0);
            panelBotones.Margin = Padding.Empty;

            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(126, 42);
            btnCerrar.Margin = new Padding(8, 0, 0, 0);
            btnCerrar.BackColor = Color.FromArgb(37, 38, 40);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.BorderColor = Color.FromArgb(37, 38, 40);
            btnCerrar.BorderRadius = 20;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCerrar.HoverBackColor = Color.FromArgb(65, 66, 68);
            btnCerrar.PressedBackColor = Color.FromArgb(25, 25, 25);
            btnCerrar.Click += btnCerrar_Click;

            btnVerColaborador.Text = "Ver colaborador";
            btnVerColaborador.Size = new Size(155, 42);
            btnVerColaborador.Margin = new Padding(8, 0, 0, 0);
            btnVerColaborador.BackColor = Color.FromArgb(245, 183, 49);
            btnVerColaborador.ForeColor = Color.FromArgb(35, 30, 20);
            btnVerColaborador.BorderColor = Color.FromArgb(245, 183, 49);
            btnVerColaborador.BorderRadius = 20;
            btnVerColaborador.FlatStyle = FlatStyle.Flat;
            btnVerColaborador.FlatAppearance.BorderSize = 0;
            btnVerColaborador.Cursor = Cursors.Hand;
            btnVerColaborador.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnVerColaborador.HoverBackColor = Color.FromArgb(230, 169, 35);
            btnVerColaborador.PressedBackColor = Color.FromArgb(211, 148, 22);
            btnVerColaborador.Visible = false;

            // Botón Cerrar retirado de la interfaz; se conserva el control para compatibilidad.
            // El pie de botones no se agrega al formulario.
            // panelInferior permanece sin mostrarse.


            ((System.ComponentModel.ISupportInitialize)dgvCambios).EndInit();
            panelBotones.ResumeLayout(false);
            tablaCabeceraCambios.ResumeLayout(false);
            panelInferior.ResumeLayout(false);
            panelCambios.ResumeLayout(false);
            panelInformacion.ResumeLayout(false);
            panelEncabezado.ResumeLayout(false);
            tablePrincipal.ResumeLayout(false);
            ResumeLayout(false);
        }
        private static Label CrearEtiquetaInfo(string titulo)
        {
            return new Label
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(126, 127, 129),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty
            };
        }

        private static void PrepararValorInfo(Label label, string valor, bool negrita)
        {
            label.Text = valor;
            label.Dock = DockStyle.Fill;
            label.AutoEllipsis = true;
            label.Font = new Font(negrita ? "Segoe UI Semibold" : "Segoe UI",
                negrita ? 10F : 9F, negrita ? FontStyle.Bold : FontStyle.Regular);
            label.ForeColor = Color.FromArgb(46, 48, 51);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Margin = Padding.Empty;
        }

        private void ActualizarTarjetaInformacion(object sender, EventArgs e)
        {
            string texto = lblInformacion.Text ?? "";
            // Acepta tanto Usuario y Fecha en la misma línea como en líneas distintas.
            lblUsuarioValor.Text = ExtraerValor(texto, "Usuario", "Fecha", "Acción", "Detalle");
            lblFechaValor.Text = ExtraerValor(texto, "Fecha", "Usuario", "Acción", "Detalle");
            lblAccionValor.Text = ExtraerValor(texto, "Acción", "Usuario", "Fecha", "Detalle");
            lblDetalleValor.Text = ExtraerValor(texto, "Detalle", "Usuario", "Fecha", "Acción");
        }

        private static string ExtraerValor(string texto, string clave, params string[] siguientes)
        {
            string patron = @"(?:^|\s)" + System.Text.RegularExpressions.Regex.Escape(clave)
                + @"\s*:\s*(.*?)\s*(?=(?:Usuario|Fecha|Acción|Detalle)\s*:|$)";
            var resultado = System.Text.RegularExpressions.Regex.Match(
                texto, patron,
                System.Text.RegularExpressions.RegexOptions.Singleline |
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            string valor = resultado.Success ? resultado.Groups[1].Value.Trim() : "";
            return string.IsNullOrWhiteSpace(valor) ? "—" : valor;
        }
    }
}
