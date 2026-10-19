using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Staffly.Componentes
{
    public class CustomTitleBar : UserControl
    {
        private Button btnMinimize;
        private Button btnMaximize;
        private Button btnClose;
        private Label lblTitle;
        private Form parentForm;

        private Color buttonHoverColor = Color.FromArgb(235, 230, 218);
        private Color buttonPressedColor = Color.FromArgb(220, 215, 200);
        private Color closeHoverColor = Color.FromArgb(232, 17, 35);
        private int formRadius = 15;

        private Color dotColor = Color.FromArgb(245, 158, 27);
        private string titleText = string.Empty;
        private bool showDot = true;

        private const int DotSize = 8;
        private const int DotLeft = 14;
        private const int TextLeftWithDot = 29;
        private const int TextLeftNoDot = 12;

        private bool showMinimizeButton = true;
        private bool showMaximizeButton = true;
        private bool showCloseButton = true;

        [Category("Appearance Custom")]
        public Color ButtonHoverColor
        {
            get => buttonHoverColor;
            set => buttonHoverColor = value;
        }

        [Category("Appearance Custom")]
        public int FormRadius
        {
            get => formRadius;
            set { formRadius = value; ApplyRoundCornersToForm(); }
        }

        [Category("Appearance Custom")]
        [Description("Texto de la barra. Si se deja vacío, se usa la propiedad Text del formulario.")]
        [DefaultValue("")]
        public string TitleText
        {
            get => titleText;
            set { titleText = value ?? string.Empty; RefreshTitle(); }
        }

        [Category("Appearance Custom")]
        [Description("Color del punto que aparece a la izquierda del título.")]
        public Color DotColor
        {
            get => dotColor;
            set { dotColor = value; lblTitle?.Invalidate(); }
        }

        [Category("Appearance Custom")]
        [Description("Muestra u oculta el punto a la izquierda del título.")]
        [DefaultValue(true)]
        public bool ShowDot
        {
            get => showDot;
            set
            {
                showDot = value;
                UpdateTitlePadding();
                lblTitle?.Invalidate();
            }
        }

        [Category("Behavior Custom")]
        [Description("Enables or disables the visibility of the Minimize button.")]
        public bool ShowMinimizeButton
        {
            get => showMinimizeButton;
            set
            {
                showMinimizeButton = value;
                if (btnMinimize != null) btnMinimize.Visible = value;
            }
        }

        [Category("Behavior Custom")]
        [Description("Enables or disables the visibility of the Maximize button.")]
        public bool ShowMaximizeButton
        {
            get => showMaximizeButton;
            set
            {
                showMaximizeButton = value;
                if (btnMaximize != null) btnMaximize.Visible = value;
            }
        }

        [Category("Behavior Custom")]
        [Description("Enables or disables the visibility of the Close (X) button.")]
        public bool ShowCloseButton
        {
            get => showCloseButton;
            set
            {
                showCloseButton = value;
                if (btnClose != null) btnClose.Visible = value;
            }
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        public CustomTitleBar()
        {
            InitializeComponent();
            SetupDragEvent();
        }

        private void InitializeComponent()
        {
            btnClose = new Button();
            btnMaximize = new Button();
            btnMinimize = new Button();
            lblTitle = new Label();
            this.SuspendLayout();

            btnClose.Size = new Size(46, 32);
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = closeHoverColor;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 112, 122);
            btnClose.Text = "\uE8BB";
            btnClose.Font = new Font("Segoe MDL2 Assets", 7.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnClose.TextAlign = ContentAlignment.MiddleCenter;
            btnClose.ForeColor = Color.FromArgb(60, 60, 60);
            btnClose.Click += (sender, e) => parentForm?.Close();
            btnClose.MouseEnter += (sender, e) => btnClose.ForeColor = Color.White;
            btnClose.MouseLeave += (sender, e) => btnClose.ForeColor = Color.FromArgb(60, 60, 60);
            btnClose.Visible = showCloseButton;

            btnMaximize.Size = new Size(46, 32);
            btnMaximize.Dock = DockStyle.Right;
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.FlatAppearance.MouseOverBackColor = buttonHoverColor;
            btnMaximize.FlatAppearance.MouseDownBackColor = buttonPressedColor;
            btnMaximize.Text = "\uE922";
            btnMaximize.Font = new Font("Segoe MDL2 Assets", 7.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnMaximize.TextAlign = ContentAlignment.MiddleCenter;
            btnMaximize.ForeColor = Color.FromArgb(60, 60, 60);
            btnMaximize.Click += BtnMaximize_Click;
            btnMaximize.Visible = showMaximizeButton;

            btnMinimize.Size = new Size(46, 32);
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseOverBackColor = buttonHoverColor;
            btnMinimize.FlatAppearance.MouseDownBackColor = buttonPressedColor;
            btnMinimize.Text = "\uE921";
            btnMinimize.Font = new Font("Segoe MDL2 Assets", 7.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnMinimize.TextAlign = ContentAlignment.MiddleCenter;
            btnMinimize.ForeColor = Color.FromArgb(60, 60, 60);
            btnMinimize.Click += (sender, e) => { if (parentForm != null) parentForm.WindowState = FormWindowState.Minimized; };
            btnMinimize.Visible = showMinimizeButton;

            lblTitle.AutoSize = false;
            lblTitle.TextChanged += (sender, e) => UpdateTitleWidth();
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(60, 60, 60);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Text = "";
            lblTitle.Paint += LblTitle_Paint;
            UpdateTitlePadding();

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnMinimize);
            this.Controls.Add(btnMaximize);
            this.Controls.Add(btnClose);
            this.BackColor = Color.FromArgb(247, 243, 233);
            this.Size = new Size(400, 32);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void UpdateTitlePadding()
        {
            if (lblTitle == null) return;
            lblTitle.Padding = new Padding(showDot ? TextLeftWithDot : TextLeftNoDot, 0, 8, 0);
            UpdateTitleWidth();
        }

        private void UpdateTitleWidth()
        {
            if (lblTitle == null) return;

            int textWidth = TextRenderer.MeasureText(lblTitle.Text, lblTitle.Font,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.Default).Width;
            lblTitle.Width = lblTitle.Padding.Left + textWidth + lblTitle.Padding.Right;
        }

        private void LblTitle_Paint(object sender, PaintEventArgs e)
        {
            if (!showDot) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int y = (lblTitle.Height - DotSize) / 2;
            using (var brush = new SolidBrush(dotColor))
                e.Graphics.FillEllipse(brush, DotLeft, y, DotSize, DotSize);
        }

        private void RefreshTitle()
        {
            if (lblTitle == null) return;

            lblTitle.Text = !string.IsNullOrEmpty(titleText)
                ? titleText
                : (parentForm?.Text ?? string.Empty);
        }

        private void ParentForm_TextChanged(object sender, EventArgs e)
        {
            RefreshTitle();
        }

        private void SetupDragEvent()
        {
            this.MouseDown += TitleBar_MouseDown;
            lblTitle.MouseDown += TitleBar_MouseDown;
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && parentForm != null)
            {
                ReleaseCapture();
                SendMessage(parentForm.Handle, 0x112, 0xf012, 0);
            }
        }

        private void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (parentForm == null) return;

            if (parentForm.WindowState == FormWindowState.Maximized)
            {
                parentForm.WindowState = FormWindowState.Normal;
                btnMaximize.Text = "\uE922";
                ApplyRoundCornersToForm();
            }
            else
            {
                parentForm.WindowState = FormWindowState.Maximized;
                btnMaximize.Text = "\uE923";
                parentForm.Region = null;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            parentForm = this.FindForm();

            if (parentForm != null)
            {
                Form form = parentForm;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Resize += (sender, ev) => { if (form.WindowState == FormWindowState.Normal) ApplyRoundCornersToForm(); };

                form.TextChanged -= ParentForm_TextChanged;
                form.TextChanged += ParentForm_TextChanged;

                ApplyRoundCornersToForm();
            }
            RefreshTitle();
        }

        private void ApplyRoundCornersToForm()
        {
            if (parentForm == null || parentForm.WindowState == FormWindowState.Maximized || formRadius <= 0) return;

            Rectangle rect = new Rectangle(0, 0, parentForm.Width, parentForm.Height);

            // Reutilizamos la clase Dibujo para mantener la consistencia
            using (GraphicsPath path = Dibujo.Redondeado(rect, formRadius))
            {
                parentForm.Region = new Region(path);
            }
        }
    }
}