using Newtonsoft.Json;
using SistemaTriage.Models;

namespace SistemaTriage.Data
{
    /// <summary>
    /// Capa de acceso a datos: lee y escribe todos los archivos JSON del sistema.
    /// Actúa como repositorio centralizado — todos los servicios acceden a los datos por aquí.
    /// Los archivos se guardan en la carpeta "datos/" junto al ejecutable.
    /// </summary>
    public class DataManager
    {
        private readonly string _basePath;
        private readonly string _rutaPacientes;
        private readonly string _rutaTurnos;
        private readonly string _rutaAtenciones;
        private readonly string _rutaContadores;

        private static readonly JsonSerializerSettings _jsonSettings = new()
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Include,
            DateFormatString = "yyyy-MM-dd HH:mm:ss",
            Converters = { new Newtonsoft.Json.Converters.StringEnumConverter() }
        };

        public DataManager(string basePath = "datos")
        {
            _basePath       = basePath;
            _rutaPacientes  = Path.Combine(basePath, "pacientes.json");
            _rutaTurnos     = Path.Combine(basePath, "turnos.json");
            _rutaAtenciones = Path.Combine(basePath, "atenciones.json");
            _rutaContadores = Path.Combine(basePath, "contadores.json");

            InicializarDirectorio();
        }

        // ─── Inicialización ───────────────────────────────────────────────
        private void InicializarDirectorio()
        {
            Directory.CreateDirectory(_basePath);

            if (!File.Exists(_rutaPacientes))  EscribirJson(_rutaPacientes,  new List<Paciente>());
            if (!File.Exists(_rutaTurnos))     EscribirJson(_rutaTurnos,     new List<Turno>());
            if (!File.Exists(_rutaAtenciones)) EscribirJson(_rutaAtenciones, new List<Atencion>());
            if (!File.Exists(_rutaContadores)) EscribirJson(_rutaContadores, new Contadores());
        }

        // ─── PACIENTES ────────────────────────────────────────────────────
        public List<Paciente> ObtenerPacientes() =>
            LeerJson<List<Paciente>>(_rutaPacientes) ?? new List<Paciente>();

        public Paciente? ObtenerPacientePorId(string id) =>
            ObtenerPacientes().FirstOrDefault(p => p.Id == id);

        public Paciente? ObtenerPacientePorDocumento(string documento) =>
            ObtenerPacientes().FirstOrDefault(p => p.Documento == documento);

        public void GuardarPaciente(Paciente paciente)
        {
            var lista = ObtenerPacientes();
            var existente = lista.FindIndex(p => p.Id == paciente.Id);

            if (existente >= 0) lista[existente] = paciente;  // Actualizar
            else                lista.Add(paciente);           // Insertar

            EscribirJson(_rutaPacientes, lista);
        }

        // ─── TURNOS ───────────────────────────────────────────────────────
        public List<Turno> ObtenerTurnos() =>
            LeerJson<List<Turno>>(_rutaTurnos) ?? new List<Turno>();

        public Turno? ObtenerTurnoPorId(string idTurno) =>
            ObtenerTurnos().FirstOrDefault(t => t.IdTurno == idTurno);

        public Turno? ObtenerTurnoPorPaciente(string idPaciente) =>
            ObtenerTurnos().FirstOrDefault(t => t.IdPaciente == idPaciente);

        public List<Turno> ObtenerTurnosEnEspera() =>
            ObtenerTurnos()
                .Where(t => t.Estado == Enums.EstadoTurno.EN_ESPERA)
                .OrderBy(t => (int)t.Prioridad)
                .ThenBy(t => t.FechaAsignacion)
                .ToList();

        public void GuardarTurno(Turno turno)
        {
            var lista = ObtenerTurnos();
            var existente = lista.FindIndex(t => t.IdTurno == turno.IdTurno);

            if (existente >= 0) lista[existente] = turno;
            else                lista.Add(turno);

            EscribirJson(_rutaTurnos, lista);
        }

        // ─── ATENCIONES ───────────────────────────────────────────────────
        public List<Atencion> ObtenerAtenciones() =>
            LeerJson<List<Atencion>>(_rutaAtenciones) ?? new List<Atencion>();

        public void GuardarAtencion(Atencion atencion)
        {
            var lista = ObtenerAtenciones();
            lista.Add(atencion);
            EscribirJson(_rutaAtenciones, lista);
        }

        // ─── CONTADORES ───────────────────────────────────────────────────
        public Contadores ObtenerContadores() =>
            LeerJson<Contadores>(_rutaContadores) ?? new Contadores();

        public void GuardarContadores(Contadores contadores) =>
            EscribirJson(_rutaContadores, contadores);

        // ─── EXPORTAR REPORTE ─────────────────────────────────────────────
        public string ExportarReporte(Reporte reporte, string? rutaDestino = null)
        {
            var nombreArchivo = $"reporte_{reporte.IdReporte}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var ruta = rutaDestino ?? Path.Combine(_basePath, "reportes", nombreArchivo);

            Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
            var json = JsonConvert.SerializeObject(reporte, _jsonSettings);
            File.WriteAllText(ruta, json);
            return ruta;
        }

        // ─── Helpers privados ─────────────────────────────────────────────
        private T? LeerJson<T>(string ruta)
        {
            if (!File.Exists(ruta)) return default;
            var contenido = File.ReadAllText(ruta);
            if (string.IsNullOrWhiteSpace(contenido)) return default;
            return JsonConvert.DeserializeObject<T>(contenido, _jsonSettings);
        }

        private void EscribirJson<T>(string ruta, T objeto)
        {
            var json = JsonConvert.SerializeObject(objeto, _jsonSettings);
            File.WriteAllText(ruta, json);
        }
    }

    /// <summary>
    /// Mantiene los contadores para numerar correctamente cada tipo de turno.
    /// Se persiste en JSON para que los números no se repitan entre sesiones.
    /// </summary>
    public class Contadores
    {
        [JsonProperty("urgente")]
        public int Urgente { get; set; } = 0;

        [JsonProperty("prioritaria")]
        public int Prioritaria { get; set; } = 0;

        [JsonProperty("general")]
        public int General { get; set; } = 0;
    }
}