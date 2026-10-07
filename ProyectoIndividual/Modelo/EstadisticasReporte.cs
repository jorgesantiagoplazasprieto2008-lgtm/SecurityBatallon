using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class EstadisticasReporte
    {
        public int TotalAccesos { get; set; }
        public int Entradas { get; set; }
        public int Salidas { get; set; }
        public int PersonalUnico { get; set; }
        public double TrendTotal { get; set; }
        public double TrendEntradas { get; set; }
        public double TrendSalidas { get; set; }
        public double TrendPersonal { get; set; }
    }
}