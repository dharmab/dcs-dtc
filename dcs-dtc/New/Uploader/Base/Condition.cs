using System.Collections.Immutable;

namespace DTC.New.Uploader.Base;

/// <summary>
/// A call to the aircraft's Lua function <c>DTC_&lt;aircraft&gt;_CheckCondition_&lt;Function&gt;</c>,
/// which reads the cockpit and returns true or false. <c>!condition</c> returns the negated
/// condition.
/// </summary>
/// <remarks>
/// Many condition functions compare an argument to display text with <c>==</c>, which is false
/// for a number and a string in Lua. Pass a number as text to those functions, such as
/// <c>Lua.Number(bars)</c>. See https://www.lua.org/manual/5.1/manual.html#2.5.2
/// </remarks>
public sealed record Condition(string Function, ImmutableArray<LuaValue> Arguments, bool Negated)
{
    public Condition(string function, params LuaValue[] arguments)
        : this(function, [.. arguments], Negated: false) { }

    public static Condition operator !(Condition condition) =>
        condition with
        {
            Negated = !condition.Negated,
        };
}
