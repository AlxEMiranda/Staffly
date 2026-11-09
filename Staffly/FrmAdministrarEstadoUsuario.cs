using Controlador;
using Staffly.Utilidades;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmAdministrarEstadoUsuario : Form
    {
        private readonly int idUsuario;
        private readonly int estadoActual;
        private readonly string nombreUsuario;
        private readonly bool estaBloqueado;
        private readonly int estadoRealActual;
        private readonly Button btnDesbloquear = new Button();

        public FrmAdministrarEstadoUsuario(int idUsuario, string nombreUsuario, int estadoActual)
        {
            InitializeComponent();
            this.idUsuario = idUsuario;
            this.nombreUsuario = nombreUsuario;
            this.estadoActual = estadoActual;

            // La cuenta puede estar bloqueada por estado 3 o por una fecha
            // de bloqueo temporal vigente, aunque su estado sea Activo (1).
            DataTable datos = ControllerUsuarios.ObtenerUsuario(idUsuario);
            if (datos == null || datos.Rows.Count == 0)
                throw new InvalidOperationException("No se encontró el usuario seleccionado.");

            DataRow fila = datos.Rows[0];
            int estadoReal = Convert.ToInt32(fila["id_estado_usuario"]);
            estadoRealActual = estadoReal;
            bool bloqueoTemporal = fila.Table.Columns.Contains("bloqueado_hasta") &&
                fila["bloqueado_hasta"] != DBNull.Value &&
                Convert.ToDateTime(fila["bloqueado_hasta"]) > DateTime.Now;
            estaBloqueado = estadoReal == 3 || (estadoReal == 1 && bloqueoTemporal);

            lblUsuario.Text = "Usuario: " + nombreUsuario;
            lblEstadoActual.Text = "Estado actual: " +
                (estadoReal == 3 ? "Bloqueado" : bloqueoTemporal && estadoReal == 1 ?
                "Bloqueado temporalmente" : estadoReal == 2 ? "Inactivo" : "Activo");

            cmbNuevoEstado.Items.Add("Activo");
            cmbNuevoEstado.Items.Add("Inactivo");
            cmbNuevoEstado.Items.Add("Bloqueado por administrador");
            cmbNuevoEstado.SelectedIndex = estadoReal >= 1 && estadoReal <= 3 ? estadoReal - 1 : 0;

            chkMostrar.CheckedChanged += (s, e) =>
                txtContrasena.UseSystemPasswordChar = !chkMostrar.Checked;
            btnGuardar.Click += (s, e) => GuardarEstado();
            btnEliminarDefinitivo.Click += (s, e) => EliminarDefinitivamente();

            btnDesbloquear.Text = bloqueoTemporal && estadoReal != 3 ? "Quitar bloqueo temporal" : "Desbloquear cuenta";
            btnDesbloquear.Location = new Point(24, 265);
            btnDesbloquear.Size = new Size(400, 42);
            btnDesbloquear.BackColor = Color.FromArgb(16, 185, 129);
            btnDesbloquear.ForeColor = Color.White;
            btnDesbloquear.FlatStyle = FlatStyle.Flat;
            btnDesbloquear.FlatAppearance.BorderSize = 0;
            btnDesbloquear.Click += (s, e) => DesbloquearCuenta();
            Controls.Add(btnDesbloquear);

            // En cuentas bloqueadas desaparece la selección de estado
            // y solo queda el botón de desbloqueo y la clave del admin.
            lblNuevoEstado.Visible = !estaBloqueado;
            cmbNuevoEstado.Visible = !estaBloqueado;
            btnGuardar.Visible = !estaBloqueado;
            btnEliminarDefinitivo.Visible = !estaBloqueado && estadoReal == 2;
            btnDesbloquear.Visible = estaBloqueado;

            if (estaBloqueado)
            {
                lblContrasena.Top = 98;
                txtContrasena.Top = 123;
                chkMostrar.Top = 164;
                btnDesbloquear.Top = 211;
                ClientSize = new Size(450, 278);
                AcceptButton = btnDesbloquear;
                Text = "Desbloquear cuenta";
            }
            else
            {
                btnDesbloquear.Visible = false;
                ClientSize = new Size(450, 365);
                AcceptButton = btnGuardar;
            }
        }

        private bool ValidarAdministrador()
        {
            if (!Validaciones.PuedeAdministrarOtroUsuario(ControllerLogin.IdUsuario, idUsuario))
            {
                MessageBox.Show(this, "No puedes administrar tu propia cuenta o no hay sesión activa.", "Staffly");
                return false;
            }
            if (Validaciones.EsVacioOBlanco(txtContrasena.Text))
            {
                MessageBox.Show(this, "Ingresa tu contraseña de administrador.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return false;
            }
            return true;
        }

        private void GuardarEstado()
        {
            if (estaBloqueado || !ValidarAdministrador()) return;
            int nuevoEstado = cmbNuevoEstado.SelectedIndex + 1;
            if (nuevoEstado == estadoRealActual)
            {
                MessageBox.Show(this, "El usuario ya tiene ese estado.", "Staffly");
                return;
            }
            if (MessageBox.Show(this, "¿Cambiar el estado de " + nombreUsuario + " a " +
                (nuevoEstado == 1 ? "Activo" : nuevoEstado == 2 ? "Inactivo" : "Bloqueado") + "?",
                "Confirmar cambio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                btnGuardar.Enabled = false;
                ControllerUsuarios.CambiarEstadoUsuario(idUsuario, nuevoEstado,
                    ControllerLogin.IdUsuario, txtContrasena.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo cambiar el estado",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { if (!IsDisposed) btnGuardar.Enabled = true; }
        }

        private void EliminarDefinitivamente()
        {
            if (estaBloqueado || estadoRealActual != 2 || !ValidarAdministrador()) return;
            if (MessageBox.Show(this, "¿Eliminar definitivamente a " + nombreUsuario +
                "?\nEsta acción no se puede deshacer.", "Eliminar cuenta",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                btnEliminarDefinitivo.Enabled = false;
                ControllerUsuarios.EliminarUsuarioDefinitivamente(idUsuario,
                    ControllerLogin.IdUsuario, txtContrasena.Text);
                DialogResult = DialogResult.Yes;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { if (!IsDisposed) btnEliminarDefinitivo.Enabled = true; }
        }

        private void DesbloquearCuenta()
        {
            if (!estaBloqueado || !ValidarAdministrador()) return;
            if (MessageBox.Show(this, "¿Desbloquear la cuenta de " + nombreUsuario + "?",
                "Confirmar desbloqueo", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                btnDesbloquear.Enabled = false;
                ControllerUsuarios.DesbloquearUsuario(idUsuario,
                    ControllerLogin.IdUsuario, txtContrasena.Text);
                MessageBox.Show(this, "Cuenta desbloqueada correctamente.", "Staffly",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo desbloquear",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { if (!IsDisposed) btnDesbloquear.Enabled = true; }
        }
    }
}
