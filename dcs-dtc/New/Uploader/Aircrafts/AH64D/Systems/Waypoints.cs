using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.AH64D.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.AH64D;

public partial class AH64DUploader
{
    private void BuildWaypoints(bool pilot)
    {
        MFDDevice display = pilot ? MFD_PLT_RIGHT : MFD_CPG_RIGHT;
        KUDevice keyboard = pilot ? KU_PILOT : KU_CPG;

        var deletesAnyPoints =
            upload.DeleteWaypoints || upload.DeleteControlMeasures || upload.DeleteTargets;
        var uploadsAnyPoints = upload.Waypoints || upload.ControlMeasures || upload.Targets;
        if (!deletesAnyPoints && !uploadsAnyPoints)
        {
            return;
        }

        if (upload.DeleteWaypoints || upload.DeleteControlMeasures || upload.DeleteTargets)
        {
            if (upload.DeleteWaypoints && upload.DeleteControlMeasures && upload.DeleteTargets)
            {
                DeletePoints(display);
            }
            else
            {
                Cmd(display.TSD);
                Cmd(display.T5);
                Cmd(StoreCurrentCoords(display));

                // Each point type has a fixed sequence range, so a new system gives the
                // range when the configuration lacks one.
                if (upload.DeleteWaypoints)
                {
                    var waypoints = config.Waypoints ?? new WaypointSystem();
                    DeletePoints(
                        display,
                        keyboard,
                        "W",
                        waypoints.GetFirstAllowedSequence(),
                        waypoints.GetLastAllowedSequence()
                    );
                }
                if (upload.DeleteControlMeasures)
                {
                    var controlMeasures = config.ControlMeasures ?? new ControlMeasures();
                    DeletePoints(
                        display,
                        keyboard,
                        "C",
                        controlMeasures.GetFirstAllowedSequence(),
                        controlMeasures.GetLastAllowedSequence()
                    );
                }
                if (upload.DeleteTargets)
                {
                    var targets = config.Targets ?? new Targets();
                    DeletePoints(
                        display,
                        keyboard,
                        "T",
                        targets.GetFirstAllowedSequence(),
                        targets.GetLastAllowedSequence()
                    );
                }
            }
        }

        Cmd(display.TSD);

        if (!upload.Waypoints && !upload.ControlMeasures && !upload.Targets)
        {
            return;
        }

        Cmd(display.T5);
        Cmd(StoreCurrentCoords(display));

        if (upload.Waypoints && config.Waypoints != null && config.Waypoints.HasWaypoints())
        {
            UploadPoints(config.Waypoints, "W", display, keyboard, true);
        }
        if (
            upload.ControlMeasures
            && config.ControlMeasures != null
            && config.ControlMeasures.HasWaypoints()
        )
        {
            UploadPoints(config.ControlMeasures, "C", display, keyboard, false);
        }
        if (upload.Targets && config.Targets != null && config.Targets.HasWaypoints())
        {
            UploadPoints(config.Targets, "T", display, keyboard, false);
        }
    }

    private void DeletePoints(
        MFDDevice display,
        KUDevice keyboard,
        string genericPointType,
        int first,
        int last
    )
    {
        Cmd(display.TSD);
        Cmd(display.B6);

        for (var i = first; i <= last; i++)
        {
            StartIf(SequenceInUse(genericPointType, i));
            {
                DeletePoint(display, keyboard, genericPointType, i);
            }
            EndIf();
        }
    }

    private void UploadPoints(
        WaypointSystem<Waypoint> wptList,
        string genericPointType,
        MFDDevice display,
        KUDevice keyboard,
        bool fullSync
    )
    {
        Cmd(display.TSD);
        Cmd(display.B6);

        var startSeq = wptList.GetFirstAllowedSequence();
        var endSeq = wptList.GetLastAllowedSequence();
        var lastSeq = wptList.LastSequence();

        var pointsToDelete = new List<int>();

        for (var i = startSeq; i <= endSeq; i++)
        {
            var wpt = wptList.GetBySequence(i);
            if (wpt == null)
            {
                pointsToDelete.Add(i);
                StartIf(SequenceInUse(genericPointType, i));
                {
                    if (fullSync)
                    {
                        Cmd(QueuePointToDelete(genericPointType, i));
                    }
                }
                Else();
                {
                    if (i <= lastSeq)
                    {
                        AddPoint(genericPointType, display, keyboard, "", "", -1, "");
                        Cmd(QueuePointToDelete(genericPointType, i));
                    }
                }
                EndIf();
            }
            else
            {
                AddWaypoint(display, keyboard, wpt);
            }
        }

        foreach (var i in pointsToDelete)
        {
            StartIf(IsPointQueuedToDelete(genericPointType, i));
            {
                DeletePoint(display, keyboard, genericPointType, i);
            }
            EndIf();
        }

        Cmd(display.B6);
    }

    private void AddWaypoint(MFDDevice display, KUDevice keyboard, Waypoint wpt)
    {
        var coord = Coordinate.Parse(wpt.Latitude, wpt.Longitude);
        var mgrs = coord.ToMGRSEightDigits().Replace(" ", "");
        var type = wpt.GetDCSPointType();
        // Compares the text that the cockpit contains after the upload. Otherwise, a point
        // with lowercase letters never matches, and every upload enters it again.
        var identifier = KeyboardText(keyboard, wpt.Identifier);
        var free = KeyboardText(keyboard, wpt.Free);

        StartIf(SequenceInUse(type, wpt.Sequence));
        {
            StartIf(IsPointEqual(type, wpt.Sequence, identifier, free, mgrs, wpt.Elevation));
            Else();
            {
                DeletePoint(display, keyboard, type, wpt.Sequence);
                AddPoint(type, display, keyboard, identifier, free, wpt.Elevation, mgrs);
            }
            EndIf();
        }
        Else();
        {
            AddPoint(type, display, keyboard, identifier, free, wpt.Elevation, mgrs);
        }
        EndIf();
    }

    private void DeletePoint(MFDDevice display, KUDevice keyboard, string type, int sequence)
    {
        Cmd(display.L1);
        Cmd(keyboard.CLR);
        Cmd(
            Keyboard(
                keyboard,
                type + sequence.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')
            )
        );
        Cmd(keyboard.ENTER);
        Cmd(display.L4);
        Cmd(display.L3);
    }

    private void AddPoint(
        string type,
        MFDDevice display,
        KUDevice keyboard,
        string identifier,
        string? free,
        int elev,
        string mgrs
    )
    {
        Cmd(display.L2);

        if (type == "W")
            Cmd(display.L3);
        if (type == "H")
            Cmd(display.L4);
        if (type == "C")
            Cmd(display.L5);
        if (type == "T")
            Cmd(display.L6);

        Cmd(display.L1);

        if (!string.IsNullOrEmpty(identifier))
        {
            Cmd(keyboard.CLR);
            Cmd(Keyboard(keyboard, identifier));
        }
        Cmd(keyboard.ENTER);

        if (!string.IsNullOrEmpty(free))
        {
            Cmd(keyboard.CLR);
            Cmd(Keyboard(keyboard, free));
        }
        Cmd(keyboard.ENTER);

        if (!string.IsNullOrEmpty(mgrs))
        {
            Cmd(keyboard.CLR);
            Cmd(Keyboard(keyboard, mgrs));
        }
        Cmd(keyboard.ENTER);

        if (elev >= 0)
        {
            Cmd(keyboard.CLR);
            Cmd(Keyboard(keyboard, elev.ToString(CultureInfo.InvariantCulture)));
        }
        Cmd(keyboard.ENTER);
    }

    private void DeletePoints(MFDDevice display)
    {
        Cmd(display.TSD);
        Cmd(display.B6);
        Cmd(display.L4);
        Loop(100, CannotDeletePoint(display), display.L3, display.B6, display.B6, display.L4);
        Cmd(display.B6);
    }

    private ICommand[] Keyboard(KUDevice keyboard, string text, int min, int max)
    {
        if (text.Length < min)
        {
            text = text.PadRight(min);
        }
        return Keyboard(keyboard, text.Substring(0, Math.Min(max, text.Length)));
    }

    /// <summary>
    /// Returns the text that the keyboard unit can type: letters in uppercase, without
    /// characters that have no key, such as '_'.
    /// </summary>
    [return: NotNullIfNotNull(nameof(text))]
    private static string? KeyboardText(KUDevice keyboard, string? text)
    {
        if (text == null)
        {
            return null;
        }
        var typeable = text.Select(char.ToUpperInvariant).Where(c => Key(keyboard, c) != null);
        return new string(typeable.ToArray());
    }

    private ICommand[] Keyboard(KUDevice keyboard, string text)
    {
        return KeyboardText(keyboard, text).Select(c => (ICommand)Key(keyboard, c)!).ToArray();
    }

    /// <summary>
    /// Returns the keyboard unit key for a character, or null for a character without a key.
    /// </summary>
    private static Command? Key(KUDevice keyboard, char c)
    {
        return c switch
        {
            '.' => keyboard.DOT,
            ' ' => keyboard.SPC,
            '-' => keyboard.MINUS,
            '+' => keyboard.PLUS,
            '/' => keyboard.SLASH,
            '*' => keyboard.MULT,
            // The keyboard unit has a D key, so the code generator makes no D group for the
            // digit keys D0 to D9.
            '0' => keyboard.D0,
            '1' => keyboard.D1,
            '2' => keyboard.D2,
            '3' => keyboard.D3,
            '4' => keyboard.D4,
            '5' => keyboard.D5,
            '6' => keyboard.D6,
            '7' => keyboard.D7,
            '8' => keyboard.D8,
            '9' => keyboard.D9,
            _ => keyboard.Letters.Find(c),
        };
    }

    private CustomCommand QueuePointToDelete(string type, int sequence)
    {
        return new CustomCommand($"QueuePointToDelete('{type}', {Lua.Number(sequence)})");
    }

    private Condition IsPointQueuedToDelete(string type, int sequence)
    {
        return new Condition($"IsPointQueuedToDelete('{type}', {Lua.Number(sequence)})");
    }

    private Condition SequenceInUse(string type, int sequence)
    {
        return new Condition($"SequenceInUse('{type}', {Lua.Number(sequence)})");
    }

    private Condition IsPointEqual(
        string type,
        int sequence,
        string ident,
        string? free,
        string coord,
        int alt
    )
    {
        return new Condition(
            $"IsPointEqual('{type}', {Lua.Number(sequence)}, '{ident}', '{free}', '{coord}', {Lua.Number(alt)})"
        );
    }

    private Condition CannotDeletePoint(Device mfd)
    {
        return new Condition($"CannotDeletePoint('{mfd.Name}')");
    }

    private Condition RouteEmpty(Device mfd)
    {
        return new Condition($"RouteEmpty('{mfd.Name}')");
    }

    private CustomCommand StoreCurrentCoords(Device mfd)
    {
        var s =
            "{"
            + $"deviceID = {mfd.Id}, "
            + $"next = {MFD_PLT_RIGHT.B3.Id}, "
            + $"T1 = {MFD_PLT_RIGHT.T1.Id}, "
            + $"T2 = {MFD_PLT_RIGHT.T2.Id}, "
            + $"delay = {Lua.Number(BaseDelay * MFD_PLT_RIGHT.B3.DelayFactor)}, "
            + $"action = {Lua.Number(MFD_PLT_RIGHT.B3.Activation)}"
            + "}";
        return new CustomCommand($"StoreCurrentCoords('{mfd.Name}', {s})");
    }

    private CustomCommand ClickEnd(Device mfd)
    {
        var s =
            "{"
            + $"deviceID = {mfd.Id}, "
            + $"R5 = {MFD_PLT_RIGHT.R5.Id}, "
            + $"R4 = {MFD_PLT_RIGHT.R4.Id}, "
            + $"R3 = {MFD_PLT_RIGHT.R3.Id}, "
            + $"R2 = {MFD_PLT_RIGHT.R2.Id}, "
            + $"delay = {Lua.Number(BaseDelay * MFD_PLT_RIGHT.R2.DelayFactor)}, "
            + $"action = {Lua.Number(MFD_PLT_RIGHT.R2.Activation)}"
            + "}";
        return new CustomCommand($"ClickEnd('{mfd.Name}', {s})");
    }
}
