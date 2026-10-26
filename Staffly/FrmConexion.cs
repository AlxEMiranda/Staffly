using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient; // Necesario para probar la conexión
using Controlador;
using Staffly.Utilidades;
namespace Staffly
{
    public partial class FrmConexion : Form
    {
        // Campo privado para almacenar la instancia del siguiente formulario
        private FrmRegistroEmpresa frmSiguiente;

        public FrmConexion()
        {
            InitializeComponent();

            // Inicializa el campo privado
            this.frmSiguiente = new FrmRegistroEmpresa();

            // Centra el formulario en la pantalla
            this.StartPosition = FormStartPosition.CenterScreen;

            // Carga los datos guardados previamente, si existen
            DeserializarCampos();
        }

        // Método que valida los campos y los asigna al controlador de configuración
        public void ConfigServer()
        {
            ControllerConfiguracion.Ip = txtIp.Text;
            ControllerConfiguracion.Port = txtPort.Text;
            ControllerConfiguracion.Database = txtDatabase.Text;
            ControllerConfiguracion.User = txtUser.Text;
            ControllerConfiguracion.Password = txtClave.Text;
        }

        // Método que guarda los datos de los campos de texto en archivos serializados
        public void SerializarCampos()
        {
            Serializar.SerializarObjeto("ConfigIp.Dat", txtIp.Text);
            Serializar.SerializarObjeto("ConfigPort.Dat", txtPort.Text);
            Serializar.SerializarObjeto("ConfigDatabase.Dat", txtDatabase.Text);
            Serializar.SerializarObjeto("ConfigUser.Dat", txtUser.Text);
            Serializar.SerializarObjeto("ConfigClave.Dat", txtClave.Text);
        }

        // Método que lee los archivos serializados y rellena los campos de texto
        public void DeserializarCampos()
        {
            string ip = Serializar.DeserializarObjeto<string>("ConfigIp.Dat");
            string port = Serializar.DeserializarObjeto<string>("ConfigPort.Dat");
            string db = Serializar.DeserializarObjeto<string>("ConfigDatabase.Dat");
            string user = Serializar.DeserializarObjeto<string>("ConfigUser.Dat");
            string password = Serializar.DeserializarObjeto<string>("ConfigClave.Dat");

            // El operador ?? asigna una cadena vacía si el valor deserializado es nulo
            txtIp.Text = ip ?? "";
            txtUser.Text = user ?? "";
            txtPort.Text = port ?? "";
            txtClave.Text = password ?? "";
            txtDatabase.Text = db ?? "";
        }

        // Evento principal del botón Continuar
        private void btnContinuar_Click(object sender, EventArgs e)
        {
            // 1. VALIDAR: Verifica si los campos obligatorios están vacíos
            if (string.IsNullOrWhiteSpace(txtIp.Text) ||
                string.IsNullOrWhiteSpace(txtDatabase.Text) ||
                string.IsNullOrWhiteSpace(txtPort.Text) ||
                string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("Existen campos vacíos los cuales impiden el envío de argumentos.",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detiene la ejecución aquí, no avanza
            }

            try
            {
                // 2. GUARDAR: Asigna los datos al controlador y los serializa en disco
                ConfigServer();
                SerializarCampos();

                // 3. PROBAR CONEXIÓN: Intenta conectar a la base de datos
                // El 'using' asegura que la conexión se cierre y libere recursos automáticamente
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion != null)
                    {
                        // ✅ CONEXIÓN EXITOSA
                        MessageBox.Show("Conexión a la base de datos establecida exitosamente.\nRedirigiendo al siguiente paso...",
                                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cierra este formulario y muestra el siguiente
                        this.Close();
                        frmSiguiente.Show();
                    }
                    else
                    {
                        // ❌ CONEXIÓN FALLIDA
                        MessageBox.Show("Error E001: No se pudo establecer la conexión con la base de datos.\n\nVerifique que la IP, el puerto, el nombre de la base de datos y las credenciales sean correctos.",
                                        "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        // No hacemos nada más. El usuario se queda en este formulario para corregir los datos.
                    }
                }
            }
            catch (Exception ex)
            {
                // Muestra mensaje de error en caso de una excepción inesperada
                MessageBox.Show($"Error inesperado al procesar la conexión: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}