using OddEvenSort.ConsoleBenchmark.Benchmarks;
using OddEvenSort.Core.Data;
using OddEvenSort.Core.Models;

namespace OddEvenSort.ConsoleBenchmark.UI;

/// <summary>
/// Menú interactivo de consola para ejecutar benchmarks de Odd-Even Sort.
/// </summary>
internal static class ConsoleMenu
{
    public static void Run()
    {
        while (true)
        {
            PrintBanner();
            Console.WriteLine("  [1] Benchmark Completo por Escenarios (100, 1,000, 10,000, 50,000)");
            Console.WriteLine("  [2] Benchmark Extendido hasta 100,000 elementos");
            Console.WriteLine("  [3] Benchmark Multi-Tipo (int, double, decimal, char, string) Asc/Desc");
            Console.WriteLine("  [4] Prueba Personalizada (Tipo, Tamaño, Escenario y Dirección)");
            Console.WriteLine("  [5] Ejecutar Suite Completa Automática (Opciones 1 + 3)");
            Console.WriteLine("  [0] Salir");
            Console.WriteLine();
            Console.Write("Selecciona una opción: ");

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    BenchmarkRunner.RunScenarioMatrixBenchmark(BenchmarkRunner.StandardSizes, includeReferenceComparison: true);
                    Pause();
                    break;
                case "2":
                    BenchmarkRunner.RunScenarioMatrixBenchmark(BenchmarkRunner.ExtendedSizes, includeReferenceComparison: true);
                    Pause();
                    break;
                case "3":
                    BenchmarkRunner.RunMultiTypeBenchmark(5_000);
                    Pause();
                    break;
                case "4":
                    RunCustomBenchmark();
                    Pause();
                    break;
                case "5":
                    BenchmarkRunner.RunScenarioMatrixBenchmark(BenchmarkRunner.StandardSizes, includeReferenceComparison: true);
                    BenchmarkRunner.RunMultiTypeBenchmark(5_000);
                    Pause();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.\n");
                    break;
            }
        }
    }

    private static void PrintBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("====================================================================================");
        Console.WriteLine("  BENCHMARK DE RENDIMIENTO - ODD-EVEN SORT (BRICK SORT / PAR-IMPAR) en .NET 10");
        Console.WriteLine("  TecNM Campus Monclova | Ing. en Informática | Estructura de Datos");
        Console.WriteLine("====================================================================================");
        Console.ResetColor();
    }

    private static void RunCustomBenchmark()
    {
        Console.WriteLine("Tipos: [1] int  [2] double  [3] decimal  [4] char  [5] string");
        Console.Write("Elige tipo: ");
        string? typeInput = Console.ReadLine()?.Trim();

        Console.Write("Cantidad de elementos (ej. 5000): ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count < 1)
        {
            Console.WriteLine("Cantidad inválida.");
            return;
        }

        Console.WriteLine("Escenario: [1] Aleatorio  [2] Ordenado  [3] Invertido  [4] Casi Ordenado");
        Console.Write("Elige escenario: ");
        DataScenario scenario = Console.ReadLine()?.Trim() switch
        {
            "2" => DataScenario.Sorted,
            "3" => DataScenario.Reversed,
            "4" => DataScenario.NearlySorted,
            _ => DataScenario.Random
        };

        Console.Write("Dirección: [1] Ascendente  [2] Descendente: ");
        SortDirection direction = Console.ReadLine()?.Trim() == "2"
            ? SortDirection.Descending
            : SortDirection.Ascending;

        Console.WriteLine();
        switch (typeInput)
        {
            case "2":
                BenchmarkRunner.RunTypedRow("double", direction, DatasetGenerator.GenerateDoubles(count, scenario));
                break;
            case "3":
                BenchmarkRunner.RunTypedRow("decimal", direction, DatasetGenerator.GenerateDecimals(count, scenario));
                break;
            case "4":
                BenchmarkRunner.RunTypedRow("char", direction, DatasetGenerator.GenerateChars(count, scenario));
                break;
            case "5":
                BenchmarkRunner.RunTypedRow("string", direction, DatasetGenerator.GenerateStrings(count, scenario));
                break;
            default:
                BenchmarkRunner.RunTypedRow("int", direction, DatasetGenerator.GenerateInts(count, scenario));
                break;
        }
        Console.WriteLine();
    }

    private static void Pause()
    {
        Console.WriteLine("Presiona ENTER para volver al menú...");
        Console.ReadLine();
    }
}
