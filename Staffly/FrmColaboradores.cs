using Staffly.Componentes;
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
    public partial class FrmColaboradores : Form
    {
        public FrmColaboradores()
        {
            InitializeComponent();
            ConfigurarTarjetas();
        }

        private void ConfigurarTarjetas()
        {
            // --- TARJETA 1: Estado de Colaboradores ---
            customProgressCard1.CardTitle = "Estado de colaboradores";
            customProgressCard1.FooterText = "Calculado sobre 128 colaboradores";
            customProgressCard1.ReferenceMaxValue = 128;

            customProgressCard1.SetItems(new List<ProgressItem>
            {
                new ProgressItem { Label = "Activos", Value = 119, Color = Color.FromArgb(24, 107, 95) },
                new ProgressItem { Label = "Inactivos", Value = 9, Color = Color.FromArgb(219, 68, 55) },
                new ProgressItem { Label = "Hojas incompletas", Value = 28, Color = Color.FromArgb(244, 160, 26) }
            });
        }


    }
}
