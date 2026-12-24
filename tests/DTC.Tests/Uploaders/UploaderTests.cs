using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.AH64D;
using DTC.New.Presets.V2.Aircrafts.C130;
using DTC.New.Presets.V2.Aircrafts.CH47F;
using DTC.New.Presets.V2.Aircrafts.F16;
using DTC.New.Presets.V2.Aircrafts.FA18;
using DTC.New.Presets.V2.Aircrafts.FA18.Systems;
using DTC.New.Presets.V2.Aircrafts.OH58D;
using DTC.New.Presets.V2.Base;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;

namespace DTC.Tests.Uploaders;

/// <summary>
/// Compares the Lua script that each uploader generates to a snapshot. The script is the
/// sequence of cockpit commands that DCS runs, so a change to a snapshot is a change to what
/// DTC does in the cockpit.
/// </summary>
public class UploaderTests
{
    public static readonly TheoryData<string, bool> Presets = new()
    {
        { "A10", true },
        { "A10-cdu", true },
        { "A10-mfds", true },
        { "A10-preset-mode", true },
        { "A10-wind", true },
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

    // de-DE writes a decimal comma, which Lua reads as an argument separator. sv-SE writes
    // U+2212 as the minus sign under ICU. tr-TR uppercases "i" to "İ". None of these has a key.
    public static TheoryData<string, bool, string> PresetsAndCultures()
    {
        var data = new TheoryData<string, bool, string>();
        foreach (var row in Presets)
        {
            var (preset, pilot) = row.Data;
            foreach (var culture in new[] { "de-DE", "sv-SE", "tr-TR" })
            {
                data.Add(preset, pilot, culture);
            }
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(PresetsAndCultures))]
    public void UploadScriptDoesNotDependOnTheCulture(string preset, bool pilot, string culture)
    {
        var cfg = Fixtures.LoadPreset(preset);
        var expected = UploadScript.Generate(cfg, pilot);

        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(culture);
        try
        {
            Assert.Equal(expected, UploadScript.Generate(cfg, pilot));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void OH58DRadioUploadWithSomeModesAndFrequencies()
    {
        var cfg = new OH58DConfiguration();
        cfg.Upload!.Radios = true;
        var radio = cfg.Radios!.Radio;
        // Only the VHF radio (2) has a mode, and the preset has only a UHF frequency.
        radio.SetSelectedMode(2, RadioMode.Preset);
        radio.SetSelectedPreset(2, "1");
        radio.AddPreset(new Radio6Preset(1) { Frequencies = { "251.000" } });

        var script = UploadScript.Generate(cfg);

        Assert.NotNull(script);
        Assert.Contains("setType(3, 0, 1)", script);
        Assert.DoesNotContain("setType(2,", script);
    }

    [Fact]
    public void AH64DRadioUploadWithFewerThanSixFrequencies()
    {
        var cfg = new AH64DConfiguration();
        cfg.Upload!.Radios = true;
        cfg.Radios!.Radio.AddPreset(new Radio6Preset(1) { Frequencies = { "251.000" } });

        var script = UploadScript.Generate(cfg);

        Assert.NotNull(script);
    }

    [Fact]
    public void AH64DKeyboardTypesLowercaseAsUppercaseAndSkipsCharactersWithoutAKey()
    {
        var withUnsupported = (AH64DConfiguration)Fixtures.LoadPreset("AH64D");
        withUnsupported.Waypoints!.Waypoints[0].Free = "a_b";
        var withUppercase = (AH64DConfiguration)Fixtures.LoadPreset("AH64D");
        withUppercase.Waypoints!.Waypoints[0].Free = "AB";

        var script = UploadScript.Generate(withUnsupported);

        Assert.Equal(UploadScript.Generate(withUppercase), script);
    }

    [Theory]
    [InlineData("C130")]
    [InlineData("CH47F")]
    public void WaypointWithoutANameUploadsLikeAnEmptyName(string preset)
    {
        var withNull = Fixtures.LoadPreset(preset);
        Waypoints(withNull)[0].Name = null!;
        var withEmpty = Fixtures.LoadPreset(preset);
        Waypoints(withEmpty)[0].Name = "";

        var script = UploadScript.Generate(withNull);

        Assert.Equal(UploadScript.Generate(withEmpty), script);
    }

    [Fact]
    public void C130SelectsAPresetForARadioWithoutPresets()
    {
        var cfg = (C130Configuration)Fixtures.LoadPreset("C130");
        cfg.Upload!.Waypoints = false;
        cfg.Upload.Route = false;
        cfg.Radios!.Radio2.Presets = null;

        var script = UploadScript.Generate(cfg);

        Assert.NotNull(script);
        Snapshot.MatchLua(script, "C130-selected-preset-without-presets");
    }

    private static List<IWaypoint> Waypoints(Configuration cfg)
    {
        return cfg switch
        {
            C130Configuration c => c.Waypoints!.Waypoints.Cast<IWaypoint>().ToList(),
            CH47FConfiguration c => c.Waypoints!.Waypoints.Cast<IWaypoint>().ToList(),
            _ => throw new ArgumentException(cfg.GetType().Name),
        };
    }

    [Fact]
    public void FA18SequenceInRangeModeWithoutARangeEntersNoWaypoints()
    {
        var withoutRange = (FA18Configuration)Fixtures.LoadPreset("FA18C");
        withoutRange.Sequences!.Seq2.Waypoints = new();
        var withEmptyRange = (FA18Configuration)Fixtures.LoadPreset("FA18C");
        withEmptyRange.Sequences!.Seq2.Mode = SequenceMode.UseSpecific;
        withEmptyRange.Sequences.Seq2.Waypoints = new();

        var script = UploadScript.Generate(withoutRange);

        Assert.Equal(UploadScript.Generate(withEmptyRange), script);
    }

    [Theory]
    [InlineData("VP1")]
    [InlineData("VP123")]
    public void F16DatalinkSkipsACallsignThatIsNotFourCharacters(string callsign)
    {
        var withInvalid = (F16Configuration)Fixtures.LoadPreset("F16C");
        withInvalid.Datalink!.OwnCallsign = callsign;
        var withoutCallsign = (F16Configuration)Fixtures.LoadPreset("F16C");
        withoutCallsign.Datalink!.EnableOwnCallsign = false;

        var script = UploadScript.Generate(withInvalid);

        Assert.Equal(UploadScript.Generate(withoutCallsign), script);
    }

    [Theory]
    [InlineData("251")]
    [InlineData("30.5")]
    public void F16RadiosSkipAPresetWithAFrequencyThatCannotBeTyped(string frequency)
    {
        var withInvalid = (F16Configuration)Fixtures.LoadPreset("F16C");
        withInvalid.Radios!.Radio1.Presets!.Add(new RadioPreset(5) { Frequency = frequency });
        var withoutInvalid = (F16Configuration)Fixtures.LoadPreset("F16C");

        var script = UploadScript.Generate(withInvalid);

        Assert.Equal(UploadScript.Generate(withoutInvalid), script);
    }

    [Theory]
    [InlineData("127")]
    [InlineData("30.5")]
    public void F16RadiosSkipASelectedFrequencyThatCannotBeTyped(string frequency)
    {
        var withInvalid = (F16Configuration)Fixtures.LoadPreset("F16C");
        withInvalid.Radios!.Radio2.SelectedFrequency = frequency;
        var withoutSelection = (F16Configuration)Fixtures.LoadPreset("F16C");
        withoutSelection.Radios!.Radio2.SelectedFrequency = null;

        var script = UploadScript.Generate(withInvalid);

        Assert.Equal(UploadScript.Generate(withoutSelection), script);
    }

    [Fact]
    public void FA18RadiosSkipAPresetWithAFrequencyWithoutADecimalPoint()
    {
        var withInvalid = (FA18Configuration)Fixtures.LoadPreset("FA18C");
        withInvalid.Radios!.Radio1.Presets!.Add(new RadioPreset(5) { Frequency = "251" });
        var withoutInvalid = (FA18Configuration)Fixtures.LoadPreset("FA18C");

        var script = UploadScript.Generate(withInvalid);

        Assert.Equal(UploadScript.Generate(withoutInvalid), script);
    }

    [Fact]
    public void FA18RadiosSkipASelectedFrequencyWithoutADecimalPoint()
    {
        var withInvalid = (FA18Configuration)Fixtures.LoadPreset("FA18C");
        withInvalid.Radios!.Radio2.SelectedFrequency = "127";
        var withoutSelection = (FA18Configuration)Fixtures.LoadPreset("FA18C");
        withoutSelection.Radios!.Radio2.SelectedFrequency = null;

        var script = UploadScript.Generate(withInvalid);

        Assert.Equal(UploadScript.Generate(withoutSelection), script);
    }

    public static TheoryData<string> Aircraft => Fixtures.AircraftTheoryData();

    [Theory]
    [MemberData(nameof(Aircraft))]
    public void NewPresetUploadScriptMatchesSnapshot(string aircraft)
    {
        var cfg = Fixtures.NewAircraft(aircraft).NewConfiguration();

        var script = UploadScript.Generate(cfg);

        Snapshot.MatchLua(script ?? "-- no script\n", "new-" + aircraft);
    }

    // A new preset has nothing ticked in its upload settings.
    [Theory]
    [MemberData(nameof(Aircraft))]
    public void UploadWithNothingToSendShowsAMessage(string aircraft)
    {
        var cfg = Fixtures.NewAircraft(aircraft).NewConfiguration();

        Assert.Equal(Uploader.NothingToUploadMessage, UploadScript.GenerateMessage(cfg));
    }

    [Fact]
    public void UploadWithAScriptShowsNoMessage()
    {
        Assert.Null(UploadScript.GenerateMessage(Fixtures.LoadPreset("A10-mfds")));
    }
}
