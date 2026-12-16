using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace DTC.New.Uploader.Base;

/// <summary>
/// Writes upload scripts and C# values as Lua. This class is the only code that writes the Lua
/// that DTC sends to DCS.
/// </summary>
/// <remarks>
/// Lua reads only <c>.</c> as a decimal separator and <c>-</c> as a minus sign, so numbers
/// use the invariant culture regardless of the thread's culture. C# writes booleans as
/// <c>True</c> and <c>False</c>, which Lua reads as undefined globals.
/// See https://www.lua.org/manual/5.1/manual.html#2.1
/// </remarks>
public static partial class Lua
{
    private const string Indent = "    ";

    public static string Number(int value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    public static string Number(decimal value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    public static string Bool(bool value)
    {
        return value ? "true" : "false";
    }

    /// <summary>
    /// Returns a double-quoted Lua string. Backslashes, double quotes and control characters are
    /// escaped, so the string can contain any text that a user typed, such as a waypoint name.
    /// See https://www.lua.org/manual/5.1/manual.html#2.1
    /// </summary>
    public static string String(string value)
    {
        var lua = new StringBuilder("\"");
        foreach (var c in value)
        {
            if (c == '\\' || c == '"')
            {
                lua.Append('\\').Append(c);
            }
            else if (char.IsControl(c) && c < 128)
            {
                // \ddd reads up to three digits, so a digit after the escape needs the padding.
                lua.Append('\\').Append(((int)c).ToString("D3", CultureInfo.InvariantCulture));
            }
            else
            {
                lua.Append(c);
            }
        }
        return lua.Append('"').ToString();
    }

    public static string Value(LuaValue value)
    {
        return value switch
        {
            LuaValue.Number n => Number(n.Value),
            LuaValue.String s => String(s.Value),
            LuaValue.Boolean b => Bool(b.Value),
            LuaValue.Table t => "{ "
                + string.Join(", ", t.Fields.Select(f => $"{Name(f.Key)} = {Value(f.Value)}"))
                + " }",
            _ => throw new ArgumentException($"Lua can't write a {value.GetType().Name}."),
        };
    }

    /// <summary>
    /// Returns the Lua script for an upload, with one statement on each line and nested blocks
    /// indented.
    /// </summary>
    public static string Render(Script script)
    {
        var lua = new StringBuilder();
        WriteBlock(lua, script, script.Statements, depth: 0);
        return lua.ToString();
    }

    private static void WriteBlock(
        StringBuilder lua,
        Script script,
        ImmutableArray<Statement> statements,
        int depth
    )
    {
        foreach (var statement in statements)
        {
            WriteStatement(lua, script, statement, depth);
        }
    }

    private static void WriteStatement(
        StringBuilder lua,
        Script script,
        Statement statement,
        int depth
    )
    {
        var indent = string.Concat(Enumerable.Repeat(Indent, depth));
        void Line(string text) => lua.Append(indent).Append(text).Append('\n');

        switch (statement)
        {
            case Statement.Press press:
                Line(ExecCommand(press.Command, script.BaseDelay));
                break;
            case Statement.Wait wait:
                var milliseconds = wait.Milliseconds is int ms ? Number(ms) : "";
                Line($"DTC_Wait({milliseconds})");
                break;
            case Statement.Call call:
                Line(
                    $"DTC_{script.AircraftModel}_ExecCmd_{Name(call.Function)}({Arguments(call.Arguments)})"
                );
                break;
            case Statement.If ifStatement:
                // Empty blocks are lua-language-server hints, which make lint-lua fail. A
                // condition only reads the cockpit, so an if without statements is left out.
                var thenIsEmpty = ifStatement.Then.IsEmpty;
                var elseIsEmpty = ifStatement.Else.IsEmpty;
                if (thenIsEmpty && elseIsEmpty)
                {
                    break;
                }
                if (thenIsEmpty)
                {
                    Line($"if {Condition(script, !ifStatement.Condition)} then");
                    WriteBlock(lua, script, ifStatement.Else, depth + 1);
                    Line("end");
                    break;
                }
                Line($"if {Condition(script, ifStatement.Condition)} then");
                WriteBlock(lua, script, ifStatement.Then, depth + 1);
                if (!elseIsEmpty)
                {
                    Line("else");
                    WriteBlock(lua, script, ifStatement.Else, depth + 1);
                }
                Line("end");
                break;
            case Statement.Loop loop:
                Line($"for _ = 1, {Number(loop.MaxIterations)} do");
                Line($"{Indent}if {Condition(script, loop.Until)} then");
                Line($"{Indent}{Indent}break");
                Line($"{Indent}end");
                WriteBlock(lua, script, loop.Body, depth + 1);
                Line($"{Indent}coroutine.yield()");
                Line("end");
                break;
            default:
                throw new ArgumentException($"Lua can't write a {statement.GetType().Name}.");
        }
    }

    /// <summary>
    /// Returns the <c>DTC_ExecCommand</c> call for a command. The delays are the command's
    /// delay factors multiplied by the aircraft's command delay. A delay factor of -1 is written
    /// as -1, which <c>DTC_ExecCommand</c> reads as "don't release the control".
    /// </summary>
    private static string ExecCommand(Command command, decimal baseDelay)
    {
        var delay = "-1";
        var postDelay = "0";
        if (command.DelayFactor > -1)
        {
            delay = Number(baseDelay * command.DelayFactor);
        }
        if (command.PostDelayFactor > 0)
        {
            postDelay = Number(baseDelay * command.PostDelayFactor);
        }
        return $"DTC_ExecCommand({Number(command.Device.Id)}, {Number(command.Id)}, {delay}, {Number(command.Activation)}, {postDelay})";
    }

    private static string Condition(Script script, Condition condition)
    {
        var not = condition.Negated ? "not " : "";
        return $"{not}DTC_{script.AircraftModel}_CheckCondition_{Name(condition.Function)}({Arguments(condition.Arguments)})";
    }

    private static string Arguments(ImmutableArray<LuaValue> arguments)
    {
        return string.Join(", ", arguments.Select(Value));
    }

    /// <summary>
    /// Returns a function name or table key, or throws if it isn't a Lua identifier. A name is
    /// written into the script without quotes, so any other text would change the script.
    /// </summary>
    private static string Name(string name)
    {
        if (!Identifier().IsMatch(name))
        {
            throw new ArgumentException($"{name} is not a Lua identifier.", nameof(name));
        }
        return name;
    }

    [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_]*$")]
    private static partial Regex Identifier();
}
