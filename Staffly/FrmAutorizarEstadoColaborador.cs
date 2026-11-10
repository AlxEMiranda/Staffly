using System;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmAutorizarEstadoColaborador : Form
    {
        public string ClaveAdministrador => txtClave.Text;
        public FrmAutorizarEstadoColaborador(string nombreColaborador, bool reactivar)
        {
            InitializeComponent();
            lblTitulo.Text = reactivar ? "Reactivar colaborador" : "Dar de baja colaborador";
            lblNombre.Text = nombreColaborador;
            lblAviso.Text = reactivar
                ? "El usuario asociado permanecerá inactivo. Su acceso se habilita desde Usuarios."
                : "El usuario asociado se desactivará y se cerrarán sus sesiones.";
            btnConfirmar.Text = reactivar ? "Reactivar" : "Dar de baja";
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Ingrese la contraseña del administrador.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
