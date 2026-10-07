using System;

namespace ProyectoIndividual.Modelo
{
    /// <summary>
    /// Data Transfer Object que representa una sesión y el tiempo de actividad acumulado de un usuario.
    /// </summary>
    public class UsuarioActividadDTO
    {
        public int IdSesion { get; set; }
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public string RolNombre { get; set; }
        public string IpEquipo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int DuracionMinutos { get; set; }

        public bool EstaEnLinea => !FechaFin.HasValue;

        public string EstadoSesionTexto => EstaEnLinea ? "En línea" : "Finalizada";

        public string TiempoActividadFormateado
        {
            get
            {
                if (DuracionMinutos <= 0)
                    return EstaEnLinea ? "< 1 min (en curso)" : "< 1 min";

                int dias = DuracionMinutos / (24 * 60);
                int horas = (DuracionMinutos % (24 * 60)) / 60;
                int minutos = DuracionMinutos % 60;

                if (dias > 0)
                    return $"{dias}d {horas}h {minutos}m";

                if (horas > 0)
                    return $"{horas}h {minutos}m";

                return $"{minutos}m";
            }
        }
    }
}
