using DTC.New.Presets.V2.Aircrafts.FA18.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.FA18;

public partial class FA18Uploader
{
    /// <summary>
    /// Returns the waypoints to upload, or null if there are none.
    /// </summary>
    private WaypointSystem? WaypointsToUpload()
    {
        var waypoints = config.Waypoints;
        if (!upload.Waypoints || waypoints == null || waypoints.Waypoints.Count == 0)
        {
            return null;
        }
        return waypoints;
    }

    /// <summary>
    /// Returns the sequences to upload, or null if there are none.
    /// </summary>
    private SequenceSystem? SequencesToUpload()
    {
        var sequences = config.Sequences;
        if (!upload.Sequences || sequences == null)
        {
            return null;
        }
        var anySequenceIsEnabled =
            sequences.EnableUpload1 || sequences.EnableUpload2 || sequences.EnableUpload3;
        return anySequenceIsEnabled ? sequences : null;
    }

    private void BuildWaypointsAndSequences()
    {
        var waypoints = WaypointsToUpload();
        var sequences = SequencesToUpload();
        var misc = upload.Misc ? config.Misc : null;

        var doWaypoints = waypoints != null;
        var doSequences = sequences != null;
        var doBullseye = misc?.BullseyeToBeUpdated == true;
        var hideMapHSI = misc?.HideMapOnHSI == true;
        var blimTac = misc?.BlimTac == true;
        var baroWarn = misc?.BaroToBeUpdated == true;
        var radarWarn = misc?.RadarToBeUpdated == true;

        if (
            !doWaypoints
            && !doSequences
            && !doBullseye
            && !hideMapHSI
            && !blimTac
            && !baroWarn
            && !radarWarn
        )
        {
            return;
        }

        Loop(RightMFDSUPT(), RMFD.OSB18);
        Cmd(RMFD.OSB02); //HSI

        if (hideMapHSI)
        {
            Cmd(RMFD.OSB03); //Mode
            IfElse(MapBoxed(), new[] { RMFD.OSB03 }, new[] { RMFD.OSB01 });
        }

        Cmd(RMFD.OSB10); //Data
        Cmd(RMFD.OSB06); //A/C

        if (blimTac)
        {
            If(IsBankLimitOnNav(), RMFD.OSB04); //BLIM
        }
        if (misc is { BaroToBeUpdated: true })
        {
            Cmd(RMFD.OSB20);
            Cmd(Digits(UFC, misc.BaroWarn));
            Cmd(UFC.ENT);
        }
        if (misc is { RadarToBeUpdated: true })
        {
            Cmd(RMFD.OSB19);
            Cmd(Digits(UFC, misc.RadarWarn));
            Cmd(UFC.ENT);
        }

        if (waypoints != null)
        {
            Cmd(RMFD.OSB06); //AC
            If(IsLatLongNotDecimal(), RMFD.OSB15);
            Cmd(RMFD.OSB07); //WYPT
            If(IsPreciseNotSelected(), RMFD.OSB19);
            Loop(SequencesDeselected(), RMFD.OSB15, Wait());

            foreach (var wpt in waypoints.Waypoints)
            {
                Cmd(GoToWaypoint(wpt.Sequence));
                Cmd(RMFD.OSB05); //UFC
                Cmd(UFC.OPT1);
                Cmd(Wait());
                Coord(wpt.Latitude);
                Coord(wpt.Longitude);
                Cmd(UFC.OPT3);
                Cmd(Wait());
                Cmd(UFC.OPT1);
                Cmd(Digits(UFC, wpt.Elevation));
                Cmd(UFC.ENT);

                if (doBullseye)
                {
                    if (wpt.Sequence == misc?.BullseyeWP)
                    {
                        If(IsNotBullseye(), RMFD.OSB02);
                        doBullseye = false;
                    }
                }
            }
        }

        // doBullseye is true only when misc is not null.
        if (doBullseye && misc != null)
        {
            Cmd(RMFD.OSB07); //WYPT
            Loop(SequencesDeselected(), RMFD.OSB15, Wait());
            Cmd(GoToWaypoint(misc.BullseyeWP));
            If(IsNotBullseye(), RMFD.OSB02);
        }

        if (doWaypoints || doBullseye)
        {
            Cmd(GoToWaypoint(1));
        }

        if (sequences != null)
        {
            Cmd(RMFD.OSB07); //WYPT

            if (sequences.EnableUpload1)
            {
                Loop(IsSequenceSelected(1), RMFD.OSB15, Wait());
                Cmd(RMFD.OSB01); // SEQUFC
                ClearSequence();
                InputSequence(sequences.Seq1);
            }
            if (sequences.EnableUpload2)
            {
                Loop(IsSequenceSelected(2), RMFD.OSB15, Wait());
                Cmd(RMFD.OSB01); // SEQUFC
                ClearSequence();
                InputSequence(sequences.Seq2);
            }
            if (sequences.EnableUpload3)
            {
                Loop(IsSequenceSelected(3), RMFD.OSB15, Wait());
                Cmd(RMFD.OSB01); // SEQUFC
                ClearSequence();
                InputSequence(sequences.Seq3);
            }
        }

        Cmd(UFC.CLR);

        Loop(RightMFDSUPT(), RMFD.OSB18);
        Cmd(RMFD.OSB15); //FCS
    }

    private void InputSequence(Sequence seq)
    {
        var wpts = new List<int>();
        // A sequence refers to the preset's waypoints, even when they are not uploaded.
        var allWaypoints = config.Waypoints ?? new WaypointSystem();

        if (seq.Mode == SequenceMode.UseAll)
        {
            foreach (var wpt in allWaypoints.Waypoints)
            {
                wpts.Add(wpt.Sequence);
            }
        }
        else if (seq.Mode == SequenceMode.UseRange && seq.Waypoints?.Count > 0)
        {
            var from = seq.Waypoints[0];
            var to = -1;
            if (seq.Waypoints.Count > 1)
            {
                to = seq.Waypoints[1];
            }
            if (to == -1 && allWaypoints.Waypoints.Count > 0)
            {
                var lastSequence = allWaypoints.LastSequence();
                if (lastSequence >= from)
                {
                    to = lastSequence;
                }
            }

            if (to == -1 || to < from)
            {
                to = from;
            }

            for (var i = from; i <= to; i++)
            {
                if (allWaypoints.IsSequenceInUse(i))
                {
                    wpts.Add(i);
                }
            }
        }
        else if (seq.Mode == SequenceMode.UseSpecific && seq.Waypoints != null)
        {
            wpts.AddRange(seq.Waypoints);
        }

        foreach (var i in wpts)
        {
            Cmd(UFC.OPT4);
            Cmd(Wait());
            Cmd(Digits(UFC, i));
            Cmd(UFC.ENT);
            Cmd(Wait());
        }
    }

    private void ClearSequence()
    {
        for (var i = 0; i < 60; i++)
        {
            var cmds = new List<ICommand>();
            cmds.Add(UFC.OPT5);
            cmds.AddRange(Digits(UFC, i));
            cmds.Add(UFC.ENT);
            cmds.Add(Wait());
            If(IsInSequence(i), cmds.ToArray());
        }
    }

    private Condition MapBoxed()
    {
        return new Condition($"MapBoxed()");
    }

    private Condition SequencesDeselected()
    {
        return new Condition($"SequencesDeselected()");
    }

    private Condition IsBankLimitOnNav()
    {
        return new Condition($"IsBankLimitOnNav()");
    }

    private Condition IsPreciseNotSelected()
    {
        return new Condition($"IsPreciseNotSelected()");
    }

    private Condition IsLatLongNotDecimal()
    {
        return new Condition($"IsLatLongNotDecimal()");
    }

    private Condition IsNotBullseye()
    {
        return new Condition($"NotBullseye()");
    }

    private Condition IsSequenceSelected(int sequence)
    {
        return new Condition($"SequenceSelected('{Lua.Number(sequence)}')");
    }

    private Condition IsInSequence(int wpt)
    {
        return new Condition($"InSequence('{Lua.Number(wpt)}')");
    }

    private CustomCommand GoToWaypoint(int sequence)
    {
        var delay = Lua.Number(Settings.HornetCommandDelayMs * 2);
        return new CustomCommand(
            $"GoToWaypoint({Lua.Number(sequence)}, '{this.RMFD.Id}', '{this.RMFD.OSB12.Id}', '{this.RMFD.OSB13.Id}', {delay}, {Lua.Number(this.RMFD.OSB12.Activation)})"
        );
    }
}
