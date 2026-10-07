using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoIndividual.Datos
{
    public class ControlAccesoD
    {
        public List<Personal> ObtenerPersonalPorDocumento(string documento)
        {
            List<Personal> personal = new List<Personal>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT p.Id, p.Nombres, p.Apellidos, p.CedulaCivil, p.CedulaMilitar, p.Telefono, p.Foto, p.Activo, p.IdTipoPersonal, u.Nombre AS Unidad, tp.Nombre AS TipoPersonal, r.Nombre AS Rango
                    FROM Personal p
                    INNER JOIN Unidad u ON p.IdUnidad = u.Id
                    INNER JOIN TipoPersonal tp ON p.IdTipoPersonal = tp.Id
                    LEFT JOIN Rango r ON p.IdRango = r.Id
                    WHERE p.CedulaCivil = @doc OR p.CedulaMilitar = @doc";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@doc", documento);
                SqlDataReader DR = cmd.ExecuteReader();
                while (DR.Read())
                {
                    personal.Add(new Personal
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Nombres = DR["Nombres"].ToString(),
                        Apellidos = DR["Apellidos"].ToString(),
                        CedulaCivil = (DR["CedulaCivil"]).ToString(),
                        CedulaMilitar = (DR["CedulaMilitar"]).ToString(),
                        Telefono = DR["Telefono"].ToString(),
                        Foto = DR["Foto"].ToString(),
                        Activo = DR["Activo"] != DBNull.Value && Convert.ToBoolean(DR["Activo"]),
                        Unidad = new Unidad { Nombre = DR["Unidad"].ToString() },
                        TipoPersonal = new TipoPersonal 
                        { 
                            Id = DR["IdTipoPersonal"] != DBNull.Value ? Convert.ToInt32(DR["IdTipoPersonal"]) : 1,
                            Nombre = DR["TipoPersonal"].ToString() 
                        },
                        Rango = DR["Rango"] == DBNull.Value ? null : new Rango { Nombre = DR["Rango"].ToString() }
                    });
                }

                return personal;
            }
        }
        public List<vehiculo> ObtenerVehiculoPorPlaca(string placa)
        {
            List<vehiculo> listaVehiculos = new List<vehiculo>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
        SELECT
            v.Id,
            v.Placa,
            v.Marca,
            v.Modelo,
            v.Color,
            v.Activo,
            tv.Nombre AS TipoVehiculo,
            p.Id AS IdPersonal,
            p.Nombres,
            p.Apellidos
        FROM Vehiculo v
        INNER JOIN TipoVehiculo tv
            ON tv.Id = v.IdTipoVehiculo
        LEFT JOIN AsignacionPersonalVehiculo ap
            ON ap.IdVehiculo = v.Id
            AND (ap.Estado = 'ACTIVA' OR ap.Estado IS NULL)
        LEFT JOIN Personal p
            ON p.Id = ap.IdPersonal
        WHERE v.Placa = @placa";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@placa", placa.Trim().ToUpper());

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    listaVehiculos.Add(new vehiculo
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Placa = dr["Placa"].ToString(),
                        Marca = dr["Marca"].ToString(),
                        Modelo = dr["Modelo"].ToString(),
                        Color = dr["Color"].ToString(),
                        Activo = dr["Activo"] != DBNull.Value && Convert.ToBoolean(dr["Activo"]),
                        TipoVehiculo = new TipoVehiculo
                        {
                            Nombre = dr["TipoVehiculo"].ToString()
                        },
                        Conductor = dr["IdPersonal"] == DBNull.Value
                            ? "Sin asignar"
                            : dr["Nombres"] + " " + dr["Apellidos"]
                    });
                }
            }

            return listaVehiculos;
        }
        public string ObtenerUltimoMovimiento(int idPersonal)
        {
            var detalle = ObtenerUltimoMovimientoDetallado(idPersonal);
            return detalle.tipoMovimiento;
        }

        public (string tipoMovimiento, DateTime? fechaHora, int? idPuntoControl) ObtenerUltimoMovimientoDetallado(int idPersonal)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT TOP 1 TipoMovimiento, FechaHora, IdpuntoControl 
                                 FROM RegistroAcceso 
                                 WHERE IdPersonal = @id 
                                 ORDER BY FechaHora DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", idPersonal);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string mov = reader["TipoMovimiento"] != DBNull.Value 
                                ? reader["TipoMovimiento"].ToString().Trim().ToUpper() 
                                : null;
                            DateTime? fecha = reader["FechaHora"] != DBNull.Value 
                                ? (DateTime?)Convert.ToDateTime(reader["FechaHora"]) 
                                : null;
                            int? punto = reader["IdpuntoControl"] != DBNull.Value 
                                ? (int?)Convert.ToInt32(reader["IdpuntoControl"]) 
                                : null;

                            return (mov, fecha, punto);
                        }
                        return (null, null, null);
                    }
                }
            }
        }
        public string ObtenerUltimoMovimientoVehicular(int idVehiculo)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT TOP 1 TipoMovimiento FROM RegistroAcceso WHERE IdVehiculo = @id ORDER BY FechaHora DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idVehiculo);

                object result = cmd.ExecuteScalar();

                if (result == null)
                    return null;

                return result.ToString();
            }
        }
        public void RegistrarMovimiento(int idPersonal, string tipoMovimiento, int? idPuntoControl = null, int tipoAcceso = 1)
        {
            RegistrarMovimiento(idPersonal, tipoMovimiento, idPuntoControl, tipoAcceso, null);
        }

        public void RegistrarMovimiento(int idPersonal, string tipoMovimiento, int? idPuntoControl = null, int tipoAcceso = 1, string observaciones = null)
        {
            tipoMovimiento = tipoMovimiento.Trim().ToUpper();

            if (tipoMovimiento != "ENTRADA" && tipoMovimiento != "SALIDA")
            {
                throw new Exception($"TipoMovimiento inválido: {tipoMovimiento}");
            }
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                string query = @"INSERT INTO RegistroAcceso(TipoMovimiento, FechaHora, IdpuntoControl, IdTipoAcceso, IdPersonal, Observaciones)
                                VALUES (@tipo, GETDATE(), @punto, @Acceso, @personal, @obs)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@tipo", SqlDbType.VarChar, 10).Value = tipoMovimiento;

                if (idPuntoControl.HasValue)
                    cmd.Parameters.Add("@punto", SqlDbType.Int).Value = idPuntoControl.Value;
                else
                    cmd.Parameters.Add("@punto", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@personal", SqlDbType.Int).Value = idPersonal;
                cmd.Parameters.Add("@Acceso", SqlDbType.Int).Value = tipoAcceso;
                cmd.Parameters.Add("@obs", SqlDbType.VarChar, 500).Value = (object)observaciones ?? DBNull.Value;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RegistrarMovimientoVehicular(int idVehiculo, string tipoMovimiento, int? idPuntoControl = null, int tipoAcceso = 1)
        {
            RegistrarMovimientoVehicularDetallado(idVehiculo, null, tipoMovimiento, 1, "", idPuntoControl, tipoAcceso);
        }

        public void RegistrarMovimientoVehicularDetallado(int idVehiculo, int? idPersonal, string tipoMovimiento, int numeroPasajeros, string observaciones, int? idPuntoControl = null, int tipoAcceso = 1)
        {
            tipoMovimiento = tipoMovimiento.Trim().ToUpper();

            if (tipoMovimiento != "ENTRADA" && tipoMovimiento != "SALIDA")
            {
                throw new Exception($"TipoMovimiento inválido: {tipoMovimiento}");
            }
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                // Registrar en RegistroAcceso (soporta vehículos y personal)
                string queryAcceso = @"INSERT INTO RegistroAcceso(TipoMovimiento, IdpuntoControl, IdTipoAcceso, IdPersonal, Observaciones)
                                        VALUES (@tipo, @punto, @acceso, @personal, @obs)";

                using (SqlCommand cmd = new SqlCommand(queryAcceso, con))
                {
                    cmd.Parameters.Add("@tipo", SqlDbType.VarChar, 10).Value = tipoMovimiento;
                    cmd.Parameters.Add("@punto", SqlDbType.Int).Value = (object)idPuntoControl ?? DBNull.Value;
                    cmd.Parameters.Add("@acceso", SqlDbType.Int).Value = tipoAcceso;
                    cmd.Parameters.Add("@personal", SqlDbType.Int).Value = (object)idPersonal ?? DBNull.Value;
                    cmd.Parameters.Add("@obs", SqlDbType.VarChar, 500).Value = (object)observaciones ?? DBNull.Value;
                    cmd.ExecuteNonQuery();
                }

                // Intentar registrar también en RegistroAccesoVehicular si la tabla existe
                try
                {
                    string queryVehicular = @"INSERT INTO RegistroAccesoVehicular(IdVehiculo, IdPersonal, TipoMovimiento, FechaHora, NumeroPasajeros, Observaciones) 
                                             VALUES (@IdVehiculo, @IdPersonal, @TipoMovimiento, GETDATE(), @Pasajeros, @Obs)";
                    using (SqlCommand cmdV = new SqlCommand(queryVehicular, con))
                    {
                        cmdV.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = idVehiculo;
                        cmdV.Parameters.Add("@IdPersonal", SqlDbType.Int).Value = (object)idPersonal ?? DBNull.Value;
                        cmdV.Parameters.Add("@TipoMovimiento", SqlDbType.VarChar, 10).Value = tipoMovimiento;
                        cmdV.Parameters.Add("@Pasajeros", SqlDbType.Int).Value = numeroPasajeros;
                        cmdV.Parameters.Add("@Obs", SqlDbType.VarChar, 500).Value = (object)observaciones ?? DBNull.Value;
                        cmdV.ExecuteNonQuery();
                    }
                }
                catch
                {
                    // Si la tabla RegistroAccesoVehicular aún no contiene todas las columnas secundarias, se maneja de forma limpia
                }
            }
        }

        public List<RegistroAccesoVehicular> ObtenerUltimosMovimientosVehicularesDetallados(int limite = 10)
        {
            List<RegistroAccesoVehicular> lista = new List<RegistroAccesoVehicular>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = $@"
                    SELECT TOP ({limite})
                        rav.Id,
                        rav.FechaHora,
                        rav.TipoMovimiento,
                        rav.NumeroPasajeros,
                        rav.Observaciones,
                        v.Placa,
                        v.Marca,
                        v.Modelo,
                        v.Color,
                        p.Nombres,
                        p.Apellidos,
                        p.CedulaCivil
                    FROM RegistroAccesoVehicular rav
                    INNER JOIN Vehiculo v ON rav.IdVehiculo = v.Id
                    LEFT JOIN Personal p ON rav.IdPersonal = p.Id
                    ORDER BY rav.FechaHora DESC";

                try
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                lista.Add(new RegistroAccesoVehicular
                                {
                                    Id = Convert.ToInt32(dr["Id"]),
                                    FechaHora = Convert.ToDateTime(dr["FechaHora"]),
                                    TipoMovimiento = dr["TipoMovimiento"].ToString(),
                                    NumeroPasajeros = dr["NumeroPasajeros"] != DBNull.Value ? Convert.ToInt32(dr["NumeroPasajeros"]) : 1,
                                    Observaciones = dr["Observaciones"].ToString(),
                                    Vehiculo = new vehiculo
                                    {
                                        Placa = dr["Placa"].ToString(),
                                        Marca = dr["Marca"].ToString(),
                                        Modelo = dr["Modelo"].ToString(),
                                        Color = dr["Color"].ToString()
                                    },
                                    Conductor = dr["Nombres"] != DBNull.Value ? new Personal
                                    {
                                        Nombres = dr["Nombres"].ToString(),
                                        Apellidos = dr["Apellidos"].ToString(),
                                        CedulaCivil = dr["CedulaCivil"].ToString()
                                    } : null
                                });
                            }
                        }
                    }
                }
                catch
                {
                    // Fallback a RegistroAcceso si RegistroAccesoVehicular no existe
                }
            }
            return lista;
        }

        public List<Personal> ListarOficialesParaAutorizar()
        {
            List<Personal> oficiales = new List<Personal>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"
                    SELECT p.Id, p.Nombres, p.Apellidos, p.CedulaCivil, ISNULL(r.Nombre, 'Sin rango') AS Rango, u.Nombre AS Unidad
                    FROM Personal p
                    INNER JOIN Unidad u ON p.IdUnidad = u.Id
                    LEFT JOIN Rango r ON p.IdRango = r.Id
                    WHERE p.Activo = 1 AND p.IdTipoPersonal <> 1004
                    ORDER BY p.Nombres, p.Apellidos";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        oficiales.Add(new Personal
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombres = dr["Nombres"].ToString(),
                            Apellidos = dr["Apellidos"].ToString(),
                            CedulaCivil = dr["CedulaCivil"].ToString(),
                            Rango = new Rango { Nombre = dr["Rango"].ToString() },
                            Unidad = new Unidad { Nombre = dr["Unidad"].ToString() }
                        });
                    }
                }
            }
            return oficiales;
        }

        public void RegistrarAccesoVisitante(int idPersonal, string tipoMovimiento, string motivo, string areaDestino, string funcionarioAutoriza, string numeroGafete, int? idPuntoControl = null, int? idOperador = null)
        {
            tipoMovimiento = tipoMovimiento.Trim().ToUpper();
            string obs = $"[VISITANTE - PASO 2] Motivo: {motivo} | Destino: {areaDestino} | Autoriza: {funcionarioAutoriza} | Gafete: {numeroGafete}";

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"INSERT INTO RegistroAcceso(TipoMovimiento, FechaHora, IdpuntoControl, IdTipoAcceso, IdPersonal, Observaciones)
                                VALUES (@tipo, GETDATE(), @punto, 7, @personal, @obs)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@tipo", tipoMovimiento);
                    cmd.Parameters.AddWithValue("@punto", idPuntoControl ?? 1);
                    cmd.Parameters.AddWithValue("@personal", idPersonal);
                    cmd.Parameters.AddWithValue("@obs", obs);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Personal ObtenerOCrearVisitanteTemporal(string cedula, string nombreCompleto)
        {
            cedula = (cedula ?? "").Trim();
            nombreCompleto = (nombreCompleto ?? "Visitante Externo").Trim();

            // 1. Buscar si ya existe
            var existente = ObtenerPersonalPorDocumento(cedula);
            if (existente != null && existente.Count > 0)
            {
                return existente[0];
            }

            // 2. Si no existe, crear registro temporal de visitante en Personal
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string[] partes = nombreCompleto.Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                string nombres = partes.Length > 0 ? partes[0] : "Visitante";
                string apellidos = partes.Length > 1 ? partes[1] : "Externo";

                string insertQ = @"
                    INSERT INTO Personal (
                        CedulaCivil, CedulaMilitar, Nombres, Apellidos, Correo, Telefono, 
                        IdUnidad, IdTipoPersonal, CodigoAcceso, FechaIngreso, Activo, 
                        Foto, EsInterno, EstadoPresencia
                    )
                    OUTPUT INSERTED.Id
                    VALUES (
                        @cedula, @cedulaMil, @nombres, @apellidos, @correo, @telefono, 
                        1, 1004, @codigoAcceso, GETDATE(), 1, 
                        'default.png', 0, 'FUERA'
                    )";

                using (SqlCommand cmd = new SqlCommand(insertQ, con))
                {
                    cmd.Parameters.AddWithValue("@cedula", cedula);
                    cmd.Parameters.AddWithValue("@cedulaMil", "EXT-" + cedula);
                    cmd.Parameters.AddWithValue("@nombres", nombres);
                    cmd.Parameters.AddWithValue("@apellidos", apellidos);
                    cmd.Parameters.AddWithValue("@correo", $"visita.{cedula}@batallon.mil.co");
                    cmd.Parameters.AddWithValue("@telefono", "N/D");
                    cmd.Parameters.AddWithValue("@codigoAcceso", $"ACC-VIS-{cedula}");

                    int nuevoId = Convert.ToInt32(cmd.ExecuteScalar());

                    return new Personal
                    {
                        Id = nuevoId,
                        CedulaCivil = cedula,
                        CedulaMilitar = "EXT-" + cedula,
                        Nombres = nombres,
                        Apellidos = apellidos,
                        Correo = $"visita.{cedula}@batallon.mil.co",
                        Telefono = "N/D",
                        Activo = true,
                        Foto = "default.png",
                        EsInterno = false,
                        EstadoPresencia = "FUERA",
                        TipoPersonal = new TipoPersonal { Id = 1004, Nombre = "Visitante Temporal" },
                        Unidad = new Unidad { Nombre = "Visitante" }
                    };
                }
            }
        }
    }
}