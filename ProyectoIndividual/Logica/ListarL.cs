using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.RightsManagement;
using System.Web;


namespace ProyectoIndividual.Logica
{
    public class ListarL
    {
        private readonly ListarD LD = new ListarD();
        public List<vehiculo> ListarVehiculos() => LD.MtListarVehiculos();
        public List<vehiculo> BuscarVehiculos(string filtro) => LD.MtBuscarVehiculos(filtro);
        public List<Personal> ListarPersonal() => LD.MtListarPersonal();
        public List<Personal> BuscarPersonal(string filtro) => LD.MtBuscarPersonal(filtro);
    }
}