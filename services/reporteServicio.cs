using SistemaTriage.Data;
using SistemaTriage.Enums;
using SistemaTriage.Models;

namespace SistemaTriage.Services
{
    /// <summary>
    /// Calcula y genera el reporte estadístico del período indicado.
    /// Agrega métricas de pacientes, turnos, atenciones y síntomas frecuentes.
    /// </summary>
    public class ReporteService
    {
        private readonly DataManager _db;

        public ReporteService(DataManager dataManager) => _db = dataManager;

        // ─── Generar reporte ──────────────────────────────────────────────

        public Reporte GenerarReporte(DateTime? desde = null, DateTime? hasta = null)
        {
            var inicio = desde ?? DateTime.Today;
            var fin    = hasta ?? DateTime.Now;

            var pacientes  = _db.ObtenerPacientes()
                               .Where(p => p.FechaRegistro >= inicio && p.FechaRegistro <= fin)
                               .ToList();
            var turnos     = _db.ObtenerTurnos()
                               .Where(t => t.FechaAsignacion >= inicio && t.FechaAsignacion <= fin)
                               .ToList();
            var atenciones = _db.ObtenerAtenciones()
                               .Where(a => a.FechaAtencion >= inicio && a.FechaAtencion <= fin)
                               .ToList();

            return new Reporte
            {
                PeriodoDesde = inicio,
                PeriodoHasta = fin,

                TotalPacientesRegistrados = pacientes.Count,
                TotalTurnosAsignados      = turnos.Count,
                TotalAtenciones           = atenciones.Count,
                TotalCancelados           = turnos.Count(t => t.Estado == EstadoTurno.CANCELADO),
                TotalEnEspera             = turnos.Count(t => t.Estado == EstadoTurno.EN_ESPERA),

                DistribucionPorPrioridad = new Dictionary<string, int>
                {
                    ["URGENTE"]     = turnos.Count(t => t.Prioridad == Prioridad.URGENTE),
                    ["PRIORITARIA"] = turnos.Count(t => t.Prioridad == Prioridad.PRIORITARIA),
                    ["GENERAL"]     = turnos.Count(t => t.Prioridad == Prioridad.GENERAL)
                },

                PacientesConHospitalizacion = atenciones.Count(a => a.RequiereHospitalizacion),
                PacientesConRemision        = atenciones.Count(a => a.RequiereRemision),

                TiempoPromedioEsperaUrgente     = CalcularPromedioEspera(turnos, Prioridad.URGENTE),
                TiempoPromedioEsperaPrioritaria = CalcularPromedioEspera(turnos, Prioridad.PRIORITARIA),
                TiempoPromedioEsperaGeneral     = CalcularPromedioEspera(turnos, Prioridad.GENERAL),

                TiempoPromedioAtencionMinutos = atenciones.Any()
                    ? atenciones.Average(a => a.DuracionMinutos) : 0,

                PorcentajeAtencionOportuna = CalcularAtencionOportuna(turnos),
                SintomasMasFrecuentes      = ObtenerSintomasFrecuentes(pacientes),
                DetallePacientes           = GenerarDetallePacientes(pacientes, turnos)
            };
        }

        // ─── Helpers ──────────────────────────────────────────────────────

        private double CalcularPromedioEspera(List<Turno> turnos, Prioridad prioridad)
        {
            var atendidos = turnos
                .Where(t => t.Prioridad == prioridad
                         && t.Estado == EstadoTurno.ATENDIDO
                         && t.FechaLlamado.HasValue)
                .ToList();

            return atendidos.Any()
                ? atendidos.Average(t => (t.FechaLlamado!.Value - t.FechaAsignacion).TotalMinutes)
                : 0;
        }

        private double CalcularAtencionOportuna(List<Turno> turnos)
        {
            var atendidos = turnos
                .Where(t => t.Estado == EstadoTurno.ATENDIDO && t.FechaLlamado.HasValue)
                .ToList();

            if (!atendidos.Any()) return 0;

            int oportuno = atendidos.Count(t =>
            {
                var espera = (t.FechaLlamado!.Value - t.FechaAsignacion).TotalMinutes;
                return t.Prioridad switch
                {
                    Prioridad.URGENTE     => espera <= 15,
                    Prioridad.PRIORITARIA => espera <= 45,
                    Prioridad.GENERAL     => espera <= 120,
                    _                     => false
                };
            });

            return Math.Round((double)oportuno / atendidos.Count * 100, 1);
        }

        private List<KeyValueReporte> ObtenerSintomasFrecuentes(List<Paciente> pacientes) =>
            pacientes
                .SelectMany(p => p.Sintomas)
                .GroupBy(s => s.ToLower().Trim())
                .OrderByDescending(g => g.Count())
                .Take(10)
                .Select(g => new KeyValueReporte { Etiqueta = g.Key, Cantidad = g.Count() })
                .ToList();

        private List<ResumenPaciente> GenerarDetallePacientes(List<Paciente> pacientes, List<Turno> turnos) =>
            pacientes.Select(p =>
            {
                var turno  = turnos.FirstOrDefault(t => t.IdPaciente == p.Id);
                var espera = turno?.TiempoEsperaReal?.TotalMinutes ?? 0;
                return new ResumenPaciente
                {
                    Documento           = p.Documento,
                    NombreCompleto      = p.NombreCompleto,
                    Prioridad           = p.Prioridad.ToString(),
                    EstadoTurno         = turno?.Estado.ToString() ?? "SIN TURNO",
                    TiempoEsperaMinutos = Math.Round(espera, 1),
                    Sintomas            = p.Sintomas
                };
            }).ToList();
    }
}