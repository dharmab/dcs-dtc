namespace DTC.Tests.Uploaders;

/// <summary>
/// Compares the Lua script that each uploader generates to a snapshot. The script is the
/// sequence of cockpit commands that DCS runs, so a change to a snapshot is a change to what
/// DTC does in the cockpit.
/// </summary>
public class UploaderTests
{
    public static TheoryData<string, bool> Presets =>
        new()
        {
            { "A10", true },
            { "A10-preset-mode", true },
            { "AH64D", true },
            { "AH64D", false },
            { "AH64D-delete-all", true },
            { "AH64D-partial-delete", false },
            { "AV8B", true },
            { "C130", true },
            { "C130-route-range", true },
            { "CH47F", true },
            { "CH47F-route-specific", true },
            { "F14BU", true },
            { "F15E", true },
            { "F15E-route-c", true },
            { "F16C", true },
            { "F16C-wingman", true },
            { "FA18C", true },
            { "FA18C-bullseye-only", true },
            { "KA50", true },
            { "OH58D", true },
        };

    [Theory]
    [MemberData(nameof(Presets))]
    public void UploadScriptMatchesSnapshot(string preset, bool pilot)
    {
        var cfg = Fixtures.LoadPreset(preset);

        var script = UploadScript.Generate(cfg, pilot);

        Assert.NotNull(script);
        Snapshot.MatchLua(script, pilot ? preset : preset + ".cpg");
    }

    public static TheoryData<string> Aircraft => Fixtures.AircraftTheoryData();

    [Theory]
    [MemberData(nameof(Aircraft))]
    public void NewPresetUploadScriptMatchesSnapshot(string aircraft)
    {
        var cfg = Fixtures.NewAircraft(aircraft).NewConfiguration();

        var script = UploadScript.Generate(cfg);

        Snapshot.MatchLua(script ?? "-- no script", "new-" + aircraft);
    }
}
