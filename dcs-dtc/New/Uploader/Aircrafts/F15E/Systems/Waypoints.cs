using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.F15E.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.F15E;

public partial class F15EUploader : Base.Uploader
{
    private void BuildWaypoints()
    {
        var routeA = WaypointsToUpload(upload.RouteA, config.RouteA);
        var routeB = WaypointsToUpload(upload.RouteB, config.RouteB);
        var routeC = WaypointsToUpload(upload.RouteC, config.RouteC);

        if (routeA == null && routeB == null && routeC == null)
        {
            return;
        }

        StartIf(InFrontCockpit());
        {
            BuildRoutes(UFC_PILOT, routeA, routeB, routeC);
        }
        EndIf();
        StartIf(InRearCockpit());
        {
            BuildRoutes(UFC_WSO, routeA, routeB, routeC);
        }
        EndIf();
    }

    /// <summary>
    /// Returns the waypoints of the route, or null if the route is not uploaded.
    /// </summary>
    private static List<Waypoint>? WaypointsToUpload(bool uploadRoute, WaypointSystem? route)
    {
        if (!uploadRoute || route == null || route.Waypoints.Count == 0)
        {
            return null;
        }
        return route.Waypoints;
    }

    private void BuildRoutes(
        Device ufc,
        List<Waypoint>? routeA,
        List<Waypoint>? routeB,
        List<Waypoint>? routeC
    )
    {
        if (routeA != null)
        {
            BuildWaypoints(ufc, routeA, "A");
        }

        if (routeB != null)
        {
            BuildWaypoints(ufc, routeB, "B");
        }

        if (routeC != null)
        {
            BuildWaypoints(ufc, routeC, "C");
        }

        InputFirstWP(ufc, routeA, routeB, routeC);
    }

    private void InputFirstWP(
        Device ufc,
        List<Waypoint>? routeA,
        List<Waypoint>? routeB,
        List<Waypoint>? routeC
    )
    {
        Waypoint wpt;
        string route;

        if (routeA != null)
        {
            wpt = routeA[0];
            route = "A";
        }
        else if (routeB != null)
        {
            wpt = routeB[0];
            route = "B";
        }
        else if (routeC != null)
        {
            wpt = routeC[0];
            route = "C";
        }
        else
        {
            return;
        }

        Cmd(ufc.GetCommand("MENU"));
        Cmd(Digits(ufc, wpt.Identifier.WaypointNumber));
        if (wpt.Target)
        {
            Cmd(ufc.GetCommand("DOT"));
        }
        if (wpt.Offset)
        {
            if (wpt.Target)
            {
                Cmd(Digits(ufc, 0));
            }
            Cmd(Digits(ufc, wpt.Identifier.WaypointOffsetNumber));
        }
        Cmd(ufc.GetCommand("SHF"));
        if (route == "A")
        {
            Cmd(ufc.GetCommand("D1"));
        }
        else if (route == "B")
        {
            Cmd(ufc.GetCommand("D3"));
        }
        else if (route == "C")
        {
            Cmd(ufc.GetCommand("D9"));
        }
        Cmd(ufc.GetCommand("PB10"));
    }

    private void InputDecimalDigits(Device ufc, string decimalString)
    {
        foreach (char c in decimalString)
        {
            if (c == '.')
            {
                Cmd(ufc.GetCommand("DOT"));
            }
            else
            {
                Cmd(Digits(ufc, c.ToString()));
            }
        }
    }

    private void InputRelativeLatOrLong(Device ufc, string direction, int value)
    {
        Cmd(ufc.GetCommand("SHF"));
        if (direction == "N" || direction == "E")
        {
            Cmd(ufc.GetCommand("D1"));
        }
        else if (direction == "S" || direction == "W")
        {
            Cmd(ufc.GetCommand("D3"));
        }
        InputDecimalDigits(ufc, value.ToString(CultureInfo.InvariantCulture));
    }

    private void BuildWaypoints(Device ufc, List<Waypoint> waypoints, string route)
    {
        Cmd(ufc.GetCommand("CLR"));
        Cmd(ufc.GetCommand("CLR"));
        Cmd(ufc.GetCommand("MENU"));
        Cmd(ufc.GetCommand("SHF"));
        Cmd(ufc.GetCommand("D3"));
        Cmd(ufc.GetCommand("PB10"));
        Cmd(ufc.GetCommand("PB10"));
        foreach (var wpt in waypoints)
        {
            string ufcString = "";

            if (!wpt.Offset)
            {
                Cmd(Digits(ufc, wpt.Identifier.WaypointNumber));
                ufcString = $"STR {wpt.Identifier.WaypointNumber}{route}";
            }
            else
            {
                if (wpt.Identifier.WaypointOffsetNumber > 1)
                {
                    // Go back to menu to reset coordinates mode if inputting multiple offset/aim points sequentially
                    Cmd(ufc.GetCommand("CLR"));
                    Cmd(ufc.GetCommand("CLR"));
                    Cmd(ufc.GetCommand("MENU"));
                    Cmd(ufc.GetCommand("SHF"));
                    Cmd(ufc.GetCommand("D3"));
                    Cmd(ufc.GetCommand("PB10"));
                    Cmd(ufc.GetCommand("PB10"));
                }
                //Enter Offset PT
                Cmd(Digits(ufc, wpt.Identifier.WaypointNumber));
                Cmd(ufc.GetCommand("DOT"));
                if (wpt.Target)
                {
                    Cmd(Digits(ufc, 0));
                    Cmd(Digits(ufc, wpt.Identifier.WaypointOffsetNumber));
                    ufcString =
                        $"STR {wpt.Identifier.WaypointNumber}.0{wpt.Identifier.WaypointOffsetNumber}{route}";
                }
                else
                {
                    Cmd(Digits(ufc, wpt.Identifier.WaypointOffsetNumber));
                    ufcString =
                        $"STR {wpt.Identifier.WaypointNumber}.{wpt.Identifier.WaypointOffsetNumber}{route}";
                }
            }

            Cmd(ufc.GetCommand("SHF"));
            if (route == "A")
            {
                Cmd(ufc.GetCommand("D1"));
            }
            else if (route == "B")
            {
                Cmd(ufc.GetCommand("D3"));
            }
            else if (route == "C")
            {
                Cmd(ufc.GetCommand("D9"));
            }
            Cmd(ufc.GetCommand("PB01"));
            Cmd(Wait(500));

            StartIf(UFCScratchPadDifferent(ufc, ufcString));
            {
                Cmd(ufc.GetCommand("CLR"));
                Cmd(ufc.GetCommand("CLR"));
                Cmd(Digits(ufc, wpt.Identifier.WaypointNumber)); // No need to account for offset or aim pts. Jet already handles that.
                Cmd(ufc.GetCommand("DOT"));
                Cmd(ufc.GetCommand("SHF"));
                if (route == "A")
                {
                    Cmd(ufc.GetCommand("D1"));
                }
                else if (route == "B")
                {
                    Cmd(ufc.GetCommand("D3"));
                }
                else if (route == "C")
                {
                    Cmd(ufc.GetCommand("D9"));
                }
                Cmd(ufc.GetCommand("PB01"));
                Cmd(Wait(500));
            }
            EndIf();
            StartIf(UFCScratchPadDifferent(ufc, ufcString));
            {
                Cmd(Digits(ufc, wpt.Identifier.WaypointNumber));
                Cmd(ufc.GetCommand("SHF"));
                if (route == "A")
                {
                    Cmd(ufc.GetCommand("D1"));
                }
                else if (route == "B")
                {
                    Cmd(ufc.GetCommand("D3"));
                }
                else if (route == "C")
                {
                    Cmd(ufc.GetCommand("D9"));
                }
                Cmd(ufc.GetCommand("PB01"));
            }
            EndIf();

            if (wpt.Target && !wpt.Offset)
            {
                Cmd(Digits(ufc, wpt.Identifier.WaypointNumber));
                Cmd(ufc.GetCommand("DOT"));
                Cmd(ufc.GetCommand("SHF"));
                if (route == "A")
                {
                    Cmd(ufc.GetCommand("D1"));
                }
                else if (route == "B")
                {
                    Cmd(ufc.GetCommand("D3"));
                }
                else if (route == "C")
                {
                    Cmd(ufc.GetCommand("D9"));
                }
                Cmd(ufc.GetCommand("PB01"));
            }

            if (wpt.Offset && wpt.UseRelativeOffsetBearingAndRange)
            {
                // A preset file can enable an offset that it sets to null. The uploader
                // enters the defaults that a new waypoint has.
                var bearingAndRange = wpt.RelativeOffsetBearingAndRange ?? new();
                Cmd(ufc.GetCommand("PB04"));
                Cmd(ufc.GetCommand("PB04"));
                InputDecimalDigits(
                    ufc,
                    bearingAndRange.Range.ToString(CultureInfo.InvariantCulture)
                );
                Cmd(ufc.GetCommand("PB02"));
                Cmd(Digits(ufc, bearingAndRange.Direction));
                Cmd(ufc.GetCommand("PB03"));
            }
            else if (wpt.Offset && wpt.UseRelativeOffsetLatLong)
            {
                var latLong = wpt.RelativeOffsetLatLong ?? new();
                Cmd(ufc.GetCommand("PB04"));
                Cmd(ufc.GetCommand("PB04"));
                Cmd(ufc.GetCommand("PB04"));
                InputCoordinate(
                    ufc,
                    latLong.LatitudeDirection
                        + (latLong.RelativeLatitude != 0 ? latLong.RelativeLatitude : 1)
                );
                Cmd(ufc.GetCommand("PB02"));
                InputCoordinate(
                    ufc,
                    latLong.LongitudeDirection
                        + (latLong.RelativeLongitude != 0 ? latLong.RelativeLongitude : 1)
                );
                Cmd(ufc.GetCommand("PB03"));
            }
            else
            {
                InputCoordinate(ufc, wpt.Latitude);
                Cmd(ufc.GetCommand("PB02"));

                InputCoordinate(ufc, wpt.Longitude);
                Cmd(ufc.GetCommand("PB03"));

                Cmd(Digits(ufc, wpt.MEA));
                Cmd(ufc.GetCommand("PB08"));
            }

            Cmd(Digits(ufc, wpt.Elevation));
            Cmd(ufc.GetCommand("PB07"));
        }
    }

    private Condition UFCScratchPadDifferent(Device ufc, string str)
    {
        return new Condition($"UFCScratchPadDifferent('{ufc.Name}', '{str}')");
    }
}
