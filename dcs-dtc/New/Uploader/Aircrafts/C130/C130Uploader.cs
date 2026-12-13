using DTC.New.Presets.V2.Aircrafts.C130;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.C130;

public partial class C130Uploader : Base.Uploader
{
    private C130Configuration config;
    private readonly Presets.V2.Aircrafts.C130.Systems.UploadSystem upload;

    public C130Uploader(C130Aircraft ac, C130Configuration cfg)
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
