
using Modelo;
using System;
using System.Collections.Generic;
using System.Data;

namespace Controlador
{
    public class ControllerColaboradores
    {
        // Variables privadas de respaldo
        private static string _regNombre = "";
        private static string _regTelefono = "";
        private static string _regCorreo = "";
        private static string _regDUI = "";
        private static string _regObjetivo = "";
        private static byte[] _regFoto;
        private static int _regIdDepto;
        private static int _regIdCargo;
        private static int _regIdEstado;
        private static int _regIdUser;

        // Propiedades públicas
        public static string Nombre
        {
            get => _regNombre;
            set => _regNombre = value;
        }

        public static string Telefono
        {
            get => _regTelefono;
            set => _regTelefono = value;
        }

        public static string Correo
        {
            get => _regCorreo;
            set => _regCorreo = value;
        }

        public static string DUI
        {
            get => _regDUI;
            set => _regDUI = value;
        }

        public static string Objetivo
        {
            get => _regObjetivo;
            set => _regObjetivo = value;
        }

        public static byte[] Foto
        {
            get => _regFoto;
            set => _regFoto = value;
        }

        public static int IdDepartamento
        {
            get => _regIdDepto;
            set => _regIdDepto = value;
        }

        public static int IdCargo
        {
            get => _regIdCargo;
            set => _regIdCargo = value;
        }

        public static int IdEstadoColaborador
        {
            get => _regIdEstado;
            set => _regIdEstado = value;
        }

        public static int IdUsuarioRegistro
        {
            get => _regIdUser;
            set => _regIdUser = value;
        }

        // CONSULTAS

        public static DataTable ObtenerColaboradores(
            string filtro = "", int depto = 0, int estado = 0)
        {
            try
            {
                return ModelColaboradores.ObtenerColaboradores(
                    filtro, depto, estado);
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerColaboradorPorId(int id)
        {
            try
            {
                return ModelColaboradores.ObtenerColaboradorPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public static Dictionary<string, int> ObtenerEstadisticas()
        {
            try
            {
                return ModelColaboradores.ObtenerEstadisticas();
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerConteoPorDepartamento()
        {
            try
            {
                return ModelColaboradores.ObtenerConteoPorDepartamento();
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerDepartamentos()
        {
            try
            {
                return ModelColaboradores.ObtenerDepartamentos();
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerCargos()
        {
            try
            {
                return ModelColaboradores.ObtenerCargos();
            }
            catch
            {
                return null;
            }
        }

        // CONSULTAS PARA EDICIÓN (LISTAS)

        public static DataTable ObtenerFormacionesPorColaborador(int id)
        {
            try
            {
                return ModelColaboradores.ObtenerFormacionesPorColaborador(id);
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerExperienciasPorColaborador(int id)
        {
            try
            {
                return ModelColaboradores.ObtenerExperienciasPorColaborador(id);
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerHabilidadesPorColaborador(int id)
        {
            try
            {
                return ModelColaboradores.ObtenerHabilidadesPorColaborador(id);
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerCompetenciasPorColaborador(int id)
        {
            try
            {
                return ModelColaboradores.ObtenerCompetenciasPorColaborador(id);
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ObtenerReferenciasPorColaborador(int id)
        {
            try
            {
                return ModelColaboradores.ObtenerReferenciasPorColaborador(id);
            }
            catch
            {
                return null;
            }
        }

        // OPERACIONES DE ESCRITURA

        public static int RegistrarColaboradorPrincipal()
        {
            try
            {
                return ModelColaboradores.RegistrarColaboradorPrincipal(
                    _regNombre,
                    _regTelefono,
                    _regCorreo,
                    _regDUI,
                    _regIdCargo,
                    _regObjetivo,
                    _regFoto,
                    _regIdDepto,
                    _regIdEstado,
                    _regIdUser);
            }
            catch
            {
                return -1;
            }
        }

        public static bool ActualizarColaborador(int idColaborador)
        {
            try
            {
                return ModelColaboradores.ActualizarColaboradorPrincipal(
                    idColaborador,
                    _regNombre,
                    _regTelefono,
                    _regCorreo,
                    _regDUI,
                    _regIdCargo,
                    _regObjetivo,
                    _regFoto,
                    _regIdDepto,
                    _regIdEstado);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static bool EliminarColaborador(int idColaborador)
        {
            try
            {
                return ModelColaboradores.EliminarColaborador(idColaborador);
            }
            catch
            {
                return false;
            }
        }

        public static void EliminarListasColaborador(int idColaborador)
        {
            try
            {
                ModelColaboradores.EliminarListasColaborador(
                    idColaborador);
            }
            catch
            {
                // Ignorar
            }
        }

        // PUENTES ATÓMICOS PARA LISTAS

        public static bool InsertarFormacion(
            int id, string inst, string tit,
            int ai, int af, int? d)
        {
            try
            {
                return ModelColaboradores.InsertarFormacion(
                    id, inst, tit, ai, af, d);
            }
            catch
            {
                return false;
            }
        }

        public static bool InsertarExperiencia(
            int id, string car, string ent, int ai, int af)
        {
            try
            {
                return ModelColaboradores.InsertarExperiencia(
                    id, car, ent, ai, af);
            }
            catch
            {
                return false;
            }
        }

        public static bool ProcesarHabilidad(int id, string hab)
        {
            try
            {
                return ModelColaboradores.ProcesarHabilidad(id, hab);
            }
            catch
            {
                return false;
            }
        }

        public static bool ProcesarCompetencia(
            int id, string comp, int dom)
        {
            try
            {
                return ModelColaboradores.ProcesarCompetencia(
                    id, comp, dom);
            }
            catch
            {
                return false;
            }
        }

        public static bool InsertarReferencia(
            int id, string nom, string tel, int tipo)
        {
            try
            {
                return ModelColaboradores.InsertarReferencia(
                    id, nom, tel, tipo);
            }
            catch
            {
                return false;
            }
        }
    }

    // Clase auxiliar para los elementos de ComboBox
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
