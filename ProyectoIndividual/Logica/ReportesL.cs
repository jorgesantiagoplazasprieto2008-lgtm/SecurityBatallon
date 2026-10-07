using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ProyectoIndividual.Logica
{
    public class ReportesL
    {
        private readonly ReportesD reportesD = new ReportesD();
        private readonly RegistroSesionesD sesionesD = new RegistroSesionesD();

        // ============================================
        // OBTENER ACCESOS CON FILTROS
        // ============================================
        public DataTable ObtenerAccesos(DateTime? fechaInicio, DateTime? fechaFin, string tipoAcceso = null)
        {
            try
            {
                return reportesD.ObtenerAccesos(fechaInicio, fechaFin, tipoAcceso);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener accesos: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER ESTADÍSTICAS GENERALES
        // ============================================
        public EstadisticasReporte ObtenerEstadisticas(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                var (total, entradas, salidas, personalUnico) = reportesD.ObtenerEstadisticas(fechaInicio, fechaFin);

                // Calcular tendencias (comparación con período anterior)
                TimeSpan diferencia = (fechaFin ?? DateTime.Now) - (fechaInicio ?? DateTime.Now.AddDays(-7));
                DateTime fechaInicioAnterior = (fechaInicio ?? DateTime.Now.AddDays(-7)).AddDays(-diferencia.Days);
                DateTime fechaFinAnterior = (fechaFin ?? DateTime.Now).AddDays(-diferencia.Days);

                var (totalAnterior, entradasAnterior, salidasAnterior, personalUnicoAnterior) =
                    reportesD.ObtenerEstadisticas(fechaInicioAnterior, fechaFinAnterior);

                return new EstadisticasReporte
                {
                    TotalAccesos = total,
                    Entradas = entradas,
                    Salidas = salidas,
                    PersonalUnico = personalUnico,
                    TrendTotal = CalcularTendencia(total, totalAnterior),
                    TrendEntradas = CalcularTendencia(entradas, entradasAnterior),
                    TrendSalidas = CalcularTendencia(salidas, salidasAnterior),
                    TrendPersonal = CalcularTendencia(personalUnico, personalUnicoAnterior)
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener estadísticas: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER DATOS PARA GRÁFICO DE BARRAS
        // ============================================
        public DatosGraficos ObtenerDatosGraficoBarras(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                DataTable dt = reportesD.ObtenerAccesosPorDia(fechaInicio, fechaFin);
                var distribucion = reportesD.ObtenerDistribucionAccesos(fechaInicio, fechaFin);

                var labels = new List<string>();
                var values = new List<int>();

                foreach (DataRow row in dt.Rows)
                {
                    labels.Add(Convert.ToDateTime(row["Fecha"]).ToString("dd/MM"));
                    values.Add(Convert.ToInt32(row["Total"]));
                }

                return new DatosGraficos
                {
                    Labels = labels.ToArray(),
                    Values = values.ToArray(),
                    Entradas = new int[] { distribucion.entradas, distribucion.salidas }
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener datos para gráfico: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER TOP PERSONAL CON MÁS ACCESOS
        // ============================================
        public DataTable ObtenerTopPersonal(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            try
            {
                return reportesD.ObtenerTopPersonal(top, fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener top personal: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER ACCESOS POR HORA
        // ============================================
        public DataTable ObtenerAccesosPorHora(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                return reportesD.ObtenerAccesosPorHora(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener accesos por hora: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER ACCESOS POR UNIDAD
        // ============================================
        public DataTable ObtenerAccesosPorUnidad(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                return reportesD.ObtenerAccesosPorUnidad(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener accesos por unidad: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER DATOS PARA EXPORTAR
        // ============================================
        public DataTable ObtenerDatosExportar(DateTime? fechaInicio, DateTime? fechaFin, string tipoAcceso = null)
        {
            try
            {
                return reportesD.ObtenerAccesosParaExportar(fechaInicio, fechaFin, tipoAcceso);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener datos para exportar: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER FECHA DE ÚLTIMA ACTUALIZACIÓN
        // ============================================
        public DateTime? ObtenerUltimaActualizacion()
        {
            try
            {
                return reportesD.ObtenerUltimaActualizacion();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener última actualización: " + ex.Message);
            }
        }

        // ============================================
        // MÉTODOS AUXILIARES PRIVADOS
        // ============================================

        private double CalcularTendencia(int actual, int anterior)
        {
            if (anterior == 0)
                return actual > 0 ? 100 : 0;

            return Math.Round(((double)(actual - anterior) / anterior) * 100, 1);
        }

        // ============================================
        // MÉTODO PARA REGISTRAR AUDITORÍA
        // ============================================
        public void RegistrarAuditoria(Auditoria auditoria)
        {
            try
            {
                if (auditoria != null && auditoria.IdUsuario > 0)
                {
                    sesionesD.RegistrarEventoAuditoria(
                        auditoria.IdUsuario,
                        auditoria.Modulo ?? "GENERAL",
                        auditoria.Accion ?? "ACCION",
                        auditoria.Descripcion,
                        auditoria.IdRegistro,
                        auditoria.IpEquipo
                    );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al registrar auditoría: " + ex.Message);
            }
        }
        // ============================================
        // OBTENER PERSONAL REGISTRADO
        // ============================================
        public DataTable ObtenerPersonalRegistrado(DateTime? fechaInicio = null, DateTime? fechaFin = null, string filtro = null)
        {
            try
            {
                return reportesD.ObtenerPersonalRegistrado(fechaInicio, fechaFin, filtro);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener personal registrado: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER VEHÍCULOS REGISTRADOS
        // ============================================
        public DataTable ObtenerVehiculosRegistrados(DateTime? fechaInicio = null, DateTime? fechaFin = null, string filtro = null)
        {
            try
            {
                return reportesD.ObtenerVehiculosRegistrados(fechaInicio, fechaFin, filtro);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener vehículos registrados: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER ESTADÍSTICAS DE PERSONAL
        // ============================================
        public (int total, int activos, int inactivos, int unidades) ObtenerEstadisticasPersonal()
        {
            try
            {
                return reportesD.ObtenerEstadisticasPersonal();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener estadísticas de personal: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER ESTADÍSTICAS DE VEHÍCULOS
        // ============================================
        public (int total, int activos, int inactivos, int tipos) ObtenerEstadisticasVehiculos()
        {
            try
            {
                return reportesD.ObtenerEstadisticasVehiculos();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener estadísticas de vehículos: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER DISTRIBUCIÓN DE PERSONAL POR UNIDAD
        // ============================================
        public DataTable ObtenerPersonalPorUnidad()
        {
            try
            {
                return reportesD.ObtenerPersonalPorUnidad();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener distribución de personal por unidad: " + ex.Message);
            }
        }

        // ============================================
        // OBTENER DISTRIBUCIÓN DE VEHÍCULOS POR TIPO
        // ============================================
        public DataTable ObtenerVehiculosPorTipo()
        {
            try
            {
                return reportesD.ObtenerVehiculosPorTipo();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener distribución de vehículos por tipo: " + ex.Message);
            }
        }
    }
}