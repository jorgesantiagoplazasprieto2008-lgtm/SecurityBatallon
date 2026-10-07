using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;

namespace ProyectoIndividual.Logica
{
    public class ControlAccesoVehicularL
    {
        private readonly ControlAccesoD datosControl;
        private readonly RegistroVehiculosD datosVehiculo;

        public ControlAccesoVehicularL()
        {
            datosControl = new ControlAccesoD();
            datosVehiculo = new RegistroVehiculosD();
        }

        public vehiculo BuscarVehiculoPorPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                throw new Exception("Debe ingresar el número de placa.");

            placa = placa.Trim().ToUpper();
            List<vehiculo> vehiculos = datosControl.ObtenerVehiculoPorPlaca(placa);

            if (vehiculos != null && vehiculos.Count > 0)
            {
                vehiculo v = vehiculos[0];
                return v;
            }

            return null;
        }

        public string ObtenerEstadoActual(int idVehiculo)
        {
            string ultimo = datosControl.ObtenerUltimoMovimientoVehicular(idVehiculo);
            if (string.IsNullOrEmpty(ultimo))
                return "FUERA";

            return ultimo.Trim().ToUpper() == "ENTRADA" ? "DENTRO" : "FUERA";
        }

        public Personal BuscarConductorPorDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return null;

            documento = documento.Trim();
            List<Personal> personal = datosControl.ObtenerPersonalPorDocumento(documento);

            if (personal != null && personal.Count > 0)
                return personal[0];

            return null;
        }

        public (bool Exito, string Mensaje) RegistrarAccesoVehicular(int idVehiculo, int? idConductor, string tipoMovimiento, int numeroPasajeros, string observaciones, int? idPuntoControl = 1)
        {
            try
            {
                if (idVehiculo <= 0)
                    return (false, "Vehículo no válido.");

                tipoMovimiento = tipoMovimiento?.Trim().ToUpper();

                if (tipoMovimiento != "ENTRADA" && tipoMovimiento != "SALIDA")
                    return (false, "Tipo de movimiento no válido.");

                string estadoActual = ObtenerEstadoActual(idVehiculo);

                if (tipoMovimiento == "ENTRADA")
                {
                    if (estadoActual == "DENTRO")
                    {
                        return (false, "El vehículo ya figura como DENTRO de la unidad militar.");
                    }

                    // Verificar que el vehículo no esté desactivado
                    vehiculo vehiculoActual = datosVehiculo.MtObtenerPorId(idVehiculo);
                    if (vehiculoActual == null)
                    {
                        return (false, "⛔ ACCESO DENEGADO: El vehículo se encuentra DESACTIVADO y NO DISPONIBLE para ingresar a las instalaciones.");
                    }
                }

                if (tipoMovimiento == "SALIDA" && estadoActual == "FUERA")
                {
                    return (false, "El vehículo ya figura como FUERA de la unidad militar.");
                }

                datosControl.RegistrarMovimientoVehicularDetallado(
                    idVehiculo,
                    idConductor,
                    tipoMovimiento,
                    numeroPasajeros,
                    observaciones,
                    idPuntoControl,
                    1
                );

                return (true, $"✅ Registro de {tipoMovimiento} guardado correctamente.");
            }
            catch (Exception ex)
            {
                return (false, $"❌ Error al registrar movimiento vehicular: {ex.Message}");
            }
        }

        public List<RegistroAccesoVehicular> ObtenerUltimosMovimientos(int limite = 10)
        {
            return datosControl.ObtenerUltimosMovimientosVehicularesDetallados(limite);
        }
    }
}
