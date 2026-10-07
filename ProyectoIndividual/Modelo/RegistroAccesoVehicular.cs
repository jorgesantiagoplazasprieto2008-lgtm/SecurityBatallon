using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class RegistroAccesoVehicular
    {
        public int Id { get; set; }
        public int IdVehiculo { get; set; }
        public vehiculo Vehiculo { get; set; }
        public int? IdPersonalConductor { get; set; }
        public Personal Conductor { get; set; }
        public DateTime FechaHora { get; set; }
        public string TipoMovimiento { get; set; } // "ENTRADA" o "SALIDA"
        public int NumeroPasajeros { get; set; }
        public int? IdPuntoControl { get; set; }
        public int? IdTipoAcceso { get; set; }
        public string Observaciones { get; set; }
        public string EstadoVehiculo { get; set; } // "DENTRO" o "FUERA"
    }
}
