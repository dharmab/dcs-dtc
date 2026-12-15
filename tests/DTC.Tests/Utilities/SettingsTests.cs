using System.Collections.Concurrent;
using DTC.Utilities;

namespace DTC.Tests.Utilities;

public class SettingsTests
{
    [Fact]
    public void LoadingSettingsOnManyThreadsAtOnceDoesNotThrow()
    {
        const int threadCount = 16;
        var errors = new ConcurrentQueue<Exception>();

        // The race doesn't occur on every run, so the test repeats it. Each attempt uses new
        // settings in a new folder, so the first read copies the default settings file.
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var settings = new Settings(TestEnvironment.NewStorage());
            using var start = new Barrier(threadCount);

            var threads = Enumerable
                .Range(0, threadCount)
                .Select(_ => new Thread(() =>
                {
                    start.SignalAndWait();
                    try
                    {
                        _ = settings.ViperCommandDelayMs;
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

    [Fact]
    public void SettersSaveTheSettingsFile()
    {
        var storage = TestEnvironment.NewStorage();

        new Settings(storage).ViperCommandDelayMs = 300;

        Assert.Equal(300, new Settings(storage).ViperCommandDelayMs);
    }

    [Fact]
    public void SettingsHaveDefaultsAndMinimumDelays()
    {
        var storage = TestEnvironment.NewStorage();
        var settings = new Settings(storage);

        // The settings file is copied from dtc-settings.json, which sets only the ports.
        Assert.Equal(43001, settings.TCPSendPort);
        Assert.Equal(43000, settings.UDPReceivePort);
        Assert.Equal(70, settings.StrikeEagleCommandDelayMs);
        Assert.Equal(220, settings.ViperCommandDelayMs);
        Assert.Equal(220, settings.HornetCommandDelayMs);
        Assert.Equal(100, settings.ApacheCommandDelayMs);
        Assert.Equal(150, settings.C130CommandDelayMs);
        Assert.Equal(150, settings.A10CommandDelayMs);
        Assert.Equal(150, settings.HarrierCommandDelayMs);
        Assert.Equal(150, settings.ChinookCommandDelayMs);
        Assert.Equal(150, settings.TomcatCommandDelayMs);
        Assert.Equal(150, settings.BlackSharkCommandDelayMs);
        Assert.Equal(150, settings.KiowaCommandDelayMs);
        Assert.Equal("Ctrl+Shift+d", settings.CaptureDialogShortcut);
        Assert.Equal("Ctrl+Shift+k", settings.KneeboardDialogShortcut);
        Assert.True(File.Exists(Path.Combine(storage.StorageFolder, "dtc-settings.json")));
    }
}
