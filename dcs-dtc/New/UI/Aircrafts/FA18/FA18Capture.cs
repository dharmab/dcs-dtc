using DTC.New.Presets.V2.Aircrafts.FA18;
using DTC.New.Presets.V2.Aircrafts.FA18.Systems;
using DTC.New.UI.Base;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.UI.Aircrafts.FA18;

internal class FA18Capture : WaypointCapture<Waypoint, WaypointSystem>
{
    private readonly FA18Page page;
    private readonly FA18Configuration cfg;

    public FA18Capture(FA18Page page, FA18Configuration cfg)
    {
        this.page = page;
        this.cfg = cfg;
    }

    public void CaptureReceived(WaypointCaptureData data)
    {
        if (data.resetAllPP)
        {
            page.GetPrePlannedPage().ResetAllPP();
            return;
        }

        var configBefore = (FA18Configuration)cfg.Clone();
        // A Jet only capture changes a copy, so the preset keeps its points.
        var configAfter = data.jetOnly ? (FA18Configuration)cfg.Clone() : cfg;

        CapturePP(data.data, configAfter, configBefore);
        CaptureSteerpoints(data, configAfter);

        if (data.upload)
        {
            UploadCapture(configBefore, configAfter);
        }
    }

    private void CapturePP(
        WaypointCaptureWptData[] data,
        FA18Configuration cfg,
        FA18Configuration cfgBefore
    )
    {
        // The aircraft page creates each missing system before a capture runs.
        var prePlanned = cfg.PrePlanned!;
        var prePlannedBefore = cfgBefore.PrePlanned!;

        foreach (var d in data)
        {
            if (!d.pp)
                continue;
            // FromDCS returns null when DCS sends an empty coordinate.
            var dcsCoordinate = Coordinate.FromDCS(d.latitude, d.longitude);
            if (dcsCoordinate == null)
                continue;
            var coord = dcsCoordinate.ToHornetPreplannedFormat();
            var elevation = int.Parse(d.elevation);
            prePlanned.Stations[d.ppStation].PP[d.ppNumber] = new PrePlannedCoordinate()
            {
                Lat = coord.Lat,
                Lon = coord.Lon,
                Elev = elevation,
                Enabled = true,
            };
            prePlannedBefore.Stations[d.ppStation].PP[d.ppNumber] = new PrePlannedCoordinate();
        }

        page.SavePreset();
        page.GetPrePlannedPage().RefreshStations();
    }

    private void CaptureSteerpoints(WaypointCaptureData data, FA18Configuration cfg)
    {
        foreach (var d in data.data)
        {
            if (d.pp)
                continue;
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

    private void UploadCapture(FA18Configuration cfgBefore, FA18Configuration cfgAfter)
    {
        var cfgUpload = (FA18Configuration)cfgAfter.Clone();
        cfgUpload.Upload = new UploadSystem();

        RemoveIdenticalPrePlanned(cfgBefore, cfgAfter, cfgUpload);
        RemoveIdenticalSteerpoints(cfgBefore, cfgAfter, cfgUpload);

        // The configurations are clones of the preset, whose systems the aircraft page creates.
        if (cfgUpload.PrePlanned!.HasAnyPPEnabled())
        {
            cfgUpload.Upload.PrePlanned = true;
        }

        if (cfgUpload.Waypoints!.Waypoints.Count > 0)
        {
            cfgUpload.Upload.Waypoints = true;
        }

        page.UploadToJet(cfgUpload);
    }

    private static void RemoveIdenticalPrePlanned(
        FA18Configuration cfgBefore,
        FA18Configuration cfgAfter,
        FA18Configuration cfgUpload
    )
    {
        var stationsBefore = cfgBefore.PrePlanned!.Stations;
        var stationsAfter = cfgAfter.PrePlanned!.Stations;
        var stationsToUpload = cfgUpload.PrePlanned!.Stations;

        foreach (var stationKV in stationsAfter)
        {
            var stationAfter = stationKV.Value;
            foreach (var ppKV in stationAfter.PP)
            {
                var ppAfter = ppKV.Value;
                var ppBefore = stationsBefore[stationKV.Key].PP[ppKV.Key];
                if (ppBefore != null)
                {
                    if (ppBefore.IsEqual(ppAfter))
                    {
                        stationsToUpload[stationKV.Key].PP[ppKV.Key].Enabled = false;
                    }
                }
            }
        }
    }

    private static void RemoveIdenticalSteerpoints(
        FA18Configuration cfgBefore,
        FA18Configuration cfgAfter,
        FA18Configuration cfgUpload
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
