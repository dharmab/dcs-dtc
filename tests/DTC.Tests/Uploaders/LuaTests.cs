using System.Collections.Immutable;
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

    [Fact]
    public void StringsEscapeQuotesBackslashesAndControlCharacters()
    {
        Assert.Equal("\"O'Neil \\\"1\\\" \\0101\"", Lua.String("O'Neil \"1\" \n1"));
    }

    [Fact]
    public void TablesWriteFieldsInOrder()
    {
        var table = new LuaValue.Table([("b", 1), ("a", "x"), ("c", false)]);

        Assert.Equal("{ b = 1, a = \"x\", c = false }", Lua.Value(table));
    }

    [Fact]
    public void ScriptIndentsNestedBlocks()
    {
        var device = new TestDevice();
        Statement[] statements =
        [
            new Statement.Press(new TestCommand(device, 3001, delayFactor: 1, postDelayFactor: 2)),
            new Statement.If(
                !new Condition("Ready", "left", 2),
                [new Statement.Wait(null)],
                [
                    new Statement.Loop(
                        5,
                        new Condition("Done"),
                        [new Statement.Call("Step", [1.5M, true])]
                    ),
                ]
            ),
            new Statement.If(new Condition("Ready"), [new Statement.Wait(300)], []),
            new Statement.Press(new TestCommand(device, 3002, delayFactor: -1, postDelayFactor: 0)),
        ];

        var lua = Lua.Render(new Script("F16C", 50, [.. statements]));

        // Git may check out this file with CRLF line endings on Windows, which the raw string
        // literal keeps. Lua.Render writes LF.
        Assert.Equal(
            """
            DTC_ExecCommand(17, 3001, 50, 1, 100)
            if not DTC_F16C_CheckCondition_Ready("left", 2) then
                DTC_Wait()
            else
                for _ = 1, 5 do
                    if DTC_F16C_CheckCondition_Done() then
                        break
                    end
                    DTC_F16C_ExecCmd_Step(1.5, true)
                    coroutine.yield()
                end
            end
            if DTC_F16C_CheckCondition_Ready() then
                DTC_Wait(300)
            end
            DTC_ExecCommand(17, 3002, -1, 1, 0)

            """.ReplaceLineEndings("\n"),
            lua
        );
    }

    [Fact]
    public void ScriptLeavesOutEmptyBlocks()
    {
        Statement[] statements =
        [
            new Statement.If(new Condition("Ready"), [], []),
            new Statement.If(new Condition("Ready"), [], [new Statement.Wait(100)]),
            new Statement.If(!new Condition("Done"), [], [new Statement.Wait(200)]),
        ];

        var lua = Lua.Render(new Script("F16C", 50, [.. statements]));

        Assert.Equal(
            """
            if not DTC_F16C_CheckCondition_Ready() then
                DTC_Wait(100)
            end
            if DTC_F16C_CheckCondition_Done() then
                DTC_Wait(200)
            end

            """.ReplaceLineEndings("\n"),
            lua
        );
    }

    [Theory]
    [InlineData("Step()")]
    [InlineData("Step; os.exit()")]
    [InlineData("")]
    public void FunctionNamesMustBeLuaIdentifiers(string function)
    {
        var script = new Script("F16C", 50, [new Statement.Call(function, [])]);

        Assert.Throws<ArgumentException>(() => Lua.Render(script));
    }

    private sealed class TestDevice : Device
    {
        public override int Id => 17;
        public override string Name => "UFC";
    }

    private sealed class TestCommand(
        Device device,
        int id,
        decimal delayFactor,
        decimal postDelayFactor
    ) : Command(device)
    {
        public override int Id => id;
        public override decimal DelayFactor => delayFactor;
        public override decimal Activation => 1;
        public override decimal PostDelayFactor => postDelayFactor;
    }
}
