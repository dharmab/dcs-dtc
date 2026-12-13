using System.Runtime.CompilerServices;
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
    /// Creates storage in a new subfolder of StorageFolder, for a test that needs its own
    /// settings or custom emitters.
    /// </summary>
    public static FileStorage NewStorage()
    {
        return new FileStorage(Path.Combine(StorageFolder, Guid.NewGuid().ToString("N")));
    }

    // FileStorage.Default reads and writes Documents\DCS-DTC by default. Without this, the tests
    // would overwrite the settings and presets of whoever runs them.
    // The module initializer runs before any test touches FileStorage.
    // https://learn.microsoft.com/dotnet/csharp/language-reference/attributes/general#moduleinitializer-attribute
#pragma warning disable CA2255 // The initializer is in a test assembly, not a library.
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void Initialize()
    {
        FileStorage.Default = new FileStorage(StorageFolder);
    }
}
