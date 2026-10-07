using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Windows.Media.Animation;

namespace ProyectoIndividual.Datos
{
    public class GestionD
    {
        public DatosGestion MtObtenerIndicadores()
        {
            DatosGestion datos = new DatosGestion();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"SELECT (SELECT COUNT(*) FROM Personal) AS TotalPersonal,
                                 (SELECT COUNT(*) FROM Personal WHERE Activo = 1) AS PersonalActivo,
                                 (SELECT COUNT(*) FROM Vehiculo) AS TotalVehiculos,
                                 (SELECT COUNT(*) FROM Vehiculo WHERE Activo = 1) AS VehiculoActivo,
                                 (SELECT COUNT(*) FROM RegistroAcceso WHERE CAST(FechaHora AS DATE) = CAST(GETDATE() AS DATE)) AS AccesosHoy
                                ";

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    datos.TotalPersonal = Convert.ToInt32(dr["TotalPersonal"]);
                    datos.PersonalActivo = Convert.ToInt32(dr["PersonalActivo"]);
                    datos.TotalVehiculos = Convert.ToInt32(dr["TotalVehiculos"]);
                    datos.VehiculosActivo = Convert.ToInt32(dr["VehiculoActivo"]);
                    datos.AccesosHoy = Convert.ToInt32(dr["AccesosHoy"]);
                }
            }
            return datos;
        }

        public List<string> MtObtenerUltimosAccesos()
        {
            List<string> accesos = new List<string>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"
        SELECT TOP 10
        p.Nombres + ' ' + p.Apellidos AS Personal,
        ra.TipoMovimiento,
        ra.FechaHora
        FROM RegistroAcceso ra
        INNER JOIN Personal p
            ON p.Id = ra.IdPersonal
        ORDER BY ra.FechaHora DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string acceso = $"{dr["Personal"]} - {dr["TipoMovimiento"]} - {Convert.ToDateTime(dr["FechaHora"]).ToString("g")}";
                    accesos.Add(acceso);
                }
            }
            return accesos;
        }

        public List<string> MtObtenerPersonalReciente()
        {
            List<string> personal = new List<string>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                

                string query = @"SELECT TOP 10 Nombres, Apellidos, CedulaCivil, FechaIngreso FROM Personal ORDER BY FechaIngreso DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string persona = $"{dr["Nombres"]} {dr["Apellidos"]} - {dr["CedulaCivil"]} - {Convert.ToDateTime(dr["FechaIngreso"]).ToString("d")}";
                    personal.Add(persona);
                }
            }
            return personal;
        }
        
    }
}