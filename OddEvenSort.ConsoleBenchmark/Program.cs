using System.Diagnostics;
using System.Globalization;
using System.Text;
using OddEvenSort.Core;

namespace OddEvenSort.ConsoleBenchmark;

internal static class Program
{
    private static readonly int[] StandardSizes = [100, 1_000, 10_000, 50_000];
    private static readonly int[] ExtendedSizes = [100, 1_000, 10_000, 50_000, 100_000];

    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        WarmUpJit();

        if (args.Contains("--auto", StringComparer.OrdinalIgnoreCase))
        {
            RunScenarioMatrixBenchmark(StandardSizes, includeReferenceComparison: true);
            RunMultiTypeBenchmark(5_000);
            return;
        }

        if (args.Contains("--full", StringComparer.OrdinalIgnoreCase))
        {
            RunScenarioMatrixBenchmark(ExtendedSizes, includeReferenceComparison: true);
            RunMultiTypeBenchmark(5_000);
            return;
        }

        if (args.Contains("--quick", StringComparer.OrdinalIgnoreCase))
        {
            RunScenarioMatrixBenchmark([100, 1_000, 5_000], includeReferenceComparison: true);
            RunMultiTypeBenchmark(1_000);
            return;
        }

        RunInteractiveMenu();
    }

    private static void RunInteractiveMenu()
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
                    RunScenarioMatrixBenchmark(StandardSizes, includeReferenceComparison: true);
                    Pause();
                    break;
                case "2":
                    RunScenarioMatrixBenchmark(ExtendedSizes, includeReferenceComparison: true);
                    Pause();
                    break;
                case "3":
                    RunMultiTypeBenchmark(5_000);
                    Pause();
                    break;
                case "4":
                    RunCustomBenchmark();
                    Pause();
                    break;
                case "5":
                    RunScenarioMatrixBenchmark(StandardSizes, includeReferenceComparison: true);
                    RunMultiTypeBenchmark(5_000);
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

    private static void WarmUpJit()
    {
        for (int round = 0; round < 3; round++)
        {
            int[] warmup = DatasetGenerator.GenerateInts(400, DataScenario.Random, seed: 1);
            OddEvenSorter.Sort(warmup, SortDirection.Ascending);
            OddEvenSorter.Sort(warmup, SortDirection.Descending);

            double[] warmupD = DatasetGenerator.GenerateDoubles(200, DataScenario.Random, seed: 1);
            OddEvenSorter.Sort(warmupD);

            decimal[] warmupDec = DatasetGenerator.GenerateDecimals(200, DataScenario.Random, seed: 1);
            OddEvenSorter.Sort(warmupDec);

            char[] warmupC = DatasetGenerator.GenerateChars(200, DataScenario.Random, seed: 1);
            OddEvenSorter.Sort(warmupC);

            string[] warmupS = DatasetGenerator.GenerateStrings(200, DataScenario.Random, seed: 1);
            OddEvenSorter.Sort(warmupS);
        }
    }

    private static void RunScenarioMatrixBenchmark(int[] sizes, bool includeReferenceComparison)
    {
        DataScenario[] scenarios =
        [
            DataScenario.Sorted,
            DataScenario.NearlySorted,
            DataScenario.Random,
            DataScenario.Reversed
        ];

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(">>> BENCHMARK POR TAMAÑO DE MUESTRA Y ESCENARIO (Tipo: int, Dirección: Ascendente)");
        Console.ResetColor();
        Console.WriteLine(new string('-', 114));
        Console.WriteLine(
            $"{"N",-9} | {"Escenario",-13} | {"Tiempo (ms)",12} | {"Ticks",11} | {"Comparaciones",15} | {"Intercambios",15} | {"Ciclos",8} | {"Ref(ms)",9} | {"OK",3}");
        Console.WriteLine(new string('-', 114));

        var summaryRows = new List<(int Size, DataScenario Scenario, SortMetrics Metrics, double RefMs)>();

        foreach (int size in sizes)
        {
            foreach (DataScenario scenario in scenarios)
            {
                int[] original = DatasetGenerator.GenerateInts(size, scenario, seed: 42 + size);
                int[] data = (int[])original.Clone();

                SortMetrics metrics = OddEvenSorter.Sort(data, SortDirection.Ascending);
                bool valid = OddEvenSorter.ValidateAgainstReference(original, data, SortDirection.Ascending);

                double refMs = 0;
                if (includeReferenceComparison)
                {
                    int[] refCopy = (int[])original.Clone();
                    Stopwatch refSw = Stopwatch.StartNew();
                    Array.Sort(refCopy);
                    refSw.Stop();
                    refMs = refSw.Elapsed.TotalMilliseconds;
                }

                summaryRows.Add((size, scenario, metrics, refMs));

                Console.WriteLine(
                    $"{size,-9:N0} | {TranslateScenario(scenario),-13} | {metrics.ElapsedMilliseconds,12:F3} | {metrics.ElapsedTicks,11:N0} | {metrics.Comparisons,15:N0} | {metrics.Swaps,15:N0} | {metrics.FullCycles,8:N0} | {refMs,9:F3} | {(valid ? "SI" : "NO"),3}");
            }
            Console.WriteLine(new string('-', 114));
        }

        PrintTheoreticalCorrelation(summaryRows);
    }

    private static void PrintTheoreticalCorrelation(
        List<(int Size, DataScenario Scenario, SortMetrics Metrics, double RefMs)> rows)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(">>> CORRELACIÓN TEÓRICA (NOTACIÓN BIG O) VS MEDICIÓN REAL");
        Console.ResetColor();
        Console.WriteLine("  * Mejor caso (Ordenado):   Omega(n)   -> Comp / n debe acercarse a ~1.0 y Swaps = 0.");
        Console.WriteLine("  * Caso promedio (Aleatorio): Theta(n^2) -> Comp / n^2 ~ 0.25-0.50.");
        Console.WriteLine("  * Peor caso (Invertido):   O(n^2)     -> Comp / n^2 ~ 0.50 y Swaps = n*(n-1)/2.");
        Console.WriteLine(new string('-', 88));
        Console.WriteLine($"{"N",-9} | {"Escenario",-13} | {"Comp / n",12} | {"Comp / n^2",12} | {"Swaps / (n*(n-1)/2)",20}");
        Console.WriteLine(new string('-', 88));

        foreach (var (size, scenario, m, _) in rows)
        {
            double n = size;
            double maxSwaps = n * (n - 1) / 2.0;
            double ratioN = m.Comparisons / n;
            double ratioN2 = m.Comparisons / (n * n);
            double ratioSwaps = maxSwaps > 0 ? m.Swaps / maxSwaps : 0;

            Console.WriteLine(
                $"{size,-9:N0} | {TranslateScenario(scenario),-13} | {ratioN,12:F3} | {ratioN2,12:F4} | {ratioSwaps,20:F4}");
        }
        Console.WriteLine(new string('-', 88));
        Console.WriteLine();
    }

    private static void RunMultiTypeBenchmark(int sampleSize)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($">>> BENCHMARK MULTI-TIPO GENÉRICO (N = {sampleSize:N0}, Escenario: Aleatorio)");
        Console.ResetColor();
        Console.WriteLine(new string('-', 104));
        Console.WriteLine(
            $"{"Tipo",-10} | {"Dirección",-11} | {"Tiempo (ms)",12} | {"Ticks",11} | {"Comparaciones",15} | {"Intercambios",15} | {"Pasadas",9} | {"Validado",8}");
        Console.WriteLine(new string('-', 104));

        SortDirection[] directions = [SortDirection.Ascending, SortDirection.Descending];

        foreach (SortDirection dir in directions)
        {
            RunTypedRow("int", dir, DatasetGenerator.GenerateInts(sampleSize, DataScenario.Random, 100));
            RunTypedRow("double", dir, DatasetGenerator.GenerateDoubles(sampleSize, DataScenario.Random, 200));
            RunTypedRow("decimal", dir, DatasetGenerator.GenerateDecimals(sampleSize, DataScenario.Random, 300));
            RunTypedRow("char", dir, DatasetGenerator.GenerateChars(sampleSize, DataScenario.Random, 400));
            RunTypedRow("string", dir, DatasetGenerator.GenerateStrings(sampleSize, DataScenario.Random, 500));
        }

        Console.WriteLine(new string('-', 104));
        Console.WriteLine();
    }

    private static void RunTypedRow<T>(string typeLabel, SortDirection direction, T[] original)
        where T : IComparable<T>
    {
        T[] copy = (T[])original.Clone();
        SortMetrics m = OddEvenSorter.Sort(copy, direction);
        bool valid = OddEvenSorter.ValidateAgainstReference(original, copy, direction);

        string dirText = direction == SortDirection.Ascending ? "Ascendente" : "Descendente";
        Console.WriteLine(
            $"{typeLabel,-10} | {dirText,-11} | {m.ElapsedMilliseconds,12:F3} | {m.ElapsedTicks,11:N0} | {m.Comparisons,15:N0} | {m.Swaps,15:N0} | {m.Passes,9:N0} | {(valid ? "SI" : "NO"),8}");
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
                RunTypedRow("double", direction, DatasetGenerator.GenerateDoubles(count, scenario));
                break;
            case "3":
                RunTypedRow("decimal", direction, DatasetGenerator.GenerateDecimals(count, scenario));
                break;
            case "4":
                RunTypedRow("char", direction, DatasetGenerator.GenerateChars(count, scenario));
                break;
            case "5":
                RunTypedRow("string", direction, DatasetGenerator.GenerateStrings(count, scenario));
                break;
            default:
                RunTypedRow("int", direction, DatasetGenerator.GenerateInts(count, scenario));
                break;
        }
        Console.WriteLine();
    }

    private static string TranslateScenario(DataScenario scenario) => scenario switch
    {
        DataScenario.Random => "Aleatorio",
        DataScenario.Sorted => "Ordenado",
        DataScenario.Reversed => "Invertido",
        DataScenario.NearlySorted => "Casi Ordenado",
        _ => scenario.ToString()
    };

    private static void Pause()
    {
        Console.WriteLine("Presiona ENTER para volver al menú...");
        Console.ReadLine();
    }
}
