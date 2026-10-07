using System;
using ProyectoIndividual.Modelo;
using ProyectoIndividual.Datos;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Logica
{
    public class GestionL
    {
        private readonly GestionD GD = new GestionD();
        public DatosGestion ObtenerIndicadores()
        {
            return GD.MtObtenerIndicadores();
        }

        public List<string> ObtenerUltimosAccesos()
        {
            return GD.MtObtenerUltimosAccesos();
        }

        public List<string> ObtenerPersonalReciente()
        {
            return GD.MtObtenerPersonalReciente();
        }
    }
}