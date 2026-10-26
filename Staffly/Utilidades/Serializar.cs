using System;
using System.Text.Json;
using System.IO;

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
    }
}
