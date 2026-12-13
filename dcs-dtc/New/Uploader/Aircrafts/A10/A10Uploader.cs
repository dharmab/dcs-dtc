using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.A10;

public partial class A10Uploader : Base.Uploader
{
    private A10Configuration config;
    private readonly Presets.V2.Aircrafts.A10.Systems.UploadSystem upload;

    public A10Uploader(A10Aircraft ac, A10Configuration cfg)
        : base(ac, Settings.Default.A10CommandDelayMs)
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
