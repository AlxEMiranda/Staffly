using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Staffly.Utilidades
{
    public static class SesionLocal
    {
        private static readonly string Ruta =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigSesion.Dat");

        private class DatosSesion
        {
            public int IdUsuario { get; set; }
            public DateTime Expira { get; set; }
        }

        // Guarda la sesión cifrada, válida por la cantidad de días indicada
        public static void Guardar(int idUsuario, int diasValidez = 7)
        {
            try
            {
                var datos = new DatosSesion
                {
                    IdUsuario = idUsuario,
                    Expira = DateTime.UtcNow.AddDays(diasValidez)
                };
                byte[] plano = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(datos));
                byte[] cifrado = ProtectedData.Protect(plano, null, DataProtectionScope.CurrentUser);
                File.WriteAllBytes(Ruta, cifrado);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar sesión: {ex.Message}");
            }
        }

        // Devuelve el id del usuario guardado, o null si no hay sesión válida
        public static int? Leer()
        {
            try
            {
                if (!File.Exists(Ruta)) return null;

                byte[] cifrado = File.ReadAllBytes(Ruta);
                byte[] plano = ProtectedData.Unprotect(cifrado, null, DataProtectionScope.CurrentUser);
                var datos = JsonSerializer.Deserialize<DatosSesion>(Encoding.UTF8.GetString(plano));

                if (datos == null || datos.Expira < DateTime.UtcNow || datos.IdUsuario <= 0)
                {
                    Borrar();
                    return null;
                }
                return datos.IdUsuario;
            }
            catch
            {
                // Archivo manipulado, corrupto o de otro usuario de Windows
                Borrar();
                return null;
            }
        }

        public static void Borrar()
        {
            try { if (File.Exists(Ruta)) File.Delete(Ruta); }
            catch { }
        }
    }
}