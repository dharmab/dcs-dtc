using System.Dynamic;
using DTC.Utilities;
using DTC.Utilities.Extensions;

namespace DTC.Tests.Utilities;

public class UtilTests
{
    [Theory]
    [InlineData("12:30:00", true)]
    [InlineData("23:59:59", true)]
    [InlineData("24:00:00", false)]
    [InlineData("12:60:00", false)]
    [InlineData("12:00:60", false)]
    [InlineData("12:00", false)]
    [InlineData(" :00:00", false)]
    public void IsValidTimeChecksEachPart(string s, bool valid)
    {
        Assert.Equal(valid, Util.IsValidTime(s));
    }

    [Fact]
    public void IsValidTimeThrowsForNonNumericParts()
    {
        Assert.Throws<FormatException>(() => Util.IsValidTime("ab:00:00"));
    }

    [Theory]
    [InlineData("12", true)]
    [InlineData("-12", true)]
    [InlineData("1.5", false)]
    [InlineData("", false)]
    public void IsValidInt(string s, bool valid)
    {
        Assert.Equal(valid, Util.IsValidInt(s));
    }

    [Fact]
    public void Base64RoundTripsUnicode()
    {
        var encoded = Util.Base64Encode("N 41°36’");

        Assert.Equal("TiA0McKwMzbigJk=", encoded);
        Assert.Equal("N 41°36’", Util.Base64Decode(encoded));
    }

    [Fact]
    public void DecimalToStringUsesTwoDecimalsAndAPoint()
    {
        Assert.Equal("251.00", Util.DecimalToString(251M));
        Assert.Equal("0.13", Util.DecimalToString(0.125M));
    }

    [Theory]
    [InlineData("Strike/CAS", "StrikeCAS")]
    [InlineData("Mission 1...", "Mission 1")]
    [InlineData("Plain", "Plain")]
    public void MakeValidFileNameRemovesInvalidCharactersAndTrailingDots(
        string name,
        string expected
    )
    {
        Assert.Equal(expected, Util.MakeValidFileName(name));
    }

    [Fact]
    public void HasPropertyChecksExpandoKeysAndTypeProperties()
    {
        dynamic expando = new ExpandoObject();
        expando.Waypoints = 1;

        Assert.True(Util.HasProperty(expando, "Waypoints"));
        Assert.False(Util.HasProperty(expando, "Radios"));
        Assert.True(Util.HasProperty("text", "Length"));
        Assert.False(Util.HasProperty("text", "Radios"));
    }

    [Fact]
    public void DeconstructSplitsTheFirstItems()
    {
        IList<string> list = new List<string> { "N", "41", "36" };

        var (first, rest) = list;
        var (a, b, rest2) = list;
        var (empty, emptyRest) = (IList<string>)new List<string>();

        Assert.Equal("N", first);
        Assert.Equal(new[] { "41", "36" }, rest);
        Assert.Equal(("N", "41"), (a, b));
        Assert.Equal(new[] { "36" }, rest2);
        Assert.Null(empty);
        Assert.Empty(emptyRest);
    }

    [Fact]
    public void ListInsertAndBoundsHelpers()
    {
        IList<int> list = new List<int> { 1, 3 };

        list.InsertBefore(0, 1);
        list.InsertAfter(4, 3);
        list.InsertAfter(2, 1);

        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, list);
        Assert.True(list.InBounds(4));
        Assert.False(list.InBounds(5));
        Assert.False(list.InBounds(-1));
        Assert.Throws<ArgumentException>(() => list.InsertBefore(9, 99));
        Assert.Throws<ArgumentException>(() => list.InsertAfter(9, 99));
    }
}
