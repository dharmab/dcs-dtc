using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using DTC.Utilities;

namespace DTC.New.UI.Base.Systems.WaypointImport.Types;

public class CombatFlite
{
    private const string InvalidFile = "The file is not a valid CombatFlite file.";

    public static ImportRoute[]? Import()
    {
        var path = DTCOpenFileDialog.Open(
            new Tuple<string, string>[] { new("CombatFlite files", "*.cf") }
        );

        if (path == null)
            return null;

        try
        {
            using var stream = File.OpenRead(path);
            return Parse(stream);
        }
        catch (FileNotFoundException)
        {
            DTCMessageBox.ShowError("File was not found.");
            return null;
        }
        catch (ImportFileException e)
        {
            DTCMessageBox.ShowError(e.Message);
            return null;
        }
    }

    /// <summary>
    /// Reads the routes from a CombatFlite mission file, which is a zip archive that contains
    /// mission.xml. Throws ImportFileException with a message for the user if the file is not
    /// valid.
    /// </summary>
    internal static ImportRoute[] Parse(Stream stream)
    {
        ZipArchive zipFile;

        try
        {
            zipFile = new ZipArchive(stream, ZipArchiveMode.Read);
        }
        catch (InvalidDataException)
        {
            throw new ImportFileException(InvalidFile);
        }

        var entry = zipFile
            .Entries.Where(x => x.Name.Equals("mission.xml", StringComparison.InvariantCulture))
            .FirstOrDefault();
        if (entry == null)
        {
            throw new ImportFileException(InvalidFile);
        }

        var reader = new StreamReader(entry.Open(), Encoding.UTF8);
        var content = reader.ReadToEnd();
        reader.Close();

        zipFile.Dispose();

        if (string.IsNullOrEmpty(content))
        {
            throw new ImportFileException(InvalidFile);
        }

        XDocument xmlDoc;
        try
        {
            xmlDoc = XDocument.Parse(content);
        }
        catch (XmlException)
        {
            throw new ImportFileException(InvalidFile);
        }

        var routes = xmlDoc.Descendants(XName.Get("Route"));
        if (routes == null || routes.Count() == 0)
        {
            throw new ImportFileException("The CombatFlite file has no routes.");
        }

        ImportRoute[] cfRoutes;

        try
        {
            cfRoutes = routes
                .Select(r => new ImportRoute
                {
                    Name = r.Descendants(XName.Get("Name")).First().Value,
                    Aircraft = r.Descendants(XName.Get("Aircraft"))
                        .First()
                        .Descendants(XName.Get("Type"))
                        .First()
                        .Value,
                    Waypoints = r.Descendants(XName.Get("Waypoint"))
                        .Select(
                            (w, index) =>
                                new ImportWaypoint
                                {
                                    Sequence = index + 1,
                                    Name = w.Descendants(XName.Get("Name")).First().Value,
                                    Coordinate = Coordinate.FromDCS(
                                        w.Descendants(XName.Get("Lat")).First().Value,
                                        w.Descendants(XName.Get("Lon")).First().Value
                                    ) ?? throw new XmlException("A waypoint has no position."),
                                    Elevation = (int)
                                        decimal.Parse(
                                            w.Descendants(XName.Get("Altitude")).First().Value,
                                            CultureInfo.InvariantCulture
                                        ),
                                    TimeOverSteerpoint = ParseTOT(
                                        w.Descendants(XName.Get("TOT")).First().Value
                                    ),
                                }
                        )
                        .ToArray(),
                })
                .ToArray();
        }
        catch (XmlException)
        {
            throw new ImportFileException("The CombatFlite file is not valid.");
        }

        Array.Sort(cfRoutes, (a, b) => a.Name.CompareTo(b.Name));

        return cfRoutes;
    }

    private static string ParseTOT(string value)
    {
        string result = "";

        try
        {
            result = DateTime.Parse(value, CultureInfo.CurrentCulture).ToString("HH:mm:ss");
        }
        catch
        {
            try
            {
                result = DateTime
                    .Parse(value, CultureInfo.GetCultureInfo("en-US"))
                    .ToString("HH:mm:ss");
            }
            catch { }
        }

        return result;
    }
}
