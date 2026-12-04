using System.Globalization;
using System.Text;
using OddEvenSort.ConsoleBenchmark.Benchmarks;
using OddEvenSort.ConsoleBenchmark.UI;

namespace OddEvenSort.ConsoleBenchmark;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        BenchmarkRunner.WarmUpJit();

        if (args.Contains("--auto", StringComparer.OrdinalIgnoreCase))
        {
            BenchmarkRunner.RunScenarioMatrixBenchmark(BenchmarkRunner.StandardSizes, includeReferenceComparison: true);
            BenchmarkRunner.RunMultiTypeBenchmark(5_000);
            return;
        }

        if (args.Contains("--full", StringComparer.OrdinalIgnoreCase))
        {
            BenchmarkRunner.RunScenarioMatrixBenchmark(BenchmarkRunner.ExtendedSizes, includeReferenceComparison: true);
            BenchmarkRunner.RunMultiTypeBenchmark(5_000);
            return;
        }

        if (args.Contains("--quick", StringComparer.OrdinalIgnoreCase))
        {
            BenchmarkRunner.RunScenarioMatrixBenchmark([100, 1_000, 5_000], includeReferenceComparison: true);
            BenchmarkRunner.RunMultiTypeBenchmark(1_000);
            return;
        }

        ConsoleMenu.Run();
    }
}
