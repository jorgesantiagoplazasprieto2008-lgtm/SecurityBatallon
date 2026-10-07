using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class RegistroAcceso
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string TipoMovimiento { get; set; }
        public int IdpuntoControl { get; set; }
        public string Observaciones { get; set; }
        public Personal Personal { get; set; }
        public vehiculo Vehiculo { get; set; }        
        public int IdPermiso { get; set; }
    }
}