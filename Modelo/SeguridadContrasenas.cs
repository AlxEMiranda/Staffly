using System;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    // Centraliza los hashes. Formato nuevo: PBKDF2$iteraciones$sal$hash.
    // Centraliza la validación y generación de hashes PBKDF2 y la compatibilidad SHA-256.
    public static class SeguridadContrasenas
    {
        private const int Iteraciones = 210000;
        private const int LongitudSal = 16;
        private const int LongitudHash = 32;

        // Ejecuta la operación indicada dentro de la responsabilidad de esta capa.
        public static bool EsSegura(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 8 || clave.Length > 128) return false;
            bool may = false, min = false, num = false, sim = false;
            foreach (char c in clave)
            {
                if (char.IsWhiteSpace(c)) return false;
                if (char.IsUpper(c)) may = true;
                else if (char.IsLower(c)) min = true;
                else if (char.IsDigit(c)) num = true;
                else sim = true;
            }
            return may && min && num && sim;
        }

        // Crea un hash PBKDF2 con sal aleatoria para una contraseña nueva.
        public static string CrearHash(string clave)
        {
            if (!EsSegura(clave)) throw new ArgumentException("La contraseña no cumple los requisitos.");
            byte[] sal = new byte[LongitudSal];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(sal);
            using (var pbkdf2 = new Rfc2898DeriveBytes(clave, sal, Iteraciones, HashAlgorithmName.SHA256))
                return "PBKDF2$" + Iteraciones + "$" + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(pbkdf2.GetBytes(LongitudHash));
        }

        // 'antiguo' indica que debe migrarse el hash después de un login correcto.
        // Compara la contraseña con el hash almacenado; admite migración desde SHA-256.
        public static bool Verificar(string clave, string almacenado, out bool antiguo)
        {
            antiguo = false;
            if (clave == null || string.IsNullOrWhiteSpace(almacenado)) return false;
            if (almacenado.StartsWith("PBKDF2$", StringComparison.Ordinal))
            {
                string[] partes = almacenado.Split('$');
                int iteraciones;
                if (partes.Length != 4 || !int.TryParse(partes[1], out iteraciones) || iteraciones < 10000 || iteraciones > 2000000) return false;
                try
                {
                    byte[] sal = Convert.FromBase64String(partes[2]);
                    byte[] esperado = Convert.FromBase64String(partes[3]);
                    if (sal.Length != LongitudSal || esperado.Length != LongitudHash) return false;
                    using (var kdf = new Rfc2898DeriveBytes(clave, sal, iteraciones, HashAlgorithmName.SHA256))
                        return IgualTiempoConstante(kdf.GetBytes(esperado.Length), esperado);
                }
                catch (FormatException) { return false; }
            }
            // Compatibilidad exclusivamente con hashes SHA-256 hexadecimales de 64 caracteres.
            if (almacenado.Length != 64) return false;
            byte[] hashAntiguo;
            try
            {
                hashAntiguo = new byte[32];
                for (int i = 0; i < 32; i++) hashAntiguo[i] = Convert.ToByte(almacenado.Substring(i * 2, 2), 16);
            }
            catch (FormatException) { return false; }
            using (var sha = SHA256.Create())
            {
                bool valido = IgualTiempoConstante(sha.ComputeHash(Encoding.UTF8.GetBytes(clave)), hashAntiguo);
                antiguo = valido;
                return valido;
            }
        }

        // Ejecuta la operación indicada dentro de la responsabilidad de esta capa.
        private static bool IgualTiempoConstante(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diferencia = 0;
            for (int i = 0; i < a.Length; i++) diferencia |= a[i] ^ b[i];
            return diferencia == 0;
        }
    }
}
