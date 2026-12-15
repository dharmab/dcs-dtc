using DTC.New.UI.Base.Systems.WaypointImport;
using DTC.New.UI.Base.Systems.WaypointImport.Types;

namespace DTC.Tests.UI.WaypointImport;

public class CombatFliteXMLTests
{
    private static string Waypoints(string waypointElements)
    {
        return $"<Export><Waypoints><Waypoint>{waypointElements}</Waypoint></Waypoints></Export>";
    }

    private const string ValidWaypoint =
        "<Name>WP</Name><Position><Latitude>41.6</Latitude><Longitude>41.6</Longitude><Altitude>100</Altitude></Position>";

    [Fact]
    public void ParseMatchesSnapshot()
    {
        var routes = CombatFliteXML.Parse(Fixtures.ReadCombatFlite("export.xml"));

        Snapshot.MatchText(ImportRoutes.ToText(routes), "combatflite-xml.txt");
    }

    // Records a bug: the routes are sorted by name as strings, so Route 10 comes before Route 2.
    [Fact]
    public void ParseSortsRouteNamesAsStrings()
    {
        var oneRoute = $"<Waypoints><Waypoint>{ValidWaypoint}</Waypoint></Waypoints>";
        var content = "<Export>" + string.Concat(Enumerable.Repeat(oneRoute, 11)) + "</Export>";

        var routes = CombatFliteXML.Parse(content);

        Assert.Equal(
            new[]
            {
                "Route 0",
                "Route 1",
                "Route 10",
                "Route 2",
                "Route 3",
                "Route 4",
                "Route 5",
                "Route 6",
                "Route 7",
                "Route 8",
                "Route 9",
            },
            routes.Select(r => r.Name)
        );
    }

    [Fact]
    public void ParseRejectsInvalidXml()
    {
        var e = Assert.Throws<ImportFileException>(() => CombatFliteXML.Parse("<Export>"));
        Assert.Equal("The file is not a valid CombatFlite XML Export file.", e.Message);
    }

    [Fact]
    public void ParseRejectsAFileWithoutRoutes()
    {
        var e = Assert.Throws<ImportFileException>(() => CombatFliteXML.Parse("<Export />"));
        Assert.Equal("The CombatFlite XML Export file has no routes.", e.Message);
    }

    [Theory]
    [InlineData(
        "<Position><Latitude>41.6</Latitude><Longitude>41.6</Longitude><Altitude>100</Altitude></Position>",
        "Waypoint 1 of Route 0 has no Name element."
    )]
    [InlineData("<Name>WP</Name>", "Waypoint 1 of Route 0 has no Position element.")]
    [InlineData(
        "<Name>WP</Name><Position><Latitude>41.6</Latitude><Longitude>41.6</Longitude></Position>",
        "Waypoint 1 of Route 0 has no Altitude element."
    )]
    [InlineData(
        "<Name>WP</Name><Position><Latitude></Latitude><Longitude>41.6</Longitude><Altitude>100</Altitude></Position>",
        "Waypoint 1 of Route 0 has an invalid position: , 41.6."
    )]
    [InlineData(
        "<Name>WP</Name><Position><Latitude>north</Latitude><Longitude>41.6</Longitude><Altitude>100</Altitude></Position>",
        "Waypoint 1 of Route 0 has an invalid position: north, 41.6."
    )]
    [InlineData(
        "<Name>WP</Name><Position><Latitude>41.6</Latitude><Longitude>181</Longitude><Altitude>100</Altitude></Position>",
        "Waypoint 1 of Route 0 has an invalid position: 41.6, 181."
    )]
    [InlineData(
        "<Name>WP</Name><Position><Latitude>41.6</Latitude><Longitude>41.6</Longitude><Altitude>high</Altitude></Position>",
        "Waypoint 1 of Route 0 has an invalid Altitude: high."
    )]
    public void ParseRejectsAnInvalidWaypoint(string waypointElements, string message)
    {
        var e = Assert.Throws<ImportFileException>(() =>
            CombatFliteXML.Parse(Waypoints(waypointElements))
        );
        Assert.Equal(message, e.Message);
    }
}
