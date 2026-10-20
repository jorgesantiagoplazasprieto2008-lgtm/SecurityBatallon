namespace ProyectoIndividual.Modelo
{
    public class ValidacionBiometrica
    {
        public bool Exitoso { get; set; }
        public string Documento { get; set; }
        public string Mensaje { get; set; }
        public double Confianza { get; set; }
        public bool Coincide { get; set; }

        // Atributos de seguridad y auditoría militar
        public double Distancia { get; set; }
        public string NivelSeguridad { get; set; } // "ALTO", "MEDIO", "RECHAZADO"
        public int RostrosDetectados { get; set; }
        public bool AdvertenciaMultiplesRostros { get; set; }
        public string CalidadMuestra { get; set; }

        // Atributos de Prueba de Vida (Anti-Spoofing)
        public bool PruebaDeVidaSuperada { get; set; }
        public double IndiceVida { get; set; }
        public string DetallePruebaVida { get; set; }
    }
}