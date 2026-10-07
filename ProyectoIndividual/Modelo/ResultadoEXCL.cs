using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class ResultadoEXCL
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; }
        public int FilaError { get; set; }
        public string DocError { get; set; }
        public int Insertados { get; set; }
    }
}