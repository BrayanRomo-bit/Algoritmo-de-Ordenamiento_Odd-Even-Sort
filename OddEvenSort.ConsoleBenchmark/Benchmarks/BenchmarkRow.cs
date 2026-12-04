using OddEvenSort.Core.Models;

namespace OddEvenSort.ConsoleBenchmark.Benchmarks;

/// <summary>
/// Resultado individual de una prueba de rendimiento en consola.
/// </summary>
internal sealed record BenchmarkRow(
    int Size,
    DataScenario Scenario,
    SortMetrics Metrics,
    double ReferenceMilliseconds);
