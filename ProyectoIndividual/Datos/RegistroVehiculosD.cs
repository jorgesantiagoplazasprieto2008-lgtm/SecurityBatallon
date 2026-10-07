using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Datos
{
    public class RegistroVehiculosD
    {
        public vehiculo MtObtenerPorId(int id)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT v.Id, v.Placa, v.Modelo, v.Marca, v.Color, v.NumeroPasajeros, v.IdTipoVehiculo,  apv.IdPersonal, apv.Rol AS RolConductor
                FROM Vehiculo v
                LEFT JOIN AsignacionPersonalVehiculo apv ON apv.IdVehiculo = v.Id 
                WHERE v.Id = @id
                AND v.Activo = 1";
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
                            NumeroPasajeros = Convert.ToInt32(reader["NumeroPasajeros"]),
                            TipoVehiculo = new TipoVehiculo { Id = Convert.ToInt32(reader["IdTipoVehiculo"]) },
                            TipoPropiedad = new TipoPropiedadVehiculo { Id = 1 }
                        };
                    }
                }
            }
            return null;
        }        
        public List<TipoVehiculo> MtListarTiposVehiculo()
        {
            List<TipoVehiculo> tipos = new List<TipoVehiculo>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "SELECT Id, Nombre FROM TipoVehiculo WHERE Activo = 1 ORDER BY Nombre";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader DR = cmd.ExecuteReader();

                while (DR.Read())
                {
                    tipos.Add(new TipoVehiculo
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Nombre = DR["Nombre"].ToString()
                    });
                }
            }
            return tipos;
        }
        public List<Personal> MtListarPersonalDisponible()
        {
            List<Personal> personalDispo = new List<Personal>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                // CORRECCIÓN: Seleccionar Nombres y Apellidos por separado
                string query = @"SELECT p.Id, p.Nombres, p.Apellidos, p.CedulaCivil 
                         FROM Personal p
                         WHERE p.Activo = 1
                         ORDER BY p.Nombres";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader DR = cmd.ExecuteReader();

                while (DR.Read())
                {
                    personalDispo.Add(new Personal
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Nombres = DR["Nombres"].ToString(),
                        Apellidos = DR["Apellidos"].ToString(),
                        CedulaCivil = DR["CedulaCivil"].ToString()
                    });
                }
            }
            return personalDispo;
        }
        public string MtInsertarDatosVehiculo(vehiculo vehiculo)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                // Validar que la placa no exista
                string validar = @"SELECT COUNT(*) FROM Vehiculo WHERE Placa = @Placa AND Activo = 1";
                using (SqlCommand cmdVal = new SqlCommand(validar, con))
                {
                    cmdVal.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                    int existe = (int)cmdVal.ExecuteScalar();
                    if (existe > 0)
                        return "La placa ya existe.";
                }

                // CORRECCIÓN: Eliminar la coma después de Color
                string query = @"INSERT INTO Vehiculo(IdTipoVehiculo, IdTipoPropiedad, Placa, numeroPasajeros, Modelo, Marca, Color, Activo)
                         VALUES(@IdTipoVehiculo, @IdTipoPropiedad, @Placa, @NumeroPasajeros, @Modelo, @Marca, @Color, 1);
                         SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IdTipoVehiculo", vehiculo.TipoVehiculo.Id);
                    cmd.Parameters.AddWithValue("@IdTipoPropiedad", vehiculo.TipoPropiedad != null ? vehiculo.TipoPropiedad.Id : 1);
                    cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa.ToUpper());
                    cmd.Parameters.AddWithValue("@NumeroPasajeros", vehiculo.NumeroPasajeros);
                    cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                    cmd.Parameters.AddWithValue("@Color", vehiculo.Color);

                    // Ejecutar y obtener el ID insertado
                    int nuevoId = Convert.ToInt32(cmd.ExecuteScalar());
                    vehiculo.Id = nuevoId;
                }
                return "OK";
            }
        }

        public string MtInsertarVehiculoConAsignacion(vehiculo vehiculo, AsignacionPersonalVehiculo asignacionPersonalVehiculo)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Validar si placa ya existe
                        string validar = @"SELECT COUNT(*) FROM Vehiculo WHERE Placa = @Placa AND Activo = 1";
                        using (SqlCommand cmdVal = new SqlCommand(validar, con, transaction))
                        {
                            cmdVal.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                            int existe = (int)cmdVal.ExecuteScalar();
                            if (existe > 0)
                            {
                                transaction.Rollback();
                                return "La placa ya existe.";
                            }
                        }

                        // Insertar Vehículo
                        string query = @"INSERT INTO Vehiculo(IdTipoVehiculo, IdTipoPropiedad, Placa, numeroPasajeros, Modelo, Marca, Color, Activo)
                                         VALUES(@IdTipoVehiculo, @IdTipoPropiedad, @Placa, @NumeroPasajeros, @Modelo, @Marca, @Color, 1);
                                         SELECT SCOPE_IDENTITY();";

                        int nuevoId;
                        using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@IdTipoVehiculo", vehiculo.TipoVehiculo.Id);
                            cmd.Parameters.AddWithValue("@IdTipoPropiedad", vehiculo.TipoPropiedad != null ? vehiculo.TipoPropiedad.Id : 1);
                            cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa.ToUpper());
                            cmd.Parameters.AddWithValue("@NumeroPasajeros", vehiculo.NumeroPasajeros);
                            cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                            cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                            cmd.Parameters.AddWithValue("@Color", vehiculo.Color);

                            nuevoId = Convert.ToInt32(cmd.ExecuteScalar());
                            vehiculo.Id = nuevoId;
                        }

                        // Asignar conductor si fue especificado
                        if (asignacionPersonalVehiculo != null && asignacionPersonalVehiculo.personal != null && asignacionPersonalVehiculo.personal.Id > 0)
                        {
                            string queryASCDT = @"INSERT INTO AsignacionPersonalVehiculo(IdPersonal, IdVehiculo, Rol, FechaInicio, Estado)
                                                  VALUES(@IdPersonal, @IdVehiculo, @Rol, GETDATE(), 'ACTIVA')";

                            using (SqlCommand cmdPV = new SqlCommand(queryASCDT, con, transaction))
                            {
                                cmdPV.Parameters.AddWithValue("@IdPersonal", asignacionPersonalVehiculo.personal.Id);
                                cmdPV.Parameters.AddWithValue("@IdVehiculo", nuevoId);
                                cmdPV.Parameters.AddWithValue("@Rol", string.IsNullOrEmpty(asignacionPersonalVehiculo.Rol) ? "Conductor" : asignacionPersonalVehiculo.Rol);
                                cmdPV.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return "OK";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return "Error al registrar vehículo: " + ex.Message;
                    }
                }
            }
        }

        public string MtAsignarConductor(AsignacionPersonalVehiculo asignacionPersonalVehiculo)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                // CORRECCIÓN: Eliminar la coma después de Asignacion
                string queryASCDT = @"INSERT INTO AsignacionPersonalVehiculo(IdPersonal, IdVehiculo, Rol, FechaInicio, Estado)
                              VALUES(@IdPersonal, @IdVehiculo, @Rol, GETDATE(), 'ACTIVA')";

                SqlCommand cmdPV = new SqlCommand(queryASCDT, con);

                cmdPV.Parameters.AddWithValue("@IdPersonal", asignacionPersonalVehiculo.personal.Id);
                cmdPV.Parameters.AddWithValue("@IdVehiculo", asignacionPersonalVehiculo.vehiculo.Id);
                cmdPV.Parameters.AddWithValue("@Rol", string.IsNullOrEmpty(asignacionPersonalVehiculo.Rol) ? "Conductor" : asignacionPersonalVehiculo.Rol);

                cmdPV.ExecuteNonQuery();
            }
            return "OK";
        }
        public void MtActualizarDatosVehiculo(vehiculo vehiculo, AsignacionPersonalVehiculo asignacionPersonalVehiculo)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string query = @"UPDATE Vehiculo SET Placa = @Placa, Modelo = @Modelo, Marca = @Marca, NumeroPasajeros = @NumeroPasajeros, IdTipoVehiculo = @IdTipoVehiculo, Color = @Color
                    WHERE Id = @Id";

                    SqlCommand cmd = new SqlCommand(query, con, transaction);

                    cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                    cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                    cmd.Parameters.AddWithValue("@NumeroPasajeros", vehiculo.NumeroPasajeros);
                    cmd.Parameters.AddWithValue("@IdTipoVehiculo", vehiculo.TipoVehiculo.Id);
                    cmd.Parameters.AddWithValue("@Color", vehiculo.Color);
                    cmd.Parameters.AddWithValue("@Id", vehiculo.Id);

                    cmd.ExecuteNonQuery();

                    string desactivar = @"UPDATE AsignacionPersonalVehiculo SET Estado = 'INACTIVA', FechaFin = GETDATE() WHERE IdVehiculo = @IdVehiculo AND Estado = 'ACTIVA'";

                    SqlCommand cmdDes = new SqlCommand(desactivar, con, transaction);
                    cmdDes.Parameters.AddWithValue("@IdVehiculo", vehiculo.Id);
                    cmdDes.ExecuteNonQuery();

                    if (asignacionPersonalVehiculo != null)
                    {
                        string insertar = @"
                        INSERT INTO AsignacionPersonalVehiculo (IdPersonal, IdVehiculo, Rol, FechaInicio, Estado)
                        VALUES (@IdPersonal, @IdVehiculo, @Rol, GETDATE(), 'ACTIVA')";

                        SqlCommand cmdIns = new SqlCommand(insertar, con, transaction);

                        cmdIns.Parameters.AddWithValue("@IdPersonal", asignacionPersonalVehiculo.personal.Id);
                        cmdIns.Parameters.AddWithValue("@IdVehiculo", vehiculo.Id);
                        cmdIns.Parameters.AddWithValue("@Rol", string.IsNullOrEmpty(asignacionPersonalVehiculo.Rol) ? "Conductor" : asignacionPersonalVehiculo.Rol);

                        cmdIns.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        public string MtActualizarVehiculoValidado(vehiculo v)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string validar = @"SELECT COUNT(*) FROM Vehiculo WHERE Id <> @Id AND (Placa = @Placa) AND Activo = 1";

                SqlCommand cmdVal = new SqlCommand(validar, con);

                cmdVal.Parameters.AddWithValue("@Id", v.Id);
                cmdVal.Parameters.AddWithValue("@Placa", v.Placa);

                int existe = (int)cmdVal.ExecuteScalar();

                if (existe > 0)
                    return "La placa ya existe.";

                MtActualizarDatosVehiculo(v, null);

                return "OK";
            }
        }
        public vehiculo MtObtenerPorPlaca(string placa)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT Id, Placa FROM Vehiculo 
                         WHERE Placa = @placa";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@placa", placa);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new vehiculo
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Placa = reader["Placa"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public int MtObtenerIdPorPlaca(string placa)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT Id FROM Vehiculo 
                         WHERE Placa = @placa";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@placa", placa);

                object result = cmd.ExecuteScalar();

                if (result != null)
                    return Convert.ToInt32(result);

                return 0;
            }
        }
    }
}

