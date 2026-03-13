using Newtonsoft.Json;
using SistemaTriage.Enums;

namespace SistemaTriage.Models
{
    /// <summary>
    /// Representa a un paciente registrado en el sistema de atención.
    /// Contiene toda la información demográfica y clínica inicial para el triage.
    /// </summary>
    public class Paciente
    {
        // ─── Identificación ───────────────────────────────────────────────
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("documento")]
        public string Documento { get; set; } = string.Empty;

        [JsonProperty("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [JsonProperty("apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        [JsonProperty("edad")]
        public int Edad { get; set; }

        [JsonProperty("telefono")]
        public string Telefono { get; set; } = string.Empty;

        // ─── Información clínica ──────────────────────────────────────────
        [JsonProperty("sintomas")]
        public List<string> Sintomas { get; set; } = new();

        [JsonProperty("temperatura")]
        public double? Temperatura { get; set; }           // °C — null si no se tomó

        [JsonProperty("frecuenciaCardiaca")]
        public int? FrecuenciaCardiaca { get; set; }       // BPM — null si no se tomó

        [JsonProperty("saturacionOxigeno")]
        public int? SaturacionOxigeno { get; set; }        // SpO2 % — null si no se tomó

        [JsonProperty("presionArterial")]
        public string PresionArterial { get; set; } = string.Empty;

        [JsonProperty("descripcionAdicional")]
        public string DescripcionAdicional { get; set; } = string.Empty;

        // ─── Clasificación triage ─────────────────────────────────────────
        [JsonProperty("prioridad")]
        public Prioridad Prioridad { get; set; }

        [JsonProperty("justificacionTriage")]
        public string JustificacionTriage { get; set; } = string.Empty;

        // ─── Registro temporal ────────────────────────────────────────────
        [JsonProperty("fechaRegistro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // ─── Propiedades calculadas (NO se serializan) ────────────────────
        [JsonIgnore]
        public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

        [JsonIgnore]
        public bool EsMenorDeEdad => Edad < 18;

        [JsonIgnore]
        public bool EsAdultoMayor => Edad >= 60;

        public override string ToString() =>
            $"[{Documento}] {NombreCompleto} | Edad: {Edad} | Prioridad: {Prioridad}";
    }
}