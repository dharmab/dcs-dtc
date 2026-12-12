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
        var script = new ScriptBox();
        switch (cfg)
        {
            case A10Configuration c:
                new CapturingA10Uploader(script, c).Execute(pilot);
                break;
            case AH64DConfiguration c:
                new CapturingAH64DUploader(script, c).Execute(pilot);
                break;
            case AV8BConfiguration c:
                new CapturingAV8BUploader(script, c).Execute(pilot);
                break;
            case C130Configuration c:
                new CapturingC130Uploader(script, c).Execute(pilot);
                break;
            case CH47FConfiguration c:
                new CapturingCH47FUploader(script, c).Execute(pilot);
                break;
            case F14BUConfiguration c:
                new CapturingF14BUUploader(script, c).Execute(pilot);
                break;
            case F15EConfiguration c:
                new CapturingF15EUploader(script, c).Execute();
                break;
            case F16Configuration c:
                new CapturingF16Uploader(script, c).Execute();
                break;
            case FA18Configuration c:
                new CapturingFA18Uploader(script, c).Execute();
                break;
            case KA50Configuration c:
                new CapturingKA50Uploader(script, c).Execute(pilot);
                break;
            case OH58DConfiguration c:
                new CapturingOH58DUploader(script, c).Execute(pilot);
                break;
            default:
                throw new ArgumentException($"No uploader for {cfg.GetType().Name}");
        }
        return script.Value;
    }

    private sealed class ScriptBox
    {
        public string? Value { get; set; }
    }

    // Each subclass overrides SendScript to keep the script instead of opening a TCP
    // connection to DCS.

    private sealed class CapturingA10Uploader(ScriptBox box, A10Configuration cfg)
        : A10Uploader(new A10Aircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingAH64DUploader(ScriptBox box, AH64DConfiguration cfg)
        : AH64DUploader(new AH64DAircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingAV8BUploader(ScriptBox box, AV8BConfiguration cfg)
        : AV8BUploader(new AV8BAircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingC130Uploader(ScriptBox box, C130Configuration cfg)
        : C130Uploader(new C130Aircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingCH47FUploader(ScriptBox box, CH47FConfiguration cfg)
        : CH47FUploader(new CH47FAircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingF14BUUploader(ScriptBox box, F14BUConfiguration cfg)
        : F14BUUploader(new F14BUAircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingF15EUploader(ScriptBox box, F15EConfiguration cfg)
        : F15EUploader(new F15EAircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingF16Uploader(ScriptBox box, F16Configuration cfg)
        : F16Uploader(new F16Aircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingFA18Uploader(ScriptBox box, FA18Configuration cfg)
        : FA18Uploader(new FA18Aircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingKA50Uploader(ScriptBox box, KA50Configuration cfg)
        : KA50Uploader(new KA50Aircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }

    private sealed class CapturingOH58DUploader(ScriptBox box, OH58DConfiguration cfg)
        : OH58DUploader(new OH58DAircraft(), cfg)
    {
        protected override void SendScript(string script)
        {
            box.Value = script;
        }
    }
}
