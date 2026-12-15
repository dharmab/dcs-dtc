using DTC.New.Presets.V2.Aircrafts.F16.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities.Extensions;

namespace DTC.New.Uploader.Aircrafts.F16;

public partial class F16Uploader
{
    public void BuildWaypoints()
    {
        if (
            !upload.Waypoints
            || config.Waypoints == null
            || config.Waypoints.Waypoints == null
            || config.Waypoints.Waypoints.Count == 0
        )
            return;

        BuildWaypoints(config.Waypoints.Waypoints);
        BuildVIP(config.Waypoints.Waypoints);
        BuildVRP(config.Waypoints.Waypoints);
    }

    private void BuildWaypoints(List<Waypoint> wpts)
    {
        Cmd(UFC.RTN);
        Cmd(UFC.RTN);
        Cmd(UFC.LIST);
        Cmd(UFC.D1);
        Cmd(UFC.SEQ);

        foreach (var wpt in wpts)
        {
            Cmd(Digits(UFC.D, wpt.Sequence));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Coord(wpt.Latitude);
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Coord(wpt.Longitude);
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            if (wpt.Elevation < 0)
            {
                Cmd(UFC.D0);
            }

            Cmd(Digits(UFC.D, wpt.Elevation));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            if (wpt.TimeOverSteerpoint != null)
            {
                Time(wpt.TimeOverSteerpoint);
                Cmd(UFC.ENTR);
            }

            Cmd(UFC.DOWN);

            if (wpt.UseOA)
            {
                // A preset file can enable an offset without one. The edit panel enters
                // a missing value as 0, so the uploader does too.
                BuildOA(wpt, wpt.OffsetAimpoint1 ?? new Offset());
                BuildOA(wpt, wpt.OffsetAimpoint2 ?? new Offset());
                Cmd(UFC.SEQ);
                Cmd(UFC.SEQ);
            }
        }

        Cmd(UFC.D1);
        Cmd(UFC.ENTR);
        Cmd(UFC.RTN);
    }

    private void BuildOA(Waypoint wpt, Offset offset)
    {
        Cmd(UFC.SEQ);
        Cmd(Digits(UFC.D, wpt.Sequence));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, IntegerString(offset.Range)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, DecimalString(offset.Bearing)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        if (offset.Elevation < 0)
        {
            Cmd(UFC.D0);
            Cmd(UFC.D0);
        }

        Cmd(Digits(UFC.D, IntegerString(Math.Abs(offset.Elevation))));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);
    }

    private void BuildVIP(List<Waypoint> wpts)
    {
        Waypoint? wpt = null;
        foreach (var w in wpts)
        {
            if (w.UseVIP)
            {
                wpt = w;
            }
        }

        if (wpt == null)
            return;

        Cmd(UFC.RTN);
        Cmd(UFC.RTN);
        Cmd(UFC.LIST);
        Cmd(UFC.D3);
        Cmd(Wait());

        If(IsVIPtoTGTNotSelected(), UFC.SEQ);
        If(IsVIPtoTGTNotHighlighted(), UFC.D0);

        BuildVIPDetail(wpt, wpt.VIPtoTGT ?? new Offset());
        Cmd(UFC.SEQ);

        If(IsVIPtoPUPNotHighlighted(), UFC.D0);

        BuildVIPDetail(wpt, wpt.VIPtoPUP ?? new Offset());
        Cmd(UFC.SEQ);
        Cmd(UFC.RTN);
    }

    private void BuildVIPDetail(Waypoint wpt, Offset offset)
    {
        Cmd(UFC.DOWN);
        Cmd(Digits(UFC.D, wpt.Sequence));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, DecimalString(offset.Bearing)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, DecimalString(offset.Range)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        if (offset.Elevation < 0)
        {
            Cmd(UFC.D0);
            Cmd(UFC.D0);
        }

        Cmd(Digits(UFC.D, IntegerString(Math.Abs(offset.Elevation))));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);
    }

    private void BuildVRP(List<Waypoint> wpts)
    {
        Waypoint? wpt = null;
        foreach (var w in wpts)
        {
            if (w.UseVRP)
            {
                wpt = w;
            }
        }

        if (wpt == null)
            return;

        Cmd(UFC.RTN);
        Cmd(UFC.RTN);
        Cmd(UFC.LIST);
        Cmd(UFC.D9);
        Cmd(Wait());

        If(IsTGTtoVRPNotSelected(), UFC.SEQ);
        If(IsTGTtoVRPNotHighlighted(), UFC.D0);

        BuildVRPDetail(wpt, wpt.TGTtoVRP ?? new Offset());
        Cmd(UFC.SEQ);

        If(IsTGTtoPUPNotHighlighted(), UFC.D0);

        BuildVRPDetail(wpt, wpt.TGTtoPUP ?? new Offset());
        Cmd(UFC.SEQ);
        Cmd(UFC.RTN);
    }

    private void BuildVRPDetail(Waypoint wpt, Offset offset)
    {
        Cmd(UFC.DOWN);
        Cmd(Digits(UFC.D, wpt.Sequence));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, DecimalString(offset.Bearing)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, IntegerString(offset.Range)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        if (offset.Elevation < 0)
        {
            Cmd(UFC.D0);
            Cmd(UFC.D0);
        }

        Cmd(Digits(UFC.D, IntegerString(Math.Abs(offset.Elevation))));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);
    }

    private void Coord(string coord)
    {
        // A coordinate is a direction and numbers separated by a space, e.g. N 41°36.123’.
        var parts = coord.Replace("°", "").Replace("’", "").Split(' ');
        var direction = parts[0];
        var numbers = parts[1].Replace(".", "");

        if (direction == "N")
        {
            Cmd(UFC.D2);
        }
        else if (direction == "S")
        {
            Cmd(UFC.D8);
        }
        else if (direction == "E")
        {
            Cmd(UFC.D6);
        }
        else if (direction == "W")
        {
            Cmd(UFC.D4);
        }

        Cmd(Digits(UFC.D, numbers));
    }

    private void Time(string time)
    {
        time = time.Replace(":", "");
        while (time[0] == '0' && time.Length > 1)
            time = time.Substring(1);
        Cmd(Digits(UFC.D, time));
    }

    private Condition IsVIPtoTGTNotSelected()
    {
        return new Condition("VIP_TO_TGT_NotSelected()");
    }

    private Condition IsVIPtoTGTNotHighlighted()
    {
        return new Condition("VIP_TO_TGT_NotHighlighted()");
    }

    private Condition IsVIPtoPUPNotHighlighted()
    {
        return new Condition("VIP_TO_PUP_NotHighlighted()");
    }

    private Condition IsTGTtoVRPNotSelected()
    {
        return new Condition("TGT_TO_VRP_NotSelected()");
    }

    private Condition IsTGTtoVRPNotHighlighted()
    {
        return new Condition("TGT_TO_VRP_NotHighlighted()");
    }

    private Condition IsTGTtoPUPNotHighlighted()
    {
        return new Condition("TGT_TO_PUP_NotHighlighted()");
    }
}
