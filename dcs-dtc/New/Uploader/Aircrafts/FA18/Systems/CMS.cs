using DTC.New.Presets.V2.Aircrafts.FA18.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.FA18;

public partial class FA18Uploader
{
    private void BuildCMS()
    {
        if (!upload.CMS || config.CMS == null)
        {
            return;
        }

        SetLeftMFDTac();
        Cmd(LMFD.OSB17); // EW

        if (config.CMS.EnableHUD)
        {
            If(EWHudNotBoxed(), LMFD.OSB14);
        }
        else
        {
            If(!EWHudNotBoxed(), LMFD.OSB14);
        }

        If(DispenserOn(), () =>
        {
            Cmd(WaitUntilDispenserOn());
            If(DispenserNotSelected(), LMFD.OSB08, Wait(1000));

            if (config.CMS.Mode != null && config.CMS.Mode != CMSMode.Unchanged)
            {
                var mode = "STBY";
                if (config.CMS.Mode == CMSMode.Manual)
                {
                    mode = "MAN ";
                }
                else if (config.CMS.Mode == CMSMode.SemiAuto)
                {
                    mode = "S/A ";
                }
                else if (config.CMS.Mode == CMSMode.Auto)
                {
                    mode = "AUTO";
                }
                Loop(InDispenserMode(mode), LMFD.OSB19, Wait());
            }

            if (AnyProgramToBeUpdated(config.CMS))
            {
                If(InDispenserMode("MAN "), () =>
                {
                    Cmd(LMFD.OSB09); // ARM

                    for (var i = 0; i < config.CMS.Programs.Length; i++)
                    {
                        var program = config.CMS.Programs[i];
                        if (!program.ToBeUpdated)
                            continue;

                        Cmd(SelectDispenserProgram(program.Number));
                        Cmd(SetDispenser("chaff", LMFD.OSB05, program.ChaffQty));
                        Cmd(SetDispenser("flare", LMFD.OSB04, program.FlareQty));
                        Cmd(SetDispenser("repeat", LMFD.OSB14, program.Repeat));
                        Cmd(SetDispenser("interval", LMFD.OSB15, program.Interval));
                        Cmd(LMFD.OSB19); //Save
                    }

                    Cmd(SelectDispenserProgram(config.CMS.SelectedProgram));
                    Cmd(Wait());

                    Cmd(LMFD.OSB09); //Return
                });
            }
        });
    }

    private static bool AnyProgramToBeUpdated(CMSystem cms)
    {
        foreach (var program in cms.Programs)
        {
            if (program.ToBeUpdated)
            {
                return true;
            }
        }
        return false;
    }

    private Condition DispenserOn()
    {
        return new Condition("DispenserOn");
    }

    private Statement WaitUntilDispenserOn()
    {
        return Call("WaitUntilDispenserOn");
    }

    private Condition DispenserNotSelected()
    {
        return new Condition("DispenserNotSelected");
    }

    private Condition InDispenserMode(string mode)
    {
        return new Condition("InDispenserMode", mode);
    }

    private Condition EWHudNotBoxed()
    {
        return new Condition("EWHudNotBoxed");
    }

    private Statement SelectDispenserProgram(int program)
    {
        var btn = LMFD.OSB20;
        return Call(
            "SelectDispenserProgram",
            program,
            LMFD.Id,
            btn.Id,
            BaseDelay * btn.DelayFactor,
            btn.Activation,
            BaseDelay * btn.PostDelayFactor
        );
    }

    private Statement SetDispenser(string type, Command selectBtn, decimal qty)
    {
        var inc = LMFD.OSB12;
        var dec = LMFD.OSB13;
        return Call(
            "SetDispenser",
            type,
            qty,
            LMFD.Id,
            selectBtn.Id,
            inc.Id,
            dec.Id,
            BaseDelay * inc.DelayFactor,
            inc.Activation,
            BaseDelay * inc.PostDelayFactor
        );
    }
}
