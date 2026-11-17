using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Staffly.Utilidades
{
    public static class Validaciones
    {
        public static bool EsVacioOBlanco(string texto) => string.IsNullOrWhiteSpace(texto);

        public static bool SoloLetras(string texto) =>
            !EsVacioOBlanco(texto) && Regex.IsMatch(texto, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]+$");

        public static bool SoloNumeros(string texto) =>
            !EsVacioOBlanco(texto) && Regex.IsMatch(texto, @"^[0-9]+$");

        public static bool EsCorreoValido(string correo) =>
            !EsVacioOBlanco(correo) && Regex.IsMatch(correo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public static bool EsTelefonoValido(string telefono) =>
            !EsVacioOBlanco(telefono) && Regex.IsMatch(telefono, @"^[\d\s+\-()]+$") &&
            telefono.Count(char.IsDigit) >= 8;

        public static bool LongitudMaxima(string texto, int longitudMaxima) =>
            longitudMaxima >= 0 && (texto ?? "").Length <= longitudMaxima;

        public static bool SoloLetrasYNumeros(string texto) =>
            !EsVacioOBlanco(texto) && Regex.IsMatch(texto, @"^[a-zA-Z0-9]+$");

        public static bool EsNombreUsuarioValido(string usuario) =>
            !EsVacioOBlanco(usuario) && Regex.IsMatch(usuario.Trim(),
                @"^[a-zA-Z0-9]+(?:[._-][a-zA-Z0-9]+)*$") &&
            usuario.Trim().Length >= 3 && usuario.Trim().Length <= 40;

        public static bool EsContrasenaSegura(string contrasena) =>
            !EsVacioOBlanco(contrasena) && contrasena.Length >= 8 && contrasena.Length <= 128 &&
            contrasena.Any(char.IsUpper) && contrasena.Any(char.IsLower) &&
            contrasena.Any(char.IsDigit) && contrasena.Any(c => !char.IsLetterOrDigit(c)) &&
            !contrasena.Any(char.IsWhiteSpace);

        public static bool CoincidenContrasenas(string contrasena, string confirmar) =>
            !EsVacioOBlanco(contrasena) && string.Equals(contrasena, confirmar, StringComparison.Ordinal);

        public static bool EsIdValido(int id) => id > 0;
        public static bool EsRolUsuarioValido(int idRol) => idRol == 1 || idRol == 2 || idRol == 3;
        public static bool EsEstadoUsuarioValido(int idEstado) => idEstado == 1 || idEstado == 2 || idEstado == 3;
        public static bool PuedeAdministrarOtroUsuario(int idActual, int idObjetivo) =>
            EsIdValido(idActual) && EsIdValido(idObjetivo) && idActual != idObjetivo;

        // No usar Random: las contraseñas deben ser impredecibles.
        public static string GenerarContrasenaSegura(int longitud = 8)
        {
            if (longitud < 8 || longitud > 128)
                throw new ArgumentOutOfRangeException(nameof(longitud), "La longitud debe estar entre 8 y 128.");

            const string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string minusculas = "abcdefghijkmnpqrstuvwxyz";
            const string numeros = "23456789";
            const string simbolos = "!@#$%&*?";
            string todos = mayusculas + minusculas + numeros + simbolos;
            char[] resultado = new char[longitud];

            using (var rng = RandomNumberGenerator.Create())
            {
                resultado[0] = mayusculas[IndiceSeguro(rng, mayusculas.Length)];
                resultado[1] = minusculas[IndiceSeguro(rng, minusculas.Length)];
                resultado[2] = numeros[IndiceSeguro(rng, numeros.Length)];
                resultado[3] = simbolos[IndiceSeguro(rng, simbolos.Length)];
                for (int i = 4; i < longitud; i++)
                    resultado[i] = todos[IndiceSeguro(rng, todos.Length)];
                for (int i = longitud - 1; i > 0; i--)
                {
                    int j = IndiceSeguro(rng, i + 1);
                    char temporal = resultado[i];
                    resultado[i] = resultado[j];
                    resultado[j] = temporal;
                }
            }
            return new string(resultado);
        }

        private static int IndiceSeguro(RandomNumberGenerator rng, int limite)
        {
            byte[] bytes = new byte[4];
            ulong rango = 1UL << 32;
            ulong maximo = rango - rango % (uint)limite;
            uint valor;
            do
            {
                rng.GetBytes(bytes);
                valor = BitConverter.ToUInt32(bytes, 0);
            } while ((ulong)valor >= maximo);
            return (int)(valor % (uint)limite);
        }
    }
}
