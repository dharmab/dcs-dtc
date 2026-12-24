using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Aircrafts.A10;

public partial class A10Uploader : Base.Uploader
{
    private A10Configuration config;
    private readonly Presets.V2.Aircrafts.A10.Systems.UploadSystem upload;

    public A10Uploader(
        A10Aircraft ac,
        A10Configuration cfg,
        Settings settings,
        IScriptSender sender
    )
        : base(ac, settings.A10CommandDelayMs, sender)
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
        BuildWind();
        // After the waypoints and wind, because their CDU keys don't work on the POSINFO page.
        BuildCDU();
        BuildRadios();
        // Last, because the radio upload shows the COMM page on the left MFCD.
        BuildMFDs();
        Send();
    }
}
