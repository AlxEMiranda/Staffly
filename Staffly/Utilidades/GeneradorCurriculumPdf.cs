
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Data;
using System.Linq;

namespace Staffly.Utilidades
{
    internal static class GeneradorCurriculumPdf
    {
        // Colores del currículum
        private const string Azul = "#365A78";
        private const string Gris = "#64748B";

        // ============================================================
        // MÉTODO PRINCIPAL PARA GENERAR EL PDF
        // ============================================================
        public static void Generar(
            string ruta,
            DataTable colaborador,
            DataTable experiencias,
            DataTable formaciones,
            DataTable habilidades,
            DataTable competencias)
        {
            // Validar que existan datos
            if (colaborador == null || colaborador.Rows.Count == 0)
            {
                throw new Exception(
                    "No se encontraron los datos del colaborador.");
            }

            if (string.IsNullOrWhiteSpace(ruta))
            {
                throw new Exception(
                    "La ruta del documento PDF no es válida.");
            }

            // Obtener datos principales
            DataRow datos = colaborador.Rows[0];

            string nombre = Valor(datos, "nombre");
            string telefono = Valor(datos, "telefono");
            string correo = Valor(datos, "correo");
            string objetivo = Valor(datos, "objetivo");
            string cargo = Valor(datos, "cargo");

            if (string.IsNullOrWhiteSpace(cargo))
            {
                cargo = Valor(datos, "nombre_cargo");
            }

            // ========================================================
            // CONFIGURACIÓN DE QUESTPDF
            // ========================================================

            // Utilizar esta licencia únicamente si se cumplen
            // las condiciones de QuestPDF Community.
            QuestPDF.Settings.License = LicenseType.Community;

            // ========================================================
            // CREACIÓN DEL DOCUMENTO
            // ========================================================
            Document.Create(documento =>
            {
                documento.Page(pagina =>
                {
                    // Tamaño de hoja A4
                    pagina.Size(PageSizes.A4);

                    // Márgenes
                    pagina.Margin(42);

                    // Fuente principal
                    // Se utiliza Lato porque QuestPDF ya la tiene
                    // registrada y no depende de Arial de Windows.
                    pagina.DefaultTextStyle(x =>
                        x.FontFamily("Lato")
                         .FontSize(10)
                         .FontColor(Colors.Grey.Darken3));

                    // Contenido principal
                    pagina.Content().Column(columna =>
                    {
                        columna.Spacing(13);

                        // ============================================
                        // NOMBRE DEL COLABORADOR
                        // ============================================
                        columna.Item()
                            .Text(nombre.ToUpperInvariant())
                            .FontSize(22)
                            .Bold()
                            .FontColor(Azul);

                        // ============================================
                        // CARGO PROFESIONAL
                        // ============================================
                        if (!string.IsNullOrWhiteSpace(cargo))
                        {
                            columna.Item()
                                .Text(cargo)
                                .FontSize(12)
                                .SemiBold()
                                .FontColor(Gris);
                        }

                        // ============================================
                        // INFORMACIÓN DE CONTACTO
                        // ============================================
                        string contacto = string.Join(
                            "  |  ",
                            new[] { telefono, correo }
                                .Where(x =>
                                    !string.IsNullOrWhiteSpace(x)));

                        if (!string.IsNullOrWhiteSpace(contacto))
                        {
                            columna.Item()
                                .Text(contacto)
                                .FontSize(9);
                        }

                        // Línea divisoria
                        columna.Item()
                            .LineHorizontal(1)
                            .LineColor(Azul);

                        // ============================================
                        // PERFIL PROFESIONAL
                        // ============================================
                        if (!string.IsNullOrWhiteSpace(objetivo))
                        {
                            Seccion(
                                columna,
                                "PERFIL PROFESIONAL");

                            columna.Item()
                                .Text(objetivo);
                        }

                        // ============================================
                        // EXPERIENCIA LABORAL
                        // ============================================
                        if (experiencias != null &&
                            experiencias.Rows.Count > 0)
                        {
                            Seccion(
                                columna,
                                "EXPERIENCIA LABORAL");

                            foreach (DataRow r in experiencias.Rows)
                            {
                                string puesto = Valor(r, "cargo");
                                string empresa = Valor(r, "institucion");
                                string periodo = Periodo(r);

                                columna.Item().Column(item =>
                                {
                                    item.Spacing(2);

                                    // Puesto desempeñado
                                    if (!string.IsNullOrWhiteSpace(puesto))
                                    {
                                        item.Item()
                                            .Text(puesto)
                                            .SemiBold();
                                    }

                                    // Nombre de la empresa
                                    if (!string.IsNullOrWhiteSpace(empresa))
                                    {
                                        item.Item()
                                            .Text(empresa);
                                    }

                                    // Período laboral
                                    if (!string.IsNullOrWhiteSpace(periodo))
                                    {
                                        item.Item()
                                            .Text(periodo)
                                            .FontSize(9)
                                            .FontColor(Gris);
                                    }
                                });
                            }
                        }

                        // ============================================
                        // FORMACIÓN ACADÉMICA
                        // ============================================
                        if (formaciones != null &&
                            formaciones.Rows.Count > 0)
                        {
                            Seccion(
                                columna,
                                "FORMACIÓN ACADÉMICA");

                            foreach (DataRow r in formaciones.Rows)
                            {
                                string titulo = Valor(r, "titulo");
                                string institucion =
                                    Valor(r, "institucion");
                                string periodo = Periodo(r);

                                columna.Item().Column(item =>
                                {
                                    item.Spacing(2);

                                    // Título académico
                                    if (!string.IsNullOrWhiteSpace(titulo))
                                    {
                                        item.Item()
                                            .Text(titulo)
                                            .SemiBold();
                                    }

                                    // Institución educativa
                                    if (!string.IsNullOrWhiteSpace(institucion))
                                    {
                                        item.Item()
                                            .Text(institucion);
                                    }

                                    // Años de estudio
                                    if (!string.IsNullOrWhiteSpace(periodo))
                                    {
                                        item.Item()
                                            .Text(periodo)
                                            .FontSize(9)
                                            .FontColor(Gris);
                                    }
                                });
                            }
                        }

                        // ============================================
                        // HABILIDADES
                        // ============================================
                        if (habilidades != null &&
                            habilidades.Rows.Count > 0)
                        {
                            string listaHabilidades = string.Join(
                                "  •  ",
                                habilidades.AsEnumerable()
                                    .Select(r =>
                                        Valor(r, "habilidad"))
                                    .Where(x =>
                                        !string.IsNullOrWhiteSpace(x)));

                            if (!string.IsNullOrWhiteSpace(listaHabilidades))
                            {
                                Seccion(
                                    columna,
                                    "HABILIDADES");

                                columna.Item()
                                    .Text(listaHabilidades);
                            }
                        }

                        // ============================================
                        // COMPETENCIAS
                        // ============================================
                        if (competencias != null &&
                            competencias.Rows.Count > 0)
                        {
                            Seccion(
                                columna,
                                "COMPETENCIAS");

                            foreach (DataRow r in competencias.Rows)
                            {
                                string competencia =
                                    Valor(r, "competencia");

                                if (string.IsNullOrWhiteSpace(competencia))
                                    continue;

                                // Obtener nivel de dominio
                                int.TryParse(
                                    Valor(r, "id_dominio"),
                                    out int nivel);

                                string dominio = nivel == 1
                                    ? "Básico"
                                    : nivel == 2
                                        ? "Intermedio"
                                        : nivel == 3
                                            ? "Avanzado"
                                            : "";

                                string descripcion = competencia;

                                if (!string.IsNullOrWhiteSpace(dominio))
                                {
                                    descripcion +=
                                        " (" + dominio + ")";
                                }

                                columna.Item()
                                    .Text("• " + descripcion);
                            }
                        }
                    });
                });
            }).GeneratePdf(ruta);
        }

        // ============================================================
        // MÉTODO PARA CREAR LOS TÍTULOS DE CADA SECCIÓN
        // ============================================================
        private static void Seccion(
            ColumnDescriptor columna,
            string titulo)
        {
            columna.Item()
                .PaddingTop(4)
                .Text(titulo)
                .FontSize(11)
                .Bold()
                .FontColor(Azul);
        }

        // ============================================================
        // MÉTODO PARA OBTENER DATOS DEL DATATABLE
        // ============================================================
        private static string Valor(
            DataRow fila,
            string columna)
        {
            if (fila == null ||
                !fila.Table.Columns.Contains(columna) ||
                fila[columna] == DBNull.Value)
            {
                return "";
            }

            return fila[columna]?.ToString().Trim() ?? "";
        }

        // ============================================================
        // MÉTODO PARA FORMATEAR LOS PERÍODOS
        // ============================================================
        private static string Periodo(DataRow fila)
        {
            string inicio = Valor(fila, "anio_inicio");
            string fin = Valor(fila, "anio_fin");

            if (string.IsNullOrWhiteSpace(inicio) &&
                string.IsNullOrWhiteSpace(fin))
            {
                return "";
            }

            if (string.IsNullOrWhiteSpace(inicio))
            {
                return fin;
            }

            if (string.IsNullOrWhiteSpace(fin))
            {
                return inicio;
            }

            return inicio + " – " + fin;
        }
    }
}
