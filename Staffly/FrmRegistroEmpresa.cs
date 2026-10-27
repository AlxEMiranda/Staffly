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
    public partial class FrmRegistroEmpresa : Form
    {
        // Campo privado para la navegación al siguiente paso del asistente
        private FrmPrimerUsuario frmSiguiente;

        public FrmRegistroEmpresa()
        {
            InitializeComponent();

            // Inicializa el siguiente formulario
            this.frmSiguiente = new FrmPrimerUsuario();
        }

        /// Asigna los valores de la interfaz a las propiedades del controlador.
        /// </summary>
        private void ConfigurarEmpresa()
        {
            ControllerRegistroEmpresa.NombreEmpresa = txtNombreEmpresa.Text.Trim();
            ControllerRegistroEmpresa.NIT = txtNIT.Text.Trim();
            ControllerRegistroEmpresa.NRC = txtNRC.Text.Trim();
            ControllerRegistroEmpresa.Correo = txtCorreo.Text.Trim();
            ControllerRegistroEmpresa.Telefono = txtTelefono.Text.Trim();
            ControllerRegistroEmpresa.Direccion = txtDireccion.Text.Trim();
        }

        /// <summary>
        /// Limpia todos los campos de texto del formulario.
        /// </summary>
        public void LimpiarCampos()
        {
            txtNombreEmpresa.Clear();
            txtNIT.Clear();
            txtNRC.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }

        /// Método principal que valida los datos y ejecuta el registro.
        private void GuardarEmpresa()
        {
            // 1. VALIDACIÓN DE CAMPOS VACÍOS (Usando la clase de utilidades)
            if (Validaciones.EsVacioOBlanco(txtNombreEmpresa.Text) ||
                Validaciones.EsVacioOBlanco(txtNIT.Text) ||
                Validaciones.EsVacioOBlanco(txtNRC.Text) ||
                Validaciones.EsVacioOBlanco(txtCorreo.Text) ||
                Validaciones.EsVacioOBlanco(txtTelefono.Text) ||
                Validaciones.EsVacioOBlanco(txtDireccion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detiene la ejecución
            }

            // 2. VALIDACIÓN DE FORMATOS ESPECÍFICOS
            if (!Validaciones.SoloLetras(txtNombreEmpresa.Text))
            {
                MessageBox.Show("El nombre de la empresa solo puede contener letras y espacios.",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombreEmpresa.Focus();
                return;
            }

            if (!Validaciones.SoloNumeros(txtNIT.Text))
            {
                MessageBox.Show("El NIT solo puede contener números.",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNIT.Focus();
                return;
            }

            if (!Validaciones.SoloNumeros(txtNRC.Text))
            {
                MessageBox.Show("El NRC solo puede contener números.",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNRC.Focus();
                return;
            }

            if (!Validaciones.EsCorreoValido(txtCorreo.Text))
            {
                MessageBox.Show("El formato del correo electrónico no es válido (ej: usuario@dominio.com).",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCorreo.Focus();
                return;
            }

            if (!Validaciones.EsTelefonoValido(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono contiene caracteres no permitidos.",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelefono.Focus();
                return;
            }

            // 3. EJECUCIÓN DEL REGISTRO
            try
            {
                // Prepara los datos en el controlador
                ConfigurarEmpresa();

                // Llama al controlador para que gestione la conexión y el modelo
                bool resultado = ControllerRegistroEmpresa.RegistrarEmpresa();

                if (resultado)
                {
                    MessageBox.Show("Empresa registrada exitosamente.\nRedirigiendo al registro de empleado...",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarCampos();
                    this.Close(); // Cierra este formulario
                    frmSiguiente.Show(); // Abre el siguiente
                }
                else
                {
                    MessageBox.Show("Error al registrar la empresa.\nVerifique que no exista ya o que la conexión sea correcta.",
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
            GuardarEmpresa();
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            // Cierra este formulario. 
            this.Close();
            FrmConexion frmConexion = new FrmConexion();
            frmConexion.Show();
        }

        private void txtNombreEmpresa_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite letras, espacios y teclas de control (como Borrar)
            if (!Validaciones.SoloLetras(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void txtNIT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Validaciones.SoloNumeros(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNRC_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!Validaciones.SoloNumeros(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite números, espacios, guiones, paréntesis, el símbolo + y teclas de control
            if (!Validaciones.EsTelefonoValido(e.KeyChar.ToString()) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
