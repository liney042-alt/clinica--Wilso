using Newtonsoft.Json;
using SistemaTriage.Data;
using SistemaTriage.Models;

namespace SistemaTriage.Services
{
    /// <summary>
    /// Exporta datos a JSON y dibuja el reporte en consola con colores ASCII.
    /// </summary>
    public class ExportService
    {
        private readonly DataManager _db;

        private static readonly JsonSerializerSettings _jsonBonito = new()
        {
            Formatting        = Formatting.Indented,
            NullValueHandling = NullValueHandling.Include,
            DateFormatString  = "yyyy-MM-dd HH:mm:ss",
            Converters        = { new Newtonsoft.Json.Converters.StringEnumConverter() }
        };

        public ExportService(DataManager dataManager) => _db = dataManager;

        // ─── Exportar a JSON ──────────────────────────────────────────────

        public string ExportarReporte(Reporte reporte) => _db.ExportarReporte(reporte);

        public string ExportarPacientes(string? carpeta = null)
        {
            var ruta = Path.Combine(carpeta ?? "datos/exportaciones",
                                    $"pacientes_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
            File.WriteAllText(ruta, JsonConvert.SerializeObject(_db.ObtenerPacientes(), _jsonBonito));
            return ruta;
        }

        public string ExportarTurnos(string? carpeta = null)
        {
            var ruta = Path.Combine(carpeta ?? "datos/exportaciones",
                                    $"turnos_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
            File.WriteAllText(ruta, JsonConvert.SerializeObject(_db.ObtenerTurnos(), _jsonBonito));
            return ruta;
        }

        public string ExportarAtenciones(string? carpeta = null)
        {
            var ruta = Path.Combine(carpeta ?? "datos/exportaciones",
                                    $"atenciones_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
            File.WriteAllText(ruta, JsonConvert.SerializeObject(_db.ObtenerAtenciones(), _jsonBonito));
            return ruta;
        }

        // ─── Visualización en consola ─────────────────────────────────────

        public void ImprimirReporte(Reporte reporte)
        {
            var sep = new string('═', 60);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sep);
            Console.WriteLine($"  REPORTE — ID: {reporte.IdReporte}");
            Console.WriteLine($"  Generado : {reporte.FechaGeneracion:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"  Período  : {reporte.PeriodoDesde:dd/MM/yyyy HH:mm} → {reporte.PeriodoHasta:dd/MM/yyyy HH:mm}");
            Console.WriteLine(sep);
            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("   RESUMEN GENERAL");
            Console.ResetColor();
            Console.WriteLine($"  Pacientes registrados : {reporte.TotalPacientesRegistrados}");
            Console.WriteLine($"  Turnos asignados      : {reporte.TotalTurnosAsignados}");
            Console.WriteLine($"  Atenciones completadas: {reporte.TotalAtenciones}");
            Console.WriteLine($"  Cancelados            : {reporte.TotalCancelados}");
            Console.WriteLine($"  En espera (ahora)     : {reporte.TotalEnEspera}");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("   DISTRIBUCIÓN POR PRIORIDAD");
            Console.ResetColor();
            foreach (var kv in reporte.DistribucionPorPrioridad)
            {
                Console.ForegroundColor = kv.Key switch
                {
                    "URGENTE"     => ConsoleColor.Red,
                    "PRIORITARIA" => ConsoleColor.Yellow,
                    _             => ConsoleColor.Green
                };
                Console.WriteLine($"  {kv.Key,-15}: {kv.Value} turno(s)");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("    TIEMPOS PROMEDIO");
            Console.ResetColor();
            Console.WriteLine($"  Urgente           : {reporte.TiempoPromedioEsperaUrgente:F1} min");
            Console.WriteLine($"  Prioritaria       : {reporte.TiempoPromedioEsperaPrioritaria:F1} min");
            Console.WriteLine($"  General           : {reporte.TiempoPromedioEsperaGeneral:F1} min");
            Console.WriteLine($"  Duración consulta : {reporte.TiempoPromedioAtencionMinutos:F1} min (prom.)");
            Console.WriteLine($"  Atención oportuna : {reporte.PorcentajeAtencionOportuna}%");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("   INDICADORES CLÍNICOS");
            Console.ResetColor();
            Console.WriteLine($"  Hospitalizaciones : {reporte.PacientesConHospitalizacion}");
            Console.WriteLine($"  Remisiones        : {reporte.PacientesConRemision}");

            if (reporte.SintomasMasFrecuentes.Any())
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("   TOP SÍNTOMAS FRECUENTES");
                Console.ResetColor();
                int rank = 1;
                foreach (var s in reporte.SintomasMasFrecuentes.Take(5))
                    Console.WriteLine($"  {rank++,2}. {s.Etiqueta,-30} ({s.Cantidad})");
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sep);
            Console.ResetColor();
        }
    }
}