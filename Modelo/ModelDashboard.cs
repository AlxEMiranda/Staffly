
using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;

namespace Modelo
{
    public static class ModelDashboard
    {
        private static DataTable Consultar(string sql)
        {
            using (var conexion = DbConnectionHelper.GetConexion())
            {
                if (conexion == null)
                    throw new InvalidOperationException(
                        "No se pudo conectar a SQL Server.");

                using (var cmd = new SqlCommand(sql, conexion))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var tabla = new DataTable();
                    adapter.Fill(tabla);
                    return tabla;
                }
            }
        }

        // INDICADORES PRINCIPALES
        public static DataTable ObtenerResumen() => Consultar(@"
            SELECT
                COUNT(*) AS Total,
                COALESCE(SUM(CASE
                    WHEN ec.estado_colaborador = 'Activo'
                    THEN 1 ELSE 0 END), 0) AS Activos,
                COALESCE(SUM(CASE
                    WHEN ec.estado_colaborador <> 'Activo'
                         OR ec.estado_colaborador IS NULL
                    THEN 1 ELSE 0 END), 0) AS Inactivos
            FROM dbo.colaboradores c
            LEFT JOIN dbo.estado_colaboradores ec
                ON ec.id_estado_colaborador =
                   c.id_estado_colaborador;");

        // COLABORADORES POR DEPARTAMENTO
        public static DataTable ObtenerPorDepartamento() => Consultar(@"
            SELECT
                d.departamento AS Nombre,
                COUNT(c.id_colaborador) AS Cantidad
            FROM dbo.departamentos d
            LEFT JOIN dbo.colaboradores c
                ON c.id_departamento = d.id_departamento
            GROUP BY
                d.id_departamento,
                d.departamento
            ORDER BY
                Cantidad DESC,
                d.departamento;");

        // COLABORADORES POR CARGO
        public static DataTable ObtenerPorCargo() => Consultar(@"
            SELECT
                COALESCE(ca.cargo, 'Sin cargo') AS Nombre,
                COUNT(*) AS Cantidad
            FROM dbo.colaboradores c
            LEFT JOIN dbo.cargos ca
                ON ca.id_cargo = c.id_cargo
            GROUP BY ca.cargo
            ORDER BY Cantidad DESC, Nombre;");

        // USUARIOS DEL SISTEMA
        public static DataTable ObtenerUsuarios() => Consultar(@"
            SELECT
                u.nombre_usuario,
                r.rol,
                eu.estado_usuario,
                u.ultimo_acceso
            FROM dbo.usuarios u
            INNER JOIN dbo.roles r
                ON r.id_rol = u.id_rol
            INNER JOIN dbo.estado_usuarios eu
                ON eu.id_estado_usuario =
                   u.id_estado_usuario
            ORDER BY u.nombre_usuario;");

        // COLABORADORES RECIENTES
        public static DataTable ObtenerRecientes() => Consultar(@"
            SELECT TOP (15)
                c.nombre AS Nombre,
                COALESCE(d.departamento,
                    'Sin departamento') AS Departamento,
                COALESCE(ca.cargo,
                    'Sin cargo') AS Cargo,
                ec.estado_colaborador AS Estado,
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
                c.id_colaborador DESC;");
    }
}
