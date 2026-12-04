namespace OddEvenSort.Core.Models;

/// <summary>
/// Representa un paso elemental de comparación (e intercambio opcional) durante la demostración visual.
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
