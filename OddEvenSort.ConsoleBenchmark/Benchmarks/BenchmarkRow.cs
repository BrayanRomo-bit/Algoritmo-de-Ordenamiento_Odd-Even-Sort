using OddEvenSort.Core.Models;

namespace OddEvenSort.ConsoleBenchmark.Benchmarks;

internal sealed record BenchmarkRow(
    int Size,
    DataScenario Scenario,
    SortMetrics Metrics,
    double ReferenceMilliseconds);
