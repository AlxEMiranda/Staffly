using Modelo;
using System;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerColaboradores
    {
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
        public static DataTable ObtenerColaboradores(string filtro = "", int depto = 0, int estado = 0)
            => ModelColaboradores.ObtenerColaboradores(filtro, depto, estado);
        public static DataTable ObtenerColaboradorPorId(int id)
            => ModelColaboradores.ObtenerColaboradorPorId(id);
        public static Dictionary<string, int> ObtenerEstadisticas()
            => ModelColaboradores.ObtenerEstadisticas();
        public static DataTable ObtenerConteoPorDepartamento()
            => ModelColaboradores.ObtenerConteoPorDepartamento();
        public static DataTable ObtenerDepartamentos() => ModelColaboradores.ObtenerDepartamentos();
        public static DataTable ObtenerCargos() => ModelColaboradores.ObtenerCargos();
        public static string ObtenerNombreEmpresa() => ModelColaboradores.ObtenerNombreEmpresa();
        public static DataTable ObtenerFormacionesPorColaborador(int id) => ModelColaboradores.ObtenerFormacionesPorColaborador(id);
        public static DataTable ObtenerExperienciasPorColaborador(int id) => ModelColaboradores.ObtenerExperienciasPorColaborador(id);
        public static DataTable ObtenerCatalogoHabilidades() => ModelColaboradores.ObtenerCatalogoHabilidades();
        public static DataTable ObtenerCatalogoCompetencias() => ModelColaboradores.ObtenerCatalogoCompetencias();
        public static DataTable ObtenerHabilidadesPorColaborador(int id) => ModelColaboradores.ObtenerHabilidadesPorColaborador(id);
        public static DataTable ObtenerCompetenciasPorColaborador(int id) => ModelColaboradores.ObtenerCompetenciasPorColaborador(id);
        public static DataTable ObtenerReferenciasPorColaborador(int id) => ModelColaboradores.ObtenerReferenciasPorColaborador(id);
        public static int GuardarExpediente(bool editar, int idColaborador, string nombre,
            string telefono, string correo, string dui, int cargo, string objetivo, byte[] foto,
            int departamento, int idUsuarioRegistro, DataTable formaciones, DataTable experiencias,
            DataTable habilidades, DataTable competencias, DataTable referencias,
            int estadoSolicitado = 0, int idAdministrador = 0, string claveAdministrador = null,
            DateTime? fechaNacimiento = null, DateTime? fechaInicioLaboral = null)
            => ModelColaboradores.GuardarExpediente(editar, idColaborador, nombre, telefono,
                correo, dui, cargo, objetivo, foto, departamento, idUsuarioRegistro,
                formaciones, experiencias, habilidades, competencias, referencias,
                estadoSolicitado, idAdministrador, claveAdministrador, fechaNacimiento, fechaInicioLaboral);
        public static int ObtenerEstadoColaborador(int id) => ModelColaboradores.ObtenerEstadoColaborador(id);
        public static bool DarDeBajaColaborador(int id, int admin, string clave)
            => ModelColaboradores.DarDeBajaColaborador(id, admin, clave);
        public static bool ReactivarColaborador(int id, int admin, string clave)
            => ModelColaboradores.ReactivarColaborador(id, admin, clave);
        public static bool EliminarColaboradorDefinitivamente(int id, int admin, string clave)
            => ModelColaboradores.EliminarColaboradorDefinitivamente(id, admin, clave);
    }
    public class ComboBoxItem
    {
        public string Texto { get; set; }
        public int Id { get; set; }
        public ComboBoxItem(string texto, int id) { Texto = texto; Id = id; }
        public override string ToString() => Texto;
    }
}
