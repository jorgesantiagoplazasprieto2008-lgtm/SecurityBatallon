using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoIndividual.Datos
{
    public class ListarD
    {
        public List<Personal> MtListarPersonal()
        {
            List<Personal> personalList = new List<Personal>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT p.Id, p.CedulaCivil, p.CedulaMilitar, p.Nombres, p.Apellidos, ISNULL(p.Foto, 'sinfoto.png') AS Foto, p.Telefono, u.Nombre AS Unidad, tp.Nombre AS TipoPersonal, ISNULL(r.Nombre, 'Sin rango') AS Rango, p.FechaIngreso, p.Activo
                    FROM Personal p
                    INNER JOIN Unidad u ON p.IdUnidad = u.Id
                    INNER JOIN TipoPersonal tp ON p.IdTipoPersonal = tp.Id
                    LEFT  JOIN Rango r ON p.IdRango = r.Id
                    ORDER BY p.Nombres";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader DR = cmd.ExecuteReader();

                while (DR.Read())
                {
                    Personal personal = new Personal
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        CedulaCivil = (DR["CedulaCivil"]).ToString(),
                        CedulaMilitar = (DR["CedulaMilitar"] != DBNull.Value) ? (DR["CedulaMilitar"]).ToString() : null,
                        Nombres = DR["Nombres"].ToString(),
                        Apellidos = DR["Apellidos"].ToString(),
                        Foto = DR["Foto"].ToString(),
                        Telefono = DR["Telefono"].ToString(),
                        Activo = Convert.ToBoolean(DR["Activo"]),
                        Unidad = new Unidad { Nombre = DR["Unidad"].ToString() },
                        TipoPersonal = new TipoPersonal { Nombre = DR["TipoPersonal"].ToString() },
                        Rango = DR["Rango"] == DBNull.Value ? null : new Rango { Nombre = DR["Rango"].ToString() }
                    };
                    personalList.Add(personal);
                }
            }
            return personalList;
        }
        public List<Personal> MtBuscarPersonal(string filtro)
        {
            List<Personal> personalList = new List<Personal>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT p.Id, p.CedulaCivil, p.CedulaMilitar, p.Nombres, p.Apellidos, ISNULL(p.Foto, 'sinfoto.png') AS Foto, u.Nombre AS UnidadNombre, tp.Nombre AS TipoPersonalNombre, ISNULL(r.Nombre, 'Sin rango') AS RangoNombre, p.FechaIngreso
                    FROM Personal p
                    INNER JOIN Unidad u ON p.IdUnidad = u.Id
                    INNER JOIN TipoPersonal tp ON p.IdTipoPersonal = tp.Id
                    LEFT  JOIN Rango r ON p.IdRango = r.Id
                    WHERE p.Nombres  LIKE '%' + @filtro + '%' OR p.CedulaCivil LIKE '%' + @filtro + '%' OR p.Apellidos LIKE '%' + @filtro + '%' OR u.Nombre LIKE '%' + @filtro + '%' OR tp.Nombre LIKE '%' + @filtro + '%' OR r.Nombre LIKE '%' + @filtro + '%'
                    ORDER BY p.Nombres";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@filtro", filtro);
                SqlDataReader DR = cmd.ExecuteReader();
                while (DR.Read())
                {
                    Personal personal = new Personal
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        CedulaCivil = (DR["CedulaCivil"]).ToString(),
                        CedulaMilitar = (DR["CedulaMilitar"] != DBNull.Value) ? (DR["CedulaMilitar"]).ToString() : null,
                        Nombres = DR["Nombres"].ToString(),
                        Apellidos = DR["Apellidos"].ToString(),
                        Foto = DR["Foto"].ToString(),
                        Unidad = new Unidad { Nombre = DR["UnidadNombre"].ToString() },
                        TipoPersonal = new TipoPersonal { Nombre = DR["TipoPersonalNombre"].ToString() },
                        Rango = DR["RangoNombre"] == DBNull.Value ? null : new Rango { Nombre = DR["RangoNombre"].ToString() }
                    };
                    personalList.Add(personal);
                }
            }
            return personalList;
        }
        public List<vehiculo> MtListarVehiculos()
        {
            List<vehiculo> vehiculoList = new List<vehiculo>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT
    v.Id,
    v.Placa,
    v.Marca,
    v.Modelo,
    tv.Nombre AS TipoVehiculoNombre,
    v.numeroPasajeros AS NumeroPasajeros,
    ISNULL(p.Nombres + ' ' + p.Apellidos, 'Sin asignar') AS Conductor,
    v.Color,
    v.Activo
FROM Vehiculo v
INNER JOIN TipoVehiculo tv ON v.IdTipoVehiculo = tv.Id
LEFT JOIN AsignacionPersonalVehiculo APV
    ON APV.IdVehiculo = v.Id AND APV.Estado = 'ACTIVA'
LEFT JOIN Personal p ON p.Id = APV.IdPersonal
ORDER BY v.Marca, v.Modelo";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader DR = cmd.ExecuteReader();
                while (DR.Read())
                {
                    vehiculo vehiculo = new vehiculo
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Placa = DR["Placa"].ToString(),
                        Marca = DR["Marca"].ToString(),
                        Modelo = DR["Modelo"].ToString(),
                        Color = DR["Color"].ToString(),
                        Conductor = DR["Conductor"].ToString(),
                        TipoVehiculo = new TipoVehiculo { Nombre = DR["TipoVehiculoNombre"].ToString() },
                        NumeroPasajeros = Convert.ToInt32(DR["NumeroPasajeros"]),
                        TipoPropiedad = new TipoPropiedadVehiculo { Nombre = "Vehículo" },
                        Activo = Convert.ToBoolean(DR["Activo"]),
                    };
                    vehiculoList.Add(vehiculo);
                }
                return vehiculoList;
            }
        }
        public List<vehiculo> MtBuscarVehiculos(string filtro)
        {
            List<vehiculo> vehiculoList = new List<vehiculo>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT v.Id, v.Placa, v.Marca, v.Modelo, tv.Nombre AS TipoVehiculoNombre, v.numeroPasajeros AS NumeroPasajeros,
                                ISNULL(p.Nombres + ' ' + p.Apellidos, 'Sin asignar') AS Conductor, v.Color
                                FROM Vehiculo v
                                INNER JOIN TipoVehiculo tv
                                ON v.IdTipoVehiculo = tv.Id
                                LEFT JOIN AsignacionPersonalVehiculo apv
                                ON apv.IdVehiculo = v.Id
                                AND apv.Estado = 'ACTIVA'
                                LEFT JOIN Personal p
                                ON p.Id = apv.IdPersonal
                                WHERE v.Activo = 1
                                AND(
                        v.Placa LIKE '%' + @filtro + '%'
                        OR v.Marca LIKE '%' + @filtro + '%'
                        OR v.Modelo LIKE '%' + @filtro + '%'
                        OR v.Color LIKE '%' + @filtro + '%'
                        OR p.Nombres LIKE '%' + @filtro + '%'
                        OR p.Apellidos LIKE '%' + @filtro + '%'
                                )
                                ORDER BY v.Marca, v.Modelo";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@filtro", filtro);

                SqlDataReader DR = cmd.ExecuteReader();
                while (DR.Read())
                {
                    vehiculoList.Add(new vehiculo
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Placa = DR["Placa"].ToString(),
                        Marca = DR["Marca"].ToString(),
                        Modelo = DR["Modelo"].ToString(),
                        Color = DR["Color"].ToString(),
                        TipoVehiculo = new TipoVehiculo { Nombre = DR["TipoVehiculoNombre"].ToString() },
                        NumeroPasajeros = Convert.ToInt32(DR["NumeroPasajeros"]),
                        TipoPropiedad = new TipoPropiedadVehiculo { Nombre = "Vehículo" }
                    });
                }
            }
            return vehiculoList;
        }
    }
}