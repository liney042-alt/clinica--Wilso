using SistemaTriage.Data;
using SistemaTriage.Enums;
using SistemaTriage.Models;
using SistemaTriage.Services;

namespace SistemaTriage.UI
{
    /// <summary>
    /// Controlador principal de la interfaz de usuario.
    /// Orquesta todos los flujos: registro, turnos, atención, reportes y exportación.
    /// </summary>
    public class MenuPrincipal
    {
        private readonly DataManager     _db;
        private readonly TriageService   _triage;
        private readonly TurnoService    _turnos;
        private readonly AtencionService _atenciones;
        private readonly ReporteService  _reportes;
        private readonly ExportService   _export;

        public MenuPrincipal()
        {
            _db         = new DataManager();
            _triage     = new TriageService();
            _turnos     = new TurnoService(_db);
            _atenciones = new AtencionService(_db, _turnos);
            _reportes   = new ReporteService(_db);
            _export     = new ExportService(_db);
        }

        // ─── MENÚ RAÍZ ────────────────────────────────────────────────────

        public void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                ConsoleHelper.BannerSistema();
                MostrarResumenRapido();

                var opcion = ConsoleHelper.MostrarMenu("MENÚ PRINCIPAL", new List<string>
                {
                    "Registrar nuevo paciente",
                    "Ver cola de turnos",
                    "Iniciar atención (llamar siguiente)",
                    "Registrar resultado de consulta",
                    "Cancelar turno",
                    "Buscar paciente",
                    "Generar y ver reporte",
                    "Exportar datos a JSON",
                    "Salir"
                });

                switch (opcion)
                {
                    case 1: PantallaRegistrarPaciente();  break;
                    case 2: PantallaColaTurnos();         break;
                    case 3: PantallaIniciarAtencion();    break;
                    case 4: PantallaRegistrarResultado(); break;
                    case 5: PantallaCancelarTurno();      break;
                    case 6: PantallaBuscarPaciente();     break;
                    case 7: PantallaReporte();            break;
                    case 8: PantallaExportar();           break;
                    case 9: salir = ConfirmarSalida();    break;
                }
            }

            ConsoleHelper.Exito("Sesión cerrada. ¡Hasta luego!");
        }

        // ─── Resumen rápido ───────────────────────────────────────────────

        private void MostrarResumenRapido()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  Cola actual → ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($" 🔴 Urgentes: {_turnos.ContarEnEspera(Prioridad.URGENTE)} ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"| 🟡 Prioritarios: {_turnos.ContarEnEspera(Prioridad.PRIORITARIA)} ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"| 🟢 Generales: {_turnos.ContarEnEspera(Prioridad.GENERAL)}");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ─── 1. REGISTRAR PACIENTE ────────────────────────────────────────

        private void PantallaRegistrarPaciente()
        {
            ConsoleHelper.Cabecera("📋 REGISTRO DE NUEVO PACIENTE");

            string documento;
            while (true)
            {
                documento = ConsoleHelper.LeerTextoObligatorio("Número de documento");
                if (_db.ObtenerPacientePorDocumento(documento) is null) break;
                ConsoleHelper.Advertencia($"Ya existe un paciente con ese documento.");
            }

            ConsoleHelper.SubCabecera("DATOS PERSONALES");
            var nombres    = ConsoleHelper.LeerTextoObligatorio("Nombres");
            var apellidos  = ConsoleHelper.LeerTextoObligatorio("Apellidos");
            var edad       = ConsoleHelper.LeerEntero("Edad (años)", 0, 130);
            var telefono   = ConsoleHelper.LeerTextoOpcional("Teléfono");

            ConsoleHelper.SubCabecera("SIGNOS VITALES (Enter para omitir)");
            var temperatura = ConsoleHelper.LeerDecimalOpcional("Temperatura (°C)", 30.0, 45.0);
            var fc          = ConsoleHelper.LeerEnteroOpcional("Frecuencia cardiaca (BPM)", 20, 250);
            var spo2        = ConsoleHelper.LeerEnteroOpcional("Saturación O2 (%)", 50, 100);
            var presion     = ConsoleHelper.LeerTextoOpcional("Presión arterial (ej: 120/80)");

            ConsoleHelper.SubCabecera("SÍNTOMAS");
            MostrarSintomasDeReferencia();
            var sintomas    = ConsoleHelper.LeerSintomas();
            var descripcion = ConsoleHelper.LeerTextoOpcional("Descripción adicional");

            var paciente = new Paciente
            {
                Id                   = Guid.NewGuid().ToString(),
                Documento            = documento,
                Nombres              = nombres,
                Apellidos            = apellidos,
                Edad                 = edad,
                Telefono             = telefono,
                Temperatura          = temperatura,
                FrecuenciaCardiaca   = fc,
                SaturacionOxigeno    = spo2,
                PresionArterial      = presion,
                Sintomas             = sintomas,
                DescripcionAdicional = descripcion,
                FechaRegistro        = DateTime.Now
            };

            var (prioridad, justificacion) = _triage.Clasificar(paciente);
            paciente.Prioridad           = prioridad;
            paciente.JustificacionTriage = justificacion;

            _db.GuardarPaciente(paciente);
            var turno = _turnos.AsignarTurno(paciente);
            MostrarResultadoRegistro(paciente, turno);

            ConsoleHelper.EsperarTecla();
        }

        private void MostrarSintomasDeReferencia()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Referencia de síntomas:");
            var ref_ = TriageService.ObtenerSintomasDeReferencia();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  🔴 URGENTE     : {string.Join(", ", ref_["URGENTE"])}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  🟡 PRIORITARIA : {string.Join(", ", ref_["PRIORITARIA"])}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  🟢 GENERAL     : {string.Join(", ", ref_["GENERAL"])}");
            Console.ResetColor();
            Console.WriteLine();
        }

        private void MostrarResultadoRegistro(Paciente p, Turno t)
        {
            var color = p.Prioridad switch
            {
                Prioridad.URGENTE     => ConsoleColor.Red,
                Prioridad.PRIORITARIA => ConsoleColor.Yellow,
                _                     => ConsoleColor.Green
            };

            ConsoleHelper.ColorLinea("\n ", ConsoleColor.Cyan);
            ConsoleHelper.ColorLinea("    PACIENTE REGISTRADO CORRECTAMENTE       ", ConsoleColor.Cyan);
            ConsoleHelper.ColorLinea("  ", ConsoleColor.Cyan);
            Console.WriteLine($"  Paciente : {p.NombreCompleto}");
            Console.WriteLine($"  Turno    : {t.Numero}");
            Console.Write("  Prioridad: ");
            ConsoleHelper.ColorLinea(t.EtiquetaPrioridad, color);
            Console.WriteLine($"  Espera   : ~{t.TiempoEsperaEstimadoMinutos} minutos");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  Triage   : {p.JustificacionTriage}");
            Console.ResetColor();
        }

        // ─── 2. VER COLA ──────────────────────────────────────────────────

        private void PantallaColaTurnos()
        {
            ConsoleHelper.Cabecera("COLA DE TURNOS EN ESPERA");
            var cola = _turnos.ObtenerColaCompleta();

            if (!cola.Any())
            {
                ConsoleHelper.Info("No hay pacientes en espera.");
                ConsoleHelper.EsperarTecla();
                return;
            }

            Console.WriteLine($"\n  {"#",-4} {"Turno",-8} {"Prioridad",-14} {"Paciente",-25} {"Espera",-10} {"Registro"}");
            ConsoleHelper.Separador();

            int pos = 1;
            foreach (var (turno, paciente) in cola)
            {
                Console.ForegroundColor = turno.Prioridad switch
                {
                    Prioridad.URGENTE     => ConsoleColor.Red,
                    Prioridad.PRIORITARIA => ConsoleColor.Yellow,
                    _                     => ConsoleColor.Green
                };
                Console.WriteLine(
                    $" {pos++,-4} {turno.Numero,-8} {turno.Prioridad,-14} " +
                    $"{(paciente?.NombreCompleto ?? "N/D"),-25} " +
                    $"{turno.TiempoEsperaEstimadoMinutos + " min",-10} " +
                    $"{turno.FechaAsignacion:dd/MM/yyyy HH:mm}");
                Console.ResetColor();
            }

            Console.WriteLine($"\n  Total: {cola.Count} paciente(s)");
            ConsoleHelper.EsperarTecla();
        }

        // ─── 3. INICIAR ATENCIÓN ──────────────────────────────────────────

        private void PantallaIniciarAtencion()
        {
            ConsoleHelper.Cabecera("LLAMAR AL SIGUIENTE PACIENTE");

            if (_turnos.ContarEnEspera() == 0)
            {
                ConsoleHelper.Info("No hay pacientes en cola.");
                ConsoleHelper.EsperarTecla();
                return;
            }

            var (turno, paciente) = _atenciones.IniciarAtencion();
            if (turno is null || paciente is null)
            {
                ConsoleHelper.Error("No se pudo llamar al paciente.");
                ConsoleHelper.EsperarTecla();
                return;
            }

            Console.WriteLine();
            ConsoleHelper.ColorLinea("  ═════════════════════════════════════", ConsoleColor.Magenta);
            ConsoleHelper.ColorLinea($"   PASE A CONSULTA                  ", ConsoleColor.Magenta);
            ConsoleHelper.ColorLinea($"   Turno   : {turno.Numero,-28}", ConsoleColor.Magenta);
            ConsoleHelper.ColorLinea($"   Paciente: {paciente.NombreCompleto,-28}", ConsoleColor.Magenta);
            ConsoleHelper.ColorLinea($"   Prioridad: {turno.Prioridad,-27}", ConsoleColor.Magenta);
            ConsoleHelper.ColorLinea("  ═════════════════════════════════════", ConsoleColor.Magenta);

            Console.WriteLine($"\n  Síntomas  : {string.Join(", ", paciente.Sintomas)}");
            if (paciente.Temperatura.HasValue)
                Console.WriteLine($"  Temp      : {paciente.Temperatura}°C");
            if (paciente.FrecuenciaCardiaca.HasValue)
                Console.WriteLine($"  FC        : {paciente.FrecuenciaCardiaca} BPM");
            if (paciente.SaturacionOxigeno.HasValue)
                Console.WriteLine($"  SpO2      : {paciente.SaturacionOxigeno}%");
            Console.WriteLine($"\n  Triage    : {paciente.JustificacionTriage}");

            ConsoleHelper.Info($"ID de turno: {turno.IdTurno[..8]}... (guárdelo para registrar el resultado)");
            ConsoleHelper.EsperarTecla();
        }

        // ─── 4. REGISTRAR RESULTADO ───────────────────────────────────────

        private void PantallaRegistrarResultado()
        {
            ConsoleHelper.Cabecera("REGISTRAR RESULTADO DE CONSULTA");

            var enAtencion = _turnos.ObtenerTodosLosTurnos()
                .Where(t => t.Estado == EstadoTurno.EN_ATENCION).ToList();

            if (!enAtencion.Any())
            {
                ConsoleHelper.Advertencia("No hay turnos en atención. Use la opción 3 primero.");
                ConsoleHelper.EsperarTecla();
                return;
            }

            Console.WriteLine("\n  Turnos en atención:");
            foreach (var t in enAtencion)
            {
                var p = _db.ObtenerPacientePorId(t.IdPaciente);
                Console.WriteLine($"  [{t.Numero}] {p?.NombreCompleto ?? "N/D"} → ID: {t.IdTurno[..8]}...");
            }

            var idParcial = ConsoleHelper.LeerTextoObligatorio("\n  Ingrese los primeros 8 caracteres del ID del turno");
            var turnoActivo = enAtencion.FirstOrDefault(t =>
                t.IdTurno.StartsWith(idParcial, StringComparison.OrdinalIgnoreCase));

            if (turnoActivo is null)
            {
                ConsoleHelper.Error("Turno no encontrado.");
                ConsoleHelper.EsperarTecla();
                return;
            }

            ConsoleHelper.SubCabecera("DATOS DE LA CONSULTA");
            var diagnostico     = ConsoleHelper.LeerTextoObligatorio("Diagnóstico presuntivo");
            var tratamiento     = ConsoleHelper.LeerTextoObligatorio("Tratamiento indicado");
            var medicamentos    = ConsoleHelper.LeerMedicamentos();
            var hospitalizacion = ConsoleHelper.Confirmar("¿Requiere hospitalización?");
            var remision        = ConsoleHelper.Confirmar("¿Requiere remisión?");
            var especialidad    = remision
                ? ConsoleHelper.LeerTextoObligatorio("Especialidad de remisión")
                : string.Empty;
            var observaciones   = ConsoleHelper.LeerTextoOpcional("Observaciones");

            var atencion = _atenciones.RegistrarResultado(
                turnoActivo.IdTurno, diagnostico, tratamiento,
                hospitalizacion, remision, especialidad,
                observaciones, medicamentos);

            if (atencion is not null)
            {
                ConsoleHelper.Exito($"Consulta registrada. ID: {atencion.IdAtencion}");
                Console.WriteLine($"  Duración simulada: {atencion.DuracionMinutos} min");
            }

            ConsoleHelper.EsperarTecla();
        }

        // ─── 5. CANCELAR TURNO ────────────────────────────────────────────

        private void PantallaCancelarTurno()
        {
            ConsoleHelper.Cabecera("CANCELAR TURNO");
            var numero = ConsoleHelper.LeerTextoObligatorio("Número de turno (ej: G-003)");
            var turno  = _turnos.ObtenerTodosLosTurnos()
                .FirstOrDefault(t => t.Numero.Equals(numero, StringComparison.OrdinalIgnoreCase));

            if (turno is null)
            { ConsoleHelper.Error("Turno no encontrado."); }
            else if (turno.Estado != EstadoTurno.EN_ESPERA)
            { ConsoleHelper.Advertencia($"Estado '{turno.Estado}': no se puede cancelar."); }
            else if (ConsoleHelper.Confirmar($"¿Cancelar turno {numero}?"))
            {
                _turnos.CancelarTurno(turno.IdTurno);
                ConsoleHelper.Exito($"Turno {numero} cancelado.");
            }

            ConsoleHelper.EsperarTecla();
        }

        // ─── 6. BUSCAR PACIENTE ───────────────────────────────────────────

        private void PantallaBuscarPaciente()
        {
            ConsoleHelper.Cabecera(" BUSCAR PACIENTE");
            var documento = ConsoleHelper.LeerTextoObligatorio("Número de documento");
            var paciente  = _db.ObtenerPacientePorDocumento(documento);

            if (paciente is null)
            {
                ConsoleHelper.Error("No se encontró el paciente.");
                ConsoleHelper.EsperarTecla();
                return;
            }

            var turno    = _db.ObtenerTurnoPorPaciente(paciente.Id);
            var atencion = _atenciones.ObtenerUltimaAtencion(paciente.Id);

            ConsoleHelper.Separador();
            Console.WriteLine($"  Nombre    : {paciente.NombreCompleto}");
            Console.WriteLine($"  Documento : {paciente.Documento}");
            Console.WriteLine($"  Edad      : {paciente.Edad} años");
            Console.WriteLine($"  Teléfono  : {paciente.Telefono}");
            Console.WriteLine($"  Síntomas  : {string.Join(", ", paciente.Sintomas)}");
            Console.WriteLine($"  Prioridad : {paciente.Prioridad}");
            Console.WriteLine($"  Triage    : {paciente.JustificacionTriage}");

            if (turno is not null)
            {
                ConsoleHelper.Separador();
                Console.WriteLine($"  Turno     : {turno.Numero} — {turno.EtiquetaEstado}");
                Console.WriteLine($"  Asignado  : {turno.FechaAsignacion:dd/MM/yyyy HH:mm}");
            }

            if (atencion is not null)
            {
                ConsoleHelper.Separador();
                Console.WriteLine($"  Diagnóst. : {atencion.DiagnosticoPresuntivo}");
                Console.WriteLine($"  Tratam.   : {atencion.TratamientoIndicado}");
                Console.WriteLine($"  Hospital. : {(atencion.RequiereHospitalizacion ? "Sí" : "No")}");
                Console.WriteLine($"  Remisión  : {(atencion.RequiereRemision ? $"Sí → {atencion.EspecialidadRemision}" : "No")}");
            }

            ConsoleHelper.Separador();
            ConsoleHelper.EsperarTecla();
        }

        // ─── 7. REPORTE ───────────────────────────────────────────────────

        private void PantallaReporte()
        {
            var opcion = ConsoleHelper.MostrarMenu("TIPO DE REPORTE", new List<string>
            {
                "Reporte del día de hoy",
                "Reporte de todos los registros",
                "Volver"
            });

            if (opcion == 3) return;

            var reporte = opcion == 1
                ? _reportes.GenerarReporte(DateTime.Today, DateTime.Now)
                : _reportes.GenerarReporte(DateTime.MinValue, DateTime.Now);

            _export.ImprimirReporte(reporte);

            if (ConsoleHelper.Confirmar("¿Exportar este reporte a JSON?"))
                ConsoleHelper.Exito($"Exportado: {Path.GetFullPath(_export.ExportarReporte(reporte))}");

            ConsoleHelper.EsperarTecla();
        }

        // ─── 8. EXPORTAR ──────────────────────────────────────────────────

        private void PantallaExportar()
        {
            var opcion = ConsoleHelper.MostrarMenu("EXPORTAR DATOS A JSON", new List<string>
            {
                "Exportar todos los pacientes",
                "Exportar todos los turnos",
                "Exportar todas las atenciones",
                "Exportar TODO",
                "Volver"
            });

            switch (opcion)
            {
                case 1: ConsoleHelper.Exito($"{Path.GetFullPath(_export.ExportarPacientes())}");  break;
                case 2: ConsoleHelper.Exito($"{Path.GetFullPath(_export.ExportarTurnos())}");     break;
                case 3: ConsoleHelper.Exito($"{Path.GetFullPath(_export.ExportarAtenciones())}"); break;
                case 4:
                    ConsoleHelper.Exito($"Pacientes : {Path.GetFullPath(_export.ExportarPacientes())}");
                    ConsoleHelper.Exito($"Turnos    : {Path.GetFullPath(_export.ExportarTurnos())}");
                    ConsoleHelper.Exito($"Atenciones: {Path.GetFullPath(_export.ExportarAtenciones())}");
                    break;
            }

            ConsoleHelper.EsperarTecla();
        }

        // ─── Confirmar salida ─────────────────────────────────────────────

        private bool ConfirmarSalida()
        {
            var en = _turnos.ContarEnEspera();
            if (en > 0) ConsoleHelper.Advertencia($"Hay {en} paciente(s) en espera.");
            return ConsoleHelper.Confirmar("¿Confirma salir del sistema?");
        }
    }
}