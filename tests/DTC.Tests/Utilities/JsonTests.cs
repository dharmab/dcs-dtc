using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.Tests.Utilities;

public class JsonTests
{
    [Fact]
    public void ReadsWaypointCaptureDataInTheFormatThatTheHookSends()
    {
        // DTCHook:sendToDTC in hook.lua writes booleans as strings and leaves a trailing comma.
        var json = """
            {"upload":"true","jetOnly":"true","data":[{"latitude":"N 41°36.123’","longitude":"E 041°36.123’","elevation":"100","target":"false","pp":"true","ppStation":2,"ppNumber":3},]}
            """;

        var data = Json.Deserialize<WaypointCaptureData>(json)!;

        Assert.True(data.upload);
        Assert.True(data.jetOnly);
        var wpt = Assert.Single(data.data);
        Assert.Equal("N 41°36.123’", wpt.latitude);
        Assert.Equal("100", wpt.elevation);
        Assert.False(wpt.target);
        Assert.True(wpt.pp);
        Assert.Equal(2, wpt.ppStation);
        Assert.Equal(3, wpt.ppNumber);
    }

    [Fact]
    public void WritesCoordinatesWithoutEscapingCharacters()
    {
        var json = Json.Serialize(new LatLon("N 41°36.123’", "E 041°36.123’"));

        Assert.Equal("""{"Lat":"N 41°36.123’","Lon":"E 041°36.123’"}""", json);
    }
}
