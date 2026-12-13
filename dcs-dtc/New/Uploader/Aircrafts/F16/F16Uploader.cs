using DTC.New.Presets.V2.Aircrafts.F16;
using DTC.New.Uploader.Base;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Aircrafts.F16;

public partial class F16Uploader : Base.Uploader
{
    private F16Configuration config;
    private readonly Presets.V2.Aircrafts.F16.Systems.UploadSystem upload;

    public F16Uploader(
        F16Aircraft ac,
        F16Configuration cfg,
        Settings settings,
        IScriptSender sender
    )
        : base(ac, settings.ViperCommandDelayMs, sender)
    {
        this.config = cfg;
        // Only a partial configuration lacks upload settings, and the app never uploads one.
        this.upload = cfg.Upload
            ?? throw new ArgumentException(
                "The configuration has no upload settings.",
                nameof(cfg)
            );
    }

    public void Execute()
    {
        BuildWaypoints();
        BuildRadios();
        BuildCMS();
        BuildMisc();
        BuildMFDs();
        BuildHARMHTS();
        BuildDatalink();

        Send();
    }

    public void ResetToNavMode()
    {
        IfNot(NAVMode(), HOTAS.CENTER);
        IfNot(NAVMode(), UFC.AA);
        IfNot(NAVMode(), UFC.AA);
    }

    private Condition NAVMode()
    {
        return new Condition("NAVMode()");
    }
}
