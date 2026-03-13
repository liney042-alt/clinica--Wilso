namespace SistemaTriage.Enums
{
    /// <summary>
    /// Define los tres niveles de prioridad del sistema de triage médico.
    /// Los valores numéricos determinan el orden de atención (menor = más urgente).
    /// </summary>
    public enum Prioridad
    {
        URGENTE = 1,      // Riesgo de vida — atención inmediata (≤ 15 min)
        PRIORITARIA = 2,  // Situación seria — atención pronta  (≤ 45 min)
        GENERAL = 3       // Consulta electiva — atención normal (≤ 120 min)
    }
}