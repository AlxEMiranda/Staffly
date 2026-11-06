using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Staffly.Utilidades
{
    public class Serializar
    {
        // Constructor privado para evitar que se pueda instanciar esta clase utilitaria
        private Serializar()
        {
        }

        // Método que convierte un objeto en formato JSON y lo guarda en un archivo
        public static bool SerializarObjeto(string direccionArchivo, object objeto)
        {
            bool sw = false;
            try
            {
                // Convierte el objeto a una cadena de texto en formato JSON
                string json = JsonSerializer.Serialize(objeto);
                // Escribe la cadena en el archivo especificado
                File.WriteAllText(direccionArchivo, json);
                sw = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sw;
        }

        // Método que lee un archivo JSON y lo convierte de nuevo en un objeto del tipo especificado
        public static T DeserializarObjeto<T>(string direccionArchivo)
        {
            T objeto = default;
            try
            {
                // Verifica si el archivo existe antes de intentar leerlo
                if (File.Exists(direccionArchivo))
                {
                    string json = File.ReadAllText(direccionArchivo);
                    objeto = JsonSerializer.Deserialize<T>(json);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return objeto;
        }

        // Serializa a JSON y cifra con DPAPI: solo este usuario de Windows puede leerlo
        public static bool SerializarProtegido(string direccionArchivo, object objeto)
        {
            bool sw = false;
            try
            {
                byte[] plano = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(objeto));
                byte[] cifrado = ProtectedData.Protect(plano, null, DataProtectionScope.CurrentUser);
                File.WriteAllBytes(direccionArchivo, cifrado);
                sw = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sw;
        }

        // Lee y descifra un archivo guardado con SerializarProtegido.
        // Devuelve default si no existe, está corrupto, o está en el formato antiguo (texto plano).
        public static T DeserializarProtegido<T>(string direccionArchivo)
        {
            T objeto = default;
            try
            {
                if (File.Exists(direccionArchivo))
                {
                    byte[] cifrado = File.ReadAllBytes(direccionArchivo);
                    byte[] plano = ProtectedData.Unprotect(cifrado, null, DataProtectionScope.CurrentUser);
                    objeto = JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(plano));
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return objeto;
        }
    }
}