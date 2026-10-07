using System;

namespace ProyectoIndividual.Modelo
{
    /// <summary>
    /// Representa el resultado detallado de la verificación de identidad,
    /// comprobación en base de datos de personal militar y distinción de estados DENTRO/FUERA.
    /// </summary>
    public class ResultadoAccesoPersonal
    {
        /// <summary>
        /// Indica si la persona existe en el censo de la base de datos de Personal.
        /// </summary>
        public bool ExisteEnBaseDatos { get; set; }

        /// <summary>
        /// Indica si el personal se encuentra en estado ACTIVO (no dado de baja).
        /// </summary>
        public bool EsActivo { get; set; }

        /// <summary>
        /// Objeto Personal recuperado desde la base de datos.
        /// </summary>
        public Personal Persona { get; set; }

        /// <summary>
        /// Estado de presencia previo al movimiento: "DENTRO" o "FUERA".
        /// </summary>
        public string EstadoAnterior { get; set; }

        /// <summary>
        /// Movimiento que corresponde asentar: "ENTRADA" o "SALIDA".
        /// </summary>
        public string NuevoMovimiento { get; set; }

        /// <summary>
        /// Nuevo estado de presencia tras asentar el movimiento: "DENTRO" o "FUERA".
        /// </summary>
        public string EstadoActualizado { get; set; }

        /// <summary>
        /// Fecha y hora del movimiento anterior (ej: fecha de entrada previa si ahora está saliendo).
        /// </summary>
        public DateTime? FechaUltimoMovimiento { get; set; }

        /// <summary>
        /// Fecha y hora del registro que se asienta en este momento.
        /// </summary>
        public DateTime FechaRegistroActual { get; set; }

        /// <summary>
        /// Tiempo acumulado de permanencia dentro de la base (si el movimiento es SALIDA).
        /// </summary>
        public TimeSpan? TiempoPermanencia { get; set; }

        /// <summary>
        /// Texto legible del tiempo de permanencia formateado militarmente.
        /// </summary>
        public string TiempoPermanenciaTexto { get; set; }

        /// <summary>
        /// Mensaje explicativo para el operador y registro de trazabilidad.
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Indica si la persona es Personal Interno de la base (Militar/Planta) vs Visitante Externo.
        /// </summary>
        public bool EsInterno { get; set; } = true;

        /// <summary>
        /// Indica si se debe activar el protocolo de verificación en dos pasos (exclusivo para visitantes).
        /// </summary>
        public bool RequierePaso2 { get; set; }

        /// <summary>
        /// Porcentaje o índice de coincidencia biométrica facial (0.0 a 1.0).
        /// </summary>
        public double? NivelConfianzaFacial { get; set; }

        /// <summary>
        /// Método utilizado para identificar a la persona ("FACIAL", "DOCUMENTO", etc.).
        /// </summary>
        public string MetodoValidacion { get; set; }

        /// <summary>
        /// Motivo del ingreso registrado en Paso 2 para visitantes.
        /// </summary>
        public string MotivoVisita { get; set; }

        /// <summary>
        /// Dependencia o área militar de destino del visitante.
        /// </summary>
        public string AreaDestino { get; set; }

        /// <summary>
        /// Oficial o funcionario del batallón que autoriza o recibe al visitante.
        /// </summary>
        public string FuncionarioAutoriza { get; set; }

        /// <summary>
        /// Número de gafete o escarapela asignada al visitante para control físico.
        /// </summary>
        public string NumeroGafete { get; set; }

        /// <summary>
        /// Indica si la operación fue autorizada y ejecutada con éxito.
        /// </summary>
        public bool Exitoso { get; set; }

        /// <summary>
        /// Alias de Exitoso para claridad en reglas de acceso permitido.
        /// </summary>
        public bool Permitido => Exitoso;
    }
}
