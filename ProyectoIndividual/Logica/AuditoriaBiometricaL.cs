using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;

namespace ProyectoIndividual.Logica
{
    /// <summary>
    /// Capa de Lógica de Negocio para la Auditoría Forense y Alertas Tácticas del Sensor Biométrico.
    /// Garantiza la cadena de custodia fotográfica y métricas forenses de cada acceso.
    /// </summary>
    public class AuditoriaBiometricaL
    {
        private readonly AuditoriaBiometricaD datos;
        private readonly RegistroSesionesL sesionesL;

        public AuditoriaBiometricaL(string customBasePath = null)
        {
            datos = new AuditoriaBiometricaD(customBasePath);
            sesionesL = new RegistroSesionesL();
        }

        /// <summary>
        /// Registra un evento biométrico militar en la base de datos y archiva la evidencia fotográfica del sensor.
        /// </summary>
        public int RegistrarEventoForense(
            int idUsuarioOperador,
            string documentoEvaluado,
            byte[] imagenEvidenciaBytes,
            ValidacionBiometrica resultado,
            string ipTerminal,
            string observacionesAdicionales = null)
        {
            try
            {
                if (resultado == null) return -1;

                // 1. Determinar el tipo de resultado normalizado
                string tipoResultado;
                if (!resultado.PruebaDeVidaSuperada)
                {
                    tipoResultado = "SPOOFING_RECHAZADO";
                }
                else if (resultado.Exitoso && resultado.Coincide)
                {
                    tipoResultado = "EXITOSO";
                }
                else if (!string.IsNullOrEmpty(resultado.CalidadMuestra) && resultado.CalidadMuestra.Contains("Filtro"))
                {
                    tipoResultado = "CALIDAD_INSUFICIENTE";
                }
                else
                {
                    tipoResultado = "NO_COINCIDE";
                }

                // 2. Archivar evidencia fotográfica en la carpeta forense
                string rutaEvidencia = null;
                if (imagenEvidenciaBytes != null && imagenEvidenciaBytes.Length > 0)
                {
                    rutaEvidencia = datos.GuardarEvidenciaForense(imagenEvidenciaBytes, tipoResultado, documentoEvaluado);
                }

                // 3. Ensamblar modelo de auditoría biométrica
                var evento = new AuditoriaBiometrica
                {
                    Fecha = DateTime.Now,
                    IdUsuarioOperador = idUsuarioOperador > 0 ? idUsuarioOperador : 1,
                    DocumentoEvaluado = documentoEvaluado,
                    MetodoValidacion = (resultado.Distancia <= 2.0 && resultado.Confianza > 0) ? "FACIAL_DEEPFACE" : "FACIAL_LBPH",
                    ResultadoValidacion = tipoResultado,
                    PruebaDeVidaSuperada = resultado.PruebaDeVidaSuperada,
                    IndiceVida = resultado.IndiceVida,
                    DetallePruebaVida = resultado.DetallePruebaVida,
                    DistanciaChi2 = resultado.Distancia > 0 ? (double?)resultado.Distancia : null,
                    ConfianzaBiometrica = resultado.Confianza > 0 ? (double?)resultado.Confianza : null,
                    NivelSeguridad = resultado.NivelSeguridad,
                    RostrosDetectados = resultado.RostrosDetectados > 0 ? resultado.RostrosDetectados : 1,
                    AdvertenciaMultiplesRostros = resultado.AdvertenciaMultiplesRostros,
                    RutaEvidenciaFoto = rutaEvidencia,
                    IpTerminal = ipTerminal,
                    Observaciones = observacionesAdicionales ?? resultado.Mensaje
                };

                // 4. Guardar en dbo.AuditoriaBiometrica
                int idAuditoria = datos.RegistrarAuditoria(evento);

                // 5. Registrar también en la auditoría general del sistema (dbo.Auditoria)
                string accionGeneral = tipoResultado == "SPOOFING_RECHAZADO" ? "INTENTO_SUPLANTACION_FACIAL" :
                                       tipoResultado == "EXITOSO" ? "VALIDACION_FACIAL_EXITOSA" : "VALIDACION_FACIAL_NO_COINCIDE";

                string descGeneral = $"[Biometría Forense #{idAuditoria}] C.C: {documentoEvaluado} | Resultado: {tipoResultado} | Nivel: {resultado.NivelSeguridad} | Distancia Chi2: {resultado.Distancia:F1} | Vida: {resultado.IndiceVida:F1}%";
                if (resultado.AdvertenciaMultiplesRostros)
                {
                    descGeneral += $" | ALERTA: {resultado.RostrosDetectados} rostros detectados";
                }

                sesionesL.RegistrarEventoAuditoria(idUsuarioOperador, "CONTROL_ACCESO", accionGeneral, descGeneral, idAuditoria, ipTerminal);

                return idAuditoria;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuditoriaBiometricaL] Error al registrar evento forense: {ex.Message}");
                return -1;
            }
        }

        public List<AuditoriaBiometrica> ConsultarAuditorias(DateTime? fechaInicio, DateTime? fechaFin, string resultadoFiltro, string documentoFiltro, int limite = 100)
        {
            try
            {
                return datos.ConsultarAuditorias(fechaInicio, fechaFin, resultadoFiltro, documentoFiltro, limite);
            }
            catch
            {
                return new List<AuditoriaBiometrica>();
            }
        }

        public (int totalEscaneos, int exitosos, int spoofingBloqueados, int denegados, int alertasMultiples) ObtenerEstadisticas(DateTime? desde = null)
        {
            try
            {
                return datos.ObtenerEstadisticas(desde);
            }
            catch
            {
                return (0, 0, 0, 0, 0);
            }
        }
    }
}
