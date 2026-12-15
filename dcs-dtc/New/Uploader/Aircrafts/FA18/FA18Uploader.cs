using DTC.New.Presets.V2.Aircrafts.FA18;
using DTC.New.Uploader.Base;
using DTC.Utilities;
using DTC.Utilities.Extensions;
using DTC.Utilities.Network;

namespace DTC.New.Uploader.Aircrafts.FA18;

public partial class FA18Uploader : Base.Uploader
{
    private FA18Configuration config;
    private readonly Presets.V2.Aircrafts.FA18.Systems.UploadSystem upload;

    public FA18Uploader(
        FA18Aircraft ac,
        FA18Configuration cfg,
        Settings settings,
        IScriptSender sender
    )
        : base(ac, settings.HornetCommandDelayMs, sender)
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
        this.BuildWaypointsAndSequences();
        this.BuildCMS();
        this.BuildRadios();
        this.BuildFCR();
        this.BuildPrePlanned();
        this.BuildHMD();
        this.BuildMisc();
        this.Send();
    }

    private void Coord(string coord)
    {
        // A coordinate is a direction and numbers separated by a space, e.g. N 41°36.123’.
        var parts = coord.Replace("°", "").Replace("’", "").Replace("”", "").Split(' ');
        var direction = parts[0];
        var numberParts = parts[1].Split('.');
        var coordDegMin = numberParts[0];
        var coordDecimal = numberParts[1];
        if (coordDegMin.StartsWith('0'))
            coordDegMin = coordDegMin.Substring(1);
        if (coordDecimal.Length == 1)
        {
            coordDecimal += '5';
        }

        if (direction == "N")
        {
            Cmd(UFC.D2);
        }
        else if (direction == "S")
        {
            Cmd(UFC.D8);
        }
        else if (direction == "E")
        {
            Cmd(UFC.D6);
        }
        else if (direction == "W")
        {
            Cmd(UFC.D4);
        }

        Cmd(Digits(UFC.D, coordDegMin));
        Cmd(UFC.ENT);
        Cmd(Wait());
        Cmd(Wait());
        Cmd(Wait());
        Cmd(Digits(UFC.D, coordDecimal));
        Cmd(UFC.ENT);
        Cmd(Wait());
        Cmd(Wait());
        Cmd(Wait());
    }

    private void SetLeftMFDTac()
    {
        Loop(LeftMFDTAC(), LMFD.OSB18);
    }

    private Condition RightMFDSUPT()
    {
        return new Condition($"RightMFDSUPT()");
    }

    private Condition LeftMFDTAC()
    {
        return new Condition($"LeftMFDTAC()");
    }
}
