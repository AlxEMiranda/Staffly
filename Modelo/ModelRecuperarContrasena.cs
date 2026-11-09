using Microsoft.Data.SqlClient;
using Modelo.DataAccess;
using System;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Modelo
{
    public static class ModelRecuperarContrasena
    {
        // 0 disponible, -1 inexistente, -2 inactivo, -3 temporal, -4 error, -5 bloqueo administrativo.
        public static int EstadoRecuperacion(string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario)) return -1;
            using (var cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null) return -4;
                using (var cmd = new SqlCommand(@"SELECT id_estado_usuario, bloqueado_hasta,
                    GETDATE() AS ahora FROM usuarios WHERE nombre_usuario=@usuario", cn))
                {
                    cmd.Parameters.AddWithValue("@usuario", nombreUsuario.Trim());
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return -1;
                        int estado = Convert.ToInt32(r["id_estado_usuario"]);
                        if (estado == 3) return -5;
                        if (estado != 1) return -2;
                        if (r["bloqueado_hasta"] != DBNull.Value &&
                            Convert.ToDateTime(r["bloqueado_hasta"]) > Convert.ToDateTime(r["ahora"])) return -3;
                        return 0;
                    }
                }
            }
        }

        public static string GenerarYGuardarPin(string nombreUsuario)
        {
            if (EstadoRecuperacion(nombreUsuario) != 0) return null;
            using (var cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null) return null;
                string correo;
                int id;
                using (var cmd = new SqlCommand(@"SELECT id_usuario, correo FROM usuarios
                    WHERE nombre_usuario=@usuario AND id_estado_usuario=1
                    AND (bloqueado_hasta IS NULL OR bloqueado_hasta<=GETDATE())", cn))
                {
                    cmd.Parameters.AddWithValue("@usuario", nombreUsuario.Trim());
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        id = Convert.ToInt32(r["id_usuario"]);
                        correo = Convert.ToString(r["correo"]);
                    }
                }
                if (string.IsNullOrWhiteSpace(correo)) return null;
                string pin = GenerarPin();
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (var cmd = new SqlCommand(@"INSERT INTO pines_recuperacion
                            (pin, fecha_creacion, fecha_vencimiento, intentos, usado, id_usuario, pin_validado)
                            SELECT @pin, GETDATE(), DATEADD(MINUTE,10,GETDATE()),0,0,id_usuario,0
                            FROM usuarios WITH (UPDLOCK, HOLDLOCK)
                            WHERE id_usuario=@id AND id_estado_usuario=1
                            AND (bloqueado_hasta IS NULL OR bloqueado_hasta<=GETDATE())", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@pin", Hash(pin));
                            cmd.Parameters.AddWithValue("@id", id);
                            if (cmd.ExecuteNonQuery() != 1) { tx.Rollback(); return null; }
                        }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
                // Si falla SMTP, no se informa que se envió el PIN.
                if (!EnviarCorreoConPin(cn, correo, pin)) return null;
                return correo;
            }
        }

        public static bool ValidarPin(string nombreUsuario, string pinIngresado)
        {
            if (EstadoRecuperacion(nombreUsuario) != 0 || string.IsNullOrWhiteSpace(pinIngresado)) return false;
            using (var cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null) return false;
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int idPin; string hash; int intentos; DateTime vence; bool usado; bool validado;
                        using (var cmd = new SqlCommand(@"SELECT TOP 1 p.id_pin,p.pin,p.intentos,p.fecha_vencimiento,
                            p.usado,p.pin_validado FROM pines_recuperacion p WITH (UPDLOCK, HOLDLOCK)
                            INNER JOIN usuarios u ON u.id_usuario=p.id_usuario
                            WHERE u.nombre_usuario=@usuario AND u.id_estado_usuario=1
                            AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta<=GETDATE())
                            AND p.pin_validado=1 AND p.usado=0 AND p.intentos<3
                            AND p.fecha_vencimiento>GETDATE()
                            AND p.id_pin=(SELECT TOP 1 p2.id_pin FROM pines_recuperacion p2
                                WHERE p2.id_usuario=u.id_usuario
                                ORDER BY p2.fecha_creacion DESC,p2.id_pin DESC)
                            ORDER BY p.fecha_creacion DESC,p.id_pin DESC", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@usuario", nombreUsuario.Trim());
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read()) { tx.Commit(); return false; }
                                idPin = Convert.ToInt32(r["id_pin"]);
                                hash = Convert.ToString(r["pin"]);
                                intentos = Convert.ToInt32(r["intentos"]);
                                vence = Convert.ToDateTime(r["fecha_vencimiento"]);
                                usado = Convert.ToInt32(r["usado"]) != 0;
                                validado = Convert.ToInt32(r["pin_validado"]) != 0;
                            }
                        }
                        if (usado || validado || intentos >= 3 || vence <= DateTime.Now)
                        { tx.Commit(); return false; }
                        bool correcto = string.Equals(hash, Hash(pinIngresado), StringComparison.OrdinalIgnoreCase);
                        using (var cmd = new SqlCommand(correcto
                            ? "UPDATE pines_recuperacion SET pin_validado=1 WHERE id_pin=@id"
                            : "UPDATE pines_recuperacion SET intentos=intentos+1 WHERE id_pin=@id", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", idPin);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                        return correcto;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static bool ActualizarContrasena(string nombreUsuario, string nuevaContrasena)
        {
            if (EstadoRecuperacion(nombreUsuario) != 0 || !ContrasenaSegura(nuevaContrasena)) return false;
            using (var cn = DbConnectionHelper.GetConexion())
            {
                if (cn == null) return false;
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int idPin;
                        using (var cmd = new SqlCommand(@"SELECT TOP 1 p.id_pin
                            FROM pines_recuperacion p WITH (UPDLOCK,HOLDLOCK)
                            INNER JOIN usuarios u WITH (UPDLOCK,HOLDLOCK) ON u.id_usuario=p.id_usuario
                            WHERE u.nombre_usuario=@usuario AND u.id_estado_usuario=1
                            AND (u.bloqueado_hasta IS NULL OR u.bloqueado_hasta<=GETDATE())
                            AND p.pin_validado=1 AND p.usado=0 AND p.intentos<3
                            AND p.fecha_vencimiento>GETDATE()
                            AND p.id_pin=(SELECT TOP 1 p2.id_pin FROM pines_recuperacion p2
                                WHERE p2.id_usuario=u.id_usuario
                                ORDER BY p2.fecha_creacion DESC,p2.id_pin DESC)
                            ORDER BY p.fecha_creacion DESC,p.id_pin DESC", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@usuario", nombreUsuario.Trim());
                            object value = cmd.ExecuteScalar();
                            if (value == null) { tx.Rollback(); return false; }
                            idPin = Convert.ToInt32(value);
                        }
                        using (var cmd = new SqlCommand(@"UPDATE usuarios SET clave=@clave,
                            debe_cambiar_clave=0, intentos_fallidos=0, bloqueado_hasta=NULL
                            WHERE nombre_usuario=@usuario AND id_estado_usuario=1
                            AND (bloqueado_hasta IS NULL OR bloqueado_hasta<=GETDATE())", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@clave", Hash(nuevaContrasena));
                            cmd.Parameters.AddWithValue("@usuario", nombreUsuario.Trim());
                            if (cmd.ExecuteNonQuery() != 1) { tx.Rollback(); return false; }
                        }
                        using (var cmd = new SqlCommand("UPDATE pines_recuperacion SET usado=1 WHERE id_pin=@id", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", idPin);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                        return true;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        private static bool ContrasenaSegura(string s)
        {
            if (string.IsNullOrWhiteSpace(s) || s.Length < 8 || s.Length > 128) return false;
            bool may = false, min = false, dig = false, esp = false;
            foreach (char c in s)
            {
                if (char.IsWhiteSpace(c)) return false;
                if (char.IsUpper(c)) may = true;
                else if (char.IsLower(c)) min = true;
                else if (char.IsDigit(c)) dig = true;
                else esp = true;
            }
            return may && min && dig && esp;
        }
        private static string GenerarPin()
        {
            byte[] b = new byte[4];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(b);
            return (100000 + (BitConverter.ToUInt32(b, 0) % 900000)).ToString();
        }
        private static string Hash(string texto)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
        private static bool EnviarCorreoConPin(SqlConnection cn, string destino, string pin)
        {
            string remitente, empresa;
            using (var cmd = new SqlCommand("SELECT TOP 1 correo,nombre_empresa FROM empresa WHERE id_empresa=1", cn))
            using (var r = cmd.ExecuteReader())
            {
                if (!r.Read()) return false;
                remitente = Convert.ToString(r["correo"]);
                empresa = Convert.ToString(r["nombre_empresa"]);
            }
            if (string.IsNullOrWhiteSpace(remitente)) return false;
            string clave;
            using (var cmd = new SqlCommand("SELECT valor FROM configuraciones WHERE clave='clave_aplicacion'", cn))
                clave = Convert.ToString(cmd.ExecuteScalar());
            if (string.IsNullOrWhiteSpace(clave)) return false;
            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            using (var correo = new MailMessage())
            {
                smtp.Credentials = new NetworkCredential(remitente, clave);
                smtp.EnableSsl = true;
                smtp.Timeout = 10000;
                correo.From = new MailAddress(remitente, empresa ?? "Staffly");
                correo.To.Add(destino);
                correo.Subject = "PIN de recuperación - Staffly";
                correo.Body = "Tu PIN de recuperación es: " + pin + ". Vence en 10 minutos.";
                smtp.Send(correo);
            }
            return true;
        }
    }
}
