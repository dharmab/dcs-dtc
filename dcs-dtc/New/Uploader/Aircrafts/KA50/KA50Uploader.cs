using DTC.New.Presets.V2.Aircrafts.KA50;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.KA50;

public partial class KA50Uploader : Base.Uploader
{
    private KA50Configuration config;
    private readonly Presets.V2.Aircrafts.KA50.Systems.UploadSystem upload;

    public KA50Uploader(KA50Aircraft ac, KA50Configuration cfg)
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
        Send();
    }
}
