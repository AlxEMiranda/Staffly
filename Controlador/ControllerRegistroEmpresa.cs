using Microsoft.Data.SqlClient;
using System;
using Modelo;


namespace Controlador
{
    public class ControllerRegistroEmpresa
    {
        // Variables estáticas para almacenar los datos temporalmente
        private static int idEmpresa;
        private static string nombreEmpresa;
        private static string nit;
        private static string nrc;
        private static string correo;
        private static string telefono;
        private static string direccion;

        private ControllerRegistroEmpresa() { }

        // Propiedades (Getters y Setters)
        public static int IdEmpresa { get { return idEmpresa; } set { idEmpresa = value; } }
        public static string NombreEmpresa { get { return nombreEmpresa; } set { nombreEmpresa = value; } }
        public static string NIT { get { return nit; } set { nit = value; } }
        public static string NRC { get { return nrc; } set { nrc = value; } }
        public static string Correo { get { return correo; } set { correo = value; } }
        public static string Telefono { get { return telefono; } set { telefono = value; } }
        public static string Direccion { get { return direccion; } set { direccion = value; } }

      
        /// Coordina la obtención de la conexión y llama al modelo para guardar.
    
        public static bool RegistrarEmpresa()
        {
            try
            {
                // 1. El Controlador obtiene la conexión
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null)
                    {
                        return false; // Falló la conexión
                    }

                    // 2. El Controlador pasa la conexión y los datos al Modelo
                    bool resultado = ModelRegistroEmpresa.RegistrarEmpresa(
                        conexion,
                        nombreEmpresa,
                        nit,
                        nrc,
                        correo,
                        telefono,
                        direccion
                    );

                    return resultado;
                } // 3. El bloque 'using' se asegura de cerrar la conexión automáticamente aquí
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en el controlador: {ex.Message}");
                return false;
            }
        }
    }
}