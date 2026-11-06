
using Controlador;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmRegistrarColaborador : Form
    {
        // Referencia al formulario padre
        private FrmColaboradores formularioPadre;

        // Variable para controlar el modo (0=Crear, 1=Editar)
        private int modoEdicion = 0;
        private int idColaboradorActual = 0;

        private readonly List<dynamic> listaFormaciones = new();
        private readonly List<dynamic> listaExperiencias = new();
        private readonly List<string> listaHabilidades = new();
        private readonly List<dynamic> listaCompetencias = new();
        private readonly List<dynamic> listaReferencias = new();

        private int estadoSeleccionado = 1;
        private int dominioSeleccionado = 2;
        private int tipoRefSeleccionado = 1;
        private byte[] fotoBytes = null;
        private int? anioIngresoActual = null;
        // Referencia exclusiva a la experiencia agregada automáticamente.
        private object experienciaAutomatica = null;

        // CONSTRUCTOR PARA NUEVO REGISTRO
        public FrmRegistrarColaborador(FrmColaboradores padre)
        {
            InitializeComponent();
            formularioPadre = padre;
            InicializarFormulario();
        }

        // CONSTRUCTOR PARA EDICIÓN (Recibe padre, modo y ID)
        public FrmRegistrarColaborador(FrmColaboradores padre, int modo, int idColaborador)
        {
            InitializeComponent();
            formularioPadre = padre;
            modoEdicion = modo;
            idColaboradorActual = idColaborador;
            InicializarFormulario();

            if (modoEdicion == 1)
                CargarDatosColaborador(idColaborador);
        }

        private void InicializarFormulario()
        {
            CargarCatalogos();
            cboCargo.SelectionChangeCommitted += (s, e) =>
            {
                if (modoEdicion == 0)
                    AgregarExperienciaActualAutomatica();
                else
                    CompletarCargoActual();
            };
            ConfigurarEventosYValidaciones();
            ConfigurarBotonesToggle();
            ActualizarBadges();
            ToggleEstado(btnActivo, btnInactivo, 1);

            if (modoEdicion == 0)
                AgregarExperienciaActualAutomatica();

            if (modoEdicion == 1)
            {
                btnGuardar.Text = "✓ Actualizar colaborador";
                this.Text = "Actualizar colaborador";
            }
        }

        // ============================================================
        // CARGA DE DATOS
        // ============================================================

        private void CargarCatalogos()
        {
            DataTable dtDeptos = ControllerColaboradores.ObtenerDepartamentos();

            if (dtDeptos != null)
            {
                cboDepartamento.DataSource = dtDeptos;
                cboDepartamento.DisplayMember = "departamento";
                cboDepartamento.ValueMember = "id_departamento";

                cboDeptoFormacion.DataSource = dtDeptos.Copy();
                cboDeptoFormacion.DisplayMember = "departamento";
                cboDeptoFormacion.ValueMember = "id_departamento";
            }

            DataTable dtCargos = ControllerColaboradores.ObtenerCargos();

            if (dtCargos != null && dtCargos.Rows.Count > 0)
            {
                cboCargo.DataSource = dtCargos;
                cboCargo.DisplayMember = "cargo";
                cboCargo.ValueMember = "id_cargo";
                cboCargo.SelectedIndex = 0;
            }
        }

        private void CargarDatosColaborador(int id)
        {
            DataTable dt = ControllerColaboradores.ObtenerColaboradorPorId(id);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtNombre.Text = row["nombre"].ToString();
            txtTelefono.Text = row["telefono"].ToString();
            txtEmail.Text = row["correo"].ToString();

            txtDui.Text = row["dui"] != DBNull.Value
                ? row["dui"].ToString() : "";

            txtObjetivo.Text = row["objetivo"] != DBNull.Value
                ? row["objetivo"].ToString() : "";

            // Recuperar la fotografía del colaborador
            if (dt.Columns.Contains("foto") &&
                row["foto"] != DBNull.Value)
            {
                byte[] imagenGuardada = row["foto"] as byte[];

                if (imagenGuardada != null && imagenGuardada.Length > 0)
                {
                    try
                    {
                        MostrarFoto(imagenGuardada);
                        fotoBytes = imagenGuardada;
                        lblFotoInfo.Text = "Fotografía del colaborador";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "No se pudo mostrar la fotografía guardada: " + ex.Message,
                            "Advertencia",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }

            if (row["id_departamento"] != DBNull.Value)
                cboDepartamento.SelectedValue =
                    Convert.ToInt32(row["id_departamento"]);

            if (row["id_cargo"] != DBNull.Value)
                cboCargo.SelectedValue =
                    Convert.ToInt32(row["id_cargo"]);

            int estado = row["id_estado_colaborador"] != DBNull.Value
                ? Convert.ToInt32(row["id_estado_colaborador"])
                : 1;

            ToggleEstado(
                estado == 1 ? btnActivo : btnInactivo,
                estado == 1 ? btnInactivo : btnActivo,
                estado);

            if (row.Table.Columns.Contains("fecha_ingreso") && row["fecha_ingreso"] != DBNull.Value)
                anioIngresoActual = Convert.ToDateTime(row["fecha_ingreso"]).Year;

            CargarListasExistentes(id);
            CompletarExperienciaActual(row);
        }

        // Carga el cargo y la empresa en los campos, sin modificar la lista.
        private void CompletarCargoActual()
        {
            if (cboCargo.SelectedIndex < 0 || cboCargo.SelectedValue == null)
                return;

            txtCargo.Text = cboCargo.Text.Trim();

            try
            {
                string empresa = ControllerColaboradores.ObtenerNombreEmpresa();
                if (!string.IsNullOrWhiteSpace(empresa))
                    txtEntidad.Text = empresa;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la empresa: " + ex.Message,
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (modoEdicion == 0)
            {
                if (string.IsNullOrWhiteSpace(txtAnioInicioExp.Text))
                    txtAnioInicioExp.Text = DateTime.Now.Year.ToString();
                if (string.IsNullOrWhiteSpace(txtAnioFinExp.Text))
                    txtAnioFinExp.Text = "Actualidad";
            }
        }

        // Agrega una experiencia vigente a la lista al abrir "Agregar colaborador".
        // Al cambiar de cargo, reemplaza SOLO la experiencia creada automáticamente.
        // No inserta nada en SQL Server hasta pulsar Guardar colaborador.
        private void AgregarExperienciaActualAutomatica()
        {
            if (modoEdicion != 0)
                return;

            CompletarCargoActual();

            string cargo = txtCargo.Text.Trim();
            string empresa = txtEntidad.Text.Trim();
            if (string.IsNullOrWhiteSpace(cargo) ||
                string.IsNullOrWhiteSpace(empresa))
                return;

            if (experienciaAutomatica != null)
            {
                listaExperiencias.Remove(experienciaAutomatica);
                experienciaAutomatica = null;
            }

            // Mantener exactamente la misma estructura que las experiencias manuales.
            var nueva = new
            {
                Cargo = cargo,
                Entidad = empresa,
                AnioInicio = DateTime.Now.Year,
                AnioFin = (int?)null,
                EsActual = true
            };

            listaExperiencias.Add(nueva);
            experienciaAutomatica = nueva;
            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
            LimpiarCamposExperiencia();
        }

        private void CompletarExperienciaActual(DataRow colaborador)
        {
            CompletarCargoActual();

            if (colaborador.Table.Columns.Contains("fecha_ingreso") &&
                colaborador["fecha_ingreso"] != DBNull.Value)
            {
                DateTime fecha = Convert.ToDateTime(colaborador["fecha_ingreso"]);
                txtAnioInicioExp.Text = fecha.Year.ToString();
            }

            // Propuesta para el empleo vigente. El usuario puede cambiarla.
            txtAnioFinExp.Text = "Actualidad";
        }

        private void CargarListasExistentes(int id)
        {
            DataTable dtForm =
                ControllerColaboradores.ObtenerFormacionesPorColaborador(id);

            if (dtForm != null)
            {
                foreach (DataRow r in dtForm.Rows)
                {
                    int? idDepto = r["id_departamento"] != DBNull.Value
                        ? Convert.ToInt32(r["id_departamento"])
                        : (int?)null;

                    listaFormaciones.Add(new
                    {
                        Institucion = r["institucion"].ToString(),
                        Titulo = r["titulo"].ToString(),
                        AnioInicio = Convert.ToInt32(r["anio_inicio"]),
                        AnioFin = Convert.ToInt32(r["anio_fin"]),
                        IdDepto = idDepto
                    });
                }

                RenderizarLista(
                    tlpItemsFormacion,
                    GetDescripcionesFormaciones());
            }

            DataTable dtExp =
                ControllerColaboradores.ObtenerExperienciasPorColaborador(id);

            if (dtExp != null)
            {
                foreach (DataRow r in dtExp.Rows)
                {
                    int? anioFinGuardado = r["anio_fin"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(r["anio_fin"]);
                    listaExperiencias.Add(new
                    {
                        Cargo = r["cargo"].ToString(),
                        Entidad = r["institucion"].ToString(),
                        AnioInicio = Convert.ToInt32(r["anio_inicio"]),
                        AnioFin = anioFinGuardado,
                        EsActual = !anioFinGuardado.HasValue
                    });
                }

                RenderizarLista(
                    tlpItemsExperiencia,
                    GetDescripcionesExperiencias());
            }

            DataTable dtHab =
                ControllerColaboradores.ObtenerHabilidadesPorColaborador(id);

            if (dtHab != null)
            {
                foreach (DataRow r in dtHab.Rows)
                    listaHabilidades.Add(r["habilidad"].ToString());

                RenderizarChips(
                    flpHabilidades,
                    GetDescripcionesHabilidades());
            }

            DataTable dtComp =
                ControllerColaboradores.ObtenerCompetenciasPorColaborador(id);

            if (dtComp != null)
            {
                foreach (DataRow r in dtComp.Rows)
                {
                    listaCompetencias.Add(new
                    {
                        Nombre = r["competencia"].ToString(),
                        IdDominio = Convert.ToInt32(r["id_dominio"])
                    });
                }

                RenderizarLista(
                    tlpItemsCompetencias,
                    GetDescripcionesCompetencias());
            }

            DataTable dtRef =
                ControllerColaboradores.ObtenerReferenciasPorColaborador(id);

            if (dtRef != null)
            {
                foreach (DataRow r in dtRef.Rows)
                {
                    listaReferencias.Add(new
                    {
                        Nombre = r["nombre"].ToString(),
                        Telefono = r["telefono"].ToString(),
                        IdTipoRef = Convert.ToInt32(r["id_tipo_referencia"])
                    });
                }

                RenderizarLista(
                    tlpItemsReferencias,
                    GetDescripcionesReferencias());
            }
        }

        private void ConfigurarEventosYValidaciones()
        {
            txtNombre.KeyPress += (s, e) =>
            {
                if (!char.IsLetter(e.KeyChar) &&
                    !char.IsControl(e.KeyChar) &&
                    e.KeyChar != ' ')
                    e.Handled = true;
            };

            txtTelefono.KeyPress += (s, e) =>
                AplicarMascara(txtTelefono, e, 4);

            txtDui.KeyPress += (s, e) =>
                AplicarMascara(txtDui, e, 8);

            txtObjetivo.TextChanged += (s, e) =>
                lblContador.Text =
                    $"{txtObjetivo.Text.Length} / 300";
        }

        private void AplicarMascara(
            TextBox txt,
            KeyPressEventArgs e,
            int posGuion)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            int maxLen = posGuion == 4 ? 9 : 10;

            if (txt.Text.Length >= maxLen &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (txt.Text.Length == posGuion &&
                !char.IsControl(e.KeyChar))
            {
                txt.Text += "-";
                txt.SelectionStart = txt.Text.Length;
            }
        }

        private void ConfigurarBotonesToggle()
        {
            btnActivo.Click += (s, e) =>
                ToggleEstado(btnActivo, btnInactivo, 1);

            btnInactivo.Click += (s, e) =>
                ToggleEstado(btnInactivo, btnActivo, 2);

            btnBasico.Click += (s, e) =>
                ToggleDominio(btnBasico, 1);

            btnIntermedio.Click += (s, e) =>
                ToggleDominio(btnIntermedio, 2);

            btnAvanzado.Click += (s, e) =>
                ToggleDominio(btnAvanzado, 3);

            btnPersonal.Click += (s, e) =>
                ToggleTipoRef(btnPersonal, btnLaboral, 1);

            btnLaboral.Click += (s, e) =>
                ToggleTipoRef(btnLaboral, btnPersonal, 2);
        }

        private void ToggleEstado(Button a, Button i, int v)
        {
            estadoSeleccionado = v;
            SetBtnStyle(a, i);
        }

        private void ToggleDominio(Button b, int v)
        {
            dominioSeleccionado = v;
            ResetDominioBtns();
            b.BackColor = Color.FromArgb(28, 28, 28);
            b.ForeColor = Color.White;
        }

        private void ToggleTipoRef(Button a, Button i, int v)
        {
            tipoRefSeleccionado = v;
            SetBtnStyle(a, i);
        }

        private void SetBtnStyle(Button a, Button i)
        {
            a.BackColor = Color.FromArgb(28, 28, 28);
            a.ForeColor = Color.White;

            i.BackColor = Color.FromArgb(240, 236, 224);
            i.ForeColor = Color.FromArgb(110, 110, 110);
        }

        private void ResetDominioBtns()
        {
            foreach (var b in new[]
            {
                btnBasico,
                btnIntermedio,
                btnAvanzado
            })
            {
                b.BackColor = Color.FromArgb(240, 236, 224);
                b.ForeColor = Color.FromArgb(110, 110, 110);
            }
        }

        // ============================================================
        // AGREGAR ITEMS A LAS LISTAS
        // ============================================================

        private void btnAgregarFormacion_Click(
            object s,
            EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtInstitucion.Text) ||
                Validaciones.EsVacioOBlanco(txtTituloAcademico.Text))
                return;

            int? idDepto = cboDeptoFormacion.SelectedValue != null
                ? Convert.ToInt32(cboDeptoFormacion.SelectedValue)
                : (int?)null;

            var item = new
            {
                Institucion = txtInstitucion.Text.Trim(),
                Titulo = txtTituloAcademico.Text.Trim(),
                AnioInicio = int.TryParse(
                    txtAnioInicioFormacion.Text,
                    out int ai) ? ai : DateTime.Now.Year,
                AnioFin = int.TryParse(
                    txtAnioFinFormacion.Text,
                    out int af) ? af : DateTime.Now.Year,
                IdDepto = idDepto
            };

            listaFormaciones.Add(item);

            RenderizarLista(
                tlpItemsFormacion,
                GetDescripcionesFormaciones());

            LimpiarCamposFormacion();
        }

        private void btnAgregarExperiencia_Click(object s, EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtCargo.Text) ||
                Validaciones.EsVacioOBlanco(txtEntidad.Text))
            {
                MessageBox.Show("Ingrese el cargo y la empresa.");
                return;
            }

            int actual = DateTime.Now.Year;
            if (!int.TryParse(txtAnioInicioExp.Text.Trim(), out int inicio) ||
                inicio < 1950 || inicio > actual)
            {
                MessageBox.Show($"El año de inicio debe estar entre 1950 y {actual}.");
                txtAnioInicioExp.Focus();
                return;
            }

            string textoFin = txtAnioFinExp.Text.Trim();
            bool esActual = string.Equals(textoFin, "Actualidad", StringComparison.OrdinalIgnoreCase);
            int fin = 0;
            if (!esActual &&
                (!int.TryParse(textoFin, out fin) || fin < inicio || fin > actual))
            {
                MessageBox.Show($"Escriba 'Actualidad' o un año entre {inicio} y {actual}.");
                txtAnioFinExp.Focus();
                return;
            }

            // NULL representa Actualidad de forma persistente en anio_fin (INT NULL).
            listaExperiencias.Add(new
            {
                Cargo = txtCargo.Text.Trim(),
                Entidad = txtEntidad.Text.Trim(),
                AnioInicio = inicio,
                AnioFin = esActual ? (int?)null : fin,
                EsActual = esActual
            });

            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
            LimpiarCamposExperiencia();
        }

        private void btnAgregarHabilidad_Click(
            object s,
            EventArgs e)
        {
            string hab = txtHabilidad.Text.Trim();

            if (Validaciones.EsVacioOBlanco(hab))
                return;

            if (!listaHabilidades.Contains(hab))
            {
                listaHabilidades.Add(hab);

                RenderizarChips(
                    flpHabilidades,
                    GetDescripcionesHabilidades());

                txtHabilidad.Clear();
            }
        }

        private void btnAgregarCompetencia_Click(
            object s,
            EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtCompetencia.Text))
                return;

            var item = new
            {
                Nombre = txtCompetencia.Text.Trim(),
                IdDominio = dominioSeleccionado
            };

            listaCompetencias.Add(item);

            RenderizarLista(
                tlpItemsCompetencias,
                GetDescripcionesCompetencias());

            txtCompetencia.Clear();
        }

        private void btnAgregarReferencia_Click(
            object s,
            EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtNombreRef.Text) ||
                Validaciones.EsVacioOBlanco(txtTelefonoRef.Text))
                return;

            var item = new
            {
                Nombre = txtNombreRef.Text.Trim(),
                Telefono = txtTelefonoRef.Text.Trim(),
                IdTipoRef = tipoRefSeleccionado
            };

            listaReferencias.Add(item);

            RenderizarLista(
                tlpItemsReferencias,
                GetDescripcionesReferencias());

            LimpiarCamposReferencia();
        }

        // ============================================================
        // DESCRIPCIONES PARA MOSTRAR EN PANTALLA
        // ============================================================

        private List<string> GetDescripcionesFormaciones()
        {
            var desc = new List<string>();

            foreach (dynamic f in listaFormaciones)
                desc.Add(
                    $"{f.Titulo} - {f.Institucion} ({f.AnioInicio}-{f.AnioFin})");

            return desc;
        }

        private List<string> GetDescripcionesExperiencias()
        {
            var desc = new List<string>();

            foreach (dynamic e in listaExperiencias)
            {
                string fin = e.EsActual ? "Actualidad" : e.AnioFin.ToString();
                desc.Add($"{e.Cargo} - {e.Entidad} ({e.AnioInicio}-{fin})");
            }

            return desc;
        }

        private List<string> GetDescripcionesHabilidades()
        {
            return new List<string>(listaHabilidades);
        }

        private List<string> GetDescripcionesCompetencias()
        {
            var desc = new List<string>();

            foreach (dynamic c in listaCompetencias)
            {
                string dom = c.IdDominio == 1
                    ? "Básico"
                    : c.IdDominio == 2
                        ? "Intermedio"
                        : "Avanzado";

                desc.Add($"{c.Nombre} ({dom})");
            }

            return desc;
        }

        private List<string> GetDescripcionesReferencias()
        {
            var desc = new List<string>();

            foreach (dynamic r in listaReferencias)
            {
                string tipo = r.IdTipoRef == 1
                    ? "Personal"
                    : "Laboral";

                desc.Add(
                    $"{r.Nombre} - Tel: {r.Telefono} ({tipo})");
            }

            return desc;
        }

        // ============================================================
        // RENDERIZADO
        // ============================================================

        private void RenderizarLista(
            TableLayoutPanel panel,
            List<string> desc)
        {
            panel.Controls.Clear();
            panel.RowStyles.Clear();
            panel.RowCount = 0;

            for (int i = 0; i < desc.Count; i++)
            {
                int idx = i;

                var card = CrearTarjetaVisual(
                    desc[i],
                    () => EliminarItem(panel, idx));

                panel.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                panel.Controls.Add(
                    card,
                    0,
                    panel.RowCount++);
            }

            ActualizarBadges();
        }

        private void RenderizarChips(
            FlowLayoutPanel panel,
            List<string> desc)
        {
            panel.Controls.Clear();

            for (int i = 0; i < desc.Count; i++)
            {
                int idx = i;

                var chip = CrearChipVisual(
                    desc[i],
                    () => EliminarItem(panel, idx));

                panel.Controls.Add(chip);
            }

            ActualizarBadges();
        }

        private void EliminarItem(Control p, int idx)
        {
            if (p == tlpItemsFormacion)
            {
                listaFormaciones.RemoveAt(idx);

                RenderizarLista(
                    tlpItemsFormacion,
                    GetDescripcionesFormaciones());
            }
            else if (p == tlpItemsExperiencia)
            {
                if (ReferenceEquals(listaExperiencias[idx], experienciaAutomatica))
                    experienciaAutomatica = null;
                listaExperiencias.RemoveAt(idx);

                RenderizarLista(
                    tlpItemsExperiencia,
                    GetDescripcionesExperiencias());
            }
            else if (p == flpHabilidades)
            {
                listaHabilidades.RemoveAt(idx);

                RenderizarChips(
                    flpHabilidades,
                    GetDescripcionesHabilidades());
            }
            else if (p == tlpItemsCompetencias)
            {
                listaCompetencias.RemoveAt(idx);

                RenderizarLista(
                    tlpItemsCompetencias,
                    GetDescripcionesCompetencias());
            }
            else if (p == tlpItemsReferencias)
            {
                listaReferencias.RemoveAt(idx);

                RenderizarLista(
                    tlpItemsReferencias,
                    GetDescripcionesReferencias());
            }
        }

        private void ActualizarBadges()
        {
            lblBadgeFormacion.Text =
                listaFormaciones.Count.ToString();

            lblBadgeExperiencia.Text =
                listaExperiencias.Count.ToString();

            lblBadgeHabilidades.Text =
                listaHabilidades.Count.ToString();

            lblBadgeCompetencias.Text =
                listaCompetencias.Count.ToString();

            lblBadgeReferencias.Text =
                listaReferencias.Count.ToString();
        }

        private Control CrearTarjetaVisual(
            string t,
            Action r)
        {
            var i = new Panel
            {
                Height = 42,
                BackColor = Color.FromArgb(245, 242, 234),
                Margin = new Padding(0, 0, 0, 6),
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            i.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = t,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(110, 110, 110),
                Padding = new Padding(12, 10, 0, 0)
            });

            var x = new Button
            {
                Dock = DockStyle.Right,
                Width = 36,
                FlatStyle = FlatStyle.Flat,
                Text = "\uE711",
                Font = new Font("Segoe MDL2 Assets", 9F),
                Cursor = Cursors.Hand
            };

            x.FlatAppearance.BorderSize = 0;
            x.Click += (s, e) => r();

            i.Controls.Add(x);

            i.Controls.Add(new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = Color.FromArgb(247, 201, 72)
            });

            return i;
        }

        private Control CrearChipVisual(
            string t,
            Action r)
        {
            var c = new FlowLayoutPanel
            {
                AutoSize = true,
                BackColor = Color.FromArgb(253, 243, 205),
                Margin = new Padding(0, 0, 8, 8),
                Padding = new Padding(10, 0, 4, 0)
            };

            c.Controls.Add(new Label
            {
                AutoSize = true,
                Text = t,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 5, 4, 5)
            });

            var x = new Label
            {
                Size = new Size(22, 28),
                Text = "\uE711",
                Font = new Font("Segoe MDL2 Assets", 8F),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            x.Click += (s, e) => r();

            c.Controls.Add(x);

            return c;
        }

        // ============================================================
        // FOTOGRAFÍA DEL COLABORADOR
        // ============================================================

        private void MostrarFoto(byte[] imagenBytes)
        {
            if (imagenBytes == null || imagenBytes.Length == 0)
                return;

            using (MemoryStream ms = new MemoryStream(imagenBytes))
            using (Image imagen = Image.FromStream(ms))
            {
                Image imagenAnterior =
                    btnSubirFoto.BackgroundImage;

                btnSubirFoto.BackgroundImage =
                    new Bitmap(imagen);

                btnSubirFoto.BackgroundImageLayout =
                    ImageLayout.Zoom;

                btnSubirFoto.Text = "";

                imagenAnterior?.Dispose();
            }
        }

        private void btnSubirFoto_Click(
            object s,
            EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter =
                    "Imágenes|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] nuevaFoto =
                            File.ReadAllBytes(ofd.FileName);

                        if (nuevaFoto.Length > 2 * 1024 * 1024)
                        {
                            MessageBox.Show(
                                "La fotografía no puede superar los 2 MB.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        // Mostrar la nueva fotografía
                        MostrarFoto(nuevaFoto);

                        // Conservar los bytes para guardar
                        fotoBytes = nuevaFoto;

                        lblFotoInfo.Text =
                            Path.GetFileName(ofd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "No se pudo cargar la fotografía: " +
                            ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ============================================================
        // LIMPIEZA DE CAMPOS
        // ============================================================

        private void LimpiarCamposFormacion()
        {
            txtInstitucion.Clear();
            txtTituloAcademico.Clear();
            txtAnioInicioFormacion.Clear();
            txtAnioFinFormacion.Clear();
        }

        private void LimpiarCamposExperiencia()
        {
            txtCargo.Clear();
            txtEntidad.Clear();
            txtAnioInicioExp.Clear();
            txtAnioFinExp.Clear();
        }

        private void LimpiarCamposReferencia()
        {
            txtNombreRef.Clear();
            txtTelefonoRef.Clear();
        }

        // ============================================================
        // GUARDAR / ACTUALIZAR
        // ============================================================

        private void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            // Validaciones básicas
            if (Validaciones.EsVacioOBlanco(txtNombre.Text))
            {
                MessageBox.Show("Nombre obligatorio.");
                txtNombre.Focus();
                return;
            }

            if (txtTelefono.Text.Length < 9)
            {
                MessageBox.Show("Teléfono incompleto.");
                txtTelefono.Focus();
                return;
            }

            if (txtDui.Text.Length < 10)
            {
                MessageBox.Show("DUI incompleto.");
                txtDui.Focus();
                return;
            }

            if (Validaciones.EsVacioOBlanco(txtEmail.Text))
            {
                MessageBox.Show("Email obligatorio.");
                txtEmail.Focus();
                return;
            }

            if (!Validaciones.EsCorreoValido(txtEmail.Text))
            {
                MessageBox.Show("Email inválido.");
                txtEmail.Focus();
                return;
            }

            if (cboDepartamento.SelectedValue == null ||
                Convert.ToInt32(cboDepartamento.SelectedValue) <= 0)
            {
                MessageBox.Show("Seleccione Departamento.");
                return;
            }

            if (cboCargo.SelectedValue == null ||
                Convert.ToInt32(cboCargo.SelectedValue) <= 0)
            {
                MessageBox.Show("Seleccione Cargo.");
                return;
            }

            int idUser = ControllerLogin.IdUsuario;

            if (idUser <= 0)
            {
                MessageBox.Show("Sesión inválida.");
                return;
            }

            try
            {
                ControllerColaboradores.Nombre =
                    txtNombre.Text.Trim();

                ControllerColaboradores.Telefono =
                    txtTelefono.Text.Trim();

                ControllerColaboradores.Correo =
                    txtEmail.Text.Trim();

                ControllerColaboradores.DUI =
                    txtDui.Text.Trim();

                ControllerColaboradores.Objetivo =
                    txtObjetivo.Text.Trim();

                ControllerColaboradores.Foto =
                    fotoBytes;

                ControllerColaboradores.IdDepartamento =
                    Convert.ToInt32(cboDepartamento.SelectedValue);

                ControllerColaboradores.IdCargo =
                    Convert.ToInt32(cboCargo.SelectedValue);

                ControllerColaboradores.IdEstadoColaborador =
                    estadoSeleccionado;

                ControllerColaboradores.IdUsuarioRegistro =
                    idUser;

                int resultado;

                if (modoEdicion == 1)
                {
                    bool actualizado =
                        ControllerColaboradores.ActualizarColaborador(
                            idColaboradorActual);

                    if (!actualizado)
                        throw new Exception(
                            "No se pudo actualizar.");

                    ControllerColaboradores.EliminarListasColaborador(
                        idColaboradorActual);

                    resultado = idColaboradorActual;
                }
                else
                {
                    resultado =
                        ControllerColaboradores.RegistrarColaboradorPrincipal();
                }

                if (resultado > 0)
                {
                    bool ok = GuardarListas(resultado);

                    if (ok)
                    {
                        string msg = modoEdicion == 1
                            ? "✅ Actualizado exitosamente"
                            : "✅ Registrado exitosamente";

                        MessageBox.Show(
                            msg,
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Refrescar la tabla del formulario padre
                        if (formularioPadre != null)
                            formularioPadre.RefrescarTabla();

                        // Ocultar el formulario en lugar de cerrarlo
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(
                            "⚠️ Error en listas secundarias.",
                            "Advertencia");
                    }
                }
                else
                {
                    MessageBox.Show(
                        "❌ Error al guardar principal.",
                        "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error: {ex.Message}",
                    "Error");
            }
        }

        private bool GuardarListas(int idColaborador)
        {
            bool ok = true;

            foreach (dynamic f in listaFormaciones)
            {
                if (!ControllerColaboradores.InsertarFormacion(
                    idColaborador,
                    f.Institucion,
                    f.Titulo,
                    f.AnioInicio,
                    f.AnioFin,
                    f.IdDepto))
                    ok = false;
            }

            foreach (dynamic e in listaExperiencias)
            {
                if (!ControllerColaboradores.InsertarExperiencia(
                    idColaborador,
                    e.Cargo,
                    e.Entidad,
                    e.AnioInicio,
                    (int?)e.AnioFin))
                    ok = false;
            }

            foreach (string h in listaHabilidades)
            {
                if (!ControllerColaboradores.ProcesarHabilidad(
                    idColaborador,
                    h))
                    ok = false;
            }

            foreach (dynamic c in listaCompetencias)
            {
                if (!ControllerColaboradores.ProcesarCompetencia(
                    idColaborador,
                    c.Nombre,
                    c.IdDominio))
                    ok = false;
            }

            foreach (dynamic r in listaReferencias)
            {
                if (!ControllerColaboradores.InsertarReferencia(
                    idColaborador,
                    r.Nombre,
                    r.Telefono,
                    r.IdTipoRef))
                    ok = false;
            }

            return ok;
        }

        private void LimpiarTodo()
        {
            listaFormaciones.Clear();
            listaExperiencias.Clear();
            experienciaAutomatica = null;
            listaHabilidades.Clear();
            listaCompetencias.Clear();
            listaReferencias.Clear();

            ActualizarBadges();
        }

        private void btnCancelar_Click(
            object s,
            EventArgs e)
        {
            this.Hide();
        }
    }
}
