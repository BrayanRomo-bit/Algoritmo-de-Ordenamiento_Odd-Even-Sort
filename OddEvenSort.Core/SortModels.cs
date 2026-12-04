namespace OddEvenSort.Core;

/// <summary>
/// Dirección de ordenamiento soportada por el algoritmo.
/// </summary>
public enum SortDirection
{
    Ascending,
    Descending
}

/// <summary>
/// Escenario de distribución inicial de datos para pruebas y benchmarks.
/// </summary>
public enum DataScenario
{
    Random,
    Sorted,
    Reversed,
    NearlySorted
}

/// <summary>
/// Tipos de datos soportados de forma nativa en las interfaces del proyecto.
/// </summary>
public enum SupportedDataType
{
    Int32,
    Double,
    Decimal,
    Char,
    String
}

/// <summary>
/// Representa un paso elemental de comparación (e intercambio opcional) durante la traza visual.
/// </summary>
public sealed record SortStep(
    int CycleNumber,
    string PhaseName,
    int IndexA,
    int IndexB,
    string ValueA,
    string ValueB,
    bool Swapped,
    string ArraySnapshot,
    string[] ElementsBefore,
    double[] NormalizedBefore,
    string[] ElementsAfter,
    double[] NormalizedAfter,
    long CumulativeComparisons,
    long CumulativeSwaps);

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
