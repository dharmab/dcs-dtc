using DTC.New.Presets.V2.Aircrafts.F16.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.F16;

public partial class F16Uploader
{
    public void BuildMisc()
    {
        var misc = config.Misc;
        if (!upload.Misc || misc == null)
            return;

        Cmd(UFC.RTN);
        Cmd(UFC.RTN);

        if (misc.BingoToBeUpdated)
            BuildBingo(misc);
        if (misc.CARAALOWToBeUpdated)
            BuildCARA(misc);
        if (misc.MSLFloorToBeUpdated)
            BuildMSLFloor(misc);
        if (misc.LaserSettingsToBeUpdated)
            BuildLaserSettings(misc);
        if (misc.BullseyeToBeUpdated)
            BuildBullseye(misc);
        if (misc.TACANToBeUpdated)
            BuildTACAN(misc);
        if (misc.ILSToBeUpdated)
            BuildILS(misc);
    }

    private void BuildBingo(MiscSystem misc)
    {
        Cmd(UFC.LIST);
        Cmd(UFC.D2);
        Cmd(Digits(UFC.D, IntegerString(misc.Bingo)));
        Cmd(UFC.ENTR);
        Cmd(UFC.RTN);
    }

    private void BuildCARA(MiscSystem misc)
    {
        Cmd(UFC.D2);
        Cmd(Digits(UFC.D, IntegerString(misc.CARAALOW)));
        Cmd(UFC.ENTR);
        Cmd(UFC.RTN);
    }

    private void BuildMSLFloor(MiscSystem misc)
    {
        Cmd(UFC.D2);
        Cmd(UFC.DOWN);
        Cmd(Digits(UFC.D, IntegerString(misc.MSLFloor)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);
        Cmd(UFC.RTN);
    }

    private Condition SniperPodLoaded()
    {
        return new Condition("SniperPodLoaded()");
    }

    private void BuildLaserSettings(MiscSystem misc)
    {
        Cmd(UFC.LIST);
        Cmd(UFC.D0);
        Cmd(UFC.D5);

        Cmd(Digits(UFC.D, IntegerString(misc.TGPCode)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, IntegerString(misc.LSTCode)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        If(SniperPodLoaded(), new[] { UFC.DOWN, UFC.DOWN });

        Cmd(Digits(UFC.D, IntegerString(misc.LaserStartTime)));
        Cmd(UFC.ENTR);
        Cmd(UFC.RTN);
    }

    private void BuildBullseye(MiscSystem misc)
    {
        Cmd(UFC.LIST);
        Cmd(UFC.D0);
        Cmd(UFC.D8);
        Cmd(Wait());

        If(BullseyeNotSelected(), UFC.D0);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, IntegerString(misc.BullseyeWP)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);
        Cmd(UFC.RTN);
    }

    private void BuildTACAN(MiscSystem misc)
    {
        Cmd(UFC.D1);
        Cmd(Digits(UFC.D, IntegerString(misc.TACANChannel)));
        Cmd(UFC.ENTR);

        if (misc.TACANBand == TACANBands.X)
        {
            If(TACANBandY(), UFC.D0, UFC.ENTR);
        }
        else
        {
            If(TACANBandX(), UFC.D0, UFC.ENTR);
        }

        If(TACANNotTR(), UFC.SEQ);
        If(TACANNotTR(), UFC.SEQ);
        Cmd(UFC.RTN);
    }

    private void BuildILS(MiscSystem misc)
    {
        Cmd(UFC.D1);
        Cmd(UFC.DOWN);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, DecimalString(misc.ILSFrequency, 2)));
        Cmd(UFC.ENTR);

        Cmd(Digits(UFC.D, IntegerString(misc.ILSCourse)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);
        Cmd(UFC.RTN);
    }

    private Condition BullseyeNotSelected()
    {
        return new Condition("BullseyeNotSelected()");
    }

    private Condition TACANBandX()
    {
        return new Condition("TACANBandX()");
    }

    private Condition TACANBandY()
    {
        return new Condition("TACANBandY()");
    }

    private Condition TACANNotTR()
    {
        return new Condition("TACANNotTR()");
    }
}
