using DTC.Utilities;

namespace DTC.Tests.Utilities;

public class StringCompressorTests
{
    [Theory]
    [InlineData("")]
    [InlineData("N 41°36.123' E 041°36.456'")]
    public void DecompressReturnsTheCompressedString(string text)
    {
        var compressed = StringCompressor.CompressString(text);

        Assert.Equal(text, StringCompressor.DecompressString(compressed));
    }

    [Fact]
    public void DecompressReturnsLargeStringsWhole()
    {
        // Large enough that GZipStream returns the data over several reads.
        var text = string.Concat(
            Enumerable.Range(0, 100_000).Select(i => $"waypoint {i};")
        );
        var compressed = StringCompressor.CompressString(text);

        Assert.Equal(text, StringCompressor.DecompressString(compressed));
    }
}
