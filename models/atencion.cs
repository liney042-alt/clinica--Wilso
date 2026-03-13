using Newtonsoft.Json;

namespace SistemaTriage.Models
{
    /// <summary>
    /// Registra el resultado y notas de la atención médica prestada.
    /// Se crea al finalizar la consulta y se vincula al turno correspondiente.
    /// </summary>
    public class Atencion
    {
        [JsonProperty("idAtencion")]
        public string IdAtencion { get; set; } = string.Empty;

        [JsonProperty("idTurno")]
        public string IdTurno { get; set; } = string.Empty;

        [JsonProperty("idPaciente")]
        public string IdPaciente { get; set; } = string.Empty;

        // ─── Resultado médico ─────────────────────────────────────────────
        [JsonProperty("diagnosticoPresuntivo")]
        public string DiagnosticoPresuntivo { get; set; } = string.Empty;

        [JsonProperty("tratamientoIndicado")]
        public string TratamientoIndicado { get; set; } = string.Empty;

        [JsonProperty("requiereHospitalizacion")]
        public bool RequiereHospitalizacion { get; set; }

        [JsonProperty("requiereRemision")]
        public bool RequiereRemision { get; set; }

        [JsonProperty("especialidadRemision")]
        public string EspecialidadRemision { get; set; } = string.Empty;

        [JsonProperty("observaciones")]
        public string Observaciones { get; set; } = string.Empty;

        [JsonProperty("medicamentosFormulados")]
        public List<string> MedicamentosFormulados { get; set; } = new();

        // ─── Tiempos ──────────────────────────────────────────────────────
        [JsonProperty("fechaAtencion")]
        public DateTime FechaAtencion { get; set; } = DateTime.Now;

        [JsonProperty("duracionMinutos")]
        public int DuracionMinutos { get; set; }

        [JsonProperty("medicoTratante")]
        public string MedicoTratante { get; set; } = "Dr. Sistema (Simulación)";

        public override string ToString() =>
            $"Atención {IdAtencion} | Turno: {IdTurno} | {FechaAtencion:dd/MM/yyyy HH:mm} | {DuracionMinutos} min";
    }
}