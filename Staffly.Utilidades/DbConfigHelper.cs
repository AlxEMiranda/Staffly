using Microsoft.Data.SqlClient;
using System;

namespace Staffly.Utilidades
{
    // Helper que obtiene conexiones leyendo directamente de AppConfig
    public static class DbConfigHelper
    {
        // Obtiene una conexión abierta basada en la configuración actual
        public static SqlConnection GetConexion()
        {
            try
            {
                // Validación básica antes de intentar conectar
                if (string.IsNullOrEmpty(AppConfig.Ip) || string.IsNullOrEmpty(AppConfig.Database))
                {
                    Console.WriteLine("Advertencia: Intento de conexión sin configuración previa.");
                    return null;
                }

                // Lee directamente de AppConfig sin depender del Controlador
                var conexion = SqlConnectionManager.GetConexion(
                    AppConfig.Ip,
                    AppConfig.Port,
                    AppConfig.Database,
                    AppConfig.User,
                    AppConfig.Password
                );

                return conexion;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en DbConfigHelper: {ex.Message}");
                return null;
            }
        }
    }
}