using DTC.New.Presets.V2.Aircrafts.A10.Systems;

namespace DTC.Tests.Presets;

/// <summary>
/// Tests which levels of the A-10C's LASTE wind data are uploaded.
/// </summary>
public class A10WindSystemTests
{
    [Fact]
    public void LevelsAreSortedByAltitudeWithoutDuplicates()
    {
        var wind = new WindSystem
        {
            Levels =
            [
                new() { Altitude = 10000, Temperature = 1 },
                new() { Altitude = 0, Temperature = 2 },
                new() { Altitude = 9600, Temperature = 3 },
            ],
        };

        Assert.Equal([2, 1], wind.GetLevelsToUpload().Select(l => l.Temperature));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(499, 0)]
    [InlineData(500, 1)]
    [InlineData(1499, 1)]
    [InlineData(26000, 26)]
    [InlineData(99000, 99)]
    [InlineData(99001, null)]
    [InlineData(-1, null)]
    [InlineData(null, null)]
    public void TheCDUAltitudeIsRoundedToThousandsOfFeet(int? feet, int? expected)
    {
        Assert.Equal(expected, new WindLevel { Altitude = feet }.GetCDUAltitude());
    }

    [Theory]
    [InlineData(5000, 90, 10, null, true)]
    [InlineData(5000, 360, 0, null, true)]
    [InlineData(5000, null, null, -99, true)]
    [InlineData(null, 90, 10, 5, false)]
    [InlineData(99001, 90, 10, 5, false)]
    // The CDU takes the direction and speed as one number, so one of them isn't enough.
    [InlineData(5000, 90, null, null, false)]
    [InlineData(5000, null, 10, null, false)]
    // Too many digits for the CDU.
    [InlineData(5000, 361, 10, null, false)]
    [InlineData(5000, 90, 100, null, false)]
    [InlineData(5000, null, null, -100, false)]
    public void ALevelNeedsAnAltitudeAndData(
        int? altitude,
        int? direction,
        int? speed,
        int? temperature,
        bool expected
    )
    {
        var level = new WindLevel
        {
            Altitude = altitude,
            Direction = direction,
            Speed = speed,
            Temperature = temperature,
        };

        Assert.Equal(expected, level.CanUpload());
    }

    [Fact]
    public void MissingLevelsUploadNothing()
    {
        Assert.Empty(new WindSystem { Levels = null }.GetLevelsToUpload());
    }
}
