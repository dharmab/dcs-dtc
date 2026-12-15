using System.Xml;
using System.Xml.Linq;
using DTC.Utilities;

namespace DTC.New.UI.Base.Systems.WaypointImport.Types;

public class CombatFliteXML
{
    public static ImportRoute[]? Import()
    {
        var path = DTCOpenFileDialog.Open(
            new Tuple<string, string>[] { new("CombatFlite XML Export files", "*.xml") }
        );

        if (path == null)
            return null;

        var content = File.ReadAllText(path);

        try
        {
            return Parse(content);
        }
        catch (ImportFileException e)
        {
            DTCMessageBox.ShowError(e.Message);
            return null;
        }
    }

    /// <summary>
    /// Reads the routes from the text of a CombatFlite XML Export file. Throws
    /// ImportFileException with a message for the user if the file is not valid.
    /// </summary>
    internal static ImportRoute[] Parse(string content)
    {
        const string invalidFile = "The file is not a valid CombatFlite XML Export file.";

        XDocument xmlDoc;
        try
        {
            xmlDoc = XDocument.Parse(content);
        }
        catch (XmlException)
        {
            throw new ImportFileException(invalidFile);
        }

        var routes = xmlDoc.Descendants(XName.Get("Waypoints"));
        if (routes == null || routes.Count() == 0)
        {
            throw new ImportFileException("The CombatFlite XML Export file has no routes.");
        }

        var cfRoutes = routes
            .Select(
                (r, routeIndex) =>
                {
                    var name = "Route " + routeIndex;
                    return new ImportRoute
                    {
                        Name = name,
                        Aircraft = "Unknown",
                        Waypoints = r.Descendants(XName.Get("Waypoint"))
                            .Select((w, index) => ParseWaypoint(w, index + 1, name))
                            .ToArray(),
                    };
                }
            )
            .ToArray();

        Array.Sort(cfRoutes, (a, b) => a.Name.CompareTo(b.Name));

        return cfRoutes;
    }

    private static ImportWaypoint ParseWaypoint(XElement waypoint, int sequence, string routeName)
    {
        var owner = $"Waypoint {sequence} of {routeName}";
        var position = ImportValues.Element(waypoint, "Position", owner);

        return new ImportWaypoint
        {
            Sequence = sequence,
            Name = ImportValues.Value(waypoint, "Name", owner),
            Coordinate = ImportValues.Position(position, "Latitude", "Longitude", owner),
            Elevation = ImportValues.Elevation(position, "Altitude", owner),
            TimeOverSteerpoint = "00:00:00",
        };
    }
}
