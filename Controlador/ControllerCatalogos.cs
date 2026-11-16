using Modelo;
using System.Data;
namespace Controlador
{
    public static class ControllerCatalogos
    {
        public static DataTable Listar(string tipo) => ModelCatalogos.Listar(tipo);
        public static void Guardar(string tipo, int id, string nombre) => ModelCatalogos.Guardar(tipo, id, nombre, ControllerLogin.IdUsuario);
        public static void Eliminar(string tipo, int id) => ModelCatalogos.Eliminar(tipo, id, ControllerLogin.IdUsuario);
    }
}
