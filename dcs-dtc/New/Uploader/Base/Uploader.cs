using System.Globalization;
using System.Text;
using DTC.New.Presets.V2.Base;
using DTC.New.Presets.V2.Base.Systems;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Base;

public abstract partial class Uploader
{
    private class WaitCommand : ICommand
    {
        private int delay = -1;

        public WaitCommand(int delay)
        {
            this.delay = delay;
        }

        public string ToString(string aircraftModel, decimal baseDelay)
        {
            var strDelay = this.delay == -1 ? "" : Lua.Number(this.delay);
            return "DTC_Wait(" + strDelay + ")";
        }
    }

    private StringBuilder sb = new();
    private string aircraftModel;
    private readonly decimal baseDelay;
    private readonly IScriptSender sender;

    /// <summary>
    /// The command delay in milliseconds from the aircraft's settings. Commands multiply it by
    /// their delay factors.
    /// </summary>
    protected decimal BaseDelay => this.baseDelay;

    public Uploader(Aircraft aircraft, decimal baseDelay, IScriptSender sender)
    {
        this.aircraftModel = aircraft.GetAircraftModelName();
        this.baseDelay = baseDelay;
        this.sender = sender;
    }

    protected void Cmd(ICommand cmd)
    {
        this.sb.AppendLine(FormatCommand(cmd));
    }

    /// <summary>
    /// Inserts a command at the start of the script.
    /// </summary>
    protected void CmdFirst(ICommand cmd)
    {
        this.sb.Insert(0, FormatCommand(cmd) + Environment.NewLine);
    }

    protected bool HasCommands => this.sb.Length > 0;

    protected void Cmd(params ICommand[] cmds)
    {
        foreach (var cmd in cmds)
        {
            this.sb.AppendLine(FormatCommand(cmd));
        }
    }

    protected void If(Condition condition, params ICommand[]? ifs)
    {
        IfElse(condition, ifs, null);
    }

    protected void IfNot(Condition condition, params ICommand[]? ifs)
    {
        IfElse(condition, ifs, null, true);
    }

    protected void IfElse(
        Condition condition,
        ICommand[]? ifs,
        ICommand[]? elses = null,
        bool invertIf = false
    )
    {
        var ifsStr = new string[] { };
        if (ifs != null)
            ifsStr = ifs.Select(FormatCommand).ToArray();

        var elsesStr = new string[] { };
        if (elses != null)
            elsesStr = elses.Select(FormatCommand).ToArray();

        var ifnot = invertIf ? "not " : "";

        this.sb.AppendLine(
            CultureInfo.InvariantCulture,
            @$"
            if {ifnot}{FormatCondition(condition)} then
                {string.Join('\n', ifsStr)}
            else
                {string.Join('\n', elsesStr)}
            end
        "
        );
    }

    protected void StartIf(Condition condition)
    {
        this.sb.AppendLine(
            CultureInfo.InvariantCulture,
            @$"
            if {FormatCondition(condition)} then
        "
        );
    }

    protected void Else()
    {
        this.sb.AppendLine(
            @"
            else
        "
        );
    }

    protected void EndIf()
    {
        this.sb.AppendLine(
            @$"
            end
        "
        );
    }

    protected void Loop(Condition breakCondition, params ICommand[] cmds)
    {
        Loop(10, breakCondition, cmds);
    }

    protected void Loop(int count, Condition breakCondition, params ICommand[] cmds)
    {
        var cmdStr = new string[] { };
        if (cmds != null)
            cmdStr = cmds.Select(FormatCommand).ToArray();

        this.sb.AppendLine(
            CultureInfo.InvariantCulture,
            @$"
            for i = 1, {Lua.Number(count)}, 1 do
                if {FormatCondition(breakCondition)} then
                    break
                end
                {String.Join('\n', cmdStr)}
                coroutine.yield()
            end
        "
        );
    }

    /// <summary>
    /// Presses the keys for a number's digits, such as <c>UFC.D</c> for <c>D0</c> to
    /// <c>D9</c>. A minus sign is skipped.
    /// </summary>
    protected ICommand[] Digits(CommandGroup digitKeys, int number)
    {
        return Digits(digitKeys, number.ToString(CultureInfo.InvariantCulture));
    }

    protected ICommand[] Digits(CommandGroup digitKeys, string digits)
    {
        return digits.Where(c => c != '-').Select(c => (ICommand)digitKeys[c]).ToArray();
    }

    /// <summary>
    /// Presses a key for each character of <paramref name="text"/>, converted to uppercase.
    /// <paramref name="keyFor"/> returns the key for a character, or null to skip the character.
    /// </summary>
    protected void TypeText(string text, Func<char, ICommand?> keyFor)
    {
        foreach (var c in text.ToUpperInvariant())
        {
            var key = keyFor(c);
            if (key != null)
            {
                Cmd(key);
            }
        }
    }

    /// <summary>
    /// Returns the first <paramref name="maxLength"/> characters of <paramref name="text"/>.
    /// </summary>
    protected static string Truncate(string text, int maxLength)
    {
        return text.Substring(0, Math.Min(maxLength, text.Length));
    }

    /// <summary>
    /// Removes the degree, minute and second symbols, decimal points and spaces from a
    /// coordinate, leaving the hemisphere letter and the digits.
    /// </summary>
    protected static string RemoveCoordinateSymbols(string coordinate)
    {
        return coordinate
            .Replace(".", "")
            .Replace("'", "")
            .Replace("\"", "")
            .Replace("°", "")
            .Replace(" ", "")
            .Replace("’", "")
            .Replace("”", "");
    }

    /// <summary>
    /// Returns the waypoints with the given sequence numbers, in the order of
    /// <paramref name="sequences"/>. Skips a sequence number that has no waypoint. If several
    /// waypoints have the same sequence number, returns the first.
    /// </summary>
    protected static List<T> SelectBySequence<T>(
        IEnumerable<T> waypoints,
        IEnumerable<int> sequences
    )
        where T : IWaypoint
    {
        var list = new List<T>();
        foreach (var seq in sequences)
        {
            var wpt = waypoints.FirstOrDefault(w => w.Sequence == seq);
            if (wpt != null)
            {
                list.Add(wpt);
            }
        }
        return list;
    }

    /// <summary>
    /// Reads the first and last sequence numbers of a route range from the route's waypoint
    /// list, which contains the two ends of the range. A missing end equals the start, and a
    /// reversed range is swapped. <paramref name="rangeEnds"/> must not be empty.
    /// </summary>
    protected static (int From, int To) ReadRange(List<int> rangeEnds)
    {
        var from = rangeEnds[0];
        var to = rangeEnds.Count > 1 ? rangeEnds[1] : from;
        if (to < from)
        {
            (from, to) = (to, from);
        }
        return (from, to);
    }

    /// <summary>
    /// Returns the page that shows item <paramref name="number"/> of a list with
    /// <paramref name="pageSize"/> items per page, and the item's line on that page. Item 1 is
    /// on page 1, line 1.
    /// </summary>
    protected static (int Page, int Line) PageAndLine(int number, int pageSize)
    {
        var page = (int)Math.Ceiling((decimal)number / pageSize);
        var line = number - (page - 1) * pageSize;
        return (page, line);
    }

    protected ICommand Wait(int delay = -1)
    {
        return new WaitCommand(delay);
    }

    protected string IntegerString(decimal v)
    {
        return ((int)v).ToString(CultureInfo.InvariantCulture);
    }

    protected string DecimalString(decimal v, int digits = 1)
    {
        var s = "###.0";
        if (digits == 2)
        {
            s += "0";
        }
        return v.ToString(s, CultureInfo.InvariantCulture).Replace(".", "");
    }

    private string FormatCondition(Condition condition)
    {
        return $"DTC_{this.aircraftModel}_CheckCondition_{condition}";
    }

    private string FormatCommand(ICommand cmd)
    {
        return cmd.ToString(this.aircraftModel, this.baseDelay);
    }

    public void Send()
    {
        var cmds = this.sb.ToString();
        if (string.IsNullOrEmpty(cmds))
            return;
        sender.Send(cmds);
    }

    protected string RemoveSeparators(string s)
    {
        return s.Replace(",", "")
            .Replace(".", "")
            .Replace("°", "")
            .Replace("’", "")
            .Replace("”", "")
            .Replace("\"", "")
            .Replace("'", "");
    }
}
