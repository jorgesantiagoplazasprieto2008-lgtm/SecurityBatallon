using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class Auditoria
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Modulo { get; set; }
        public string Accion { get; set; }
        public int? IdRegistro { get; set; }
        public string Descripcion { get; set; }
        public string IpEquipo { get; set; }

    }
}