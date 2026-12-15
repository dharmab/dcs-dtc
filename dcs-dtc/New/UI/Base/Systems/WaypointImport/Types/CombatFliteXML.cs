using System.Globalization;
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

        ImportRoute[] cfRoutes;

        try
        {
            cfRoutes = routes
                .Select(
                    (r, routeIndex) =>
                        new ImportRoute
                        {
                            Name = "Route " + routeIndex++,
                            Aircraft = "Unknown",
                            Waypoints = r.Descendants(XName.Get("Waypoint"))
                                .Select(
                                    (w, index) =>
                                        new ImportWaypoint
                                        {
                                            Sequence = index + 1,
                                            Name = w.Descendants(XName.Get("Name")).First().Value,
                                            Coordinate = Coordinate.FromDCS(
                                                w.Descendants(XName.Get("Position"))
                                                    .First()
                                                    .Descendants(XName.Get("Latitude"))
                                                    .First()
                                                    .Value,
                                                w.Descendants(XName.Get("Position"))
                                                    .First()
                                                    .Descendants(XName.Get("Longitude"))
                                                    .First()
                                                    .Value
                                            )
                                                ?? throw new XmlException(
                                                    "A waypoint has no position."
                                                ),
                                            Elevation = (int)
                                                decimal.Parse(
                                                    w.Descendants(XName.Get("Position"))
                                                        .First()
                                                        .Descendants(XName.Get("Altitude"))
                                                        .First()
                                                        .Value,
                                                    CultureInfo.InvariantCulture
                                                ),
                                            TimeOverSteerpoint = "00:00:00",
                                        }
                                )
                                .ToArray(),
                        }
                )
                .ToArray();
        }
        catch (XmlException)
        {
            throw new ImportFileException("The CombatFlite XML Export file is not valid.");
        }

        Array.Sort(cfRoutes, (a, b) => a.Name.CompareTo(b.Name));

        return cfRoutes;
    }
}
