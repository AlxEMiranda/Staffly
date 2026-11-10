
using System;
using System.Data;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmDetalleActividad : Form
    {
        public int IdActividad { get; }

        public FrmDetalleActividad(int idActividad)
        {
            InitializeComponent();

            IdActividad = idActividad;

            lblSubtitulo.Text =
                "Actividad #" + idActividad;

            lblInformacion.Text =
                "Esperando información del historial...";

            lblCantidadCambios.Text =
                "0 campos modificados";
        }

        public void MostrarDetalle(
            string usuario,
            DateTime fecha,
            string accion,
            string descripcion,
            DataTable cambios)
        {
            lblInformacion.Text =
                "Usuario: " + usuario +
                "          Fecha: " +
                fecha.ToString("dd/MM/yyyy HH:mm") +
                "\n" +
                "Acción: " + accion +
                "\n" +
                "Detalle: " + descripcion;

            dgvCambios.Rows.Clear();

            if (cambios == null)
            {
                lblCantidadCambios.Text =
                    "0 campos modificados";
                return;
            }

            foreach (DataRow fila in cambios.Rows)
            {
                dgvCambios.Rows.Add(
                    Leer(fila, "campo"),
                    Leer(fila, "valor_anterior"),
                    Leer(fila, "valor_nuevo")
                );
            }

            int total = dgvCambios.Rows.Count;

            lblCantidadCambios.Text =
                total == 1
                    ? "1 campo modificado"
                    : total + " campos modificados";
        }

        private static string Leer(
            DataRow fila,
            string columna)
        {
            if (!fila.Table.Columns.Contains(columna))
                return "Sin valor";

            if (fila[columna] == DBNull.Value)
                return "Sin valor";

            return Convert.ToString(fila[columna]) ?? "";
        }

        private void btnCerrar_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}
