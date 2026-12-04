namespace OddEvenSort.Core.Models;

/// <summary>
/// Métricas exactas recolectadas durante una ejecución de Odd-Even Sort.
/// </summary>
public sealed class SortMetrics
{
    public int ElementCount { get; init; }
    public SortDirection Direction { get; init; }
    public long Comparisons { get; internal set; }
    public long Swaps { get; internal set; }
    public long Passes { get; internal set; }
    public long FullCycles { get; internal set; }
    public double ElapsedMilliseconds { get; internal set; }
    public long ElapsedTicks { get; internal set; }
    public bool IsValidated { get; internal set; }
    public string[] InitialElements { get; internal set; } = Array.Empty<string>();
    public double[] InitialNormalizedValues { get; internal set; } = Array.Empty<double>();
    public IReadOnlyList<SortStep> Steps { get; internal set; } = Array.Empty<SortStep>();
}
