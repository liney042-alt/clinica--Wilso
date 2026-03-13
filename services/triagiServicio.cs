using SistemaTriage.Enums;
using SistemaTriage.Models;

namespace SistemaTriage.Services
{
    /// <summary>
    /// Motor de triage: clasifica la prioridad del paciente según síntomas
    /// y signos vitales siguiendo una lógica de reglas escalonadas.
    ///
    /// Regla general:
    ///   1. Si cualquier criterio URGENTE se cumple → URGENTE
    ///   2. Si cualquier criterio PRIORITARIA se cumple → PRIORITARIA
    ///   3. En otro caso → GENERAL
    ///
    /// Factores de riesgo: adulto mayor (≥60) y menor de edad escalan un nivel.
    /// </summary>
    public class TriageService
    {
        // ─── Palabras clave por nivel ─────────────────────────────────────
        private static readonly HashSet<string> _sintomasUrgentes =
            new(StringComparer.OrdinalIgnoreCase)
        {
            "dolor de pecho", "dolor torácico", "dificultad para respirar", "disnea",
            "pérdida de conciencia", "desmayo", "convulsión", "convulsiones",
            "sangrado severo", "hemorragia", "trauma craneal", "golpe en la cabeza",
            "paro respiratorio", "paro cardiaco", "infarto", "ictus", "derrame cerebral",
            "parálisis", "fractura expuesta", "quemadura grave", "anafilaxia",
            "reacción alérgica severa", "intoxicación", "envenenamiento", "shock"
        };

        private static readonly HashSet<string> _sintomasPrioritarios =
            new(StringComparer.OrdinalIgnoreCase)
        {
            "fiebre alta", "fiebre", "temperatura elevada", "dolor intenso", "dolor fuerte",
            "vómito persistente", "vómitos", "náuseas fuertes", "diarrea severa",
            "fractura", "luxación", "esguince grave", "deshidratación",
            "cefalea intensa", "migraña severa", "dolor abdominal fuerte",
            "presión alta", "hipertensión", "glucosa alta", "hipoglucemia",
            "infección", "herida profunda", "laceración", "dolor lumbar severo",
            "dificultad para caminar", "mareos fuertes", "vértigo"
        };

        // ─── Umbrales de signos vitales ───────────────────────────────────
        private const double TEMP_URGENTE_ALTA      = 40.0;
        private const double TEMP_URGENTE_BAJA      = 35.0;
        private const int    FC_URGENTE_ALTA        = 130;
        private const int    FC_URGENTE_BAJA        = 40;
        private const int    SPO2_URGENTE           = 90;

        private const double TEMP_PRIORITARIA_ALTA  = 38.5;
        private const double TEMP_PRIORITARIA_BAJA  = 36.0;
        private const int    FC_PRIORITARIA_ALTA    = 110;
        private const int    FC_PRIORITARIA_BAJA    = 55;
        private const int    SPO2_PRIORITARIA       = 94;

        // ─── Método principal ─────────────────────────────────────────────

        /// <summary>
        /// Evalúa el paciente y devuelve la prioridad asignada y su justificación.
        /// </summary>
        public (Prioridad prioridad, string justificacion) Clasificar(Paciente paciente)
        {
            var razones = new List<string>();
            var nivelSintomas = EvaluarSintomas(paciente.Sintomas, razones);
            var nivelSignos   = EvaluarSignosVitales(paciente, razones);

            // El nivel más crítico de ambos criterios gana
            var nivelFinal = (Prioridad)Math.Min((int)nivelSintomas, (int)nivelSignos);

            // Factor de riesgo poblacional
            if (paciente.EsAdultoMayor || paciente.EsMenorDeEdad)
            {
                var grupo = paciente.EsAdultoMayor ? "adulto mayor (≥60 años)" : "menor de edad";
                if (nivelFinal == Prioridad.GENERAL)
                {
                    nivelFinal = Prioridad.PRIORITARIA;
                    razones.Add($"Escalado por grupo de riesgo: {grupo}.");
                }
                else if (nivelFinal == Prioridad.PRIORITARIA)
                {
                    nivelFinal = Prioridad.URGENTE;
                    razones.Add($"Escalado a URGENTE por grupo de riesgo: {grupo}.");
                }
            }

            var justificacion = razones.Count > 0
                ? string.Join(" | ", razones)
                : "Sin criterios de urgencia detectados. Consulta de rutina.";

            return (nivelFinal, justificacion);
        }

        // ─── Evaluadores internos ─────────────────────────────────────────

        private Prioridad EvaluarSintomas(List<string> sintomas, List<string> razones)
        {
            foreach (var sintoma in sintomas)
            {
                if (_sintomasUrgentes.Contains(sintoma))
                {
                    razones.Add($"Síntoma urgente detectado: '{sintoma}'.");
                    return Prioridad.URGENTE;
                }
                foreach (var clave in _sintomasUrgentes)
                {
                    if (sintoma.Contains(clave, StringComparison.OrdinalIgnoreCase))
                    {
                        razones.Add($"Síntoma urgente: '{sintoma}'.");
                        return Prioridad.URGENTE;
                    }
                }
            }

            foreach (var sintoma in sintomas)
            {
                if (_sintomasPrioritarios.Contains(sintoma))
                {
                    razones.Add($"Síntoma prioritario: '{sintoma}'.");
                    return Prioridad.PRIORITARIA;
                }
                foreach (var clave in _sintomasPrioritarios)
                {
                    if (sintoma.Contains(clave, StringComparison.OrdinalIgnoreCase))
                    {
                        razones.Add($"Síntoma prioritario: '{sintoma}'.");
                        return Prioridad.PRIORITARIA;
                    }
                }
            }

            return Prioridad.GENERAL;
        }

        private Prioridad EvaluarSignosVitales(Paciente p, List<string> razones)
        {
            // Temperatura
            if (p.Temperatura.HasValue)
            {
                if (p.Temperatura >= TEMP_URGENTE_ALTA || p.Temperatura < TEMP_URGENTE_BAJA)
                {
                    razones.Add($"Temperatura crítica: {p.Temperatura}°C.");
                    return Prioridad.URGENTE;
                }
                if (p.Temperatura >= TEMP_PRIORITARIA_ALTA || p.Temperatura < TEMP_PRIORITARIA_BAJA)
                    razones.Add($"Temperatura elevada: {p.Temperatura}°C.");
            }

            // Frecuencia cardiaca
            if (p.FrecuenciaCardiaca.HasValue)
            {
                if (p.FrecuenciaCardiaca >= FC_URGENTE_ALTA || p.FrecuenciaCardiaca <= FC_URGENTE_BAJA)
                {
                    razones.Add($"FC crítica: {p.FrecuenciaCardiaca} BPM.");
                    return Prioridad.URGENTE;
                }
                if (p.FrecuenciaCardiaca >= FC_PRIORITARIA_ALTA || p.FrecuenciaCardiaca <= FC_PRIORITARIA_BAJA)
                    razones.Add($"FC alterada: {p.FrecuenciaCardiaca} BPM.");
            }

            // Saturación de oxígeno
            if (p.SaturacionOxigeno.HasValue)
            {
                if (p.SaturacionOxigeno < SPO2_URGENTE)
                {
                    razones.Add($"SpO2 crítica: {p.SaturacionOxigeno}%.");
                    return Prioridad.URGENTE;
                }
                if (p.SaturacionOxigeno < SPO2_PRIORITARIA)
                    razones.Add($"SpO2 baja: {p.SaturacionOxigeno}%.");
            }

            // Si hay razones de signos pero sin urgente → PRIORITARIA
            if (razones.Any(r => r.Contains("°C") || r.Contains("BPM") || r.Contains("SpO2")))
                return Prioridad.PRIORITARIA;

            return Prioridad.GENERAL;
        }

        // ─── Referencia pública ───────────────────────────────────────────

        public static Dictionary<string, List<string>> ObtenerSintomasDeReferencia() => new()
        {
            ["URGENTE"]     = new() { "dolor de pecho", "dificultad para respirar",
                                      "pérdida de conciencia", "convulsiones",
                                      "sangrado severo", "trauma craneal" },
            ["PRIORITARIA"] = new() { "fiebre alta", "dolor intenso",
                                      "vómito persistente", "fractura",
                                      "cefalea intensa", "deshidratación" },
            ["GENERAL"]     = new() { "resfriado", "gripe leve", "consulta de control",
                                      "dolor de garganta leve", "picadura de insecto",
                                      "revisión de resultados" }
        };
    }
}