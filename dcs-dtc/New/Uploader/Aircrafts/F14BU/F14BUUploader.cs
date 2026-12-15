using DTC.New.Presets.V2.Aircrafts.F14BU;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Aircrafts.F14BU;

public partial class F14BUUploader : Base.Uploader
{
    private F14BUConfiguration config;
    private readonly Presets.V2.Aircrafts.F14BU.Systems.UploadSystem upload;

    public F14BUUploader(
        F14BUAircraft ac,
        F14BUConfiguration cfg,
        Settings settings,
        IScriptSender sender
    )
        : base(ac, settings.TomcatCommandDelayMs, sender)
    {
        this.config = cfg;
        // Only a partial configuration lacks upload settings, and the app never uploads one.
        this.upload = cfg.Upload
            ?? throw new ArgumentException(
                "The configuration has no upload settings.",
                nameof(cfg)
            );
    }

    public void Execute(bool pilot)
    {
        BuildWaypoints(pilot);
        Send();
    }
}
