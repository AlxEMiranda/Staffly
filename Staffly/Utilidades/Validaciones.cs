using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Staffly.Utilidades
{
    // Clase estática para evitar su instanciación y agrupar métodos de validación
    public static class Validaciones
    {
       
        /// Verifica si una cadena de texto está vacía o contiene solo espacios en blanco.
        public static bool EsVacioOBlanco(string texto)
        {
            return string.IsNullOrWhiteSpace(texto);
        }

        /// Valida que una cadena de texto contenga únicamente letras y espacios.
        public static bool SoloLetras(string texto)
        {
            if (EsVacioOBlanco(texto)) return false;
            // Expresión regular que permite letras (incluyendo acentos y ñ) y espacios
            string patron = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$";
            return Regex.IsMatch(texto, patron);
        }

        /// Valida que una cadena de texto contenga únicamente números.
        public static bool SoloNumeros(string texto)
        {
            if (EsVacioOBlanco(texto)) return false;
            // Expresión regular que permite solo dígitos del 0 al 9
            string patron = @"^\d+$";
            return Regex.IsMatch(texto, patron);
        }

        /// Valida que una cadena de texto tenga el formato correcto de un correo electrónico.
        public static bool EsCorreoValido(string correo)
        {
            if (EsVacioOBlanco(correo)) return false;
            // Expresión regular estándar para validar correos electrónicos
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(correo, patron);
        }

        /// Valida que una cadena de texto sea un número de teléfono válido 
        /// (permite números, espacios, guiones, paréntesis y el símbolo +).
        public static bool EsTelefonoValido(string telefono)
        {
            if (EsVacioOBlanco(telefono)) return false;
            string patron = @"^[\d\s\+\-\(\)]+$";
            return Regex.IsMatch(telefono, patron);
        }

        /// Verifica que la longitud de una cadena de texto no supere un límite máximo.
        public static bool LongitudMaxima(string texto, int longitudMaxima)
        {
            if (EsVacioOBlanco(texto)) return true; // Si está vacío, no viola la longitud máxima
            return texto.Length <= longitudMaxima;
        }

        /// Valida que una contraseña tenga al menos 8 caracteres, una letra y un número.
        public static bool EsContrasenaSegura(string contrasena)
        {
            if (EsVacioOBlanco(contrasena) || contrasena.Length < 8) return false;
            // Requiere al menos una letra y al menos un dígito
            string patron = @"^(?=.*[A-Za-z])(?=.*\d).+$";
            return Regex.IsMatch(contrasena, patron);
        }

        /// <summary>
        /// Genera una contraseña aleatoria segura que cumple con los requisitos de complejidad.
        /// </summary>
        /// <param name="longitud">Longitud de la contraseña (mínimo 8)</param>
        public static string GenerarContrasenaSegura(int longitud = 12)
        {
            if (longitud < 8) longitud = 8;

            const string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ"; // Sin Ñ para evitar problemas
            const string minusculas = "abcdefghijkmnpqrstuvwxyz"; // Sin ñ
            const string numeros = "23456789"; // Sin 0,1 para evitar confusión
            const string especiales = "!@#$%&*?";

            string todosCaracteres = mayusculas + minusculas + numeros + especiales;

            // Asegurar al menos un carácter de cada tipo
            StringBuilder contrasena = new StringBuilder();
            contrasena.Append(mayusculas[new Random().Next(mayusculas.Length)]);
            contrasena.Append(minusculas[new Random().Next(minusculas.Length)]);
            contrasena.Append(numeros[new Random().Next(numeros.Length)]);
            contrasena.Append(especiales[new Random().Next(especiales.Length)]);

            // Rellenar el resto aleatoriamente
            Random rand = new Random();
            for (int i = 4; i < longitud; i++)
            {
                contrasena.Append(todosCaracteres[rand.Next(todosCaracteres.Length)]);
            }

            // Mezclar los caracteres para que no estén en orden predecible
            return new string(contrasena.ToString().OrderBy(c => rand.Next()).ToArray());
        }

        /// <summary>
        /// Valida que una cadena contenga únicamente letras y números.
        /// </summary>
        public static bool SoloLetrasYNumeros(string texto)
        {
            if (EsVacioOBlanco(texto)) return false;
            string patron = @"^[a-zA-Z0-9]+$";
            return Regex.IsMatch(texto, patron);
        }
    }
}
