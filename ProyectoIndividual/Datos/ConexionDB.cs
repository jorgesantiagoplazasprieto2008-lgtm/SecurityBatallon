using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace ProyectoIndividual.Datos
{
    public class ConexionDB
    {
        private static string cadena = ConfigurationManager.ConnectionStrings["ConexionDB"]?.ConnectionString 
            ?? "Data Source=DESKTOP-15S3QIL\\SQLEXPRESS;Initial Catalog=dbControlAccesoBatallon;Integrated Security=True;Encrypt=False";

        public static void ConfigurarCadena(string nuevaCadena)
        {
            if (!string.IsNullOrWhiteSpace(nuevaCadena))
            {
                cadena = nuevaCadena;
            }
        }

        public static SqlConnection AbrirConexion()
        {
            if (string.IsNullOrEmpty(cadena))
            {
                throw new Exception("La cadena de conexión no puede estar vacía.");
            }

            return new SqlConnection(cadena);
        }
    }
}