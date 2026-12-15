using System.Diagnostics;
using DTC.New.Presets.V2.Aircrafts.AH64D.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.AH64D;

public partial class AH64DUploader
{
    private Command? mapLaserLetterToBtn(MFDDevice display, char letter)
    {
        if (letter == 'A')
            return display.L1;
        if (letter == 'B')
            return display.L2;
        if (letter == 'C')
            return display.L3;
        if (letter == 'D')
            return display.L4;
        if (letter == 'E')
            return display.L5;
        if (letter == 'F')
            return display.L6;

        if (letter == 'G')
            return display.B2;
        if (letter == 'H')
            return display.B3;
        if (letter == 'J')
            return display.B4;
        if (letter == 'K')
            return display.B5;

        if (letter == 'L')
            return display.R6;
        if (letter == 'M')
            return display.R5;
        if (letter == 'N')
            return display.R4;
        if (letter == 'P')
            return display.R3;
        if (letter == 'Q')
            return display.R2;
        if (letter == 'R')
            return display.R1;

        return null;
    }

    private void BuildLaserCodes(bool pilot)
    {
        if (!upload.LaserCodes || config.LaserCodes == null)
        {
            return;
        }

        MFDDevice display = pilot ? MFD_PLT_RIGHT : MFD_CPG_RIGHT;
        KUDevice keyboard = pilot ? KU_PILOT : KU_CPG;

        Cmd(display.WPN);
        Cmd(display.T4);
        Cmd(display.T5);

        foreach (var letter in LaserCodesSystem.Letters)
        {
            var code = config.LaserCodes.GetCode(letter);
            if (string.IsNullOrEmpty(code) || code.Length != 4)
            {
                continue;
            }

            var key = mapLaserLetterToBtn(display, letter);
            if (key == null)
            {
                continue;
            }

            Cmd(key);
            Cmd(keyboard.CLR);
            Cmd(Keyboard(keyboard, $"{code}"));
            Cmd(keyboard.ENTER);
        }

        //Cmd(display.WPN);*/
    }
}
