using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Data.SqlClient;

namespace ProyectoIndividual.Datos
{
    public class LoginD
    {
        public Usuario ValidarLogin(Usuario usuario)
        {
            Usuario user = null;
            bool requiereActualizarHash = false;

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"
                    SELECT u.Id, u.Nombre, u.Email, u.Contraseña, u.UltimoAcceso, u.Activo, 
                           r.Id AS IdRol, r.Nombre AS RolNombre
                    FROM Usuario u
                    INNER JOIN TipoRol r ON u.IdRol = r.Id
                    WHERE u.Email = @Email AND u.Activo = 1";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string claveAlmacenada = reader["Contraseña"].ToString();

                            // Validación criptográfica con soporte de migración transparente
                            if (SeguridadClave.VerificarClave(usuario.Contraseña, claveAlmacenada))
                            {
                                user = new Usuario
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    UltimoAcceso = reader["UltimoAcceso"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["UltimoAcceso"])
                                        : (DateTime?)null,
                                    Activo = Convert.ToBoolean(reader["Activo"]),
                                    IdRol = Convert.ToInt32(reader["IdRol"]),
                                    Rol = new TipoRol
                                    {
                                        Id = Convert.ToInt32(reader["IdRol"]),
                                        Nombre = reader["RolNombre"].ToString()
                                    }
                                };

                                if (SeguridadClave.RequiereActualizacion(claveAlmacenada))
                                {
                                    requiereActualizarHash = true;
                                }
                            }
                        }
                    }
                }

                // Migración automática de contraseña en texto plano a hash seguro PBKDF2
                if (user != null && requiereActualizarHash)
                {
                    ActualizarContraseñaHash(user.Id, SeguridadClave.HashearClave(usuario.Contraseña), con);
                }

                return user;
            }
        }

        private void ActualizarContraseñaHash(int idUsuario, string nuevaClaveHash, SqlConnection con)
        {
            try
            {
                string updateQuery = "UPDATE Usuario SET Contraseña = @Clave WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@Clave", nuevaClaveHash);
                    cmd.Parameters.AddWithValue("@Id", idUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al migrar hash de contraseña: " + ex.Message);
            }
        }

        public void ActualizarUltimoAcceso(string email)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "UPDATE Usuario SET UltimoAcceso = GETDATE() WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}