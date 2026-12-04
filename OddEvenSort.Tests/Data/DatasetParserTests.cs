using OddEvenSort.Core.Data;

namespace OddEvenSort.Tests.Data;

public class DatasetParserTests
{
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
