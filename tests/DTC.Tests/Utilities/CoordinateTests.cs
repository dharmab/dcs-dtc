using DTC.Utilities;

namespace DTC.Tests.Utilities;

public class CoordinateTests
{
    // Points in both hemispheres, and points that round up to the next minute or degree.
    private static readonly (string Lat, string Lon)[] Points =
    {
        ("41.6020500", "41.6076000"),
        ("-33.8539000", "-70.7613000"),
        ("41.9999950", "41.9999940"),
        ("0.0000000", "0.0000000"),
        ("69.0512345", "-179.9912345"),
    };

    [Fact]
    public void ConversionsMatchSnapshot()
    {
        var lines = new List<string>();
        foreach (var (lat, lon) in Points)
        {
            var c = Coordinate.FromDCS(lat, lon)!;
            lines.Add($"{lat} {lon}");
            foreach (
                var format in Enum.GetValues<CoordinateFormat>()
                    .Where(f => f != CoordinateFormat.NativeDCSFormat)
            )
            {
                lines.Add($"  {format}: {c.ToString(format)}");
            }
            lines.Add($"  MGRS eight digits: {c.ToMGRSEightDigits()}");
            lines.Add($"  PVI-800: {c.ToPvi800Latitude()} {c.ToPvi800Longitude()}");
            lines.Add($"  F-16: {c.ToF16Format()}");
            lines.Add($"  F-15E: {c.ToF15EFormat()}");
            lines.Add($"  Hornet preplanned: {c.ToHornetPreplannedFormat()}");
            lines.Add($"  Hornet precise: {c.ToHornetPreciseSteerpointFormat()}");
            lines.Add($"  Hornet non-precise: {c.ToHornetNonPreciseSteerpointFormat()}");
        }

        Snapshot.MatchText(string.Join("\n", lines), "coordinates.txt");
    }

    [Theory]
    [InlineData("N 41°36.123’ E 041°36.456’")]
    [InlineData("N 41°36’07.38” E 041°36’27.36”")]
    [InlineData("S 33°51.2’ W 070°45.6’")]
    [InlineData("37T GG 12345 67890")]
    public void FromStringParsesTheFormatsDTCWrites(string s)
    {
        Assert.True(Coordinate.TryFromString(s, out var c));
        Assert.NotNull(c);
    }

    [Fact]
    public void FromStringRoundTripsThousandthsOfAMinute()
    {
        var c = Coordinate.FromString("N 41°36.123’", "E 041°36.456’")!;

        Assert.Equal("N 41°36.123’ E 041°36.456’", c.ToDegreesMinutesThousandths().ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void FromStringReturnsNullForBlankInput(string s)
    {
        Assert.Null(Coordinate.FromString(s));
        Assert.Null(Coordinate.FromString(s, "E 041°36.456’"));
        Assert.Null(Coordinate.FromDCS(s, "41"));
        Assert.False(Coordinate.TryFromString(s, out _));
    }

    [Fact]
    public void FromStringThrowsForInvalidInput()
    {
        Assert.Throws<Exception>(() => Coordinate.FromString("not a coordinate"));
        Assert.False(Coordinate.TryFromString("not a coordinate", out var c));
        Assert.Null(c);
    }

    [Fact]
    public void FromDCSParsesInvariantNumbers()
    {
        var c = Coordinate.FromDCS("41.5", "-41.5")!;

        Assert.Equal("N 41°30.000’ W 041°30.000’", c.ToDegreesMinutesThousandths().ToString());
    }

    [Fact]
    public void SecondsThatRoundTo60CarryIntoTheMinutes()
    {
        var c = Coordinate.FromDCS("69.05", "41.99999999")!;

        Assert.Equal("N 69°03’00” E 042°00’00”", c.ToDegreesMinutesSeconds().ToString());
        Assert.Equal(
            "N 69°03’00.00” E 042°00’00.00”",
            c.ToDegreesMinutesSecondsHundredths().ToString()
        );
    }

    [Fact]
    public void DecimalMinutesHaveTheFormatsNumberOfDecimals()
    {
        // 69.05 is on a whole minute. Its minutes as a double are slightly above or below 3,
        // depending on the platform.
        var c = Coordinate.FromDCS("69.05", "41.99999999")!;

        Assert.Equal("N 69°03.00’ E 042°00.00’", c.ToDegreesMinutesHundredths().ToString());
        Assert.Equal("N 69°03.000’ E 042°00.000’", c.ToDegreesMinutesThousandths().ToString());
        Assert.Equal("N 69°03.0000’ E 042°00.0000’", c.ToDegreesMinutesTenThousandths().ToString());
    }

    [Fact]
    public void DistanceIsInWholeNauticalMiles()
    {
        var a = Coordinate.FromDCS("41", "41")!;
        var b = Coordinate.FromDCS("42", "41")!;

        Assert.Equal(60, a.Distance(b));
        Assert.Equal(0, a.Distance(a));
    }

    [Fact]
    public void NativeDCSFormatIsNotImplemented()
    {
        var c = Coordinate.FromDCS("41", "41")!;

        Assert.Throws<NotImplementedException>(() => c.ToString(CoordinateFormat.NativeDCSFormat));
    }

    [Theory]
    [InlineData("N 41°36.1’ E 041°36.4’", true)]
    [InlineData("N 41°36.12’ E 041°36.45’", false)]
    public void TenthsRegexMatchesOneDecimal(string s, bool matches)
    {
        Assert.Equal(matches, Coordinate.DegreesMinutesTenthsRegex.IsMatch(s));
        Assert.Equal(!matches, Coordinate.DegreesMinutesHundredthsRegex.IsMatch(s));
    }
}
