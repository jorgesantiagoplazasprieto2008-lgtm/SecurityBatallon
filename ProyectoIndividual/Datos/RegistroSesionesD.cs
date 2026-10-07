using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ProyectoIndividual.Datos
{
    public class RegistroSesionesD
    {
        public int ObtenerIdUsuarioPorEmail(string email)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT Id FROM Usuario WHERE Email = @email AND Activo = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@email", email);

                object result = cmd.ExecuteScalar();

                if (result == null)
                    return 0;
                return Convert.ToInt32(result);
            }
        }

        public void RegistrarCierreSesion(string email)
        {
            try
            {
                int idUsuario = ObtenerIdUsuarioPorEmail(email);

                if (idUsuario == 0)
                    return;

                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();

                    string query = @"WITH UltimaSesion AS (
                                        SELECT TOP 1 FechaFin 
                                        FROM SesionUsuario 
                                        WHERE IdUsuario = @idUsuario 
                                        AND FechaFin IS NULL 
                                        ORDER BY FechaInicio DESC
                                    )
                                    UPDATE UltimaSesion 
                                    SET FechaFin = GETDATE()";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                    int filasActualizadas = cmd.ExecuteNonQuery();

                    if (filasActualizadas == 0)
                    {
                        query = @"INSERT INTO SesionUsuario (IdUsuario, FechaInicio, FechaFin, IpEquipo) 
                                  VALUES (@idUsuario, DATEADD(MINUTE, -1, GETDATE()), GETDATE(), NULL)";

                        cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                        cmd.ExecuteNonQuery();
                    }

                    query = @"UPDATE Usuario 
                              SET UltimoAcceso = GETDATE() 
                              WHERE Id = @idUsuario";

                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.ExecuteNonQuery();

                    query = @"INSERT INTO Auditoria (Fecha, IdUsuario, Modulo, Accion, IdRegistro, Descripcion, IpEquipo) 
                              VALUES (GETDATE(), @idUsuario, 'SISTEMA', 'CIERRE_SESION', NULL, 'Cierre de sesión de usuario', NULL)";

                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar cierre de sesión: " + ex.Message);
            }
        }

        public void RegistrarInicioSesion(string email, string ipEquipo = null)
        {
            try
            {
                int idUsuario = ObtenerIdUsuarioPorEmail(email);

                if (idUsuario == 0)
                    return;

                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();

                    string query = @"INSERT INTO SesionUsuario (IdUsuario, FechaInicio, IpEquipo) 
                                     VALUES (@idUsuario, GETDATE(), @ipEquipo)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@ipEquipo", (object)ipEquipo ?? DBNull.Value);

                    cmd.ExecuteNonQuery();

                    query = @"UPDATE Usuario 
                              SET UltimoAcceso = GETDATE() 
                              WHERE Id = @idUsuario";

                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.ExecuteNonQuery();

                    query = @"INSERT INTO Auditoria (Fecha, IdUsuario, Modulo, Accion, IdRegistro, Descripcion, IpEquipo) 
                              VALUES (GETDATE(), @idUsuario, 'SISTEMA', 'INICIO_SESION', NULL, 'Inicio de sesión de usuario', @ipEquipo)";

                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@ipEquipo", (object)ipEquipo ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar inicio de sesión: " + ex.Message);
            }
        }

        public bool VerificarSesionActiva(string email)
        {
            try
            {
                int idUsuario = ObtenerIdUsuarioPorEmail(email);

                if (idUsuario == 0)
                    return false;

                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();
                    string query = @"SELECT COUNT(*) FROM SesionUsuario 
                                     WHERE IdUsuario = @idUsuario 
                                     AND FechaFin IS NULL";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public List<SesionUsuario> ObtenerHistorialSesiones(string email = null)
        {
            List<SesionUsuario> listaSesiones = new List<SesionUsuario>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"SELECT su.Id, u.Email, u.Nombre AS NombreUsuario, su.FechaInicio, su.FechaFin, su.IpEquipo,
                                        DATEDIFF(MINUTE, su.FechaInicio, ISNULL(su.FechaFin, GETDATE())) AS DuracionMinutos
                                 FROM SesionUsuario su
                                 INNER JOIN Usuario u ON su.IdUsuario = u.Id";

                if (!string.IsNullOrEmpty(email))
                {
                    query += " WHERE u.Email = @email";
                }

                query += " ORDER BY su.FechaInicio DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                if (!string.IsNullOrEmpty(email))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                }

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    SesionUsuario sesion = new SesionUsuario();
                    sesion.Id = Convert.ToInt32(reader["Id"]);
                    sesion.Email = reader["Email"].ToString();
                    sesion.NombreUsuario = reader["NombreUsuario"].ToString();
                    sesion.FechaInicio = Convert.ToDateTime(reader["FechaInicio"]);
                    sesion.IpEquipo = reader["IpEquipo"] != DBNull.Value ? reader["IpEquipo"].ToString() : null;

                    if (reader["FechaFin"] != DBNull.Value)
                    {
                        sesion.FechaFin = Convert.ToDateTime(reader["FechaFin"]);
                    }
                    else
                    {
                        sesion.FechaFin = null;
                    }

                    sesion.DuracionMinutos = Convert.ToInt32(reader["DuracionMinutos"]);

                    listaSesiones.Add(sesion);
                }

                reader.Close();
                return listaSesiones;
            }
        }

        public List<Auditoria> ObtenerAuditoria(int idUsuario = 0, string modulo = null)
        {
            List<Auditoria> listaAuditoria = new List<Auditoria>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"SELECT a.Id, a.Fecha, u.Email AS Usuario, u.Nombre AS NombreUsuario, 
                                        a.Modulo, a.Accion, a.Descripcion, a.IpEquipo, a.IdRegistro
                                 FROM Auditoria a
                                 INNER JOIN Usuario u ON a.IdUsuario = u.Id
                                 WHERE 1=1";

                if (idUsuario > 0)
                {
                    query += " AND a.IdUsuario = @idUsuario";
                }

                if (!string.IsNullOrEmpty(modulo))
                {
                    query += " AND a.Modulo = @modulo";
                }

                query += " ORDER BY a.Fecha DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                if (idUsuario > 0)
                {
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                }

                if (!string.IsNullOrEmpty(modulo))
                {
                    cmd.Parameters.AddWithValue("@modulo", modulo);
                }

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Auditoria auditoria = new Auditoria();
                    auditoria.Id = Convert.ToInt32(reader["Id"]);
                    auditoria.Fecha = Convert.ToDateTime(reader["Fecha"]);
                    auditoria.Usuario = reader["Usuario"].ToString();
                    auditoria.NombreUsuario = reader["NombreUsuario"].ToString();
                    auditoria.Modulo = reader["Modulo"].ToString();
                    auditoria.Accion = reader["Accion"].ToString();
                    auditoria.Descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : null;
                    auditoria.IpEquipo = reader["IpEquipo"] != DBNull.Value ? reader["IpEquipo"].ToString() : null;

                    if (reader["IdRegistro"] != DBNull.Value)
                    {
                        auditoria.IdRegistro = Convert.ToInt32(reader["IdRegistro"]);
                    }
                    else
                    {
                        auditoria.IdRegistro = null;
                    }

                    listaAuditoria.Add(auditoria);
                }

                reader.Close();
                return listaAuditoria;
            }
        }

               public List<Usuario> ObtenerUsuariosActivos()
        {
            List<Usuario> listaUsuarios = new List<Usuario>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"SELECT Id, Nombre, Email, UltimoAcceso, Activo, IdRol
                                 FROM Usuario
                                 WHERE Activo = 1
                                 ORDER BY Nombre";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.Id = Convert.ToInt32(reader["Id"]);
                    usuario.Nombre = reader["Nombre"].ToString();
                    usuario.Email = reader["Email"].ToString();             
                    usuario.Activo = Convert.ToBoolean(reader["Activo"]);
                    usuario.IdRol = Convert.ToInt32(reader["IdRol"]);

                    listaUsuarios.Add(usuario);
                }

                reader.Close();
                return listaUsuarios;
            }
        }

        public SesionUsuario ObtenerSesionActiva(int idUsuario)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"SELECT TOP 1 Id, IdUsuario, FechaInicio, IpEquipo
                                 FROM SesionUsuario
                                 WHERE IdUsuario = @idUsuario AND FechaFin IS NULL
                                 ORDER BY FechaInicio DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    SesionUsuario sesion = new SesionUsuario();
                    sesion.Id = Convert.ToInt32(reader["Id"]);
                    sesion.IdUsuario = Convert.ToInt32(reader["IdUsuario"]);
                    sesion.FechaInicio = Convert.ToDateTime(reader["FechaInicio"]);
                    sesion.IpEquipo = reader["IpEquipo"] != DBNull.Value ? reader["IpEquipo"].ToString() : null;
                    sesion.FechaFin = null;

                    reader.Close();
                    return sesion;
                }

                reader.Close();
                return null;
            }
        }

        public List<Auditoria> ObtenerAuditoriaPorFechas(DateTime fechaInicio, DateTime fechaFin, int idUsuario = 0)
        {
            List<Auditoria> listaAuditoria = new List<Auditoria>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"SELECT a.Id, a.Fecha, u.Email AS Usuario, u.Nombre AS NombreUsuario, 
                                        a.Modulo, a.Accion, a.Descripcion, a.IpEquipo, a.IdRegistro
                                 FROM Auditoria a
                                 INNER JOIN Usuario u ON a.IdUsuario = u.Id
                                 WHERE a.Fecha >= @fechaInicio AND a.Fecha <= @fechaFin";

                if (idUsuario > 0)
                {
                    query += " AND a.IdUsuario = @idUsuario";
                }

                query += " ORDER BY a.Fecha DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@fechaFin", fechaFin);

                if (idUsuario > 0)
                {
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                }

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Auditoria auditoria = new Auditoria();
                    auditoria.Id = Convert.ToInt32(reader["Id"]);
                    auditoria.Fecha = Convert.ToDateTime(reader["Fecha"]);
                    auditoria.Usuario = reader["Usuario"].ToString();
                    auditoria.NombreUsuario = reader["NombreUsuario"].ToString();
                    auditoria.Modulo = reader["Modulo"].ToString();
                    auditoria.Accion = reader["Accion"].ToString();
                    auditoria.Descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : null;
                    auditoria.IpEquipo = reader["IpEquipo"] != DBNull.Value ? reader["IpEquipo"].ToString() : null;

                    if (reader["IdRegistro"] != DBNull.Value)
                    {
                        auditoria.IdRegistro = Convert.ToInt32(reader["IdRegistro"]);
                    }
                    else
                    {
                        auditoria.IdRegistro = null;
                    }

                    listaAuditoria.Add(auditoria);
                }

                reader.Close();
                return listaAuditoria;
            }
        }

        public bool RegistrarEventoAuditoria(int idUsuario, string modulo, string accion, string descripcion = null, int? idRegistro = null, string ipEquipo = null)
        {
            if (idUsuario <= 0)
                return false;

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"INSERT INTO Auditoria (Fecha, IdUsuario, Modulo, Accion, IdRegistro, Descripcion, IpEquipo) 
                                 VALUES (GETDATE(), @idUsuario, @modulo, @accion, @idRegistro, @descripcion, @ipEquipo)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@modulo", modulo ?? "SISTEMA");
                    cmd.Parameters.AddWithValue("@accion", accion ?? "GENERAL");
                    cmd.Parameters.AddWithValue("@idRegistro", (object)idRegistro ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ipEquipo", (object)ipEquipo ?? DBNull.Value);

                    int resultado = cmd.ExecuteNonQuery();
                    return resultado > 0;
                }
            }
        }
    }
}