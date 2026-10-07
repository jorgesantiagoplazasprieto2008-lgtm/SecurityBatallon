using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class SesionUsuario
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string Email { get; set; }
        public string NombreUsuario { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string IpEquipo { get; set; }
        public int DuracionMinutos { get; set; }
    }
}