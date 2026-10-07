using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class AuditoriaBiometrica
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int IdPersonal { get; set; }
        public int IdPuntoControl { get; set; }
        public int IdTipoEvento { get; set; }
        public string Resultado { get; set; }
        public string Observaciones { get; set; }
    }
}