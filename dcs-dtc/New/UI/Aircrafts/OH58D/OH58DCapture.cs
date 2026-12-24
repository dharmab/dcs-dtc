using DTC.New.Presets.V2.Aircrafts.OH58D;
using DTC.New.Presets.V2.Aircrafts.OH58D.Systems;
using DTC.New.UI.Base;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.UI.Aircrafts.OH58D;

internal class OH58DCapture : WaypointCapture<Waypoint, WaypointSystem>
{
    private readonly OH58DPage page;
    private readonly OH58DConfiguration cfg;

    public OH58DCapture(OH58DPage page, OH58DConfiguration cfg)
    {
        this.page = page;
        this.cfg = cfg;
    }

    public void CaptureReceived(WaypointCaptureData data)
    {
        var configBefore = (OH58DConfiguration)cfg.Clone();
        // A Jet only capture changes a copy, so the preset keeps its points.
        var configAfter = data.jetOnly ? (OH58DConfiguration)cfg.Clone() : cfg;

        CaptureSteerpoints(data, configAfter);

        if (data.upload)
        {
            UploadCapture(configBefore, configAfter);
        }
    }

    private void CaptureSteerpoints(WaypointCaptureData data, OH58DConfiguration cfg)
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
            WaypointSystem wptSystem = cfg.Waypoints!;

            CommonAddWaypoint(wpt, cfg.WaypointsCapture!, wptSystem);
        }

        cfg.Waypoints!.ReorderBySequence();

        page.SavePreset();
        page.GetWaypointsPage().RefreshList();
    }

    private void UploadCapture(OH58DConfiguration cfgBefore, OH58DConfiguration cfgAfter)
    {
        var cfgUpload = (OH58DConfiguration)cfgAfter.Clone();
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
        OH58DConfiguration cfgBefore,
        OH58DConfiguration cfgAfter,
        OH58DConfiguration cfgUpload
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
