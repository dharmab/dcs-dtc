using System.Reflection;
using DTC.New.Presets.V2.Base;
using DTC.New.UI.Base.Pages;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.Tests.UI;

/// <summary>
/// Sends captured waypoints to each aircraft page whose capture dialog has the Jet buttons.
/// </summary>
[Trait("Requires", "WindowsForms")]
public class JetOnlyCaptureTests
{
    [Theory]
    [InlineData("A10")]
    [InlineData("AV8B")]
    [InlineData("F14BU")]
    [InlineData("F15E")]
    [InlineData("F16C")]
    [InlineData("FA18C")]
    [InlineData("KA50")]
    [InlineData("OH58D")]
    public void UploadsTheSameScriptWithoutChangingThePreset(string code)
    {
        var (jetOnlyBefore, jetOnlyAfter, jetOnlyScript) = Capture(code, jetOnly: true);
        var (bothBefore, bothAfter, bothScript) = Capture(code, jetOnly: false);

        Assert.Equal(jetOnlyBefore, jetOnlyAfter);
        Assert.NotEqual(bothBefore, bothAfter);
        Assert.NotNull(jetOnlyScript);
        Assert.Equal(bothScript, jetOnlyScript);
    }

    private static (string Before, string After, string? Script) Capture(string code, bool jetOnly)
    {
        var storage = TestEnvironment.NewStorage();
        var sender = new CapturingSender();
        var services = new AppServices(storage, TestEnvironment.Settings, sender);
        // The page starts the receiver, which listens on a fixed port. Mark it as running, so that
        // the test does not use the port and can run while DTC is open.
        typeof(WaypointCaptureReceiver)
            .GetField("running", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(services.WaypointCapture, true);
        var aircraft = AircraftRegistry.Get(code).Create(storage);
        var cfg = (Configuration)Activator.CreateInstance(aircraft.GetAircraftConfigurationType())!;
        var preset = new Preset("preset", cfg);
        var data = new WaypointCaptureData
        {
            upload = true,
            jetOnly = jetOnly,
            data =
            [
                new()
                {
                    latitude = "41.602",
                    longitude = "41.602",
                    elevation = "100",
                    route = "A",
                },
            ],
        };

        using var page = AircraftPageFactory.Make(aircraft, preset, services);
        var before = Json.Serialize(cfg);
        typeof(AircraftPage)
            .GetMethod("WaypointCaptureReceived", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(page, [data]);

        return (before, Json.Serialize(cfg), sender.Script);
    }

    private sealed class CapturingSender : IScriptSender
    {
        public string? Script { get; private set; }

        public void Send(string script)
        {
            Script = script;
        }

        public void ShowMessage(string message) { }
    }
}
