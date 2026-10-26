using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmBienvenida : Form
    {
        public FrmBienvenida()
        {
            InitializeComponent();
        }

        private void btnBienvenida_Click(object sender, EventArgs e)
        {
            FrmConexion frmConexion = new FrmConexion();
            frmConexion.Show();
            this.Hide();
        }
    }
}
