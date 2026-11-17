
using Controlador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using Staffly.Utilidades;
using System.Windows.Forms;

namespace Staffly
{
    public partial class Frmregistrarusuario : Form
    {
        private readonly int idUsuario;
        private int idColaborador;
        private int idRol = 3;
        private Button btnColaborador;
        private CheckBox chkVerConfiguracion;
        private int idEstado = 1;
        private bool cargando;

        private DataTable permisosDisponibles;


        private readonly Dictionary<int, CheckBox> casillasPermisos =
            new Dictionary<int, CheckBox>();

        private readonly Dictionary<int, int> permisosPorId =
            new Dictionary<int, int>();

        private readonly Button btnElegirColaborador = new Button();

        private readonly Panel panelDetalleColaborador = new Panel();
        private readonly Label lblDetalleNombre = new Label();
        private readonly Label lblDetalleCorreo = new Label();
        private readonly Label lblDetalleTelefono = new Label();
        private readonly Label lblDetalleFechaIngreso = new Label();
        private readonly Label lblDetalleEstadoLaboral = new Label();

        public Frmregistrarusuario(int idUsuario = 0)
        {
            InitializeComponent();

            this.idUsuario = idUsuario;

            ConfigurarFormulario();

            Load += (s, e) => CargarDatos();
        }

        // Configura la apariencia y los eventos del formulario.
        private void ConfigurarFormulario()
        {
            Text = idUsuario == 0
                ? "Nuevo usuario - Staffly"
                : "Actualizar usuario - Staffly";

            btnGuardar.Text = idUsuario == 0
                ? "Guardar usuario"
                : "Actualizar usuario";

            btnCancelar.Click += (s, e) => Close();
            btnGuardar.Click += (s, e) => Guardar();

            btnAdministrador.Click += (s, e) => SeleccionarRol(1);
            btnOperador.Click += (s, e) => SeleccionarRol(2);
            // Tercer rol nativo: no altera el archivo Designer.
            tlpRoles.ColumnCount = 3;
            tlpRoles.ColumnStyles.Clear();
            for (int i = 0; i < 3; i++)
                tlpRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3F));
            btnColaborador = new Button
            {
                Name = "btnColaborador",
                Text = "Colaborador",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = btnOperador.Margin,
                BackColor = Color.White
            };
            btnColaborador.Click += (s, e) => SeleccionarRol(3);
            tlpRoles.Controls.Add(btnColaborador, 2, 0);
            btnRestablecer.Click += (s, e) => AplicarPermisosRol();

            // Nuevo permiso integrado en Sistema, sin editar el Designer.
            chkVerConfiguracion = new CheckBox
            {
                Name = "chkVerConfiguracion",
                Text = "Ver configuración",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = chkGestionarUsuarios.Font,
                ForeColor = chkGestionarUsuarios.ForeColor,
                Margin = chkGestionarUsuarios.Margin,
                AutoEllipsis = true
            };
            tlpSistema.RowCount = 4;
            tlpSistema.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpSistema.Controls.Add(chkVerConfiguracion, 0, 3);
            tlpPermisos.RowStyles[4].Height += 29F;
            tlpSistema.MinimumSize = new Size(0, 150);


            // Las credenciales se generan automáticamente.
            txtContrasena.UseSystemPasswordChar = true;
            txtConfirmar.UseSystemPasswordChar = true;

            chkMostrarContrasena.Checked = false;
            chkMostrarContrasena.Visible = false;

            // Oculta los campos de credenciales.
            lblUsuario.Visible = false;
            txtUsuario.Visible = false;

            lblContrasena.Visible = false;
            txtContrasena.Visible = false;

            lblConfirmar.Visible = false;
            txtConfirmar.Visible = false;

            // Oculta las filas que ya no se utilizan.
            for (int fila = 1;
                 fila <= 7 && fila < tlpIzquierda.RowStyles.Count;
                 fila++)
            {
                tlpIzquierda.RowStyles[fila].SizeType =
                    SizeType.Absolute;

                tlpIzquierda.RowStyles[fila].Height = 0;
            }

            // Botón para seleccionar un colaborador.
            btnElegirColaborador.Text = "Seleccionar colaborador";
            btnElegirColaborador.Dock = DockStyle.Fill;
            btnElegirColaborador.BackColor =
                Color.FromArgb(251, 190, 47);

            btnElegirColaborador.FlatStyle = FlatStyle.Flat;
            btnElegirColaborador.FlatAppearance.BorderSize = 0;

            btnElegirColaborador.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            btnElegirColaborador.Margin =
                new Padding(10, 4, 10, 4);

            // Prepara la fila del botón.
            while (tlpIzquierda.RowStyles.Count <= 8)
            {
                tlpIzquierda.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 0));
            }

            tlpIzquierda.RowCount =
                Math.Max(tlpIzquierda.RowCount, 9);

            tlpIzquierda.RowStyles[8].SizeType =
                SizeType.Absolute;

            tlpIzquierda.RowStyles[8].Height = 44;

            tlpIzquierda.Controls.Add(
                btnElegirColaborador, 0, 8);

            btnElegirColaborador.Click +=
                (s, e) => ElegirColaborador();

            // Prepara la tarjeta adicional.
            ConfigurarDetalleColaborador();

            if (idUsuario > 0)
            {
                btnElegirColaborador.Enabled = false;
            }
        }

        // Crea la tarjeta con información del colaborador.
        private void ConfigurarDetalleColaborador()
        {
            panelDetalleColaborador.Dock = DockStyle.Fill;

            panelDetalleColaborador.BackColor =
                Color.FromArgb(250, 249, 246);

            panelDetalleColaborador.Padding =
                new Padding(16, 10, 12, 8);

            panelDetalleColaborador.Margin =
                new Padding(10, 6, 10, 6);

            panelDetalleColaborador.Visible = false;

            var titulo = new Label
            {
                Text = "Información del colaborador",
                Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold),

                ForeColor = Color.FromArgb(35, 35, 35),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var datos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            for (int i = 0; i < 5; i++)
            {
                datos.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 20F));
            }

            Label[] etiquetas =
            {
                lblDetalleNombre,
                lblDetalleCorreo,
                lblDetalleTelefono,
                lblDetalleFechaIngreso,
                lblDetalleEstadoLaboral
            };

            foreach (Label etiqueta in etiquetas)
            {
                etiqueta.Dock = DockStyle.Fill;
                etiqueta.TextAlign =
                    ContentAlignment.MiddleLeft;

                etiqueta.AutoEllipsis = true;
                etiqueta.Font = new Font("Segoe UI", 9F);

                etiqueta.ForeColor =
                    Color.FromArgb(75, 75, 75);
            }

            for (int i = 0; i < etiquetas.Length; i++)
            {
                datos.Controls.Add(etiquetas[i], 0, i);
            }

            panelDetalleColaborador.Controls.Add(datos);
            panelDetalleColaborador.Controls.Add(titulo);

            // La fila inicia oculta y sin ocupar espacio.
            tlpIzquierda.RowCount =
                Math.Max(tlpIzquierda.RowCount, 10);

            while (tlpIzquierda.RowStyles.Count <= 9)
            {
                tlpIzquierda.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 0));
            }

            tlpIzquierda.RowStyles[9].SizeType =
                SizeType.Absolute;

            tlpIzquierda.RowStyles[9].Height = 0;

            tlpIzquierda.Controls.Add(
                panelDetalleColaborador, 0, 9);
        }

        // Carga los permisos y la información del usuario.
        private void CargarDatos()
        {
            try
            {
                cargando = true;

                permisosDisponibles =
                    ControllerUsuarios.ObtenerPermisos();

                var controles = new[]
                {
                    chkVerColaboradores,
                    chkRegistrarColaboradores,
                    chkActualizarColaboradores,
                    chkDarDeBajaColaboradores,
                    chkGenerarPdfColaboradores,
                    chkRealizarBúsquedas,
                    chkVerHistorialDeActividades,
                    chkGestionarUsuarios,
                    chkVerConfiguracion
                };

                foreach (DataRow fila in permisosDisponibles.Rows)
                {
                    int id = Convert.ToInt32(
                        fila["id_permiso"]);

                    string nombre = Convert.ToString(
                        fila["permiso"]);

                    CheckBox control = controles.FirstOrDefault(
                        x => string.Equals(
                            x.Text.Trim(),
                            nombre,
                            StringComparison.OrdinalIgnoreCase));

                    if (control == null)
                        continue;

                    casillasPermisos[id] = control;

                    permisosPorId[id] = Convert.ToInt32(
                        fila["solo_administrador"]);

                    control.CheckedChanged += (s, e) =>
                    {
                        if (!cargando)
                            ActualizarResumen();
                    };
                }

                chkGrupoColaboradores.CheckedChanged +=
                    (s, e) => MarcarGrupo(
                        "Colaboradores",
                        chkGrupoColaboradores.Checked);

                chkGrupoBusquedas.CheckedChanged +=
                    (s, e) => MarcarGrupo(
                        "Búsquedas",
                        chkGrupoBusquedas.Checked);

                chkGrupoSistema.CheckedChanged +=
                    (s, e) => MarcarGrupo(
                        "Sistema",
                        chkGrupoSistema.Checked);

                if (idUsuario > 0)
                {
                    CargarUsuario();
                }
                else
                {
                    MostrarColaborador(null);
                    GenerarContrasena();
                }

                cargando = false;

                SeleccionarRol(idRol, idUsuario == 0);

                if (idUsuario > 0)
                    CargarPermisosUsuario();
            }
            catch (Exception ex)
            {
                cargando = false;

                btnGuardar.Enabled = false;
                MessageBox.Show(
                    ex.Message,
                    "Error al cargar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Abre una ventana para seleccionar un colaborador.
        private void ElegirColaborador()
        {
            if (idUsuario > 0)
            {
                MostrarError("No se puede cambiar el colaborador de una cuenta existente.");
                return;
            }

            using (var formulario = new FrmSeleccionarColaborador())
            {
                if (formulario.ShowDialog(this) != DialogResult.OK ||
                    formulario.ColaboradorSeleccionado == null)
                    return;

                DataRow colaborador = formulario.ColaboradorSeleccionado;
                idColaborador = Convert.ToInt32(colaborador["id_colaborador"]);
                MostrarColaborador(colaborador);

                try
                {
                    txtUsuario.Text = ControllerUsuarios.GenerarNombreUsuario(
                        Convert.ToString(colaborador["nombre"]));
                }
                catch (Exception ex)
                {
                    MostrarError("No se pudo generar el usuario: " + ex.Message);
                }
            }
        }

        // Muestra los datos del colaborador seleccionado.
        private void MostrarColaborador(DataRow fila)
        {
            lblNombreColaborador.Text = fila == null
                ? "Sin colaborador seleccionado"
                : Convert.ToString(fila["nombre"]);

            lblDatosColaborador.Text = fila == null
                ? "Selecciona un colaborador"
                : Convert.ToString(fila["correo"]);

            lblArea.Text = fila == null
                ? "Departamento"
                : Convert.ToString(fila["departamento"]);

            lblCargo.Text = fila == null
                ? "Cargo"
                : Convert.ToString(fila["cargo"]);

            string[] partes = lblNombreColaborador.Text.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            lblAvatar.Text =
                fila == null || partes.Length == 0
                    ? "--"
                    : partes.Length > 1
                        ? (partes[0][0].ToString() +
                           partes[1][0]).ToUpperInvariant()
                        : partes[0].Substring(
                            0,
                            Math.Min(2, partes[0].Length)
                          ).ToUpperInvariant();

            // Oculta la tarjeta cuando no hay colaborador.
            bool seleccionado = fila != null;

            panelDetalleColaborador.Visible = seleccionado;

            tlpIzquierda.RowStyles[9].Height =
                seleccionado ? 195 : 0;

            if (!seleccionado)
                return;

            // Información adicional sin repetir departamento y cargo.
            lblDetalleNombre.Text =
                "Nombre: " +
                Convert.ToString(fila["nombre"]);

            lblDetalleCorreo.Text =
                "Correo: " +
                Convert.ToString(fila["correo"]);

            string telefono =
                fila.Table.Columns.Contains("telefono") &&
                fila["telefono"] != DBNull.Value
                    ? Convert.ToString(fila["telefono"])
                    : "";

            lblDetalleTelefono.Text =
                "Teléfono: " +
                (string.IsNullOrWhiteSpace(telefono)
                    ? "No registrado"
                    : telefono);

            lblDetalleFechaIngreso.Text =
                "Fecha de ingreso: " +
                (fila.Table.Columns.Contains("fecha_ingreso") &&
                 fila["fecha_ingreso"] != DBNull.Value
                    ? Convert.ToDateTime(
                        fila["fecha_ingreso"])
                        .ToString("dd/MM/yyyy")
                    : "No registrada");

            if (fila.Table.Columns.Contains(
                    "id_estado_colaborador") &&
                fila["id_estado_colaborador"] != DBNull.Value)
            {
                int estado = Convert.ToInt32(
                    fila["id_estado_colaborador"]);

                lblDetalleEstadoLaboral.Text =
                    "Estado laboral: " +
                    (estado == 1 ? "Activo" : "Inactivo");
            }
            else
            {
                lblDetalleEstadoLaboral.Text =
                    "Estado laboral: No disponible";
            }
        }

        // Carga los datos de una cuenta existente.
        private void CargarUsuario()
        {
            if (idUsuario == ControllerLogin.IdUsuario)
            {
                throw new InvalidOperationException(
                    "No puedes modificar la cuenta con la " +
                    "que has iniciado sesión.");
            }

            DataTable tabla =
                ControllerUsuarios.ObtenerUsuario(idUsuario);

            if (tabla.Rows.Count == 0)
                throw new Exception("No se encontró el usuario.");

            DataRow usuario = tabla.Rows[0];

            idColaborador =
                usuario["id_colaborador"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(
                        usuario["id_colaborador"]);

            idRol = Convert.ToInt32(usuario["id_rol"]);

            idEstado = Convert.ToInt32(
                usuario["id_estado_usuario"]);

            txtUsuario.Text = Convert.ToString(
                usuario["nombre_usuario"]);

            if (idColaborador > 0)
            {
                DataTable colaboradores =
                    ControllerUsuarios
                        .ObtenerColaboradoresDisponibles(
                            "", idUsuario);

                DataRow colaborador =
                    colaboradores.AsEnumerable()
                        .FirstOrDefault(x =>
                            Convert.ToInt32(
                                x["id_colaborador"]) ==
                            idColaborador);

                MostrarColaborador(colaborador);
            }
        }

        // Genera una contraseña temporal.
        private void GenerarContrasena()
        {
            string contrasena =
                ControllerUsuarios.GenerarContrasena();

            txtContrasena.Text = contrasena;
            txtConfirmar.Text = contrasena;

            txtContrasena.UseSystemPasswordChar = true;
            txtConfirmar.UseSystemPasswordChar = true;
        }

        // Selecciona el rol y configura sus permisos.
        private void SeleccionarRol(
            int rol,
            bool aplicarPermisos = true)
        {
            idRol = rol;

            btnAdministrador.BackColor =
                rol == 1
                    ? Color.FromArgb(29, 29, 29)
                    : Color.White;

            btnAdministrador.ForeColor =
                rol == 1 ? Color.White : Color.Black;

            btnOperador.BackColor =
                rol == 2
                    ? Color.FromArgb(29, 29, 29)
                    : Color.White;

            btnOperador.ForeColor =
                rol == 2 ? Color.White : Color.Black;

            btnColaborador.BackColor = rol == 3 ? Color.FromArgb(29, 29, 29) : Color.White;
            btnColaborador.ForeColor = rol == 3 ? Color.White : Color.Black;

            lblRolInfo.Text =
                rol == 1
                    ? "El administrador tiene acceso a todos los permisos"
                    : rol == 3 ? "El colaborador solo accede a su propio perfil" : "El operador ingresa, actualiza y busca hojas de vida";

            foreach (var item in casillasPermisos)
            {
                bool permitido =
                    rol != 3 && (rol == 1 || permisosPorId[item.Key] == 0);

                item.Value.Enabled = permitido;

                if (!permitido)
                    item.Value.Checked = false;
            }

            if (aplicarPermisos)
                AplicarPermisosRol();

            ActualizarResumen();
        }

        // Restablece los permisos según el rol.
        private void AplicarPermisosRol()
        {
            try
            {
                cargando = true;

                DataTable tabla =
                    ControllerUsuarios.ObtenerPermisosRol(idRol);

                var permitidos = new HashSet<int>(
                    tabla.AsEnumerable()
                        .Select(x =>
                            Convert.ToInt32(x["id_permiso"])));

                foreach (var item in casillasPermisos)
                {
                    item.Value.Checked =
                        idRol != 3 && permitidos.Contains(item.Key);
                }

                cargando = false;
                ActualizarResumen();
            }
            catch (Exception ex)
            {
                cargando = false;
                MessageBox.Show(ex.Message);
            }
        }

        // Recupera los permisos asignados a un usuario.
        private void CargarPermisosUsuario()
        {
            DataTable tabla =
                ControllerUsuarios.ObtenerPermisosUsuario(
                    idUsuario);

            var permitidos = new HashSet<int>(
                tabla.AsEnumerable()
                    .Select(x =>
                        Convert.ToInt32(x["id_permiso"])));

            cargando = true;

            foreach (var item in casillasPermisos)
            {
                item.Value.Checked =
                    permitidos.Contains(item.Key);
            }

            cargando = false;
            ActualizarResumen();
        }

        // Marca o desmarca todos los permisos de un grupo.
        private void MarcarGrupo(string grupo, bool valor)
        {
            if (cargando)
                return;

            cargando = true;

            foreach (DataRow fila in permisosDisponibles.Rows)
            {
                if (!string.Equals(
                    Convert.ToString(fila["grupo"]),
                    grupo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int id = Convert.ToInt32(
                    fila["id_permiso"]);

                if (casillasPermisos.TryGetValue(
                        id, out CheckBox control) &&
                    control.Enabled)
                {
                    control.Checked = valor;
                }
            }

            cargando = false;
            ActualizarResumen();
        }

        // Actualiza el resumen de permisos seleccionados.
        private void ActualizarResumen()
        {
            if (cargando)
                return;

            int seleccionados =
                casillasPermisos.Values.Count(
                    x => x.Checked);

            lblPermisos.Text =
                "Permisos    " +
                seleccionados +
                " de " +
                casillasPermisos.Count +
                " seleccionados";

            ActualizarGrupo(
                "Colaboradores",
                chkGrupoColaboradores,
                lblConteoColaboradores);

            ActualizarGrupo(
                "Búsquedas",
                chkGrupoBusquedas,
                lblConteoBusquedas);

            ActualizarGrupo(
                "Sistema",
                chkGrupoSistema,
                lblSoloAdministrador);
        }

        // Actualiza el contador de un grupo de permisos.
        private void ActualizarGrupo(
            string grupo,
            CheckBox casilla,
            Label etiqueta)
        {
            var ids = permisosDisponibles.AsEnumerable()
                .Where(x =>
                    Convert.ToString(x["grupo"]) == grupo)
                .Select(x =>
                    Convert.ToInt32(x["id_permiso"]))
                .Where(x =>
                    casillasPermisos.ContainsKey(x))
                .ToList();

            int total = ids.Count(
                x => casillasPermisos[x].Checked);

            cargando = true;

            casilla.Checked =
                ids.Count > 0 && total == ids.Count;

            cargando = false;

            etiqueta.Text = total + " de " + ids.Count;
        }

        // Validaciones de campos en la vista; las reglas de seguridad
        // y consistencia deben permanecer protegidas también en el modelo.
        private bool ValidarFormulario()
        {
            if (!Validaciones.EsIdValido(ControllerLogin.IdUsuario))
                return MostrarError("Debes iniciar sesión para gestionar usuarios.");

            if (idUsuario > 0 && !Validaciones.PuedeAdministrarOtroUsuario(ControllerLogin.IdUsuario, idUsuario))
                return MostrarError("No puedes modificar tu propia cuenta.");

            if (!Validaciones.EsIdValido(idColaborador))
                return MostrarError("Selecciona un colaborador activo.", btnElegirColaborador);

            string usuario = (txtUsuario.Text ?? "").Trim();
            if (!Validaciones.EsNombreUsuarioValido(usuario))
                return MostrarError("El usuario debe tener de 3 a 40 caracteres. Solo se permiten letras, números y separadores internos: punto, guion o guion bajo.");

            if (!Validaciones.EsRolUsuarioValido(idRol))
                return MostrarError("Selecciona un rol válido.");

            if (!Validaciones.EsEstadoUsuarioValido(idEstado))
                return MostrarError("El estado seleccionado no es válido.");

            if (permisosDisponibles == null || permisosDisponibles.Rows.Count == 0 ||
                casillasPermisos.Count == 0)
                return MostrarError("No se pudieron cargar los permisos. Vuelve a abrir el formulario.");

            if (idRol == 3 && casillasPermisos.Any(x => x.Value.Checked))
                return MostrarError("El colaborador no puede recibir permisos administrativos.");

            if (casillasPermisos.Any(x => x.Value.Checked &&
                (!permisosPorId.ContainsKey(x.Key) ||
                 (idRol != 1 && permisosPorId[x.Key] == 1))))
                return MostrarError("Un operador no puede recibir permisos exclusivos del administrador.");

            if (idUsuario == 0)
            {
                string clave = txtContrasena.Text ?? "";
                if (!Validaciones.EsContrasenaSegura(clave))
                    return MostrarError("La contraseña temporal debe tener de 12 a 128 caracteres e incluir mayúsculas, minúsculas, números y símbolos.");

                if (!Validaciones.CoincidenContrasenas(clave, txtConfirmar.Text))
                    return MostrarError("Las contraseñas no coinciden.");
            }
            return true;
        }

        private bool MostrarError(string mensaje, Control control = null)
        {
            MessageBox.Show(mensaje, "Validación de Staffly",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (control != null && control.CanFocus) control.Focus();
            return false;
        }

        // Guarda la cuenta y envía el correo de bienvenida.
        private void Guardar()
        {
            if (!ValidarFormulario()) return;

            try
            {
                btnGuardar.Enabled = false;
                UseWaitCursor = true;

                var permisos = casillasPermisos
                    .Where(x => x.Value.Checked)
                    .Select(x => x.Key)
                    .ToList();

                int? creador =
                    ControllerLogin.IdUsuario > 0
                        ? (int?)ControllerLogin.IdUsuario
                        : null;

                int usuarioGuardado =
                    ControllerUsuarios.GuardarUsuario(
                        idUsuario,
                        idColaborador,
                        txtUsuario.Text.Trim(),
                        idUsuario == 0
                            ? txtContrasena.Text
                            : "",
                        idRol,
                        idEstado,
                        permisos,
                        creador);

                if (idUsuario == 0)
                {
                    try
                    {
                        // Envía las credenciales de la nueva cuenta.
                        ControllerUsuarios.EnviarBienvenida(
                            usuarioGuardado,
                            txtContrasena.Text);

                        MessageBox.Show(
                            "El usuario se registró exitosamente.\n\n" +
                            "Se envió un correo de bienvenida " +
                            "con sus credenciales de acceso.",
                            "Usuario creado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception errorCorreo)
                    {
                        MessageBox.Show(
                            "El usuario se creó correctamente, " +
                            "pero no fue posible enviar el " +
                            "correo de bienvenida.\n\n" +
                            errorCorreo.Message +
                            "\n\nLa cuenta ya existe. " +
                            "No vuelvas a guardarla.",
                            "Correo pendiente",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show(
                        "El usuario se actualizó correctamente.",
                        "Usuarios",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;

                if (!IsDisposed)
                    btnGuardar.Enabled = true;
            }
        }
    }
}
