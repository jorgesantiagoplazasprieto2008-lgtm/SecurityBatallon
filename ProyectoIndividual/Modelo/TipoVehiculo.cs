using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class TipoVehiculo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}