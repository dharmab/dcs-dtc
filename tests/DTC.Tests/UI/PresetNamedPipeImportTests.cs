using DTC.New.Presets.V2.Base;
using DTC.New.UI.Base;
using DTC.Utilities;

namespace DTC.Tests.UI;

public class PresetNamedPipeImportTests
{
    /// <summary>
    /// Runs callbacks inline and counts them, in place of the UI thread's context.
    /// </summary>
    private class CountingContext : SynchronizationContext
    {
        public int Sends;

        public override void Send(SendOrPostCallback d, object? state)
        {
            Sends++;
            d(state);
        }
    }

    [Fact]
    public void ImportRunsOnTheUIContext()
    {
        var context = new CountingContext();
        var import = new PresetNamedPipeImport(
            new AircraftRepository(TestEnvironment.Storage),
            context
        );
        // Invalid JSON, so the test doesn't write a preset to the shared storage folder.
        var args = new NamedPipeServer.MessageReceivedEventArgs { Message = "not json" };

        import.OnMessageReceived(args);

        Assert.Equal(1, context.Sends);
        Assert.False(args.Success);
    }
}
