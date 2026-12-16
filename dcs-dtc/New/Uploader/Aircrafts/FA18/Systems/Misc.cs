using DTC.New.Presets.V2.Aircrafts.FA18.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.FA18;

public partial class FA18Uploader
{
    private void BuildMisc()
    {
        var misc = config.Misc;
        if (!upload.Misc || misc == null)
        {
            return;
        }

        if (misc.BingoToBeUpdated)
        {
            Cmd(SetBingo(misc.Bingo));
        }

        if (misc.ILSToBeUpdated && misc.ILSChannel != 0)
        {
            Cmd(UFC.ILS);
            Cmd(Digits(UFC.D, misc.ILSChannel));
            Cmd(UFC.ENT);
        }

        if (misc.TACANToBeUpdated)
        {
            Cmd(UFC.TCN);
            Cmd(Digits(UFC.D, misc.TACANChannel));
            Cmd(UFC.ENT);
            if (misc.TACANBand == TACANBands.X)
            {
                Cmd(UFC.OPT4);
            }
            else if (misc.TACANBand == TACANBands.Y)
            {
                Cmd(UFC.OPT5);
            }
        }

        if (misc.RadarToBeUpdated)
        {
            BuildRadarWarn(misc);
        }

        if (misc.LaserSettingsToBeUpdated)
        {
            BuildLaser(misc);
        }
    }

    private void BuildLaser(MiscSystem misc)
    {
        SetLeftMFDTac();

        If(FLIRAvailable(), () =>
        {
            Cmd(LMFD.OSB06);
            If(FLIROn(), () =>
            {
                Cmd(LMFD.OSB14);
                Cmd(UFC.OPT1);
                Cmd(Digits(UFC.D, misc.TGPCode));
                Cmd(UFC.ENT);

                Cmd(UFC.OPT2);
                Cmd(Digits(UFC.D, misc.LSTCode));
                Cmd(UFC.ENT);
                Cmd(LMFD.OSB14);
            });
        });
    }

    private void BuildRadarWarn(MiscSystem misc)
    {
        if (misc.RadarWarn <= 5000)
        {
            // Resets the warning to exactly 0.
            Cmd(RADALT.DEC);
            for (var i = 0; i < 7; i++)
            {
                Cmd(RADALT.INC);
            }

            // One line on the scale is about 5 steps. Below 400 ft, one line is 20 ft.
            if (misc.RadarWarn > 400)
            {
                for (var i = 0; i < 5 * 20; i++)
                {
                    Cmd(RADALT.INC);
                }
            }
            else
            {
                var step = (20 / 5);
                for (var i = 0; i < (misc.RadarWarn / step); i++)
                {
                    Cmd(RADALT.INC);
                }
            }
            // From 400 to 1000 ft, one line is 50 ft.
            if (misc.RadarWarn > 1000)
            {
                for (var i = 0; i < 5 * 12; i++)
                {
                    Cmd(RADALT.INC);
                }
            }
            else
            {
                var step = (50 / 5);
                for (var i = 0; i < ((misc.RadarWarn - 400) / step); i++)
                {
                    Cmd(RADALT.INC);
                }
            }
            // From 1000 to 5000 ft, one line is 500 ft.
            if (misc.RadarWarn > 1000)
            {
                var step = (500 / 5);
                for (var i = 0; i < ((misc.RadarWarn - 1000) / step); i++)
                {
                    Cmd(RADALT.INC);
                }
            }
        }
    }

    private Condition FLIRAvailable()
    {
        return new Condition("FLIRAvailable");
    }

    private Condition FLIROn()
    {
        return new Condition("FLIROn");
    }

    private Statement SetBingo(int bingo)
    {
        var inc = IFEI.UP;
        return Call(
            "SetBingo",
            bingo,
            BaseDelay * inc.DelayFactor,
            inc.Activation,
            BaseDelay * inc.PostDelayFactor
        );
    }
}
