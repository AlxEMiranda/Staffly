
using Controlador;
using System;
using System.Data;
using System.Windows.Forms;

namespace Staffly
{
    public sealed partial class FrmCatalogos : Form
    {
        private readonly int[] ids = new int[4];

        private DataGridView[] tablas;
        private TextBox[] buscadores;
        private DataTable[] datos = new DataTable[4];
        private TextBox[] nombres;
        private Button[] guardar;

        private readonly string[] tipos =
        {
            "Departamentos",
            "Cargos",
            "Habilidades",
            "Competencias"
        };

        public FrmCatalogos()
        {
            InitializeComponent();

            tablas = new[]
            {
                tabla0, tabla1, tabla2, tabla3
            };

            buscadores = new[]
            {
                txtBuscar0, txtBuscar1, txtBuscar2, txtBuscar3
            };

            nombres = new[]
            {
                txtNombre0, txtNombre1, txtNombre2, txtNombre3
            };

            guardar = new[]
            {
                btnGuardar0, btnGuardar1,
                btnGuardar2, btnGuardar3
            };

            for (int i = 0; i < 4; i++)
            {
                int indice = i;

                tablas[i].CellClick +=
                    (s, e) => Seleccionar(indice);

                buscadores[i].TextChanged +=
                    (s, e) => Filtrar(indice);

                nombres[i].KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.SuppressKeyPress = true;
                        Guardar(indice);
                    }
                };
            }

            btnNuevo0.Click += (s, e) => Limpiar(0);
            btnNuevo1.Click += (s, e) => Limpiar(1);
            btnNuevo2.Click += (s, e) => Limpiar(2);
            btnNuevo3.Click += (s, e) => Limpiar(3);

            btnGuardar0.Click += (s, e) => Guardar(0);
            btnGuardar1.Click += (s, e) => Guardar(1);
            btnGuardar2.Click += (s, e) => Guardar(2);
            btnGuardar3.Click += (s, e) => Guardar(3);

            btnEliminar0.Click += (s, e) => Eliminar(0);
            btnEliminar1.Click += (s, e) => Eliminar(1);
            btnEliminar2.Click += (s, e) => Eliminar(2);
            btnEliminar3.Click += (s, e) => Eliminar(3);

            btnActualizar.Click += (s, e) => CargarTodo();

            Load += (s, e) =>
            {
                if (!DesignMode)
                    CargarTodo();
            };
        }

        // ==========================================
        // LIMPIAR SELECCION VISUAL DE LAS TABLAS
        // ==========================================

        private void QuitarSeleccion(int i)
        {
            if (tablas == null || tablas[i] == null)
                return;

            tablas[i].ClearSelection();
            tablas[i].CurrentCell = null;
        }

        private void QuitarTodasLasSelecciones()
        {
            for (int i = 0; i < 4; i++)
            {
                QuitarSeleccion(i);
            }
        }

        // ==========================================
        // AL MOSTRAR EL FORMULARIO
        // ==========================================

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (DesignMode)
                return;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || Disposing)
                    return;

                QuitarTodasLasSelecciones();
            }));
        }

        // ==========================================
        // CARGAR TODOS LOS CATALOGOS
        // ==========================================

        private void CargarTodo()
        {
            for (int i = 0; i < 4; i++)
            {
                Cargar(i);
            }

            QuitarTodasLasSelecciones();
        }

        // ==========================================
        // CARGAR UN CATALOGO
        // ==========================================

        private void Cargar(int i)
        {
            try
            {
                ids[i] = 0;

                nombres[i].Clear();

                guardar[i].Text = "Guardar";

                datos[i] =
                    ControllerCatalogos.Listar(tipos[i]);

                tablas[i].DataSource = datos[i];

                Filtrar(i);

                if (tablas[i].Columns.Contains("Id"))
                {
                    tablas[i].Columns["Id"].Visible = false;
                }

                QuitarSeleccion(i);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        // ==========================================
        // BUSCAR REGISTROS
        // ==========================================

        private void Filtrar(int i)
        {
            if (datos[i] == null)
                return;

            try
            {
                string texto = buscadores[i].Text.Trim();

                string patron = texto
                    .Replace("[", "[[]")
                    .Replace("]", "[]]")
                    .Replace("%", "[%]")
                    .Replace("*", "[*]")
                    .Replace("'", "''");

                datos[i].DefaultView.RowFilter =
                    string.IsNullOrEmpty(patron)
                    ? string.Empty
                    : "Convert([Nombre], 'System.String') LIKE '%"
                      + patron + "%'";

                ids[i] = 0;

                nombres[i].Clear();

                guardar[i].Text = "Guardar";

                QuitarSeleccion(i);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        // ==========================================
        // NUEVO REGISTRO
        // ==========================================

        private void Limpiar(int i)
        {
            ids[i] = 0;

            nombres[i].Clear();

            guardar[i].Text = "Guardar";

            QuitarSeleccion(i);

            nombres[i].Focus();
        }

        // ==========================================
        // SELECCIONAR REGISTRO
        // ==========================================

        private void Seleccionar(int i)
        {
            DataGridView tabla = tablas[i];

            if (tabla.CurrentRow == null)
                return;

            if (tabla.CurrentRow.DataBoundItem == null)
                return;

            DataGridViewRow fila = tabla.CurrentRow;

            if (fila.Cells["Id"].Value == null)
                return;

            ids[i] =
                Convert.ToInt32(fila.Cells["Id"].Value);

            nombres[i].Text =
                Convert.ToString(fila.Cells["Nombre"].Value)
                ?? "";

            guardar[i].Text = "Actualizar";
        }

        // ==========================================
        // GUARDAR O ACTUALIZAR
        // ==========================================

        private void Guardar(int i)
        {
            if (string.IsNullOrWhiteSpace(nombres[i].Text))
            {
                MessageBox.Show(
                    this,
                    "Escriba un nombre para el catálogo.",
                    "Staffly",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                nombres[i].Focus();
                return;
            }

            try
            {
                ControllerCatalogos.Guardar(
                    tipos[i],
                    ids[i],
                    nombres[i].Text
                );

                MessageBox.Show(
                    this,
                    "Registro guardado correctamente.",
                    "Staffly",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Cargar(i);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        // ==========================================
        // ELIMINAR REGISTRO
        // ==========================================

        private void Eliminar(int i)
        {
            if (ids[i] <= 0)
            {
                MessageBox.Show(
                    this,
                    "Seleccione un registro para eliminar.",
                    "Staffly",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                this,
                "¿Eliminar '" + nombres[i].Text +
                "'? Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                ControllerCatalogos.Eliminar(
                    tipos[i],
                    ids[i]
                );

                MessageBox.Show(
                    this,
                    "Registro eliminado correctamente.",
                    "Staffly",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Cargar(i);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        // ==========================================
        // MOSTRAR ERRORES
        // ==========================================

        private void MostrarError(Exception ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "Staffly · Catálogos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
}
