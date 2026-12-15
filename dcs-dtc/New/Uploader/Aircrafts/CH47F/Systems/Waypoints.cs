using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.CH47F.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.CH47F;

public partial class CH47FUploader
{
    private void BuildWaypoints(bool pilot)
    {
        if (config.Waypoints == null || !config.Waypoints.HasWaypoints())
        {
            return;
        }
        if (upload.Waypoints)
        {
            UploadPointsAcp(config.Waypoints.Waypoints, true);
        }

        if (upload.Route)
        {
            var wptsToUpload = GetRouteWaypoints(config.Waypoints.Waypoints);
            if (wptsToUpload.Count > 0)
            {
                UploadPointsFpln(wptsToUpload, true);
            }
        }
    }

    /// <summary>
    /// Returns the CDU key for a character, or null for a character without a key, such as a
    /// space.
    /// </summary>
    private ICommand? CduKey(char c)
    {
        if (c == '.')
        {
            return CDU.BtnPoint;
        }
        return CDU.FindCommand("Btn" + c);
    }

    private void UploadPointsFpln(List<Waypoint> wptList, bool fullSync)
    {
        Cmd(CDU.CLR);
        Cmd(CDU.FPLN);
        Cmd(CDU.LSK_L6);
        Cmd(CDU.LSK_R1);
        Cmd(CDU.LSK_R1);
        Cmd(CDU.CLR);

        var submitted = 0;

        foreach (var wpt in wptList)
        {
            var slot = 5;

            if (submitted < 4)
            {
                slot = 2 + submitted;
            }
            else
            {
                Cmd(CDU.DOWN);
            }

            var x = RemoveCoordinateSymbols(wpt.Latitude);
            var y = RemoveCoordinateSymbols(wpt.Longitude);

            var cmd =
                x.Substring(0, 5)
                + "."
                + x.Substring(x.Length - 3, 3)
                + y.Substring(0, 6)
                + "."
                + y.Substring(y.Length - 3, 3);
            TypeText(cmd, CduKey);
            Cmd(CDU.GetCommand("LSK_L" + slot));
            submitted++;
        }
    }

    private void UploadPointsAcp(List<Waypoint> wptList, bool fullSync)
    {
        Cmd(CDU.CLR);
        Cmd(CDU.IDX);
        Cmd(CDU.LSK_L6);
        Cmd(CDU.LSK_L6);

        foreach (var wpt in wptList)
        {
            TypeText(wpt.Sequence.ToString(CultureInfo.InvariantCulture), CduKey);
            Cmd(CDU.LSK_L1);

            var x = RemoveCoordinateSymbols(wpt.Latitude);
            var y = RemoveCoordinateSymbols(wpt.Longitude);

            var cmd =
                x.Substring(0, 5)
                + "."
                + x.Substring(x.Length - 3, 3)
                + y.Substring(0, 6)
                + "."
                + y.Substring(y.Length - 3, 3);
            TypeText(cmd, CduKey);
            Cmd(CDU.LSK_L1);

            TypeText(wpt.Elevation.ToString(CultureInfo.InvariantCulture), CduKey);
            Cmd(CDU.LSK_L3);

            if (!string.IsNullOrEmpty(wpt.Name))
            {
                Cmd(CDU.SLASH);
                TypeText(wpt.Name, CduKey);
                Cmd(CDU.LSK_L2);
            }
        }
    }

    private List<Waypoint> GetRouteWaypoints(List<Waypoint> source)
    {
        if (!upload.Route || config.Route == null || config.Route.Route == null)
        {
            return source.ToList();
        }

        var route = config.Route.Route;

        if (
            route.Mode == RouteMode.UseRange
            && route.Waypoints != null
            && route.Waypoints.Count > 0
        )
        {
            var from = route.Waypoints[0];
            var to = route.Waypoints.Count > 1 ? route.Waypoints[1] : from;
            if (to < from)
            {
                (from, to) = (to, from);
            }

            return source
                .Where(w => w.Sequence >= from && w.Sequence <= to)
                .OrderBy(w => w.Sequence)
                .ToList();
        }

        if (
            route.Mode == RouteMode.UseSpecific
            && route.Waypoints != null
            && route.Waypoints.Count > 0
        )
        {
            var list = new List<Waypoint>();
            foreach (var seq in route.Waypoints)
            {
                var wpt = source.FirstOrDefault(w => w.Sequence == seq);
                if (wpt != null)
                {
                    list.Add(wpt);
                }
            }
            return list;
        }

        return source.ToList();
    }
}
