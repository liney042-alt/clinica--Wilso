using SistemaTriage.Data;
using SistemaTriage.Enums;
using SistemaTriage.Models;

namespace SistemaTriage.Services
{
    /// <summary>
    /// Gestiona la cola de turnos: asignar, llamar, cancelar y consultar.
    /// Los turnos se ordenan por prioridad (URGENTE primero) y dentro
    /// de cada nivel por hora de llegada (FIFO).
    /// Nomenclatura: U-001 (Urgente), P-001 (Prioritaria), G-001 (General).
    /// </summary>
    public class TurnoService
    {
        private readonly DataManager _db;

        private const int TIEMPO_BASE_URGENTE     = 5;
        private const int TIEMPO_BASE_PRIORITARIA = 20;
        private const int TIEMPO_BASE_GENERAL     = 45;
        private const int INCREMENTO_POR_TURNO    = 10; // +10 min por turno previo del mismo nivel

        public TurnoService(DataManager dataManager)
        {
            _db = dataManager;
        }

        // ─── Asignar turno ────────────────────────────────────────────────

        /// <summary>
        /// Crea y persiste un nuevo turno. Calcula número secuencial y espera estimada.
        /// </summary>
        public Turno AsignarTurno(Paciente paciente)
        {
            var contadores = _db.ObtenerContadores();
            var numero     = GenerarNumeroTurno(paciente.Prioridad, contadores);

            switch (paciente.Prioridad)
            {
                case Prioridad.URGENTE:     contadores.Urgente++;     break;
                case Prioridad.PRIORITARIA: contadores.Prioritaria++; break;
                case Prioridad.GENERAL:     contadores.General++;     break;
            }
            _db.GuardarContadores(contadores);

            var turno = new Turno
            {
                IdTurno                     = Guid.NewGuid().ToString(),
                Numero                      = numero,
                IdPaciente                  = paciente.Id,
                Prioridad                   = paciente.Prioridad,
                Estado                      = EstadoTurno.EN_ESPERA,
                FechaAsignacion             = DateTime.Now,
                TiempoEsperaEstimadoMinutos = CalcularEsperaEstimada(paciente.Prioridad)
            };

            _db.GuardarTurno(turno);
            return turno;
        }

        // ─── Llamar al siguiente ──────────────────────────────────────────

        /// <summary>
        /// Llama al próximo paciente respetando el orden de prioridad.
        /// Cambia estado a EN_ATENCION y registra la hora de llamado.
        /// </summary>
        public (Turno? turno, Paciente? paciente) LlamarSiguiente()
        {
            var siguiente = _db.ObtenerTurnosEnEspera().FirstOrDefault();
            if (siguiente is null) return (null, null);

            siguiente.Estado       = EstadoTurno.EN_ATENCION;
            siguiente.FechaLlamado = DateTime.Now;
            _db.GuardarTurno(siguiente);

            var paciente = _db.ObtenerPacientePorId(siguiente.IdPaciente);
            return (siguiente, paciente);
        }

        // ─── Finalizar / cancelar ─────────────────────────────────────────

        public bool FinalizarTurno(string idTurno)
        {
            var turno = _db.ObtenerTurnoPorId(idTurno);
            if (turno is null) return false;

            turno.Estado           = EstadoTurno.ATENDIDO;
            turno.FechaFinAtencion = DateTime.Now;
            _db.GuardarTurno(turno);
            return true;
        }

        public bool CancelarTurno(string idTurno)
        {
            var turno = _db.ObtenerTurnoPorId(idTurno);
            if (turno is null || turno.Estado != EstadoTurno.EN_ESPERA) return false;

            turno.Estado = EstadoTurno.CANCELADO;
            _db.GuardarTurno(turno);
            return true;
        }

        // ─── Consultas ────────────────────────────────────────────────────

        public List<(Turno turno, Paciente? paciente)> ObtenerColaCompleta()
        {
            return _db.ObtenerTurnosEnEspera()
                .Select(t => (t, _db.ObtenerPacientePorId(t.IdPaciente)))
                .ToList();
        }

        public List<Turno> ObtenerTodosLosTurnos() => _db.ObtenerTurnos();

        public int ContarEnEspera(Prioridad? prioridad = null)
        {
            var enEspera = _db.ObtenerTurnosEnEspera();
            return prioridad.HasValue
                ? enEspera.Count(t => t.Prioridad == prioridad)
                : enEspera.Count;
        }

        // ─── Helpers privados ─────────────────────────────────────────────

        private string GenerarNumeroTurno(Prioridad prioridad, Contadores contadores)
        {
            var (prefijo, siguiente) = prioridad switch
            {
                Prioridad.URGENTE     => ("U", contadores.Urgente + 1),
                Prioridad.PRIORITARIA => ("P", contadores.Prioritaria + 1),
                Prioridad.GENERAL     => ("G", contadores.General + 1),
                _                     => ("X", 0)
            };
            return $"{prefijo}-{siguiente:D3}";
        }

        private int CalcularEsperaEstimada(Prioridad prioridad)
        {
            var tiempoBase = prioridad switch
            {
                Prioridad.URGENTE     => TIEMPO_BASE_URGENTE,
                Prioridad.PRIORITARIA => TIEMPO_BASE_PRIORITARIA,
                Prioridad.GENERAL     => TIEMPO_BASE_GENERAL,
                _                     => TIEMPO_BASE_GENERAL
            };
            var turnosMismoNivel = ContarEnEspera(prioridad);
            return tiempoBase + (turnosMismoNivel * INCREMENTO_POR_TURNO);
        }
    }
}