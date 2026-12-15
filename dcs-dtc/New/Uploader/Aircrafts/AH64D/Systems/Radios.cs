using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Windows.Forms;
using DTC.New.Presets.V2.Base;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;
using Microsoft.VisualBasic.Devices;

namespace DTC.New.Uploader.Aircrafts.AH64D;

public partial class AH64DUploader
{
    private void BuildRadios(bool pilot)
    {
        var radios = config.Radios;
        if (!upload.Radios || radios == null)
            return;
        BuildRadio(radios, pilot);
    }

    private Command? mapPresetNoToBtn(MFDDevice display, int no)
    {
        if (no == 1)
            return display.L1;
        if (no == 2)
            return display.L2;
        if (no == 3)
            return display.L3;
        if (no == 4)
            return display.L4;
        if (no == 5)
            return display.L5;
        if (no == 6)
            return display.R1;
        if (no == 7)
            return display.R2;
        if (no == 8)
            return display.R3;
        if (no == 9)
            return display.R4;
        if (no == 10)
            return display.R5;

        return null;
    }

    private void add1(
        MFDDevice display,
        KUDevice keyboard,
        string? Freq,
        Command Btn1,
        Command Btn2
    )
    {
        if (Freq != null && Freq != "")
        {
            Cmd(Btn1);
            Cmd(Btn2);
            Cmd(keyboard.CLR);
            Cmd(Keyboard(keyboard, $"{Freq}"));
            Cmd(keyboard.ENTER);
        }
    }

    private void BuildRadio(Presets.V2.Base.Systems.Radio6System radioSystem, bool pilot)
    {
        var radio1 = radioSystem.Radio;

        MFDDevice display = pilot ? MFD_PLT_RIGHT : MFD_CPG_RIGHT;
        KUDevice keyboard = pilot ? KU_PILOT : KU_CPG;

        Cmd(display.COM);

        Radio6SelectedMode[] modes = new Radio6SelectedMode[6];
        if (radio1 != null && radio1.SelectedModes != null && radio1.SelectedModes.Count > 0)
        {
            foreach (var mode in radio1.SelectedModes)
            {
                if (mode.Number <= 5)
                    modes[mode.Number] = mode;
            }
        }
        //==============================
        //======= MODE FREQ
        //==============================
        var first = true;
        for (int i = 1; i <= 5; i++) //-HF2
        {
            if (
                modes[i] == null
                || modes[i].SelectedMode != RadioMode.Frequency
                || modes[i].SelectedFrequency == null
                || modes[i].SelectedFrequency == ""
            )
            {
                continue;
            }
            if (first)
            {
                Cmd(display.B2);
                first = false;
            }
            if (i == 1) //UHF
            {
                Cmd(display.L2);
            }
            else if (i == 2) //VHF
            {
                Cmd(display.L1);
            }
            else if (i == 3) //FM1
            {
                Cmd(display.L3);
            }
            else if (i == 4) //FM2
            {
                Cmd(display.L4);
            }
            else if (i == 5) //HF1
            {
                Cmd(display.R1);
            }

            Cmd(keyboard.CLR);
            Cmd(Keyboard(keyboard, $"{modes[i].SelectedFrequency}"));
            Cmd(keyboard.ENTER);
        }
        if (first == false)
        {
            Cmd(display.COM);
        }

        //==============================
        //======= PRESETS
        //==============================
        Radio6Preset[] radios = new Radio6Preset[11];

        if (radio1 != null && radio1.Presets != null && radio1.Presets.Count > 0)
        {
            foreach (var preset in radio1.Presets)
            {
                if (preset.Number <= 10)
                    radios[preset.Number] = preset;
            }
        }

        for (int i = 1; i <= 10; i++)
        {
            if (radios[i] == null)
            {
                continue;
            }
            var btn = mapPresetNoToBtn(display, i);
            if (btn == null)
            {
                continue;
            }

            Cmd(btn);
            Cmd(display.B6);
            var preset = radios[i];
            if (preset == null)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(preset.Name))
            {
                var name = preset.Name.ToUpperInvariant().Trim();
                var name1 = name;
                var name2 = string.Empty;

                if (name.Length >= 4 && name[3] == ' ')
                {
                    name2 = name.Substring(0, 3);
                    name1 = name.Substring(4);
                }

                Cmd(display.T2);
                if (name1 != "")
                {
                    Cmd(display.L1);
                    Cmd(keyboard.CLR);
                    Cmd(Keyboard(keyboard, $"{name1}", 3, 8));
                    Cmd(keyboard.ENTER);
                }

                if (name2 != "")
                {
                    Cmd(display.L2);
                    Cmd(keyboard.CLR);
                    Cmd(Keyboard(keyboard, $"{name2}", 3, 3));
                    Cmd(keyboard.ENTER);
                }
            }

            // A preset may have fewer than 6 frequencies, for example one loaded from the
            // single Frequency property of older presets.
            add1(
                display,
                keyboard,
                preset.Frequencies.ElementAtOrDefault(0),
                display.T3,
                display.R4
            );
            add1(
                display,
                keyboard,
                preset.Frequencies.ElementAtOrDefault(1),
                display.T3,
                display.L1
            );
            add1(
                display,
                keyboard,
                preset.Frequencies.ElementAtOrDefault(2),
                display.T4,
                display.L4
            );
            add1(
                display,
                keyboard,
                preset.Frequencies.ElementAtOrDefault(3),
                display.T4,
                display.R4
            );
            add1(
                display,
                keyboard,
                preset.Frequencies.ElementAtOrDefault(4),
                display.T5,
                display.R1
            );
            add1(
                display,
                keyboard,
                preset.Frequencies.ElementAtOrDefault(5),
                display.T5,
                display.R3
            );
            Cmd(display.B6);
        }

        //==============================
        //======= MODE PRESET
        //==============================

        Cmd(display.COM);
        Command? lastPr = null;
        for (int i = 1; i <= 5; i++) //-HF2
        {
            if (
                modes[i] == null
                || modes[i].SelectedMode != RadioMode.Preset
                || modes[i].SelectedPreset == null
                || modes[i].SelectedPreset == ""
            )
            {
                continue;
            }

            var btn = mapPresetNoToBtn(
                display,
                int.Parse(modes[i].SelectedPreset, CultureInfo.InvariantCulture)
            );
            if (btn == null)
            {
                continue;
            }

            if (btn != lastPr)
            {
                Cmd(btn);
            }
            lastPr = btn;

            if (i == 1) //UHF
            {
                Cmd(display.T2);
            }
            else if (i == 2) //VHF
            {
                Cmd(display.T1);
            }
            else if (i == 3) //FM1
            {
                Cmd(display.T3);
            }
            else if (i == 4) //FM2
            {
                Cmd(display.T4);
            }
            else if (i == 5) //HF
            {
                Cmd(display.T5);
            }
            Cmd(display.B6);
        }
    }
}
