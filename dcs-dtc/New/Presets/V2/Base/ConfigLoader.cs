using DTC.New.Presets.V2.Base.V1V2;
using DTC.Utilities;

namespace DTC.New.Presets.V2.Base;

internal class ConfigLoader
{
    public static Dictionary<string, IConfiguration> LoadPresets(FileStorage storage, IAircraft ac)
    {
        var path = storage.GetAircraftPresetsPath(ac);
        var dic = new Dictionary<string, IConfiguration>();
        if (Directory.Exists(path))
        {
            var files = Directory.EnumerateFiles(path, "*.json");
            foreach (var file in files)
            {
                var json = File.ReadAllText(file);
                var type = ac.GetAircraftConfigurationType();
                // Skips a file that fails to load, so that the aircraft's other presets load.
                var cfg = FromJson(json, type);
                if (cfg == null)
                {
                    continue;
                }
                dic.Add(Path.GetFileNameWithoutExtension(file), cfg);
            }
        }
        return dic;
    }

    public static Configuration? FromJson(string s, Type type)
    {
        try
        {
            return GetConfiguration(s, type);
        }
        catch
        {
            return null;
        }
    }

    private static Configuration GetConfiguration(string s, Type type)
    {
        var root = Json.ParseObject(s);
        var version = root["Version"]?.GetValue<int>();
        var versionIsV1 = version is null or 1;
        var hasUpload = root["Upload"] is not null;
        var isV1 = versionIsV1 && !hasUpload;

        Configuration cfg;
        if (isV1)
        {
            cfg = ConfigV1V2.Convert(s, type);
        }
        else
        {
            var aircraft = root["Aircraft"]?.GetValue<string>();
            if (aircraft != null)
            {
                type = AircraftRegistry.Get(aircraft).ConfigurationType;
            }
            cfg = (Configuration)Json.Deserialize(s, type)!;
        }
        cfg.AfterLoadFromJson();
        return cfg;
    }
}
