
using System.Data;
using Modelo;

namespace Controlador
{
    public static class ControllerDashboard
    {
        // INDICADORES
        public static DataTable ObtenerResumen()
            => ModelDashboard.ObtenerResumen();

        // GRÁFICO POR DEPARTAMENTO
        public static DataTable ObtenerPorDepartamento()
            => ModelDashboard.ObtenerPorDepartamento();

        // GRÁFICO POR CARGO
        public static DataTable ObtenerPorCargo()
            => ModelDashboard.ObtenerPorCargo();

        // LISTA DE USUARIOS
        public static DataTable ObtenerUsuarios()
            => ModelDashboard.ObtenerUsuarios();

        // TABLA DE COLABORADORES RECIENTES
        public static DataTable ObtenerRecientes()
            => ModelDashboard.ObtenerRecientes();
    }
}
