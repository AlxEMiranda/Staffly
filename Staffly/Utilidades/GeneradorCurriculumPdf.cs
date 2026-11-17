using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace Staffly.Utilidades
{
    internal static class GeneradorCurriculumPdf
    {
        public static void Generar(string ruta, DataTable colaborador, DataTable experiencias,
            DataTable formaciones, DataTable habilidades, DataTable competencias,
            DataTable referencias = null, bool incluirAnexos = false)
        {
            if (colaborador == null || colaborador.Rows.Count == 0)
                throw new InvalidOperationException("No hay datos del colaborador.");
            if (string.IsNullOrWhiteSpace(ruta)) throw new ArgumentException("Ruta inválida.");
            QuestPDF.Settings.License = LicenseType.Community;
            string temp = Path.Combine(Path.GetTempPath(), "StafflyCV_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            try
            {
                string cv = Path.Combine(temp, "cv.pdf");
                CrearCv(cv, colaborador.Rows[0], experiencias, formaciones, habilidades, competencias, referencias);
                if (!incluirAnexos) { File.Copy(cv, ruta, true); return; }
                var anexos = PrepararAnexos(temp, formaciones, habilidades);
                if (anexos.Count == 0) { File.Copy(cv, ruta, true); return; }
                using (var final = new PdfDocument())
                {
                    Importar(final, cv);
                    foreach (string anexo in anexos) Importar(final, anexo);
                    final.Save(ruta);
                }
            }
            finally { try { Directory.Delete(temp, true); } catch { } }
        }

        private static void CrearCv(string ruta, DataRow persona, DataTable experiencias,
            DataTable formaciones, DataTable habilidades, DataTable competencias, DataTable referencias)
        {
            Document.Create(doc => doc.Page(p =>
            {
                p.Size(PageSizes.Letter);
                p.Margin(42);
                p.DefaultTextStyle(x => x.FontFamily("Lato").FontSize(10).FontColor("#202020"));
                p.Content().Column(c =>
                {
                    c.Spacing(9);
                    c.Item().AlignCenter().Text(Valor(persona, "nombre").ToUpperInvariant()).Bold().FontSize(19);
                    string contacto = string.Join("  |  ", new[] { Valor(persona, "telefono"), Valor(persona, "correo") }
                        .Where(s => !string.IsNullOrWhiteSpace(s)));
                    if (contacto.Length > 0) c.Item().AlignCenter().Text(contacto).FontSize(9);
                    string cargo = Valor(persona, "cargo");
                    if (cargo.Length == 0) cargo = Valor(persona, "nombre_cargo");
                    if (cargo.Length > 0) c.Item().AlignCenter().Text(cargo).FontSize(9);
                    string objetivo = Valor(persona, "objetivo");
                    if (objetivo.Length > 0) { Seccion(c, "PERFIL PROFESIONAL"); c.Item().Text(objetivo); }
                    if (Tiene(experiencias))
                    {
                        Seccion(c, "EXPERIENCIA LABORAL");
                        foreach (DataRow r in experiencias.Rows)
                            c.Item().Column(x =>
                            {
                                x.Spacing(3);
                                x.Item().Row(f => { f.RelativeItem().Text(Valor(r, "cargo")).Bold(); f.AutoItem().Text(Periodo(r)).FontSize(9); });
                                Texto(x, Valor(r, "institucion"));
                                Texto(x, Valor(r, "descripcion"));
                            });
                    }
                    if (Tiene(formaciones))
                    {
                        Seccion(c, "EDUCACIÓN");
                        foreach (DataRow r in formaciones.Rows)
                            c.Item().Column(x =>
                            {
                                x.Spacing(3);
                                x.Item().Row(f => { f.RelativeItem().Text(Valor(r, "institucion")).Bold(); f.AutoItem().Text(Periodo(r)).FontSize(9); });
                                Texto(x, Valor(r, "titulo"));
                            });
                    }
                    if (Tiene(habilidades))
                    {
                        Seccion(c, "HABILIDADES");
                        foreach (DataRow r in habilidades.Rows)
                            Texto(c, "• " + Valor(r, "habilidad") + " — " + Valor(r, "tipo_habilidad"));
                    }
                    if (Tiene(competencias))
                    {
                        Seccion(c, "COMPETENCIAS");
                        foreach (DataRow r in competencias.Rows)
                        {
                            string n = Valor(r, "id_dominio");
                            string nivel = n == "1" ? "Básico" : n == "2" ? "Intermedio" : n == "3" ? "Avanzado" : "";
                            Texto(c, "• " + Valor(r, "competencia") + (nivel.Length > 0 ? " — " + nivel : ""));
                        }
                    }
                    if (Tiene(referencias))
                    {
                        Seccion(c, "REFERENCIAS");
                        foreach (DataRow r in referencias.Rows)
                            Texto(c, "• " + Valor(r, "nombre") + "  |  " + Valor(r, "telefono") + "  |  " +
                                (Valor(r, "id_tipo_referencia") == "2" ? "Laboral" : "Personal"));
                    }
                });
            })).GeneratePdf(ruta);
        }

        private static void Seccion(ColumnDescriptor c, string titulo)
        {
            c.Item().PaddingTop(5).Column(x =>
            {
                x.Spacing(3);
                x.Item().AlignCenter().Text(titulo).Bold().FontSize(10);
                x.Item().LineHorizontal(1).LineColor("#333333");
            });
        }
        private static void Texto(ColumnDescriptor c, string s)
        { if (!string.IsNullOrWhiteSpace(s)) c.Item().Text(s); }
        private static bool Tiene(DataTable t) => t != null && t.Rows.Count > 0;
        private static string Valor(DataRow r, string k) => r == null || !r.Table.Columns.Contains(k) ||
            r[k] == DBNull.Value ? "" : Convert.ToString(r[k]).Trim();
        private static string Periodo(DataRow r)
        {
            string a = Valor(r, "anio_inicio");
            if (!r.Table.Columns.Contains("anio_fin")) return a;
            string b = Valor(r, "anio_fin");
            if (b.Length == 0) b = "Actualidad";
            return a.Length == 0 ? b : a + " – " + b;
        }
        private static List<string> PrepararAnexos(string temp, DataTable formaciones, DataTable habilidades)
        {
            var lista = new List<string>();
            int i = 0;
            foreach (var g in new[] { new { Datos = formaciones, Tipo = "Diploma", Campo = "titulo" },
                                       new { Datos = habilidades, Tipo = "Certificado", Campo = "habilidad" } })
            {
                if (!Tiene(g.Datos)) continue;
                foreach (DataRow r in g.Datos.Rows)
                {
                    if (!r.Table.Columns.Contains("contenido") || !(r["contenido"] is byte[])) continue;
                    byte[] bytes = (byte[])r["contenido"];
                    if (bytes.Length == 0) continue;
                    if (bytes.Length > 20 * 1024 * 1024)
                        throw new InvalidOperationException("El anexo excede 20 MB: " + Valor(r, "nombre_archivo"));
                    string nombre = Valor(r, "nombre_archivo");
                    string mime = Valor(r, "tipo_mime").ToLowerInvariant();
                    bool pdf = mime.Contains("pdf") || nombre.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
                    bool imagen = mime.StartsWith("image/") || new[] { ".jpg", ".jpeg", ".png" }
                        .Any(ext => nombre.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
                    if (!pdf && !imagen) throw new InvalidOperationException("Anexo no admitido: " + nombre);
                    string destino = Path.Combine(temp, "anexo_" + (++i).ToString("D3") + ".pdf");
                    if (pdf) File.WriteAllBytes(destino, bytes);
                    else
                    {
                        string titulo = g.Tipo + " — " + Valor(r, g.Campo);
                        Document.Create(doc => doc.Page(p =>
                        {
                            p.Size(PageSizes.Letter); p.Margin(32);
                            p.Content().Column(c =>
                            {
                                c.Spacing(12);
                                c.Item().Text(titulo).Bold().FontSize(12);
                                c.Item().Image(bytes).FitArea();
                            });
                        })).GeneratePdf(destino);
                    }
                    lista.Add(destino);
                }
            }
            return lista;
        }
        private static void Importar(PdfDocument destino, string archivo)
        {
            try
            {
                using (PdfDocument origen = PdfReader.Open(archivo, PdfDocumentOpenMode.Import))
                    for (int i = 0; i < origen.PageCount; i++) destino.AddPage(origen.Pages[i]);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo incorporar el anexo PDF: " + Path.GetFileName(archivo) + ". Compruebe que no esté dañado, protegido o cifrado.", ex);
            }
        }
    }
}
