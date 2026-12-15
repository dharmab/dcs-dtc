using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.A10;

public partial class A10Uploader
{
    private void BuildWaypoints(bool pilot)
    {
        if (upload.Waypoints && config.Waypoints != null && config.Waypoints.HasWaypoints())
        {
            UploadPoints(config.Waypoints, true);
        }
    }

    /// <summary>
    /// Returns the CDU key for a character, or null for a character without a key.
    /// </summary>
    private ICommand? CduKey(char c)
    {
        return c switch
        {
            '.' or ',' => SYS.CDU_BTN_DOT,
            '/' => SYS.CDU_BTN_DIV,
            ' ' => SYS.CDU_BTN_SPACE,
            _ => SYS.FindCommand("CDU_BTN_" + c),
        };
    }

    private void UploadPoints(WaypointSystem<Waypoint> wptList, bool fullSync)
    {
        Cmd(SYS.CDU_BTN_CLR);
        Cmd(SYS.BTN_WP);
        Cmd(SYS.CDU_LSK_L3);

        Cmd(new CustomCommand($"SetInputFormat()"));

        var maxW = 0;
        foreach (var wpt in wptList.Waypoints)
        {
            if (wpt.Sequence > maxW)
            {
                maxW = wpt.Sequence;
            }
        }

        if (maxW > 0)
        {
            Cmd(new CustomCommand($"SetReqWptQty({Lua.Number(maxW)})"));
        }

        foreach (var wpt in wptList.Waypoints)
        {
            TypeText(wpt.Sequence.ToString(CultureInfo.InvariantCulture), CduKey);
            Cmd(SYS.CDU_LSK_L3);

            if (!string.IsNullOrEmpty(wpt.Name))
            {
                TypeText(Truncate(wpt.Name, 12), CduKey);
                Cmd(SYS.CDU_LSK_R3);
            }

            var x = RemoveCoordinateSymbols(wpt.Latitude);
            var y = RemoveCoordinateSymbols(wpt.Longitude);
            TypeText(x, CduKey);
            Cmd(SYS.CDU_LSK_L7);
            TypeText(y, CduKey);
            Cmd(SYS.CDU_LSK_L9);
            if (wpt.Elevation > 0)
            {
                TypeText(wpt.Elevation.ToString(CultureInfo.InvariantCulture), CduKey);
                Cmd(SYS.CDU_LSK_L5);
            }
        }
    }
}
