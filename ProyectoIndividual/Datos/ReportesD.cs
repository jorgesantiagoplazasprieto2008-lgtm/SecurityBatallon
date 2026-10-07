using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoIndividual.Datos
{
    public class ReportesD
    {
        // ============================================
        // OBTENER ACCESOS CON FILTROS
        // ============================================
        public DataTable ObtenerAccesos(DateTime? fechaInicio, DateTime? fechaFin, string tipoAcceso = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
                    SELECT 
                        ra.Id,
                        ra.FechaHora,
                        ra.TipoMovimiento,
                        ra.Observaciones,
                        p.Id AS IdPersonal,
                        p.Nombres + ' ' + p.Apellidos AS NombreCompleto,
                        p.CedulaCivil AS Documento,
                        u.Nombre AS Unidad,
                        pc.Nombre AS PuntoControl,
                        ta.Nombre AS TipoAcceso
                    FROM RegistroAcceso ra
                    INNER JOIN Personal p ON ra.IdPersonal = p.Id
                    LEFT JOIN Unidad u ON p.IdUnidad = u.Id
                    LEFT JOIN PuntoControl pc ON ra.IdpuntoControl = pc.Id
                    LEFT JOIN TipoAcceso ta ON ra.IdTipoAcceso = ta.Id
                    WHERE 1=1
                ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND ra.FechaHora >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND ra.FechaHora <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                if (!string.IsNullOrEmpty(tipoAcceso))
                {
                    query += " AND ra.TipoMovimiento = @tipoAcceso";
                    parametros.Add(new SqlParameter("@tipoAcceso", tipoAcceso));
                }

                query += " ORDER BY ra.FechaHora DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // OBTENER ESTADÍSTICAS GENERALES
        // ============================================
        public (int total, int entradas, int salidas, int personalUnico) ObtenerEstadisticas(DateTime? fechaInicio, DateTime? fechaFin)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN TipoMovimiento = 'ENTRADA' THEN 1 ELSE 0 END) AS Entradas,
                        SUM(CASE WHEN TipoMovimiento = 'SALIDA' THEN 1 ELSE 0 END) AS Salidas,
                        COUNT(DISTINCT IdPersonal) AS PersonalUnico
                    FROM RegistroAcceso
                    WHERE 1=1
                ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND FechaHora >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND FechaHora <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int total = reader["Total"] != DBNull.Value ? Convert.ToInt32(reader["Total"]) : 0;
                    int entradas = reader["Entradas"] != DBNull.Value ? Convert.ToInt32(reader["Entradas"]) : 0;
                    int salidas = reader["Salidas"] != DBNull.Value ? Convert.ToInt32(reader["Salidas"]) : 0;
                    int personalUnico = reader["PersonalUnico"] != DBNull.Value ? Convert.ToInt32(reader["PersonalUnico"]) : 0;

                    return (total, entradas, salidas, personalUnico);
                }

                return (0, 0, 0, 0);
            }
        }

        // ============================================
        // OBTENER ACCESOS POR DÍA (PARA GRÁFICOS)
        // ============================================
        public DataTable ObtenerAccesosPorDia(DateTime? fechaInicio, DateTime? fechaFin)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
                    SELECT 
                        CONVERT(DATE, FechaHora) AS Fecha,
                        COUNT(*) AS Total,
                        SUM(CASE WHEN TipoMovimiento = 'ENTRADA' THEN 1 ELSE 0 END) AS Entradas,
                        SUM(CASE WHEN TipoMovimiento = 'SALIDA' THEN 1 ELSE 0 END) AS Salidas
                    FROM RegistroAcceso
                    WHERE 1=1
                ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND FechaHora >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND FechaHora <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                query += " GROUP BY CONVERT(DATE, FechaHora) ORDER BY Fecha";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // OBTENER DISTRIBUCIÓN DE ACCESOS
        // ============================================
        public (int entradas, int salidas) ObtenerDistribucionAccesos(DateTime? fechaInicio, DateTime? fechaFin)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
                    SELECT 
                        SUM(CASE WHEN TipoMovimiento = 'ENTRADA' THEN 1 ELSE 0 END) AS Entradas,
                        SUM(CASE WHEN TipoMovimiento = 'SALIDA' THEN 1 ELSE 0 END) AS Salidas
                    FROM RegistroAcceso
                    WHERE 1=1
                ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND FechaHora >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND FechaHora <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int entradas = reader["Entradas"] != DBNull.Value ? Convert.ToInt32(reader["Entradas"]) : 0;
                    int salidas = reader["Salidas"] != DBNull.Value ? Convert.ToInt32(reader["Salidas"]) : 0;

                    return (entradas, salidas);
                }

                return (0, 0);
            }
        }

        // ============================================
        // OBTENER TOP PERSONAL CON MÁS ACCESOS
        // ============================================
        public DataTable ObtenerTopPersonal(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
                    SELECT TOP (@top)
                        p.Id,
                        p.Nombres + ' ' + p.Apellidos AS NombreCompleto,
                        p.CedulaCivil AS Documento,
                        COUNT(*) AS TotalAccesos
                    FROM RegistroAcceso ra
                    INNER JOIN Personal p ON ra.IdPersonal = p.Id
                    WHERE 1=1
                ";

                List<SqlParameter> parametros = new List<SqlParameter>();
                parametros.Add(new SqlParameter("@top", top));

                if (fechaInicio.HasValue)
                {
                    query += " AND ra.FechaHora >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND ra.FechaHora <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                query += @" GROUP BY p.Id, p.Nombres, p.Apellidos, p.CedulaCivil 
                           ORDER BY TotalAccesos DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // OBTENER ACCESOS POR HORA
        // ============================================
        public DataTable ObtenerAccesosPorHora(DateTime? fechaInicio, DateTime? fechaFin)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
                    SELECT 
                        DATEPART(HOUR, FechaHora) AS Hora,
                        COUNT(*) AS Total,
                        SUM(CASE WHEN TipoMovimiento = 'ENTRADA' THEN 1 ELSE 0 END) AS Entradas,
                        SUM(CASE WHEN TipoMovimiento = 'SALIDA' THEN 1 ELSE 0 END) AS Salidas
                    FROM RegistroAcceso
                    WHERE 1=1
                ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND FechaHora >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND FechaHora <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                query += @" GROUP BY DATEPART(HOUR, FechaHora) 
                           ORDER BY Hora";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // OBTENER ACCESOS POR UNIDAD
        // ============================================
        public DataTable ObtenerAccesosPorUnidad(DateTime? fechaInicio, DateTime? fechaFin)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
                    SELECT 
                        u.Nombre AS Unidad,
                        COUNT(*) AS TotalAccesos,
                        SUM(CASE WHEN ra.TipoMovimiento = 'ENTRADA' THEN 1 ELSE 0 END) AS Entradas,
                        SUM(CASE WHEN ra.TipoMovimiento = 'SALIDA' THEN 1 ELSE 0 END) AS Salidas
                    FROM RegistroAcceso ra
                    INNER JOIN Personal p ON ra.IdPersonal = p.Id
                    INNER JOIN Unidad u ON p.IdUnidad = u.Id
                    WHERE 1=1
                ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND ra.FechaHora >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND ra.FechaHora <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                query += @" GROUP BY u.Nombre 
                           ORDER BY TotalAccesos DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // EXPORTAR ACCESOS A EXCEL
        // ============================================
        public DataTable ObtenerAccesosParaExportar(DateTime? fechaInicio, DateTime? fechaFin, string tipoAcceso = null)
        {
            return ObtenerAccesos(fechaInicio, fechaFin, tipoAcceso);
        }

        // ============================================
        // OBTENER FECHA DEL ÚLTIMO REGISTRO
        // ============================================
        public DateTime? ObtenerUltimaActualizacion()
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = "SELECT MAX(FechaHora) FROM RegistroAcceso";

                SqlCommand cmd = new SqlCommand(query, con);
                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value && result != null)
                {
                    return Convert.ToDateTime(result);
                }

                return null;
            }
        }
        // ============================================
        // OBTENER PERSONAL REGISTRADO
        // ============================================
        public DataTable ObtenerPersonalRegistrado(DateTime? fechaInicio = null, DateTime? fechaFin = null, string filtro = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
            SELECT 
                p.Id,
                p.CedulaCivil AS CedulaCivil,
                p.CedulaMilitar AS CedulaMilitar,
                p.Nombres + ' ' + p.Apellidos AS NombreCompleto,
                p.Correo,
                p.Telefono,
                u.Nombre AS Unidad,
                tp.Nombre AS TipoPersonal,
                r.Nombre AS Rango,
                p.FechaIngreso AS FechaIngreso,
                CASE WHEN p.Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado
            FROM Personal p
            LEFT JOIN Unidad u ON p.IdUnidad = u.Id
            LEFT JOIN TipoPersonal tp ON p.IdTipoPersonal = tp.Id
            LEFT JOIN Rango r ON p.IdRango = r.Id
            WHERE 1=1
        ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND p.FechaIngreso >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND p.FechaIngreso <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                if (!string.IsNullOrEmpty(filtro))
                {
                    query += @" AND (p.CedulaCivil LIKE @filtro 
                        OR p.CedulaMilitar LIKE @filtro 
                        OR p.Nombres LIKE @filtro 
                        OR p.Apellidos LIKE @filtro 
                        OR p.Correo LIKE @filtro)";
                    parametros.Add(new SqlParameter("@filtro", $"%{filtro}%"));
                }

                query += " ORDER BY p.FechaIngreso DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // OBTENER VEHÍCULOS REGISTRADOS
        // ============================================
        public DataTable ObtenerVehiculosRegistrados(DateTime? fechaInicio = null, DateTime? fechaFin = null, string filtro = null)
        {
            DataTable dt = new DataTable();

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
                v.numeroPasajeros AS Pasajeros,
                tv.Nombre AS TipoVehiculo,
                CASE WHEN v.Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado,
                p.Nombres + ' ' + p.Apellidos AS ConductorAsignado,
                apv.Rol,
                apv.FechaInicio AS FechaAsignacion
            FROM Vehiculo v
            INNER JOIN TipoVehiculo tv ON v.IdTipoVehiculo = tv.Id
            LEFT JOIN AsignacionPersonalVehiculo apv ON apv.IdVehiculo = v.Id AND apv.Estado = 'ACTIVA'
            LEFT JOIN Personal p ON p.Id = apv.IdPersonal
            WHERE 1=1
        ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (fechaInicio.HasValue)
                {
                    query += " AND apv.FechaInicio >= @fechaInicio";
                    parametros.Add(new SqlParameter("@fechaInicio", fechaInicio.Value));
                }

                if (fechaFin.HasValue)
                {
                    query += " AND apv.FechaInicio <= @fechaFin";
                    parametros.Add(new SqlParameter("@fechaFin", fechaFin.Value));
                }

                if (!string.IsNullOrEmpty(filtro))
                {
                    query += @" AND (v.Placa LIKE @filtro 
                        OR v.Marca LIKE @filtro 
                        OR v.Modelo LIKE @filtro 
                        OR p.Nombres LIKE @filtro 
                        OR p.Apellidos LIKE @filtro)";
                    parametros.Add(new SqlParameter("@filtro", $"%{filtro}%"));
                }

                query += " ORDER BY v.Id DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parametros.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // OBTENER ESTADÍSTICAS DE PERSONAL
        // ============================================
        public (int total, int activos, int inactivos, int unidades) ObtenerEstadisticasPersonal()
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
            SELECT 
                COUNT(*) AS Total,
                SUM(CASE WHEN Activo = 1 THEN 1 ELSE 0 END) AS Activos,
                SUM(CASE WHEN Activo = 0 THEN 1 ELSE 0 END) AS Inactivos,
                COUNT(DISTINCT IdUnidad) AS Unidades
            FROM Personal
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int total = reader["Total"] != DBNull.Value ? Convert.ToInt32(reader["Total"]) : 0;
                    int activos = reader["Activos"] != DBNull.Value ? Convert.ToInt32(reader["Activos"]) : 0;
                    int inactivos = reader["Inactivos"] != DBNull.Value ? Convert.ToInt32(reader["Inactivos"]) : 0;
                    int unidades = reader["Unidades"] != DBNull.Value ? Convert.ToInt32(reader["Unidades"]) : 0;

                    return (total, activos, inactivos, unidades);
                }

                return (0, 0, 0, 0);
            }
        }

        // ============================================
        // OBTENER ESTADÍSTICAS DE VEHÍCULOS
        // ============================================
        public (int total, int activos, int inactivos, int tipos) ObtenerEstadisticasVehiculos()
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
            SELECT 
                COUNT(*) AS Total,
                SUM(CASE WHEN Activo = 1 THEN 1 ELSE 0 END) AS Activos,
                SUM(CASE WHEN Activo = 0 THEN 1 ELSE 0 END) AS Inactivos,
                COUNT(DISTINCT IdTipoVehiculo) AS Tipos
            FROM Vehiculo
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int total = reader["Total"] != DBNull.Value ? Convert.ToInt32(reader["Total"]) : 0;
                    int activos = reader["Activos"] != DBNull.Value ? Convert.ToInt32(reader["Activos"]) : 0;
                    int inactivos = reader["Inactivos"] != DBNull.Value ? Convert.ToInt32(reader["Inactivos"]) : 0;
                    int tipos = reader["Tipos"] != DBNull.Value ? Convert.ToInt32(reader["Tipos"]) : 0;

                    return (total, activos, inactivos, tipos);
                }

                return (0, 0, 0, 0);
            }
        }

        // ============================================
        // OBTENER DISTRIBUCIÓN DE PERSONAL POR UNIDAD
        // ============================================
        public DataTable ObtenerPersonalPorUnidad()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
            SELECT 
                u.Nombre AS Unidad,
                COUNT(*) AS Total,
                SUM(CASE WHEN p.Activo = 1 THEN 1 ELSE 0 END) AS Activos,
                SUM(CASE WHEN p.Activo = 0 THEN 1 ELSE 0 END) AS Inactivos
            FROM Personal p
            INNER JOIN Unidad u ON p.IdUnidad = u.Id
            GROUP BY u.Nombre
            ORDER BY Total DESC
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }

        // ============================================
        // OBTENER DISTRIBUCIÓN DE VEHÍCULOS POR TIPO
        // ============================================
        public DataTable ObtenerVehiculosPorTipo()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"
            SELECT 
                tv.Nombre AS TipoVehiculo,
                COUNT(*) AS Total,
                SUM(CASE WHEN v.Activo = 1 THEN 1 ELSE 0 END) AS Activos,
                SUM(CASE WHEN v.Activo = 0 THEN 1 ELSE 0 END) AS Inactivos
            FROM Vehiculo v
            INNER JOIN TipoVehiculo tv ON v.IdTipoVehiculo = tv.Id
            GROUP BY tv.Nombre
            ORDER BY Total DESC
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
        }
    }
}