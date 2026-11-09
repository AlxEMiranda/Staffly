using Staffly.Utilidades;
using Controlador;
using Staffly.Componentes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmUsuarios : Form
    {
        private int idUsuarioSeleccionado = 0;
        private int idRolFiltro = 0;
        private int idEstadoFiltro = 0;
        private DataTable datosUsuarios;
        private bool actualizando = false;

        public FrmUsuarios()
        {
            InitializeComponent();
            ConfigurarTabla();
            ConfigurarEventos();
            CargarDatosIniciales();
        }

        // Prepara las columnas con los nombres que devuelve el modelo.
        private void ConfigurarTabla()
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "IdUsuario",
                DataPropertyName = "id_usuario",
                Visible = false
            };
            var colUsuario = new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                DataPropertyName = "nombre_usuario",
                HeaderText = "Usuario"
            };
            var colNombre = new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "nombre",
                HeaderText = "Nombre"
            };
            var colCorreo = new DataGridViewTextBoxColumn
            {
                Name = "Correo",
                DataPropertyName = "correo",
                HeaderText = "Correo"
            };
            var colRol = new DataGridViewTextBoxColumn
            {
                Name = "Rol",
                DataPropertyName = "rol",
                HeaderText = "Rol"
            };
            var colEstado = new DataGridViewTextBoxColumn
            {
                Name = "EstadoUsuario",
                DataPropertyName = "estado_usuario",
                HeaderText = "Estado"
            };

            dgvUsuarios.Columns.AddRange(colId, colUsuario, colNombre, colCorreo, colRol, colEstado);
            dgvUsuarios.ColumnaBadge = "EstadoUsuario";
            dgvUsuarios.EnvolverEnTarjeta();
            dgvUsuarios.ClearSelection();
        }

        // Asocia los eventos sin modificar el archivo Designer.
        private void ConfigurarEventos()
        {
            btnRestablecer.Text = "Cambiar contraseña";
            btnAgregar.Text = "Asignar usuario";
            btnEliminar.Text = "Cambiar estado";

            cmbRol.SelectionChangeCommitted += cmbRol_SelectionChangeCommitted;
            cmbEstado.SelectionChangeCommitted += cmbEstado_SelectionChangeCommitted;
            btnBuscar.Click += btnBuscar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnRestablecer.Click += btnRestablecer_Click;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
        }

        private void CargarDatosIniciales()
        {
            actualizando = true;
            try
            {
                CargarRoles();
                CargarEstados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los filtros:\n\n" + ex.Message,
                    "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                actualizando = false;
            }

            CargarTabla();
        }

        private void CargarRoles()
        {
            DataTable roles = ControllerUsuarios.ObtenerRoles();
            cmbRol.Items.Clear();
            cmbRol.Items.Add(new ComboBoxItem("Todos los roles", 0));

            if (roles != null)
            {
                foreach (DataRow fila in roles.Rows)
                {
                    cmbRol.Items.Add(new ComboBoxItem(
                        Convert.ToString(fila["rol"]),
                        Convert.ToInt32(fila["id_rol"])));
                }
            }
            cmbRol.SelectedIndex = 0;
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add(new ComboBoxItem("Todos los estados", 0));
            cmbEstado.Items.Add(new ComboBoxItem("Activo", 1));
            cmbEstado.Items.Add(new ComboBoxItem("Inactivo", 2));
            cmbEstado.Items.Add(new ComboBoxItem("Bloqueado", 3));
            cmbEstado.SelectedIndex = 0;
        }

        // Consulta los usuarios y aplica los filtros seleccionados.
        private void CargarTabla()
        {
            try
            {
                string busqueda = txtBuscar.Text.Trim();
                if (busqueda == txtBuscar.PlaceholderText)
                    busqueda = "";

                datosUsuarios = ControllerUsuarios.ObtenerUsuarios(busqueda);
                if (datosUsuarios == null)
                    throw new Exception("El controlador no devolvió datos de usuarios.");

                AplicarFiltros();
                CargarEstadisticas();
            }
            catch (Exception ex)
            {
                dgvUsuarios.DataSource = null;
                MessageBox.Show("Error al cargar la tabla:\n\n" + ex.Message,
                    "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarFiltros()
        {
            if (datosUsuarios == null)
                return;

            DataView vista = new DataView(datosUsuarios);
            var condiciones = new List<string>();
            if (idRolFiltro > 0)
                condiciones.Add("id_rol = " + idRolFiltro);
            if (idEstadoFiltro > 0)
                condiciones.Add("id_estado_usuario = " + idEstadoFiltro);
            // Oculta la cuenta de la sesión actual para impedir su edición desde esta tabla.
            if (ControllerLogin.IdUsuario > 0)
                condiciones.Add("id_usuario <> " + ControllerLogin.IdUsuario);

            vista.RowFilter = string.Join(" AND ", condiciones);
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = vista;
            dgvUsuarios.ClearSelection();
            idUsuarioSeleccionado = 0;
            ActualizarBotones();
            dgvUsuarios.Refresh();
        }

        // Muestra la cantidad de usuarios según su estado.
        private void CargarEstadisticas()
        {
            if (datosUsuarios == null)
                return;

            int activos = 0;
            int inactivos = 0;
            int bloqueados = 0;

            foreach (DataRow fila in datosUsuarios.Rows)
            {
                int estado = Convert.ToInt32(fila["id_estado_usuario"]);
                if (estado == 1) activos++;
                else if (estado == 2) inactivos++;
                else if (estado == 3) bloqueados++;
            }

            var itemsProgreso = new List<ProgressItem>
            {
                new ProgressItem { Label = "Activos", Value = activos,
                    Color = Color.FromArgb(16, 185, 129) },
                new ProgressItem { Label = "Inactivos", Value = inactivos,
                    Color = Color.FromArgb(239, 68, 68) },
                new ProgressItem { Label = "Bloqueados", Value = bloqueados,
                    Color = Color.FromArgb(245, 158, 27) }
            };

            customProgressCard1.SetItems(itemsProgreso);
            customProgressCard1.CardTitle = "Estado de usuarios";
            customProgressCard1.FooterText =
                $"Calculado sobre {datosUsuarios.Rows.Count} usuarios";
            customProgressCard1.ReferenceMaxValue =
                datosUsuarios.Rows.Count > 0 ? datosUsuarios.Rows.Count : 1;
        }

        public void RefrescarTabla()
        {
            CargarTabla();
        }

        private void cmbRol_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (actualizando) return;
            if (cmbRol.SelectedItem is ComboBoxItem item)
            {
                idRolFiltro = item.Id;
                AplicarFiltros();
            }
        }

        private void cmbEstado_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (actualizando) return;
            if (cmbEstado.SelectedItem is ComboBoxItem item)
            {
                idEstadoFiltro = item.Id;
                AplicarFiltros();
            }
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CargarTabla();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            actualizando = true;
            txtBuscar.Clear();
            cmbRol.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            idRolFiltro = 0;
            idEstadoFiltro = 0;
            actualizando = false;
            CargarTabla();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idUsuarioSeleccionado = 0;
            if (e.RowIndex >= 0 && e.RowIndex < dgvUsuarios.Rows.Count)
            {
                object valor = dgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value;
                if (valor != null && valor != DBNull.Value)
                    idUsuarioSeleccionado = Convert.ToInt32(valor);
            }
            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            bool seleccionado = idUsuarioSeleccionado > 0;
            btnActualizar.Enabled = seleccionado;
            btnEliminar.Enabled = seleccionado;
            btnRestablecer.Enabled = seleccionado;
        }

        private bool ValidarSeleccion()
        {
            if (idUsuarioSeleccionado > 0 && !Validaciones.PuedeAdministrarOtroUsuario(ControllerLogin.IdUsuario, idUsuarioSeleccionado))
            {
                MessageBox.Show("No puedes modificar la cuenta con la que has iniciado sesión.", "Usuarios");
                return false;
            }
            if (Validaciones.EsIdValido(idUsuarioSeleccionado)) return true;
            MessageBox.Show("Seleccione un usuario de la tabla.", "Usuarios",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        // Este evento ya está conectado desde FrmUsuarios.Designer.cs.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AbrirRegistro(0);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (ValidarSeleccion())
                AbrirRegistro(idUsuarioSeleccionado);
        }

        private void AbrirRegistro(int idUsuario)
        {
            if (idUsuario > 0 && !Validaciones.PuedeAdministrarOtroUsuario(ControllerLogin.IdUsuario, idUsuario))
            {
                MessageBox.Show("No puedes modificar tu propia cuenta desde Usuarios.", "Usuarios");
                return;
            }
            using (var formulario = new Frmregistrarusuario(idUsuario))
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                    RefrescarTabla();
            }
        }

        // Administra el estado y permite eliminar solo cuentas inactivas.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion()) return;

            try
            {
                int idUsuario = idUsuarioSeleccionado;
                DataTable datos = ControllerUsuarios.ObtenerUsuario(idUsuario);
                if (datos == null || datos.Rows.Count == 0)
                    throw new InvalidOperationException("No se encontró el usuario seleccionado.");

                DataRow fila = datos.Rows[0];
                string nombreUsuario = Convert.ToString(fila["nombre_usuario"]);
                int estadoActual = Convert.ToInt32(fila["id_estado_usuario"]);

                using (var formulario = new FrmAdministrarEstadoUsuario(
                    idUsuario, nombreUsuario, estadoActual))
                {
                    DialogResult resultado = formulario.ShowDialog(this);
                    if (resultado == DialogResult.OK || resultado == DialogResult.Yes)
                        RefrescarTabla();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Administrar estado",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnRestablecer_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion()) return;

            try
            {
                int idUsuario = idUsuarioSeleccionado;
                DataTable datos = ControllerUsuarios.ObtenerUsuario(idUsuario);
                if (datos == null || datos.Rows.Count == 0)
                    throw new InvalidOperationException("No se encontró el usuario seleccionado.");

                DataRow fila = datos.Rows[0];
                string nombreUsuario = Convert.ToString(fila["nombre_usuario"]);
                string correoUsuario = Convert.ToString(fila["correo"]);

                using (var formulario = new FrmCambiarContrasenaUsuario(
                    idUsuario, nombreUsuario, correoUsuario))
                {
                    if (formulario.ShowDialog(this) == DialogResult.OK)
                        RefrescarTabla();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Cambiar contraseña",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
