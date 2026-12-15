using System.IO.Compression;
using System.Text;
using DTC.New.UI.Base.Systems.WaypointImport;
using DTC.New.UI.Base.Systems.WaypointImport.Types;

namespace DTC.Tests.UI.WaypointImport;

public class CombatFliteTests
{
    /// <summary>
    /// Creates a CombatFlite file: a zip archive with one entry.
    /// </summary>
    private static MemoryStream Zip(string content, string entryName = "mission.xml")
    {
        var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            var entry = zip.CreateEntry(entryName);
            using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
            writer.Write(content);
        }
        stream.Position = 0;
        return stream;
    }

    /// <summary>
    /// Creates a mission.xml with one route and one waypoint that contains the given elements.
    /// </summary>
    private static string MissionWithWaypoint(string waypointElements)
    {
        return $"""
            <Mission>
              <Route>
                <Name>Route</Name>
                <Aircraft><Type>F-16C_50</Type></Aircraft>
                <Waypoint>{waypointElements}</Waypoint>
              </Route>
            </Mission>
            """;
    }

    private const string ValidWaypoint =
        "<Name>WP</Name><Lat>41.6</Lat><Lon>41.6</Lon><Altitude>100</Altitude><TOT>10:00:00</TOT>";

    [Fact]
    public void ParseMatchesSnapshot()
    {
        var routes = CombatFlite.Parse(Zip(Fixtures.ReadCombatFlite("mission.xml")));

        Snapshot.MatchText(ImportRoutes.ToText(routes), "combatflite.txt");
    }

    [Fact]
    public void ParseReadsMissionXmlInAFolder()
    {
        var routes = CombatFlite.Parse(
            Zip(MissionWithWaypoint(ValidWaypoint), "folder/mission.xml")
        );

        Assert.Single(routes);
    }

    [Fact]
    public void ParseRejectsAFileThatIsNotAZipArchive()
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("not a zip archive"));

        var e = Assert.Throws<ImportFileException>(() => CombatFlite.Parse(stream));
        Assert.Equal("The file is not a valid CombatFlite file.", e.Message);
    }

    [Theory]
    [InlineData("other.xml", "<Mission />")]
    [InlineData("mission.xml", "")]
    [InlineData("mission.xml", "<Mission>")]
    public void ParseRejectsAnArchiveWithoutValidMissionXml(string entryName, string content)
    {
        var e = Assert.Throws<ImportFileException>(() =>
            CombatFlite.Parse(Zip(content, entryName))
        );
        Assert.Equal("The file is not a valid CombatFlite file.", e.Message);
    }

    [Fact]
    public void ParseRejectsAMissionWithoutRoutes()
    {
        var e = Assert.Throws<ImportFileException>(() => CombatFlite.Parse(Zip("<Mission />")));
        Assert.Equal("The CombatFlite file has no routes.", e.Message);
    }

    [Theory]
    [InlineData(
        "<Lat>41.6</Lat><Lon>41.6</Lon><Altitude>100</Altitude><TOT>10:00:00</TOT>",
        "Waypoint 1 of route Route has no Name element."
    )]
    [InlineData(
        "<Name>WP</Name><Lon>41.6</Lon><Altitude>100</Altitude><TOT>10:00:00</TOT>",
        "Waypoint 1 of route Route has no Lat element."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>41.6</Lat><Lon>41.6</Lon><TOT>10:00:00</TOT>",
        "Waypoint 1 of route Route has no Altitude element."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>41.6</Lat><Lon>41.6</Lon><Altitude>100</Altitude>",
        "Waypoint 1 of route Route has no TOT element."
    )]
    [InlineData(
        "<Name>WP</Name><Lat></Lat><Lon>41.6</Lon><Altitude>100</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid position: , 41.6."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>north</Lat><Lon>41.6</Lon><Altitude>100</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid position: north, 41.6."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>91</Lat><Lon>41.6</Lon><Altitude>100</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid position: 91, 41.6."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>41.6</Lat><Lon>-180.5</Lon><Altitude>100</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid position: 41.6, -180.5."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>NaN</Lat><Lon>41.6</Lon><Altitude>100</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid position: NaN, 41.6."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>41.6</Lat><Lon>41.6</Lon><Altitude>high</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid Altitude: high."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>41.6</Lat><Lon>41.6</Lon><Altitude>1e10</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid Altitude: 1e10."
    )]
    [InlineData(
        "<Name>WP</Name><Lat>41.6</Lat><Lon>41.6</Lon><Altitude>10000000000</Altitude><TOT />",
        "Waypoint 1 of route Route has an invalid Altitude: 10000000000."
    )]
    public void ParseRejectsAnInvalidWaypoint(string waypointElements, string message)
    {
        var mission = MissionWithWaypoint(waypointElements);

        var e = Assert.Throws<ImportFileException>(() => CombatFlite.Parse(Zip(mission)));
        Assert.Equal(message, e.Message);
    }

    [Fact]
    public void ParseRejectsARouteWithoutAnAircraftType()
    {
        var mission = MissionWithWaypoint(ValidWaypoint).Replace("<Type>F-16C_50</Type>", "");

        var e = Assert.Throws<ImportFileException>(() => CombatFlite.Parse(Zip(mission)));
        Assert.Equal("The aircraft of route Route has no Type element.", e.Message);
    }
}
