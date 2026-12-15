using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.AV8B.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.AV8B;

public partial class AV8BUploader
{
    private void BuildWaypoints(bool pilot)
    {
        if (upload.Waypoints && config.Waypoints != null && config.Waypoints.HasWaypoints())
        {
            UploadPoints(config.Waypoints, true);
        }
    }

    /// <summary>
    /// Returns the UFC key for a character, or null for a character without a key, such as a
    /// space.
    /// </summary>
    private ICommand? UfcKey(char c)
    {
        return UFC.FindCommand("BTN" + c);
    }

    private void UploadPoints(WaypointSystem<Waypoint> wptList, bool fullSync)
    {
        Cmd(new CustomCommand($"SetLeftMfd()"));

        Cmd(MPCD.L2);

        var kuris = 1;
        foreach (var wpt in wptList.Waypoints)
        {
            TypeText(kuris.ToString(CultureInfo.InvariantCulture), UfcKey);
            Cmd(UFC.ENTER);
            Cmd(ODU.OPT2);

            var coord = Coordinate.Parse(wpt.Latitude, wpt.Longitude);
            var k = coord.ToDegreesMinutesSeconds();
            var X = RemoveCoordinateSymbols(k.Lat);
            var Y = RemoveCoordinateSymbols(k.Lon);

            TypeText(X, UfcKey);
            Cmd(UFC.ENTER);
            TypeText(Y, UfcKey);
            Cmd(UFC.ENTER);
            Cmd(ODU.OPT3);
            TypeText(wpt.Elevation.ToString(CultureInfo.InvariantCulture), UfcKey);
            Cmd(UFC.ENTER);
            Cmd(ODU.OPT1);
            kuris++;
        }

        Cmd(MPCD.L2);
    }
}
