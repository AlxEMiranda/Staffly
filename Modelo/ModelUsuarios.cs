using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    public class ModelUsuarios
    {
        private static DataTable Consultar(string sql, params SqlParameter[] parametros)
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddRange(parametros);
                    using (var adaptador = new SqlDataAdapter(comando))
                    {
                        var tablaDatos = new DataTable();
                        adaptador.Fill(tablaDatos);
                        return tablaDatos;
                    }
                }
            }
        }

        private static SqlParameter Parametro(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        // Obtiene los usuarios para mostrarlos en la tabla.
        public static DataTable ObtenerUsuarios(string filtro)
        {
            return Consultar(@"SELECT u.id_usuario, u.id_colaborador, u.nombre_usuario, u.nombre,
                u.correo, r.rol, u.id_rol, eu.estado_usuario, u.id_estado_usuario,
                u.fecha_creacion, u.ultimo_acceso, u.intentos_fallidos, u.bloqueado_hasta, c.nombre AS colaborador
                FROM usuarios u
                INNER JOIN roles r ON r.id_rol = u.id_rol
                INNER JOIN estado_usuarios eu ON eu.id_estado_usuario = u.id_estado_usuario
                LEFT JOIN colaboradores c ON c.id_colaborador = u.id_colaborador
                WHERE @filtro = '' OR u.nombre_usuario LIKE '%' + @filtro + '%'
                    OR u.nombre LIKE '%' + @filtro + '%'
                    OR u.correo LIKE '%' + @filtro + '%'
                    OR r.rol LIKE '%' + @filtro + '%'
                ORDER BY u.fecha_creacion DESC", Parametro("@filtro", (filtro ?? "").Trim()));
        }



        // Muestra los colaboradores activos que todavía no tienen un usuario asignado.

        public static DataTable ObtenerColaboradoresDisponibles(
            string filtro,
            int idUsuario)
        {
            return Consultar(
                @"SELECT
            c.id_colaborador,
            c.nombre,
            c.correo,
            c.telefono,
            c.fecha_ingreso,
            c.id_estado_colaborador,
            d.departamento,
            ISNULL(ca.cargo, 'Sin cargo') AS cargo
        FROM colaboradores c
        INNER JOIN departamentos d
            ON d.id_departamento = c.id_departamento
        LEFT JOIN cargos ca
            ON ca.id_cargo = c.id_cargo
        WHERE c.id_estado_colaborador = 1
          AND NOT EXISTS (
              SELECT 1
              FROM usuarios u
              WHERE u.id_colaborador = c.id_colaborador
                AND u.id_usuario <> @idUsuario
          )
          AND (
              @filtro = ''
              OR c.nombre LIKE '%' + @filtro + '%'
              OR c.correo LIKE '%' + @filtro + '%'
          )
        ORDER BY c.nombre",
                Parametro("@filtro", (filtro ?? "").Trim()),
                Parametro("@idUsuario", idUsuario)
            );
        }

        public static DataTable ObtenerRoles() { return Consultar("SELECT id_rol, rol, descripcion FROM roles ORDER BY id_rol"); }
        public static DataTable ObtenerPermisos() { return Consultar("SELECT id_permiso, permiso, grupo, solo_administrador FROM permisos ORDER BY id_permiso"); }
        public static DataTable ObtenerPermisosRol(int idRol)
        {
            return Consultar("SELECT id_permiso FROM permisos_rol WHERE id_rol=@idRol", Parametro("@idRol", idRol));
        }
        public static DataTable ObtenerPermisosUsuario(int idUsuario)
        {
            return Consultar("SELECT id_permiso FROM permisos_usuario WHERE id_usuario=@idUsuario", Parametro("@idUsuario", idUsuario));
        }
        public static DataTable ObtenerUsuario(int idUsuario)
        {
            return Consultar("SELECT id_usuario,id_colaborador,nombre_usuario,nombre,correo,id_rol,id_estado_usuario,intentos_fallidos,bloqueado_hasta FROM usuarios WHERE id_usuario=@id", Parametro("@id", idUsuario));
        }

        public static bool ExisteNombreUsuario(string nombreUsuario, int excluirId = 0)
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var comando = new SqlCommand("SELECT COUNT(1) FROM usuarios WHERE LOWER(LTRIM(RTRIM(nombre_usuario)))=LOWER(LTRIM(RTRIM(@nombre))) AND id_usuario<>@id", conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nombreUsuario);
                    comando.Parameters.AddWithValue("@id", excluirId);
                    return Convert.ToInt32(comando.ExecuteScalar()) > 0;
                }
            }
        }

        // Forma un nombre de usuario a partir del nombre del colaborador y evita repetidos.

        public static string GenerarNombreUsuario(string nombreCompleto)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                throw new ArgumentException("El nombre del colaborador es obligatorio.");

            string normalizado = nombreCompleto.Trim()
                .ToLowerInvariant()
                .Normalize(NormalizationForm.FormD);

            var limpio = new StringBuilder();

            foreach (char letra in normalizado)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(letra)
                    == System.Globalization.UnicodeCategory.NonSpacingMark)
                    continue;

                if ((letra >= 'a' && letra <= 'z') || letra == ' ')
                    limpio.Append(letra);
            }

            string[] partes = limpio.ToString().Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length == 0)
                throw new ArgumentException("El colaborador no tiene un nombre válido.");

            string primerNombre = partes[0];
            string apellido = partes.Length > 1 ? partes[partes.Length - 1] : "";

            var candidatos = new List<string>();

            if (!string.IsNullOrEmpty(apellido))
            {
                candidatos.Add(primerNombre + "." + apellido);

                if (partes.Length >= 3)
                {
                    candidatos.Add(primerNombre + "." +
                        partes[1][0] + "." + apellido);

                    candidatos.Add(primerNombre + "." +
                        partes[partes.Length - 2] + "." + apellido);
                }
            }
            else
            {
                candidatos.Add(primerNombre);
            }

            foreach (string candidato in candidatos.Distinct())
            {
                string usuario = candidato.Length > 40
                    ? candidato.Substring(0, 40).TrimEnd('.')
                    : candidato;

                if (!ExisteNombreUsuario(usuario))
                    return usuario;
            }

            const string caracteres = "abcdefghjkmnpqrstuvwxyz23456789";

            using (var generador = RandomNumberGenerator.Create())
            {
                for (int intento = 0; intento < 30; intento++)
                {
                    byte[] bytes = new byte[4];
                    generador.GetBytes(bytes);

                    var codigo = new StringBuilder();

                    foreach (byte valor in bytes)
                        codigo.Append(caracteres[valor % caracteres.Length]);

                    string baseUsuario = candidatos[0];

                    if (baseUsuario.Length > 35)
                        baseUsuario = baseUsuario.Substring(0, 35).TrimEnd('.');

                    string usuario = baseUsuario + "." + codigo;

                    if (!ExisteNombreUsuario(usuario))
                        return usuario;
                }
            }

            throw new InvalidOperationException(
                "No fue posible generar un nombre de usuario único.");
        }



        // Crea una contraseña temporal con caracteres aleatorios.
        public static string GenerarContrasena()
        {
            const string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string minusculas = "abcdefghijkmnopqrstuvwxyz";
            const string numeros = "23456789";
            const string simbolos = "!@#$%";
            string todos = mayusculas + minusculas + numeros + simbolos;
            using (var rng = RandomNumberGenerator.Create())
            {
                Func<int, int> indice = limite =>
                {
                    var bytes = new byte[4];
                    uint rango = (uint)limite;
                    ulong max = (1UL << 32) - ((1UL << 32) % rango);
                    uint valor;
                    do { rng.GetBytes(bytes); valor = BitConverter.ToUInt32(bytes, 0); }
                    while ((ulong)valor >= max);
                    return (int)(valor % rango);
                };
                var resultado = new List<char>
                {
                    mayusculas[indice(mayusculas.Length)],
                    minusculas[indice(minusculas.Length)],
                    numeros[indice(numeros.Length)],
                    simbolos[indice(simbolos.Length)]
                };
                while (resultado.Count < 16) resultado.Add(todos[indice(todos.Length)]);
                for (int i = resultado.Count - 1; i > 0; i--)
                {
                    int j = indice(i + 1);
                    char temp = resultado[i]; resultado[i] = resultado[j]; resultado[j] = temp;
                }
                return new string(resultado.ToArray());
            }
        }

        // Se usa SHA-256 para que las contraseñas funcionen con el inicio de sesión actual.
        // Más adelante conviene actualizar ambos modelos a un hash con sal.
        public static string CrearHash(string contrasena)
        {
            using (SHA256 algoritmoSha256 = SHA256.Create())
            {
                byte[] bytes = algoritmoSha256.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                var resultado = new StringBuilder();
                foreach (byte valor in bytes) resultado.Append(valor.ToString("x2"));
                return resultado.ToString();
            }
        }


        // Auditoría transaccional: si falla el registro, también se revierte la operación.
        private static int AuditarUsuario(SqlConnection cn, SqlTransaction tx,
            int administrador, int? usuarioAfectado, string accion, string detalle)
        {
            using (var cmd = new SqlCommand(@"
                DECLARE @tipo INT;
                SELECT TOP (1) @tipo = id_tipo_accion
                FROM dbo.tipos_accion WITH (UPDLOCK, HOLDLOCK)
                WHERE tipo_accion = @accion AND categoria = 'Usuarios'
                ORDER BY id_tipo_accion;
                IF @tipo IS NULL
                    THROW 51001, 'Falta configurar el catálogo de auditoría de Usuarios. Ejecute Auditoria_Usuarios.sql.', 1;
                INSERT INTO dbo.actividades
                    (detalle, id_usuario, id_tipo_accion, id_colaborador, id_usuario_afectado)
                VALUES (@detalle, @admin, @tipo, NULL, @afectado);
                SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
            {
                cmd.Parameters.Add("@accion", SqlDbType.VarChar, 30).Value = accion;
                cmd.Parameters.Add("@detalle", SqlDbType.VarChar, 300).Value = detalle;
                cmd.Parameters.Add("@admin", SqlDbType.Int).Value = administrador;
                cmd.Parameters.Add("@afectado", SqlDbType.Int).Value =
                    usuarioAfectado.HasValue ? (object)usuarioAfectado.Value : DBNull.Value;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static void AuditarDetalle(SqlConnection cn, SqlTransaction tx,
            int actividad, string campo, string anterior, string nuevo)
        {
            // No registrar campos que permanecieron iguales.
            if (string.Equals(anterior, nuevo, StringComparison.Ordinal)) return;
            using (var cmd = new SqlCommand(@"
                INSERT INTO dbo.detalle_actividades
                    (id_actividad, campo, valor_anterior, valor_nuevo)
                VALUES (@actividad, @campo, @antes, @despues);", cn, tx))
            {
                cmd.Parameters.Add("@actividad", SqlDbType.Int).Value = actividad;
                cmd.Parameters.Add("@campo", SqlDbType.VarChar, 60).Value = campo;
                cmd.Parameters.Add("@antes", SqlDbType.VarChar, 300).Value =
                    anterior == null ? (object)DBNull.Value : anterior;
                cmd.Parameters.Add("@despues", SqlDbType.VarChar, 300).Value =
                    nuevo == null ? (object)DBNull.Value : nuevo;
                cmd.ExecuteNonQuery();
            }
        }

        private static string NombreUsuarioAuditado(SqlConnection cn, SqlTransaction tx, int id)
        {
            using (var cmd = new SqlCommand(
                "SELECT nombre_usuario FROM dbo.usuarios WHERE id_usuario=@id", cn, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                return Convert.ToString(cmd.ExecuteScalar()) ?? "(desconocido)";
            }
        }

        private static string NombreEstado(int id)
        {
            return id == 1 ? "Activo" : id == 2 ? "Inactivo" :
                id == 3 ? "Bloqueado" : "Desconocido";
        }

        // Validación definitiva en la misma transacción que guarda el usuario.
        public static int GuardarUsuario(int idUsuario, int idColaborador, string nombreUsuario,
            string contrasena, int idRol, int idEstado, IEnumerable<int> permisos, int? idCreador)
        {
            if (idUsuario < 0 || idColaborador <= 0 || (idRol != 1 && idRol != 2 && idRol != 3) ||
                (idEstado != 1 && idEstado != 2) || string.IsNullOrWhiteSpace(nombreUsuario) ||
                nombreUsuario.Trim().Length > 40 || nombreUsuario.Trim().Length < 3 ||
                !Regex.IsMatch(nombreUsuario.Trim(), @"^[a-zA-Z0-9]+(?:[._-][a-zA-Z0-9]+)*$"))
                throw new ArgumentException("Los datos del usuario son inválidos.");
            if (idUsuario == 0 && (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 12 ||
                contrasena.Length > 128 || !contrasena.Any(char.IsUpper) ||
                !contrasena.Any(char.IsLower) || !contrasena.Any(char.IsDigit) ||
                !contrasena.Any(c => !char.IsLetterOrDigit(c))))
                throw new ArgumentException("La contraseña temporal es inválida.");
            if (!idCreador.HasValue || idCreador.Value <= 0)
                throw new UnauthorizedAccessException("No hay un administrador autenticado.");
            if (idUsuario == idCreador.Value)
                throw new InvalidOperationException("No puedes modificar tu propia cuenta.");
            var ids = (permisos ?? Enumerable.Empty<int>()).ToList();
            // El colaborador jamás puede recibir permisos de gestión mediante permisos_usuario.
            if (idRol == 3 && ids.Count > 0)
                throw new UnauthorizedAccessException("El rol Colaborador no admite permisos adicionales.");
            if (ids.Any(x => x <= 0) || ids.Count != ids.Distinct().Count())
                throw new ArgumentException("Permisos inválidos o repetidos.");
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        bool esNuevo = idUsuario == 0;
                        string nombreAnterior = null;
                        int? rolAnterior = null;
                        string permisosAnteriores = null;
                        if (!esNuevo)
                        {
                            using (var anterior = new SqlCommand(@"
                                SELECT nombre_usuario, id_rol FROM dbo.usuarios WITH (UPDLOCK, HOLDLOCK)
                                WHERE id_usuario=@id", conexion, transaccion))
                            {
                                anterior.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;
                                using (var lector = anterior.ExecuteReader())
                                {
                                    if (!lector.Read())
                                        throw new InvalidOperationException("La cuenta ya no existe.");
                                    nombreAnterior = lector.GetString(0);
                                    rolAnterior = lector.GetInt32(1);
                                }
                            }
                            using (var anterior = new SqlCommand(@"
                                SELECT id_permiso FROM dbo.permisos_usuario WHERE id_usuario=@id
                                ORDER BY id_permiso", conexion, transaccion))
                            {
                                anterior.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;
                                var anteriores = new List<string>();
                                using (var lector = anterior.ExecuteReader())
                                    while (lector.Read()) anteriores.Add(lector.GetInt32(0).ToString());
                                permisosAnteriores = string.Join(",", anteriores);
                            }
                        }
                        // Verifica rol y estado actual. El idCreador debe provenir de una sesión confiable.
                        using (var cmd = new SqlCommand(@"SELECT COUNT(1) FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_usuario=@admin AND id_rol=1 AND id_estado_usuario=1
                             AND (bloqueado_hasta IS NULL OR bloqueado_hasta<=GETDATE())
                             AND (id_colaborador IS NULL OR EXISTS (
                                SELECT 1 FROM dbo.colaboradores c
                                WHERE c.id_colaborador=usuarios.id_colaborador
                                  AND c.id_estado_colaborador=1))", conexion, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@admin", idCreador.Value);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                                throw new UnauthorizedAccessException("Solo un administrador activo puede gestionar usuarios.");
                        }
                        using (var cmd = new SqlCommand("SELECT COUNT(1) FROM roles WHERE id_rol=@rol", conexion, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@rol", idRol);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) != 1 || (idRol != 1 && idRol != 2 && idRol != 3))
                                throw new InvalidOperationException("El rol no existe o no está permitido.");
                        }
                        using (var cmd = new SqlCommand(@"SELECT COUNT(1) FROM colaboradores WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_colaborador=@colaborador AND id_estado_colaborador=1", conexion, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@colaborador", idColaborador);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                                throw new InvalidOperationException("El colaborador no existe o está inactivo.");
                        }
                        using (var cmd = new SqlCommand(@"SELECT COUNT(1) FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE LOWER(LTRIM(RTRIM(nombre_usuario)))=LOWER(@nombre) AND id_usuario<>@id", conexion, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@nombre", nombreUsuario.Trim());
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("Ya existe ese nombre de usuario.");
                        }
                        using (var cmd = new SqlCommand(@"SELECT COUNT(1) FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_colaborador=@colaborador AND id_usuario<>@id", conexion, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@colaborador", idColaborador);
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("El colaborador ya tiene una cuenta.");
                        }
                        if (idUsuario > 0)
                        {
                            using (var cmd = new SqlCommand(@"SELECT id_colaborador,id_rol,id_estado_usuario
                                FROM usuarios WITH (UPDLOCK, HOLDLOCK) WHERE id_usuario=@id", conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@id", idUsuario);
                                using (var lector = cmd.ExecuteReader())
                                {
                                    if (!lector.Read()) throw new InvalidOperationException("La cuenta ya no existe.");
                                    if (lector.IsDBNull(0) || lector.GetInt32(0) != idColaborador)
                                        throw new InvalidOperationException("No puedes cambiar el colaborador de una cuenta existente.");
                                    if (lector.GetInt32(2) != idEstado)
                                        throw new InvalidOperationException("El estado de la cuenta se cambia desde Administrar estado.");
                                }
                            }
                            using (var cmd = new SqlCommand(@"SELECT CASE WHEN EXISTS (
                                SELECT 1 FROM usuarios WHERE id_usuario=@id AND id_rol=1 AND id_estado_usuario=1)
                                AND @rol<>1 AND
                                (SELECT COUNT(1) FROM usuarios WITH (UPDLOCK,HOLDLOCK)
                                  WHERE id_rol=1 AND id_estado_usuario=1)<=1
                                THEN 1 ELSE 0 END", conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@id", idUsuario);
                                cmd.Parameters.AddWithValue("@rol", idRol);
                                if (Convert.ToInt32(cmd.ExecuteScalar()) == 1)
                                    throw new InvalidOperationException("No puedes quitar el rol al último administrador activo.");
                            }
                        }
                        // Comprueba cada permiso contra la tabla y las restricciones del rol.
                        foreach (int permiso in ids)
                        {
                            using (var cmd = new SqlCommand(@"SELECT COUNT(1) FROM permisos p
                                WHERE p.id_permiso=@permiso AND (@rol=1 OR p.solo_administrador=0)", conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@permiso", permiso);
                                cmd.Parameters.AddWithValue("@rol", idRol);
                                if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                                    throw new InvalidOperationException("Permiso inexistente o incompatible con el rol: " + permiso);
                            }
                        }
                        string sql = idUsuario == 0
                            ? @"INSERT INTO usuarios(nombre_usuario,nombre,correo,clave,id_rol,id_estado_usuario,id_colaborador,id_usuario_creador,debe_cambiar_clave)
                                SELECT @nombre,c.nombre,c.correo,@clave,@rol,@estado,c.id_colaborador,@creador,1
                                FROM colaboradores c WHERE c.id_colaborador=@colaborador AND c.id_estado_colaborador=1;
                                SELECT CASE WHEN @@ROWCOUNT = 1 THEN CAST(SCOPE_IDENTITY() AS INT) ELSE NULL END;"
                            : @"UPDATE u SET u.nombre_usuario=@nombre,u.nombre=c.nombre,u.correo=c.correo,u.id_rol=@rol
                                FROM usuarios u INNER JOIN colaboradores c ON c.id_colaborador=u.id_colaborador
                                WHERE u.id_usuario=@id AND u.id_colaborador=@colaborador;
                                SELECT CASE WHEN @@ROWCOUNT=1 THEN @id ELSE NULL END;";
                        using (var cmd = new SqlCommand(sql, conexion, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            cmd.Parameters.AddWithValue("@colaborador", idColaborador);
                            cmd.Parameters.AddWithValue("@nombre", nombreUsuario.Trim());
                            cmd.Parameters.AddWithValue("@clave", idUsuario == 0 ? CrearHash(contrasena) : "");
                            cmd.Parameters.AddWithValue("@rol", idRol);
                            cmd.Parameters.AddWithValue("@estado", idEstado);
                            cmd.Parameters.AddWithValue("@creador", idCreador.Value);
                            object resultado = cmd.ExecuteScalar();
                            if (resultado == null || resultado == DBNull.Value)
                                throw new InvalidOperationException("No se pudo guardar la cuenta.");
                            idUsuario = Convert.ToInt32(resultado);
                        }
                        using (var cmd = new SqlCommand("DELETE FROM permisos_usuario WHERE id_usuario=@id", conexion, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            cmd.ExecuteNonQuery();
                        }
                        foreach (int permiso in ids)
                        {
                            using (var cmd = new SqlCommand("INSERT INTO permisos_usuario(id_usuario,id_permiso) VALUES(@id,@permiso)", conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@id", idUsuario);
                                cmd.Parameters.AddWithValue("@permiso", permiso);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        int actividad = AuditarUsuario(conexion, transaccion,
                            idCreador.Value, idUsuario,
                            esNuevo ? "Creación" : "Actualización",
                            (esNuevo ? "Cuenta creada: " : "Cuenta actualizada: ") +
                            nombreUsuario.Trim() + " (ID " + idUsuario + ") por administrador ID " + idCreador.Value + ".");
                        AuditarDetalle(conexion, transaccion, actividad, "Nombre de usuario",
                            nombreAnterior, nombreUsuario.Trim());
                        AuditarDetalle(conexion, transaccion, actividad, "Rol",
                            rolAnterior.HasValue ? rolAnterior.Value.ToString() : null, idRol.ToString());
                        AuditarDetalle(conexion, transaccion, actividad, "Permisos",
                            permisosAnteriores, string.Join(",", ids.OrderBy(x => x)));
                        transaccion.Commit();
                        return idUsuario;
                    }
                    catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                    {
                        transaccion.Rollback();
                        throw new InvalidOperationException("Ya existe un usuario o una cuenta para ese colaborador.", ex);
                    }
                    catch { transaccion.Rollback(); throw; }
                }
            }
        }

        // Se conserva la firma para compatibilidad, pero se bloquea la eliminación sin autorización.
        public static bool EliminarUsuario(int idUsuario)
        {
            throw new InvalidOperationException(
                "Para eliminar una cuenta usa EliminarUsuarioDefinitivamente con autorización del administrador.");
        }

        // Actualiza la contraseña y notifica al correo registrado del usuario.
        // Firma heredada: no permite cambios sin autorización del administrador.
        public static void CambiarContrasena(int idUsuario, string contrasena)
        {
            throw new UnauthorizedAccessException("El restablecimiento requiere contraseña del administrador.");
        }

        // Restablece la clave con autorización comprobada dentro de una transacción.
        public static void RestablecerContrasenaAdministrativamente(int idUsuario,
            string nuevaContrasena, int idAdministrador, string contrasenaAdministrador)
        {
            if (idUsuario <= 0 || idAdministrador <= 0 || idUsuario == idAdministrador)
                throw new InvalidOperationException("Selecciona otra cuenta válida para restablecer.");
            if (string.IsNullOrWhiteSpace(nuevaContrasena) || nuevaContrasena.Length < 12 ||
                nuevaContrasena.Length > 128 || nuevaContrasena.Any(char.IsWhiteSpace) ||
                !nuevaContrasena.Any(char.IsUpper) || !nuevaContrasena.Any(char.IsLower) ||
                !nuevaContrasena.Any(char.IsDigit) || !nuevaContrasena.Any(c => !char.IsLetterOrDigit(c)))
                throw new ArgumentException("La nueva contraseña debe tener de 12 a 128 caracteres, mayúsculas, minúsculas, números y símbolos, sin espacios.");
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new InvalidOperationException("No se pudo conectar a SQL Server.");
                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        VerificarAdministrador(conexion, transaccion, idAdministrador, contrasenaAdministrador);
                        using (var comando = new SqlCommand(@"UPDATE usuarios SET clave = @clave,
                            debe_cambiar_clave = 1, intentos_fallidos = 0, bloqueado_hasta = NULL
                            WHERE id_usuario = @id", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@clave", CrearHash(nuevaContrasena));
                            comando.Parameters.AddWithValue("@id", idUsuario);
                            if (comando.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("No se encontró el usuario.");
                        }
                        // Las sesiones anteriores dejan de ser válidas después del restablecimiento.
                        using (var cerrar = new SqlCommand(@"
                            UPDATE dbo.sesiones SET fin=GETDATE()
                            WHERE id_usuario=@usuario AND fin IS NULL", conexion, transaccion))
                        {
                            cerrar.Parameters.Add("@usuario", SqlDbType.Int).Value = idUsuario;
                            cerrar.ExecuteNonQuery();
                        }
                        string nombreAfectado = NombreUsuarioAuditado(conexion, transaccion, idUsuario);
                        AuditarUsuario(conexion, transaccion, idAdministrador, idUsuario,
                            "Restablecimiento", "Contraseña restablecida administrativamente para " +
                            nombreAfectado + " (ID " + idUsuario + "). Se invalidaron las sesiones.");
                        transaccion.Commit();
                    }
                    catch { transaccion.Rollback(); throw; }
                }
            }
        }

        // Notificación posterior al restablecimiento. La contraseña se pasa solo en memoria.
        // Llamar solo después de que RestablecerContrasenaAdministrativamente haya finalizado.
        public static void NotificarRestablecimientoAdministrativo(int idUsuario, string contrasenaTemporal)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("El usuario es inválido.");
            if (string.IsNullOrWhiteSpace(contrasenaTemporal))
                throw new ArgumentException("La contraseña temporal es obligatoria.");

            string correoDestino;
            string nombreUsuario;
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null)
                    throw new InvalidOperationException("No se pudo conectar a SQL Server para notificar.");

                using (var comando = new SqlCommand(@"SELECT nombre_usuario, correo
                    FROM usuarios WHERE id_usuario = @id AND debe_cambiar_clave = 1", conexion))
                {
                    comando.Parameters.AddWithValue("@id", idUsuario);
                    using (var lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                            throw new InvalidOperationException("No se encontró un restablecimiento pendiente para esta cuenta.");
                        nombreUsuario = lector["nombre_usuario"].ToString();
                        correoDestino = lector["correo"].ToString();
                    }
                }
            }
            EnviarCorreoCambioContrasena(correoDestino, nombreUsuario, contrasenaTemporal);
        }


        public static void EnviarCorreoBienvenida(int idUsuario, string contrasenaTemporal)
        {
            string nombreCompleto, nombreUsuario, departamento, correoDestino;
            string correoRemitente, nombreEmpresa, claveAplicacion;

            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var comando = new SqlCommand(@"
                    SELECT u.nombre, u.nombre_usuario, u.correo,
                           ISNULL(d.departamento, 'Sin departamento') AS departamento
                    FROM usuarios u
                    LEFT JOIN colaboradores c ON c.id_colaborador = u.id_colaborador
                    LEFT JOIN departamentos d ON d.id_departamento = c.id_departamento
                    WHERE u.id_usuario = @id", conexion))
                {
                    comando.Parameters.AddWithValue("@id", idUsuario);
                    using (var lector = comando.ExecuteReader())
                    {
                        if (!lector.Read()) throw new Exception("No se encontró el usuario creado.");
                        nombreCompleto = lector["nombre"].ToString();
                        nombreUsuario = lector["nombre_usuario"].ToString();
                        correoDestino = lector["correo"].ToString();
                        departamento = lector["departamento"].ToString();
                    }
                }
                using (var comando = new SqlCommand(
                    "SELECT TOP 1 correo, nombre_empresa FROM empresa WHERE id_empresa=1", conexion))
                using (var lector = comando.ExecuteReader())
                {
                    if (!lector.Read()) throw new Exception("No se encontró la empresa configurada.");
                    correoRemitente = lector["correo"].ToString();
                    nombreEmpresa = lector["nombre_empresa"].ToString();
                }
                using (var comando = new SqlCommand(
                    "SELECT valor FROM configuraciones WHERE clave=@clave", conexion))
                {
                    comando.Parameters.AddWithValue("@clave", "clave_aplicacion");
                    claveAplicacion = comando.ExecuteScalar()?.ToString();
                }
            }

            if (string.IsNullOrWhiteSpace(correoDestino))
                throw new Exception("El colaborador no tiene un correo registrado.");
            if (string.IsNullOrWhiteSpace(correoRemitente) || string.IsNullOrWhiteSpace(claveAplicacion))
                throw new Exception("Configura el correo de la empresa y la clave_aplicacion.");
            if (string.IsNullOrWhiteSpace(nombreEmpresa)) nombreEmpresa = "Staffly";

            string Seguro(string valor) => WebUtility.HtmlEncode(valor ?? "");
            using (var mensaje = new MailMessage())
            using (var cliente = new SmtpClient("smtp.gmail.com", 587))
            {
                mensaje.From = new MailAddress(correoRemitente.Trim(), nombreEmpresa);
                mensaje.To.Add(correoDestino.Trim());
                mensaje.Subject = "¡Bienvenido a la familia de " + nombreEmpresa + "!";
                mensaje.SubjectEncoding = Encoding.UTF8;
                mensaje.BodyEncoding = Encoding.UTF8;
                mensaje.IsBodyHtml = true;
                mensaje.Body = $@"<html><body style='margin:0;padding:28px;background:#f5f5f5;font-family:Arial,sans-serif;color:#292929'>
                    <div style='max-width:600px;margin:auto;background:#ffffff;border-radius:12px;overflow:hidden'>
                    <div style='background:#f9bb2f;padding:24px 30px'><h2 style='margin:0'>¡Bienvenido a la familia de {Seguro(nombreEmpresa)}!</h2></div>
                    <div style='padding:28px 30px'>
                    <p>Hola, <strong>{Seguro(nombreCompleto)}</strong>:</p>
                    <p>Nos alegra darte la bienvenida. Hemos creado tu cuenta para acceder a nuestro sistema Staffly.</p>
                    <p>Estos son tus datos de acceso:</p>
                    <table style='width:100%;border-collapse:collapse'>
                    <tr><td style='padding:10px;border-bottom:1px solid #eee'>Nombre completo</td><td><strong>{Seguro(nombreCompleto)}</strong></td></tr>
                    <tr><td style='padding:10px;border-bottom:1px solid #eee'>Departamento</td><td><strong>{Seguro(departamento)}</strong></td></tr>
                    <tr><td style='padding:10px;border-bottom:1px solid #eee'>Usuario</td><td><strong>{Seguro(nombreUsuario)}</strong></td></tr>
                    <tr><td style='padding:10px;border-bottom:1px solid #eee'>Contraseña temporal</td><td><strong>{Seguro(contrasenaTemporal)}</strong></td></tr>
                    </table>
                    <p>Por seguridad, cambia esta contraseña cuando inicies sesión por primera vez y no la compartas.</p>
                    <p>¡Te deseamos muchos éxitos en esta nueva etapa!</p>
                    <p>Atentamente,<br><strong>Equipo de {Seguro(nombreEmpresa)}</strong></p>
                    <hr style='border:0;border-top:1px solid #eee'/>
                    <p style='color:#888;font-size:12px'>Este es un correo automático de Staffly.</p>
                    </div></div></body></html>";
                cliente.DeliveryMethod = SmtpDeliveryMethod.Network;
                cliente.UseDefaultCredentials = false;
                cliente.Credentials = new NetworkCredential(correoRemitente.Trim(), claveAplicacion.Trim());
                cliente.EnableSsl = true;
                cliente.Timeout = 30000;
                cliente.Send(mensaje);
            }
        }

        // Envía la notificación usando el correo y la clave de aplicación de Staffly.
        private static void EnviarCorreoCambioContrasena(string correoDestino, string nombreUsuario, string contrasenaTemporal)
        {
            if (string.IsNullOrWhiteSpace(correoDestino))
                throw new Exception("El usuario no tiene un correo registrado.");

            string correoRemitente;
            string nombreEmpresa;
            string claveAplicacion;

            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");

                using (var comando = new SqlCommand(
                    "SELECT TOP 1 correo, nombre_empresa FROM empresa WHERE id_empresa=1", conexion))
                using (var lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                        throw new Exception("No se encontró la configuración de la empresa.");

                    correoRemitente = lector["correo"].ToString();
                    nombreEmpresa = lector["nombre_empresa"].ToString();
                }

                using (var comando = new SqlCommand(
                    "SELECT valor FROM configuraciones WHERE clave=@clave", conexion))
                {
                    comando.Parameters.AddWithValue("@clave", "clave_aplicacion");
                    claveAplicacion = comando.ExecuteScalar()?.ToString();
                }
            }

            if (string.IsNullOrWhiteSpace(correoRemitente) ||
                string.IsNullOrWhiteSpace(claveAplicacion))
                throw new Exception("Falta configurar el correo o la clave de aplicación.");

            if (string.IsNullOrWhiteSpace(nombreEmpresa)) nombreEmpresa = "Staffly";

            using (var mensaje = new MailMessage())
            using (var cliente = new SmtpClient("smtp.gmail.com", 587))
            {
                mensaje.From = new MailAddress(correoRemitente, nombreEmpresa);
                mensaje.To.Add(correoDestino);
                mensaje.Subject = "Contraseña actualizada - " + nombreEmpresa;
                mensaje.IsBodyHtml = true;

                // Se codifican los valores para que el contenido sea HTML seguro.
                string empresaHtml = WebUtility.HtmlEncode(nombreEmpresa);
                string usuarioHtml = WebUtility.HtmlEncode(nombreUsuario);
                string claveHtml = WebUtility.HtmlEncode(contrasenaTemporal);
                mensaje.Body = $@"<html><body style='font-family:Arial,sans-serif;background:#f4f4f4;padding:20px;'>
                    <div style='max-width:600px;margin:auto;background:white;padding:30px;border-radius:10px;'>
                    <h2 style='color:#d99213;'>Contraseña actualizada</h2>
                    <p>Hola, <strong>{usuarioHtml}</strong>.</p>
                    <p>Un administrador actualizó la contraseña de tu cuenta en <strong>{empresaHtml}</strong>.</p>
                    <p>Estos son tus datos de acceso temporal:</p>
                    <table style='width:100%;border-collapse:collapse'>
                    <tr><td style='padding:10px;border-bottom:1px solid #eee'>Usuario</td><td><strong>{usuarioHtml}</strong></td></tr>
                    <tr><td style='padding:10px;border-bottom:1px solid #eee'>Contraseña temporal</td><td><strong>{claveHtml}</strong></td></tr>
                    </table>
                    <p>Al iniciar sesión, deberás cambiar esta contraseña temporal. No la compartas.</p>
                    <p>Si no esperabas este cambio, comunícate con el administrador del sistema.</p>
                    <hr style='border:0;border-top:1px solid #eee;'>
                    <p style='color:#777;font-size:12px;'>Notificación automática de Staffly.</p>
                    </div></body></html>";

                cliente.DeliveryMethod = SmtpDeliveryMethod.Network;
                cliente.UseDefaultCredentials = false;
                cliente.Credentials = new NetworkCredential(correoRemitente.Trim(), claveAplicacion.Trim());
                cliente.EnableSsl = true;
                cliente.Timeout = 30000;
                mensaje.SubjectEncoding = Encoding.UTF8;
                mensaje.BodyEncoding = Encoding.UTF8;

                try
                {
                    cliente.Send(mensaje);
                }
                catch (SmtpException ex)
                {
                    string detalle = ex.Message;
                    Exception errorInterno = ex.InnerException;
                    while (errorInterno != null)
                    {
                        detalle += " | " + errorInterno.Message;
                        errorInterno = errorInterno.InnerException;
                    }
                    throw new Exception("SMTP (" + ex.StatusCode + "): " + detalle, ex);
                }
            }
        }
        // Verifica la contraseña del administrador con el mismo algoritmo del login.
        // No inicia una sesión ni modifica la contraseña almacenada.
        private static void VerificarAdministrador(SqlConnection conexion,
            SqlTransaction transaccion, int idAdministrador, string contrasena)
        {
            if (idAdministrador <= 0 || string.IsNullOrWhiteSpace(contrasena))
                throw new UnauthorizedAccessException("Ingresa la contraseña del administrador.");

            string hashGuardado = null;
            using (var comando = new SqlCommand(@"
                SELECT u.clave
                FROM dbo.usuarios u WITH (UPDLOCK, HOLDLOCK)
                WHERE u.id_usuario = @administrador
                  AND u.id_rol = 1
                  AND u.id_estado_usuario = 1
                  AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta <= GETDATE())
                  AND (u.id_colaborador IS NULL OR EXISTS (
                      SELECT 1 FROM dbo.colaboradores c
                      WHERE c.id_colaborador = u.id_colaborador
                        AND c.id_estado_colaborador = 1))",
                conexion, transaccion))
            {
                comando.Parameters.Add("@administrador", SqlDbType.Int).Value = idAdministrador;
                object resultado = comando.ExecuteScalar();
                if (resultado != null && resultado != DBNull.Value)
                    hashGuardado = Convert.ToString(resultado);
            }

            bool legado;
            if (string.IsNullOrWhiteSpace(hashGuardado) ||
                !SeguridadContrasenas.Verificar(contrasena, hashGuardado, out legado))
                throw new UnauthorizedAccessException(
                    "La contraseña es incorrecta o tu cuenta no tiene permisos de administrador.");
        }

        // Cambia el estado sin eliminar la cuenta ni sus relaciones.
        public static void CambiarEstadoUsuario(int idUsuario, int idEstado,
            int idAdministrador, string contrasenaAdministrador)
        {
            if (idUsuario <= 0 || idUsuario == idAdministrador)
                throw new InvalidOperationException("No puedes modificar tu propia cuenta o un usuario inválido.");
            if (idEstado != 1 && idEstado != 2 && idEstado != 3)
                throw new ArgumentException("El estado debe ser Activo, Inactivo o Bloqueado.");

            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        VerificarAdministrador(conexion, transaccion, idAdministrador, contrasenaAdministrador);
                        int estadoAnterior;
                        using (var anterior = new SqlCommand(@"
                            SELECT id_estado_usuario FROM dbo.usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_usuario=@id", conexion, transaccion))
                        {
                            anterior.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;
                            object valor = anterior.ExecuteScalar();
                            if (valor == null || valor == DBNull.Value)
                                throw new InvalidOperationException("El usuario no existe.");
                            estadoAnterior = Convert.ToInt32(valor);
                        }
                        if (idEstado == 1)
                        {
                            using (var verificarLaboral = new SqlCommand(@"SELECT COUNT(1) FROM dbo.usuarios u
                                LEFT JOIN dbo.colaboradores c ON c.id_colaborador=u.id_colaborador
                                WHERE u.id_usuario=@usuario AND (u.id_colaborador IS NULL OR
                                (c.id_colaborador IS NOT NULL AND c.id_estado_colaborador=1))", conexion, transaccion))
                            {
                                verificarLaboral.Parameters.AddWithValue("@usuario", idUsuario);
                                if (Convert.ToInt32(verificarLaboral.ExecuteScalar()) != 1)
                                    throw new InvalidOperationException("No se puede activar: colaborador dado de baja o inexistente.");
                            }
                        }
                        if (idEstado != 1)
                        {
                            using (var verificar = new SqlCommand(@"
                                SELECT CASE WHEN EXISTS (
                                    SELECT 1 FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                                    WHERE id_usuario=@usuario AND id_rol=1 AND id_estado_usuario=1)
                                AND (SELECT COUNT(1) FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                                     WHERE id_rol=1 AND id_estado_usuario=1) <= 1
                                THEN 1 ELSE 0 END", conexion, transaccion))
                            {
                                verificar.Parameters.AddWithValue("@usuario", idUsuario);
                                if (Convert.ToInt32(verificar.ExecuteScalar()) == 1)
                                    throw new InvalidOperationException("No puedes desactivar al último administrador activo.");
                            }
                        }
                        using (var comando = new SqlCommand(@"UPDATE usuarios
                            SET id_estado_usuario = @estado
                            WHERE id_usuario = @usuario AND id_usuario <> @administrador
                            AND id_estado_usuario <> @estado", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@estado", idEstado);
                            comando.Parameters.AddWithValue("@usuario", idUsuario);
                            comando.Parameters.AddWithValue("@administrador", idAdministrador);
                            if (comando.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("El usuario no existe o ya tiene el estado seleccionado.");
                        }
                        if (idEstado != 1)
                        {
                            using (var cerrar = new SqlCommand(@"
                                UPDATE dbo.sesiones SET fin=GETDATE()
                                WHERE id_usuario=@usuario AND fin IS NULL", conexion, transaccion))
                            {
                                cerrar.Parameters.Add("@usuario", SqlDbType.Int).Value = idUsuario;
                                cerrar.ExecuteNonQuery();
                            }
                        }
                        string nombreAfectado = NombreUsuarioAuditado(conexion, transaccion, idUsuario);
                        int actividad = AuditarUsuario(conexion, transaccion, idAdministrador, idUsuario,
                            "Cambio de estado", "Estado de " + nombreAfectado + " (ID " + idUsuario +
                            ") cambiado de " + NombreEstado(estadoAnterior) + " a " + NombreEstado(idEstado) + ".");
                        AuditarDetalle(conexion, transaccion, actividad, "Estado",
                            NombreEstado(estadoAnterior), NombreEstado(idEstado));
                        transaccion.Commit();
                    }
                    catch { transaccion.Rollback(); throw; }
                }
            }
        }

        // Desbloquea temporal o administrativamente (estado 3) con autorización.
        // No reactiva usuarios inactivos (estado 2). Reinicia historial de bloqueos.
        public static void DesbloquearUsuario(int idUsuario, int idAdministrador,
            string contrasenaAdministrador)
        {
            if (idUsuario <= 0 || idUsuario == idAdministrador)
                throw new InvalidOperationException("No puedes desbloquear tu propia cuenta o un usuario inválido.");
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new InvalidOperationException("No se pudo conectar a SQL Server.");
                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        VerificarAdministrador(conexion, transaccion, idAdministrador, contrasenaAdministrador);
                        using (var verificarLaboral = new SqlCommand(@"SELECT COUNT(1) FROM dbo.usuarios u
                            LEFT JOIN dbo.colaboradores c ON c.id_colaborador=u.id_colaborador
                            WHERE u.id_usuario=@usuario AND (u.id_estado_usuario<>3 OR u.id_colaborador IS NULL OR
                            (c.id_colaborador IS NOT NULL AND c.id_estado_colaborador=1))", conexion, transaccion))
                        {
                            verificarLaboral.Parameters.AddWithValue("@usuario", idUsuario);
                            if (Convert.ToInt32(verificarLaboral.ExecuteScalar()) != 1)
                                throw new InvalidOperationException("No se puede desbloquear una cuenta de colaborador inactivo.");
                        }
                        using (var comando = new SqlCommand(@"UPDATE usuarios
                            SET intentos_fallidos = 0, bloqueado_hasta = NULL,
                                bloqueos_temporales = 0,
                                id_estado_usuario = CASE WHEN id_estado_usuario = 3 THEN 1
                                    ELSE id_estado_usuario END
                            WHERE id_usuario = @usuario
                              AND (id_estado_usuario=3 OR bloqueado_hasta IS NOT NULL)
                              AND id_estado_usuario<>2", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@usuario", idUsuario);
                            if (comando.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("La cuenta no está bloqueada o está inactiva.");
                        }
                        string nombreAfectado = NombreUsuarioAuditado(conexion, transaccion, idUsuario);
                        AuditarUsuario(conexion, transaccion, idAdministrador, idUsuario,
                            "Desbloqueo", "Desbloqueo administrativo de " + nombreAfectado +
                            " (ID " + idUsuario + ").");
                        transaccion.Commit();
                    }
                    catch { transaccion.Rollback(); throw; }
                }
            }
        }

        // La eliminación permanente exige estado Inactivo y credenciales de administrador.
        public static void EliminarUsuarioDefinitivamente(int idUsuario,
            int idAdministrador, string contrasenaAdministrador)
        {
            if (idUsuario <= 0 || idUsuario == idAdministrador)
                throw new InvalidOperationException("No puedes eliminar tu propia cuenta o un usuario inválido.");

            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null) throw new Exception("No se pudo conectar a SQL Server.");
                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        VerificarAdministrador(conexion, transaccion, idAdministrador, contrasenaAdministrador);
                        string nombreEliminado = NombreUsuarioAuditado(conexion, transaccion, idUsuario);
                        using (var comprobar = new SqlCommand(@"SELECT id_estado_usuario FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_usuario = @usuario", conexion, transaccion))
                        {
                            comprobar.Parameters.AddWithValue("@usuario", idUsuario);
                            object estado = comprobar.ExecuteScalar();
                            if (estado == null || estado == DBNull.Value)
                                throw new InvalidOperationException("El usuario ya no existe.");
                            if (Convert.ToInt32(estado) != 2)
                                throw new InvalidOperationException("Solo puedes eliminar definitivamente usuarios inactivos.");
                        }
                        // La creación o los cambios administrativos sobre esta cuenta
                        // no cuentan como actividad realizada por el usuario.
                        // Se protege el historial propio, las sesiones y otros registros
                        // operativos que deben conservar su autoría.
                        using (var historial = new SqlCommand(@"
                            SELECT CASE WHEN
                                EXISTS (SELECT 1 FROM dbo.actividades WHERE id_usuario=@usuario)
                                OR EXISTS (SELECT 1 FROM dbo.sesiones WHERE id_usuario=@usuario)
                                OR EXISTS (SELECT 1 FROM dbo.solicitudes_contrasena
                                           WHERE id_usuario=@usuario OR id_usuario_atiende=@usuario)
                                OR EXISTS (SELECT 1 FROM dbo.pines_recuperacion WHERE id_usuario=@usuario)
                                OR EXISTS (SELECT 1 FROM dbo.colaboradores WHERE id_usuario_registro=@usuario)
                            THEN 1 ELSE 0 END", conexion, transaccion))
                        {
                            historial.Parameters.Add("@usuario", SqlDbType.Int).Value = idUsuario;
                            if (Convert.ToInt32(historial.ExecuteScalar()) != 0)
                                throw new InvalidOperationException(
                                    "El usuario tiene actividades, sesiones u otros registros históricos propios. " +
                                    "Consérvalo inactivo para proteger la auditoría.");
                        }
                        // Preservar el historial administrativo sin dejar referencias
                        // foráneas a una cuenta que ya no existirá.
                        using (var comando = new SqlCommand(@"
                            UPDATE dbo.actividades SET id_usuario_afectado=NULL
                                WHERE id_usuario_afectado=@usuario;
                            UPDATE dbo.usuarios SET id_usuario_creador=NULL
                                WHERE id_usuario_creador=@usuario;
                            DELETE FROM dbo.notificaciones_usuario WHERE id_usuario=@usuario;
                            DELETE FROM dbo.preferencias_notificaciones WHERE id_usuario=@usuario;",
                            conexion, transaccion))
                        {
                            comando.Parameters.Add("@usuario", SqlDbType.Int).Value = idUsuario;
                            comando.ExecuteNonQuery();
                        }
                        using (var comando = new SqlCommand(
                            "DELETE FROM permisos_usuario WHERE id_usuario = @usuario", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@usuario", idUsuario);
                            comando.ExecuteNonQuery();
                        }
                        using (var comando = new SqlCommand(@"DELETE FROM usuarios
                            WHERE id_usuario = @usuario AND id_estado_usuario = 2
                            AND id_usuario <> @administrador", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@usuario", idUsuario);
                            comando.Parameters.AddWithValue("@administrador", idAdministrador);
                            if (comando.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("No se pudo eliminar el usuario.");
                        }
                        // No referenciar la cuenta borrada: la FK de actividades debe seguir válida.
                        AuditarUsuario(conexion, transaccion, idAdministrador, null,
                            "Eliminación", "Cuenta eliminada definitivamente: " +
                            nombreEliminado + " (ID " + idUsuario + ") por administrador ID " +
                            idAdministrador + ".");
                        transaccion.Commit();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        transaccion.Rollback();
                        throw new InvalidOperationException(
                            "No se puede eliminar esta cuenta porque tiene registros relacionados. " +
                            "Conserva el usuario inactivo para mantener el historial.", ex);
                    }
                    catch { transaccion.Rollback(); throw; }
                }
            }
        }

    }
}
