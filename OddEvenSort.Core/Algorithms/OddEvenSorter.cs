using System.Diagnostics;
using System.Globalization;
using OddEvenSort.Core.Models;

namespace OddEvenSort.Core.Algorithms;

/// <summary>
/// Implementación propia desde cero del algoritmo Odd-Even Sort (Brick Sort / Par-Impar)
/// con soporte genérico, direccionalidad e instrumentación exacta de métricas.
/// </summary>
public static class OddEvenSorter
{
    public const int MaxStepCaptureElements = 30;

    /// <summary>
    /// Ordena un arreglo genérico cuyo tipo implementa <see cref="IComparable{T}"/>.
    /// </summary>
    public static SortMetrics Sort<T>(
        T[] array,
        SortDirection direction = SortDirection.Ascending,
        bool captureSteps = false) where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(array);

        if (!captureSteps)
        {
            return SortComparableFast(array, direction);
        }

        return SortCore(
            array,
            static (a, b) => CompareNullable(a, b),
            direction,
            captureSteps);
    }

    private static SortMetrics SortComparableFast<T>(T[] array, SortDirection direction)
        where T : IComparable<T>
    {
        int n = array.Length;
        long comparisons = 0;
        long swaps = 0;
        long passes = 0;
        long cycles = 0;
        bool ascending = direction == SortDirection.Ascending;

        Stopwatch stopwatch = Stopwatch.StartNew();

        if (n > 1)
        {
            bool isSorted = false;

            while (!isSorted)
            {
                isSorted = true;
                cycles++;

                // Fase Impar: pares (1,2), (3,4), ...
                passes++;
                for (int i = 1; i <= n - 2; i += 2)
                {
                    comparisons++;
                    int cmp = CompareNullable(array[i], array[i + 1]);
                    if (ascending ? cmp > 0 : cmp < 0)
                    {
                        (array[i], array[i + 1]) = (array[i + 1], array[i]);
                        swaps++;
                        isSorted = false;
                    }
                }

                // Fase Par: pares (0,1), (2,3), ...
                passes++;
                for (int i = 0; i <= n - 2; i += 2)
                {
                    comparisons++;
                    int cmp = CompareNullable(array[i], array[i + 1]);
                    if (ascending ? cmp > 0 : cmp < 0)
                    {
                        (array[i], array[i + 1]) = (array[i + 1], array[i]);
                        swaps++;
                        isSorted = false;
                    }
                }
            }
        }

        stopwatch.Stop();

        return new SortMetrics
        {
            ElementCount = n,
            Direction = direction,
            Comparisons = comparisons,
            Swaps = swaps,
            Passes = passes,
            FullCycles = cycles,
            ElapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds,
            ElapsedTicks = stopwatch.ElapsedTicks,
            IsValidated = IsSorted(array, direction)
        };
    }

    /// <summary>
    /// Ordena un arreglo genérico usando un delegado <see cref="Comparison{T}"/>.
    /// </summary>
    public static SortMetrics Sort<T>(
        T[] array,
        Comparison<T> comparison,
        SortDirection direction = SortDirection.Ascending,
        bool captureSteps = false)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentNullException.ThrowIfNull(comparison);

        return SortCore(array, comparison, direction, captureSteps);
    }

    /// <summary>
    /// Ordena un arreglo genérico usando un comparador <see cref="IComparer{T}"/>.
    /// </summary>
    public static SortMetrics Sort<T>(
        T[] array,
        IComparer<T> comparer,
        SortDirection direction = SortDirection.Ascending,
        bool captureSteps = false)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentNullException.ThrowIfNull(comparer);

        return SortCore(array, comparer.Compare, direction, captureSteps);
    }

    /// <summary>
    /// Ordena una colección <see cref="IList{T}"/> in-place usando Odd-Even Sort.
    /// </summary>
    public static SortMetrics Sort<T>(
        IList<T> list,
        SortDirection direction = SortDirection.Ascending) where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(list);

        if (list is T[] arr)
        {
            return Sort(arr, direction);
        }

        int n = list.Count;
        long comparisons = 0;
        long swaps = 0;
        long passes = 0;
        long cycles = 0;

        Stopwatch stopwatch = Stopwatch.StartNew();

        if (n > 1)
        {
            bool isSorted = false;
            while (!isSorted)
            {
                isSorted = true;
                cycles++;

                // Fase Impar: pares (1,2), (3,4), ...
                passes++;
                for (int i = 1; i <= n - 2; i += 2)
                {
                    comparisons++;
                    if (ShouldSwap(CompareNullable(list[i], list[i + 1]), direction))
                    {
                        (list[i], list[i + 1]) = (list[i + 1], list[i]);
                        swaps++;
                        isSorted = false;
                    }
                }

                // Fase Par: pares (0,1), (2,3), ...
                passes++;
                for (int i = 0; i <= n - 2; i += 2)
                {
                    comparisons++;
                    if (ShouldSwap(CompareNullable(list[i], list[i + 1]), direction))
                    {
                        (list[i], list[i + 1]) = (list[i + 1], list[i]);
                        swaps++;
                        isSorted = false;
                    }
                }
            }
        }

        stopwatch.Stop();

        return new SortMetrics
        {
            ElementCount = n,
            Direction = direction,
            Comparisons = comparisons,
            Swaps = swaps,
            Passes = passes,
            FullCycles = cycles,
            ElapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds,
            ElapsedTicks = stopwatch.ElapsedTicks,
            IsValidated = IsSorted(list, direction)
        };
    }

    private static SortMetrics SortCore<T>(
        T[] array,
        Comparison<T> comparison,
        SortDirection direction,
        bool captureSteps)
    {
        int n = array.Length;
        long comparisons = 0;
        long swaps = 0;
        long passes = 0;
        long cycles = 0;

        bool recordSteps = captureSteps && n <= MaxStepCaptureElements;
        List<SortStep>? steps = recordSteps ? new List<SortStep>() : null;

        string[] initialElements = Array.Empty<string>();
        double[] initialHeights = Array.Empty<double>();
        string[] currentLabels = Array.Empty<string>();
        double[] currentHeights = Array.Empty<double>();

        if (recordSteps && n > 0)
        {
            (initialElements, initialHeights) = BuildVisualSnapshot(array, comparison);
            currentLabels = (string[])initialElements.Clone();
            currentHeights = (double[])initialHeights.Clone();
        }

        Stopwatch stopwatch = Stopwatch.StartNew();

        if (n > 1)
        {
            bool isSorted = false;

            while (!isSorted)
            {
                isSorted = true;
                cycles++;

                // Fase Impar: compara índices (1,2), (3,4), (5,6)...
                passes++;
                if (ExecutePhasePass(
                    array, comparison, direction, startIndex: 1, phaseName: "Impar",
                    cycles, recordSteps, currentLabels, currentHeights, steps,
                    ref comparisons, ref swaps))
                {
                    isSorted = false;
                }

                // Fase Par: compara índices (0,1), (2,3), (4,5)...
                passes++;
                if (ExecutePhasePass(
                    array, comparison, direction, startIndex: 0, phaseName: "Par",
                    cycles, recordSteps, currentLabels, currentHeights, steps,
                    ref comparisons, ref swaps))
                {
                    isSorted = false;
                }
            }
        }

        stopwatch.Stop();

        return new SortMetrics
        {
            ElementCount = n,
            Direction = direction,
            Comparisons = comparisons,
            Swaps = swaps,
            Passes = passes,
            FullCycles = cycles,
            ElapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds,
            ElapsedTicks = stopwatch.ElapsedTicks,
            IsValidated = IsSorted(array, comparison, direction),
            InitialElements = initialElements,
            InitialNormalizedValues = initialHeights,
            Steps = steps is null ? Array.Empty<SortStep>() : steps
        };
    }

    private static bool ExecutePhasePass<T>(
        T[] array,
        Comparison<T> comparison,
        SortDirection direction,
        int startIndex,
        string phaseName,
        long cycleNumber,
        bool recordSteps,
        string[] currentLabels,
        double[] currentHeights,
        List<SortStep>? steps,
        ref long comparisons,
        ref long swaps)
    {
        bool swappedInPhase = false;
        int n = array.Length;

        for (int i = startIndex; i <= n - 2; i += 2)
        {
            comparisons++;
            bool swap = ShouldSwap(comparison(array[i], array[i + 1]), direction);
            string valA = recordSteps ? currentLabels[i] : string.Empty;
            string valB = recordSteps ? currentLabels[i + 1] : string.Empty;

            string[] beforeLabels = recordSteps ? (string[])currentLabels.Clone() : Array.Empty<string>();
            double[] beforeHeights = recordSteps ? (double[])currentHeights.Clone() : Array.Empty<double>();

            if (swap)
            {
                (array[i], array[i + 1]) = (array[i + 1], array[i]);
                if (recordSteps)
                {
                    (currentLabels[i], currentLabels[i + 1]) = (currentLabels[i + 1], currentLabels[i]);
                    (currentHeights[i], currentHeights[i + 1]) = (currentHeights[i + 1], currentHeights[i]);
                }
                swaps++;
                swappedInPhase = true;
            }

            if (recordSteps)
            {
                string[] afterLabels = swap ? (string[])currentLabels.Clone() : beforeLabels;
                double[] afterHeights = swap ? (double[])currentHeights.Clone() : beforeHeights;

                steps!.Add(new SortStep(
                    (int)cycleNumber,
                    phaseName,
                    i,
                    i + 1,
                    valA,
                    valB,
                    swap,
                    string.Join(", ", afterLabels),
                    beforeLabels,
                    beforeHeights,
                    afterLabels,
                    afterHeights,
                    comparisons,
                    swaps));
            }
        }

        return swappedInPhase;
    }

    /// <summary>
    /// Genera etiquetas de texto y alturas normalizadas [0.15, 1.0] para visualizar cualquier arreglo genérico.
    /// </summary>
    public static (string[] Labels, double[] NormalizedValues) BuildVisualSnapshot<T>(
        T[] array,
        Comparison<T>? comparison = null)
    {
        ArgumentNullException.ThrowIfNull(array);

        int n = array.Length;
        string[] labels = new string[n];
        double[] normalized = new double[n];

        if (n == 0)
        {
            return (labels, normalized);
        }

        for (int i = 0; i < n; i++)
        {
            labels[i] = FormatValue(array[i]);
        }

        if (IsNumericType(typeof(T)))
        {
            double[] raw = new double[n];
            double min = double.MaxValue;
            double max = double.MinValue;

            for (int i = 0; i < n; i++)
            {
                double val = Convert.ToDouble(array[i], CultureInfo.InvariantCulture);
                raw[i] = val;
                if (val < min) min = val;
                if (val > max) max = val;
            }

            double range = max - min;
            for (int i = 0; i < n; i++)
            {
                normalized[i] = range <= 1e-12 ? 0.60 : 0.15 + 0.85 * ((raw[i] - min) / range);
            }

            return (labels, normalized);
        }

        // Para char, string u otros tipos comparables: asignar rango ordenado propio (sin usar Array.Sort)
        Comparison<T> cmp = comparison ?? Comparer<T>.Default.Compare;
        int[] order = new int[n];
        for (int i = 0; i < n; i++)
        {
            order[i] = i;
        }

        bool sorted = false;
        while (!sorted)
        {
            sorted = true;
            for (int i = 1; i <= n - 2; i += 2)
            {
                if (cmp(array[order[i]], array[order[i + 1]]) > 0)
                {
                    (order[i], order[i + 1]) = (order[i + 1], order[i]);
                    sorted = false;
                }
            }
            for (int i = 0; i <= n - 2; i += 2)
            {
                if (cmp(array[order[i]], array[order[i + 1]]) > 0)
                {
                    (order[i], order[i + 1]) = (order[i + 1], order[i]);
                    sorted = false;
                }
            }
        }

        int[] ranks = new int[n];
        int currentRank = 0;
        ranks[order[0]] = 0;
        for (int k = 1; k < n; k++)
        {
            if (cmp(array[order[k - 1]], array[order[k]]) != 0)
            {
                currentRank++;
            }
            ranks[order[k]] = currentRank;
        }

        for (int i = 0; i < n; i++)
        {
            normalized[i] = currentRank == 0 ? 0.60 : 0.15 + 0.85 * (ranks[i] / (double)currentRank);
        }

        return (labels, normalized);
    }

    private static bool IsNumericType(Type type) =>
        type == typeof(int) ||
        type == typeof(double) ||
        type == typeof(decimal) ||
        type == typeof(float) ||
        type == typeof(long) ||
        type == typeof(short) ||
        type == typeof(byte);

    private static int CompareNullable<T>(T a, T b) where T : IComparable<T>
    {
        if (a is null && b is null) return 0;
        if (a is null) return -1;
        if (b is null) return 1;
        return a.CompareTo(b);
    }

    private static bool ShouldSwap(int compareResult, SortDirection direction) =>
        direction == SortDirection.Ascending ? compareResult > 0 : compareResult < 0;

    private static string FormatValue<T>(T value) => value switch
    {
        null => "null",
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "null"
    };

    /// <summary>
    /// Verifica si el arreglo o lista quedó ordenado en la dirección solicitada.
    /// </summary>
    public static bool IsSorted<T>(IList<T> items, SortDirection direction = SortDirection.Ascending)
        where T : IComparable<T>
    {
        for (int i = 0; i < items.Count - 1; i++)
        {
            if (ShouldSwap(CompareNullable(items[i], items[i + 1]), direction))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Verifica si el arreglo quedó ordenado según un delegado <see cref="Comparison{T}"/>.
    /// </summary>
    public static bool IsSorted<T>(T[] array, Comparison<T> comparison, SortDirection direction)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            if (ShouldSwap(comparison(array[i], array[i + 1]), direction))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Valida el resultado de Odd-Even Sort comparándolo elemento a elemento contra
    /// <see cref="Array.Sort{T}(T[])"/> usado únicamente como referencia externa de verificación.
    /// </summary>
    public static bool ValidateAgainstReference<T>(
        T[] originalCopy,
        T[] sortedByOddEven,
        SortDirection direction) where T : IComparable<T>
    {
        if (originalCopy.Length != sortedByOddEven.Length)
        {
            return false;
        }

        T[] reference = (T[])originalCopy.Clone();
        Array.Sort(reference);
        if (direction == SortDirection.Descending)
        {
            Array.Reverse(reference);
        }

        for (int i = 0; i < reference.Length; i++)
        {
            if (CompareNullable(reference[i], sortedByOddEven[i]) != 0)
            {
                return false;
            }
        }

        return true;
    }
}
