using DTC.New.Presets.V2.Aircrafts.KA50;
using DTC.New.Presets.V2.Aircrafts.KA50.Systems;
using DTC.New.UI.Base;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.UI.Aircrafts.KA50;

internal class KA50Capture : WaypointCapture<Waypoint, WaypointSystem>
{
    private readonly KA50Page page;
    private readonly KA50Configuration cfg;

    public KA50Capture(KA50Page page, KA50Configuration cfg)
    {
        this.page = page;
        this.cfg = cfg;
    }

    public void CaptureReceived(WaypointCaptureData data)
    {
        var configBefore = (KA50Configuration)cfg.Clone();
        // A Jet only capture changes a copy, so the preset keeps its points.
        var configAfter = data.jetOnly ? (KA50Configuration)cfg.Clone() : cfg;

        CaptureSteerpoints(data, configAfter);

        if (data.upload)
        {
            UploadCapture(configBefore, configAfter);
        }
    }

    private void CaptureSteerpoints(WaypointCaptureData data, KA50Configuration cfg)
    {
        foreach (var d in data.data)
        {
            // FromDCS returns null when DCS sends an empty coordinate.
            var dcsCoordinate = Coordinate.FromDCS(d.latitude, d.longitude);
            if (dcsCoordinate == null)
                continue;
            var coord = dcsCoordinate.ToDegreesMinutesTenths();
            var wpt = new Waypoint
            {
                Latitude = coord.Lat,
                Longitude = coord.Lon,
                Elevation = int.Parse(d.elevation),
                Target = false,
            };

            // The aircraft page creates each missing system before a capture runs.
            WaypointSystem wptSystem = cfg.Waypoints!;

            CommonAddWaypoint(wpt, cfg.WaypointsCapture!, wptSystem);
        }

        cfg.Waypoints!.Waypoints.RemoveAll(wpt =>
            wpt.Sequence < WaypointSystem.FirstSteerpoint
            || wpt.Sequence > WaypointSystem.LastSteerpoint
        );
        cfg.Waypoints.ReorderBySequence();

        page.SavePreset();
        page.GetWaypointsPage().RefreshList();
    }

    private void UploadCapture(KA50Configuration cfgBefore, KA50Configuration cfgAfter)
    {
        var cfgUpload = (KA50Configuration)cfgAfter.Clone();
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
        KA50Configuration cfgBefore,
        KA50Configuration cfgAfter,
        KA50Configuration cfgUpload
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
