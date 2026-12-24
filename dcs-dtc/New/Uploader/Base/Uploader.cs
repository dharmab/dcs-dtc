using System.Collections.Immutable;
using System.Globalization;
using DTC.New.Presets.V2.Base;
using DTC.New.Presets.V2.Base.Systems;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Base;

public abstract partial class Uploader
{
    public const string NothingToUploadMessage =
        "Nothing to upload. In DTC, open Upload Settings and tick what to send.";

    private readonly string aircraftModel;
    private readonly decimal baseDelay;
    private readonly IScriptSender sender;

    /// <summary>
    /// The block that <c>Cmd</c>, <c>If</c> and <c>Loop</c> add statements to. A block method,
    /// such as <see cref="If(Condition, Action)"/>, replaces it while its callback runs.
    /// </summary>
    private List<Statement> statements = [];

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

    protected void Cmd(params Statement[] statements)
    {
        this.statements.AddRange(statements);
    }

    /// <summary>
    /// Inserts a statement at the start of the script.
    /// </summary>
    protected void CmdFirst(Statement statement)
    {
        this.statements.Insert(0, statement);
    }

    protected bool HasCommands => this.statements.Count > 0;

    /// <summary>
    /// Runs <paramref name="then"/> in the cockpit if the condition is true. Use
    /// <c>!condition</c> for the negation.
    /// </summary>
    protected void If(Condition condition, params Statement[] then)
    {
        this.statements.Add(new Statement.If(condition, [.. then], []));
    }

    /// <summary>
    /// Adds the statements that <paramref name="then"/> adds inside an <c>if</c> block.
    /// </summary>
    protected void If(Condition condition, Action then)
    {
        this.statements.Add(new Statement.If(condition, Block(then), []));
    }

    /// <summary>
    /// Runs <paramref name="then"/> in the cockpit if the condition is true, and
    /// <paramref name="otherwise"/> if it is false.
    /// </summary>
    protected void IfElse(Condition condition, Statement[] then, Statement[] otherwise)
    {
        this.statements.Add(new Statement.If(condition, [.. then], [.. otherwise]));
    }

    /// <summary>
    /// Adds the statements that <paramref name="then"/> adds inside an <c>if</c> block, and the
    /// statements that <paramref name="otherwise"/> adds inside its <c>else</c> block.
    /// </summary>
    protected void IfElse(Condition condition, Action then, Action otherwise)
    {
        this.statements.Add(new Statement.If(condition, Block(then), Block(otherwise)));
    }

    /// <summary>
    /// Runs <paramref name="body"/> in the cockpit until the condition is true, at most 10 times.
    /// </summary>
    protected void Loop(Condition until, params Statement[] body)
    {
        Loop(10, until, body);
    }

    protected void Loop(int maxIterations, Condition until, params Statement[] body)
    {
        this.statements.Add(new Statement.Loop(maxIterations, until, [.. body]));
    }

    /// <summary>
    /// Returns the statements that <paramref name="build"/> adds.
    /// </summary>
    private ImmutableArray<Statement> Block(Action build)
    {
        var outer = this.statements;
        this.statements = [];
        try
        {
            build();
            return [.. this.statements];
        }
        finally
        {
            this.statements = outer;
        }
    }

    /// <summary>
    /// Calls the aircraft's Lua function <c>DTC_&lt;aircraft&gt;_ExecCmd_&lt;function&gt;</c>.
    /// </summary>
    protected static Statement Call(string function, params LuaValue[] arguments)
    {
        return new Statement.Call(function, [.. arguments]);
    }

    /// <summary>
    /// Presses the keys for a number's digits, such as <c>UFC.D</c> for <c>D0</c> to
    /// <c>D9</c>. A minus sign is skipped.
    /// </summary>
    protected Statement[] Digits(CommandGroup digitKeys, int number)
    {
        return Digits(digitKeys, number.ToString(CultureInfo.InvariantCulture));
    }

    protected Statement[] Digits(CommandGroup digitKeys, string digits)
    {
        return digits.Where(c => c != '-').Select(c => (Statement)digitKeys[c]).ToArray();
    }

    /// <summary>
    /// Presses a key for each character of <paramref name="text"/>, converted to uppercase.
    /// <paramref name="keyFor"/> returns the key for a character, or null to skip the character.
    /// </summary>
    protected void TypeText(string text, Func<char, Command?> keyFor)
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

    /// <summary>
    /// Waits <paramref name="milliseconds"/>, or 200 ms if it is null.
    /// </summary>
    protected static Statement Wait(int? milliseconds = null)
    {
        return new Statement.Wait(milliseconds);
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

    /// <summary>
    /// Sends the script to DCS. If it has no statements, shows a message in the cockpit instead.
    /// </summary>
    public void Send()
    {
        if (!HasCommands)
        {
            sender.ShowMessage(NothingToUploadMessage);
            return;
        }
        var script = new Script(this.aircraftModel, this.baseDelay, [.. this.statements]);
        sender.Send(Lua.Render(script));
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
