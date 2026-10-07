using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Modelo
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Conductor { get; set; }
        public TipoPropiedadVehiculo TipoPropiedad { get; set; }
        public string TipoPropiedadNombre => TipoPropiedad?.Nombre;
        public TipoVehiculo TipoVehiculo { get; set; }
        public string tipoVehiculoNombre => TipoVehiculo?.Nombre;
        public AsignacionPersonalVehiculo AsignacionActual { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public string Color { get; set; }
        public int NumeroPasajeros { get; set; }
        public bool Activo { get; set; }
    }

    /// <summary>
    /// Alias para compatibilidad con código existente que use 'vehiculo' en minúscula.
    /// </summary>
    public class vehiculo : Vehiculo
    {
    }
}