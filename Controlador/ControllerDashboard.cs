
using Modelo;
using System.Data;
using System.Threading.Tasks;

namespace Controlador
{
    public static class ControllerDashboard
    {
        // ==========================================
        // INDICADORES
        // ==========================================

        public static DataTable ObtenerResumen()
        {
            return ModelDashboard.ObtenerResumen();
        }

        // ==========================================
        // GRÁFICO POR DEPARTAMENTO
        // ==========================================

        public static DataTable ObtenerPorDepartamento()
        {
            return ModelDashboard.ObtenerPorDepartamento();
        }

        // ==========================================
        // GRÁFICO POR CARGO
        // ==========================================

        public static DataTable ObtenerPorCargo()
        {
            return ModelDashboard.ObtenerPorCargo();
        }

        // ==========================================
        // USUARIOS DEL SISTEMA
        // ==========================================

        public static DataTable ObtenerUsuarios()
        {
            return ModelDashboard.ObtenerUsuarios();
        }

        // ==========================================
        // COLABORADORES RECIENTES
        // ==========================================

        public static DataTable ObtenerRecientes()
        {
            return ModelDashboard.ObtenerRecientes();
        }

        // ==========================================
        // CARGAR INFORMACIÓN COMPLETA
        // ==========================================

        public static Task<DataSet> ObtenerDashboardAsync()
        {
            return Task.Run(() =>
            {
                DataSet datos = new DataSet();

                DataTable resumen = ObtenerResumen();
                resumen.TableName = "Resumen";
                datos.Tables.Add(resumen);

                DataTable departamentos = ObtenerPorDepartamento();
                departamentos.TableName = "Departamentos";
                datos.Tables.Add(departamentos);

                DataTable cargos = ObtenerPorCargo();
                cargos.TableName = "Cargos";
                datos.Tables.Add(cargos);

                DataTable usuarios = ObtenerUsuarios();
                usuarios.TableName = "Usuarios";
                datos.Tables.Add(usuarios);

                DataTable recientes = ObtenerRecientes();
                recientes.TableName = "Recientes";
                datos.Tables.Add(recientes);

                return datos;
            });
        }
    }
}
