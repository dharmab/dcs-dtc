using System.Collections.Immutable;

namespace DTC.New.Uploader.Base;

/// <summary>
/// An argument of a Lua function call in an upload script. <see cref="Lua.Render"/> writes it as
/// a Lua literal. C# numbers, strings and booleans convert to a <see cref="LuaValue"/>
/// implicitly, so a caller can write <c>Call("SetAMFM", 3, "FM")</c>.
/// </summary>
public abstract record LuaValue
{
    public sealed record Number(decimal Value) : LuaValue;

    public sealed record String(string Value) : LuaValue;

    public sealed record Boolean(bool Value) : LuaValue;

    /// <summary>
    /// A table with string keys, such as <c>{ delay = 55, activation = 1 }</c>. Lua writes the
    /// fields in order.
    /// </summary>
    public sealed record Table(ImmutableArray<(string Key, LuaValue Value)> Fields) : LuaValue;

    public static implicit operator LuaValue(int value) => new Number(value);

    public static implicit operator LuaValue(decimal value) => new Number(value);

    public static implicit operator LuaValue(string value) => new String(value);

    public static implicit operator LuaValue(bool value) => new Boolean(value);
}
