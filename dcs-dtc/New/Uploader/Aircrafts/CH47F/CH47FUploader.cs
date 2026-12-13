using DTC.New.Presets.V2.Aircrafts.CH47F;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.CH47F;

public partial class CH47FUploader : Base.Uploader
{
    private CH47FConfiguration config;
    private readonly Presets.V2.Aircrafts.CH47F.Systems.UploadSystem upload;

    public CH47FUploader(CH47FAircraft ac, CH47FConfiguration cfg)
        : base(ac, Settings.Default.C130CommandDelayMs)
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
        BuildRadios();
        Send();
    }
}
