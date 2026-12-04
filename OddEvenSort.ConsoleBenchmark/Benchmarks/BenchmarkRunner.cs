using System.Diagnostics;
using OddEvenSort.Core.Algorithms;
using OddEvenSort.Core.Data;
using OddEvenSort.Core.Models;

namespace OddEvenSort.ConsoleBenchmark.Benchmarks;

/// <summary>
/// Ejecuta las matrices de pruebas de estrés y correlación Big O para Odd-Even Sort.
/// </summary>
internal static class BenchmarkRunner
{
    public static readonly int[] StandardSizes = [100, 1_000, 10_000, 50_000];
    public static readonly int[] ExtendedSizes = [100, 1_000, 10_000, 50_000, 100_000];

    public static void WarmUpJit()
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

    public static void RunScenarioMatrixBenchmark(int[] sizes, bool includeReferenceComparison)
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

        var summaryRows = new List<BenchmarkRow>();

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

                summaryRows.Add(new BenchmarkRow(size, scenario, metrics, refMs));

                Console.WriteLine(
                    $"{size,-9:N0} | {TranslateScenario(scenario),-13} | {metrics.ElapsedMilliseconds,12:F3} | {metrics.ElapsedTicks,11:N0} | {metrics.Comparisons,15:N0} | {metrics.Swaps,15:N0} | {metrics.FullCycles,8:N0} | {refMs,9:F3} | {(valid ? "SI" : "NO"),3}");
            }
            Console.WriteLine(new string('-', 114));
        }

        PrintTheoreticalCorrelation(summaryRows);
    }

    public static void RunMultiTypeBenchmark(int sampleSize)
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

    public static void RunTypedRow<T>(string typeLabel, SortDirection direction, T[] original)
        where T : IComparable<T>
    {
        T[] copy = (T[])original.Clone();
        SortMetrics m = OddEvenSorter.Sort(copy, direction);
        bool valid = OddEvenSorter.ValidateAgainstReference(original, copy, direction);

        string dirText = direction == SortDirection.Ascending ? "Ascendente" : "Descendente";
        Console.WriteLine(
            $"{typeLabel,-10} | {dirText,-11} | {m.ElapsedMilliseconds,12:F3} | {m.ElapsedTicks,11:N0} | {m.Comparisons,15:N0} | {m.Swaps,15:N0} | {m.Passes,9:N0} | {(valid ? "SI" : "NO"),8}");
    }

    private static void PrintTheoreticalCorrelation(List<BenchmarkRow> rows)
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

        foreach (BenchmarkRow row in rows)
        {
            double n = row.Size;
            double maxSwaps = n * (n - 1) / 2.0;
            double ratioN = row.Metrics.Comparisons / n;
            double ratioN2 = row.Metrics.Comparisons / (n * n);
            double ratioSwaps = maxSwaps > 0 ? row.Metrics.Swaps / maxSwaps : 0;

            Console.WriteLine(
                $"{row.Size,-9:N0} | {TranslateScenario(row.Scenario),-13} | {ratioN,12:F3} | {ratioN2,12:F4} | {ratioSwaps,20:F4}");
        }
        Console.WriteLine(new string('-', 88));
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
}
