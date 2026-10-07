using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class Personal
    {
        public int Id { get; set; }
        public int NumeroFila { get; set; }
        public string CedulaCivil { get; set; }
        public string CedulaMilitar { get; set; }
        public string Nombres { get; set; }
        public string  Apellidos { get; set; }
        private string _nombreCompleto;
        public string NombreCompleto
        {
            get => !string.IsNullOrWhiteSpace(_nombreCompleto) ? _nombreCompleto : $"{Nombres} {Apellidos}".Trim();
            set => _nombreCompleto = value;
        }
        public string Correo { get; set; }
        public string Telefono { get; set; }        
        public string Foto { get; set; }
        public Unidad Unidad { get; set; }    
        public string UnidadNombre
        {
            get
            {
                return Unidad?.Nombre;
            }
        }
        public TipoPersonal TipoPersonal { get; set; }        
        public string TipoPersonalNombre
        {
            get
            {
                return TipoPersonal?.Nombre;
            }
        }
        public Rango Rango { get; set; }  
        public string RangoNombre
        {
            get
            {
                return Rango?.Nombre;
            }
        }
        public bool Activo { get; set; }
        public string CodigoAcceso { get; set; }
        public DateTime FechaIngreso { get; set; }
        public bool EsInterno { get; set; } = true;
        public string EstadoPresencia { get; set; } = "FUERA";
        public DateTime? UltimoCambioEstado { get; set; }
        public string NombreCompletoConCedula => $"{Nombres} {Apellidos} - {CedulaCivil}";
        public Personal() { }
    }
}