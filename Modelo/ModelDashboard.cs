
using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;

namespace Modelo
{
    public static class ModelDashboard
    {
        // ==========================================
        // CONSULTAS A SQL SERVER
        // ==========================================

        private static DataTable Consultar(string sql)
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null)
                    throw new InvalidOperationException(
                        "No se pudo establecer conexión con SQL Server.");

                using (var comando = new SqlCommand(sql, conexion))
                using (var adaptador = new SqlDataAdapter(comando))
                {
                    comando.CommandTimeout = 30;

                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    return tabla;
                }
            }
        }

        // ==========================================
        // INDICADORES PRINCIPALES
        // ==========================================

        public static DataTable ObtenerResumen()
        {
            const string sql = @"
                SELECT
                    COUNT(*) AS Total,

                    COALESCE(SUM(
                        CASE
                            WHEN ec.estado_colaborador = 'Activo'
                            THEN 1
                            ELSE 0
                        END
                    ), 0) AS Activos,

                    COALESCE(SUM(
                        CASE
                            WHEN ec.estado_colaborador <> 'Activo'
                                 OR ec.estado_colaborador IS NULL
                            THEN 1
                            ELSE 0
                        END
                    ), 0) AS Inactivos

                FROM dbo.colaboradores c

                LEFT JOIN dbo.estado_colaboradores ec
                    ON ec.id_estado_colaborador =
                       c.id_estado_colaborador;";

            return Consultar(sql);
        }

        // ==========================================
        // COLABORADORES POR DEPARTAMENTO
        // ==========================================

        public static DataTable ObtenerPorDepartamento()
        {
            const string sql = @"
                SELECT
                    COALESCE(d.departamento,
                        'Sin departamento') AS Nombre,

                    COUNT(*) AS Cantidad

                FROM dbo.colaboradores c

                LEFT JOIN dbo.departamentos d
                    ON d.id_departamento = c.id_departamento

                GROUP BY
                    d.departamento

                ORDER BY
                    Cantidad DESC,
                    Nombre;";

            return Consultar(sql);
        }

        // ==========================================
        // COLABORADORES POR CARGO
        // ==========================================

        public static DataTable ObtenerPorCargo()
        {
            const string sql = @"
                SELECT
                    COALESCE(ca.cargo,
                        'Sin cargo') AS Nombre,

                    COUNT(*) AS Cantidad

                FROM dbo.colaboradores c

                LEFT JOIN dbo.cargos ca
                    ON ca.id_cargo = c.id_cargo

                GROUP BY
                    ca.cargo

                ORDER BY
                    Cantidad DESC,
                    Nombre;";

            return Consultar(sql);
        }

        // ==========================================
        // USUARIOS DEL SISTEMA
        // ==========================================

        public static DataTable ObtenerUsuarios()
        {
            const string sql = @"
                SELECT
                    u.nombre_usuario,

                    COALESCE(r.rol,
                        'Sin rol') AS rol,

                    CASE
                        WHEN u.id_estado_usuario = 3
                            THEN 'Bloqueado'

                        WHEN u.id_estado_usuario <> 1
                            THEN 'Inactivo'

                        WHEN u.bloqueado_hasta > GETDATE()
                            THEN 'Bloqueado temporalmente'

                        ELSE 'Activo'
                    END AS estado_usuario,

                    u.ultimo_acceso,

                    CAST(
                        CASE
                            WHEN u.id_estado_usuario = 1
                                 AND (
                                     u.bloqueado_hasta IS NULL
                                     OR u.bloqueado_hasta <= GETDATE()
                                 )
                                 AND EXISTS
                                 (
                                     SELECT 1
                                     FROM dbo.sesiones s
                                     WHERE s.id_usuario = u.id_usuario
                                       AND s.fin IS NULL
                                       AND s.ultima_actividad >=
                                           DATEADD(MINUTE, -15, GETDATE())
                                 )
                            THEN 1
                            ELSE 0
                        END
                    AS BIT) AS en_linea

                FROM dbo.usuarios u

                LEFT JOIN dbo.roles r
                    ON r.id_rol = u.id_rol

                ORDER BY u.nombre_usuario;";

            return Consultar(sql);
        }

        // ==========================================
        // COLABORADORES RECIENTES
        // ==========================================

        public static DataTable ObtenerRecientes()
        {
            const string sql = @"
                SELECT TOP (15)

                    c.nombre AS Nombre,

                    COALESCE(d.departamento,
                        'Sin departamento') AS Departamento,

                    COALESCE(ca.cargo,
                        'Sin cargo') AS Cargo,

                    COALESCE(ec.estado_colaborador,
                        'Sin especificar') AS Estado,

                    c.fecha_ingreso AS FechaIngreso

                FROM dbo.colaboradores c

                LEFT JOIN dbo.departamentos d
                    ON d.id_departamento = c.id_departamento

                LEFT JOIN dbo.cargos ca
                    ON ca.id_cargo = c.id_cargo

                LEFT JOIN dbo.estado_colaboradores ec
                    ON ec.id_estado_colaborador =
                       c.id_estado_colaborador

                ORDER BY
                    c.fecha_ingreso DESC,
                    c.id_colaborador DESC;";

            return Consultar(sql);
        }
    }
}
