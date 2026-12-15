using System.Globalization;
using System.Xml.Linq;
using DTC.Utilities;

namespace DTC.New.UI.Base.Systems.WaypointImport;

/// <summary>
/// Reads values from the XML of an imported file. Each method throws ImportFileException with a
/// message that names the element, so the import dialog can show it.
/// </summary>
internal static class ImportValues
{
    /// <summary>
    /// Returns the first descendant of <paramref name="parent"/> with the given name.
    /// <paramref name="owner"/> describes the parent in the error message, such as "Route Viper 1".
    /// </summary>
    public static XElement Element(XElement parent, string name, string owner)
    {
        return parent.Descendants(XName.Get(name)).FirstOrDefault()
            ?? throw new ImportFileException($"{owner} has no {name} element.");
    }

    public static string Value(XElement parent, string name, string owner)
    {
        return Element(parent, name, owner).Value;
    }

    /// <summary>
    /// Reads a position from latitude and longitude elements that contain decimal degrees.
    /// </summary>
    public static Coordinate Position(
        XElement parent,
        string latitudeName,
        string longitudeName,
        string owner
    )
    {
        var lat = Value(parent, latitudeName, owner);
        var lon = Value(parent, longitudeName, owner);

        // Coordinate.FromDCS throws for text that is not a number, and CoordinateSharp throws
        // for a value out of range, so both are checked here first.
        var latIsValid = TryParseDegrees(lat, 90);
        var lonIsValid = TryParseDegrees(lon, 180);
        if (!latIsValid || !lonIsValid)
        {
            throw new ImportFileException($"{owner} has an invalid position: {lat}, {lon}.");
        }

        return Coordinate.FromDCS(lat, lon)
            ?? throw new ImportFileException($"{owner} has an invalid position: {lat}, {lon}.");
    }

    /// <summary>
    /// Reads an elevation and truncates it to whole units.
    /// </summary>
    public static int Elevation(XElement parent, string name, string owner)
    {
        var value = Value(parent, name, owner);
        var isNumber = decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var elevation
        );
        var fitsInInt = isNumber && elevation > int.MinValue - 1M && elevation < int.MaxValue + 1M;
        if (!fitsInInt)
        {
            throw new ImportFileException($"{owner} has an invalid {name}: {value}.");
        }
        return (int)elevation;
    }

    private static bool TryParseDegrees(string value, double limit)
    {
        var isNumber = double.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out var degrees
        );
        return isNumber && Math.Abs(degrees) <= limit;
    }
}
