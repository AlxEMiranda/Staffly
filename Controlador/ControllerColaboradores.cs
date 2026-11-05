using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerColaboradores
    {
        // ==========================================
        // 1. PROPIEDADES ESTÁTICAS PARA REGISTRO (SIN CARGO)
        // ==========================================
        private static string regNombre, regTelefono, regCorreo, regObjetivo;
        private static byte[] regFoto;
        private static int regIdDepto, regIdEstado, regIdUser;

        public static string Nombre { get => regNombre; set => regNombre = value; }
        public static string Telefono { get => regTelefono; set => regTelefono = value; }
        public static string Correo { get => regCorreo; set => regCorreo = value; }
        public static string Objetivo { get => regObjetivo; set => regObjetivo = value; }
        public static byte[] Foto { get => regFoto; set => regFoto = value; }
        public static int IdDepartamento { get => regIdDepto; set => regIdDepto = value; }
        public static int IdEstadoColaborador { get => regIdEstado; set => regIdEstado = value; }
        public static int IdUsuarioRegistro { get => regIdUser; set => regIdUser = value; }

        // ==========================================
        // 2. LISTAS TEMPORALES Y MÉTODOS DE AGREGADO
        // ==========================================
        private static readonly List<dynamic> listaFormaciones = new();
        private static readonly List<dynamic> listaExperiencias = new();
        private static readonly List<string> listaHabilidades = new();
        private static readonly List<dynamic> listaCompetencias = new();
        private static readonly List<dynamic> listaReferencias = new();

        public static void AgregarFormacion(string institucion, string titulo, int anioInicio, int anioFin, int idDepto)
            => listaFormaciones.Add(new { Institucion = institucion, Titulo = titulo, AnioInicio = anioInicio, AnioFin = anioFin, IdDepto = idDepto });

        public static void AgregarExperiencia(string cargo, string entidad, int anioInicio, int anioFin)
            => listaExperiencias.Add(new { Cargo = cargo, Entidad = entidad, AnioInicio = anioInicio, AnioFin = anioFin });

        public static void AgregarHabilidad(string habilidad)
        {
            if (!listaHabilidades.Contains(habilidad)) listaHabilidades.Add(habilidad);
        }

        public static void AgregarCompetencia(string nombre, int idDominio)
            => listaCompetencias.Add(new { Nombre = nombre, IdDominio = idDominio });

        public static void AgregarReferencia(string nombre, string telefono, int idTipoRef)
            => listaReferencias.Add(new { Nombre = nombre, Telefono = telefono, IdTipoRef = idTipoRef });

        public static int CountFormaciones => listaFormaciones.Count;
        public static int CountExperiencias => listaExperiencias.Count;
        public static int CountHabilidades => listaHabilidades.Count;
        public static int CountCompetencias => listaCompetencias.Count;
        public static int CountReferencias => listaReferencias.Count;

        public static List<string> GetDescripcionesFormaciones()
        {
            var desc = new List<string>();
            foreach (dynamic f in listaFormaciones)
                desc.Add($"{f.Titulo} - {f.Institucion} ({f.AnioInicio}-{f.AnioFin})");
            return desc;
        }

        public static List<string> GetDescripcionesExperiencias()
        {
            var desc = new List<string>();
            foreach (dynamic e in listaExperiencias)
                desc.Add($"{e.Cargo} - {e.Entidad} ({e.AnioInicio}-{e.AnioFin})");
            return desc;
        }

        public static List<string> GetDescripcionesHabilidades()
        {
            return new List<string>(listaHabilidades);
        }

        public static List<string> GetDescripcionesCompetencias()
        {
            var desc = new List<string>();
            foreach (dynamic c in listaCompetencias)
            {
                string dom = c.IdDominio == 1 ? "Básico" : c.IdDominio == 2 ? "Intermedio" : "Avanzado";
                desc.Add($"{c.Nombre} ({dom})");
            }
            return desc;
        }

        public static List<string> GetDescripcionesReferencias()
        {
            var desc = new List<string>();
            foreach (dynamic r in listaReferencias)
            {
                string tipo = r.IdTipoRef == 1 ? "Personal" : "Laboral";
                desc.Add($"{r.Nombre} - Tel: {r.Telefono} ({tipo})");
            }
            return desc;
        }

        public static void RemoveFormacionAt(int index) { if (index >= 0 && index < listaFormaciones.Count) listaFormaciones.RemoveAt(index); }
        public static void RemoveExperienciaAt(int index) { if (index >= 0 && index < listaExperiencias.Count) listaExperiencias.RemoveAt(index); }
        public static void RemoveHabilidadAt(int index) { if (index >= 0 && index < listaHabilidades.Count) listaHabilidades.RemoveAt(index); }
        public static void RemoveCompetenciaAt(int index) { if (index >= 0 && index < listaCompetencias.Count) listaCompetencias.RemoveAt(index); }
        public static void RemoveReferenciaAt(int index) { if (index >= 0 && index < listaReferencias.Count) listaReferencias.RemoveAt(index); }

        public static bool GuardarListas(int idColaborador)
        {
            bool todoBien = true;

            foreach (dynamic f in listaFormaciones)
                if (!InsertarFormacion(idColaborador, f.Institucion, f.Titulo, f.AnioInicio, f.AnioFin, f.IdDepto)) todoBien = false;

            foreach (dynamic e in listaExperiencias)
                if (!InsertarExperiencia(idColaborador, e.Cargo, e.Entidad, e.AnioInicio, e.AnioFin)) todoBien = false;

            foreach (string h in listaHabilidades)
                if (!ProcesarHabilidad(idColaborador, h)) todoBien = false;

            foreach (dynamic c in listaCompetencias)
                if (!ProcesarCompetencia(idColaborador, c.Nombre, c.IdDominio)) todoBien = false;

            foreach (dynamic r in listaReferencias)
                if (!InsertarReferencia(idColaborador, r.Nombre, r.Telefono, r.IdTipoRef)) todoBien = false;

            return todoBien;
        }

        public static void LimpiarListas()
        {
            listaFormaciones.Clear(); listaExperiencias.Clear(); listaHabilidades.Clear();
            listaCompetencias.Clear(); listaReferencias.Clear();
        }

        // ==========================================
        // 3. MÉTODOS DE CONSULTA
        // ==========================================
        public static DataTable ObtenerColaboradores(string filtroBusqueda = "", int idDepartamento = 0, int idEstado = 0)
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return null;
                    return ModelColaboradores.ObtenerColaboradores(conexion, filtroBusqueda, idDepartamento, idEstado);
                }
            }
            catch { return null; }
        }

        public static Dictionary<string, int> ObtenerEstadisticas()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return null;
                    return ModelColaboradores.ObtenerEstadisticas(conexion);
                }
            }
            catch { return null; }
        }

        public static DataTable ObtenerConteoPorDepartamento()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return null;
                    return ModelColaboradores.ObtenerConteoPorDepartamento(conexion);
                }
            }
            catch { return null; }
        }

        public static DataTable ObtenerDepartamentos()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return null;
                    return ModelColaboradores.ObtenerDepartamentos(conexion);
                }
            }
            catch { return null; }
        }

        // ==========================================
        // 4. REGISTRO Y PUENTES A MODELO (SIN CARGO)
        // ==========================================
        public static int RegistrarColaboradorPrincipal()
        {
            try
            {
                using (SqlConnection conexion = ControllerConexion.GetConexionController())
                {
                    if (conexion == null) return -1;

                    // Se eliminó regCargo de los argumentos
                    return ModelColaboradores.RegistrarColaboradorPrincipal(
                        conexion, regNombre, regTelefono, regCorreo,
                        regObjetivo, regFoto, regIdDepto, regIdEstado, regIdUser
                    );
                }
            }
            catch { return -1; }
        }

        public static bool InsertarFormacion(int idColab, string inst, string tit, int ai, int af, int? depto)
        {
            using (var conn = ControllerConexion.GetConexionController())
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                return ModelColaboradores.InsertarFormacion(conn, idColab, inst, tit, ai, af, depto);
            }
        }

        public static bool InsertarExperiencia(int idColab, string car, string ent, int ai, int af)
        {
            using (var conn = ControllerConexion.GetConexionController())
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                return ModelColaboradores.InsertarExperiencia(conn, idColab, car, ent, ai, af);
            }
        }

        public static bool ProcesarHabilidad(int idColab, string habilidad)
        {
            using (var conn = ControllerConexion.GetConexionController())
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                int idHab = ModelColaboradores.ObtenerOCrearHabilidad(conn, habilidad);
                return idHab > 0 && ModelColaboradores.RelacionarHabilidad(conn, idColab, idHab);
            }
        }

        public static bool ProcesarCompetencia(int idColab, string comp, int dom)
        {
            using (var conn = ControllerConexion.GetConexionController())
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                int idComp = ModelColaboradores.ObtenerOCrearCompetencia(conn, comp);
                return idComp > 0 && ModelColaboradores.RelacionarCompetencia(conn, idColab, idComp, dom);
            }
        }

        public static bool InsertarReferencia(int idColab, string nom, string tel, int tipo)
        {
            using (var conn = ControllerConexion.GetConexionController())
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                return ModelColaboradores.InsertarReferencia(conn, idColab, nom, tel, tipo);
            }
        }
    }
}