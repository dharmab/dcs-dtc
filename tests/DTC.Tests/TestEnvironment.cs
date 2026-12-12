using System.Reflection;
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

    // FileStorage reads and writes Documents\DCS-DTC by default. Without this, the tests
    // would overwrite the settings and presets of whoever runs them.
    // The module initializer runs before any test touches FileStorage.
    // https://learn.microsoft.com/dotnet/csharp/language-reference/attributes/general#moduleinitializer-attribute
#pragma warning disable CA2255 // The initializer is in a test assembly, not a library.
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void Initialize()
    {
        Directory.CreateDirectory(StorageFolder);
        var field = typeof(FileStorage).GetField(
            "storageFolder",
            BindingFlags.NonPublic | BindingFlags.Static
        );
        if (field == null)
        {
            throw new InvalidOperationException(
                "FileStorage.storageFolder not found. Update TestEnvironment to isolate the tests from the user's storage folder."
            );
        }
        field.SetValue(null, StorageFolder);
    }
}
