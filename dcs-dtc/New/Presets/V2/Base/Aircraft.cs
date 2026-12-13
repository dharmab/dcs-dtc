using DTC.Utilities;

namespace DTC.New.Presets.V2.Base;

public abstract class Aircraft : IAircraft
{
    public abstract string Name { get; }

    public abstract Type GetAircraftConfigurationType();

    public abstract Configuration NewConfiguration();

    public abstract string GetAircraftModelName();

    public abstract int GetMaxWaypointElevation();

    public virtual int GetMinWaypointElevation()
    {
        return 0;
    }

    public virtual CoordinateFormat GetWaypointCoordinateFormat()
    {
        return CoordinateFormat.DegreesMinutesThousandths;
    }

    public List<IPreset> Presets { get; } = new List<IPreset>();

    private readonly FileStorage storage;

    /// <summary>
    /// Creates the aircraft and loads its presets from <paramref name="storage"/>, which the
    /// aircraft also saves them to.
    /// </summary>
    protected Aircraft(FileStorage storage)
    {
        this.storage = storage;
        RefreshPresetList();
    }

    public void RefreshPresetList()
    {
        Presets.Clear();
        var presets = ConfigLoader.LoadPresets(storage, this);
        foreach (var name in presets.Keys)
        {
            CreatePreset(name, (Configuration)presets[name]);
        }
    }

    public Preset CreatePreset(string name, Configuration? cfg = null)
    {
        if (cfg == null)
        {
            cfg = NewConfiguration();
        }
        var p = new Preset(name, cfg);
        Presets.Add(p);
        return p;
    }

    internal IPreset ClonePreset(IPreset preset)
    {
        var p = preset.Clone();
        Presets.Add(p);
        storage.PersistPreset(this, p);
        return p;
    }

    public void PersistPreset(IPreset preset)
    {
        storage.PersistPreset(this, preset);
    }

    internal void DeletePreset(IPreset preset)
    {
        Presets.Remove(preset);
        storage.DeletePreset(this, preset);
    }

    public bool PresetExists(string name)
    {
        return storage.PresetExists(this, name);
    }

    public void RenamePresetFile(IPreset preset, string oldName)
    {
        storage.RenamePresetFile(this, preset, oldName);
    }
}
