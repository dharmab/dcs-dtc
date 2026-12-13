using DTC.Utilities;

namespace DTC.Tests;

internal static class TestEnvironment
{
    /// <summary>
    /// The folder that the app reads and writes settings and presets in during tests.
    /// </summary>
    public static string StorageFolder { get; } =
        Path.Combine(Path.GetTempPath(), "DTC.Tests", Guid.NewGuid().ToString("N"));

    /// <summary>
    /// Storage in StorageFolder, shared by tests that don't need their own.
    /// </summary>
    public static FileStorage Storage { get; } = new(StorageFolder);

    /// <summary>
    /// Settings in Storage, with the defaults from dtc-settings.json.
    /// </summary>
    public static Settings Settings { get; } = new(Storage);

    /// <summary>
    /// Creates storage in a new subfolder of StorageFolder, for a test that needs its own
    /// settings or custom emitters.
    /// </summary>
    public static FileStorage NewStorage()
    {
        return new FileStorage(Path.Combine(StorageFolder, Guid.NewGuid().ToString("N")));
    }
}
