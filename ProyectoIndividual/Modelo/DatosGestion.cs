using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class DatosGestion
    {
        public int TotalPersonal { get; set; }
        public int PersonalActivo { get; set; }
        public int TotalVehiculos { get; set; }
        public int VehiculosActivo { get; set; }
        public int AccesosHoy { get; set; }
    }
}