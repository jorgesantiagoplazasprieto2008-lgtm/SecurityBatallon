using System;

namespace ProyectoIndividual.Modelo
{
    /// <summary>
    /// Modelo forense para el registro y auditoría de eventos biométricos militares.
    /// Almacena métricas de algoritmos LBPH, prueba de vida (Anti-Spoofing), operador y ruta de evidencia.
    /// </summary>
    public class AuditoriaBiometrica
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int IdUsuarioOperador { get; set; }
        public string NombreOperador { get; set; }
        public string DocumentoEvaluado { get; set; }
        public int? IdPersonal { get; set; }
        public string NombrePersonal { get; set; }
        public string GradoUnidadPersonal { get; set; }
        public string MetodoValidacion { get; set; } // 'FACIAL_LBPH', 'MANUAL_CEDULA', 'HUELLA'
        public string ResultadoValidacion { get; set; } // 'EXITOSO', 'NO_COINCIDE', 'SPOOFING_RECHAZADO', 'CALIDAD_INSUFICIENTE'
        public bool PruebaDeVidaSuperada { get; set; }
        public double IndiceVida { get; set; }
        public string DetallePruebaVida { get; set; }
        public double? DistanciaChi2 { get; set; }
        public double? ConfianzaBiometrica { get; set; }
        public string NivelSeguridad { get; set; } // 'ALTO', 'MEDIO', 'RECHAZADO', 'RECHAZADO_SPOOFING'
        public int RostrosDetectados { get; set; }
        public bool AdvertenciaMultiplesRostros { get; set; }
        public string RutaEvidenciaFoto { get; set; }
        public string IpTerminal { get; set; }
        public string Observaciones { get; set; }
    }
}