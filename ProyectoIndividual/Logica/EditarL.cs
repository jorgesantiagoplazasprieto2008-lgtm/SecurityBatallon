using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
namespace ProyectoIndividual.Logica
{
    public class EditarL
    {        
        private readonly EditarD ED = new EditarD();
        private readonly RegistroPersonaD RPD = new RegistroPersonaD();
        private readonly RegistroVehiculosD RVD = new RegistroVehiculosD();

        public Personal ObtenerPPorId(int id)
        {
            return ED.MtObtenerPorId(id);
        }
        public List<Rango> ListarRangosPorTipo(int idTipo)
        {
            return RPD.MtListarRangosPorTipo(idTipo);
        }
        public (bool ok, string mensaje) ActualizarPersonal(Personal p)
        {
            //Validaciones P
            if (p.Id <= 0)
                return (false, "Registro no válido.");

            if (p.CedulaCivil == null)
                return (false, "La cédula civil es obligatoria.");

            if (p.CedulaMilitar == null)
                return (false, "La cédula militar es obligatoria.");

            if (string.IsNullOrWhiteSpace(p.Nombres))
                return (false, "El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(p.Apellidos))
                return (false, "El apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(p.Correo))
                return (false, "El correo es obligatorio.");

            if (string.IsNullOrWhiteSpace(p.Telefono))
                return (false, "El teléfono es obligatorio.");

            if (p.Unidad.Id <= 0)
                return (false, "Debe seleccionar una unidad.");

            if (p.TipoPersonal.Id <= 0)
                return (false, "Debe seleccionar un tipo de personal.");            

            string resultado = ED.MtActualizarPersonal(p);

            if (resultado == "OK")
                return (true, "Personal actualizado correctamente.");

            return (false, resultado);
        }

        public (bool ok, string mensaje) RemoverFotoPersonal(int id)
        {
            if (id <= 0)
                return (false, "Identificador de personal no válido.");

            return ED.MtRemoverFotoPersonal(id);
        }

        public vehiculo ObtenerVPorId(int id)
        {
            return ED.MtObtenerVPorId(id); 
        }
        public vehiculo ObtenerVPorIdConAsignacion(int id)
        {
            return ED.MtObtenerPorIdConAsignacion(id);
        }
        public List<TipoVehiculo> ListarTiposVehiculo()
        {
            return RVD.MtListarTiposVehiculo();
        }

        public List<Personal> ListarPersonalDisponible()
        {
            return ED.MtObtenerPersonalDisponible();
        }
        public string DesactivarPersonal(int id)
        {
            return ED.MtDesactivarPersonal(id);
        }
        public string ActivarPersonal(int id)
        {
            return ED.MtReactivarPersonal(id);
        }
        public string DesactivarVehiculo(int id)
        {
            return ED.MtDesactivarVehiculo(id);
        }
        public string ActivarVehiculo(int id)
        {
            return ED.MtReactivarVehiculo(id);
        }
        public (bool ok, string mensaje) ActualizarVehiculo(vehiculo vehiculo, AsignacionPersonalVehiculo asignacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(vehiculo.Marca))
                    return (false, "La marca es obligatoria.");

                if (string.IsNullOrWhiteSpace(vehiculo.Modelo))
                    return (false, "El modelo es obligatorio.");

                if (vehiculo.TipoVehiculo == null || vehiculo.TipoVehiculo.Id <= 0)
                    return (false, "Debe seleccionar un tipo de vehículo.");

                if (vehiculo.NumeroPasajeros < 0)
                    return (false, "El número de pasajeros no puede ser negativo.");

                // Llamar al método de datos con la asignación
                RVD.MtActualizarDatosVehiculo(vehiculo, asignacion);

                return (true, "Vehículo actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return (false, "Error al actualizar: " + ex.Message);
            }
        }
    }
}  