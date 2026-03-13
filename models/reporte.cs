using Newtonsoft.Json;

namespace SistemaTriage.Models
{
    /// <summary>
    /// Encapsula todas las métricas y estadísticas del período.
    /// Este modelo es el que se exporta a JSON para análisis posteriores.
    /// </summary>
    public class Reporte
    {
        [JsonProperty("idReporte")]
        public string IdReporte { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();

        [JsonProperty("fechaGeneracion")]
        public DateTime FechaGeneracion { get; set; } = DateTime.Now;

        [JsonProperty("periodoDesde")]
        public DateTime PeriodoDesde { get; set; }

        [JsonProperty("periodoHasta")]
        public DateTime PeriodoHasta { get; set; }

        // ─── Totales generales ────────────────────────────────────────────
        [JsonProperty("totalPacientesRegistrados")]
        public int TotalPacientesRegistrados { get; set; }

        [JsonProperty("totalTurnosAsignados")]
        public int TotalTurnosAsignados { get; set; }

        [JsonProperty("totalAtenciones")]
        public int TotalAtenciones { get; set; }

        [JsonProperty("totalCancelados")]
        public int TotalCancelados { get; set; }

        [JsonProperty("totalEnEspera")]
        public int TotalEnEspera { get; set; }

        // ─── Desglose por prioridad ───────────────────────────────────────
        [JsonProperty("distribucionPorPrioridad")]
        public Dictionary<string, int> DistribucionPorPrioridad { get; set; } = new();

        // ─── Tiempos promedio (en minutos) ────────────────────────────────
        [JsonProperty("tiempoPromedioEsperaUrgente")]
        public double TiempoPromedioEsperaUrgente { get; set; }

        [JsonProperty("tiempoPromedioEsperaPrioritaria")]
        public double TiempoPromedioEsperaPrioritaria { get; set; }

        [JsonProperty("tiempoPromedioEsperaGeneral")]
        public double TiempoPromedioEsperaGeneral { get; set; }

        [JsonProperty("tiempoPromedioAtencion")]
        public double TiempoPromedioAtencionMinutos { get; set; }

        // ─── Síntomas más frecuentes ──────────────────────────────────────
        [JsonProperty("sintomasMasFrecuentes")]
        public List<KeyValueReporte> SintomasMasFrecuentes { get; set; } = new();

        // ─── Indicadores clínicos ─────────────────────────────────────────
        [JsonProperty("pacientesConHospitalizacion")]
        public int PacientesConHospitalizacion { get; set; }

        [JsonProperty("pacientesConRemision")]
        public int PacientesConRemision { get; set; }

        [JsonProperty("porcentajeAtencionOportuna")]
        public double PorcentajeAtencionOportuna { get; set; }

        // ─── Detalle de pacientes ─────────────────────────────────────────
        [JsonProperty("detallePacientes")]
        public List<ResumenPaciente> DetallePacientes { get; set; } = new();
    }

    /// <summary>Par clave-valor para listas ordenadas en el reporte.</summary>
    public class KeyValueReporte
    {
        [JsonProperty("etiqueta")]
        public string Etiqueta { get; set; } = string.Empty;

        [JsonProperty("cantidad")]
        public int Cantidad { get; set; }
    }

    /// <summary>Resumen simplificado de un paciente dentro del reporte.</summary>
    public class ResumenPaciente
    {
        [JsonProperty("documento")]
        public string Documento { get; set; } = string.Empty;

        [JsonProperty("nombreCompleto")]
        public string NombreCompleto { get; set; } = string.Empty;

        [JsonProperty("prioridad")]
        public string Prioridad { get; set; } = string.Empty;

        [JsonProperty("estadoTurno")]
        public string EstadoTurno { get; set; } = string.Empty;

        [JsonProperty("tiempoEsperaMinutos")]
        public double TiempoEsperaMinutos { get; set; }

        [JsonProperty("sintomas")]
        public List<string> Sintomas { get; set; } = new();
    }
}