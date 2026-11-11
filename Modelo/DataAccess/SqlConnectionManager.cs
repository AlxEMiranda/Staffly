
using Microsoft.Data.SqlClient;
using System;

namespace Modelo.DataAccess
{
    // Clase encargada de crear y abrir conexiones
    // a SQL Server utilizando los parámetros recibidos.
    public static class SqlConnectionManager
    {
        // Construye la cadena de conexión, crea
        // el objeto SqlConnection y abre la conexión.
        public static SqlConnection GetConexion(
            string ip,
            string port,
            string db,
            string user,
            string password)
        {
            // Verifica que se haya indicado un servidor.
            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new ArgumentException(
                    "Debe especificar el servidor SQL Server."
                );
            }

            // Verifica que se haya indicado una base de datos.
            if (string.IsNullOrWhiteSpace(db))
            {
                throw new ArgumentException(
                    "Debe especificar la base de datos."
                );
            }

            // Crea la cadena de conexión utilizando
            // SqlConnectionStringBuilder para evitar
            // construirla manualmente.
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder
                {
                    // Base de datos a la que se conectará.
                    InitialCatalog = db.Trim(),

                    // Tiempo máximo de espera en segundos.
                    ConnectTimeout = 5,

                    // Solicita una conexión cifrada.
                    Encrypt = true,

                    // Acepta el certificado sin validarlo.
                    // Solo recomendado para desarrollo local.
                    TrustServerCertificate = true
                };

            // Elimina espacios innecesarios del servidor
            // y del puerto recibido.
            string servidor = ip.Trim();
            string puerto = port == null ? "" : port.Trim();

            // Comprueba si se utiliza una instancia
            // con nombre, por ejemplo:
            // localhost\SQLEXPRESS
            if (servidor.Contains("\\"))
            {
                builder.DataSource = servidor;
            }
            // Si no se especificó puerto, utiliza
            // directamente el servidor indicado.
            else if (string.IsNullOrWhiteSpace(puerto))
            {
                builder.DataSource = servidor;
            }
            else
            {
                // Comprueba que el puerto sea numérico
                // y se encuentre dentro del rango válido.
                int numeroPuerto;

                if (!int.TryParse(
                    puerto,
                    out numeroPuerto) ||
                    numeroPuerto < 1 ||
                    numeroPuerto > 65535)
                {
                    throw new ArgumentException(
                        "El puerto de SQL Server no es válido."
                    );
                }

                // Construye la dirección servidor,puerto.
                // Ejemplo: localhost,1433
                builder.DataSource =
                    servidor + "," + numeroPuerto;
            }

            // Determina el tipo de autenticación.
            if (string.IsNullOrWhiteSpace(user))
            {
                // Si no se proporciona usuario,
                // utiliza autenticación de Windows.
                builder.IntegratedSecurity = true;
            }
            else
            {
                // Si se proporciona usuario,
                // utiliza autenticación de SQL Server.
                builder.IntegratedSecurity = false;
                builder.UserID = user.Trim();
                builder.Password = password ?? "";
            }

            // Crea el objeto de conexión utilizando
            // la cadena construida anteriormente.
            SqlConnection conexion =
                new SqlConnection(builder.ConnectionString);

            try
            {
                // Abre realmente la conexión con SQL Server.
                conexion.Open();

                // Devuelve la conexión abierta para
                // que pueda utilizarse desde el modelo.
                return conexion;
            }
            catch
            {
                // Si ocurre un error al abrir la conexión,
                // libera los recursos utilizados.
                conexion.Dispose();

                // Propaga el error para que la capa
                // que llamó al método pueda manejarlo.
                throw;
            }
        }
    }
}
