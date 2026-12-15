using DTC.New.Presets.V2.Aircrafts.OH58D;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Aircrafts.OH58D;

public partial class OH58DUploader : Base.Uploader
{
    private OH58DConfiguration config;
    private readonly Presets.V2.Aircrafts.OH58D.Systems.UploadSystem upload;

    public OH58DUploader(
        OH58DAircraft ac,
        OH58DConfiguration cfg,
        Settings settings,
        IScriptSender sender
    )
        : base(ac, settings.KiowaCommandDelayMs, sender)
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
        BuildRadios(pilot);
        Send();
    }
}
