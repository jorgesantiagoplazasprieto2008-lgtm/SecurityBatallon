using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoIndividual.Datos
{
    public class UsuariosD
    {
        public List<Usuario> MtListarUsuarios(string filtro = null, int? idRol = null, bool? soloActivos = null)
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT u.Id, u.Nombre, u.Email, u.IdRol, u.Activo, u.UltimoAcceso,
                                        r.Id AS RolId, r.Nombre AS RolNombre
                                 FROM Usuario u
                                 INNER JOIN TipoRol r ON u.IdRol = r.Id
                                 WHERE 1 = 1";

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    query += " AND (u.Nombre LIKE @Filtro OR u.Email LIKE @Filtro)";
                }

                if (idRol.HasValue && idRol.Value > 0)
                {
                    query += " AND u.IdRol = @IdRol";
                }

                if (soloActivos.HasValue)
                {
                    query += " AND u.Activo = @SoloActivos";
                }

                query += " ORDER BY u.Activo DESC, u.Nombre ASC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        cmd.Parameters.AddWithValue("@Filtro", "%" + filtro.Trim() + "%");
                    }

                    if (idRol.HasValue && idRol.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("@IdRol", idRol.Value);
                    }

                    if (soloActivos.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@SoloActivos", soloActivos.Value);
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Usuario u = new Usuario
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                Email = reader["Email"].ToString(),
                                IdRol = Convert.ToInt32(reader["IdRol"]),
                                Activo = Convert.ToBoolean(reader["Activo"]),
                                UltimoAcceso = reader["UltimoAcceso"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["UltimoAcceso"]) : null,
                                Rol = new TipoRol
                                {
                                    Id = Convert.ToInt32(reader["RolId"]),
                                    Nombre = reader["RolNombre"].ToString()
                                }
                            };
                            lista.Add(u);
                        }
                    }
                }
            }

            return lista;
        }

        public Usuario MtObtenerUsuarioPorId(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT u.Id, u.Nombre, u.Email, u.IdRol, u.Activo, u.UltimoAcceso,
                                        r.Id AS RolId, r.Nombre AS RolNombre
                                 FROM Usuario u
                                 INNER JOIN TipoRol r ON u.IdRol = r.Id
                                 WHERE u.Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Usuario
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                Email = reader["Email"].ToString(),
                                IdRol = Convert.ToInt32(reader["IdRol"]),
                                Activo = Convert.ToBoolean(reader["Activo"]),
                                UltimoAcceso = reader["UltimoAcceso"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["UltimoAcceso"]) : null,
                                Rol = new TipoRol
                                {
                                    Id = Convert.ToInt32(reader["RolId"]),
                                    Nombre = reader["RolNombre"].ToString()
                                }
                            };
                        }
                    }
                }
            }

            return null;
        }

        public bool MtExisteEmail(string email, int excluirId = 0)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT COUNT(*) FROM Usuario WHERE Email = @Email AND Id <> @ExcluirId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email.Trim());
                    cmd.Parameters.AddWithValue("@ExcluirId", excluirId);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public (bool ok, string mensaje, int nuevoId) MtInsertarUsuario(Usuario usuario)
        {
            try
            {
                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();
                    string query = @"INSERT INTO Usuario (Nombre, Email, Contraseña, IdRol, Activo)
                                     VALUES (@Nombre, @Email, @Clave, @IdRol, @Activo);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre.Trim());
                        cmd.Parameters.AddWithValue("@Email", usuario.Email.Trim().ToLower());
                        cmd.Parameters.AddWithValue("@Clave", usuario.Contraseña);
                        cmd.Parameters.AddWithValue("@IdRol", usuario.IdRol);
                        cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

                        object result = cmd.ExecuteScalar();
                        int nuevoId = Convert.ToInt32(result);
                        return (true, "Usuario registrado exitosamente.", nuevoId);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, "Error en base de datos al registrar usuario: " + ex.Message, 0);
            }
        }

        public (bool ok, string mensaje) MtActualizarUsuario(Usuario usuario, bool actualizarClave)
        {
            try
            {
                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();
                    string query = @"UPDATE Usuario 
                                     SET Nombre = @Nombre,
                                         Email = @Email,
                                         IdRol = @IdRol,
                                         Activo = @Activo";

                    if (actualizarClave)
                    {
                        query += ", Contraseña = @Clave";
                    }

                    query += " WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre.Trim());
                        cmd.Parameters.AddWithValue("@Email", usuario.Email.Trim().ToLower());
                        cmd.Parameters.AddWithValue("@IdRol", usuario.IdRol);
                        cmd.Parameters.AddWithValue("@Activo", usuario.Activo);
                        cmd.Parameters.AddWithValue("@Id", usuario.Id);

                        if (actualizarClave)
                        {
                            cmd.Parameters.AddWithValue("@Clave", usuario.Contraseña);
                        }

                        int filas = cmd.ExecuteNonQuery();
                        if (filas > 0)
                            return (true, "Usuario actualizado exitosamente.");
                        return (false, "No se encontró el registro para actualizar.");
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, "Error al actualizar usuario: " + ex.Message);
            }
        }

        public (bool ok, string mensaje) MtCambiarEstadoUsuario(int idUsuario, bool nuevoEstado)
        {
            try
            {
                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();
                    using (SqlTransaction trans = con.BeginTransaction())
                    {
                        try
                        {
                            string query = "UPDATE Usuario SET Activo = @Activo WHERE Id = @Id";
                            using (SqlCommand cmd = new SqlCommand(query, con, trans))
                            {
                                cmd.Parameters.AddWithValue("@Activo", nuevoEstado);
                                cmd.Parameters.AddWithValue("@Id", idUsuario);
                                cmd.ExecuteNonQuery();
                            }

                            // Si se desactiva, cerrar cualquier sesión activa que tenga abierta
                            if (!nuevoEstado)
                            {
                                string queryCierre = @"UPDATE SesionUsuario 
                                                       SET FechaFin = GETDATE() 
                                                       WHERE IdUsuario = @Id AND FechaFin IS NULL";
                                using (SqlCommand cmdCierre = new SqlCommand(queryCierre, con, trans))
                                {
                                    cmdCierre.Parameters.AddWithValue("@Id", idUsuario);
                                    cmdCierre.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();
                            string accion = nuevoEstado ? "reactivado" : "desactivado";
                            return (true, $"Usuario {accion} exitosamente.");
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, "Error al cambiar estado del usuario: " + ex.Message);
            }
        }

        public int MtContarSuperAdministradoresActivos()
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT COUNT(*) 
                                 FROM Usuario u
                                 INNER JOIN TipoRol r ON u.IdRol = r.Id
                                 WHERE (LOWER(r.Nombre) LIKE '%super administrador%' OR LOWER(r.Nombre) LIKE '%superadministrador%')
                                 AND u.Activo = 1";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<TipoRol> MtListarRoles()
        {
            List<TipoRol> lista = new List<TipoRol>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "SELECT Id, Nombre FROM TipoRol ORDER BY Id ASC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new TipoRol
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public List<UsuarioActividadDTO> MtObtenerActividadUsuarios(
            string filtroUsuario = null,
            int? idRol = null,
            string estadoSesion = null,
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null)
        {
            List<UsuarioActividadDTO> lista = new List<UsuarioActividadDTO>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT su.Id AS IdSesion, su.IdUsuario, u.Nombre AS NombreUsuario, u.Email,
                                        r.Nombre AS RolNombre, su.IpEquipo, su.FechaInicio, su.FechaFin,
                                        DATEDIFF(MINUTE, su.FechaInicio, ISNULL(su.FechaFin, GETDATE())) AS DuracionMinutos
                                 FROM SesionUsuario su
                                 INNER JOIN Usuario u ON su.IdUsuario = u.Id
                                 INNER JOIN TipoRol r ON u.IdRol = r.Id
                                 WHERE 1 = 1";

                if (!string.IsNullOrWhiteSpace(filtroUsuario))
                {
                    query += " AND (u.Nombre LIKE @FiltroUsuario OR u.Email LIKE @FiltroUsuario)";
                }

                if (idRol.HasValue && idRol.Value > 0)
                {
                    query += " AND u.IdRol = @IdRol";
                }

                if (!string.IsNullOrWhiteSpace(estadoSesion))
                {
                    if (estadoSesion.Equals("EN_LINEA", StringComparison.OrdinalIgnoreCase))
                    {
                        query += " AND su.FechaFin IS NULL";
                    }
                    else if (estadoSesion.Equals("FINALIZADA", StringComparison.OrdinalIgnoreCase))
                    {
                        query += " AND su.FechaFin IS NOT NULL";
                    }
                }

                if (fechaInicio.HasValue)
                {
                    query += " AND su.FechaInicio >= @FechaInicio";
                }

                if (fechaFin.HasValue)
                {
                    query += " AND su.FechaInicio <= @FechaFin";
                }

                query += " ORDER BY su.FechaInicio DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(filtroUsuario))
                    {
                        cmd.Parameters.AddWithValue("@FiltroUsuario", "%" + filtroUsuario.Trim() + "%");
                    }

                    if (idRol.HasValue && idRol.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("@IdRol", idRol.Value);
                    }

                    if (fechaInicio.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Value);
                    }

                    if (fechaFin.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@FechaFin", fechaFin.Value);
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UsuarioActividadDTO item = new UsuarioActividadDTO
                            {
                                IdSesion = Convert.ToInt32(reader["IdSesion"]),
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                NombreUsuario = reader["NombreUsuario"].ToString(),
                                Email = reader["Email"].ToString(),
                                RolNombre = reader["RolNombre"].ToString(),
                                IpEquipo = reader["IpEquipo"] != DBNull.Value ? reader["IpEquipo"].ToString() : "N/A",
                                FechaInicio = Convert.ToDateTime(reader["FechaInicio"]),
                                FechaFin = reader["FechaFin"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FechaFin"]) : null,
                                DuracionMinutos = Convert.ToInt32(reader["DuracionMinutos"])
                            };

                            lista.Add(item);
                        }
                    }
                }
            }

            return lista;
        }

        public (int totalRegistrados, int totalActivos, int enLinea, int sesionesHoy) MtObtenerMetricasResumen()
        {
            int total = 0;
            int activos = 0;
            int enLinea = 0;
            int sesionesHoy = 0;

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string queryTotal = "SELECT COUNT(*) FROM Usuario";
                using (SqlCommand cmd = new SqlCommand(queryTotal, con))
                {
                    total = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string queryActivos = "SELECT COUNT(*) FROM Usuario WHERE Activo = 1";
                using (SqlCommand cmd = new SqlCommand(queryActivos, con))
                {
                    activos = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string queryEnLinea = "SELECT COUNT(*) FROM SesionUsuario WHERE FechaFin IS NULL";
                using (SqlCommand cmd = new SqlCommand(queryEnLinea, con))
                {
                    enLinea = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string querySesionesHoy = "SELECT COUNT(*) FROM SesionUsuario WHERE CAST(FechaInicio AS DATE) = CAST(GETDATE() AS DATE)";
                using (SqlCommand cmd = new SqlCommand(querySesionesHoy, con))
                {
                    sesionesHoy = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            return (total, activos, enLinea, sesionesHoy);
        }
    }
}
