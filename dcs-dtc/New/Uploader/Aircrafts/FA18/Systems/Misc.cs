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
            Cmd(Digits(UFC, misc.ILSChannel));
            Cmd(UFC.ENT);
        }

        if (misc.TACANToBeUpdated)
        {
            Cmd(UFC.TCN);
            Cmd(Digits(UFC, misc.TACANChannel));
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

        StartIf(FLIRAvailable());
        {
            Cmd(LMFD.OSB06);
            StartIf(FLIROn());
            {
                Cmd(LMFD.OSB14);
                Cmd(UFC.OPT1);
                Cmd(Digits(UFC, misc.TGPCode));
                Cmd(UFC.ENT);

                Cmd(UFC.OPT2);
                Cmd(Digits(UFC, misc.LSTCode));
                Cmd(UFC.ENT);
                Cmd(LMFD.OSB14);
            }
            EndIf();
        }
        EndIf();
    }

    private void BuildRadarWarn(MiscSystem misc)
    {
        if (misc.RadarWarn <= 5000)
        {
            Cmd(RADALT.DEC);
            for (var i = 0; i < 7; i++)
            {
                Cmd(RADALT.INC);
            } // Reset to 0 exact

            // one line is ~5 steps
            // one line = 20ft while below 400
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
            // one line = 50ft while 400 < x < 1000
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
            // one line = 500ft while 1000 < x < 5000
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
        return new Condition($"FLIRAvailable()");
    }

    private Condition FLIROn()
    {
        return new Condition($"FLIROn()");
    }

    private CustomCommand SetBingo(int bingo)
    {
        var inc = IFEI.UP;
        var dec = IFEI.DOWN;
        var delay = Lua.Number(Settings.HornetCommandDelayMs * inc.DelayFactor);
        var postDelay = Lua.Number(Settings.HornetCommandDelayMs * inc.PostDelayFactor);
        return new CustomCommand(
            $"SetBingo({Lua.Number(bingo)}, {IFEI.Id}, {inc.Id}, {dec.Id}, {delay}, {Lua.Number(inc.Activation)}, {postDelay})"
        );
    }
}
