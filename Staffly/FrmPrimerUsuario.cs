using Controlador;
using Staffly.Utilidades;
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
    public partial class FrmPrimerUsuario : Form
    {
        // Campo privado para almacenar la contraseña generada
        private string contrasenaTemporalGenerada;
        public FrmPrimerUsuario()
        {
            InitializeComponent();
            // Generar contraseña segura automáticamente al cargar el formulario
            GenerarNuevaContrasena();
        }

        /// <summary>
        /// Genera una nueva contraseña segura y la muestra en el formulario
        /// </summary>
        private void GenerarNuevaContrasena()
        {
            // Genera una contraseña de 12 caracteres con mayúsculas, minúsculas, números y símbolos
            contrasenaTemporalGenerada = Validaciones.GenerarContrasenaSegura(12);

            // Asigna la contraseña al campo de texto y lo establece como solo lectura
            txtContrasenaTemporal.Text = contrasenaTemporalGenerada;
            txtContrasenaTemporal.ReadOnly = true;
        }

        /// <summary>
        /// Valida los datos y ejecuta el registro del usuario administrador
        /// </summary>
        private void RegistrarUsuarioAdministrador()
        {
            // 1. VALIDACIÓN DE CAMPOS VACÍOS
            if (Validaciones.EsVacioOBlanco(txtNombreCompleto.Text) ||
                Validaciones.EsVacioOBlanco(txtCorreo.Text) ||
                Validaciones.EsVacioOBlanco(txtUsuario.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. VALIDACIÓN DE FORMATO DE CORREO
            if (!Validaciones.EsCorreoValido(txtCorreo.Text))
            {
                MessageBox.Show("El formato del correo electrónico no es válido (ej: usuario@dominio.com).",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCorreo.Focus();
                return;
            }

            // 3. VALIDACIÓN DE FORMATO DE USUARIO (Solo letras y números)
            if (!Validaciones.SoloLetrasYNumeros(txtUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario solo puede contener letras y números (sin espacios ni caracteres especiales).",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsuario.Focus();
                return;
            }

            // 4. EJECUCIÓN DEL REGISTRO
            try
            {
                // Asignar datos al controlador
                ControllerRegistroUsuario.Nombre = txtNombreCompleto.Text.Trim();
                ControllerRegistroUsuario.Correo = txtCorreo.Text.Trim();
                ControllerRegistroUsuario.NombreUsuario = txtUsuario.Text.Trim();
                ControllerRegistroUsuario.ContrasenaTemporal = contrasenaTemporalGenerada;
                ControllerRegistroUsuario.IdRol = 1; // 1 = Administrador

                // Llamar al controlador para que gestione la conexión y el modelo
                bool resultado = ControllerRegistroUsuario.RegistrarUsuario();

                if (resultado)
                {
                    // ✅ MENSAJE FINAL DE CONFIGURACIÓN COMPLETADA
                    MessageBox.Show("¡CONFIGURACIÓN INICIAL COMPLETADA EXITOSAMENTE!\n\n" +
                                    "CONTRASEÑA TEMPORAL DEL ADMINISTRADOR:\n" + contrasenaTemporalGenerada + "\n\n" +
                                    "Guarde esta contraseña en un lugar seguro.\n" +
                                    "El sistema ahora lo redirigirá a la pantalla de inicio de sesión.",
                                    "Configuración Finalizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ ABRIR EL FORMULARIO DE LOGIN
                    // Asegúrate de que tu formulario de login se llame exactamente "FrmLogin" 
                    // y esté en el mismo namespace (Staffly). Si está en otro, agrega el using correspondiente.
                    FrmLogin frmLogin = new FrmLogin();
                    frmLogin.Show();

                    // ✅ CERRAR EL ASISTENTE DE PRIMER USO
                    // Al cerrar este formulario, se termina el flujo del asistente.
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al registrar el usuario.\nVerifique que el nombre de usuario o el correo no existan ya en la base de datos.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            RegistrarUsuarioAdministrador();
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtContrasenaTemporal.Text))
            {
                Clipboard.SetText(txtContrasenaTemporal.Text);
                MessageBox.Show("Contraseña copiada al portapapeles correctamente.",
                                "Copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtNombreCompleto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite letras, espacios y teclas de control (como Borrar)
            if (!Validaciones.SoloLetras(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo letras y números, más teclas de control
            if (!Validaciones.SoloLetrasYNumeros(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }
    }
}
