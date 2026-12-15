using DTC.New.Presets.V2.Aircrafts.AV8B;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Aircrafts.AV8B;

public partial class AV8BUploader : Base.Uploader
{
    private AV8BConfiguration config;
    private readonly Presets.V2.Aircrafts.AV8B.Systems.UploadSystem upload;

    public AV8BUploader(
        AV8BAircraft ac,
        AV8BConfiguration cfg,
        Settings settings,
        IScriptSender sender
    )
        : base(ac, settings.HarrierCommandDelayMs, sender)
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
