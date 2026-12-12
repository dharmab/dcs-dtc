using System.Collections.Concurrent;
using System.Reflection;
using DTC.Utilities;

namespace DTC.Tests.Utilities;

/// <summary>
/// Runs tests that reset the app's global settings. xUnit runs this collection after the
/// parallel tests, so that no other test reads the settings while they are reset.
/// https://xunit.net/docs/running-tests-in-parallel
/// </summary>
[CollectionDefinition(DisableParallelization = true)]
public class GlobalSettingsCollection { }

[Collection(typeof(GlobalSettingsCollection))]
public class SettingsTests
{
    [Fact]
    public void LoadingSettingsOnManyThreadsAtOnceDoesNotThrow()
    {
        var field = typeof(Settings).GetField(
            "currentSettings",
            BindingFlags.NonPublic | BindingFlags.Static
        )!;
        var settingsFile = Path.Combine(TestEnvironment.StorageFolder, "dtc-settings.json");
        const int threadCount = 16;
        var errors = new ConcurrentQueue<Exception>();

        // The race doesn't occur on every run, so the test repeats it.
        for (var attempt = 0; attempt < 20; attempt++)
        {
            field.SetValue(null, null);
            File.Delete(settingsFile);
            using var start = new Barrier(threadCount);

            var threads = Enumerable
                .Range(0, threadCount)
                .Select(_ => new Thread(() =>
                {
                    start.SignalAndWait();
                    try
                    {
                        _ = Settings.ViperCommandDelayMs;
                    }
                    catch (Exception e)
                    {
                        errors.Enqueue(e);
                    }
                }))
                .ToList();

            threads.ForEach(t => t.Start());
            threads.ForEach(t => t.Join());
        }

        Assert.Empty(errors);
    }
}
