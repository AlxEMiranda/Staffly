
using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    /// <summary>
    /// Formulario encargado del inicio de sesión.
    ///
    /// Responsabilidades:
    /// - Validar los campos de acceso.
    /// - Solicitar autenticación al controlador.
    /// - Mostrar los mensajes correspondientes.
    /// - Gestionar el cambio obligatorio de contraseña.
    /// - Abrir el contenedor principal.
    /// - Permitir recuperar las credenciales.
    ///
    /// No realiza consultas directas a SQL Server.
    /// </summary>
    public partial class FrmLogin : Form
    {
        // ==========================================
        // ESTADOS DEL FORMULARIO
        // ==========================================

        // Impide ejecutar varios intentos de inicio
        // de sesión simultáneamente.
        private bool _iniciandoSesion = false;

        // Indica que el contenedor principal
        // se encuentra abierto.
        private bool _contenedorAbierto = false;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmLogin()
        {
            InitializeComponent();

            // Centrar el formulario en la pantalla.
            StartPosition = FormStartPosition.CenterScreen;

            // Ocultar inicialmente la contraseña.
            txtContrasena.UseSystemPasswordChar = true;

            chkMostrarContrasena.Checked = false;

            // Configurar eventos del formulario.
            Shown += FrmLogin_Shown;
        }

        // ==========================================
        // MOSTRAR FORMULARIO
        // ==========================================

        private void FrmLogin_Shown(
            object sender,
            EventArgs e)
        {
            // Colocar el cursor en el usuario.
            txtUsuario.Focus();
        }

        // ==========================================
        // VALIDAR CAMPOS
        // ==========================================

        private bool ValidarCampos()
        {
            // Comprobar el nombre de usuario.
            if (Validaciones.EsVacioOBlanco(
                txtUsuario.Text))
            {
                MessageBox.Show(
                    this,
                    "Debe ingresar su nombre de usuario.",
                    "Campos requeridos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsuario.Focus();

                return false;
            }

            // Comprobar la contraseña.
            if (Validaciones.EsVacioOBlanco(
                txtContrasena.Text))
            {
                MessageBox.Show(
                    this,
                    "Debe ingresar su contraseña.",
                    "Campos requeridos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtContrasena.Focus();

                return false;
            }

            return true;
        }

        // ==========================================
        // INICIAR SESIÓN
        // ==========================================

        private void IniciarSesion()
        {
            // Evitar intentos duplicados.
            if (_iniciandoSesion || _contenedorAbierto)
            {
                return;
            }

            // Validar antes de consultar la BD.
            if (!ValidarCampos())
            {
                return;
            }

            // Marcar que se está autenticando.
            _iniciandoSesion = true;

            // Deshabilitar el botón temporalmente.
            btnIngresar.Enabled = false;

            // Mostrar cursor de espera.
            Cursor = Cursors.WaitCursor;

            try
            {
                // Enviar las credenciales al controlador.
                int resultado =
                    ControllerLogin.IniciarSesion(
                        txtUsuario.Text.Trim(),
                        txtContrasena.Text
                    );

                // Procesar el resultado.
                switch (resultado)
                {
                    // ==============================
                    // ERROR DE CONEXIÓN
                    // ==============================

                    case -4:

                        MessageBox.Show(
                            this,
                            "No fue posible consultar " +
                            "la base de datos.\n\n" +
                            "Verifique la conexión con SQL Server.",
                            "Error de conexión",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        break;

                    // ==============================
                    // BLOQUEO ADMINISTRATIVO
                    // ==============================

                    case -5:

                        MessageBox.Show(
                            this,
                            "Su cuenta fue bloqueada " +
                            "por el administrador.\n\n" +
                            "Contacte al administrador " +
                            "del sistema.",
                            "Cuenta bloqueada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        txtContrasena.Clear();

                        break;

                    // ==============================
                    // BLOQUEO TEMPORAL
                    // ==============================

                    case -3:

                        txtContrasena.Clear();

                        // Mostrar información del bloqueo.
                        using (FrmBloqueoTemporal frm =
                            new FrmBloqueoTemporal(
                                txtUsuario.Text.Trim()))
                        {
                            frm.ShowDialog(this);
                        }

                        txtContrasena.Focus();

                        break;

                    // ==============================
                    // CUENTA INACTIVA
                    // ==============================

                    case -2:

                        MessageBox.Show(
                            this,
                            "Su cuenta se encuentra inactiva.\n\n" +
                            "Contacte al administrador.",
                            "Cuenta inactiva",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        txtContrasena.Clear();

                        break;

                    // ==============================
                    // CREDENCIALES INCORRECTAS
                    // ==============================

                    case -1:
                    case -6:

                        MessageBox.Show(
                            this,
                            "Usuario o contraseña incorrectos.",
                            "Acceso denegado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        txtContrasena.Clear();

                        txtContrasena.Focus();

                        break;

                    // ==============================
                    // AUTENTICACIÓN CORRECTA
                    // ==============================

                    case 0:

                        // Continuar con el ingreso.
                        ProcesarInicioExitoso();

                        break;

                    // ==============================
                    // RESULTADO DESCONOCIDO
                    // ==============================

                    default:

                        MessageBox.Show(
                            this,
                            "No fue posible iniciar sesión.",
                            "Staffly",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        break;
                }
            }
            catch (Exception ex)
            {
                // Mostrar errores inesperados
                // únicamente desde la Vista.
                MessageBox.Show(
                    this,
                    "Ocurrió un error inesperado:\n\n" +
                    ex.Message,
                    "Staffly - Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // Restaurar el estado visual.
                Cursor = Cursors.Default;

                _iniciandoSesion = false;

                if (!IsDisposed && !Disposing)
                {
                    btnIngresar.Enabled = true;
                }
            }
        }

        // ==========================================
        // PROCESAR INICIO EXITOSO
        // ==========================================

        private void ProcesarInicioExitoso()
        {
            // Comprobar si el usuario debe
            // cambiar su contraseña temporal.
            if (ControllerLogin.DebeCambiarClave)
            {
                // Ocultar el login mientras
                // se solicita el cambio.
                Hide();

                DialogResult resultadoCambio;

                try
                {
                    using (FrmReestablecerCredenciales frm =
                        new FrmReestablecerCredenciales())
                    {
                        // Abrir el formulario modal.
                        resultadoCambio = frm.ShowDialog(this);
                    }
                }
                catch
                {
                    // Limpiar la sesión si falla
                    // la apertura del formulario.
                    ControllerLogin.CerrarSesion();

                    MostrarLogin();

                    throw;
                }

                // Si no se completó el cambio,
                // impedir el acceso al contenedor.
                if (resultadoCambio != DialogResult.OK)
                {
                    ControllerLogin.CerrarSesion();

                    MostrarLogin();

                    return;
                }
            }

            // Mostrar bienvenida después de
            // completar cualquier cambio obligatorio.
            MessageBox.Show(
                this,
                "¡Bienvenido a Staffly, " +
                ControllerLogin.NombreUsuario + "!",
                "Inicio de sesión exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Abrir el contenedor principal.
            AbrirContenedor();
        }

        // ==========================================
        // ABRIR CONTENEDOR
        // ==========================================

        private void AbrirContenedor()
        {
            // Evitar abrir varios contenedores.
            if (_contenedorAbierto)
            {
                return;
            }

            FrmContenedor frmMenu = null;

            try
            {
                // Crear el contenedor.
                frmMenu = new FrmContenedor();

                // Registrar el cierre antes de mostrarlo.
                frmMenu.FormClosed +=
                    FrmContenedor_FormClosed;

                // Marcar el estado.
                _contenedorAbierto = true;

                // Mostrar la ventana principal.
                frmMenu.Show();

                // Ocultar el login.
                Hide();

                // Borrar la contraseña de la interfaz.
                txtContrasena.Clear();
            }
            catch
            {
                // Restaurar el estado si falla
                // la apertura del contenedor.
                _contenedorAbierto = false;

                if (frmMenu != null)
                {
                    frmMenu.FormClosed -=
                        FrmContenedor_FormClosed;

                    frmMenu.Dispose();
                }

                ControllerLogin.CerrarSesion();

                MostrarLogin();

                throw;
            }
        }

        // ==========================================
        // CIERRE DEL CONTENEDOR
        // ==========================================

        private void FrmContenedor_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            // El contenedor ya no está abierto.
            _contenedorAbierto = false;

            // Si la aplicación está terminando,
            // no intentar mostrar nuevamente el login.
            if (IsDisposed || Disposing)
            {
                return;
            }

            // Si la sesión se cerró correctamente,
            // el usuario puede volver al login.
            if (ControllerLogin.IdUsuario == 0)
            {
                MostrarLogin();
            }
        }

        // ==========================================
        // RESTAURAR LOGIN
        // ==========================================

        private void MostrarLogin()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            // Eliminar la contraseña anterior.
            txtContrasena.Clear();

            // Ocultar nuevamente la contraseña.
            chkMostrarContrasena.Checked = false;

            txtContrasena.UseSystemPasswordChar = true;

            // Mostrar el formulario.
            Show();

            BringToFront();

            Activate();

            // Colocar el cursor en el usuario.
            txtUsuario.Focus();
        }

        // ==========================================
        // RECUPERAR CONTRASEÑA
        // ==========================================


        private void lblOlvidasteContrasena_Click(
            object sender,
            EventArgs e)
        {
            // Ocultar el Login original.
            Hide();

            FrmRecuperarCorreo frmRecuperar =
                new FrmRecuperarCorreo();

            // Al cerrar la recuperación,
            // volver a mostrar el mismo Login.
            frmRecuperar.FormClosed += (s, args) =>
            {
                if (!IsDisposed && !Disposing)
                {
                    txtContrasena.Clear();

                    Show();
                    BringToFront();
                    Activate();

                    txtUsuario.Focus();
                }
            };

            frmRecuperar.Show();
        }



        // ==========================================
        // MOSTRAR CONTRASEÑA
        // ==========================================

        private void chkMostrarContrasena_CheckedChanged(
            object sender,
            EventArgs e)
        {
            // Mostrar u ocultar los caracteres.
            txtContrasena.UseSystemPasswordChar =
                !chkMostrarContrasena.Checked;
        }

        // ==========================================
        // BOTÓN INGRESAR
        // ==========================================

        private void btnIngresar_Click(
            object sender,
            EventArgs e)
        {
            IniciarSesion();
        }

        // ==========================================
        // ENTER EN USUARIO
        // ==========================================

        private void txtUsuario_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                // Pasar al campo contraseña.
                txtContrasena.Focus();
            }
        }

        // ==========================================
        // ENTER EN CONTRASEÑA
        // ==========================================

        private void txtContrasena_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                // Intentar iniciar sesión.
                IniciarSesion();
            }
        }
    }
}
