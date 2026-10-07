using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class Rango
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int NivelJerarquico { get; set; }
        public TipoPersonal tipoPersonal { get; set; }
        public bool Activo { get; set; }
    }
}