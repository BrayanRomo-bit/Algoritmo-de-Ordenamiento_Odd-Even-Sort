using OddEvenSort.Core;

namespace OddEvenSort.Tests;

public class OddEvenSorterTests
{
    private sealed record TaggedItem(int Key, int OriginalOrder);

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void Sort_Integers_MatchesReferenceSort(SortDirection direction)
    {
        int[] original = DatasetGenerator.GenerateInts(120, DataScenario.Random, seed: 101);
        int[] data = (int[])original.Clone();

        SortMetrics metrics = OddEvenSorter.Sort(data, direction);

        Assert.True(metrics.IsValidated);
        Assert.True(OddEvenSorter.ValidateAgainstReference(original, data, direction));
        Assert.Equal(120, metrics.ElementCount);
        Assert.True(metrics.Comparisons > 0);
        Assert.True(metrics.ElapsedTicks >= 0);
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void Sort_Doubles_MatchesReferenceSort(SortDirection direction)
    {
        double[] original = DatasetGenerator.GenerateDoubles(85, DataScenario.Random, seed: 202);
        double[] data = (double[])original.Clone();

        SortMetrics metrics = OddEvenSorter.Sort(data, direction);

        Assert.True(metrics.IsValidated);
        Assert.True(OddEvenSorter.ValidateAgainstReference(original, data, direction));
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void Sort_Decimals_MatchesReferenceSort(SortDirection direction)
    {
        decimal[] original = DatasetGenerator.GenerateDecimals(85, DataScenario.Random, seed: 303);
        decimal[] data = (decimal[])original.Clone();

        SortMetrics metrics = OddEvenSorter.Sort(data, direction);

        Assert.True(metrics.IsValidated);
        Assert.True(OddEvenSorter.ValidateAgainstReference(original, data, direction));
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void Sort_Chars_MatchesReferenceSort(SortDirection direction)
    {
        char[] original = DatasetGenerator.GenerateChars(90, DataScenario.Random, seed: 404);
        char[] data = (char[])original.Clone();

        SortMetrics metrics = OddEvenSorter.Sort(data, direction);

        Assert.True(metrics.IsValidated);
        Assert.True(OddEvenSorter.ValidateAgainstReference(original, data, direction));
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void Sort_Strings_MatchesReferenceSort(SortDirection direction)
    {
        string[] original = DatasetGenerator.GenerateStrings(95, DataScenario.Random, seed: 505);
        string[] data = (string[])original.Clone();

        SortMetrics metrics = OddEvenSorter.Sort(data, direction);

        Assert.True(metrics.IsValidated);
        Assert.True(OddEvenSorter.ValidateAgainstReference(original, data, direction));
    }

    [Fact]
    public void Sort_AlreadySorted_BestCaseOmegaN()
    {
        int n = 50;
        int[] data = DatasetGenerator.GenerateInts(n, DataScenario.Sorted);

        SortMetrics metrics = OddEvenSorter.Sort(data, SortDirection.Ascending);

        Assert.True(metrics.IsValidated);
        Assert.Equal(0, metrics.Swaps);
        Assert.Equal(1, metrics.FullCycles);
        Assert.Equal(2, metrics.Passes);
        Assert.Equal(n - 1, metrics.Comparisons);
    }

    [Fact]
    public void Sort_Reversed_WorstCaseExactSwaps()
    {
        int n = 20;
        int[] data = DatasetGenerator.GenerateInts(n, DataScenario.Reversed);

        SortMetrics metrics = OddEvenSorter.Sort(data, SortDirection.Ascending);

        Assert.True(metrics.IsValidated);
        long expectedExactSwaps = (long)n * (n - 1) / 2;
        Assert.Equal(expectedExactSwaps, metrics.Swaps);
        Assert.True(OddEvenSorter.IsSorted(data, SortDirection.Ascending));
    }

    [Fact]
    public void Sort_EmptyAndSingleElement_HandledGracefully()
    {
        int[] empty = [];
        SortMetrics m0 = OddEvenSorter.Sort(empty);
        Assert.Equal(0, m0.Comparisons);
        Assert.Equal(0, m0.Swaps);
        Assert.True(m0.IsValidated);

        int[] single = [42];
        SortMetrics m1 = OddEvenSorter.Sort(single);
        Assert.Equal(0, m1.Comparisons);
        Assert.Equal(0, m1.Swaps);
        Assert.True(m1.IsValidated);
        Assert.Equal(42, single[0]);
    }

    [Fact]
    public void Sort_ComparisonDelegate_PreservesStability()
    {
        TaggedItem[] items =
        [
            new(3, 0),
            new(1, 1),
            new(3, 2),
            new(2, 3),
            new(1, 4),
            new(3, 5)
        ];

        SortMetrics metrics = OddEvenSorter.Sort(
            items,
            (a, b) => a.Key.CompareTo(b.Key),
            SortDirection.Ascending);

        Assert.True(metrics.IsValidated);
        Assert.Equal([1, 1, 2, 3, 3, 3], items.Select(x => x.Key).ToArray());
        // Elementos con la misma clave conservan su orden relativo original
        Assert.Equal([1, 4], items.Where(x => x.Key == 1).Select(x => x.OriginalOrder).ToArray());
        Assert.Equal([0, 2, 5], items.Where(x => x.Key == 3).Select(x => x.OriginalOrder).ToArray());
    }

    [Fact]
    public void Sort_CaptureSteps_RecordsTraceForSmallArray()
    {
        int[] data = [5, 3, 8, 1, 4];
        SortMetrics metrics = OddEvenSorter.Sort(data, SortDirection.Ascending, captureSteps: true);

        Assert.True(metrics.IsValidated);
        Assert.NotEmpty(metrics.Steps);
        Assert.Equal([1, 3, 4, 5, 8], data);
        Assert.Equal(["5", "3", "8", "1", "4"], metrics.InitialElements);
        Assert.Equal(5, metrics.InitialNormalizedValues.Length);

        SortStep lastStep = metrics.Steps[^1];
        Assert.Equal(["1", "3", "4", "5", "8"], lastStep.ElementsAfter);
        Assert.Equal(metrics.Comparisons, lastStep.CumulativeComparisons);
        Assert.Equal(metrics.Swaps, lastStep.CumulativeSwaps);
    }

    [Fact]
    public void BuildVisualSnapshot_NormalizesNumericAndStringTypes()
    {
        var (_, intHeights) = OddEvenSorter.BuildVisualSnapshot([10, 20, 30]);
        Assert.True(intHeights[0] < intHeights[1] && intHeights[1] < intHeights[2]);
        Assert.InRange(intHeights[0], 0.14, 0.16);
        Assert.InRange(intHeights[2], 0.99, 1.01);

        var (_, strHeights) = OddEvenSorter.BuildVisualSnapshot(["zebra", "alfa", "alfa", "medio"]);
        Assert.Equal(strHeights[1], strHeights[2]);
        Assert.True(strHeights[1] < strHeights[3] && strHeights[3] < strHeights[0]);
    }

    [Fact]
    public void DatasetParser_ParsesAllSupportedTypes()
    {
        Assert.Equal([10, -2, 5], DatasetParser.ParseInts("10, -2, 5"));
        Assert.Equal([1.5, 2.25], DatasetParser.ParseDoubles("1.5; 2.25"));
        Assert.Equal([10.50m, 3.75m], DatasetParser.ParseDecimals("10.50\n3.75"));
        Assert.Equal(['Z', 'A', 'M'], DatasetParser.ParseChars("Z, A, M"));
        Assert.Equal(['O', 'D', 'D'], DatasetParser.ParseChars("ODD"));
        Assert.Equal(["perro", "gato"], DatasetParser.ParseStrings("perro, gato"));
    }
}
