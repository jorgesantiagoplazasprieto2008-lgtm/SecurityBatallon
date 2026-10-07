using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;

namespace ProyectoIndividual.Logica
{
    public class ControlAccesoL
    {
        private readonly ControlAccesoD CAL = new ControlAccesoD();

        public static bool EsPersonalInterno(TipoPersonal tp)
        {
            if (tp == null) return true;
            if (tp.Id == 1004) return false; // Visitante Temporal
            string nombre = (tp.Nombre ?? "").ToLower();
            if (nombre.Contains("visitante") || nombre.Contains("externo") || nombre.Contains("temporal"))
                return false;
            return true; // Militar, Militar de Planta, Civil/Administrativo, Social
        }

        public List<Personal> ListarOficialesParaAutorizar()
        {
            return CAL.ListarOficialesParaAutorizar();
        }

        public Personal ObtenerPersonalPorDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento)) return null;
            var list = CAL.ObtenerPersonalPorDocumento(documento.Trim());
            return (list != null && list.Count > 0) ? list[0] : null;
        }

        /// <summary>
        /// Procesa el acceso de una persona con comprobación estricta de base de datos de personal,
        /// diferenciador entre personal interno vs visitantes (protocolo de 2 pasos) y distinción de estados DENTRO/FUERA.
        /// </summary>
        public ResultadoAccesoPersonal ProcesarAccesoPersonalConEstados(
            string documento, 
            int? idPuntoControl = null, 
            int? idUsuarioOperador = null,
            string metodoValidacion = "DOCUMENTO",
            double? confianzaFacial = null)
        {
            var resultado = new ResultadoAccesoPersonal
            {
                FechaRegistroActual = DateTime.Now,
                Exitoso = false,
                MetodoValidacion = metodoValidacion,
                NivelConfianzaFacial = confianzaFacial
            };

            if (string.IsNullOrWhiteSpace(documento))
            {
                resultado.Mensaje = "Por favor, ingrese un número de documento válido.";
                return resultado;
            }

            string docLimpio = documento.Trim();

            // 1. Comprobación en base de datos de personal
            List<Personal> personalList = CAL.ObtenerPersonalPorDocumento(docLimpio);
            if (personalList == null || personalList.Count == 0)
            {
                resultado.ExisteEnBaseDatos = false;
                resultado.EsActivo = false;
                resultado.EsInterno = false;
                resultado.RequierePaso2 = true; // Activar Paso 2 para registrar ingreso de visitante externo
                resultado.Mensaje = $"El documento '{docLimpio}' no figura como personal registrado del Batallón. Proceda al Paso 2 para registrar el ingreso como Visitante.";
                return resultado;
            }

            Personal persona = personalList[0];
            resultado.ExisteEnBaseDatos = true;
            resultado.Persona = persona;

            // 2. Comprobación de estado activo del personal
            if (!persona.Activo)
            {
                resultado.EsActivo = false;
                resultado.EsInterno = EsPersonalInterno(persona.TipoPersonal);
                resultado.Mensaje = $"El personal '{persona.NombreCompleto}' figura en estado INACTIVO / DADO DE BAJA. Acceso denegado.";
                return resultado;
            }

            resultado.EsActivo = true;
            bool esInterno = EsPersonalInterno(persona.TipoPersonal);
            resultado.EsInterno = esInterno;

            // 3. Verificación de movimientos previos (DENTRO / FUERA)
            var (ultimoMov, fechaUltimoMov, puntoUltimoMov) = CAL.ObtenerUltimoMovimientoDetallado(persona.Id);
            resultado.FechaUltimoMovimiento = fechaUltimoMov;
            bool estaDentroActualmente = (ultimoMov != null && ultimoMov.Trim().ToUpper() == "ENTRADA");

            // ========================================================
            // CASO A: PERSONAL INTERNO (MILITAR / PLANTA) -> 1 SOLO PASO
            // ========================================================
            if (esInterno)
            {
                resultado.RequierePaso2 = false;

                if (estaDentroActualmente)
                {
                    // Está dentro -> Registra SALIDA directa
                    resultado.EstadoAnterior = "DENTRO";
                    resultado.NuevoMovimiento = "SALIDA";
                    resultado.EstadoActualizado = "FUERA";

                    if (fechaUltimoMov.HasValue)
                    {
                        TimeSpan permanencia = resultado.FechaRegistroActual - fechaUltimoMov.Value;
                        if (permanencia.TotalSeconds < 0) permanencia = TimeSpan.Zero;
                        resultado.TiempoPermanencia = permanencia;
                        resultado.TiempoPermanenciaTexto = FormatearTiempoPermanencia(permanencia);
                    }
                    else
                    {
                        resultado.TiempoPermanenciaTexto = "Tiempo no determinado";
                    }

                    string obs = $"Salida de personal interno ({metodoValidacion}). Permanencia: {resultado.TiempoPermanenciaTexto}. Entrada previa: {(fechaUltimoMov.HasValue ? fechaUltimoMov.Value.ToString("dd/MM/yyyy HH:mm:ss") : "N/D")}";
                    CAL.RegistrarMovimiento(persona.Id, "SALIDA", idPuntoControl ?? 1, 1, obs);

                    resultado.Exitoso = true;
                    resultado.Mensaje = $"Salida registrada para {persona.NombreCompleto}. Estado actualizado: FUERA. Permanencia: {resultado.TiempoPermanenciaTexto}.";
                }
                else
                {
                    // Está fuera -> Registra ENTRADA directa
                    resultado.EstadoAnterior = "FUERA";
                    resultado.NuevoMovimiento = "ENTRADA";
                    resultado.EstadoActualizado = "DENTRO";
                    resultado.TiempoPermanenciaTexto = "En curso";

                    string obs = $"Entrada autorizada de personal militar/interno vía {metodoValidacion}.";
                    CAL.RegistrarMovimiento(persona.Id, "ENTRADA", idPuntoControl ?? 1, 1, obs);

                    resultado.Exitoso = true;
                    resultado.Mensaje = $"Entrada autorizada para {persona.NombreCompleto}. Estado actualizado: DENTRO.";
                }

                return resultado;
            }

            // ========================================================
            // CASO B: VISITANTE EXTERNO / TEMPORAL -> PROTOCOLO DE DOS PASOS
            // ========================================================
            if (estaDentroActualmente)
            {
                // El visitante ya está dentro y va a salir: no requiere paso 2, solo asentar salida y devolución de gafete
                resultado.RequierePaso2 = false;
                resultado.EstadoAnterior = "DENTRO";
                resultado.NuevoMovimiento = "SALIDA";
                resultado.EstadoActualizado = "FUERA";

                if (fechaUltimoMov.HasValue)
                {
                    TimeSpan permanencia = resultado.FechaRegistroActual - fechaUltimoMov.Value;
                    if (permanencia.TotalSeconds < 0) permanencia = TimeSpan.Zero;
                    resultado.TiempoPermanencia = permanencia;
                    resultado.TiempoPermanenciaTexto = FormatearTiempoPermanencia(permanencia);
                }
                else
                {
                    resultado.TiempoPermanenciaTexto = "Tiempo no determinado";
                }

                string obs = $"Salida de visitante registrada vía {metodoValidacion}. Pase devuelto. Permanencia: {resultado.TiempoPermanenciaTexto}.";
                CAL.RegistrarMovimiento(persona.Id, "SALIDA", idPuntoControl ?? 1, 7, obs);

                resultado.Exitoso = true;
                resultado.Mensaje = $"Salida de visitante registrada para {persona.NombreCompleto}. Pase de visita devuelto. Tiempo de permanencia: {resultado.TiempoPermanenciaTexto}.";
            }
            else
            {
                // El visitante está fuera y solicita ingresar: REQUIERE PASO 2 (Motivo, destino, autorizante, gafete)
                resultado.RequierePaso2 = true;
                resultado.EstadoAnterior = "FUERA";
                resultado.NuevoMovimiento = "ENTRADA";
                resultado.EstadoActualizado = "DENTRO";
                resultado.Exitoso = false; // Pendiente de completar Paso 2
                resultado.Mensaje = $"Identificación de visitante completada para {persona.NombreCompleto}. Por favor complete el Paso 2 con motivo, dependencia, autorizante y número de gafete.";
            }

            return resultado;
        }

        /// <summary>
        /// Asienta la autorización y entrada de un visitante tras completar el Paso 2.
        /// </summary>
        public ResultadoAccesoPersonal ProcesarAccesoVisitantePaso2(
            int idPersonal,
            string motivo,
            string areaDestino,
            string funcionarioAutoriza,
            string numeroGafete,
            int? idPuntoControl = null,
            int? idUsuarioOperador = null)
        {
            var resultado = new ResultadoAccesoPersonal
            {
                FechaRegistroActual = DateTime.Now,
                Exitoso = false,
                EsInterno = false,
                RequierePaso2 = false,
                MotivoVisita = motivo,
                AreaDestino = areaDestino,
                FuncionarioAutoriza = funcionarioAutoriza,
                NumeroGafete = numeroGafete
            };

            if (idPersonal <= 0)
            {
                resultado.Mensaje = "Identificador de personal no válido.";
                return resultado;
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                resultado.Mensaje = "El motivo de la visita es obligatorio.";
                return resultado;
            }

            if (string.IsNullOrWhiteSpace(areaDestino))
            {
                resultado.Mensaje = "Debe especificar la dependencia militar de destino.";
                return resultado;
            }

            if (string.IsNullOrWhiteSpace(funcionarioAutoriza))
            {
                resultado.Mensaje = "Debe indicar el oficial o funcionario que autoriza la visita.";
                return resultado;
            }

            if (string.IsNullOrWhiteSpace(numeroGafete))
            {
                resultado.Mensaje = "Debe asignar un número de gafete / escarapela de visitante.";
                return resultado;
            }

            CAL.RegistrarAccesoVisitante(
                idPersonal, 
                "ENTRADA", 
                motivo.Trim(), 
                areaDestino.Trim(), 
                funcionarioAutoriza.Trim(), 
                numeroGafete.Trim(), 
                idPuntoControl ?? 1, 
                idUsuarioOperador ?? 1
            );

            resultado.EstadoAnterior = "FUERA";
            resultado.NuevoMovimiento = "ENTRADA";
            resultado.EstadoActualizado = "DENTRO";
            resultado.TiempoPermanenciaTexto = "En curso";
            resultado.Exitoso = true;
            resultado.Mensaje = $"Ingreso de visitante autorizado exitosamente. Gafete #{numeroGafete.Trim()} asignado. Destino: {areaDestino.Trim()}.";

            return resultado;
        }

        /// <summary>
        /// Procesa la autorización y entrada de un visitante externo no registrado previamente en el censo militar.
        /// </summary>
        public ResultadoAccesoPersonal ProcesarAccesoVisitanteNoRegistradoPaso2(
            string cedula,
            string nombreCompleto,
            string motivo,
            string areaDestino,
            string funcionarioAutoriza,
            string numeroGafete,
            int? idPuntoControl = null,
            int? idUsuarioOperador = null)
        {
            if (string.IsNullOrWhiteSpace(cedula))
            {
                return new ResultadoAccesoPersonal { Exitoso = false, Mensaje = "La cédula del visitante es requerida." };
            }

            // Crear o recuperar el registro temporal en Personal
            Personal visitante = CAL.ObtenerOCrearVisitanteTemporal(cedula.Trim(), nombreCompleto);

            var res = ProcesarAccesoVisitantePaso2(
                visitante.Id, 
                motivo, 
                areaDestino, 
                funcionarioAutoriza, 
                numeroGafete, 
                idPuntoControl, 
                idUsuarioOperador
            );
            res.Persona = visitante;
            res.ExisteEnBaseDatos = true;
            res.EsActivo = true;

            return res;
        }

        public static string FormatearTiempoPermanencia(TimeSpan duracion)
        {
            if (duracion.TotalMinutes < 1)
            {
                int seg = Math.Max(1, (int)duracion.TotalSeconds);
                return $"< 1 min ({seg} s)";
            }

            int dias = (int)duracion.TotalDays;
            int horas = duracion.Hours;
            int minutos = duracion.Minutes;

            List<string> partes = new List<string>();
            if (dias > 0) partes.Add($"{dias} d");
            if (horas > 0) partes.Add($"{horas} h");
            if (minutos > 0) partes.Add($"{minutos} min");

            if (partes.Count == 0)
                return "< 1 min";

            return string.Join(" ", partes);
        }

        public (List<Personal> persona, string movimiento) ProcesarAccesoPersonal(string documento)
        {
            var res = ProcesarAccesoPersonalConEstados(documento);
            if (!res.ExisteEnBaseDatos || !res.EsActivo)
                return (null, null);

            return (new List<Personal> { res.Persona }, res.NuevoMovimiento);
        }

        public (List<vehiculo> vehiculo, string movimiento) ProcesarAccesoVehiculo(string Placa)
        {
            List<vehiculo> vehiculoList = CAL.ObtenerVehiculoPorPlaca(Placa);
            if (vehiculoList.Count == 0) return (null, null);

            vehiculo vehiculo = vehiculoList[0];

            string ultimo = CAL.ObtenerUltimoMovimientoVehicular(vehiculo.Id);
            bool estaDentro = (!string.IsNullOrWhiteSpace(ultimo) && ultimo.Trim().ToUpper() == "ENTRADA");

            // Si el vehículo está inactivo/desactivado, no puede entrar (no disponible)
            if (!vehiculo.Activo && !estaDentro)
            {
                return (vehiculoList, "NO DISPONIBLE");
            }

            string nuevoMovimiento = estaDentro ? "SALIDA" : "ENTRADA";

            CAL.RegistrarMovimientoVehicular(vehiculo.Id, nuevoMovimiento, 1, 1);
            return (vehiculoList, nuevoMovimiento);
        }
    }
}