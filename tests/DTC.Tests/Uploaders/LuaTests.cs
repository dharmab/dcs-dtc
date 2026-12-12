using System.Globalization;
using DTC.New.Uploader.Base;

namespace DTC.Tests.Uploaders;

public class LuaTests
{
    // de-DE writes a decimal comma. sv-SE writes U+2212 as the minus sign under ICU.
    [Theory]
    [InlineData("de-DE")]
    [InlineData("sv-SE")]
    public void NumbersDoNotDependOnTheCurrentCulture(string culture)
    {
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(culture);
        try
        {
            Assert.Equal("-12", Lua.Number(-12));
            Assert.Equal("-1.50", Lua.Number(-1.50M));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void BooleansAreLowercase()
    {
        Assert.Equal("true", Lua.Bool(true));
        Assert.Equal("false", Lua.Bool(false));
    }
}
