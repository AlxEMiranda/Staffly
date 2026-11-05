using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Modelo
{
    public class ModelColaboradores
    {
        private ModelColaboradores() { }

        // ==========================================
        // CONSULTAS
        // ==========================================
        public static DataTable ObtenerColaboradores(SqlConnection conexion, string filtro = "", int idDepto = 0, int idEstado = 0)
        {
            try
            {
                string query = @"SELECT c.IdColaborador, c.Nombre, c.Correo, cat.Cargo, c.Telefono, 
                        c.FechaIngreso, d.Departamento, ec.EstadoColaborador, 
                        c.IdDepartamento, c.IdEstadoColaborador
                    FROM Colaboradores c
                    INNER JOIN Departamentos d ON c.IdDepartamento = d.IdDepartamento
                    INNER JOIN EstadoColaboradores ec ON c.IdEstadoColaborador = ec.IdEstadoColaborador
                    LEFT JOIN Cargos cat ON c.IdCargo = cat.IdCargo
                    WHERE (@Filtro = '' OR @Filtro IS NULL OR
                         c.Nombre LIKE @Filtro + '%' OR           
                         c.Nombre LIKE '% ' + @Filtro + '%' OR    
                         c.Correo LIKE @Filtro + '%' OR           
                         cat.Cargo LIKE @Filtro + '%')              
                    AND (@IdDepto = 0 OR c.IdDepartamento = @IdDepto)
                    AND (@IdEstado = 0 OR c.IdEstadoColaborador = @IdEstado)
                    ORDER BY c.FechaIngreso DESC";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    if (string.IsNullOrEmpty(filtro)) cmd.Parameters.AddWithValue("@Filtro", DBNull.Value);
                    else cmd.Parameters.AddWithValue("@Filtro", filtro.Trim());

                    cmd.Parameters.AddWithValue("@IdDepto", idDepto);
                    cmd.Parameters.AddWithValue("@IdEstado", idEstado);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch { return null; }
        }

        public static DataTable ObtenerColaboradorPorId(SqlConnection conexion, int id)
        {
            try
            {
                string query = @"SELECT c.IdColaborador, c.Nombre, c.Telefono, c.Correo, c.DUI, 
                                c.IdCargo, c.Objetivo, c.Foto, c.FechaIngreso, c.IdDepartamento, 
                                c.IdEstadoColaborador
                         FROM Colaboradores c WHERE c.IdColaborador = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch { return null; }
        }

        public static Dictionary<string, int> ObtenerEstadisticas(SqlConnection conexion)
        {
            try
            {
                string query = @"SELECT COUNT(*) as Total,
                        SUM(CASE WHEN IdEstadoColaborador = 1 THEN 1 ELSE 0 END) as Activos,
                        SUM(CASE WHEN IdEstadoColaborador = 2 THEN 1 ELSE 0 END) as Inactivos,
                        28 as HojasIncompletas FROM Colaboradores";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Dictionary<string, int>
                        {
                            { "Total", Convert.ToInt32(reader["Total"]) },
                            { "Activos", Convert.ToInt32(reader["Activos"]) },
                            { "Inactivos", Convert.ToInt32(reader["Inactivos"]) },
                            { "HojasIncompletas", Convert.ToInt32(reader["HojasIncompletas"]) }
                        };
                    }
                }
                return new Dictionary<string, int> { { "Total", 0 }, { "Activos", 0 }, { "Inactivos", 0 }, { "HojasIncompletas", 0 } };
            }
            catch { return null; }
        }

        public static DataTable ObtenerConteoPorDepartamento(SqlConnection conexion)
        {
            try
            {
                string query = @"SELECT d.IdDepartamento, d.Departamento, COUNT(c.IdColaborador) as Cantidad
                    FROM Departamentos d LEFT JOIN Colaboradores c ON d.IdDepartamento = c.IdDepartamento
                    GROUP BY d.IdDepartamento, d.Departamento ORDER BY d.Departamento";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch { return null; }
        }

        public static DataTable ObtenerDepartamentos(SqlConnection conexion)
        {
            try
            {
                string query = "SELECT IdDepartamento, Departamento FROM Departamentos ORDER BY Departamento";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch { return null; }
        }

        public static DataTable ObtenerCargos(SqlConnection conexion)
        {
            try
            {
                string query = "SELECT IdCargo, Cargo FROM Cargos ORDER BY Cargo";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch { return null; }
        }

        // Consultas para listas existentes (para edición)
        public static DataTable ObtenerFormacionesPorColaborador(SqlConnection conn, int id)
        {
            string q = "SELECT Institucion, Titulo, AnioInicio, AnioFin, IdDepartamento FROM Formaciones WHERE IdColaborador=@Id";
            using (var cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var da = new SqlDataAdapter(cmd)) { DataTable dt = new DataTable(); da.Fill(dt); return dt; }
            }
        }
        public static DataTable ObtenerExperienciasPorColaborador(SqlConnection conn, int id)
        {
            string q = "SELECT Cargo, Institucion, AnioInicio, AnioFin FROM Experiencias WHERE IdColaborador=@Id";
            using (var cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var da = new SqlDataAdapter(cmd)) { DataTable dt = new DataTable(); da.Fill(dt); return dt; }
            }
        }
        public static DataTable ObtenerHabilidadesPorColaborador(SqlConnection conn, int id)
        {
            string q = "SELECT h.Habilidad FROM HabilidadesColaborador hc JOIN Habilidades h ON hc.IdHabilidad=h.IdHabilidad WHERE hc.IdColaborador=@Id";
            using (var cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var da = new SqlDataAdapter(cmd)) { DataTable dt = new DataTable(); da.Fill(dt); return dt; }
            }
        }
        public static DataTable ObtenerCompetenciasPorColaborador(SqlConnection conn, int id)
        {
            string q = "SELECT comp.Competencia, cc.IdDominio FROM CompetenciasColaborador cc JOIN Competencias comp ON cc.IdCompetencia=comp.IdCompetencia WHERE cc.IdColaborador=@Id";
            using (var cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var da = new SqlDataAdapter(cmd)) { DataTable dt = new DataTable(); da.Fill(dt); return dt; }
            }
        }
        public static DataTable ObtenerReferenciasPorColaborador(SqlConnection conn, int id)
        {
            string q = "SELECT Nombre, Telefono, IdTipoReferencia FROM Referencias WHERE IdColaborador=@Id";
            using (var cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var da = new SqlDataAdapter(cmd)) { DataTable dt = new DataTable(); da.Fill(dt); return dt; }
            }
        }

        // ==========================================
        // REGISTRO Y ACTUALIZACIÓN
        // ==========================================

        public static int RegistrarColaboradorPrincipal(
            SqlConnection conexion, string nombre, string telefono, string correo, string dui,
            int idCargo, string objetivo, byte[] foto, int idDepto, int idEstado, int idUserReg)
        {
            try
            {
                string query = @"INSERT INTO Colaboradores 
                                (Nombre, Telefono, Correo, DUI, IdCargo, Objetivo, Foto, FechaIngreso, IdDepartamento, IdEstadoColaborador, IdUsuarioRegistro) 
                                VALUES (@N,@T,@C,@DUI,@IC,@O,@F,GETDATE(),@D,@E,@U); SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@N", nombre);
                    cmd.Parameters.AddWithValue("@T", telefono);
                    cmd.Parameters.AddWithValue("@C", correo);
                    cmd.Parameters.AddWithValue("@DUI", (object)dui ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IC", idCargo > 0 ? (object)idCargo : DBNull.Value);
                    cmd.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@F", (object)foto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@D", idDepto);
                    cmd.Parameters.AddWithValue("@E", idEstado);
                    cmd.Parameters.AddWithValue("@U", idUserReg);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex) { throw new Exception("Error al registrar: " + ex.Message); }
        }

        public static bool ActualizarColaboradorPrincipal(
    SqlConnection conexion, int idColaborador, string nombre, string telefono, string correo, string dui,
    int idCargo, string objetivo, byte[] foto, int idDepto, int idEstado)
        {
            try
            {
                // Usamos ISNULL para mantener la foto anterior si se pasa null
                string query = @"UPDATE Colaboradores SET 
                        Nombre=@N, Telefono=@T, Correo=@C, DUI=@DUI, IdCargo=@IC, 
                        Objetivo=@O, Foto=ISNULL(@F, Foto), IdDepartamento=@D, 
                        IdEstadoColaborador=@E WHERE IdColaborador=@Id";

                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Id", idColaborador);
                    cmd.Parameters.AddWithValue("@N", nombre);
                    cmd.Parameters.AddWithValue("@T", telefono);
                    cmd.Parameters.AddWithValue("@C", correo);
                    cmd.Parameters.AddWithValue("@DUI", (object)dui ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IC", idCargo > 0 ? (object)idCargo : DBNull.Value);
                    cmd.Parameters.AddWithValue("@O", (object)objetivo ?? DBNull.Value);

                    // CORRECCIÓN CRÍTICA PARA LA FOTO:
                    // Definir explícitamente el tipo SqlDbType.Image evita el conflicto con nvarchar
                    SqlParameter paramFoto = new SqlParameter("@F", SqlDbType.Image);
                    if (foto == null || foto.Length == 0)
                    {
                        paramFoto.Value = DBNull.Value;
                    }
                    else
                    {
                        paramFoto.Value = foto;
                    }
                    cmd.Parameters.Add(paramFoto);

                    cmd.Parameters.AddWithValue("@D", idDepto);
                    cmd.Parameters.AddWithValue("@E", idEstado);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error SQL al actualizar: " + ex.Message);
            }
        }

        // ==========================================
        // ELIMINACIÓN
        // ==========================================

        public static void EliminarListasColaborador(SqlConnection conn, int idColaborador)
        {
            try
            {
                string[] queries = {
                    "DELETE FROM HabilidadesColaborador WHERE IdColaborador=@Id",
                    "DELETE FROM CompetenciasColaborador WHERE IdColaborador=@Id",
                    "DELETE FROM Referencias WHERE IdColaborador=@Id",
                    "DELETE FROM Experiencias WHERE IdColaborador=@Id",
                    "DELETE FROM Formaciones WHERE IdColaborador=@Id"
                };

                foreach (string q in queries)
                {
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", idColaborador);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { /* Ignorar errores parciales */ }
        }

        public static bool EliminarColaborador(SqlConnection conn, int idColaborador)
        {
            try
            {
                EliminarListasColaborador(conn, idColaborador);
                string q = "DELETE FROM Colaboradores WHERE IdColaborador=@Id";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", idColaborador);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }

        // ==========================================
        // INSERCIÓN DE LISTAS (PUENTES ATÓMICOS)
        // ==========================================
        public static bool InsertarFormacion(SqlConnection conn, int id, string inst, string tit, int ai, int af, int? depto)
        {
            try
            {
                string q = "INSERT INTO Formaciones(Institucion,Titulo,AnioInicio,AnioFin,IdDepartamento,IdColaborador)VALUES(@I,@T,@AI,@AF,@D,@C)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@I", inst); cmd.Parameters.AddWithValue("@T", tit);
                    cmd.Parameters.AddWithValue("@AI", ai); cmd.Parameters.AddWithValue("@AF", af);
                    cmd.Parameters.AddWithValue("@D", depto.HasValue ? (object)depto.Value : DBNull.Value); cmd.Parameters.AddWithValue("@C", id); return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }
        public static bool InsertarExperiencia(SqlConnection conn, int id, string car, string ent, int ai, int af)
        {
            try
            {
                string q = "INSERT INTO Experiencias(Cargo,Institucion,AnioInicio,AnioFin,IdColaborador)VALUES(@C,@I,@AI,@AF,@Co)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@C", car); cmd.Parameters.AddWithValue("@I", ent);
                    cmd.Parameters.AddWithValue("@AI", ai); cmd.Parameters.AddWithValue("@AF", af); cmd.Parameters.AddWithValue("@Co", id); return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }
        public static int ObtenerOCrearHabilidad(SqlConnection conn, string hab)
        {
            try
            {
                using (SqlCommand chk = new SqlCommand("SELECT IdHabilidad FROM Habilidades WHERE Habilidad=@H", conn)) { chk.Parameters.AddWithValue("@H", hab); var r = chk.ExecuteScalar(); if (r != null) return (int)r; }
                using (SqlCommand ins = new SqlCommand("INSERT INTO Habilidades(Habilidad)OUTPUT INSERTED.IdHabilidad VALUES(@H)", conn)) { ins.Parameters.AddWithValue("@H", hab); return (int)ins.ExecuteScalar(); }
            }
            catch { return -1; }
        }
        public static bool RelacionarHabilidad(SqlConnection conn, int id, int idHab)
        {
            try
            {
                string q = "INSERT INTO HabilidadesColaborador(IdColaborador,IdHabilidad)VALUES(@C,@H)";
                using (SqlCommand cmd = new SqlCommand(q, conn)) { cmd.Parameters.AddWithValue("@C", id); cmd.Parameters.AddWithValue("@H", idHab); return cmd.ExecuteNonQuery() > 0; }
            }
            catch { return false; }
        }
        public static int ObtenerOCrearCompetencia(SqlConnection conn, string comp)
        {
            try
            {
                using (SqlCommand chk = new SqlCommand("SELECT IdCompetencia FROM Competencias WHERE Competencia=@C", conn)) { chk.Parameters.AddWithValue("@C", comp); var r = chk.ExecuteScalar(); if (r != null) return (int)r; }
                using (SqlCommand ins = new SqlCommand("INSERT INTO Competencias(Competencia)OUTPUT INSERTED.IdCompetencia VALUES(@C)", conn)) { ins.Parameters.AddWithValue("@C", comp); return (int)ins.ExecuteScalar(); }
            }
            catch { return -1; }
        }
        public static bool RelacionarCompetencia(SqlConnection conn, int id, int idComp, int dom)
        {
            try
            {
                string q = "INSERT INTO CompetenciasColaborador(IdColaborador,IdCompetencia,IdDominio)VALUES(@C,@Co,@D)";
                using (SqlCommand cmd = new SqlCommand(q, conn)) { cmd.Parameters.AddWithValue("@C", id); cmd.Parameters.AddWithValue("@Co", idComp); cmd.Parameters.AddWithValue("@D", dom); return cmd.ExecuteNonQuery() > 0; }
            }
            catch { return false; }
        }
        public static bool InsertarReferencia(SqlConnection conn, int id, string nom, string tel, int tipo)
        {
            try
            {
                string q = "INSERT INTO Referencias(Nombre,Telefono,IdTipoReferencia,IdColaborador)VALUES(@N,@T,@TR,@C)";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@N", nom); cmd.Parameters.AddWithValue("@T", tel);
                    cmd.Parameters.AddWithValue("@TR", tipo); cmd.Parameters.AddWithValue("@C", id); return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }
    }
}