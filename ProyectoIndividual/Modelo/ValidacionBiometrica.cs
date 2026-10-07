namespace ProyectoIndividual.Modelo
{
    public class ValidacionBiometrica
    {
        public bool Exitoso { get; set; }
        public string Documento { get; set; }
        public string Mensaje { get; set; }
        public double Confianza { get; set; }
        public bool Coincide { get; set; }
    }
}