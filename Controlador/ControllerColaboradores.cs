using Modelo;
using System;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerColaboradores
    {
        // ==========================================
        // PROPIEDADES ESTÁTICAS PARA DATOS PRINCIPALES
        // (Actúan como DTO temporal entre Vista y Modelo)
        // ==========================================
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

        // ==========================================
        // CONSULTAS (Solo delegan al Modelo)
        // ==========================================
        public static DataTable ObtenerColaboradores(string filtro = "", int depto = 0, int estado = 0)
        {
            try { return ModelColaboradores.ObtenerColaboradores(filtro, depto, estado); }
            catch { return null; }
        }

        public static DataTable ObtenerColaboradorPorId(int id)
        {
            try { return ModelColaboradores.ObtenerColaboradorPorId(id); }
            catch { return null; }
        }

        public static Dictionary<string, int> ObtenerEstadisticas()
        {
            try { return ModelColaboradores.ObtenerEstadisticas(); }
            catch { return null; }
        }

        public static DataTable ObtenerConteoPorDepartamento()
        {
            try { return ModelColaboradores.ObtenerConteoPorDepartamento(); }
            catch { return null; }
        }

        public static DataTable ObtenerDepartamentos()
        {
            try { return ModelColaboradores.ObtenerDepartamentos(); }
            catch { return null; }
        }

        public static DataTable ObtenerCargos()
        {
            try { return ModelColaboradores.ObtenerCargos(); }
            catch { return null; }
        }

        // CONSULTAS PARA EDICIÓN (LISTAS)
        public static DataTable ObtenerFormacionesPorColaborador(int id)
        {
            try { return ModelColaboradores.ObtenerFormacionesPorColaborador(id); }
            catch { return null; }
        }

        public static DataTable ObtenerExperienciasPorColaborador(int id)
        {
            try { return ModelColaboradores.ObtenerExperienciasPorColaborador(id); }
            catch { return null; }
        }

        public static DataTable ObtenerHabilidadesPorColaborador(int id)
        {
            try { return ModelColaboradores.ObtenerHabilidadesPorColaborador(id); }
            catch { return null; }
        }

        public static DataTable ObtenerCompetenciasPorColaborador(int id)
        {
            try { return ModelColaboradores.ObtenerCompetenciasPorColaborador(id); }
            catch { return null; }
        }

        public static DataTable ObtenerReferenciasPorColaborador(int id)
        {
            try { return ModelColaboradores.ObtenerReferenciasPorColaborador(id); }
            catch { return null; }
        }

        // ==========================================
        // OPERACIONES DE ESCRITURA (Solo delegan al Modelo)
        // ==========================================

        public static int RegistrarColaboradorPrincipal()
        {
            try
            {
                return ModelColaboradores.RegistrarColaboradorPrincipal(
                    regNombre, regTelefono, regCorreo, regDUI,
                    regIdCargo, regObjetivo, regFoto,
                    regIdDepto, regIdEstado, regIdUser);
            }
            catch { return -1; }
        }

        public static bool ActualizarColaborador(int idColaborador)
        {
            try
            {
                return ModelColaboradores.ActualizarColaboradorPrincipal(
                    idColaborador, regNombre, regTelefono, regCorreo, regDUI,
                    regIdCargo, regObjetivo, regFoto,
                    regIdDepto, regIdEstado);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static bool EliminarColaborador(int idColaborador)
        {
            try { return ModelColaboradores.EliminarColaborador(idColaborador); }
            catch { return false; }
        }

        public static void EliminarListasColaborador(int idColaborador)
        {
            try { ModelColaboradores.EliminarListasColaborador(idColaborador); }
            catch { /* Ignorar */ }
        }

        // PUENTES ATÓMICOS PARA LISTAS
        public static bool InsertarFormacion(int id, string inst, string tit, int ai, int af, int? d)
        {
            try { return ModelColaboradores.InsertarFormacion(id, inst, tit, ai, af, d); }
            catch { return false; }
        }

        public static bool InsertarExperiencia(int id, string car, string ent, int ai, int af)
        {
            try { return ModelColaboradores.InsertarExperiencia(id, car, ent, ai, af); }
            catch { return false; }
        }

        public static bool ProcesarHabilidad(int id, string hab)
        {
            try { return ModelColaboradores.ProcesarHabilidad(id, hab); }
            catch { return false; }
        }

        public static bool ProcesarCompetencia(int id, string comp, int dom)
        {
            try { return ModelColaboradores.ProcesarCompetencia(id, comp, dom); }
            catch { return false; }
        }

        public static bool InsertarReferencia(int id, string nom, string tel, int tipo)
        {
            try { return ModelColaboradores.InsertarReferencia(id, nom, tel, tipo); }
            catch { return false; }
        }
    }
}