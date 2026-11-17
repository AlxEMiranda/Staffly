using Modelo;
using System;
using System.Data;

namespace Controlador
{
    // Controlador de Mi Perfil: conserva la identidad del usuario autenticado.
    // Mantiene la interfaz anterior y añade accesos equivalentes a Colaboradores.
    public static class ControllerMiPerfil
    {
        public static string Nombre { get; set; } = "";
        public static string Telefono { get; set; } = "";
        public static string Correo { get; set; } = "";
        public static string Objetivo { get; set; } = "";
        public static byte[] Foto { get; set; }

        private static int Usuario()
        {
            int id = ControllerLogin.IdUsuario;
            if (id <= 0)
                throw new InvalidOperationException("Inicie sesión para acceder a Mi perfil.");
            return id;
        }

        public static DataTable Obtener()
            => ModelMiPerfil.Obtener(Usuario());

        public static DataTable ObtenerDepartamentos()
            => ModelMiPerfil.ObtenerDepartamentos();

        public static DataTable ObtenerCargos()
            => ModelMiPerfil.ObtenerCargos();

        public static string ObtenerNombreEmpresa()
            => ModelColaboradores.ObtenerNombreEmpresa();

        public static DataTable ObtenerReferencias()
            => ModelMiPerfil.Referencias(Usuario());

        public static void GuardarReferencia(string nombre, string telefono, int tipo)
            => ModelMiPerfil.GuardarReferencia(Usuario(), nombre, telefono, tipo);

        public static void EliminarReferencia(int id)
            => ModelMiPerfil.EliminarReferencia(Usuario(), id);

        public static void GuardarDatosPerfil(string nombre, string correo, string telefono,
            string objetivo, byte[] foto, bool reemplazar, string dui, int departamento, int cargo)
            => ModelMiPerfil.GuardarDatosPerfil(Usuario(), nombre, correo, telefono, objetivo,
                foto, reemplazar, dui, departamento, cargo);

        public static DataTable ObtenerMiPerfil()
            => Obtener();

        public static DataTable ColaboradoresDisponibles()
            => ModelMiPerfil.ColaboradoresDisponibles(Usuario());

        public static void VincularColaborador(int idColaborador)
            => ModelMiPerfil.VincularColaborador(Usuario(), idColaborador);

        public static DataTable Listar(string tipo)
            => ModelMiPerfil.Listar(Usuario(), tipo);

        public static DataTable ObtenerFormaciones()
            => Listar("Formaciones");

        public static DataTable ObtenerExperiencias()
            => Listar("Experiencias");

        public static DataTable ObtenerHabilidades()
            => Listar("Habilidades");

        public static DataTable ObtenerCompetencias()
            => Listar("Competencias");

        public static DataTable Catalogo(string tipo)
            => ModelMiPerfil.Catalogo(tipo);

        public static DataTable ObtenerCatalogoHabilidades()
            => Catalogo("Habilidades");

        public static DataTable ObtenerCatalogoCompetencias()
            => Catalogo("Competencias");

        public static DataTable ObtenerCatalogoDominios()
            => Catalogo("Dominios");

        public static int CrearElementoCatalogo(string tipo, string nombre)
            => ModelMiPerfil.CrearElementoCatalogo(Usuario(), tipo, nombre);

        public static void GuardarDatos(string nombre, string correo, string telefono,
            string biografia, byte[] foto, string mime, bool reemplazar)
            => ModelMiPerfil.GuardarDatos(Usuario(), nombre, correo, telefono,
                biografia, foto, mime, reemplazar);

        public static void GuardarFormacion(int id, string institucion, string titulo,
            int inicio, int? fin, byte[] diploma, string archivo, string mime, bool cambiar)
            => ModelMiPerfil.GuardarFormacion(Usuario(), id, institucion, titulo,
                inicio, fin, diploma, archivo, mime, cambiar);

        public static void GuardarExperiencia(int id, string cargo, string entidad,
            int inicio, int? fin, string descripcion)
            => ModelMiPerfil.GuardarExperiencia(Usuario(), id, cargo, entidad,
                inicio, fin, descripcion);

        public static void GuardarDescripcionExperiencia(int id, string descripcion)
            => ModelMiPerfil.GuardarDescripcionExperiencia(Usuario(), id, descripcion);


        public static void GuardarHabilidadConCertificado(int id, string tipo, byte[] certificado, string archivo, string mime)
            => ModelMiPerfil.GuardarHabilidadConCertificado(Usuario(), id, tipo, certificado, archivo, mime);

        public static void ActualizarHabilidadPerfil(int idRegistro, int idHabilidad, string tipo,
            byte[] certificado, string archivo, string mime)
            => ModelMiPerfil.ActualizarHabilidadPerfil(Usuario(), idRegistro, idHabilidad, tipo,
                certificado, archivo, mime);

        public static byte[] ObtenerCertificadoHabilidad(int id, out string nombre)
            => ModelMiPerfil.ObtenerCertificadoHabilidad(Usuario(), id, out nombre);

        public static void GuardarCatalogo(string tipo, int id, string clasificacion, int dominio)
            => ModelMiPerfil.GuardarCatalogo(Usuario(), tipo, id, clasificacion, dominio);

        public static void Eliminar(string tipo, int id)
            => ModelMiPerfil.Eliminar(Usuario(), tipo, id);

        public static byte[] ObtenerDiploma(int id, out string nombre)
            => ModelMiPerfil.ObtenerDiploma(Usuario(), id, out nombre);

        public static void ActualizarReferencia(int id, string nombre, string telefono, int tipo)
            => ModelMiPerfil.ActualizarReferencia(Usuario(), id, nombre, telefono, tipo);

        public static void ActualizarCompetencia(int id, int idCompetencia, int idDominio)
            => ModelMiPerfil.ActualizarCompetencia(Usuario(), id, idCompetencia, idDominio);

    }
}
