namespace DTC.New.Presets.V2.Aircrafts.A10.Systems;

/// <summary>
/// The data that the IFFCC uses for ballistic calculations, in the order of the CDU's model mode
/// option.
/// </summary>
public enum WindMode
{
    None = 0,
    Wind = 1,
    Temp = 2,
    Both = 3,
}

/// <summary>
/// The wind and temperature at one altitude. A null value is not entered.
/// </summary>
public class WindLevel
{
    public const int MaxAltitude = 99000;
    public const int MaxDirection = 360;
    public const int MaxSpeed = 99;
    public const int MaxTemperature = 99;

    /// <summary>
    /// The altitude in feet MSL. The CDU takes thousands of feet, so the upload rounds it.
    /// </summary>
    public int? Altitude { get; set; }

    /// <summary>
    /// The magnetic direction that the wind blows from, in degrees.
    /// </summary>
    public int? Direction { get; set; }

    /// <summary>
    /// The wind speed in knots.
    /// </summary>
    public int? Speed { get; set; }

    /// <summary>
    /// The temperature in degrees Celsius.
    /// </summary>
    public int? Temperature { get; set; }

    /// <summary>
    /// Rounds an altitude in feet to the nearest 1000 feet.
    /// </summary>
    public static int RoundAltitude(int feet)
    {
        return (feet + 500) / 1000 * 1000;
    }

    /// <summary>
    /// Returns the altitude in thousands of feet, as the CDU takes it, or null if there is no
    /// altitude that the CDU can take.
    /// </summary>
    public int? GetCDUAltitude()
    {
        return Altitude is >= 0 and <= MaxAltitude ? RoundAltitude(Altitude.Value) / 1000 : null;
    }

    /// <summary>
    /// Whether the direction and speed can both be entered. The CDU takes them as one number.
    /// </summary>
    public bool HasWind()
    {
        return Direction is >= 0 and <= MaxDirection && Speed is >= 0 and <= MaxSpeed;
    }

    public bool HasTemperature()
    {
        return Temperature is >= -MaxTemperature and <= MaxTemperature;
    }

    public bool CanUpload()
    {
        return GetCDUAltitude() != null && (HasWind() || HasTemperature());
    }
}

/// <summary>
/// The wind correction data on the CDU's LASTE WIND pages.
/// </summary>
public class WindSystem
{
    /// <summary>
    /// The number of altitudes that the WIND pages hold.
    /// </summary>
    public const int MaxLevels = 7;

    public WindMode Mode { get; set; } = WindMode.Both;

    public List<WindLevel>? Levels { get; set; } = new();

    /// <summary>
    /// Returns the levels that can be uploaded, from the lowest altitude to the highest. If
    /// several levels round to the same altitude, returns the first.
    /// </summary>
    public List<WindLevel> GetLevelsToUpload()
    {
        return (Levels ?? [])
            .Where(level => level.CanUpload())
            .DistinctBy(level => level.GetCDUAltitude())
            .OrderBy(level => level.GetCDUAltitude())
            .Take(MaxLevels)
            .ToList();
    }
}
