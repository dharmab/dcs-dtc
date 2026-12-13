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
                type = GetTypeFromAircraft(aircraft);
            }
            cfg = (Configuration)Json.Deserialize(s, type)!;
        }
        cfg.AfterLoadFromJson();
        return cfg;
    }

    private static Type GetTypeFromAircraft(string aircraft)
    {
        if (aircraft == "F16C")
        {
            return typeof(Aircrafts.F16.F16Configuration);
        }
        if (aircraft == "F15E")
        {
            return typeof(Aircrafts.F15E.F15EConfiguration);
        }
        if (aircraft == "FA18C")
        {
            return typeof(Aircrafts.FA18.FA18Configuration);
        }
        if (aircraft == "AH64D")
        {
            return typeof(Aircrafts.AH64D.AH64DConfiguration);
        }
        if (aircraft == "C130")
        {
            return typeof(Aircrafts.C130.C130Configuration);
        }
        if (aircraft == "A10")
        {
            return typeof(Aircrafts.A10.A10Configuration);
        }
        if (aircraft == "CH47F")
        {
            return typeof(Aircrafts.CH47F.CH47FConfiguration);
        }
        if (aircraft == "AV8B")
        {
            return typeof(Aircrafts.AV8B.AV8BConfiguration);
        }
        if (aircraft == "F14BU")
        {
            return typeof(Aircrafts.F14BU.F14BUConfiguration);
        }
        if (aircraft == "OH58D")
        {
            return typeof(Aircrafts.OH58D.OH58DConfiguration);
        }
        if (aircraft == "KA50")
        {
            return typeof(Aircrafts.KA50.KA50Configuration);
        }
        throw new NotImplementedException();
    }
}
