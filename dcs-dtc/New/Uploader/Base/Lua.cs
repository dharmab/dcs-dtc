using System.Globalization;

namespace DTC.New.Uploader.Base;

/// <summary>
/// Formats C# values as Lua literals for upload scripts.
/// </summary>
/// <remarks>
/// Lua reads only <c>.</c> as a decimal separator and <c>-</c> as a minus sign, so numbers
/// use the invariant culture regardless of the thread's culture. C# writes booleans as
/// <c>True</c> and <c>False</c>, which Lua reads as undefined globals.
/// See https://www.lua.org/manual/5.1/manual.html#2.1
/// </remarks>
public static class Lua
{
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
}
