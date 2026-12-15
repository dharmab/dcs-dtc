using DTC.New.Presets.V2.Aircrafts.F15E.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.F15E;

public partial class F15EUploader : Base.Uploader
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
            BuildBingo(misc);
        }

        if (misc.BullseyeToBeUpdated)
        {
            StartIf(InFrontCockpit());
            {
                BuildBullseye(misc, UFC_PILOT);
            }
            EndIf();
            StartIf(InRearCockpit());
            {
                BuildBullseye(misc, UFC_WSO);
            }
            EndIf();
        }

        if (misc.CARAALOWToBeUpdated)
        {
            StartIf(InFrontCockpit());
            {
                BuildCARA(misc, UFC_PILOT);
            }
            EndIf();
            StartIf(InRearCockpit());
            {
                BuildCARA(misc, UFC_WSO);
            }
            EndIf();
        }

        if (misc.TACANToBeUpdated)
        {
            StartIf(InFrontCockpit());
            {
                BuildTACAN(misc, UFC_PILOT);
            }
            EndIf();
            StartIf(InRearCockpit());
            {
                BuildTACAN(misc, UFC_WSO);
            }
            EndIf();
        }

        if (misc.ILSToBeUpdated)
        {
            StartIf(InFrontCockpit());
            {
                BuildILS(misc, UFC_PILOT);
            }
            EndIf();
            StartIf(InRearCockpit());
            {
                BuildILS(misc, UFC_WSO);
            }
            EndIf();
        }

        if (misc.LaserSettingsToBeUpdated)
        {
            StartIf(InFrontCockpit());
            {
                BuildTGPCode(misc, UFC_PILOT, FLMPD);
            }
            EndIf();
            StartIf(InRearCockpit());
            {
                BuildTGPCode(misc, UFC_WSO, RLMPD);
            }
            EndIf();
        }
    }

    private void BuildTGPCode(MiscSystem misc, UFCDevice ufc, MPDDevice display)
    {
        NavigateToMainMenu(display);
        Cmd(display.PB12);
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.MENU);
        Cmd(Digits(ufc.D, misc.TGPCode));
        Cmd(display.PB19);
    }

    private void BuildBullseye(MiscSystem misc, UFCDevice ufc)
    {
        var c = Coordinate.FromString(misc.BullseyeCoord);
        if (c == null)
        {
            return;
        }
        var coord = c.ToF15EFormat();

        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.MENU);
        Cmd(ufc.PB10);
        Cmd(ufc.SHF);
        Cmd(ufc.D3);
        Cmd(ufc.SHF);
        Cmd(ufc.D6);
        Cmd(ufc.D1);
        Cmd(ufc.PB01);

        InputCoordinate(ufc, coord.Lat);
        Cmd(ufc.PB02);

        InputCoordinate(ufc, coord.Lon);
        Cmd(ufc.PB03);

        Cmd(ufc.MENU);
    }

    private void BuildBingo(MiscSystem misc)
    {
        for (int i = 0; i < 140; i++)
        {
            Cmd(FLTINST.BINGO_DEC);
        }

        for (int i = 0; i < misc.Bingo / 100; i++)
        {
            Cmd(FLTINST.BINGO_INC);
        }
    }

    private void BuildCARA(MiscSystem misc, UFCDevice ufc)
    {
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.MENU);

        Cmd(Digits(ufc.D, misc.CARAALOW));
        Cmd(ufc.PB01);
    }

    private void BuildTACAN(MiscSystem misc, UFCDevice ufc)
    {
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.MENU);

        Cmd(ufc.PB02);

        Cmd(Digits(ufc.D, misc.TACANChannel));
        Cmd(ufc.PB01);

        if (misc.TACANBand == TACANBands.X)
        {
            If(IsTACANBand(ufc, "Y"), ufc.PB01);
        }
        else
        {
            If(IsTACANBand(ufc, "X"), ufc.PB01);
        }

        if (misc.TACANMode == TACANModes.TR)
        {
            Cmd(ufc.PB03);
        }
        else
        {
            Cmd(ufc.PB02);
        }
        if (misc.TACANState == TACANStates.ON)
        {
            If(IsTACANOff(ufc), ufc.PB10);
        }
        else
        {
            IfNot(IsTACANOff(ufc), ufc.PB10);
        }

        Cmd(ufc.MENU);
    }

    private void BuildILS(MiscSystem misc, UFCDevice ufc)
    {
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.MENU);
        Cmd(ufc.MENU);

        Cmd(ufc.PB03);

        Cmd(Digits(ufc.D, RemoveSeparators(misc.GetILSFrequency())));
        Cmd(ufc.PB03);

        Cmd(ufc.MENU);
    }

    private Condition IsTACANBand(Device ufc, string band)
    {
        return new Condition($"IsTACANBand('{ufc.Name}', '{band}')");
    }

    private Condition IsTACANOff(Device ufc)
    {
        return new Condition($"IsTACANOff('{ufc.Name}')");
    }
}
