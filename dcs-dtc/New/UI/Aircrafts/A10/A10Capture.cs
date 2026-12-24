using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using DTC.New.UI.Base;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.UI.Aircrafts.A10;

internal class A10Capture : WaypointCapture<Waypoint, WaypointSystem>
{
    private readonly A10Page page;
    private readonly A10Configuration cfg;

    public A10Capture(A10Page page, A10Configuration cfg)
    {
        this.page = page;
        this.cfg = cfg;
    }

    public void CaptureReceived(WaypointCaptureData data)
    {
        var configBefore = (A10Configuration)cfg.Clone();
        // A Jet only capture changes a copy, so the preset keeps its points.
        var configAfter = data.jetOnly ? (A10Configuration)cfg.Clone() : cfg;

        CaptureSteerpoints(data, configAfter);

        if (data.upload)
        {
            UploadCapture(configBefore, configAfter);
        }
    }

    private void CaptureSteerpoints(WaypointCaptureData data, A10Configuration cfg)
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

    private void UploadCapture(A10Configuration cfgBefore, A10Configuration cfgAfter)
    {
        var cfgUpload = (A10Configuration)cfgAfter.Clone();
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
        A10Configuration cfgBefore,
        A10Configuration cfgAfter,
        A10Configuration cfgUpload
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
