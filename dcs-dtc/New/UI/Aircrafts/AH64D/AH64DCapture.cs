using DTC.New.Presets.V2.Aircrafts.AH64D;
using DTC.New.Presets.V2.Aircrafts.AH64D.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.UI.Aircrafts.AH64D;

internal class AH64DCapture
{
    private readonly AH64DPage page;
    private readonly AH64DConfiguration cfg;

    public AH64DCapture(AH64DPage page, AH64DConfiguration cfg)
    {
        this.page = page;
        this.cfg = cfg;
    }

    public void CaptureReceived(WaypointCaptureData data)
    {
        CaptureSteerpoints(data, cfg);
    }

    private void CaptureSteerpoints(WaypointCaptureData data, AH64DConfiguration cfg)
    {
        // The aircraft page creates each missing system before a capture runs.
        var capture = cfg.WaypointsCapture!;
        var waypoints = cfg.Waypoints!;
        var controlMeasures = cfg.ControlMeasures!;
        var targets = cfg.Targets!;

        foreach (var d in data.data)
        {
            // FromDCS returns null when DCS sends an empty coordinate.
            var dcsCoordinate = Coordinate.FromDCS(d.latitude, d.longitude);
            if (dcsCoordinate == null)
                continue;
            var coord = dcsCoordinate.ToDegreesMinutesThousandths();
            var wpt = new Waypoint();
            wpt.Latitude = coord.Lat;
            wpt.Longitude = coord.Lon;
            wpt.Elevation = int.Parse(d.elevation);
            wpt.Target = d.target;
            wpt.PointType = d.pointType ?? "";
            wpt.Identifier = d.identifier ?? "";
            wpt.Free = d.free?.ToUpper();

            // Captures from other aircraft send no point type.
            if (d.pointType == null)
            {
                if (!wpt.Target)
                {
                    wpt.PointType = "WP";
                    wpt.Identifier = "WP";
                }
                else
                {
                    wpt.PointType = "TG";
                    wpt.Identifier = "TG";
                }
            }

            if (wpt.PointType == "WP" || wpt.PointType == "HZ")
            {
                if (capture.NavPointsMode == SteerpointCaptureMode.AddToEndOfList)
                {
                    wpt.Sequence = waypoints.GetNextSequence();
                }
                else if (capture.NavPointsMode == SteerpointCaptureMode.AddToEndOfFirstGap)
                {
                    wpt.Sequence = waypoints.GetNextSequenceOfFirstGap();
                }
                else if (capture.NavPointsMode == SteerpointCaptureMode.AddToRange)
                {
                    wpt.Sequence = waypoints.GetNextSequenceFromSequence(
                        capture.NavPointsRangeFrom
                    );
                }
                wpt.Name = "STPT " + wpt.Sequence;
                waypoints.Add(wpt);
            }
            else if (wpt.PointType == "GC" || wpt.PointType == "FC" || wpt.PointType == "EC")
            {
                wpt.Sequence = controlMeasures.GetNextSequence();
                wpt.Name = "STPT " + wpt.Sequence;
                controlMeasures.Add(wpt);
            }
            else if (wpt.PointType == "TG" || wpt.PointType == "TH")
            {
                if (capture.TgtPointsMode == SteerpointCaptureMode.AddToEndOfList)
                {
                    wpt.Sequence = targets.GetNextSequence();
                }
                else if (capture.TgtPointsMode == SteerpointCaptureMode.AddToEndOfFirstGap)
                {
                    wpt.Sequence = targets.GetNextSequenceOfFirstGap();
                }
                else if (capture.TgtPointsMode == SteerpointCaptureMode.AddToRange)
                {
                    wpt.Sequence = targets.GetNextSequenceFromSequence(capture.TgtPointsRangeFrom);
                }
                wpt.Name = "TGT " + wpt.Sequence;
                wpt.Target = true;
                targets.Add(wpt);
            }
        }

        waypoints.ReorderBySequence();
        controlMeasures.ReorderBySequence();
        targets.ReorderBySequence();

        page.SavePreset();
        page.RefreshRoutePages();
    }
}
