using Newtonsoft.Json;
using SistemaTriage.Enums;

namespace SistemaTriage.Models
{
    /// <summary>
    /// Representa un turno de atención asignado a un paciente.
    /// Gestiona el número de turno, estado y tiempos del proceso de atención.
    /// </summary>
    public class Turno
    {
        [JsonProperty("idTurno")]
        public string IdTurno { get; set; } = string.Empty;

        [JsonProperty("numero")]
        public string Numero { get; set; } = string.Empty;    // Ej: "U-001", "P-003", "G-012"

        [JsonProperty("idPaciente")]
        public string IdPaciente { get; set; } = string.Empty;

        [JsonProperty("prioridad")]
        public Prioridad Prioridad { get; set; }

        [JsonProperty("estado")]
        public EstadoTurno Estado { get; set; } = EstadoTurno.EN_ESPERA;

        // ─── Tiempos ──────────────────────────────────────────────────────
        [JsonProperty("fechaAsignacion")]
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;

        [JsonProperty("fechaLlamado")]
        public DateTime? FechaLlamado { get; set; }

        [JsonProperty("fechaFinAtencion")]
        public DateTime? FechaFinAtencion { get; set; }

        [JsonProperty("tiempoEsperaEstimadoMinutos")]
        public int TiempoEsperaEstimadoMinutos { get; set; }

        // ─── Propiedades calculadas ───────────────────────────────────────
        [JsonIgnore]
        public TimeSpan? TiempoEsperaReal =>
            FechaLlamado.HasValue
                ? FechaLlamado.Value - FechaAsignacion
                : (DateTime.Now - FechaAsignacion);

        [JsonIgnore]
        public TimeSpan? TiempoAtencionReal =>
            (FechaLlamado.HasValue && FechaFinAtencion.HasValue)
                ? FechaFinAtencion.Value - FechaLlamado.Value
                : null;

        [JsonIgnore]
        public string EtiquetaEstado => Estado switch
        {
            EstadoTurno.EN_ESPERA   => "EN ESPERA",
            EstadoTurno.EN_ATENCION => "EN ATENCIÓN",
            EstadoTurno.ATENDIDO    => "ATENDIDO",
            EstadoTurno.CANCELADO   => "CANCELADO",
            _                       => "DESCONOCIDO"
        };

        [JsonIgnore]
        public string EtiquetaPrioridad => Prioridad switch
        {
            Prioridad.URGENTE     => "🔴 URGENTE",
            Prioridad.PRIORITARIA => "🟡 PRIORITARIA",
            Prioridad.GENERAL     => "🟢 GENERAL",
            _                     => "?"
        };

        public override string ToString() =>
            $"Turno {Numero} | {EtiquetaPrioridad} | {EtiquetaEstado} | Espera estimada: {TiempoEsperaEstimadoMinutos} min";
    }
}