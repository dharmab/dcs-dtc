using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.New.Presets.V2.Aircrafts.F15E;
using DTC.New.Presets.V2.Aircrafts.F16;
using DTC.New.Presets.V2.Aircrafts.F16.Systems;
using DTC.New.Presets.V2.Aircrafts.OH58D;
using DTC.New.Presets.V2.Base;
using DTC.New.Presets.V2.Base.Systems;
using DTC.Utilities;

namespace DTC.Tests.Presets;

public class ConfigurationTests
{
    [Fact]
    public void CopyToFileAcceptsSystemsFromAnotherInstance()
    {
        // GetSystems is never called on cfg.
        var cfg = (F16Configuration)Fixtures.LoadPreset("F16C");
        var selected = new F16Configuration()
            .GetSystems()
            .Where(s => s.PropertyName == "Radios")
            .ToList();
        var path = Path.Combine(TestEnvironment.StorageFolder, Guid.NewGuid() + ".json");

        cfg.CopyToFile(selected, path);

        var saved = Fixtures.FromJson<F16Configuration>(File.ReadAllText(path));
        Assert.Equal(cfg.Radios!.Radio1.SelectedPreset, saved.Radios!.Radio1.SelectedPreset);
        Assert.Null(saved.Waypoints);
    }

    [Fact]
    public void CopyToFileSavesOnlyTheSelectedSystems()
    {
        var cfg = (F16Configuration)Fixtures.LoadPreset("F16C");
        var systems = cfg.GetSystems();
        var selected = systems.Where(s => s.PropertyName is "Waypoints" or "Radios").ToList();
        var path = Path.Combine(TestEnvironment.StorageFolder, Guid.NewGuid() + ".json");

        cfg.CopyToFile(selected, path);

        var saved = Fixtures.FromJson<F16Configuration>(File.ReadAllText(path));
        Assert.Equal(cfg.Waypoints!.Waypoints.Count, saved.Waypoints!.Waypoints.Count);
        Assert.Equal(cfg.Radios!.Radio1.SelectedPreset, saved.Radios!.Radio1.SelectedPreset);
        Assert.Null(saved.CMS);
        Assert.Null(saved.Misc);
        Assert.Null(saved.Upload);
        Assert.True(saved.HasSystems(selected));
        Assert.False(saved.HasSystems(systems));
        // The original is unchanged.
        Assert.NotNull(cfg.CMS);
    }

    [Fact]
    public void CopySystemsFromCopiesOnlyTheGivenSystemsThatAreNotNull()
    {
        var source = (F16Configuration)Fixtures.LoadPreset("F16C");
        source.Misc = null!;
        var target = new F16Configuration();
        var systems = target.GetSystems();
        var selected = systems.Where(s => s.PropertyName is "Waypoints" or "Misc").ToList();
        var targetMisc = target.Misc;

        target.CopySystemsFrom(selected, source);

        Assert.Same(source.Waypoints, target.Waypoints);
        Assert.Same(targetMisc, target.Misc);
        Assert.NotSame(source.CMS, target.CMS);
    }

    [Fact]
    public void CopyConfigurationCopiesEverySystemThatIsNotNull()
    {
        var source = (F16Configuration)Fixtures.LoadPreset("F16C");
        source.HARM = null!;
        var target = new F16Configuration();
        var targetHarm = target.HARM;

        target.CopyConfiguration(source);

        Assert.Same(source.Waypoints, target.Waypoints);
        Assert.Same(source.Datalink, target.Datalink);
        Assert.Same(targetHarm, target.HARM);
    }

    [Fact]
    public void ClearAllSystemsSetsEverySystemToNull()
    {
        var cfg = new A10Configuration();

        cfg.ClearAllSystems();

        Assert.All(cfg.GetSystems(), s => Assert.True(cfg.IsSystemNull(s)));
        Assert.Null(cfg.Waypoints);
        Assert.Equal("A10", cfg.GetAircraftName());
    }

    [Fact]
    public void F16LoadAddsDegreeSignsToDottedCoordinates()
    {
        // DTC 6 and earlier saved coordinates as "N 41.36.123".
        var json = """
            { "Version": 2, "Aircraft": "F16C",
              "Waypoints": { "Waypoints": [ { "Sequence": 1, "Latitude": "N 41.36.123", "Longitude": "E 041.36.456" } ] } }
            """;

        var cfg = Fixtures.FromJson<F16Configuration>(json);

        Assert.Equal("N 41°36.123’", cfg.Waypoints!.Waypoints[0].Latitude);
        Assert.Equal("E 041°36.456’", cfg.Waypoints.Waypoints[0].Longitude);
    }

    [Fact]
    public void F16LoadAddsTheSixthCMSProgramToPresetsWithFive()
    {
        var programs = string.Join(
            ",",
            Enumerable
                .Range(1, 5)
                .Select(n => $$"""{ "Number": {{n}}, "ChaffBurstQty": 9, "ToBeUpdated": true }""")
        );
        var json =
            $$"""{ "Version": 2, "Aircraft": "F16C", "CMS": { "Programs": [ {{programs}} ] } }""";

        var cfg = Fixtures.FromJson<F16Configuration>(json);

        Assert.Equal(6, cfg.CMS!.Programs.Length);
        Assert.Equal(9, cfg.CMS.Programs[4].ChaffBurstQty);
        Assert.Equal(6, cfg.CMS.Programs[5].Number);
        Assert.False(cfg.CMS.Programs[5].ToBeUpdated);
        Assert.Equal(0.02M, cfg.CMS.Programs[5].ChaffBurstInterval);
        Assert.Equal("00.020", cfg.CMS.Programs[5].GetChaffBurstInterval());
    }

    [Fact]
    public void F16LoadPadsRadioFrequenciesToThreeDecimals()
    {
        var json = """
            { "Version": 2, "Aircraft": "F16C",
              "Radios": { "Radio1": { "SelectedFrequency": "251.25", "Presets": [ { "Number": 1, "Frequency": "127.50" } ] },
                          "Radio2": { "SelectedFrequency": "127.5", "Presets": [ { "Number": 1, "Frequency": "30.000" } ] } } }
            """;

        var cfg = Fixtures.FromJson<F16Configuration>(json);

        Assert.Equal("251.250", cfg.Radios!.Radio1.SelectedFrequency);
        Assert.Equal("127.500", cfg.Radios.Radio1.Presets![0].Frequency);
        Assert.Equal("127.5", cfg.Radios.Radio2.SelectedFrequency);
        Assert.Equal("30.000", cfg.Radios.Radio2.Presets![0].Frequency);
    }

    [Fact]
    public void F16LoadFillsMissingFCRSettingsOnMFDsThatShowTheFCR()
    {
        var json = """
            { "Version": 2, "Aircraft": "F16C",
              "MFD": { "Configurations": [
                { "Mode": 1, "LeftMFD": { "Page1": 2, "Page2": 1, "Page3": 1, "SelectedPage": 1 }, "RightMFD": { "Page1": 4, "Page2": 1, "Page3": 1, "SelectedPage": 1 } },
                { "Mode": 3, "LeftMFD": { "Page1": 1, "Page2": 2, "Page3": 1, "SelectedPage": 1 }, "RightMFD": { "Page1": 4, "Page2": 1, "Page3": 1, "SelectedPage": 1 } },
                { "Mode": 4, "LeftMFD": { "Page1": 2, "Page2": 1, "Page3": 1, "SelectedPage": 1 }, "RightMFD": { "Page1": 4, "Page2": 1, "Page3": 1, "SelectedPage": 1 } }
              ] } }
            """;

        var cfg = Fixtures.FromJson<F16Configuration>(json);

        var nav = cfg.MFD!.Configurations[0];
        Assert.Equal(
            (FCRMode.RWS, 6, 4, 40),
            (nav.LeftMFD.FCRMode, nav.LeftMFD.FCRAzimuth, nav.LeftMFD.FCRBars, nav.LeftMFD.FCRRange)
        );
        Assert.Null(nav.RightMFD.FCRMode);
        var ag = cfg.MFD.Configurations[1];
        Assert.Equal(
            (FCRMode.GM, 6, (int?)null, 40),
            (ag.LeftMFD.FCRMode, ag.LeftMFD.FCRAzimuth, ag.LeftMFD.FCRBars, ag.LeftMFD.FCRRange)
        );
        var dgft = cfg.MFD.Configurations[2];
        Assert.Null(dgft.LeftMFD.FCRMode);
    }

    [Fact]
    public void F15ELoadRenumbersZeroBasedRadioPresets()
    {
        var json = """
            { "Version": 2, "Aircraft": "F15E",
              "Radios": { "Radio1": { "Presets": [ { "Number": 0, "Frequency": "251.000" }, { "Number": 1, "Frequency": "252.000" } ] },
                          "Radio2": { "Presets": [ { "Number": 1, "Frequency": "133.000" } ] } } }
            """;

        var cfg = Fixtures.FromJson<F15EConfiguration>(json);

        Assert.Equal(new[] { 1, 2 }, cfg.Radios!.Radio1.Presets!.Select(p => p.Number));
        Assert.Equal(new[] { 1 }, cfg.Radios.Radio2.Presets!.Select(p => p.Number));
    }

    [Fact]
    public void F15ELoadCreatesMissingWSODisplays()
    {
        var json =
            """{ "Version": 2, "Aircraft": "F15E", "Displays": { "WSO": { "LeftMPD": null } } }""";

        var cfg = Fixtures.FromJson<F15EConfiguration>(json);

        Assert.NotNull(cfg.Displays!.WSO.LeftMPCD);
        Assert.NotNull(cfg.Displays.WSO.LeftMPD);
        Assert.NotNull(cfg.Displays.WSO.RightMPD);
        Assert.NotNull(cfg.Displays.WSO.RightMPCD);
    }

    [Fact]
    public void F15ELoadNumbersWaypointsInEachRoute()
    {
        var cfg = (F15EConfiguration)Fixtures.LoadPreset("F15E");

        var ids = cfg.RouteA!.Waypoints.Select(w => w.Identifier.WaypointId);

        Assert.Equal(new[] { "1.A", "1.01A", "1.02A", "2A" }, ids);
        Assert.Equal("1B", cfg.RouteB!.Waypoints[0].Identifier.WaypointId);
        Assert.Equal("1.1B", cfg.RouteB.Waypoints[1].Identifier.WaypointId);
    }

    [Fact]
    public void Radio6PresetReadsTheLegacyFrequencyProperty()
    {
        var json = """
            { "Version": 2, "Aircraft": "OH58D",
              "Radios": { "Radio": { "Presets": [ { "Number": 1, "Frequency": "251.000" }, { "Number": 2, "Frequency": "" } ] } } }
            """;

        var cfg = Fixtures.FromJson<OH58DConfiguration>(json);

        Assert.Equal(new[] { "251.000" }, cfg.Radios!.Radio.Presets![0].Frequencies);
        Assert.Empty(cfg.Radios.Radio.Presets[1].Frequencies);
    }

    [Fact]
    public void Radio6SelectedModesOmitsEmptyModes()
    {
        var radio = new Radio6();
        radio.SetSelectedMode(1, RadioMode.Frequency);
        radio.SetSelectedFrequency(2, "251.000");
        radio.SetSelectedMode(3, RadioMode.Preset);

        Assert.Equal(new[] { 2, 3 }, radio.SelectedModes!.Select(m => m.Number));
        Assert.Equal(RadioMode.Frequency, radio.GetSelectedMode(9)!.SelectedMode);
        Assert.Equal("", radio.GetSelectedMode(9)!.SelectedFrequency);
    }

    [Fact]
    public void PresetCloneAppendsCopyToTheName()
    {
        var preset = new Preset("Strike", new A10Configuration());

        var clone = (Preset)preset.Clone();

        Assert.Equal("Strike Copy", clone.Name);
        Assert.NotSame(preset.Configuration, clone.Configuration);
    }

    [Fact]
    public void AircraftRepositoryReturnsEachAircraftByModelName()
    {
        var repository = new AircraftRepository(TestEnvironment.Storage);
        foreach (var code in Fixtures.AircraftCodes)
        {
            var aircraft = repository.GetAircraft(code);

            Assert.Equal(code, aircraft.GetAircraftModelName());
            Assert.Equal(code, aircraft.NewConfiguration().GetAircraftName());
            Assert.IsType(aircraft.GetAircraftConfigurationType(), aircraft.NewConfiguration());
        }
        Assert.Throws<KeyNotFoundException>(() => repository.GetAircraft("F4E"));
    }

    [Fact]
    public void AircraftRegistryListsEachAircraftOnceWithItsConfigurationType()
    {
        var modelNames = AircraftRegistry
            .All.Select(e => e.ModelName)
            .Order(StringComparer.Ordinal);
        Assert.Equal(Fixtures.AircraftCodes, modelNames);

        foreach (var entry in AircraftRegistry.All)
        {
            var aircraft = entry.Create(TestEnvironment.Storage);

            Assert.Equal(entry.ModelName, aircraft.GetAircraftModelName());
            Assert.Equal(entry.ConfigurationType, aircraft.GetAircraftConfigurationType());
        }
    }

    [Fact]
    public void PresetWithAnUnsupportedAircraftDoesNotLoad()
    {
        var json = """{ "Version": 2, "Aircraft": "F4E" }""";

        Assert.Null(Configuration.FromJson(json, typeof(Configuration)));
    }

    [Fact]
    public void AircraftWaypointLimitsMatchSnapshot()
    {
        var lines = Fixtures.AircraftCodes.Select(code =>
        {
            var ac = Fixtures.NewAircraft(code);
            return $"{code}: {ac.Name}, elevation {ac.GetMinWaypointElevation()} to {ac.GetMaxWaypointElevation()}, {ac.GetWaypointCoordinateFormat()}";
        });

        Snapshot.MatchText(string.Join("\n", lines), "aircraft.txt");
    }

    [Fact]
    public void RadioPresetIsUHFFrom225MHz()
    {
        Assert.True(new RadioPreset(1) { Frequency = "225.000" }.IsUHF());
        Assert.False(new RadioPreset(1) { Frequency = "224.975" }.IsUHF());
        Assert.False(new RadioPreset(1) { Frequency = "" }.IsUHF());
    }

    [Fact]
    public void CurrentCultureIsInvariant()
    {
        // xunit.runner.json sets the culture. If it is lost, snapshots depend on the machine's locale.
        Assert.Equal("", System.Globalization.CultureInfo.CurrentCulture.Name);
    }

    [Fact]
    public void ConfigurationVersionIsTwo()
    {
        IConfiguration cfg = new A10Configuration();
        Assert.Equal(2, cfg.Version);
    }
}
