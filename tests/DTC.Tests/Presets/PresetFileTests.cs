using System.Text.Json;
using System.Text.Json.Nodes;
using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.New.Presets.V2.Aircrafts.F15E;
using DTC.New.Presets.V2.Aircrafts.F16;
using DTC.New.Presets.V2.Aircrafts.FA18;
using DTC.New.Presets.V2.Base;
using DTC.Utilities;

namespace DTC.Tests.Presets;

/// <summary>
/// Tests loading and saving preset files. Users keep presets from older DTC versions, so a
/// change that breaks these tests may break their presets.
/// </summary>
public class PresetFileTests
{
    public static TheoryData<string> V2Presets()
    {
        var data = new TheoryData<string>();
        foreach (var path in Directory.EnumerateFiles(Fixtures.PresetsFolder, "*.json").Order())
        {
            var name = Path.GetFileNameWithoutExtension(path);
            if (!name.StartsWith("V1-", StringComparison.Ordinal))
            {
                data.Add(name);
            }
        }
        return data;
    }

    // Loading the F16C fixture fills in missing FCR settings (see ConfigurationTests), so the
    // saved file contains values that the fixture doesn't.
    [Theory]
    [MemberData(nameof(V2Presets))]
    public void SavingALoadedPresetWritesTheSameValues(string preset)
    {
        var cfg = Fixtures.LoadPreset(preset);

        var saved = Fixtures.SaveAndRead(cfg);

        // The fixtures were written by Newtonsoft.Json, which orders properties and formats
        // numbers differently. Compare values, not text. The fixtures omit values equal to the
        // type default, which DTC now writes, so the saved file may contain more values.
        var expected = JsonNode.Parse(Fixtures.ReadPreset(preset));
        var actual = JsonNode.Parse(saved);
        Assert.True(ContainsValues(expected, actual), saved);
    }

    /// <summary>
    /// Returns whether <paramref name="actual"/> contains every value in
    /// <paramref name="expected"/>. Objects in <paramref name="actual"/> may contain other
    /// properties. JsonNode.DeepEquals compares numbers by value and ignores property order.
    /// </summary>
    private static bool ContainsValues(JsonNode? expected, JsonNode? actual)
    {
        if (expected is JsonObject expectedObject && actual is JsonObject actualObject)
        {
            return expectedObject.All(p =>
            {
                var actualHasProperty = actualObject.TryGetPropertyValue(p.Key, out var value);
                return actualHasProperty && ContainsValues(p.Value, value);
            });
        }
        if (expected is JsonArray expectedArray && actual is JsonArray actualArray)
        {
            var sameLength = expectedArray.Count == actualArray.Count;
            return sameLength
                && expectedArray
                    .Zip(actualArray)
                    .All(pair => ContainsValues(pair.First, pair.Second));
        }
        return JsonNode.DeepEquals(expected, actual);
    }

    [Theory]
    [MemberData(nameof(V2Presets))]
    public void SavingAPresetAgainWritesTheSameFile(string preset)
    {
        var first = Fixtures.SaveAndRead(Fixtures.LoadPreset(preset));
        var reloaded = Configuration.FromJson(first, typeof(Configuration));

        var second = Fixtures.SaveAndRead(reloaded);

        Assert.Equal(Normalize(first), Normalize(second));
    }

    [Fact]
    public void OmittedValuesLoadAsTheConstructorDefault()
    {
        // Earlier versions omitted values equal to the type default (0), and the waypoint
        // constructor sets RelativeLongitude to 1. The F-15E uploader also sends 1 for 0.
        var cfg = (F15EConfiguration)Fixtures.LoadPreset("F15E");
        Assert.Equal(1, cfg.RouteA.Waypoints[2].RelativeOffsetLatLong!.RelativeLongitude);
    }

    [Fact]
    public void SavingKeepsValuesThatDifferFromTheConstructorDefault()
    {
        // The CMS constructor sets both bingos to 10.
        var cfg = (F16Configuration)Fixtures.LoadPreset("F16C");
        cfg.CMS.ChaffBingo = 0;
        cfg.CMS.FlareBingo = 0;

        var saved = Fixtures.SaveAndRead(cfg);
        var reloaded = (F16Configuration)Configuration.FromJson(saved, typeof(F16Configuration));

        Assert.Equal(0, reloaded.CMS.ChaffBingo);
        Assert.Equal(0, reloaded.CMS.FlareBingo);
    }

    [Theory]
    [MemberData(nameof(V2Presets))]
    public void LoaderReadsTheAircraftFromTheFile(string preset)
    {
        var aircraft = Json.ParseObject(Fixtures.ReadPreset(preset))["Aircraft"]!.ToString();

        // The type argument is ignored for V2 presets.
        var cfg = Fixtures.LoadPreset(preset, typeof(A10Configuration));

        Assert.Equal(aircraft, cfg.GetAircraftName());
        Assert.Equal(2, cfg.Version);
    }

    [Theory]
    [InlineData("V1-F16C", typeof(F16Configuration))]
    [InlineData("V1-FA18C-defaults", typeof(FA18Configuration))]
    [InlineData("V1-F15E-defaults", typeof(F15EConfiguration))]
    public void V1PresetConvertsToV2(string preset, Type type)
    {
        var cfg = Fixtures.LoadPreset(preset, type);

        Assert.IsType(type, cfg);
        Snapshot.MatchText(Fixtures.SaveAndRead(cfg), preset + ".converted.json");
    }

    [Fact]
    public void V1PresetWithoutSomeSystemsConvertsWithThoseSystemsNull()
    {
        // V1 presets saved from "Save selected systems" omit the systems that were not selected.
        var json =
            """{ "Waypoints": { "EnableUpload": true, "Waypoints": [] }, "CMS": { "ChaffBingo": 3 } }""";

        var cfg = (F16Configuration)Configuration.FromJson(json, typeof(F16Configuration));

        Assert.NotNull(cfg.Waypoints);
        Assert.NotNull(cfg.CMS);
        Assert.Equal(3, cfg.CMS.ChaffBingo);
        Assert.Null(cfg.Radios);
        Assert.Null(cfg.MFD);
        Assert.Null(cfg.HARM);
        Assert.Null(cfg.HTS);
        Assert.Null(cfg.Misc);
        Assert.Null(cfg.Datalink);
        Assert.Null(cfg.Upload);
        Assert.Null(cfg.WaypointsCapture);
    }

    [Fact]
    public void V1PresetWithHARMAndNullHTSConverts()
    {
        var json = """{ "HARM": { "EnableUpload": true }, "HTS": null }""";

        var cfg = (F16Configuration)Configuration.FromJson(json, typeof(F16Configuration));

        Assert.NotNull(cfg);
        Assert.NotNull(cfg.HARM);
    }

    [Fact]
    public void V1PresetForAnAircraftWithoutAV1LoaderReturnsNull()
    {
        Assert.Null(Configuration.FromJson("{}", typeof(A10Configuration)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("""{ "Version": 2, "Aircraft": "MiG-21", "Upload": {} }""")]
    public void InvalidPresetReturnsNull(string json)
    {
        Assert.Null(Configuration.FromJson(json, typeof(F16Configuration)));
    }

    [Fact]
    public void JsonWithUploadSettingsAndNoVersionLoadsAsV2()
    {
        var json = """{ "Aircraft": "A10", "Upload": { "Waypoints": true } }""";

        var cfg = (A10Configuration)Configuration.FromJson(json, typeof(A10Configuration));

        Assert.True(cfg.Upload.Waypoints);
    }

    [Theory]
    [InlineData("F16C")]
    [InlineData("FA18C")]
    [InlineData("F15E")]
    [InlineData("AH64D")]
    [InlineData("OH58D")]
    public void CompressedStringLoadsTheSamePreset(string preset)
    {
        var cfg = Fixtures.LoadPreset(preset);

        var loaded = Configuration.FromCompressedString(cfg.ToCompressedString(), cfg.GetType());

        Assert.Equal(cfg.ToJson(), loaded.ToJson());
    }

    [Theory]
    [InlineData("")]
    [InlineData("not base64")]
    [InlineData("aGVsbG8=")]
    public void InvalidCompressedStringReturnsNull(string s)
    {
        Assert.Null(Configuration.FromCompressedString(s, typeof(F16Configuration)));
    }

    [Fact]
    public void CloneReturnsAnEqualCopy()
    {
        var cfg = Fixtures.LoadPreset("F16C");

        var clone = cfg.Clone();

        Assert.NotSame(cfg, clone);
        Assert.Equal(cfg.ToJson(), clone.ToJson());
    }

    public static TheoryData<string> Aircraft => Fixtures.AircraftTheoryData();

    [Theory]
    [MemberData(nameof(Aircraft))]
    public void NewPresetMatchesSnapshot(string aircraft)
    {
        var cfg = Fixtures.NewAircraft(aircraft).NewConfiguration();

        // Indents the JSON so that snapshot diffs are readable.
        var indented = new JsonSerializerOptions(Json.Options) { WriteIndented = true };
        var json = JsonSerializer.Serialize(Json.ParseObject(cfg.ToJson()), indented);

        Snapshot.MatchText(json, "new-" + aircraft + ".json");
    }

    [Fact]
    public void SystemsMatchSnapshot()
    {
        // The UI lists the systems in this order, and "Save selected systems" uses the names.
        var lines = Fixtures.AircraftCodes.Select(code =>
        {
            var systems = Fixtures.NewAircraft(code).NewConfiguration().GetSystems();
            var names = systems.Select(s =>
                $"{s.SystemName} ({s.PropertyName}{(s.IgnoreForLoadSave ? ", ignored for load and save" : "")})"
            );
            return code + ": " + string.Join(", ", names);
        });

        Snapshot.MatchText(string.Join("\n", lines), "systems.txt");
    }

    private static string Normalize(string json)
    {
        return json.ReplaceLineEndings("\n").TrimEnd();
    }
}
