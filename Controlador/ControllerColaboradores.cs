
using Modelo;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerColaboradores
    {
        // PROPIEDADES
        public static string Nombre { get; set; } = "";
        public static string Telefono { get; set; } = "";
        public static string Correo { get; set; } = "";
        public static string DUI { get; set; } = "";
        public static string Objetivo { get; set; } = "";
        public static byte[] Foto { get; set; }

        public static int IdDepartamento { get; set; }
        public static int IdCargo { get; set; }
        public static int IdEstadoColaborador { get; set; }
        public static int IdUsuarioRegistro { get; set; }

        // CONSULTAS
        public static DataTable ObtenerColaboradores(
            string filtro = "",
            int depto = 0,
            int estado = 0)
            => ModelColaboradores.ObtenerColaboradores(
                filtro, depto, estado);

        public static DataTable ObtenerColaboradorPorId(int id)
            => ModelColaboradores.ObtenerColaboradorPorId(id);

        public static Dictionary<string, int> ObtenerEstadisticas()
            => ModelColaboradores.ObtenerEstadisticas();

        public static DataTable ObtenerConteoPorDepartamento()
            => ModelColaboradores.ObtenerConteoPorDepartamento();

        public static DataTable ObtenerDepartamentos()
            => ModelColaboradores.ObtenerDepartamentos();

        public static DataTable ObtenerCargos()
            => ModelColaboradores.ObtenerCargos();

        public static string ObtenerNombreEmpresa()
            => ModelColaboradores.ObtenerNombreEmpresa();

        // CONSULTAS DE HOJA DE VIDA
        public static DataTable ObtenerFormacionesPorColaborador(int id)
            => ModelColaboradores.ObtenerFormacionesPorColaborador(id);

        public static DataTable ObtenerExperienciasPorColaborador(int id)
            => ModelColaboradores.ObtenerExperienciasPorColaborador(id);

        public static DataTable ObtenerHabilidadesPorColaborador(int id)
            => ModelColaboradores.ObtenerHabilidadesPorColaborador(id);

        public static DataTable ObtenerCompetenciasPorColaborador(int id)
            => ModelColaboradores.ObtenerCompetenciasPorColaborador(id);

        public static DataTable ObtenerReferenciasPorColaborador(int id)
            => ModelColaboradores.ObtenerReferenciasPorColaborador(id);

        // REGISTRO Y ACTUALIZACION
        // El modelo guarda todo en una sola transaccion,
        // incluyendo la actividad de auditoria.
        public static int GuardarExpediente(
            bool editar,
            int idColaborador,
            string nombre,
            string telefono,
            string correo,
            string dui,
            int cargo,
            string objetivo,
            byte[] foto,
            int departamento,
            int idUsuarioRegistro,
            DataTable formaciones,
            DataTable experiencias,
            DataTable habilidades,
            DataTable competencias,
            DataTable referencias)
            => ModelColaboradores.GuardarExpediente(
                editar,
                idColaborador,
                nombre,
                telefono,
                correo,
                dui,
                cargo,
                objetivo,
                foto,
                departamento,
                idUsuarioRegistro,
                formaciones,
                experiencias,
                habilidades,
                competencias,
                referencias);

        // ESTADO DEL COLABORADOR
        public static int ObtenerEstadoColaborador(int id)
            => ModelColaboradores.ObtenerEstadoColaborador(id);

        // BAJA AUTORIZADA
        public static bool DarDeBajaColaborador(
            int id,
            int idAdministrador,
            string claveAdministrador)
            => ModelColaboradores.DarDeBajaColaborador(
                id,
                idAdministrador,
                claveAdministrador);

        // REACTIVACION AUTORIZADA
        public static bool ReactivarColaborador(
            int id,
            int idAdministrador,
            string claveAdministrador)
            => ModelColaboradores.ReactivarColaborador(
                id,
                idAdministrador,
                claveAdministrador);

        // ELIMINACION DEFINITIVA AUTORIZADA
        public static bool EliminarColaboradorDefinitivamente(
            int id,
            int idAdministrador,
            string claveAdministrador)
            => ModelColaboradores.EliminarColaboradorDefinitivamente(
                id,
                idAdministrador,
                claveAdministrador);
    }

    public class ComboBoxItem
    {
        public string Texto { get; set; }
        public int Id { get; set; }

        public ComboBoxItem(string texto, int id)
        {
            Texto = texto;
            Id = id;
        }

        public override string ToString()
        {
            return Texto;
        }
    }
}
