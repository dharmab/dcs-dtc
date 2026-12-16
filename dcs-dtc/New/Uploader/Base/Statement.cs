using System.Collections.Immutable;

namespace DTC.New.Uploader.Base;

/// <summary>
/// A statement of an upload script. An uploader adds statements with the methods of
/// <see cref="Uploader"/>, such as <c>Cmd</c> and <c>If</c>, and <see cref="Lua.Render"/> writes
/// the script as Lua. A <see cref="Command"/> converts to a <see cref="Press"/> implicitly, so a
/// caller can write <c>Cmd(UFC.ENTR)</c>.
/// </summary>
public abstract record Statement
{
    /// <summary>
    /// Presses a cockpit control with <c>DTC_ExecCommand</c>.
    /// </summary>
    public sealed record Press(Command Command) : Statement;

    /// <summary>
    /// Waits with <c>DTC_Wait</c>. If <paramref name="Milliseconds"/> is null, <c>DTC_Wait</c>
    /// waits 200 ms.
    /// </summary>
    public sealed record Wait(int? Milliseconds) : Statement;

    /// <summary>
    /// Calls the aircraft's Lua function <c>DTC_&lt;aircraft&gt;_ExecCmd_&lt;Function&gt;</c>.
    /// </summary>
    public sealed record Call(string Function, ImmutableArray<LuaValue> Arguments) : Statement;

    /// <summary>
    /// Runs <paramref name="Then"/> if the condition is true, and <paramref name="Else"/>
    /// otherwise.
    /// </summary>
    public sealed record If(
        Condition Condition,
        ImmutableArray<Statement> Then,
        ImmutableArray<Statement> Else
    ) : Statement;

    /// <summary>
    /// Runs <paramref name="Body"/> until the condition is true, at most
    /// <paramref name="MaxIterations"/> times. Each iteration ends with
    /// <c>coroutine.yield()</c>.
    /// </summary>
    public sealed record Loop(int MaxIterations, Condition Until, ImmutableArray<Statement> Body)
        : Statement;

    public static implicit operator Statement(Command command) => new Press(command);
}
