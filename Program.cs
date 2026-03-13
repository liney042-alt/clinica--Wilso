using SistemaTriage.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = " Sistema de Turnos y Triage — IPS";

try
{
    var menu = new MenuPrincipal();
    menu.Ejecutar();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n  ERROR CRÍTICO: {ex.Message}");
    Console.WriteLine($"  {ex.StackTrace}");
    Console.ResetColor();
    Console.ReadLine();
}