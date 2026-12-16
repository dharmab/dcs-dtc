using System.Collections.Immutable;

namespace DTC.New.Uploader.Base;

/// <summary>
/// A call to the aircraft's Lua function <c>DTC_&lt;aircraft&gt;_CheckCondition_&lt;Function&gt;</c>,
/// which reads the cockpit and returns true or false. <c>!condition</c> returns the negated
/// condition.
/// </summary>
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
