using System;

namespace ProyectoIndividual.Modelo
{
    /// <summary>
    /// Estructura de diagnóstico de rendimiento y estado del motor biométrico LBPH militar.
    /// </summary>
    public class DiagnosticoMotorBiometrico
    {
        public string Algoritmo { get; set; } = "LBPH (Local Binary Patterns Histograms)";
        public string UmbralConfigurado { get; set; } = "Chi-Square Máx: 85.0 | Aceptación: < 65.0";
        public bool ModeloCompilado { get; set; }
        public bool CacheEnMemoriaActiva { get; set; }
        public int TotalPersonalEnrolado { get; set; }
        public int TotalFotosMuestras { get; set; }
        public long TamanoModeloBytes { get; set; }
        public DateTime? FechaUltimoEntrenamiento { get; set; }
        public string DetalleEstado { get; set; }

        public string TamanoFormateado => TamanoModeloBytes > 1024 * 1024
            ? $"{(double)TamanoModeloBytes / (1024 * 1024):F2} MB"
            : $"{(double)TamanoModeloBytes / 1024:F1} KB";

        public string EstadoSalud => ModeloCompilado && TotalPersonalEnrolado > 0
            ? (CacheEnMemoriaActiva ? "ÓPTIMO (Caché Caliente)" : "OPERACIONAL (En Disco)")
            : "REQUIERE_ENTRENAMIENTO";
    }
}
