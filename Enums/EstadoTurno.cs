namespace SistemaTriage.Enums
{
    /// <summary>
    /// Representa el ciclo de vida completo de un turno desde su creación hasta el fin.
    /// </summary>
    public enum EstadoTurno
    {
        EN_ESPERA,    // Turno asignado, paciente aguarda llamado
        EN_ATENCION,  // Paciente actualmente siendo atendido por el médico
        ATENDIDO,     // Consulta finalizada correctamente
        CANCELADO     // Turno anulado (paciente no se presentó o desistió)
    }
}