using Microsoft.Data.SqlClient;
using Modelo;
using System;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerColaboradores
    {
        // PROPIEDADES ESTÁTICAS PARA DATOS PRINCIPALES
        private static string regNombre, regTelefono, regCorreo, regDUI, regObjetivo;
        private static byte[] regFoto;
        private static int regIdDepto, regIdCargo, regIdEstado, regIdUser;

        public static string Nombre { get => regNombre; set => regNombre = value; }
        public static string Telefono { get => regTelefono; set => regTelefono = value; }
        public static string Correo { get => regCorreo; set => regCorreo = value; }
        public static string DUI { get => regDUI; set => regDUI = value; }
        public static string Objetivo { get => regObjetivo; set => regObjetivo = value; }
        public static byte[] Foto { get => regFoto; set => regFoto = value; }
        public static int IdDepartamento { get => regIdDepto; set => regIdDepto = value; }
        public static int IdCargo { get => regIdCargo; set => regIdCargo = value; }
        public static int IdEstadoColaborador { get => regIdEstado; set => regIdEstado = value; }
        public static int IdUsuarioRegistro { get => regIdUser; set => regIdUser = value; }

        // CONSULTAS
        public static DataTable ObtenerColaboradores(string filtro = "", int depto = 0, int estado = 0)
        {
            try { using (var c = ControllerConexion.GetConexionController()) return c == null ? null : ModelColaboradores.ObtenerColaboradores(c, filtro, depto, estado); } catch { return null; }
        }

        public static DataTable ObtenerColaboradorPorId(int id)
        {
            try { using (var c = ControllerConexion.GetConexionController()) return c == null ? null : ModelColaboradores.ObtenerColaboradorPorId(c, id); } catch { return null; }
        }

        public static Dictionary<string, int> ObtenerEstadisticas()
        {
            try { using (var c = ControllerConexion.GetConexionController()) return c == null ? null : ModelColaboradores.ObtenerEstadisticas(c); } catch { return null; }
        }
        public static DataTable ObtenerConteoPorDepartamento()
        {
            try { using (var c = ControllerConexion.GetConexionController()) return c == null ? null : ModelColaboradores.ObtenerConteoPorDepartamento(c); } catch { return null; }
        }
        public static DataTable ObtenerDepartamentos()
        {
            try { using (var c = ControllerConexion.GetConexionController()) return c == null ? null : ModelColaboradores.ObtenerDepartamentos(c); } catch { return null; }
        }
        public static DataTable ObtenerCargos()
        {
            try { using (var c = ControllerConexion.GetConexionController()) return c == null ? null : ModelColaboradores.ObtenerCargos(c); } catch { return null; }
        }

        // CONSULTAS PARA EDICIÓN (LISTAS)
        public static DataTable ObtenerFormacionesPorColaborador(int id)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); return ModelColaboradores.ObtenerFormacionesPorColaborador(c, id); }
        }
        public static DataTable ObtenerExperienciasPorColaborador(int id)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); return ModelColaboradores.ObtenerExperienciasPorColaborador(c, id); }
        }
        public static DataTable ObtenerHabilidadesPorColaborador(int id)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); return ModelColaboradores.ObtenerHabilidadesPorColaborador(c, id); }
        }
        public static DataTable ObtenerCompetenciasPorColaborador(int id)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); return ModelColaboradores.ObtenerCompetenciasPorColaborador(c, id); }
        }
        public static DataTable ObtenerReferenciasPorColaborador(int id)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); return ModelColaboradores.ObtenerReferenciasPorColaborador(c, id); }
        }

        // REGISTRO Y ACTUALIZACIÓN
        public static int RegistrarColaboradorPrincipal()
        {
            try
            {
                using (SqlConnection c = ControllerConexion.GetConexionController())
                {
                    if (c == null) return -1;
                    return ModelColaboradores.RegistrarColaboradorPrincipal(c, regNombre, regTelefono, regCorreo, regDUI, regIdCargo, regObjetivo, regFoto, regIdDepto, regIdEstado, regIdUser);
                }
            }
            catch { return -1; }
        }

        public static bool ActualizarColaborador(int idColaborador)
        {
            try
            {
                using (SqlConnection c = ControllerConexion.GetConexionController())
                {
                    if (c == null) return false;
                    return ModelColaboradores.ActualizarColaboradorPrincipal(c, idColaborador, regNombre, regTelefono, regCorreo, regDUI, regIdCargo, regObjetivo, regFoto, regIdDepto, regIdEstado);
                }
            }
            catch (Exception ex)
            {
                // Propagar el error real del modelo para ver qué falla
                throw new Exception(ex.Message);
            }
        }

        // ELIMINACIÓN
        public static bool EliminarColaborador(int idColaborador)
        {
            try
            {
                using (SqlConnection c = ControllerConexion.GetConexionController())
                {
                    if (c == null) return false;
                    if (c.State != ConnectionState.Open) c.Open();
                    return ModelColaboradores.EliminarColaborador(c, idColaborador);
                }
            }
            catch { return false; }
        }

        public static void EliminarListasColaborador(int idColaborador)
        {
            try
            {
                using (SqlConnection c = ControllerConexion.GetConexionController())
                {
                    if (c == null) return;
                    if (c.State != ConnectionState.Open) c.Open();
                    ModelColaboradores.EliminarListasColaborador(c, idColaborador);
                }
            }
            catch { /* Ignorar */ }
        }

        // PUENTES ATÓMICOS PARA LISTAS
        public static bool InsertarFormacion(int id, string i, string t, int ai, int af, int? d)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); return ModelColaboradores.InsertarFormacion(c, id, i, t, ai, af, d); }
        }
        public static bool InsertarExperiencia(int id, string c, string e, int ai, int af)
        {
            using (var cn = ControllerConexion.GetConexionController()) { if (cn.State != ConnectionState.Open) cn.Open(); return ModelColaboradores.InsertarExperiencia(cn, id, c, e, ai, af); }
        }
        public static bool ProcesarHabilidad(int id, string h)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); int ih = ModelColaboradores.ObtenerOCrearHabilidad(c, h); return ih > 0 && ModelColaboradores.RelacionarHabilidad(c, id, ih); }
        }
        public static bool ProcesarCompetencia(int id, string co, int d)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); int ic = ModelColaboradores.ObtenerOCrearCompetencia(c, co); return ic > 0 && ModelColaboradores.RelacionarCompetencia(c, id, ic, d); }
        }
        public static bool InsertarReferencia(int id, string n, string t, int tr)
        {
            using (var c = ControllerConexion.GetConexionController()) { if (c.State != ConnectionState.Open) c.Open(); return ModelColaboradores.InsertarReferencia(c, id, n, t, tr); }
        }
    }
}