using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class AsignacionPersonalVehiculo
    {
        public int Id { get; set; }
        public vehiculo vehiculo { get; set; }
        public Personal personal { get; set; }
        public string Rol { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Observaciones { get; set; }
    }
}