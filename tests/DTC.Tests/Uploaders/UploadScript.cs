using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.New.Presets.V2.Aircrafts.AH64D;
using DTC.New.Presets.V2.Aircrafts.AV8B;
using DTC.New.Presets.V2.Aircrafts.C130;
using DTC.New.Presets.V2.Aircrafts.CH47F;
using DTC.New.Presets.V2.Aircrafts.F14BU;
using DTC.New.Presets.V2.Aircrafts.F15E;
using DTC.New.Presets.V2.Aircrafts.F16;
using DTC.New.Presets.V2.Aircrafts.FA18;
using DTC.New.Presets.V2.Aircrafts.KA50;
using DTC.New.Presets.V2.Aircrafts.OH58D;
using DTC.New.Presets.V2.Base;
using DTC.New.Uploader.Aircrafts.A10;
using DTC.New.Uploader.Aircrafts.AH64D;
using DTC.New.Uploader.Aircrafts.AV8B;
using DTC.New.Uploader.Aircrafts.C130;
using DTC.New.Uploader.Aircrafts.CH47F;
using DTC.New.Uploader.Aircrafts.F14BU;
using DTC.New.Uploader.Aircrafts.F15E;
using DTC.New.Uploader.Aircrafts.F16;
using DTC.New.Uploader.Aircrafts.FA18;
using DTC.New.Uploader.Aircrafts.KA50;
using DTC.New.Uploader.Aircrafts.OH58D;
using DTC.Utilities.Network;

namespace DTC.Tests.Uploaders;

/// <summary>
/// Runs an aircraft's uploader and returns the Lua script that it would send to DCS.
/// </summary>
internal static class UploadScript
{
    /// <summary>
    /// Returns the script, or null if the uploader has nothing to send.
    /// </summary>
    /// <param name="pilot">
    /// For two-seat aircraft whose uploader takes a seat, true uploads from the front seat.
    /// </param>
    public static string? Generate(Configuration cfg, bool pilot = true)
    {
        return Run(cfg, pilot).Script;
    }

    /// <summary>
    /// Returns the message that the uploader shows in the cockpit, or null if it shows none.
    /// </summary>
    public static string? GenerateMessage(Configuration cfg)
    {
        return Run(cfg, pilot: true).Message;
    }

    private static CapturingSender Run(Configuration cfg, bool pilot)
    {
        var storage = TestEnvironment.Storage;
        var settings = TestEnvironment.Settings;
        var sender = new CapturingSender();
        switch (cfg)
        {
            case A10Configuration c:
                new A10Uploader(new A10Aircraft(storage), c, settings, sender).Execute(pilot);
                break;
            case AH64DConfiguration c:
                new AH64DUploader(new AH64DAircraft(storage), c, settings, sender).Execute(pilot);
                break;
            case AV8BConfiguration c:
                new AV8BUploader(new AV8BAircraft(storage), c, settings, sender).Execute(pilot);
                break;
            case C130Configuration c:
                new C130Uploader(new C130Aircraft(storage), c, settings, sender).Execute(pilot);
                break;
            case CH47FConfiguration c:
                new CH47FUploader(new CH47FAircraft(storage), c, settings, sender).Execute(pilot);
                break;
            case F14BUConfiguration c:
                new F14BUUploader(new F14BUAircraft(storage), c, settings, sender).Execute(pilot);
                break;
            case F15EConfiguration c:
                new F15EUploader(new F15EAircraft(storage), c, settings, sender).Execute();
                break;
            case F16Configuration c:
                new F16Uploader(new F16Aircraft(storage), c, settings, sender).Execute();
                break;
            case FA18Configuration c:
                new FA18Uploader(new FA18Aircraft(storage), c, settings, sender).Execute();
                break;
            case KA50Configuration c:
                new KA50Uploader(new KA50Aircraft(storage), c, settings, sender).Execute(pilot);
                break;
            case OH58DConfiguration c:
                new OH58DUploader(new OH58DAircraft(storage), c, settings, sender).Execute(pilot);
                break;
            default:
                throw new ArgumentException($"No uploader for {cfg.GetType().Name}");
        }
        return sender;
    }

    /// <summary>
    /// Keeps the script instead of sending it to DCS.
    /// </summary>
    private sealed class CapturingSender : IScriptSender
    {
        public string? Script { get; private set; }
        public string? Message { get; private set; }

        public void Send(string script)
        {
            Script = script;
        }

        public void ShowMessage(string message)
        {
            Message = message;
        }
    }
}
