using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.New.Presets.V2.Base;
using DTC.Utilities;

namespace DTC.Tests.Utilities;

/// <summary>
/// Tests reading and writing files. TestEnvironment points the storage folder at a temporary
/// folder, and each test uses a TestAircraft with its own presets folder.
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

        FileStorage.PersistPreset(aircraft, preset);
        Assert.True(FileStorage.PresetExists(aircraft, "Strike"));

        preset.Name = "CAS";
        FileStorage.RenamePresetFile(aircraft, preset, "Strike");
        Assert.False(FileStorage.PresetExists(aircraft, "Strike"));
        Assert.True(FileStorage.PresetExists(aircraft, "CAS"));

        var loaded = ConfigLoader.LoadPresets(aircraft);
        Assert.Equal(new[] { "CAS" }, loaded.Keys);
        Assert.True(((A10Configuration)loaded["CAS"]).Upload!.Radios);

        FileStorage.DeletePreset(aircraft, preset);
        Assert.False(FileStorage.PresetExists(aircraft, "CAS"));
        Assert.Empty(ConfigLoader.LoadPresets(aircraft));
    }

    [Fact]
    public void PresetsFolderIsNamedAfterTheAircraft()
    {
        var aircraft = new TestAircraft(typeof(A10Configuration));

        var path = FileStorage.GetAircraftPresetsPath(aircraft);

        Assert.Equal(
            Path.Combine(TestEnvironment.StorageFolder, "Presets", aircraft.GetAircraftModelName()),
            path
        );
    }

    [Fact]
    public void LoadPresetsReadsV1Files()
    {
        var aircraft = new TestAircraft(typeof(New.Presets.V2.Aircrafts.F16.F16Configuration));
        var folder = FileStorage.GetAircraftPresetsPath(aircraft);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "Old.json"), Fixtures.ReadPreset("V1-F16C"));

        var loaded = ConfigLoader.LoadPresets(aircraft);

        Assert.IsType<New.Presets.V2.Aircrafts.F16.F16Configuration>(loaded["Old"]);
    }

    [Fact]
    public void LoadPresetsSkipsInvalidFiles()
    {
        var aircraft = new TestAircraft(typeof(A10Configuration));
        var folder = FileStorage.GetAircraftPresetsPath(aircraft);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "Invalid.json"), "not json");
        FileStorage.PersistPreset(aircraft, new Preset("Valid", new A10Configuration()));

        var loaded = ConfigLoader.LoadPresets(aircraft);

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
        var builtIn = FileStorage.LoadEmitters();
        Assert.NotEmpty(builtIn);

        var customPath = Path.Combine(TestEnvironment.StorageFolder, "dtc-emitters.json");
        File.WriteAllText(customPath, "[" + Json.Serialize(builtIn[0]) + "]");
        try
        {
            Assert.Equal(builtIn.Length + 1, FileStorage.LoadEmitters().Length);
        }
        finally
        {
            File.Delete(customPath);
        }
    }

    [Fact]
    public void SettingsHaveDefaultsAndMinimumDelays()
    {
        // The settings file is copied from dtc-settings.json, which sets only the ports.
        Assert.Equal(43001, Settings.TCPSendPort);
        Assert.Equal(43000, Settings.UDPReceivePort);
        Assert.Equal(70, Settings.StrikeEagleCommandDelayMs);
        Assert.Equal(220, Settings.ViperCommandDelayMs);
        Assert.Equal(220, Settings.HornetCommandDelayMs);
        Assert.Equal(100, Settings.ApacheCommandDelayMs);
        Assert.Equal(150, Settings.C130CommandDelayMs);
        Assert.Equal(150, Settings.A10CommandDelayMs);
        Assert.Equal("Ctrl+Shift+d", Settings.CaptureDialogShortcut);
        Assert.Equal("Ctrl+Shift+k", Settings.KneeboardDialogShortcut);
        Assert.True(File.Exists(Path.Combine(TestEnvironment.StorageFolder, "dtc-settings.json")));
    }
}
