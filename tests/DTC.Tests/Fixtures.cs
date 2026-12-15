using DTC.New.Presets.V2.Base;
using DTC.Utilities;

namespace DTC.Tests;

/// <summary>
/// Reads the preset files in Fixtures/Presets. Each file is a preset as DTC saves it to disk.
/// </summary>
internal static class Fixtures
{
    public static string PresetsFolder =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "Presets");

    public static string ReadPreset(string name)
    {
        return File.ReadAllText(Path.Combine(PresetsFolder, name + ".json"));
    }

    /// <summary>
    /// Reads a file in Fixtures/CombatFlite. The files are written by hand from the elements
    /// that the CombatFlite parsers read. They are not exports from CombatFlite.
    /// </summary>
    public static string ReadCombatFlite(string fileName)
    {
        return File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "CombatFlite", fileName)
        );
    }

    /// <summary>
    /// Loads a preset the way the app does. ConfigLoader reads the aircraft from the file, so
    /// <paramref name="type"/> matters only for V1 presets, which do not name their aircraft.
    /// </summary>
    public static Configuration LoadPreset(string name, Type? type = null)
    {
        var cfg = Configuration.FromJson(ReadPreset(name), type ?? typeof(Configuration));
        Assert.NotNull(cfg);
        return cfg;
    }

    /// <summary>
    /// Loads a configuration of type <typeparamref name="T"/> from JSON, and fails the test
    /// if the JSON does not load.
    /// </summary>
    public static T FromJson<T>(string json)
        where T : Configuration
    {
        return Assert.IsAssignableFrom<T>(Configuration.FromJson(json, typeof(T)));
    }

    public static readonly string[] AircraftCodes =
    {
        "A10",
        "AH64D",
        "AV8B",
        "C130",
        "CH47F",
        "F14BU",
        "F15E",
        "F16C",
        "FA18C",
        "KA50",
        "OH58D",
    };

    /// <summary>
    /// Creates a new instance of an aircraft, with presets in TestEnvironment.Storage.
    /// </summary>
    public static Aircraft NewAircraft(string code)
    {
        return code switch
        {
            "A10" => new New.Presets.V2.Aircrafts.A10.A10Aircraft(TestEnvironment.Storage),
            "AH64D" => new New.Presets.V2.Aircrafts.AH64D.AH64DAircraft(TestEnvironment.Storage),
            "AV8B" => new New.Presets.V2.Aircrafts.AV8B.AV8BAircraft(TestEnvironment.Storage),
            "C130" => new New.Presets.V2.Aircrafts.C130.C130Aircraft(TestEnvironment.Storage),
            "CH47F" => new New.Presets.V2.Aircrafts.CH47F.CH47FAircraft(TestEnvironment.Storage),
            "F14BU" => new New.Presets.V2.Aircrafts.F14BU.F14BUAircraft(TestEnvironment.Storage),
            "F15E" => new New.Presets.V2.Aircrafts.F15E.F15EAircraft(TestEnvironment.Storage),
            "F16C" => new New.Presets.V2.Aircrafts.F16.F16Aircraft(TestEnvironment.Storage),
            "FA18C" => new New.Presets.V2.Aircrafts.FA18.FA18Aircraft(TestEnvironment.Storage),
            "KA50" => new New.Presets.V2.Aircrafts.KA50.KA50Aircraft(TestEnvironment.Storage),
            "OH58D" => new New.Presets.V2.Aircrafts.OH58D.OH58DAircraft(TestEnvironment.Storage),
            _ => throw new ArgumentException($"Unknown aircraft {code}"),
        };
    }

    public static TheoryData<string> AircraftTheoryData()
    {
        var data = new TheoryData<string>();
        foreach (var code in AircraftCodes)
        {
            data.Add(code);
        }
        return data;
    }

    /// <summary>
    /// Saves a configuration to TestEnvironment.Storage and returns the file contents.
    /// </summary>
    public static string SaveAndRead(Configuration cfg)
    {
        var aircraft = new TestAircraft(cfg.GetType());
        var preset = new Preset("preset", cfg);
        TestEnvironment.Storage.PersistPreset(aircraft, preset);
        var path = Path.Combine(
            TestEnvironment.Storage.GetAircraftPresetsPath(aircraft),
            "preset.json"
        );
        return File.ReadAllText(path);
    }
}

/// <summary>
/// An aircraft with a unique model name, so that each test reads and writes its own folder of
/// presets in the test storage folder.
/// </summary>
internal sealed class TestAircraft(Type configurationType) : IAircraft
{
    private readonly string modelName = "Test-" + Guid.NewGuid().ToString("N");

    public Type GetAircraftConfigurationType()
    {
        return configurationType;
    }

    public string GetAircraftModelName()
    {
        return modelName;
    }
}
