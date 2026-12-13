namespace DTC.Utilities;

/// <summary>
/// Reads and writes settings, presets, and custom emitters in a storage folder, and reads the
/// files that ship with the app from the app folder.
/// </summary>
public class FileStorage
{
    private static FileStorage? defaultStorage;

    /// <summary>
    /// The storage that the app uses, in the folder that dtc.ini sets. Tests replace it with
    /// storage in a temporary folder, so they don't overwrite the user's settings and presets.
    /// Set it before the app reads any settings or presets.
    /// </summary>
    public static FileStorage Default
    {
        // EnsureInitialized can run the factory more than once on concurrent first use. Each run
        // creates the same folder, and only one instance is kept.
        // https://learn.microsoft.com/dotnet/api/system.threading.lazyinitializer.ensureinitialized
        get => LazyInitializer.EnsureInitialized(ref defaultStorage, FromIniFile);
        set => defaultStorage = value;
    }

    public string StorageFolder { get; }

    /// <summary>
    /// Creates storage in the given folder, and creates the folder if it doesn't exist.
    /// </summary>
    public FileStorage(string storageFolder)
    {
        try
        {
            Directory.CreateDirectory(storageFolder);
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Unable to create storage folder: {storageFolder}. Check if the path is correct and that you have appropriate permissions.",
                ex
            );
        }
        StorageFolder = storageFolder;
    }

    public static string GetCurrentFolder()
    {
        return System.AppContext.BaseDirectory;
    }

    /// <summary>
    /// Creates storage in the StorageFolder that dtc.ini in the app folder sets, or in
    /// Documents\DCS-DTC if dtc.ini doesn't set one.
    /// </summary>
    private static FileStorage FromIniFile()
    {
        string? storageFolder = null;
        try
        {
            storageFolder = IniFile.ReadValue(
                Path.Combine(GetCurrentFolder(), "dtc.ini"),
                "DTC",
                "StorageFolder"
            );
        }
        catch { }

        if (string.IsNullOrEmpty(storageFolder))
        {
            storageFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "DCS-DTC"
            );
        }

        return new FileStorage(storageFolder);
    }

    private static void CopyDefaultSettingsFile(string path)
    {
        var defaultSettings = Path.Combine(GetCurrentFolder(), "dtc-settings.json");
        File.Copy(defaultSettings, path);
    }

    private string GetSettingsFilePath()
    {
        return Path.Combine(StorageFolder, "dtc-settings.json");
    }

    private static string GetAirbasesFilePath()
    {
        var path = GetCurrentFolder();
        return Path.Combine(path, "dtc-airbases.json");
    }

    private static string GetEmittersFilePath()
    {
        var path = GetCurrentFolder();
        return Path.Combine(path, "dtc-emitters.json");
    }

    private static void WriteFile(string path, string content)
    {
        var retries = 3;
        var interval = 1000;

        while (retries > 0)
        {
            try
            {
                File.WriteAllText(path, content);
                return;
            }
            catch (IOException)
            {
                retries--;
                if (retries == 0)
                {
                    throw;
                }
                Thread.Sleep(interval);
            }
        }
    }

    public void PersistSettingsFile(string json)
    {
        WriteFile(GetSettingsFilePath(), json);
    }

    public string GetAircraftPresetsPath(IAircraft ac)
    {
        return Path.Combine(StorageFolder, "Presets", ac.GetAircraftModelName());
    }

    public void DeletePreset(IAircraft ac, IPreset preset)
    {
        var path = Path.Combine(GetAircraftPresetsPath(ac), preset.Name + ".json");
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    public void PersistPreset(IAircraft ac, IPreset preset)
    {
        var path = GetAircraftPresetsPath(ac);
        Directory.CreateDirectory(path);
        var json = Json.Serialize(preset.Configuration, Json.PresetFileOptions);
        WriteFile(Path.Combine(path, preset.Name + ".json"), json);
    }

    public bool PresetExists(IAircraft ac, string name)
    {
        var path = GetAircraftPresetsPath(ac);
        return File.Exists(Path.Combine(path, name + ".json"));
    }

    public void RenamePresetFile(IAircraft aircraft, IPreset preset, string oldName)
    {
        var path = GetAircraftPresetsPath(aircraft);
        if (Directory.Exists(path))
        {
            var file = Path.Combine(path, oldName + ".json");
            File.Move(file, Path.Combine(path, preset.Name + ".json"), true);
        }
    }

    public static string? LoadFile(string path)
    {
        if (File.Exists(path))
        {
            return File.ReadAllText(path);
        }
        return null;
    }

    public string LoadSettingsFile()
    {
        var path = GetSettingsFilePath();
        if (!File.Exists(path))
        {
            CopyDefaultSettingsFile(path);
        }
        return File.ReadAllText(path);
    }

    public static Theater[]? LoadAirbases()
    {
        try
        {
            Theater[]? list = null;
            var path = GetAirbasesFilePath();
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                list = Json.Deserialize<Theater[]>(json);
                if (list != null)
                {
                    list = SortAirbases(list);
                }
            }
            return list;
        }
        catch { }
        return null;
    }

    private static Theater[] SortAirbases(Theater[] list)
    {
        foreach (var theater in list)
        {
            Array.Sort(theater.Airbases, (a, b) => a.Name.CompareTo(b.Name));
        }
        Array.Sort(list, (a, b) => a.Name.CompareTo(b.Name));
        return list;
    }

    public Emitter[] LoadEmitters()
    {
        var path = GetEmittersFilePath();
        var customPath = Path.Combine(StorageFolder, "dtc-emitters.json");
        var json = File.ReadAllText(path);
        string? customJson = null;
        if (File.Exists(customPath))
        {
            customJson = File.ReadAllText(customPath);
        }
        // Deserialize returns null when the file contains the JSON literal null.
        var arr = Json.Deserialize<Emitter[]>(json) ?? [];
        if (customJson != null)
        {
            var customArr = Json.Deserialize<Emitter[]>(customJson);
            if (customArr != null)
            {
                var list = arr.ToList();
                list.AddRange(customArr);
                arr = list.ToArray();
            }
        }
        return arr;
    }

    public static void Save(IConfiguration cfg, string path)
    {
        var json = cfg.ToJson();
        WriteFile(path, json);
    }
}
