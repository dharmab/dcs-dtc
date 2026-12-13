using DTC.New.Presets.V2.Aircrafts.AH64D;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Aircrafts.AH64D;

public partial class AH64DUploader : Base.Uploader
{
    private AH64DConfiguration config;
    private readonly Presets.V2.Aircrafts.AH64D.Systems.UploadSystem upload;

    public AH64DUploader(
        AH64DAircraft ac,
        AH64DConfiguration cfg,
        Settings settings,
        IScriptSender sender
    )
        : base(ac, settings.ApacheCommandDelayMs, sender)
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
        BuildRoutes(pilot);
        BuildTSD(pilot);
        BuildLaserCodes(pilot);
        BuildRadios(pilot);

        Send();
    }
}
