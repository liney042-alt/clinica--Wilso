namespace SistemaTriage.UI
{
    /// <summary>
    /// Utilidades de UI para consola: colores, validación de entrada,
    /// menús numerados y lectura segura de datos.
    /// </summary>
    public static class ConsoleHelper
    {
        private const int ANCHO = 60;

        // ─── Cabeceras ────────────────────────────────────────────────────

        public static void Cabecera(string titulo, ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.WriteLine();
            Console.ForegroundColor = color;
            Console.WriteLine(new string('═', ANCHO));
            Console.WriteLine($"  {titulo.ToUpper()}");
            Console.WriteLine(new string('═', ANCHO));
            Console.ResetColor();
        }

        public static void SubCabecera(string titulo)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  ── {titulo} ──");
            Console.ResetColor();
        }

        public static void Separador() =>
            Console.WriteLine(new string('─', ANCHO));

        // ─── Mensajes ─────────────────────────────────────────────────────

        public static void Exito(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  {msg}");
            Console.ResetColor();
        }

        public static void Error(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  {msg}");
            Console.ResetColor();
        }

        public static void Advertencia(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n    {msg}");
            Console.ResetColor();
        }

        public static void Info(string msg)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  ℹ {msg}");
            Console.ResetColor();
        }

        public static void ColorLinea(string msg, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        // ─── Lectura con validación ───────────────────────────────────────

        public static string LeerTextoObligatorio(string etiqueta)
        {
            while (true)
            {
                Console.Write($"  {etiqueta}: ");
                var valor = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(valor)) return valor;
                Advertencia("Este campo es obligatorio.");
            }
        }

        public static string LeerTextoOpcional(string etiqueta)
        {
            Console.Write($"  {etiqueta} (opcional): ");
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        public static int LeerEntero(string etiqueta, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write($"  {etiqueta}: ");
                if (int.TryParse(Console.ReadLine()?.Trim(), out int valor)
                    && valor >= min && valor <= max)
                    return valor;
                Advertencia($"Ingrese un número entre {min} y {max}.");
            }
        }

        public static int? LeerEnteroOpcional(string etiqueta, int min, int max)
        {
            Console.Write($"  {etiqueta} (opcional, Enter para omitir): ");
            var texto = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(texto)) return null;
            if (int.TryParse(texto, out int val) && val >= min && val <= max) return val;
            Advertencia("Valor inválido. Se omite el campo.");
            return null;
        }

        public static double? LeerDecimalOpcional(string etiqueta, double min, double max)
        {
            Console.Write($"  {etiqueta} (opcional, Enter para omitir): ");
            var texto = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(texto)) return null;
            if (double.TryParse(texto, out double val) && val >= min && val <= max) return val;
            Advertencia("Valor inválido. Se omite el campo.");
            return null;
        }

        public static bool Confirmar(string pregunta)
        {
            Console.Write($"  {pregunta} (S/N): ");
            var r = Console.ReadLine()?.Trim().ToUpper();
            return r == "S" || r == "SI" || r == "SÍ";
        }

        public static int MostrarMenu(string titulo, List<string> opciones)
        {
            Cabecera(titulo);
            for (int i = 0; i < opciones.Count; i++)
                Console.WriteLine($"  [{i + 1}] {opciones[i]}");
            Console.WriteLine();
            return LeerEntero("Seleccione una opción", 1, opciones.Count);
        }

        public static List<string> LeerSintomas()
        {
            Console.WriteLine("  Ingrese los síntomas separados por coma.");
            Console.WriteLine("  Ejemplo: fiebre, dolor de cabeza, tos");
            Console.Write("  Síntomas: ");
            return (Console.ReadLine() ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLower())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();
        }

        public static List<string> LeerMedicamentos()
        {
            Console.WriteLine("  Medicamentos formulados separados por coma (Enter para ninguno):");
            Console.Write("  Medicamentos: ");
            return (Console.ReadLine() ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();
        }

        public static void EsperarTecla(string msg = "Presione Enter para continuar...")
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  {msg}");
            Console.ResetColor();
            Console.ReadLine();
        }

        public static void BannerSistema()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(@"
  ══════════════════════════════════════════════════════
    SISTEMA DE TURNOS Y TRIAGE — IPS / CONSULTORIO
         Gestión de Atención por Prioridad               
  ══════════════════════════════════════════════════════
            ");
            Console.ResetColor();
        }
    }
}