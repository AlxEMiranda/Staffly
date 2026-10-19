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
            ConfigurarFiltroDepartamentos();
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
        private void ConfigurarFiltroDepartamentos()
        {
            // 1. Limpiar los elementos existentes por si se vuelve a llamar al método
            customFilterCard1.Items.Clear();

            // 2. Función local para agregar elementos de forma limpia y reutilizable
            void Agregar(string nombre, int cantidad, object? tag = null)
            {
                customFilterCard1.Items.Add(new CustomFilterCard.FilterItem
                {
                    Nombre = nombre,
                    Cantidad = cantidad,
                    Tag = tag // Aquí puedes guardar el ID del departamento, código, etc.
                });
            }

            // 3. Agregar los datos (ejemplo con IDs ficticios en el parámetro 'tag')
            Agregar("Tecnología", 38, 101);
            Agregar("Finanzas", 28, 102);
            Agregar("Marketing", 22, 103);
            Agregar("Recursos Humanos", 18, 104);
            Agregar("Operaciones", 14, 105);
            Agregar("Comercial", 8, 106);

            // 4. Restablecer la selección a "ninguno" (-1)
            customFilterCard1.SelectedIndex = -1;
        }

        private FrmRegistroCV frmRegistroCV;
        private void roundedButton3_Click(object sender, EventArgs e)
        {
            // Reutilizar instancia para ahorrar memoria
            if (frmRegistroCV == null || frmRegistroCV.IsDisposed)
            {
                frmRegistroCV = new FrmRegistroCV();
            }

            using (frmRegistroCV)
            {
                frmRegistroCV.ShowDialog(this);
            }
        }
    }
}
