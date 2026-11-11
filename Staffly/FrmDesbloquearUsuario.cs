using Controlador;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmDesbloquearUsuario : Form
    {
        private readonly int idAdministrador;
        private readonly int idNotificacion;
        private Label lblUsuario, lblIntentos, lblEstado, lblFecha;
        private Button btnDesbloquear;

        public FrmDesbloquearUsuario(int idAdministrador, int idNotificacion)
        {
            this.idAdministrador = idAdministrador;
            this.idNotificacion = idNotificacion;
            InitializeComponent();
            Shown += (s, e) => CargarCuenta();
        }

        private void CargarCuenta()
        {
            try
            {
                DataTable tabla = ControllerHistorial.ObtenerCuentaBloqueada(idAdministrador, idNotificacion);
                if (tabla.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Esta notificación no permite administrar una cuenta.",
                        "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close(); return;
                }
                DataRow fila = tabla.Rows[0];
                lblUsuario.Text = Convert.ToString(fila["nombre_usuario"]);
                lblIntentos.Text = Convert.ToString(fila["intentos_fallidos"]) + " de 5";
                DateTime? fecha = fila["bloqueado_hasta"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(fila["bloqueado_hasta"]);
                bool activo = Convert.ToInt32(fila["id_estado_usuario"]) == 1;
                bool bloqueado = activo && fecha.HasValue && fecha.Value > DateTime.Now;
                lblEstado.Text = !activo ? "Cuenta inactiva / bloqueada administrativamente"
                    : bloqueado ? "Bloqueo temporal activo" : "Bloqueo temporal vencido";
                lblFecha.Text = fecha.HasValue ? fecha.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Sin bloqueo";
                btnDesbloquear.Enabled = bloqueado;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo consultar la cuenta: " + ex.Message,
                    "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void Desbloquear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "¿Confirmas que deseas desbloquear esta cuenta?",
                "Confirmar desbloqueo", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            btnDesbloquear.Enabled = false;
            try
            {
                int resultado = ControllerHistorial.DesbloquearDesdeNotificacion(idAdministrador, idNotificacion);
                if (resultado == 1)
                {
                    MessageBox.Show(this, "Cuenta desbloqueada correctamente. Se registró en el historial.",
                        "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else if (resultado == 0)
                {
                    MessageBox.Show(this, "La cuenta ya no tiene un bloqueo temporal activo.",
                        "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarCuenta();
                }
                else
                    MessageBox.Show(this, "No tienes autorización o la notificación ya no es válida.",
                        "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo desbloquear la cuenta: " + ex.Message,
                    "Staffly", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarCuenta();
            }
        }
    }
}
