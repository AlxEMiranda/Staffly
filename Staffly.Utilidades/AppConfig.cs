namespace Staffly.Utilidades
{
    // Almacén centralizado y neutral para la configuración de la aplicación
    public static class AppConfig
    {
        public static string Ip { get; set; } = "";
        public static string Port { get; set; } = "";
        public static string Database { get; set; } = "";
        public static string User { get; set; } = "";
        public static string Password { get; set; } = "";
    }
}