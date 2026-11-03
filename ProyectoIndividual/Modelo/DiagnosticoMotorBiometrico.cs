using System;

namespace ProyectoIndividual.Modelo
{
    /// <summary>
    /// Estructura de diagnóstico de rendimiento y estado del motor biométrico (DeepFace / LBPH).
    /// </summary>
    public class DiagnosticoMotorBiometrico
    {
        public string Algoritmo { get; set; } = "DeepFace (ArcFace Deep Learning) / LBPH Híbrido";
        public string UmbralConfigurado { get; set; } = "Cosine Distancia <= 0.65 | Chi-Square Máx: 85.0";
        public bool ModeloCompilado { get; set; }
        public bool CacheEnMemoriaActiva { get; set; }
        public int TotalPersonalEnrolado { get; set; }
        public int TotalFotosMuestras { get; set; }
        public long TamanoModeloBytes { get; set; }
        public DateTime? FechaUltimoEntrenamiento { get; set; }
        public string DetalleEstado { get; set; }
        public bool MicroservicioDeepFaceActivo { get; set; }
        public string MotorActivo { get; set; } = "DeepFace";

        public string TamanoFormateado => TamanoModeloBytes > 1024 * 1024
            ? $"{(double)TamanoModeloBytes / (1024 * 1024):F2} MB"
            : $"{(double)TamanoModeloBytes / 1024:F1} KB";

        public string EstadoSalud
        {
            get
            {
                if (MicroservicioDeepFaceActivo)
                    return "ÓPTIMO (DeepFace ArcFace Online)";
                
                if (ModeloCompilado && TotalPersonalEnrolado > 0)
                    return CacheEnMemoriaActiva ? "OPERACIONAL (LBPH Caché Caliente)" : "OPERACIONAL (LBPH Autónomo)";

                return "REQUIERE_ENTRENAMIENTO";
            }
        }
    }
}
