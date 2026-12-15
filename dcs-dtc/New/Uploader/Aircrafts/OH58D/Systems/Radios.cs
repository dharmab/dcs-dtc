using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Windows.Forms;
using DTC.New.Presets.V2.Base;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;
using Microsoft.VisualBasic.Devices;

namespace DTC.New.Uploader.Aircrafts.OH58D;

public partial class OH58DUploader
{
    private void BuildRadios(bool pilot)
    {
        var radios = config.Radios;
        if (!upload.Radios || radios == null)
            return;
        BuildRadio(radios, pilot);
    }

    private void add1(Device display, Device keyboard, string? Freq, string Btn1, string Btn2)
    {
        if (Freq != null && Freq != "")
        {
            //Cmd(display.GetCommand(Btn1));
            //Cmd(display.GetCommand(Btn2));
            //Cmd(keyboard.GetCommand("CLR"));
            //Cmd(KeyboardCommands(keyboard, $"{Freq}"));
            //Cmd(keyboard.GetCommand("ENTER"));
        }
    }

    private void BuildRadio(Presets.V2.Base.Systems.Radio6System radioSystem, bool pilot)
    {
        var radio1 = radioSystem.Radio;
        // Looks up the modes by radio number. SelectedModes omits empty modes, so its
        // positions don't match the radios.
        var modes = Enumerable.Range(1, 4).Select(radio1.GetSelectedMode).ToList();

        //==============================
        //======= MODE FREQ
        //==============================
        Cmd(new CustomCommand($"ToCommsPage()"));
        for (int i = 1; i <= 4; i++)
        {
            if (i == 1) //UHF
            {
                Cmd(LineAddress.L2);
            }
            else if (i == 2) //VHF
            {
                Cmd(LineAddress.L3);
            }
            else if (i == 3) //FM1
            {
                Cmd(LineAddress.L1);
            }
            else if (i == 4) //FM2
            {
                Cmd(LineAddress.L5);
            }

            foreach (var preset in radio1.Presets ?? new())
            {
                if (preset.Number > 19)
                    continue;
                var freq = preset.Frequencies.ElementAtOrDefault(i - 1);
                if (string.IsNullOrEmpty(freq))
                {
                    continue;
                }
                Cmd(LineAddress.R1);
                TypeText(preset.Number.ToString(CultureInfo.InvariantCulture), KeyboardKey);
                Cmd(Keyboard.Enter);
                TypeText(freq.Replace(".", ""), KeyboardKey);
                Cmd(Keyboard.Enter);
                var name = preset.Name;
                if (name != null && name != "")
                {
                    if (name.Length > 7)
                    {
                        name = name.Substring(0, 7);
                    }
                    TypeText(name, KeyboardKey);
                }
                Cmd(Keyboard.Enter);
            }
        }

        //==============================
        //======= MODES
        //==============================

        for (int i = 0; i <= 3; i++)
        {
            var mode = modes[i];
            if (mode == null)
            {
                continue;
            }
            var frequencyIsMissing =
                mode.SelectedMode == RadioMode.Frequency
                && string.IsNullOrEmpty(mode.SelectedFrequency);
            var presetIsMissing =
                mode.SelectedMode != RadioMode.Frequency
                && string.IsNullOrEmpty(mode.SelectedPreset);
            if (frequencyIsMissing || presetIsMissing)
            {
                continue;
            }

            var id = 0;
            if (i == 0) //UHF
            {
                Cmd(Radios.TransSelectorSwitch2);
                id = 2;
            }
            else if (i == 1) //VHF
            {
                Cmd(Radios.TransSelectorSwitch3);
                id = 3;
            }
            else if (i == 2) //FM1
            {
                Cmd(Radios.TransSelectorSwitch1);
                id = 1;
            }
            else if (i == 3) //FM2
            {
                Cmd(Radios.TransSelectorSwitch5);
                id = 5;
            }

            // The check above skips a frequency mode without a frequency. Checking again
            // tells the compiler that the frequency is set.
            if (
                mode.SelectedMode == RadioMode.Frequency
                && !string.IsNullOrEmpty(mode.SelectedFrequency)
            )
            {
                Cmd(new CustomCommand("setType(" + Lua.Number(id) + ",1,0)"));
                Cmd(Radios.ChanSelectSwitchLEFT);
                TypeText(mode.SelectedFrequency.Replace(".", ""), KeyboardKey);
                Cmd(Keyboard.Enter);
            }
            else if (!string.IsNullOrEmpty(mode.SelectedPreset))
            {
                Cmd(
                    new CustomCommand(
                        "setType(" + Lua.Number(id) + ",0," + mode.SelectedPreset + ")"
                    )
                );
            }
        }
    }
}
