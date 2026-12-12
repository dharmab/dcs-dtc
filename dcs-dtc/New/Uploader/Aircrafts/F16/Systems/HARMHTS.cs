using DTC.New.Presets.V2.Aircrafts.F16.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.F16;

public partial class F16Uploader
{
    public void BuildHARMHTS()
    {
        var harm = config.HARM;
        var hts = config.HTS;
        if (!upload.HARMHTS || harm == null || hts == null)
            return;

        ResetToNavMode();

        Cmd(UFC.RTN);
        Cmd(UFC.RTN);
        Cmd(UFC.AG);

        BuildHARM(harm);
        BuildHTSManualTable(hts);
        BuildHTSMFD(hts);

        ResetToNavMode();
    }

    private void BuildHTSMFD(HTSSystem hts)
    {
        var s =
            "{"
            + $"firstPageId = {LMFD.OSB14.Id}, "
            + $"secondPageId = {LMFD.OSB13.Id}, "
            + $"thirdPageId = {LMFD.OSB12.Id}, "
            + $"leftMFDDeviceID = {LMFD.Id}, "
            + $"rightMFDDeviceID = {RMFD.Id}, "
            + $"threatButtonId = {LMFD.OSB04.Id}, "
            + $"allButtonId = {LMFD.OSB05.Id}, "
            + $"delay = {Lua.Number(Settings.ViperCommandDelayMs * LMFD.OSB20.DelayFactor)}, "
            + $"activation = {Lua.Number(LMFD.OSB20.Activation)}, "
            + $"class1 = {ButtonIf(hts.EnabledClasses[0], LMFD.OSB20)}, "
            + $"class2 = {ButtonIf(hts.EnabledClasses[1], LMFD.OSB19)}, "
            + $"class3 = {ButtonIf(hts.EnabledClasses[2], LMFD.OSB18)}, "
            + $"class4 = {ButtonIf(hts.EnabledClasses[3], LMFD.OSB17)}, "
            + $"class5 = {ButtonIf(hts.EnabledClasses[4], LMFD.OSB16)}, "
            + $"class6 = {ButtonIf(hts.EnabledClasses[5], LMFD.OSB06)}, "
            + $"class7 = {ButtonIf(hts.EnabledClasses[6], LMFD.OSB07)}, "
            + $"class8 = {ButtonIf(hts.EnabledClasses[7], LMFD.OSB08)}, "
            + $"class9 = {ButtonIf(hts.EnabledClasses[8], LMFD.OSB09)}, "
            + $"class10 = {ButtonIf(hts.EnabledClasses[9], LMFD.OSB10)}, "
            + $"class11 = {ButtonIf(hts.EnabledClasses[10], LMFD.OSB01)}, "
            + $"manual = {ButtonIf(!hts.ManualTableEnabled, LMFD.OSB02)}, "
            + "}";
        Cmd(BuildHTSMFD(s));
    }

    /// <summary>
    /// Returns the button's ID if <paramref name="press"/> is true, or the Lua literal
    /// <c>false</c>.
    /// </summary>
    private static string ButtonIf(bool press, Command button)
    {
        return press ? Lua.Number(button.Id) : Lua.Bool(false);
    }

    private void BuildHTSManualTable(HTSSystem hts)
    {
        var cmds = new List<ICommand>();
        cmds.Add(UFC.ENTR);

        for (var i = 0; i < 8; i++)
        {
            if (hts.ManualEmitters.Length > i)
            {
                cmds.AddRange(Digits(UFC, IntegerString(hts.ManualEmitters[i])));
            }
            else
            {
                cmds.Add(UFC.D0);
            }
            cmds.Add(UFC.ENTR);
        }

        Cmd(UFC.LIST);
        Cmd(UFC.D0);
        Cmd(Wait());
        If(HTSEnabled(), cmds.ToArray());
        Cmd(UFC.RTN);
    }

    private void BuildHARM(HARMSystem harm)
    {
        var cmds = new List<ICommand>();
        cmds.Add(UFC.D0);

        foreach (var table in harm.Tables)
        {
            if (!table.ToBeUpdated)
            {
                cmds.Add(UFC.INC);
                continue;
            }
            for (var i = 0; i < 5; i++)
            {
                if (table.Emitters.Length > i)
                {
                    cmds.AddRange(Digits(UFC, IntegerString(table.Emitters[i])));
                }
                else
                {
                    cmds.Add(UFC.D0);
                }
                cmds.Add(UFC.ENTR);
                cmds.Add(UFC.DOWN);
            }
            cmds.Add(UFC.INC);
        }

        Cmd(UFC.LIST);
        Cmd(UFC.D0);
        Cmd(Wait());
        IfNot(HARMEnabled(), SelectHARM());
        Cmd(Wait());
        If(HARMEnabled(), cmds.ToArray());
        Cmd(UFC.RTN);
    }

    private Condition HARMEnabled()
    {
        return new Condition("HARMEnabled()");
    }

    private Condition HTSEnabled()
    {
        return new Condition("HTSEnabled()");
    }

    private CustomCommand SelectHARM()
    {
        var data =
            "{"
            + $"firstPageId = {LMFD.OSB14.Id}, "
            + $"secondPageId = {LMFD.OSB13.Id}, "
            + $"thirdPageId = {LMFD.OSB12.Id}, "
            + $"leftMFDDeviceID = {LMFD.Id}, "
            + $"rightMFDDeviceID = {RMFD.Id}, "
            + $"weaponStep = {LMFD.OSB06.Id}, "
            + $"delay = {Lua.Number(Settings.ViperCommandDelayMs * LMFD.OSB06.DelayFactor)}, "
            + $"activation = {Lua.Number(LMFD.OSB06.Activation)}"
            + "}";

        return new CustomCommand("SelectHARM(" + data + ")");
    }

    private CustomCommand BuildHTSMFD(string data)
    {
        return new CustomCommand("BuildHTSMFD(" + data + ")");
    }
}
