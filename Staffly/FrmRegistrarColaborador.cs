using Controlador;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Staffly
{
    public partial class FrmRegistrarColaborador : Form
    {
        // LISTAS LOCALES (Para UI inmediata y orquestación en Guardar)
        private readonly List<dynamic> listaFormaciones = new();
        private readonly List<dynamic> listaExperiencias = new();
        private readonly List<string> listaHabilidades = new();
        private readonly List<dynamic> listaCompetencias = new();
        private readonly List<dynamic> listaReferencias = new();

        private int estadoSeleccionado = 1;
        private int dominioSeleccionado = 2;
        private int tipoRefSeleccionado = 1;
        private byte[] fotoBytes = null;

        public FrmRegistrarColaborador()
        {
            InitializeComponent();
            CargarListas();
            ConfigurarBotonesToggle();
            ActualizarBadges();
        }

        private void CargarListas()
        {
            var dtDeptos = ControllerColaboradores.ObtenerDepartamentos();
            if (dtDeptos != null)
            {
                cboDepartamento.DataSource = dtDeptos;
                cboDepartamento.DisplayMember = "Departamento";
                cboDepartamento.ValueMember = "IdDepartamento";

                cboDeptoFormacion.DataSource = dtDeptos.Copy();
                cboDeptoFormacion.DisplayMember = "Departamento";
                cboDeptoFormacion.ValueMember = "IdDepartamento";
            }
        }

        private void ConfigurarBotonesToggle()
        {
            btnActivo.Click += (s, e) => ToggleEstado(btnActivo, btnInactivo, 1);
            btnInactivo.Click += (s, e) => ToggleEstado(btnInactivo, btnActivo, 2);

            btnBasico.Click += (s, e) => ToggleDominio(btnBasico, 1);
            btnIntermedio.Click += (s, e) => ToggleDominio(btnIntermedio, 2);
            btnAvanzado.Click += (s, e) => ToggleDominio(btnAvanzado, 3);

            btnPersonal.Click += (s, e) => ToggleTipoRef(btnPersonal, btnLaboral, 1);
            btnLaboral.Click += (s, e) => ToggleTipoRef(btnLaboral, btnPersonal, 2);

            txtObjetivo.TextChanged += (s, e) => lblContador.Text = $"{txtObjetivo.Text.Length} / 300";
        }

        private void ToggleEstado(Button a, Button i, int v) { estadoSeleccionado = v; SetBtnStyle(a, i); }
        private void ToggleDominio(Button b, int v) { dominioSeleccionado = v; ResetDominioBtns(); b.BackColor = Color.FromArgb(28, 28, 28); b.ForeColor = Color.White; }
        private void ToggleTipoRef(Button a, Button i, int v) { tipoRefSeleccionado = v; SetBtnStyle(a, i); }

        private void SetBtnStyle(Button active, Button inactive)
        {
            active.BackColor = Color.FromArgb(28, 28, 28); active.ForeColor = Color.White;
            inactive.BackColor = Color.FromArgb(240, 236, 224); inactive.ForeColor = Color.FromArgb(110, 110, 110);
        }

        private void ResetDominioBtns()
        {
            foreach (var b in new[] { btnBasico, btnIntermedio, btnAvanzado })
            { b.BackColor = Color.FromArgb(240, 236, 224); b.ForeColor = Color.FromArgb(110, 110, 110); }
        }

        // --- BOTONES DE AGREGAR (Sincronizan Lista Local + Controller) ---

        private void btnAgregarFormacion_Click(object sender, EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtInstitucion.Text) || Validaciones.EsVacioOBlanco(txtTituloAcademico.Text))
            { MessageBox.Show("Completa institución y título"); return; }

            var item = new
            {
                Institucion = txtInstitucion.Text.Trim(),
                Titulo = txtTituloAcademico.Text.Trim(),
                AnioInicio = int.TryParse(txtAnioInicioFormacion.Text, out int ai) ? ai : DateTime.Now.Year,
                AnioFin = int.TryParse(txtAnioFinFormacion.Text, out int af) ? af : DateTime.Now.Year,
                IdDepto = Convert.ToInt32(cboDeptoFormacion.SelectedValue)
            };

            listaFormaciones.Add(item);
            ControllerColaboradores.AgregarFormacion(item.Institucion, item.Titulo, item.AnioInicio, item.AnioFin, item.IdDepto);

            RenderizarLista(tlpItemsFormacion, ControllerColaboradores.GetDescripcionesFormaciones());
            LimpiarCamposFormacion();
        }

        private void btnAgregarExperiencia_Click(object sender, EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtCargo.Text) || Validaciones.EsVacioOBlanco(txtEntidad.Text))
            { MessageBox.Show("Completa cargo y entidad"); return; }

            var item = new
            {
                Cargo = txtCargo.Text.Trim(),
                Entidad = txtEntidad.Text.Trim(),
                AnioInicio = int.TryParse(txtAnioInicioExp.Text, out int ai) ? ai : DateTime.Now.Year,
                AnioFin = int.TryParse(txtAnioFinExp.Text, out int af) ? af : DateTime.Now.Year
            };

            listaExperiencias.Add(item);
            ControllerColaboradores.AgregarExperiencia(item.Cargo, item.Entidad, item.AnioInicio, item.AnioFin);

            RenderizarLista(tlpItemsExperiencia, ControllerColaboradores.GetDescripcionesExperiencias());
            LimpiarCamposExperiencia();
        }

        private void btnAgregarHabilidad_Click(object sender, EventArgs e)
        {
            string hab = txtHabilidad.Text.Trim();
            if (Validaciones.EsVacioOBlanco(hab)) return;

            if (!listaHabilidades.Contains(hab))
            {
                listaHabilidades.Add(hab);
                ControllerColaboradores.AgregarHabilidad(hab);
                RenderizarChips(flpHabilidades, ControllerColaboradores.GetDescripcionesHabilidades());
                txtHabilidad.Clear();
            }
        }

        private void btnAgregarCompetencia_Click(object sender, EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtCompetencia.Text)) return;

            var item = new { Nombre = txtCompetencia.Text.Trim(), IdDominio = dominioSeleccionado };

            listaCompetencias.Add(item);
            ControllerColaboradores.AgregarCompetencia(item.Nombre, item.IdDominio);

            RenderizarLista(tlpItemsCompetencias, ControllerColaboradores.GetDescripcionesCompetencias());
            txtCompetencia.Clear();
        }

        private void btnAgregarReferencia_Click(object sender, EventArgs e)
        {
            if (Validaciones.EsVacioOBlanco(txtNombreRef.Text) || Validaciones.EsVacioOBlanco(txtTelefonoRef.Text)) return;

            var item = new
            {
                Nombre = txtNombreRef.Text.Trim(),
                Telefono = txtTelefonoRef.Text.Trim(),
                IdTipoRef = tipoRefSeleccionado
            };

            listaReferencias.Add(item);
            ControllerColaboradores.AgregarReferencia(item.Nombre, item.Telefono, item.IdTipoRef);

            RenderizarLista(tlpItemsReferencias, ControllerColaboradores.GetDescripcionesReferencias());
            LimpiarCamposReferencia();
        }

        // --- RENDERIZADO Y ELIMINACIÓN ---

        private void RenderizarLista(TableLayoutPanel panel, List<string> descripciones)
        {
            panel.Controls.Clear();
            panel.RowStyles.Clear();

            for (int i = 0; i < descripciones.Count; i++)
            {
                int indexToRemove = i; // Captura el índice actual
                var card = CrearTarjetaVisual(descripciones[i], () => EliminarItem(panel, indexToRemove));

                panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                panel.Controls.Add(card, 0, panel.RowCount++);
            }
            ActualizarBadges();
        }

        private void RenderizarChips(FlowLayoutPanel panel, List<string> descripciones)
        {
            panel.Controls.Clear();
            for (int i = 0; i < descripciones.Count; i++)
            {
                int indexToRemove = i;
                var chip = CrearChipVisual(descripciones[i], () => EliminarItem(panel, indexToRemove));
                panel.Controls.Add(chip);
            }
            ActualizarBadges();
        }

        private void EliminarItem(Control panelContainer, int index)
        {
            // Determinar qué lista y método de eliminación usar según el contenedor
            if (panelContainer == tlpItemsFormacion)
            {
                listaFormaciones.RemoveAt(index);
                ControllerColaboradores.RemoveFormacionAt(index);
                RenderizarLista(tlpItemsFormacion, ControllerColaboradores.GetDescripcionesFormaciones());
            }
            else if (panelContainer == tlpItemsExperiencia)
            {
                listaExperiencias.RemoveAt(index);
                ControllerColaboradores.RemoveExperienciaAt(index);
                RenderizarLista(tlpItemsExperiencia, ControllerColaboradores.GetDescripcionesExperiencias());
            }
            else if (panelContainer == flpHabilidades)
            {
                listaHabilidades.RemoveAt(index);
                ControllerColaboradores.RemoveHabilidadAt(index);
                RenderizarChips(flpHabilidades, ControllerColaboradores.GetDescripcionesHabilidades());
            }
            else if (panelContainer == tlpItemsCompetencias)
            {
                listaCompetencias.RemoveAt(index);
                ControllerColaboradores.RemoveCompetenciaAt(index);
                RenderizarLista(tlpItemsCompetencias, ControllerColaboradores.GetDescripcionesCompetencias());
            }
            else if (panelContainer == tlpItemsReferencias)
            {
                listaReferencias.RemoveAt(index);
                ControllerColaboradores.RemoveReferenciaAt(index);
                RenderizarLista(tlpItemsReferencias, ControllerColaboradores.GetDescripcionesReferencias());
            }
        }

        private void ActualizarBadges()
        {
            lblBadgeFormacion.Text = listaFormaciones.Count.ToString();
            lblBadgeExperiencia.Text = listaExperiencias.Count.ToString();
            lblBadgeHabilidades.Text = listaHabilidades.Count.ToString();
            lblBadgeCompetencias.Text = listaCompetencias.Count.ToString();
            lblBadgeReferencias.Text = listaReferencias.Count.ToString();
        }

        private Control CrearTarjetaVisual(string texto, Action onRemove)
        {
            var item = new Panel { Height = 42, BackColor = Color.FromArgb(245, 242, 234), Margin = new Padding(0, 0, 0, 6), Anchor = AnchorStyles.Left | AnchorStyles.Right };
            item.Controls.Add(new Label { Dock = DockStyle.Fill, Text = texto, Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(110, 110, 110), Padding = new Padding(12, 10, 0, 0) });

            var btnX = new Button { Dock = DockStyle.Right, Width = 36, FlatStyle = FlatStyle.Flat, Text = "\uE711", Font = new Font("Segoe MDL2 Assets", 9F), Cursor = Cursors.Hand };
            btnX.FlatAppearance.BorderSize = 0;
            btnX.Click += (s, e) => onRemove(); // Aquí se ejecuta la eliminación correcta
            item.Controls.Add(btnX);
            item.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 4, BackColor = Color.FromArgb(247, 201, 72) });
            return item;
        }

        private Control CrearChipVisual(string texto, Action onRemove)
        {
            var chip = new FlowLayoutPanel { AutoSize = true, BackColor = Color.FromArgb(253, 243, 205), Margin = new Padding(0, 0, 8, 8), Padding = new Padding(10, 0, 4, 0) };
            chip.Controls.Add(new Label { AutoSize = true, Text = texto, Font = new Font("Segoe UI", 9F), Margin = new Padding(0, 5, 4, 5) });

            var btnX = new Label { Size = new Size(22, 28), Text = "\uE711", Font = new Font("Segoe MDL2 Assets", 8F), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
            btnX.Click += (s, e) => onRemove();
            chip.Controls.Add(btnX);
            return chip;
        }

        // --- GUARDAR ---





        private void LimpiarCamposFormacion() { txtInstitucion.Clear(); txtTituloAcademico.Clear(); txtAnioInicioFormacion.Clear(); txtAnioFinFormacion.Clear(); }
        private void LimpiarCamposExperiencia() { txtCargo.Clear(); txtEntidad.Clear(); txtAnioInicioExp.Clear(); txtAnioFinExp.Clear(); }
        private void LimpiarCamposReferencia() { txtNombreRef.Clear(); txtTelefonoRef.Clear(); }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. VALIDACIÓN DE CAMPOS OBLIGATORIOS
            if (Validaciones.EsVacioOBlanco(txtNombre.Text) ||
                Validaciones.EsVacioOBlanco(txtTelefono.Text) ||
                Validaciones.EsVacioOBlanco(txtEmail.Text) ||
                cboDepartamento.SelectedValue == null)
            {
                MessageBox.Show("Complete los campos obligatorios (*)", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. VALIDACIÓN CRÍTICA DE SESIÓN (Evita error de FK en BD)
            int idUsuarioActual = ControllerLogin.IdUsuario;

            if (idUsuarioActual <= 0)
            {
                MessageBox.Show(
                    "Error crítico: No se ha detectado una sesión de usuario válida.\n\n" +
                    "Por favor, cierre la aplicación e inicie sesión nuevamente.",
                    "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Detiene la ejecución aquí
            }

            try
            {
                // 3. ASIGNAR DATOS AL CONTROLADOR (Propiedades Estáticas)
                ControllerColaboradores.Nombre = txtNombre.Text.Trim();
                ControllerColaboradores.Telefono = txtTelefono.Text.Trim();
                ControllerColaboradores.Correo = txtEmail.Text.Trim();

                // Manejo seguro de Cargo (si no tienes txtCargo visible en la UI principal)
                //ControllerColaboradores.Cargo = txtCargo != null ? txtCargo.Text.Trim() : "Sin cargo asignado";

                ControllerColaboradores.Objetivo = txtObjetivo.Text.Trim();
                ControllerColaboradores.Foto = fotoBytes;
                ControllerColaboradores.IdDepartamento = Convert.ToInt32(cboDepartamento.SelectedValue);
                ControllerColaboradores.IdEstadoColaborador = estadoSeleccionado;

                // Asignamos explícitamente el ID validado del Login
                ControllerColaboradores.IdUsuarioRegistro = idUsuarioActual;

                // 4. REGISTRAR COLABORADOR PRINCIPAL
                int idNuevo = ControllerColaboradores.RegistrarColaboradorPrincipal();

                if (idNuevo > 0)
                {
                    bool todoBien = true;

                    // 5. ORQUESTACIÓN DE LISTAS (Itera listas locales y llama puentes del controller)
                    foreach (var f in listaFormaciones)
                        if (!ControllerColaboradores.InsertarFormacion(idNuevo, f.Institucion, f.Titulo, f.AnioInicio, f.AnioFin, f.IdDepto))
                            todoBien = false;

                    foreach (var exp in listaExperiencias)
                        if (!ControllerColaboradores.InsertarExperiencia(idNuevo, exp.Cargo, exp.Entidad, exp.AnioInicio, exp.AnioFin))
                            todoBien = false;

                    foreach (var hab in listaHabilidades)
                        if (!ControllerColaboradores.ProcesarHabilidad(idNuevo, hab))
                            todoBien = false;

                    foreach (var comp in listaCompetencias)
                        if (!ControllerColaboradores.ProcesarCompetencia(idNuevo, comp.Nombre, comp.IdDominio))
                            todoBien = false;

                    foreach (var ref_ in listaReferencias)
                        if (!ControllerColaboradores.InsertarReferencia(idNuevo, ref_.Nombre, ref_.Telefono, ref_.IdTipoRef))
                            todoBien = false;

                    // 6. FEEDBACK Y LIMPIEZA
                    if (todoBien)
                    {
                        MessageBox.Show("✅ Colaborador registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Limpiar listas tras éxito para evitar duplicados si reabren el form
                        ControllerColaboradores.LimpiarListas();
                        listaFormaciones.Clear(); listaExperiencias.Clear(); listaHabilidades.Clear();
                        listaCompetencias.Clear(); listaReferencias.Clear();
                        ActualizarBadges();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("⚠️ Se guardó el colaborador pero hubo errores al guardar algunas listas secundarias.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    // El modelo ya mostró el error detallado gracias a nuestra corrección anterior
                    MessageBox.Show("❌ Error al guardar colaborador principal. Revise el mensaje anterior.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnSubirFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    fotoBytes = File.ReadAllBytes(ofd.FileName);
                    lblFotoInfo.Text = Path.GetFileName(ofd.FileName);
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}