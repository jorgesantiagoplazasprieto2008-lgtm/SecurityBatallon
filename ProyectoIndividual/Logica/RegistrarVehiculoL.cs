using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ProyectoIndividual.Logica
{
    public class RegistrarVehiculoL
    {
        private readonly RegistroVehiculosD RVD = new RegistroVehiculosD();

        public vehiculo ObtenerPorId(int id) => RVD.MtObtenerPorId(id);
        public List<TipoVehiculo> ListarTiposVehiculo() => RVD.MtListarTiposVehiculo();
        public List<Personal> ListarPersonalDisponible() => RVD.MtListarPersonalDisponible();
        public string AsignarConductor(AsignacionPersonalVehiculo asignacionPersonalVehiculo) => RVD.MtAsignarConductor(asignacionPersonalVehiculo);

        public (bool ok, string mensaje) RegistrarVehiculo(vehiculo nuevoVehiculo, AsignacionPersonalVehiculo personalAsignado)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(nuevoVehiculo.Placa))
                return (false, "La placa es obligatoria.");

            if (string.IsNullOrWhiteSpace(nuevoVehiculo.Marca))
                return (false, "La marca es obligatoria.");

            if (string.IsNullOrWhiteSpace(nuevoVehiculo.Modelo))
                return (false, "El modelo es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoVehiculo.Color))
                return (false, "El color es obligatorio.");

            if (nuevoVehiculo.TipoVehiculo == null || nuevoVehiculo.TipoVehiculo.Id <= 0)
                return (false, "Selecciona un tipo de vehículo.");

            if (nuevoVehiculo.NumeroPasajeros <= 0)
                return (false, "El número de pasajeros debe ser mayor a 0.");

            // Si es un vehículo nuevo (Id = 0)
            if (nuevoVehiculo.Id == 0)
            {
                // Validar que la placa no exista
                var vehiculoExistente = RVD.MtObtenerPorPlaca(nuevoVehiculo.Placa);
                if (vehiculoExistente != null)
                {
                    return (false, "Ya existe un vehículo con esa placa.");
                }

                // Si se asignó un conductor, validar que esté disponible
                if (personalAsignado != null && personalAsignado.personal != null && personalAsignado.personal.Id > 0)
                {
                    int idConductor = personalAsignado.personal.Id;

                    // Verificar si el conductor está disponible
                    var personalDisponible = RVD.MtListarPersonalDisponible();
                    var conductorDisponible = personalDisponible.Any(p => p.Id == idConductor);

                    if (!conductorDisponible)
                    {
                        return (false, "El personal seleccionado no está disponible para ser conductor.");
                    }
                }

                // Insertar el vehículo y asignar conductor atómicamente con SqlTransaction
                string resultado = RVD.MtInsertarVehiculoConAsignacion(nuevoVehiculo, personalAsignado);

                if (resultado != "OK")
                {
                    return (false, resultado);
                }

                return (true, "Vehículo registrado correctamente.");
            }
            else
            {
                // Actualizar vehículo existente
                RVD.MtActualizarDatosVehiculo(nuevoVehiculo, personalAsignado);
                return (true, "Vehículo actualizado correctamente.");
            }
        }
    }
}