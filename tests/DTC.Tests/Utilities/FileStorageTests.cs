using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.New.Presets.V2.Base;
using DTC.Utilities;

namespace DTC.Tests.Utilities;

/// <summary>
/// Tests reading and writing files in TestEnvironment.Storage, a temporary folder. Each test
/// uses a TestAircraft with its own presets folder.
/// </summary>
public class FileStorageTests
{
    [Fact]
    public void PresetFileOperations()
    {
        var aircraft = new TestAircraft(typeof(A10Configuration));
        var cfg = new A10Configuration();
        cfg.Upload!.Radios = true;
        var preset = new Preset("Strike", cfg);

        TestEnvironment.Storage.PersistPreset(aircraft, preset);
        Assert.True(TestEnvironment.Storage.PresetExists(aircraft, "Strike"));

        preset.Name = "CAS";
        TestEnvironment.Storage.RenamePresetFile(aircraft, preset, "Strike");
        Assert.False(TestEnvironment.Storage.PresetExists(aircraft, "Strike"));
        Assert.True(TestEnvironment.Storage.PresetExists(aircraft, "CAS"));

        var loaded = ConfigLoader.LoadPresets(TestEnvironment.Storage, aircraft);
        Assert.Equal(new[] { "CAS" }, loaded.Keys);
        Assert.True(((A10Configuration)loaded["CAS"]).Upload!.Radios);

        TestEnvironment.Storage.DeletePreset(aircraft, preset);
        Assert.False(TestEnvironment.Storage.PresetExists(aircraft, "CAS"));
        Assert.Empty(ConfigLoader.LoadPresets(TestEnvironment.Storage, aircraft));
    }

    [Fact]
    public void PresetsFolderIsNamedAfterTheAircraft()
    {
        var aircraft = new TestAircraft(typeof(A10Configuration));

        var path = TestEnvironment.Storage.GetAircraftPresetsPath(aircraft);

        Assert.Equal(
            Path.Combine(TestEnvironment.StorageFolder, "Presets", aircraft.GetAircraftModelName()),
            path
        );
    }

    [Fact]
    public void LoadPresetsReadsV1Files()
    {
        var aircraft = new TestAircraft(typeof(New.Presets.V2.Aircrafts.F16.F16Configuration));
        var folder = TestEnvironment.Storage.GetAircraftPresetsPath(aircraft);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "Old.json"), Fixtures.ReadPreset("V1-F16C"));

        var loaded = ConfigLoader.LoadPresets(TestEnvironment.Storage, aircraft);

        Assert.IsType<New.Presets.V2.Aircrafts.F16.F16Configuration>(loaded["Old"]);
    }

    [Fact]
    public void LoadPresetsSkipsInvalidFiles()
    {
        var aircraft = new TestAircraft(typeof(A10Configuration));
        var folder = TestEnvironment.Storage.GetAircraftPresetsPath(aircraft);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "Invalid.json"), "not json");
        TestEnvironment.Storage.PersistPreset(
            aircraft,
            new Preset("Valid", new A10Configuration())
        );

        var loaded = ConfigLoader.LoadPresets(TestEnvironment.Storage, aircraft);

        Assert.Equal(new[] { "Valid" }, loaded.Keys);
    }

    [Fact]
    public void LoadFileReturnsNullForAMissingFile()
    {
        Assert.Null(
            FileStorage.LoadFile(Path.Combine(TestEnvironment.StorageFolder, "missing.txt"))
        );
    }

    [Fact]
    public void AirbasesAreSortedByTheaterAndName()
    {
        var theaters = FileStorage.LoadAirbases();
        Assert.NotNull(theaters);

        Assert.NotEmpty(theaters);
        Assert.Equal(
            theaters.Select(t => t.Name).Order(StringComparer.CurrentCulture),
            theaters.Select(t => t.Name)
        );
        foreach (var theater in theaters)
        {
            Assert.Equal(
                theater.Airbases.Select(a => a.Name).Order(StringComparer.CurrentCulture),
                theater.Airbases.Select(a => a.Name)
            );
        }
        var items = Theater.GetAirbaseListItems();
        Assert.Equal(theaters.Sum(t => t.Airbases.Length), items.Length);
    }

    [Fact]
    public void EmittersIncludeCustomEmittersFromTheStorageFolder()
    {
        var storage = TestEnvironment.NewStorage();
        var builtIn = storage.LoadEmitters();
        Assert.NotEmpty(builtIn);

        var customPath = Path.Combine(storage.StorageFolder, "dtc-emitters.json");
        File.WriteAllText(customPath, "[" + Json.Serialize(builtIn[0]) + "]");

        Assert.Equal(builtIn.Length + 1, storage.LoadEmitters().Length);
    }
}
