
using Controlador;
using Staffly.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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

        // -1 indica que el botón Agregar creará un registro nuevo.
        private int editFormacion = -1, editExperiencia = -1, editHabilidad = -1;
        private int editCompetencia = -1, editReferencia = -1;

        // Formulario para registrar un colaborador.
        public FrmRegistrarColaborador(FrmColaboradores padre)
        {
            InitializeComponent();
            formularioPadre = padre;
            InicializarFormulario();
        }

        // Formulario para editar un colaborador existente.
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
                // Sincronizar el cargo con la experiencia automática,
                // tanto al crear como al actualizar colaboradores.
                if (modoEdicion == 0)
                    AgregarExperienciaActualAutomatica();
                else
                    ActualizarCargoExperienciaAutomatica();
            };
            ConfigurarEventosYValidaciones();
            ConfigurarBotonesToggle();
            ActualizarBadges();
            ToggleEstado(btnActivo, btnInactivo, 1);

            // Al registrar, el estado siempre es Activo. Solo se puede cambiar al actualizar.
            btnInactivo.Enabled = modoEdicion == 1;

            if (modoEdicion == 0)
                AgregarExperienciaActualAutomatica();

            if (modoEdicion == 1)
            {
                btnGuardar.Text = "Actualizar colaborador";
                this.Text = "Actualizar colaborador";
            }
        }

        // Carga de datos

        private void CargarCatalogos()
        {
            DataTable dtDeptos = ControllerColaboradores.ObtenerDepartamentos();
            if (dtDeptos != null)
            {
                // Copiar el catálogo para no modificar la tabla recibida del controlador.
                DataTable departamentos = dtDeptos.Copy();
                DataRow opcion = departamentos.NewRow();
                opcion["id_departamento"] = 0;
                opcion["departamento"] = "Seleccione un departamento...";
                departamentos.Rows.InsertAt(opcion, 0);

                cboDepartamento.DisplayMember = "departamento";
                cboDepartamento.ValueMember = "id_departamento";
                cboDepartamento.DataSource = departamentos;
                cboDepartamento.SelectedValue = 0;

                // Se usa otra tabla para que ambos combos tengan selección independiente.
                DataTable deptosFormacion = departamentos.Copy();
                cboDeptoFormacion.DisplayMember = "departamento";
                cboDeptoFormacion.ValueMember = "id_departamento";
                cboDeptoFormacion.DataSource = deptosFormacion;
                cboDeptoFormacion.SelectedValue = 0;
            }

            DataTable dtCargos = ControllerColaboradores.ObtenerCargos();
            if (dtCargos != null)
            {
                DataTable cargos = dtCargos.Copy();
                DataRow opcion = cargos.NewRow();
                opcion["id_cargo"] = 0;
                opcion["cargo"] = "Seleccione un cargo...";
                cargos.Rows.InsertAt(opcion, 0);

                cboCargo.DisplayMember = "cargo";
                cboCargo.ValueMember = "id_cargo";
                cboCargo.DataSource = cargos;
                cboCargo.SelectedValue = 0;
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

            // Recuperar la referencia de la experiencia generada al registrar.
            // Debe hacerse después de cargar todas las experiencias.
            IdentificarExperienciaAutomatica();
            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());

            // Los campos manuales permanecen vacíos al abrir la edición.
            LimpiarCamposExperiencia();
        }

        // Genera la experiencia vigente a partir del cargo principal y la empresa.
        // No modifica los campos de captura manual.
        private void AgregarExperienciaActualAutomatica()
        {
            if (modoEdicion != 0)
                return;

            // Retirar la tarjeta anterior incluso si el usuario vuelve a "Seleccione...".
            if (experienciaAutomatica != null)
            {
                int indiceAnterior = listaExperiencias.IndexOf(experienciaAutomatica);
                if (indiceAnterior >= 0)
                {
                    listaExperiencias.RemoveAt(indiceAnterior);
                    editExperiencia = AjustarIndiceEdicion(editExperiencia, indiceAnterior);
                }
                experienciaAutomatica = null;
            }

            if (cboCargo.SelectedValue == null ||
                !int.TryParse(cboCargo.SelectedValue.ToString(), out int idCargo) ||
                idCargo <= 0)
            {
                RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
                return;
            }

            string cargo = cboCargo.Text.Trim();
            string empresa;
            try
            {
                empresa = ControllerColaboradores.ObtenerNombreEmpresa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la empresa: " + ex.Message,
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
                return;
            }

            if (!string.IsNullOrWhiteSpace(cargo) && !string.IsNullOrWhiteSpace(empresa))
            {
                var nueva = new
                {
                    Cargo = cargo,
                    Entidad = empresa.Trim(),
                    AnioInicio = DateTime.Now.Year,
                    AnioFin = (int?)null,
                    EsActual = true
                };
                listaExperiencias.Add(nueva);
                experienciaAutomatica = nueva;
            }

            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
        }

        // Identifica la experiencia automática ya guardada, sin cambiar la base.
        // Se compara el cargo anterior, la empresa y el año de ingreso.
        // Se protege únicamente cuando hay una coincidencia clara.
        private void IdentificarExperienciaAutomatica()
        {
            experienciaAutomatica = null;

            if (modoEdicion != 1 || !anioIngresoActual.HasValue ||
                listaExperiencias.Count == 0)
                return;

            string cargoOriginal = Normalizar(cboCargo.Text);
            string empresa;
            try
            {
                empresa = Normalizar(ControllerColaboradores.ObtenerNombreEmpresa());
            }
            catch
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(cargoOriginal) ||
                string.IsNullOrWhiteSpace(empresa))
                return;

            var coincidencias = listaExperiencias.Where(e =>
                string.Equals(Normalizar((string)e.Cargo), cargoOriginal,
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(Normalizar((string)e.Entidad), empresa,
                    StringComparison.OrdinalIgnoreCase) &&
                (int)e.AnioInicio == anioIngresoActual.Value &&
                (int?)e.AnioFin == null).ToList();

            if (coincidencias.Count == 1)
                experienciaAutomatica = coincidencias[0];
        }

        // Al cambiar el cargo, solo se actualiza la experiencia automática.
        // No escribe nada en los campos de experiencia manual.
        private void ActualizarCargoExperienciaAutomatica()
        {
            if (modoEdicion != 1 || experienciaAutomatica == null)
                return;

            if (cboCargo.SelectedValue == null ||
                !int.TryParse(cboCargo.SelectedValue.ToString(), out int idCargo) ||
                idCargo <= 0)
                return;

            int indice = listaExperiencias.IndexOf(experienciaAutomatica);
            if (indice < 0)
                return;

            dynamic anterior = experienciaAutomatica;
            string cargoNuevo = Normalizar(cboCargo.Text);
            string entidad = (string)anterior.Entidad;
            int inicio = (int)anterior.AnioInicio;

            // Mantener los datos originales de la experiencia vigente.
            var actualizada = new
            {
                Cargo = cargoNuevo,
                Entidad = entidad,
                AnioInicio = inicio,
                AnioFin = (int?)null,
                EsActual = true
            };

            listaExperiencias[indice] = actualizada;
            experienciaAutomatica = actualizada;
            editExperiencia = AjustarIndiceEdicion(editExperiencia, indice);

            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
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
                        AnioFin = r["anio_fin"] == DBNull.Value ? Convert.ToInt32(r["anio_inicio"]) : Convert.ToInt32(r["anio_fin"]),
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

        // Validaciones centralizadas para impedir datos inválidos, incluso si se pegan.
        private bool ErrorCampo(Control control, string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control?.Focus();
            return false;
        }

        private static string Normalizar(string valor)
        {
            return Regex.Replace((valor ?? "").Trim(), @"\s+", " ");
        }

        private static bool NombreValido(string valor)
        {
            valor = Normalizar(valor);
            return valor.Length >= 3 && valor.Length <= 100 &&
                Regex.IsMatch(valor, @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$");
        }

        private static bool TelefonoValido(string valor)
        {
            return Regex.IsMatch((valor ?? "").Trim(), @"^[267]\d{3}-\d{4}$");
        }

        private static bool DuiValido(string valor)
        {
            return Regex.IsMatch((valor ?? "").Trim(), @"^\d{8}-\d$");
        }

        private bool ValidarPrincipal()
        {
            if (!NombreValido(txtNombre.Text))
                return ErrorCampo(txtNombre, "Ingrese un nombre válido (3 a 100 caracteres, solo letras, espacios, apóstrofes o guiones).");
            if (!TelefonoValido(txtTelefono.Text))
                return ErrorCampo(txtTelefono, "El teléfono debe tener el formato 0000-0000 y comenzar por 2, 6 o 7.");
            if (!DuiValido(txtDui.Text))
                return ErrorCampo(txtDui, "El DUI debe tener el formato 00000000-0.");
            string correo = (txtEmail.Text ?? "").Trim();
            if (correo.Length > 254 || !Validaciones.EsCorreoValido(correo) ||
                !Regex.IsMatch(correo, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return ErrorCampo(txtEmail, "Ingrese un correo electrónico válido (máximo 254 caracteres).");
            if ((txtObjetivo.Text ?? "").Trim().Length > 300)
                return ErrorCampo(txtObjetivo, "El objetivo profesional no puede superar 300 caracteres.");
            if (cboDepartamento.SelectedValue == null ||
                !int.TryParse(cboDepartamento.SelectedValue.ToString(), out int departamento) || departamento <= 0)
                return ErrorCampo(cboDepartamento, "Seleccione un departamento válido.");
            if (cboCargo.SelectedValue == null ||
                !int.TryParse(cboCargo.SelectedValue.ToString(), out int cargo) || cargo <= 0)
                return ErrorCampo(cboCargo, "Seleccione un cargo válido.");
            if (fotoBytes != null && fotoBytes.Length > 2 * 1024 * 1024)
                return ErrorCampo(btnSubirFoto, "La fotografía no puede superar los 2 MB.");
            return true;
        }

        // Evita valores compuestos solo por números o símbolos y caracteres de control.
        private static bool TextoDescriptivoValido(string texto, int minimo, int maximo)
        {
            texto = Normalizar(texto);
            return texto.Length >= minimo && texto.Length <= maximo &&
                   Regex.IsMatch(texto, @"\p{L}") &&
                   !Regex.IsMatch(texto, @"[\p{Cc}<>]");
        }

        private bool ValidarListas()
        {
            int actual = DateTime.Now.Year;
            foreach (dynamic f in listaFormaciones)
            {
                int? departamentoFormacion = (int?)f.IdDepto;
                if (!departamentoFormacion.HasValue || departamentoFormacion.Value <= 0)
                    return ErrorCampo(cboDeptoFormacion,
                        "Todas las formaciones académicas deben tener un departamento seleccionado.");

                if (string.IsNullOrWhiteSpace((string)f.Institucion) ||
                    string.IsNullOrWhiteSpace((string)f.Titulo) ||
                    f.AnioInicio < 1950 || f.AnioInicio > actual ||
                    f.AnioFin < f.AnioInicio || f.AnioFin > actual)
                    return ErrorCampo(txtInstitucion, "Hay una formación académica con datos o años inválidos.");
            }
            foreach (dynamic e in listaExperiencias)
            {
                int? fin = (int?)e.AnioFin;
                if (string.IsNullOrWhiteSpace((string)e.Cargo) ||
                    string.IsNullOrWhiteSpace((string)e.Entidad) ||
                    e.AnioInicio < 1950 || e.AnioInicio > actual ||
                    (fin.HasValue && (fin.Value < e.AnioInicio || fin.Value > actual)))
                    return ErrorCampo(txtCargo, "Hay una experiencia laboral con datos o años inválidos.");
            }
            foreach (string habilidad in listaHabilidades)
            {
                if (!TextoDescriptivoValido(habilidad, 2, 100))
                    return ErrorCampo(txtHabilidad, "Hay una habilidad inválida en la lista.");
            }
            foreach (dynamic competencia in listaCompetencias)
            {
                if (!TextoDescriptivoValido((string)competencia.Nombre, 2, 100) ||
                    (int)competencia.IdDominio < 1 || (int)competencia.IdDominio > 3)
                    return ErrorCampo(txtCompetencia, "Hay una competencia o nivel de dominio inválido.");
            }
            foreach (dynamic r in listaReferencias)
            {
                if (!NombreValido((string)r.Nombre) || !TelefonoValido((string)r.Telefono) ||
                    (int)r.IdTipoRef < 1 || (int)r.IdTipoRef > 2)
                    return ErrorCampo(txtNombreRef, "Hay una referencia con nombre, teléfono o tipo inválido.");
            }
            return true;
        }

        private void ConfigurarEventosYValidaciones()
        {
            txtNombre.KeyPress += (s, e) =>
            {
                if (!char.IsLetter(e.KeyChar) &&
                    !char.IsControl(e.KeyChar) &&
                    e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '\'')
                    e.Handled = true;
            };

            txtTelefono.KeyPress += (s, e) =>
                AplicarMascara(txtTelefono, e, 4);

            // Mismo formato automático 0000-0000 para referencias.
            txtTelefonoRef.KeyPress += (s, e) =>
                AplicarMascara(txtTelefonoRef, e, 4);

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
            {
                if (modoEdicion == 1)
                    ToggleEstado(btnInactivo, btnActivo, 2);
            };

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
            if (modoEdicion == 0 && v == 2) return;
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

        // Agregar elementos a las listas

        private void BtnAgregarFormacion_Click(object s, EventArgs e)
        {
            string institucion = Normalizar(txtInstitucion.Text);
            string titulo = Normalizar(txtTituloAcademico.Text);
            if (!TextoDescriptivoValido(institucion, 2, 150))
            { ErrorCampo(txtInstitucion, "La institución debe tener entre 2 y 150 caracteres."); return; }
            if (!TextoDescriptivoValido(titulo, 2, 150))
            { ErrorCampo(txtTituloAcademico, "El título debe tener entre 2 y 150 caracteres."); return; }
            int actual = DateTime.Now.Year;
            if (!int.TryParse(txtAnioInicioFormacion.Text.Trim(), out int inicio) || inicio < 1950 || inicio > actual)
            { ErrorCampo(txtAnioInicioFormacion, $"Ingrese un año de inicio entre 1950 y {actual}."); return; }
            if (!int.TryParse(txtAnioFinFormacion.Text.Trim(), out int fin) || fin < inicio || fin > actual)
            { ErrorCampo(txtAnioFinFormacion, $"El año de finalización debe estar entre {inicio} y {actual}."); return; }
            if (listaFormaciones.Where((f, i) => i != editFormacion).Any(f =>
                string.Equals((string)f.Institucion, institucion, StringComparison.OrdinalIgnoreCase) &&
                string.Equals((string)f.Titulo, titulo, StringComparison.OrdinalIgnoreCase) &&
                (int)f.AnioInicio == inicio && (int)f.AnioFin == fin))
            { ErrorCampo(txtTituloAcademico, "Esta formación académica ya está agregada."); return; }
            // El departamento de formación es obligatorio, también al editar.
            if (cboDeptoFormacion.SelectedValue == null ||
                !int.TryParse(cboDeptoFormacion.SelectedValue.ToString(), out int id) ||
                id <= 0)
            {
                ErrorCampo(cboDeptoFormacion,
                    "Debe seleccionar un departamento para agregar la formación académica.");
                return;
            }
            int? idDepto = id;
            var formacion = new
            {
                Institucion = institucion,
                Titulo = titulo,
                AnioInicio = inicio,
                AnioFin = fin,
                IdDepto = idDepto
            };
            if (editFormacion >= 0) listaFormaciones[editFormacion] = formacion;
            else listaFormaciones.Add(formacion);
            editFormacion = -1;
            RenderizarLista(tlpItemsFormacion, GetDescripcionesFormaciones());
            LimpiarCamposFormacion();
        }


        private void BtnAgregarExperiencia_Click(object s, EventArgs e)
        {
            string cargo = Normalizar(txtCargo.Text);
            string empresa = Normalizar(txtEntidad.Text);
            if (!TextoDescriptivoValido(cargo, 2, 120))
            { ErrorCampo(txtCargo, "El cargo debe tener entre 2 y 120 caracteres."); return; }
            if (!TextoDescriptivoValido(empresa, 2, 150))
            { ErrorCampo(txtEntidad, "La empresa debe tener entre 2 y 150 caracteres."); return; }
            int actual = DateTime.Now.Year;
            if (!int.TryParse(txtAnioInicioExp.Text.Trim(), out int inicio) || inicio < 1950 || inicio > actual)
            { ErrorCampo(txtAnioInicioExp, $"El año de inicio debe estar entre 1950 y {actual}."); return; }
            string textoFin = txtAnioFinExp.Text.Trim();
            bool esActual = string.Equals(textoFin, "Actualidad", StringComparison.OrdinalIgnoreCase);
            int fin = 0;
            if (!esActual && (!int.TryParse(textoFin, out fin) || fin < inicio || fin > actual))
            { ErrorCampo(txtAnioFinExp, $"Escriba 'Actualidad' o un año entre {inicio} y {actual}."); return; }
            int? anioFin = esActual ? (int?)null : fin;
            if (listaExperiencias.Where((e, i) => i != editExperiencia).Any(e =>
                string.Equals((string)e.Cargo, cargo, StringComparison.OrdinalIgnoreCase) &&
                string.Equals((string)e.Entidad, empresa, StringComparison.OrdinalIgnoreCase) &&
                (int)e.AnioInicio == inicio && (int?)e.AnioFin == anioFin))
            { ErrorCampo(txtCargo, "Esta experiencia laboral ya está agregada."); return; }
            var experiencia = new
            {
                Cargo = cargo,
                Entidad = empresa,
                AnioInicio = inicio,
                AnioFin = anioFin,
                EsActual = esActual
            };
            if (editExperiencia >= 0)
            {
                if (ReferenceEquals(listaExperiencias[editExperiencia], experienciaAutomatica))
                {
                    ErrorCampo(txtCargo, "La experiencia automática no se puede editar desde esta sección.");
                    return;
                }
                listaExperiencias[editExperiencia] = experiencia;
            }
            else listaExperiencias.Add(experiencia);
            editExperiencia = -1;
            RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
            LimpiarCamposExperiencia();
        }


        private void BtnAgregarHabilidad_Click(object s, EventArgs e)
        {
            string hab = Normalizar(txtHabilidad.Text);
            if (!TextoDescriptivoValido(hab, 2, 100))
            { ErrorCampo(txtHabilidad, "La habilidad debe tener entre 2 y 100 caracteres."); return; }
            if (listaHabilidades.Where((h, i) => i != editHabilidad).Any(h => string.Equals(h, hab, StringComparison.OrdinalIgnoreCase)))
            { ErrorCampo(txtHabilidad, "Esta habilidad ya fue agregada."); return; }
            if (editHabilidad >= 0) listaHabilidades[editHabilidad] = hab;
            else listaHabilidades.Add(hab);
            editHabilidad = -1;
            RenderizarChips(flpHabilidades, GetDescripcionesHabilidades());
            txtHabilidad.Clear();
        }


        private void BtnAgregarCompetencia_Click(object s, EventArgs e)
        {
            string nombre = Normalizar(txtCompetencia.Text);
            if (!TextoDescriptivoValido(nombre, 2, 100))
            { ErrorCampo(txtCompetencia, "La competencia debe tener entre 2 y 100 caracteres."); return; }
            if (listaCompetencias.Where((c, i) => i != editCompetencia).Any(c => string.Equals((string)c.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
            { ErrorCampo(txtCompetencia, "Esta competencia ya fue agregada. Elimine la anterior para cambiar su dominio."); return; }
            var competencia = new { Nombre = nombre, IdDominio = dominioSeleccionado };
            if (editCompetencia >= 0) listaCompetencias[editCompetencia] = competencia;
            else listaCompetencias.Add(competencia);
            editCompetencia = -1;
            RenderizarLista(tlpItemsCompetencias, GetDescripcionesCompetencias());
            txtCompetencia.Clear();
        }


        private void BtnAgregarReferencia_Click(object s, EventArgs e)
        {
            string nombre = Normalizar(txtNombreRef.Text);
            string telefono = (txtTelefonoRef.Text ?? "").Trim();
            if (!NombreValido(nombre))
            { ErrorCampo(txtNombreRef, "Ingrese un nombre de referencia válido (3 a 100 caracteres)."); return; }
            if (!TelefonoValido(telefono))
            { ErrorCampo(txtTelefonoRef, "El teléfono de referencia debe tener el formato 0000-0000 y comenzar por 2, 6 o 7."); return; }
            if (listaReferencias.Where((r, i) => i != editReferencia).Any(r => string.Equals((string)r.Nombre, nombre, StringComparison.OrdinalIgnoreCase)
                && string.Equals((string)r.Telefono, telefono, StringComparison.OrdinalIgnoreCase)))
            { ErrorCampo(txtNombreRef, "Esta referencia ya fue agregada."); return; }
            var referencia = new { Nombre = nombre, Telefono = telefono, IdTipoRef = tipoRefSeleccionado };
            if (editReferencia >= 0) listaReferencias[editReferencia] = referencia;
            else listaReferencias.Add(referencia);
            editReferencia = -1;
            RenderizarLista(tlpItemsReferencias, GetDescripcionesReferencias());
            LimpiarCamposReferencia();
        }


        // Textos que se muestran en las tarjetas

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

        // Mostrar las tarjetas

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

                bool protegida = panel == tlpItemsExperiencia &&
                    idx < listaExperiencias.Count &&
                    ReferenceEquals(listaExperiencias[idx], experienciaAutomatica);

                var card = CrearTarjetaVisual(
                    desc[i],
                    protegida ? (Action)(() => { }) : () => EliminarItem(panel, idx),
                    protegida ? (Action)(() => { }) : () => EditarItem(panel, idx));

                if (protegida)
                {
                    card.Cursor = Cursors.Default;
                    foreach (Control control in card.Controls)
                    {
                        control.Cursor = Cursors.Default;
                        if (control is Button botonEliminar)
                            botonEliminar.Visible = false;
                    }
                }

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
                    () => EliminarItem(panel, idx),
                    () => EditarItem(panel, idx));

                panel.Controls.Add(chip);
            }

            ActualizarBadges();
        }

        // Clic en la tarjeta: cargar los valores originales sin eliminarlos.
        private void EditarItem(Control p, int idx)
        {
            if (p == tlpItemsFormacion)
            {
                dynamic f = listaFormaciones[idx];
                editFormacion = idx;
                txtInstitucion.Text = f.Institucion;
                txtTituloAcademico.Text = f.Titulo;
                txtAnioInicioFormacion.Text = f.AnioInicio.ToString();
                txtAnioFinFormacion.Text = f.AnioFin.ToString();
                if (f.IdDepto != null) cboDeptoFormacion.SelectedValue = (int)f.IdDepto;
                txtInstitucion.Focus();
            }
            else if (p == tlpItemsExperiencia)
            {
                // La experiencia creada desde el cargo principal no se edita aquí.
                if (ReferenceEquals(listaExperiencias[idx], experienciaAutomatica))
                {
                    MessageBox.Show(
                        "Esta experiencia se genera automáticamente a partir del cargo seleccionado. Para cambiarla, modifique el cargo principal.",
                        "Experiencia automática",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                dynamic ex = listaExperiencias[idx];
                editExperiencia = idx;
                txtCargo.Text = ex.Cargo;
                txtEntidad.Text = ex.Entidad;
                txtAnioInicioExp.Text = ex.AnioInicio.ToString();
                txtAnioFinExp.Text = (bool)ex.EsActual ? "Actualidad" : ex.AnioFin.ToString();
                txtCargo.Focus();
            }
            else if (p == flpHabilidades)
            {
                editHabilidad = idx;
                txtHabilidad.Text = listaHabilidades[idx];
                txtHabilidad.Focus();
            }
            else if (p == tlpItemsCompetencias)
            {
                dynamic co = listaCompetencias[idx];
                editCompetencia = idx;
                txtCompetencia.Text = co.Nombre;
                int nivel = (int)co.IdDominio;
                ToggleDominio(nivel == 1 ? btnBasico : nivel == 2 ? btnIntermedio : btnAvanzado, nivel);
                txtCompetencia.Focus();
            }
            else if (p == tlpItemsReferencias)
            {
                dynamic re = listaReferencias[idx];
                editReferencia = idx;
                txtNombreRef.Text = re.Nombre;
                txtTelefonoRef.Text = re.Telefono;
                int tipo = (int)re.IdTipoRef;
                ToggleTipoRef(tipo == 1 ? btnPersonal : btnLaboral,
                    tipo == 1 ? btnLaboral : btnPersonal, tipo);
                txtNombreRef.Focus();
            }
        }

        private static int AjustarIndiceEdicion(int actual, int eliminado)
        {
            if (actual == eliminado) return -1;
            return actual > eliminado ? actual - 1 : actual;
        }

        private void EliminarItem(Control p, int idx)
        {
            // Validar la tarjeta antes de mostrar la confirmación.
            if (p == tlpItemsFormacion && (idx < 0 || idx >= listaFormaciones.Count)) return;
            if (p == tlpItemsExperiencia)
            {
                if (idx < 0 || idx >= listaExperiencias.Count) return;
                if (ReferenceEquals(listaExperiencias[idx], experienciaAutomatica)) return;
            }
            if (p == flpHabilidades && (idx < 0 || idx >= listaHabilidades.Count)) return;
            if (p == tlpItemsCompetencias && (idx < 0 || idx >= listaCompetencias.Count)) return;
            if (p == tlpItemsReferencias && (idx < 0 || idx >= listaReferencias.Count)) return;
            if (p != tlpItemsFormacion && p != tlpItemsExperiencia &&
                p != flpHabilidades && p != tlpItemsCompetencias &&
                p != tlpItemsReferencias) return;

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea eliminar?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes)
                return;

            if (p == tlpItemsFormacion)
            {
                listaFormaciones.RemoveAt(idx);
                editFormacion = -1;
                LimpiarCamposFormacion();
                RenderizarLista(tlpItemsFormacion, GetDescripcionesFormaciones());
            }
            else if (p == tlpItemsExperiencia)
            {
                // La experiencia automática no se puede eliminar desde esta tarjeta.
                if (ReferenceEquals(listaExperiencias[idx], experienciaAutomatica))
                {
                    MessageBox.Show(
                        "La experiencia automática se actualiza al cambiar el cargo principal y no se puede eliminar desde aquí.",
                        "Experiencia automática",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                listaExperiencias.RemoveAt(idx);
                editExperiencia = -1;
                LimpiarCamposExperiencia();
                RenderizarLista(tlpItemsExperiencia, GetDescripcionesExperiencias());
            }
            else if (p == flpHabilidades)
            {
                listaHabilidades.RemoveAt(idx);
                editHabilidad = -1;
                txtHabilidad.Clear();
                RenderizarChips(flpHabilidades, GetDescripcionesHabilidades());
            }
            else if (p == tlpItemsCompetencias)
            {
                listaCompetencias.RemoveAt(idx);
                editCompetencia = -1;
                txtCompetencia.Clear();
                ToggleDominio(btnIntermedio, 2);
                RenderizarLista(tlpItemsCompetencias, GetDescripcionesCompetencias());
            }
            else if (p == tlpItemsReferencias)
            {
                listaReferencias.RemoveAt(idx);
                editReferencia = -1;
                LimpiarCamposReferencia();
                ToggleTipoRef(btnPersonal, btnLaboral, 1);
                RenderizarLista(tlpItemsReferencias, GetDescripcionesReferencias());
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
            Action r,
            Action editar)
        {
            var i = new Panel
            {
                Height = 42,
                BackColor = Color.FromArgb(245, 242, 234),
                Margin = new Padding(0, 0, 0, 6),
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            var etiqueta = new Label
            {
                Dock = DockStyle.Fill,
                Text = t,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(110, 110, 110),
                Padding = new Padding(12, 10, 0, 0),
                Cursor = Cursors.Hand
            };
            etiqueta.Click += (s, e) => editar();
            i.Click += (s, e) => editar();
            i.Cursor = Cursors.Hand;
            i.Controls.Add(etiqueta);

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
            Action r,
            Action editar)
        {
            var c = new FlowLayoutPanel
            {
                AutoSize = true,
                BackColor = Color.FromArgb(253, 243, 205),
                Margin = new Padding(0, 0, 8, 8),
                Padding = new Padding(10, 0, 4, 0)
            };

            var etiquetaChip = new Label
            {
                AutoSize = true,
                Text = t,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 5, 4, 5),
                Cursor = Cursors.Hand
            };
            etiquetaChip.Click += (s, e) => editar();
            c.Click += (s, e) => editar();
            c.Cursor = Cursors.Hand;
            c.Controls.Add(etiquetaChip);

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

        // Fotografía del colaborador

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

        private void BtnSubirFoto_Click(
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

        // Limpiar campos

        private void LimpiarCamposFormacion()
        {
            txtInstitucion.Clear();
            txtTituloAcademico.Clear();
            txtAnioInicioFormacion.Clear();
            txtAnioFinFormacion.Clear();

            // Reiniciar el departamento al valor "Seleccione..."
            if (cboDeptoFormacion.Items.Count > 0)
                cboDeptoFormacion.SelectedIndex = 0;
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

        // Guardar o actualizar

        // Comprueba que todas las secciones obligatorias tengan al menos un registro.
        private bool ValidarListasObligatorias()
        {
            if (listaFormaciones.Count == 0)
                return ErrorCampo(txtInstitucion, "Debe agregar al menos una formación académica.");

            if (listaExperiencias.Count == 0)
                return ErrorCampo(txtCargo, "Debe agregar al menos una experiencia profesional.");

            if (listaHabilidades.Count == 0)
                return ErrorCampo(txtHabilidad, "Debe agregar al menos una habilidad.");

            if (listaCompetencias.Count == 0)
                return ErrorCampo(txtCompetencia, "Debe agregar al menos una competencia.");

            if (listaReferencias.Count == 0)
                return ErrorCampo(txtNombreRef, "Debe agregar al menos una referencia.");

            return true;
        }

        private void BtnGuardar_Click(
            object sender,
            EventArgs e)
        {
            if (!ValidarPrincipal() || !ValidarListasObligatorias() || !ValidarListas()) return;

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
                            ? "Actualizado exitosamente"
                            : "Registrado exitosamente";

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
                            "Error en listas secundarias.",
                            "Advertencia");
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Error al guardar principal.",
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
            editFormacion = editExperiencia = editHabilidad = editCompetencia = editReferencia = -1;
            listaHabilidades.Clear();
            listaCompetencias.Clear();
            listaReferencias.Clear();

            ActualizarBadges();
        }

        private void BtnCancelar_Click(
            object s,
            EventArgs e)
        {
            this.Hide();
        }
        // Estos eventos mantienen la conexión con el diseñador de Windows Forms.
        private void btnAgregarFormacion_Click(object sender, EventArgs e) => BtnAgregarFormacion_Click(sender, e);
        private void btnAgregarExperiencia_Click(object sender, EventArgs e) => BtnAgregarExperiencia_Click(sender, e);
        private void btnAgregarHabilidad_Click(object sender, EventArgs e) => BtnAgregarHabilidad_Click(sender, e);
        private void btnAgregarCompetencia_Click(object sender, EventArgs e) => BtnAgregarCompetencia_Click(sender, e);
        private void btnAgregarReferencia_Click(object sender, EventArgs e) => BtnAgregarReferencia_Click(sender, e);
        private void btnSubirFoto_Click(object sender, EventArgs e) => BtnSubirFoto_Click(sender, e);
        private void btnGuardar_Click(object sender, EventArgs e) => BtnGuardar_Click(sender, e);
        private void btnCancelar_Click(object sender, EventArgs e) => BtnCancelar_Click(sender, e);

    }
}
