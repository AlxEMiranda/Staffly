
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Staffly.Utilidades
{
    // Gestiona la sesión local del usuario.
    // Los datos se guardan cifrados mediante DPAPI.
    public static class SesionLocal
    {
        // Carpeta de datos locales de Staffly.
        private static readonly string Carpeta =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData
                ),
                "Staffly"
            );

        // Archivo actual de sesión.
        private static readonly string Ruta =
            Path.Combine(Carpeta, "ConfigSesion.Dat");

        // Ruta utilizada por versiones anteriores.
        private static readonly string RutaAnterior =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "ConfigSesion.Dat"
            );

        // Estructura interna de los datos de sesión.
        private class DatosSesion
        {
            public int IdUsuario { get; set; }

            public DateTime Expira { get; set; }
        }

        // Guarda una sesión cifrada por un número
        // determinado de días.
        public static void Guardar(
            int idUsuario,
            int diasValidez = 7)
        {
            try
            {
                if (idUsuario <= 0 || diasValidez <= 0)
                {
                    return;
                }

                // Crear la carpeta si no existe.
                Directory.CreateDirectory(Carpeta);

                // Preparar los datos de sesión.
                DatosSesion datos = new DatosSesion
                {
                    IdUsuario = idUsuario,
                    Expira = DateTime.UtcNow.AddDays(
                        diasValidez
                    )
                };

                // Convertir los datos a JSON.
                string json =
                    JsonSerializer.Serialize(datos);

                byte[] plano =
                    Encoding.UTF8.GetBytes(json);

                // Cifrar los datos para el usuario
                // actual de Windows.
                byte[] cifrado =
                    ProtectedData.Protect(
                        plano,
                        null,
                        DataProtectionScope.CurrentUser
                    );

                // Guardar el archivo cifrado.
                File.WriteAllBytes(Ruta, cifrado);

                // Eliminar la sesión antigua
                // después de guardar la nueva.
                if (RutaAnterior != Ruta &&
                    File.Exists(RutaAnterior))
                {
                    File.Delete(RutaAnterior);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error al guardar sesión: " +
                    ex.Message
                );
            }
        }

        // Recupera el identificador del usuario
        // si la sesión todavía es válida.
        public static int? Leer()
        {
            try
            {
                // Priorizar el archivo nuevo.
                string archivo = Ruta;

                // Compatibilidad con el archivo anterior.
                if (!File.Exists(archivo))
                {
                    archivo = RutaAnterior;
                }

                if (!File.Exists(archivo))
                {
                    return null;
                }

                // Leer los datos cifrados.
                byte[] cifrado =
                    File.ReadAllBytes(archivo);

                // Descifrar utilizando DPAPI.
                byte[] plano =
                    ProtectedData.Unprotect(
                        cifrado,
                        null,
                        DataProtectionScope.CurrentUser
                    );

                // Convertir el JSON a objeto.
                DatosSesion datos =
                    JsonSerializer.Deserialize<DatosSesion>(
                        Encoding.UTF8.GetString(plano)
                    );

                // Verificar el identificador
                // y la fecha de expiración.
                if (datos == null ||
                    datos.IdUsuario <= 0 ||
                    datos.Expira <= DateTime.UtcNow)
                {
                    Borrar();
                    return null;
                }

                // Migrar una sesión antigua válida.
                if (archivo == RutaAnterior &&
                    RutaAnterior != Ruta)
                {
                    Directory.CreateDirectory(Carpeta);

                    File.WriteAllBytes(Ruta, cifrado);
                    File.Delete(RutaAnterior);
                }

                return datos.IdUsuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error al recuperar sesión: " +
                    ex.Message
                );

                Borrar();
                return null;
            }
        }

        // Elimina la sesión local.
        public static void Borrar()
        {
            try
            {
                if (File.Exists(Ruta))
                {
                    File.Delete(Ruta);
                }

                if (RutaAnterior != Ruta &&
                    File.Exists(RutaAnterior))
                {
                    File.Delete(RutaAnterior);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error al eliminar sesión: " +
                    ex.Message
                );
            }
        }
    }
}
