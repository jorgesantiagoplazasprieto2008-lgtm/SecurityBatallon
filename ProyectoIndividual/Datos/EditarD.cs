using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ProyectoIndividual.Datos
{
    public class EditarD
    {
        public Personal MtObtenerPorId(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT Id, CedulaCivil, CedulaMilitar, Nombres, Apellidos, Correo, Telefono, Foto,
                                        IdUnidad, IdTipoPersonal, IdRango, CodigoAcceso, FechaIngreso, Activo
                                 FROM Personal 
                                 WHERE Id = @id AND Activo = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new Personal
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        CedulaCivil = dr["CedulaCivil"].ToString(),
                        CedulaMilitar = dr["CedulaMilitar"].ToString(),
                        Nombres = dr["Nombres"].ToString(),
                        Apellidos = dr["Apellidos"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        Telefono = dr["Telefono"].ToString(),
                        Foto = dr["Foto"]?.ToString() ?? "default.png",
                        CodigoAcceso = dr["CodigoAcceso"]?.ToString(),
                        FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                        Activo = Convert.ToBoolean(dr["Activo"]),
                        Unidad = new Unidad { Id = Convert.ToInt32(dr["IdUnidad"]) },
                        TipoPersonal = new TipoPersonal { Id = Convert.ToInt32(dr["IdTipoPersonal"]) },
                        Rango = dr["IdRango"] != DBNull.Value ? new Rango { Id = Convert.ToInt32(dr["IdRango"]) } : null
                    };
                }
            }
            return null;
        }

        public List<Personal> MtObtenerPersonalDisponible()
        {
            List<Personal> personalList = new List<Personal>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT p.Id, p.Nombres, p.Apellidos, p.CedulaMilitar 
                                 FROM Personal p
                                 LEFT JOIN AsignacionPersonalVehiculo apv ON apv.IdPersonal = p.Id AND apv.Estado = 'ACTIVA'
                                 WHERE apv.IdPersonal IS NULL AND p.Activo = 1
                                 ORDER BY p.Nombres, p.Apellidos";

                SqlCommand cmd = new SqlCommand(query, con);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        personalList.Add(new Personal
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombres = dr["Nombres"].ToString(),
                            Apellidos = dr["Apellidos"].ToString(),
                            CedulaMilitar = dr["CedulaMilitar"].ToString()
                        });
                    }
                }
            }
            return personalList;
        }

        public vehiculo MtObtenerVPorId(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT v.Id, v.Placa, v.Modelo, v.Marca, v.Color, v.NumeroPasajeros, 
                                        v.IdTipoVehiculo, v.IdTipoPropiedad, apv.IdPersonal, apv.Rol AS RolConductor
                                 FROM Vehiculo v
                                 LEFT JOIN AsignacionPersonalVehiculo apv ON apv.IdVehiculo = v.Id AND apv.Estado = 'ACTIVA'
                                 WHERE v.Id = @id AND v.Activo = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new vehiculo
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Placa = reader["Placa"].ToString(),
                            Modelo = reader["Modelo"].ToString(),
                            Marca = reader["Marca"].ToString(),
                            Color = reader["Color"].ToString(),
                            NumeroPasajeros = Convert.ToInt32(reader["NumeroPasajeros"]),
                            TipoVehiculo = new TipoVehiculo { Id = Convert.ToInt32(reader["IdTipoVehiculo"]) },
                            TipoPropiedad = new TipoPropiedadVehiculo { Id = Convert.ToInt32(reader["IdTipoPropiedad"]) }
                        };
                    }
                }
            }
            return null;
        }

        public void MtActualizarVehiculo(vehiculo v, AsignacionPersonalVehiculo asignacionPersonalVehiculo)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        string queryV = @"UPDATE Vehiculo 
                                          SET Marca = @marca, 
                                              Modelo = @modelo, 
                                              NumeroPasajeros = @pasajeros, 
                                              IdTipoVehiculo = @idTipo, 
                                              IdTipoPropiedad = @idPropiedad,
                                              Color = @color,
                                              Placa = @placa
                                          WHERE Id = @id";

                        SqlCommand cmdV = new SqlCommand(queryV, con, tx);
                        cmdV.Parameters.AddWithValue("@marca", v.Marca);
                        cmdV.Parameters.AddWithValue("@modelo", v.Modelo);
                        cmdV.Parameters.AddWithValue("@pasajeros", v.NumeroPasajeros);
                        cmdV.Parameters.AddWithValue("@idTipo", v.TipoVehiculo.Id);
                        cmdV.Parameters.AddWithValue("@idPropiedad", v.TipoPropiedad.Id);
                        cmdV.Parameters.AddWithValue("@color", v.Color);
                        cmdV.Parameters.AddWithValue("@placa", v.Placa);
                        cmdV.Parameters.AddWithValue("@id", v.Id);
                        cmdV.ExecuteNonQuery();

                        // Desactivar conductor anterior
                        string queryDes = @"UPDATE AsignacionPersonalVehiculo 
                                            SET Estado = 'INACTIVA', FechaFin = GETDATE() 
                                            WHERE IdVehiculo = @idVehiculo AND Estado = 'ACTIVA'";

                        SqlCommand cmdDes = new SqlCommand(queryDes, con, tx);
                        cmdDes.Parameters.AddWithValue("@idVehiculo", v.Id);
                        cmdDes.ExecuteNonQuery();

                        // Insertar nuevo conductor si se seleccionó uno
                        if (asignacionPersonalVehiculo != null &&
                            asignacionPersonalVehiculo.personal != null &&
                            asignacionPersonalVehiculo.personal.Id > 0)
                        {
                            string queryPV = @"INSERT INTO AsignacionPersonalVehiculo (IdPersonal, IdVehiculo, Rol, FechaInicio, Estado)
                                               VALUES (@idPersonal, @idVehiculo, 'Conductor', GETDATE(), 'ACTIVA')";

                            SqlCommand cmdPV = new SqlCommand(queryPV, con, tx);
                            cmdPV.Parameters.AddWithValue("@idPersonal", asignacionPersonalVehiculo.personal.Id);
                            cmdPV.Parameters.AddWithValue("@idVehiculo", asignacionPersonalVehiculo.vehiculo.Id);
                            cmdPV.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public string MtActualizarPersonal(Personal personal)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                // Validar duplicados
                string validarQuery = @"SELECT 
                                            SUM(CASE WHEN CedulaCivil = @doc AND Id != @id THEN 1 ELSE 0 END) AS DocExiste,
                                            SUM(CASE WHEN Correo = @correo AND Id != @id THEN 1 ELSE 0 END) AS CorreoExiste
                                        FROM Personal";

                SqlCommand cmdVal = new SqlCommand(validarQuery, con);
                cmdVal.Parameters.AddWithValue("@id", personal.Id);
                cmdVal.Parameters.AddWithValue("@doc", personal.CedulaCivil);
                cmdVal.Parameters.AddWithValue("@correo", personal.Correo);

                using (SqlDataReader rd = cmdVal.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        int docExiste = rd["DocExiste"] != DBNull.Value ? Convert.ToInt32(rd["DocExiste"]) : 0;
                        int correoExiste = rd["CorreoExiste"] != DBNull.Value ? Convert.ToInt32(rd["CorreoExiste"]) : 0;

                        if (docExiste > 0 && correoExiste > 0)
                            return "Documento y correo ya registrados.";

                        if (docExiste > 0)
                            return "El documento ya está registrado.";

                        if (correoExiste > 0)
                            return "El correo ya está registrado.";
                    }
                }

                // Construir la consulta de actualización
                string q = @"UPDATE Personal 
                             SET CedulaCivil = @doc, 
                                 CedulaMilitar = @cedulamil, 
                                 Nombres = @nom, 
                                 Apellidos = @ape, 
                                 Correo = @correo, 
                                 Telefono = @tel, 
                                 IdUnidad = @unidad, 
                                 IdTipoPersonal = @tipo, 
                                 IdRango = @rango";

                // Agregar campo Foto solo si se proporciona
                if (!string.IsNullOrEmpty(personal.Foto))
                {
                    q += ", Foto = @foto";
                }

                q += " WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@doc", personal.CedulaCivil);
                    cmd.Parameters.AddWithValue("@cedulamil", string.IsNullOrEmpty(personal.CedulaMilitar) ? personal.CedulaCivil : personal.CedulaMilitar);
                    cmd.Parameters.AddWithValue("@nom", personal.Nombres);
                    cmd.Parameters.AddWithValue("@ape", personal.Apellidos);
                    cmd.Parameters.AddWithValue("@correo", personal.Correo);
                    cmd.Parameters.AddWithValue("@tel", personal.Telefono ?? "");
                    cmd.Parameters.AddWithValue("@unidad", personal.Unidad.Id);
                    cmd.Parameters.AddWithValue("@tipo", personal.TipoPersonal.Id);
                    cmd.Parameters.AddWithValue("@rango", personal.Rango != null ? (object)personal.Rango.Id : DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", personal.Id);

                    if (!string.IsNullOrEmpty(personal.Foto))
                    {
                        cmd.Parameters.AddWithValue("@foto", personal.Foto);
                    }

                    int filas = cmd.ExecuteNonQuery();

                    if (filas == 0)
                        return "No se encontró el registro para actualizar.";

                    return "OK";
                }
            }
        }

        public string MtDesactivarPersonal(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "UPDATE Personal SET Activo = 0 WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                int filas = cmd.ExecuteNonQuery();
                if (filas == 0) return "No se encontró el registro para desactivar.";
                return "OK";
            }
        }

        public string MtReactivarPersonal(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "UPDATE Personal SET Activo = 1 WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                int filas = cmd.ExecuteNonQuery();
                if (filas == 0) return "No se encontró el registro para reactivar.";
                return "OK";
            }
        }

        public (bool ok, string mensaje) MtRemoverFotoPersonal(int id)
        {
            try
            {
                Personal p = MtObtenerPorId(id);
                if (p == null)
                    return (false, "No se encontró el registro del personal.");

                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();
                    string query = "UPDATE Personal SET Foto = 'default.png' WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Borrar archivo físico de foto si no es default/sistema
                try
                {
                    if (!string.IsNullOrEmpty(p.Foto) &&
                        !p.Foto.Equals("default.png", StringComparison.OrdinalIgnoreCase) &&
                        !p.Foto.Equals("sinfoto.png", StringComparison.OrdinalIgnoreCase) &&
                        !p.Foto.Equals("images.png", StringComparison.OrdinalIgnoreCase) &&
                        !p.Foto.Equals("escudo-ejercito.png", StringComparison.OrdinalIgnoreCase))
                    {
                        string rutaBase = System.Web.HttpContext.Current?.Server.MapPath("~/imagenes/")
                            ?? System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "imagenes");
                        string archivoFoto = System.IO.Path.Combine(rutaBase, p.Foto);
                        if (System.IO.File.Exists(archivoFoto))
                        {
                            System.IO.File.Delete(archivoFoto);
                        }
                    }
                }
                catch (Exception exFoto)
                {
                    System.Diagnostics.Debug.WriteLine("Advertencia al borrar foto de disco: " + exFoto.Message);
                }

                // Borrar carpeta de capturas faciales asociadas al documento
                try
                {
                    string doc = !string.IsNullOrEmpty(p.CedulaCivil) ? p.CedulaCivil : p.CedulaMilitar;
                    if (!string.IsNullOrEmpty(doc))
                    {
                        string rutaCapturas = System.Web.HttpContext.Current?.Server.MapPath("~/CapturasFaciales/")
                            ?? System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CapturasFaciales");
                        string carpetaDoc = System.IO.Path.Combine(rutaCapturas, doc);
                        if (System.IO.Directory.Exists(carpetaDoc))
                        {
                            System.IO.Directory.Delete(carpetaDoc, true);
                        }
                    }
                }
                catch (Exception exCap)
                {
                    System.Diagnostics.Debug.WriteLine("Advertencia al borrar capturas faciales: " + exCap.Message);
                }

                return (true, "Fotografía removida exitosamente. Se ha restablecido a la imagen predeterminada.");
            }
            catch (Exception ex)
            {
                return (false, "Error al remover fotografía: " + ex.Message);
            }
        }

        public string MtDesactivarPersonalPorVehiculo(int idVehiculo)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "UPDATE AsignacionPersonalVehiculo SET Estado = 'INACTIVA', FechaFin = GETDATE() WHERE IdVehiculo = @idVehiculo AND Estado = 'ACTIVA'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idVehiculo", idVehiculo);
                int filas = cmd.ExecuteNonQuery();
                if (filas == 0) return "No se encontró el registro para desactivar.";
                return "OK";
            }
        }

        public string MtDesactivarVehiculo(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "UPDATE Vehiculo SET Activo = 0 WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                int filas = cmd.ExecuteNonQuery();
                if (filas == 0) return "No se encontró el registro para desactivar.";
                return "OK";
            }
        }

        public string MtReactivarVehiculo(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "UPDATE Vehiculo SET Activo = 1 WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                int filas = cmd.ExecuteNonQuery();
                if (filas == 0) return "No se encontró el registro para reactivar.";
                return "OK";
            }
        }
        public vehiculo MtObtenerPorIdConAsignacion(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT v.Id, v.Placa, v.Modelo, v.Marca, v.Color, v.NumeroPasajeros, 
                                v.IdTipoVehiculo, 
                                apv.Id AS IdAsignacion, apv.IdPersonal, apv.Rol AS RolConductor,
                                p.Nombres, p.Apellidos, p.CedulaCivil
                         FROM Vehiculo v
                         LEFT JOIN AsignacionPersonalVehiculo apv ON apv.IdVehiculo = v.Id AND apv.Estado = 'ACTIVA'
                         LEFT JOIN Personal p ON p.Id = apv.IdPersonal
                         WHERE v.Id = @id AND v.Activo = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var vehiculo = new vehiculo
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Placa = reader["Placa"].ToString(),
                            Modelo = reader["Modelo"].ToString(),
                            Marca = reader["Marca"].ToString(),
                            NumeroPasajeros = Convert.ToInt32(reader["NumeroPasajeros"]),
                            Color = reader["Color"]?.ToString(),
                            TipoVehiculo = new TipoVehiculo { Id = Convert.ToInt32(reader["IdTipoVehiculo"]) },
                            TipoPropiedad = new TipoPropiedadVehiculo { Id = 1 }
                        };

                        // ==== CORRECCIÓN: Cargar la asignación actual si existe ====
                        if (reader["IdPersonal"] != DBNull.Value)
                        {
                            vehiculo.AsignacionActual = new AsignacionPersonalVehiculo
                            {
                                Id = Convert.ToInt32(reader["IdAsignacion"]),
                                personal = new Personal
                                {
                                    Id = Convert.ToInt32(reader["IdPersonal"]),
                                    Nombres = reader["Nombres"]?.ToString(),
                                    Apellidos = reader["Apellidos"]?.ToString(),
                                    CedulaCivil = reader["CedulaCivil"]?.ToString()
                                },
                                vehiculo = vehiculo,
                                Rol = reader["RolConductor"]?.ToString() ?? "Conductor",
                                Estado = "ACTIVA"
                            };
                        }

                        return vehiculo;
                    }
                }
            }
            return null;
        }
    }
}