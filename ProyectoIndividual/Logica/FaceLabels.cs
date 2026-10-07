using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Logica
{
    public class FaceLabels
    {
        public Dictionary<int, string> Labels { get; set; } = new Dictionary<int, string>();
    }
}

namespace ProyectoIndividual.Vista.Statics
{
    /// <summary>
    /// Alias para compatibilidad de namespace previo
    /// </summary>
    public class FaceLabels : ProyectoIndividual.Logica.FaceLabels
    {
    }
}