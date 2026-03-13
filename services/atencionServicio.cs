using SistemaTriage.Data;
using SistemaTriage.Models;

namespace SistemaTriage.Services
{
    /// <summary>
    /// Orquesta el flujo completo de consulta:
    ///   1. IniciarAtencion()    → llama al siguiente en cola
    ///   2. RegistrarResultado() → guarda diagnóstico y cierra el turno
    /// Simula la duración de la consulta con un rango aleatorio por prioridad.
    /// </summary>
    public class AtencionService
    {
        private readonly DataManager  _db;
        private readonly TurnoService _turnoService;
        private static readonly Random _rng = new();

        private const int DURACION_MIN_URGENTE     = 20;
        private const int DURACION_MAX_URGENTE     = 45;
        private const int DURACION_MIN_PRIORITARIA = 12;
        private const int DURACION_MAX_PRIORITARIA = 25;
        private const int DURACION_MIN_GENERAL     = 8;
        private const int DURACION_MAX_GENERAL     = 20;

        public AtencionService(DataManager dataManager, TurnoService turnoService)
        {
            _db           = dataManager;
            _turnoService = turnoService;
        }

        // ─── Iniciar atención ─────────────────────────────────────────────

        public (Turno? turno, Paciente? paciente) IniciarAtencion()
            => _turnoService.LlamarSiguiente();

        // ─── Registrar resultado ──────────────────────────────────────────

        public Atencion? RegistrarResultado(
            string       idTurno,
            string       diagnostico,
            string       tratamiento,
            bool         requiereHospitalizacion,
            bool         requiereRemision,
            string       especialidadRemision,
            string       observaciones,
            List<string> medicamentos)
        {
            var turno = _db.ObtenerTurnoPorId(idTurno);
            if (turno is null) return null;

            var (minD, maxD) = turno.Prioridad switch
            {
                Enums.Prioridad.URGENTE     => (DURACION_MIN_URGENTE,     DURACION_MAX_URGENTE),
                Enums.Prioridad.PRIORITARIA => (DURACION_MIN_PRIORITARIA, DURACION_MAX_PRIORITARIA),
                _                           => (DURACION_MIN_GENERAL,     DURACION_MAX_GENERAL)
            };

            var atencion = new Atencion
            {
                IdAtencion              = Guid.NewGuid().ToString("N")[..8].ToUpper(),
                IdTurno                 = idTurno,
                IdPaciente              = turno.IdPaciente,
                DiagnosticoPresuntivo   = diagnostico,
                TratamientoIndicado     = tratamiento,
                RequiereHospitalizacion = requiereHospitalizacion,
                RequiereRemision        = requiereRemision,
                EspecialidadRemision    = especialidadRemision,
                Observaciones           = observaciones,
                MedicamentosFormulados  = medicamentos,
                FechaAtencion           = DateTime.Now,
                DuracionMinutos         = _rng.Next(minD, maxD + 1)
            };

            _db.GuardarAtencion(atencion);
            _turnoService.FinalizarTurno(idTurno);
            return atencion;
        }

        // ─── Consultas ────────────────────────────────────────────────────

        public List<Atencion> ObtenerAtenciones() => _db.ObtenerAtenciones();

        public Atencion? ObtenerUltimaAtencion(string idPaciente) =>
            _db.ObtenerAtenciones()
               .Where(a => a.IdPaciente == idPaciente)
               .OrderByDescending(a => a.FechaAtencion)
               .FirstOrDefault();
    }
}