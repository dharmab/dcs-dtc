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
        LuaValue.Table data = new([
            ("delay", BaseDelay * LMFD.OSB20.DelayFactor),
            ("activation", LMFD.OSB20.Activation),
            ("class1", hts.EnabledClasses[0]),
            ("class2", hts.EnabledClasses[1]),
            ("class3", hts.EnabledClasses[2]),
            ("class4", hts.EnabledClasses[3]),
            ("class5", hts.EnabledClasses[4]),
            ("class6", hts.EnabledClasses[5]),
            ("class7", hts.EnabledClasses[6]),
            ("class8", hts.EnabledClasses[7]),
            ("class9", hts.EnabledClasses[8]),
            ("class10", hts.EnabledClasses[9]),
            ("class11", hts.EnabledClasses[10]),
            ("manualTableEnabled", hts.ManualTableEnabled),
        ]);
        Cmd(Call("BuildHTSMFD", data));
    }

    private void BuildHTSManualTable(HTSSystem hts)
    {
        var cmds = new List<Statement>();
        cmds.Add(UFC.ENTR);

        for (var i = 0; i < 8; i++)
        {
            if (hts.ManualEmitters.Length > i)
            {
                cmds.AddRange(Digits(UFC.D, IntegerString(hts.ManualEmitters[i])));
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
        var cmds = new List<Statement>();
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
                    cmds.AddRange(Digits(UFC.D, IntegerString(table.Emitters[i])));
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
        If(!HARMEnabled(), SelectHARM());
        Cmd(Wait());
        If(HARMEnabled(), cmds.ToArray());
        Cmd(UFC.RTN);
    }

    private Condition HARMEnabled()
    {
        return new Condition("HARMEnabled");
    }

    private Condition HTSEnabled()
    {
        return new Condition("HTSEnabled");
    }

    private Statement SelectHARM()
    {
        LuaValue.Table data = new([
            ("delay", BaseDelay * LMFD.OSB06.DelayFactor),
            ("activation", LMFD.OSB06.Activation),
        ]);
        return Call("SelectHARM", data);
    }
}
