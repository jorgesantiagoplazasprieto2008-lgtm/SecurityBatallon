using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class ResultadoComparacionFacial
    {
        public bool Coincidencia { get; set; } = false;
        public double PorcentajeSimilitud { get; set; } = 0;
        public string Mensaje { get; set; } = "";
        public string TipoMovimiento { get; set; } = "";
    }
}