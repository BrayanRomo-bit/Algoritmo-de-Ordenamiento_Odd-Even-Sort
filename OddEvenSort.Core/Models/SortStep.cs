namespace OddEvenSort.Core.Models;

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
