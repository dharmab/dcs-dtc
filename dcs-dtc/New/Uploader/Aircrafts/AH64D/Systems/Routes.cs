using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.AH64D.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.AH64D;

public partial class AH64DUploader
{
    private void BuildRoutes(bool pilot)
    {
        if (
            !upload.Routes
            || config.Routes == null
            || config.Routes.Routes == null
            || config.Routes.Routes.Count == 0
        )
        {
            return;
        }

        MFDDevice display = pilot ? MFD_PLT_RIGHT : MFD_CPG_RIGHT;
        KUDevice keyboard = pilot ? KU_PILOT : KU_CPG;

        Cmd(display.TSD);
        Cmd(display.B5);

        foreach (var route in config.Routes.Routes)
        {
            var wpts = GetWaypointsFromRoute(route);

            Cmd(display.B6);
            Cmd(display.B2);

            Cmd(display.L5);

            if (
                route.Code == RouteCode.India
                || route.Code == RouteCode.Lima
                || route.Code == RouteCode.Oscar
                || route.Code == RouteCode.Romeo
                || route.Code == RouteCode.Tango
            )
            {
                Cmd(display.B3);
            }

            if (route.Code == RouteCode.Alpha || route.Code == RouteCode.India)
            {
                Cmd(display.T1);
            }
            if (route.Code == RouteCode.Bravo || route.Code == RouteCode.Lima)
            {
                Cmd(display.T2);
            }
            if (route.Code == RouteCode.Delta || route.Code == RouteCode.Oscar)
            {
                Cmd(display.T3);
            }
            if (route.Code == RouteCode.Echo || route.Code == RouteCode.Romeo)
            {
                Cmd(display.T4);
            }
            if (route.Code == RouteCode.Hotel || route.Code == RouteCode.Tango)
            {
                Cmd(display.T5);
            }

            Cmd(display.L4);

            if (route.Code == RouteCode.Alpha || route.Code == RouteCode.India)
            {
                Cmd(display.T1);
            }
            if (route.Code == RouteCode.Bravo || route.Code == RouteCode.Lima)
            {
                Cmd(display.T2);
            }
            if (route.Code == RouteCode.Delta || route.Code == RouteCode.Oscar)
            {
                Cmd(display.T3);
            }
            if (route.Code == RouteCode.Echo || route.Code == RouteCode.Romeo)
            {
                Cmd(display.T4);
            }
            if (route.Code == RouteCode.Hotel || route.Code == RouteCode.Tango)
            {
                Cmd(display.T5);
            }

            Cmd(display.B6);

            Cmd(display.L2);

            foreach (var wpt in wpts)
            {
                Cmd(display.R1);
                Cmd(display.L1);
                Cmd(
                    Keyboard(
                        keyboard,
                        wpt.GetDCSPointType()
                            + wpt.Sequence.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')
                    )
                );
                Cmd(keyboard.ENTER);
                Cmd(ClickEnd(display));
            }
        }

        Cmd(display.B5);
    }

    private List<Waypoint> GetWaypointsFromRoute(Route route)
    {
        var wpts = new List<Waypoint>();
        // A route refers to the preset's points, even when they are not uploaded.
        var waypoints = config.Waypoints ?? new WaypointSystem();
        var controlMeasures = config.ControlMeasures ?? new ControlMeasures();
        if (route.Mode == RouteMode.UseAll)
        {
            if (route.IncludeAllWaypoints || route.IncludeAllHazards)
            {
                wpts.AddRange(
                    waypoints.Waypoints.Where(
                        (w) =>
                        {
                            return (
                                    route.IncludeAllWaypoints
                                    && w.PointType == PointType.Waypoint.Code
                                )
                                || (
                                    route.IncludeAllHazards && w.PointType == PointType.Hazard.Code
                                );
                        }
                    )
                );
            }
            if (route.IncludeAllControlMeasures)
            {
                wpts.AddRange(controlMeasures.Waypoints);
            }
        }
        else if (route.Mode == RouteMode.UseRange && route.Waypoints?.Count > 0)
        {
            var start = route.Waypoints[0];
            var end = -1;
            if (route.Waypoints.Count > 1)
            {
                end = route.Waypoints[1];
            }
            if (end == -1)
            {
                end = waypoints.GetLastAllowedSequence();
            }

            foreach (var wpt in waypoints.Waypoints)
            {
                if (wpt.Sequence >= start && wpt.Sequence <= end)
                {
                    wpts.Add(wpt);
                }
            }
            foreach (var wpt in controlMeasures.Waypoints)
            {
                if (wpt.Sequence >= start && wpt.Sequence <= end)
                {
                    wpts.Add(wpt);
                }
            }
        }
        else if (route.Mode == RouteMode.UseSpecific && route.Waypoints != null)
        {
            // A waypoint is used before a control measure with the same sequence number.
            var points = waypoints.Waypoints.Concat(controlMeasures.Waypoints);
            wpts.AddRange(SelectBySequence(points, route.Waypoints));
        }
        return wpts;
    }
}
