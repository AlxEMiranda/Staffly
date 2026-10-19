using Staffly;
using Staffly.Componentes;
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
    public partial class FrmContenedor : Form
    {
        // Campos privados de la clase en camelCase
        private Form? formActual;
        private FrmDashboard? frmDashboard;
        private FrmColaboradores? frmColaboradores;

        // Componente de sincronización para la animación de alta fluidez
        private System.Windows.Forms.Timer timerTransicion = null!;

        // Variables de control físico del movimiento en camelCase
        private const int posicionInicialY = 40; // Pixeles abajo donde inicia el formulario hijo
        private const double factorSuavizado = 0.25; // Entre más bajo sea, más suave y lento frena

        public FrmContenedor()
        {
            InitializeComponent();
            ConfigurarTemporizador();

            customHeaderBar1.SelectedIndexChanged += CustomHeaderBar1_SelectedIndexChanged;

            // Enlazar el evento Resize del panel para mantener el diseño responsivo de forma nativa sin usar Dock
            panelContenido.Resize += PanelContenido_Resize;

            frmDashboard = new FrmDashboard();
            PrepararFormulario(frmDashboard);

            // El primer formulario se muestra fijo para que no anime de golpe al abrir el sistema
            formActual = frmDashboard;
            frmDashboard.Size = panelContenido.Size;
            frmDashboard.Location = new Point(0, 0);
            frmDashboard.Show();
            frmDashboard.BringToFront();

            customHeaderBar1.SelectedIndex = 0;
        }

        private void ConfigurarTemporizador()
        {
            timerTransicion = new System.Windows.Forms.Timer();
            timerTransicion.Interval = 10; // Frecuencia ultra-rápida para simular 60fps estables
            timerTransicion.Tick += EjecutarTransicionSuave;
        }

        private void PrepararFormulario(Form formHijo)
        {
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.None; // Estrictamente en None para que nunca se congele su posición
            formHijo.Size = panelContenido.Size;
            formHijo.Visible = false;

            // Activar doble búfer de forma nativa para mitigar parpadeos de controles internos
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                           ?.SetValue(formHijo, true, null);

            panelContenido.Controls.Add(formHijo);
        }

        private void MostrarFormulario(Form formHijo)
        {
            if (formActual == formHijo && formActual.Top == 0) return;

            // Forzar la detención de la animación previa de inmediato
            timerTransicion.Stop();

            // Ocultar todos los formularios hijos del panel para limpiar el contenedor de inmediato
            foreach (Control control in panelContenido.Controls)
            {
                if (control is Form frm)
                {
                    frm.Hide();
                }
            }

            formActual = formHijo;
            formActual.Size = panelContenido.Size;

            // REINICIO CLAVE: Forzar la posición abajo SIEMPRE, eliminando cualquier rastro de la última animación
            formActual.Location = new Point(0, posicionInicialY);

            formActual.Show();
            formActual.BringToFront();

            // Arrancar de nuevo la animación limpia
            timerTransicion.Start();
        }

        private void EjecutarTransicionSuave(object? sender, EventArgs e)
        {
            if (formActual == null)
            {
                timerTransicion.Stop();
                return;
            }

            // Fórmula de amortiguación (Easing)
            int distanciaRestante = formActual.Top;

            if (distanciaRestante > 0)
            {
                int pasoMover = (int)Math.Ceiling(distanciaRestante * factorSuavizado);
                formActual.Top -= pasoMover;
            }
            else
            {
                // Al llegar al tope estabilizamos la posición exacta
                formActual.Top = 0;
                timerTransicion.Stop();
            }
        }

        // Manejador del evento Resize para garantizar el diseño responsivo sin congelar las animaciones con Dock.Fill
        private void PanelContenido_Resize(object? sender, EventArgs e)
        {
            if (formActual != null)
            {
                formActual.Size = panelContenido.Size;

                // Si la animación no está corriendo, aseguramos que el formulario mantenga su posición correcta
                if (!timerTransicion.Enabled)
                {
                    formActual.Location = new Point(0, 0);
                }
            }
        }

        private void CustomHeaderBar1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (customHeaderBar1.SelectedIndex < 0) return;

            switch (customHeaderBar1.Items[customHeaderBar1.SelectedIndex])
            {
                case "Inicio":
                    if (frmDashboard == null || frmDashboard.IsDisposed)
                    {
                        frmDashboard = new FrmDashboard();
                        PrepararFormulario(frmDashboard);
                    }
                    MostrarFormulario(frmDashboard);
                    break;

                case "Colaboradores":
                    if (frmColaboradores == null || frmColaboradores.IsDisposed)
                    {
                        frmColaboradores = new FrmColaboradores();
                        PrepararFormulario(frmColaboradores);
                    }
                    MostrarFormulario(frmColaboradores);
                    break;
            }
        }
    }
}