using System.Globalization;
using System.Text.RegularExpressions;
using CoordinateSharp;

namespace DTC.Utilities
{
    public enum CoordinateFormat
    {
        NativeDCSFormat,
        DegreesMinutesTenths,
        DegreesMinutesHundredths,
        DegreesMinutesThousandths,
        DegreesMinutesTenThousandths,
        DegreesMinutesSeconds,
        DegreesMinutesSecondsHundredths,
        MGRSSixDigits,
        MGRSTenDigits,
    }

    public class LatLon
    {
        public string Lat { get; set; }
        public string Lon { get; set; }

        public LatLon(string lat, string lon)
        {
            this.Lat = lat;
            this.Lon = lon;
        }

        public override string ToString()
        {
            return $"{Lat} {Lon}";
        }
    }

    public class Coordinate
    {
        public static Regex DegreesMinutesTenthsRegex = new Regex(
            "^([N|S] \\d\\d\\°\\d\\d\\.\\d\\’) ([E|W] \\d\\d\\d\\°\\d\\d\\.\\d\\’)$"
        );
        public static Regex DegreesMinutesHundredthsRegex = new Regex(
            "^([N|S] \\d\\d\\°\\d\\d\\.\\d\\d\\’) ([E|W] \\d\\d\\d\\°\\d\\d\\.\\d\\d\\’)$"
        );
        public static Regex DegreesMinutesThousandthsRegex = new Regex(
            "^([N|S] \\d\\d\\°\\d\\d\\.\\d\\d\\d\\’) ([E|W] \\d\\d\\d\\°\\d\\d\\.\\d\\d\\d\\’)$"
        );

        public static string DegreesMinutesTenthsMask = ">L 00°00\\.0’ L 000°00\\.0’";
        public static string DegreesMinutesHundredthsMask = ">L 00°00\\.00’ L 000°00\\.00’";
        public static string DegreesMinutesThousandthsMask = ">L 00°00\\.000’ L 000°00\\.000’";
        public static string DegreesMinutesSecondsMask = ">L 00°00’00” L 000°00’00”";
        public static string DegreesMinutesSecondsHundredthsMask =
            ">L 00°00’00\\.00” L 000°00’00\\.00”";
        public static string MGRSTenDigitsMask = ">00 L LL 00000 00000";

        private readonly CoordinateSharp.Coordinate c;

        public static Coordinate? FromString(string? coordinate)
        {
            if (string.IsNullOrWhiteSpace(coordinate))
                return null;

            coordinate = coordinate.Replace("”", "\"").Replace("’", "'");

            if (CoordinateSharp.Coordinate.TryParse(coordinate, out var c) == false)
                throw new Exception("Cannot parse coordinate - " + coordinate);

            if (c == null)
                return null;
            return new Coordinate(c);
        }

        public static bool TryFromString(string str, out Coordinate? c)
        {
            try
            {
                c = FromString(str);
                if (c != null)
                {
                    return true;
                }
            }
            catch { }

            c = null;
            return false;
        }

        public static Coordinate? FromString(string? lat, string? lon)
        {
            if (string.IsNullOrWhiteSpace(lat) || string.IsNullOrWhiteSpace(lon))
                return null;

            return FromString(lat + " " + lon);
        }

        /// <summary>
        /// Parses a latitude and longitude, and throws if either is empty. The waypoint edit
        /// dialog requires a coordinate, so only an edited preset file has an empty one.
        /// </summary>
        public static Coordinate Parse(string? lat, string? lon)
        {
            return FromString(lat, lon)
                ?? throw new FormatException("The latitude or longitude is empty.");
        }

        public static Coordinate? FromDCS(string lat, string lon)
        {
            if (string.IsNullOrWhiteSpace(lat) || string.IsNullOrWhiteSpace(lon))
                return null;

            var latitude = double.Parse(lat, NumberStyles.Any, CultureInfo.InvariantCulture);
            var longitude = double.Parse(lon, NumberStyles.Any, CultureInfo.InvariantCulture);
            var c = new CoordinateSharp.Coordinate(latitude, longitude);

            if (c == null)
                return null;
            return new Coordinate(c);
        }

        private Coordinate(CoordinateSharp.Coordinate c)
        {
            this.c = c;
        }

        private LatLon ToDegreesMinutesDecimal(int roundDigits)
        {
            string formatLatLong(CoordinatePart part, int leadingDegZeros)
            {
                var (degrees, minutes, fraction) = RoundToFractionOfMinute(part, roundDigits);
                var deg = degrees
                    .ToString(CultureInfo.InvariantCulture)
                    .PadLeft(leadingDegZeros, '0');
                var min = minutes.ToString("00", CultureInfo.InvariantCulture);
                var minFrac = fraction.ToString(
                    new string('0', roundDigits),
                    CultureInfo.InvariantCulture
                );
                var str = $"{part.Position} {deg}°{min}.{minFrac}’";
                return str;
            }

            var latStr = formatLatLong(this.c.Latitude, 2);
            var lonStr = formatLatLong(this.c.Longitude, 3);
            return new LatLon(latStr, lonStr);
        }

        /// <summary>
        /// Rounds a coordinate to <paramref name="digits"/> decimal places of a minute, and
        /// returns the degrees, the whole minutes, and the decimal places as an integer.
        /// </summary>
        /// <remarks>
        /// Rounds the decimal degrees, not CoordinateSharp's minutes, which are a double whose
        /// last digits depend on the platform. Rounding the whole value carries into the
        /// degrees, so that 59.9996 minutes rounds to the next degree instead of to 60.000.
        /// </remarks>
        private static (int degrees, int minutes, long fraction) RoundToFractionOfMinute(
            CoordinatePart part,
            int digits
        )
        {
            var unitsPerMinute = (long)Math.Pow(10, digits);
            var unitsPerDegree = 60 * unitsPerMinute;
            var decimalDegrees = new decimal(Math.Abs(part.DecimalDegree));
            var total = (long)
                decimal.Round(decimalDegrees * unitsPerDegree, MidpointRounding.AwayFromZero);

            var degrees = (int)(total / unitsPerDegree);
            var minutes = (int)(total % unitsPerDegree / unitsPerMinute);
            var fraction = total % unitsPerMinute;
            return (degrees, minutes, fraction);
        }

        public LatLon ToDegreesMinutesTenths()
        {
            // DD°MM.M’, with one decimal place of a minute, which is the PVI-800 precision.
            return new LatLon(
                FormatDegreesMinutesTenths(this.c.Latitude, 2),
                FormatDegreesMinutesTenths(this.c.Longitude, 3)
            );
        }

        public LatLon ToDegreesMinutesHundredths()
        {
            // DD°MM.MM’
            return ToDegreesMinutesDecimal(2);
        }

        public LatLon ToDegreesMinutesThousandths()
        {
            // DD°MM.MMM’
            return ToDegreesMinutesDecimal(3);
        }

        public LatLon ToDegreesMinutesTenThousandths()
        {
            // DD°MM.MMMM’
            return ToDegreesMinutesDecimal(4);
        }

        public LatLon ToDegreesMinutesSeconds()
        {
            // DD°MM’SS”
            string formatLatLong(CoordinatePart part, int leadingDegZeros)
            {
                var (degrees, minutes, seconds) = RoundToFractionOfSecond(part, 1);
                var deg = degrees
                    .ToString(CultureInfo.InvariantCulture)
                    .PadLeft(leadingDegZeros, '0');
                var min = minutes.ToString("00", CultureInfo.InvariantCulture);
                var sec = seconds.ToString("00", CultureInfo.InvariantCulture);
                var str = $"{part.Position} {deg}°{min}’{sec}”";
                return str;
            }

            var latStr = formatLatLong(this.c.Latitude, 2);
            var lonStr = formatLatLong(this.c.Longitude, 3);
            return new LatLon(latStr, lonStr);
        }

        public LatLon ToDegreesMinutesSecondsHundredths()
        {
            // DD°MM’SS.SS”
            string formatLatLong(CoordinatePart part, int leadingDegZeros)
            {
                var (degrees, minutes, hundredths) = RoundToFractionOfSecond(part, 100);
                var deg = degrees
                    .ToString(CultureInfo.InvariantCulture)
                    .PadLeft(leadingDegZeros, '0');
                var min = minutes.ToString("00", CultureInfo.InvariantCulture);
                var sec = (hundredths / 100).ToString("00", CultureInfo.InvariantCulture);
                var secFrac = (hundredths % 100).ToString("00", CultureInfo.InvariantCulture);

                var str = $"{part.Position} {deg}°{min}’{sec}.{secFrac}”";
                return str;
            }

            var latStr = formatLatLong(this.c.Latitude, 2);
            var lonStr = formatLatLong(this.c.Longitude, 3);
            return new LatLon(latStr, lonStr);
        }

        public string ToMGRSSixDigits()
        {
            var mgrs = this.ToMGRSTenDigits();
            var parts = mgrs.Split(' ');
            return $"{parts[0]} {parts[1]} {parts[2].Substring(0, 3)} {parts[3].Substring(0, 3)}";
        }

        public string ToMGRSEightDigits()
        {
            var mgrs = this.ToMGRSTenDigits();
            var parts = mgrs.Split(' ');
            return $"{parts[0]} {parts[1]} {parts[2].Substring(0, 4)} {parts[3].Substring(0, 4)}";
        }

        public string ToMGRSTenDigits()
        {
            return this.c.MGRS.ToString();
        }

        public LatLon ToHornetPreplannedFormat()
        {
            return this.ToDegreesMinutesSecondsHundredths();
        }

        public LatLon ToHornetNonPreciseSteerpointFormat()
        {
            return this.ToDegreesMinutesSeconds();
        }

        public LatLon ToHornetPreciseSteerpointFormat()
        {
            return this.ToDegreesMinutesThousandths();
        }

        public LatLon ToF15EFormat()
        {
            return this.ToDegreesMinutesThousandths();
        }

        public LatLon ToF16Format()
        {
            return this.ToDegreesMinutesThousandths();
        }

        internal string ToString(CoordinateFormat format)
        {
            switch (format)
            {
                case CoordinateFormat.DegreesMinutesTenths:
                    return this.ToDegreesMinutesTenths().ToString();
                case CoordinateFormat.DegreesMinutesHundredths:
                    return this.ToDegreesMinutesHundredths().ToString();
                case CoordinateFormat.DegreesMinutesThousandths:
                    return this.ToDegreesMinutesThousandths().ToString();
                case CoordinateFormat.DegreesMinutesTenThousandths:
                    return this.ToDegreesMinutesTenThousandths().ToString();
                case CoordinateFormat.DegreesMinutesSeconds:
                    return this.ToDegreesMinutesSeconds().ToString();
                case CoordinateFormat.DegreesMinutesSecondsHundredths:
                    return this.ToDegreesMinutesSecondsHundredths().ToString();
                case CoordinateFormat.MGRSSixDigits:
                    return this.ToMGRSSixDigits();
                case CoordinateFormat.MGRSTenDigits:
                    return this.ToMGRSTenDigits();
                default:
                    throw new NotImplementedException();
            }
        }

        public int Distance(Coordinate other)
        {
            var d = new Distance(this.c, other.c);
            return (int)d.NauticalMiles;
        }

        // Formats a coordinate for the PVI-800 keypad, with one decimal place of a minute:
        // latitude DDMM.m and longitude DDDMM.m. A leading "-" marks south or west, and the digits
        // are unsigned.
        public string ToPvi800Latitude()
        {
            return FormatPvi800(this.c.Latitude, 2);
        }

        public string ToPvi800Longitude()
        {
            return FormatPvi800(this.c.Longitude, 3);
        }

        private static string FormatDegreesMinutesTenths(CoordinatePart part, int degreeDigits)
        {
            var (degrees, minutes, tenth) = RoundToTenthOfMinute(part);
            return $"{part.Position} {degrees.ToString(CultureInfo.InvariantCulture).PadLeft(degreeDigits, '0')}°{minutes.ToString("00", CultureInfo.InvariantCulture)}.{tenth.ToString(CultureInfo.InvariantCulture)}’";
        }

        private static string FormatPvi800(CoordinatePart part, int degreeDigits)
        {
            var hemisphere = part.Position.ToString();
            var negative = hemisphere == "S" || hemisphere == "W";
            var (degrees, minutes, tenth) = RoundToTenthOfMinute(part);
            var digits =
                degrees.ToString(CultureInfo.InvariantCulture).PadLeft(degreeDigits, '0')
                + minutes.ToString("00", CultureInfo.InvariantCulture)
                + tenth.ToString(CultureInfo.InvariantCulture);
            return negative ? "-" + digits : digits;
        }

        /// <summary>
        /// Rounds a coordinate to a fraction of a second, and returns the degrees, the minutes,
        /// and the seconds in units of 1/<paramref name="unitsPerSecond"/> second. Rounding the
        /// whole value carries into the minutes and degrees, so that 59.6 seconds rounds to the
        /// next minute instead of to 60 seconds.
        /// </summary>
        private static (int degrees, int minutes, long seconds) RoundToFractionOfSecond(
            CoordinatePart part,
            int unitsPerSecond
        )
        {
            var unitsPerMinute = 60L * unitsPerSecond;
            var unitsPerDegree = 60L * unitsPerMinute;
            var decimalDegrees = new decimal(Math.Abs(part.DecimalDegree));
            var total = (long)
                decimal.Round(decimalDegrees * unitsPerDegree, MidpointRounding.AwayFromZero);

            var degrees = (int)(total / unitsPerDegree);
            var minutes = (int)(total % unitsPerDegree / unitsPerMinute);
            var seconds = total % unitsPerMinute;
            return (degrees, minutes, seconds);
        }

        private static (int degrees, int minutes, int tenth) RoundToTenthOfMinute(
            CoordinatePart part
        )
        {
            var degrees = (int)
                Math.Truncate(Convert.ToDouble(part.Degrees, CultureInfo.InvariantCulture));
            var tenths = (int)Math.Round(part.DecimalMinute * 10d, MidpointRounding.AwayFromZero);
            if (tenths >= 600)
            {
                degrees += tenths / 600;
                tenths %= 600;
            }
            else if (tenths < 0)
            {
                tenths = 0;
            }

            return (degrees, tenths / 10, tenths % 10);
        }
    }
}
