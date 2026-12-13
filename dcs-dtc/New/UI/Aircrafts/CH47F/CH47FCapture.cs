using DTC.New.Presets.V2.Aircrafts.CH47F;
using DTC.New.Presets.V2.Aircrafts.CH47F.Systems;
using DTC.New.UI.Base;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.UI.Aircrafts.CH47F;

internal class CH47FCapture : WaypointCapture<Waypoint, WaypointSystem>
{
    private readonly CH47FPage page;
    private readonly CH47FConfiguration cfg;

    public CH47FCapture(CH47FPage page, CH47FConfiguration cfg)
    {
        this.page = page;
        this.cfg = cfg;
    }

    public void CaptureReceived(WaypointCaptureData data)
    {
        var configBefore = (CH47FConfiguration)cfg.Clone();

        CaptureSteerpoints(data, cfg);

        if (data.upload)
        {
            UploadCapture(configBefore, cfg);
        }
    }

    private void CaptureSteerpoints(WaypointCaptureData data, CH47FConfiguration cfg)
    {
        foreach (var d in data.data)
        {
            // FromDCS returns null when DCS sends an empty coordinate.
            var dcsCoordinate = Coordinate.FromDCS(d.latitude, d.longitude);
            if (dcsCoordinate == null)
                continue;
            var coord = dcsCoordinate.ToF15EFormat();
            var wpt = new Waypoint
            {
                Latitude = coord.Lat,
                Longitude = coord.Lon,
                Elevation = int.Parse(d.elevation),
                Target = d.target,
            };

            // The aircraft page creates each missing system before a capture runs.
            CommonAddWaypoint(wpt, cfg.WaypointsCapture!, cfg.Waypoints!);
        }

        cfg.Waypoints!.ReorderBySequence();

        page.SavePreset();
        page.GetWaypointsPage().RefreshList();
    }

    private void UploadCapture(CH47FConfiguration cfgBefore, CH47FConfiguration cfgAfter)
    {
        var cfgUpload = (CH47FConfiguration)cfgAfter.Clone();
        cfgUpload.Upload = new UploadSystem();

        RemoveIdenticalSteerpoints(cfgBefore, cfgAfter, cfgUpload);

        // The configurations are clones of the preset, whose systems the aircraft page creates.
        if (cfgUpload.Waypoints!.Waypoints.Count > 0)
        {
            cfgUpload.Upload.Waypoints = true;
        }

        page.UploadToJet(cfgUpload, true);
    }

    private static void RemoveIdenticalSteerpoints(
        CH47FConfiguration cfgBefore,
        CH47FConfiguration cfgAfter,
        CH47FConfiguration cfgUpload
    )
    {
        var wptsToRemove = new List<Waypoint>();

        foreach (var wptAfter in cfgAfter.Waypoints!.Waypoints)
        {
            var wptBefore = cfgBefore.Waypoints!.GetBySequence(wptAfter.Sequence);
            if (wptBefore != null)
            {
                if (cfgAfter.Waypoints.IsEqual(wptBefore, wptAfter))
                {
                    wptsToRemove.Add(wptBefore);
                }
            }
        }

        foreach (var wpt in wptsToRemove)
        {
            var match = cfgUpload.Waypoints!.GetBySequence(wpt.Sequence);
            if (match != null)
            {
                cfgUpload.Waypoints.Waypoints.Remove(match);
            }
        }
    }
}
