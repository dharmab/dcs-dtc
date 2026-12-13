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
        Device display = pilot ? MFD_PLT_RIGHT : MFD_CPG_RIGHT;
        Device keyboard = pilot ? KU_PILOT : KU_CPG;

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
                Cmd(display.GetCommand("TSD"));
                Cmd(display.GetCommand("T5"));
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

        Cmd(display.GetCommand("TSD"));

        if (!upload.Waypoints && !upload.ControlMeasures && !upload.Targets)
        {
            return;
        }

        Cmd(display.GetCommand("T5"));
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
        Device display,
        Device keyboard,
        string genericPointType,
        int first,
        int last
    )
    {
        Cmd(display.GetCommand("TSD"));
        Cmd(display.GetCommand("B6"));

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
        Device display,
        Device keyboard,
        bool fullSync
    )
    {
        Cmd(display.GetCommand("TSD"));
        Cmd(display.GetCommand("B6"));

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

        Cmd(display.GetCommand("B6"));
    }

    private void AddWaypoint(Device display, Device keyboard, Waypoint wpt)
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

    private void DeletePoint(Device display, Device keyboard, string type, int sequence)
    {
        Cmd(display.GetCommand("L1"));
        Cmd(keyboard.GetCommand("CLR"));
        Cmd(
            Keyboard(
                keyboard,
                type + sequence.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')
            )
        );
        Cmd(keyboard.GetCommand("ENTER"));
        Cmd(display.GetCommand("L4"));
        Cmd(display.GetCommand("L3"));
    }

    private void AddPoint(
        string type,
        Device display,
        Device keyboard,
        string identifier,
        string? free,
        int elev,
        string mgrs
    )
    {
        Cmd(display.GetCommand("L2"));

        if (type == "W")
            Cmd(display.GetCommand("L3"));
        if (type == "H")
            Cmd(display.GetCommand("L4"));
        if (type == "C")
            Cmd(display.GetCommand("L5"));
        if (type == "T")
            Cmd(display.GetCommand("L6"));

        Cmd(display.GetCommand("L1"));

        if (!string.IsNullOrEmpty(identifier))
        {
            Cmd(keyboard.GetCommand("CLR"));
            Cmd(Keyboard(keyboard, identifier));
        }
        Cmd(keyboard.GetCommand("ENTER"));

        if (!string.IsNullOrEmpty(free))
        {
            Cmd(keyboard.GetCommand("CLR"));
            Cmd(Keyboard(keyboard, free));
        }
        Cmd(keyboard.GetCommand("ENTER"));

        if (!string.IsNullOrEmpty(mgrs))
        {
            Cmd(keyboard.GetCommand("CLR"));
            Cmd(Keyboard(keyboard, mgrs));
        }
        Cmd(keyboard.GetCommand("ENTER"));

        if (elev >= 0)
        {
            Cmd(keyboard.GetCommand("CLR"));
            Cmd(Keyboard(keyboard, elev.ToString(CultureInfo.InvariantCulture)));
        }
        Cmd(keyboard.GetCommand("ENTER"));
    }

    private void DeletePoints(Device display)
    {
        Cmd(display.GetCommand("TSD"));
        Cmd(display.GetCommand("B6"));
        Cmd(display.GetCommand("L4"));
        Loop(
            100,
            CannotDeletePoint(display),
            display.GetCommand("L3"),
            display.GetCommand("B6"),
            display.GetCommand("B6"),
            display.GetCommand("L4")
        );
        Cmd(display.GetCommand("B6"));
    }

    private ICommand[] Keyboard(Device d, string text, int min, int max)
    {
        if (text.Length < min)
        {
            text = text.PadRight(min);
        }
        return Keyboard(d, text.Substring(0, Math.Min(max, text.Length)));
    }

    /// <summary>
    /// Returns the text that the keyboard unit can type: letters in uppercase, without
    /// characters that have no key, such as '_'.
    /// </summary>
    [return: NotNullIfNotNull(nameof(text))]
    private static string? KeyboardText(Device d, string? text)
    {
        if (text == null)
        {
            return null;
        }
        var typeable = text.Select(char.ToUpperInvariant)
            .Where(c => d.GetType().GetProperty(KeyName(c)) != null);
        return new string(typeable.ToArray());
    }

    private ICommand[] Keyboard(Device d, string text)
    {
        return KeyboardText(d, text).Select(c => (ICommand)d.GetCommand(KeyName(c))).ToArray();
    }

    private static string KeyName(char c)
    {
        var name = c.ToString();

        if (c == '.')
        {
            name = "DOT";
        }
        else if (c == ' ')
        {
            name = "SPC";
        }
        else if (c == '-')
        {
            name = "MINUS";
        }
        else if (c == '+')
        {
            name = "PLUS";
        }
        else if (c == '/')
        {
            name = "SLASH";
        }
        else if (c == '*')
        {
            name = "MULT";
        }
        else if (char.IsDigit(c))
        {
            name = "D" + c.ToString();
        }

        return name;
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
            + $"delay = {Lua.Number(Settings.ApacheCommandDelayMs * MFD_PLT_RIGHT.B3.DelayFactor)}, "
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
            + $"delay = {Lua.Number(Settings.ApacheCommandDelayMs * MFD_PLT_RIGHT.R2.DelayFactor)}, "
            + $"action = {Lua.Number(MFD_PLT_RIGHT.R2.Activation)}"
            + "}";
        return new CustomCommand($"ClickEnd('{mfd.Name}', {s})");
    }
}
