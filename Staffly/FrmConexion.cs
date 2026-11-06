using Controlador;
using Staffly.Utilidades;
using System;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmConexion : Form
    {
        private FrmRegistroEmpresa frmSiguiente;

        public FrmConexion()
        {
            InitializeComponent();
            this.frmSiguiente = new FrmRegistroEmpresa();
            this.StartPosition = FormStartPosition.CenterScreen;
            DeserializarCampos();
        }

        public void ConfigServer()
        {
            // Usamos el método unificado Cargar
            ControllerConfiguracion.Cargar(
                txtIp.Text.Trim(),
                txtPort.Text.Trim(),
                txtDatabase.Text.Trim(),
                txtUser.Text.Trim(),
                txtClave.Text.Trim()
            );
        }

        public void SerializarCampos()
        {
            Serializar.SerializarObjeto("ConfigIp.Dat", txtIp.Text);
            Serializar.SerializarObjeto("ConfigPort.Dat", txtPort.Text);
            Serializar.SerializarObjeto("ConfigDatabase.Dat", txtDatabase.Text);
            Serializar.SerializarObjeto("ConfigUser.Dat", txtUser.Text);

            // La contraseña se guarda cifrada con DPAPI
            Serializar.SerializarProtegido("ConfigClave.Dat", txtClave.Text);
        }

        public void DeserializarCampos()
        {
            string ip = Serializar.DeserializarObjeto<string>("ConfigIp.Dat");
            string port = Serializar.DeserializarObjeto<string>("ConfigPort.Dat");
            string db = Serializar.DeserializarObjeto<string>("ConfigDatabase.Dat");
            string user = Serializar.DeserializarObjeto<string>("ConfigUser.Dat");

            // Primero intenta leer el formato cifrado; si no, el antiguo en texto plano
            string password = Serializar.DeserializarProtegido<string>("ConfigClave.Dat")
                              ?? Serializar.DeserializarObjeto<string>("ConfigClave.Dat");

            txtIp.Text = ip ?? "";
            txtUser.Text = user ?? "";
            txtPort.Text = port ?? "";
            txtClave.Text = password ?? "";
            txtDatabase.Text = db ?? "";
        }
        private void btnContinuar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIp.Text) ||
                string.IsNullOrWhiteSpace(txtDatabase.Text) ||
                string.IsNullOrWhiteSpace(txtPort.Text) ||
                string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("Existen campos vacíos los cuales impiden el envío de argumentos.",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Guardar configuración en memoria y disco
                ConfigServer();
                SerializarCampos();

                // 2. Probar conexión A TRAVÉS DEL CONTROLADOR
                // Ya no accedemos directamente al Modelo
                if (ControllerConfiguracion.ProbarConexion())
                {
                    MessageBox.Show("Conexión a la base de datos establecida exitosamente.\nRedirigiendo al siguiente paso...",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                    frmSiguiente.Show();
                }
                else
                {
                    MessageBox.Show("Error E001: No se pudo establecer la conexión con la base de datos.\n\nVerifique que la IP, el puerto, el nombre de la base de datos y las credenciales sean correctos.",
                                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al procesar la conexión: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}