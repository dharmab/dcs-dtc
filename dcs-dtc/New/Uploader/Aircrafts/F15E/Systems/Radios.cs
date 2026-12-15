using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.F15E;

public partial class F15EUploader : Base.Uploader
{
    private void BuildRadios()
    {
        if (!upload.Radios || config.Radios == null)
        {
            return;
        }

        StartIf(InFrontCockpit());
        {
            BuildRadios(UFC_PILOT, config.Radios);
        }
        EndIf();
        StartIf(InRearCockpit());
        {
            BuildRadios(UFC_WSO, config.Radios);
        }
        EndIf();
    }

    private void BuildRadios(UFCDevice ufc, RadioSystem radios)
    {
        BuildRadio(ufc, radios.Radio1, ufc.PB05, "1");

        BuildRadio(ufc, radios.Radio2, ufc.PB06, "2");

        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.MENU);
    }

    private void BuildRadio(UFCDevice ufc, Radio radio, Command radioButton, string radioId)
    {
        if (radio == null)
            return;

        if (
            !radio.EnableGuard
            && (radio.Presets == null || radio.Presets.Count == 0)
            && radio.SelectedFrequency == null
            && radio.SelectedPreset == null
            && radio.Mode == 0
        )
        {
            return;
        }

        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.CLR);
        Cmd(ufc.MENU);

        var isRadio1 = radioId == "1";
        var guardChannelBtn = isRadio1 ? ufc.GCML : ufc.GCMR;

        if (radio.Mode != 0)
        {
            if (radio.Mode == RadioMode.Frequency)
            {
                If(IsRadioPresetOrFreqSelected(ufc, radioId, "preset"), guardChannelBtn);
            }
            else if (radio.Mode == RadioMode.Preset)
            {
                If(IsRadioPresetOrFreqSelected(ufc, radioId, "freq"), guardChannelBtn);
            }
        }

        if (!string.IsNullOrEmpty(radio.SelectedFrequency))
        {
            InputFrequency(ufc, radio.SelectedFrequency);
            Cmd(radioButton);
            Cmd(ufc.CLR);
        }

        Cmd(radioButton);
        if (!isRadio1)
        {
            IfNot(AMSelected(ufc), ufc.PB09);
        }

        if (radio.Presets != null && radio.Presets.Count > 0)
        {
            BuildRadioPresets(ufc, radio);
        }

        if (radio.SelectedPreset != null)
        {
            if (radio.SelectedPreset == "G")
            {
                Cmd(Digits(ufc.D, isRadio1 ? "20" : "40"));
                Cmd(isRadio1 ? ufc.PRESL : ufc.PRESR);
                Cmd(ufc.CLR);

                Cmd(isRadio1 ? ufc.PRESLCCW : ufc.PRESRCCW);
            }
            else if (radio.SelectedPreset == "GV")
            {
                Cmd(Digits(ufc.D, "40"));
                Cmd(ufc.PRESR);
                Cmd(ufc.CLR);
                Cmd(ufc.PRESRCCW);
                Cmd(ufc.PRESRCCW);
            }
            else
            {
                Cmd(Digits(ufc.D, radio.SelectedPreset));
                Cmd(isRadio1 ? ufc.PRESL : ufc.PRESR);
                Cmd(ufc.CLR);
            }
        }

        if (radio.EnableGuard)
        {
            If(IsRadioGuardEnabledDisabled(ufc, radioId, "disabled"), ufc.SHF, guardChannelBtn);
        }
        else
        {
            If(IsRadioGuardEnabledDisabled(ufc, radioId, "enabled"), ufc.SHF, guardChannelBtn);
        }
    }

    private void InputFrequency(UFCDevice ufc, string freq)
    {
        if (freq.Length == 6)
        {
            if (freq.EndsWith("000", StringComparison.Ordinal))
            {
                freq = freq.Replace("000", "001");
            }
            var parts = freq.Split('.');
            Cmd(Digits(ufc.D, parts[0]));
            Cmd(ufc.DOT);
            Cmd(Digits(ufc.D, parts[1]));
        }
        else
        {
            freq = freq.Replace(".", "");
            Cmd(Digits(ufc.D, freq));
        }
    }

    private void BuildRadioPresets(UFCDevice ufc, Radio radio)
    {
        foreach (var preset in radio.Presets ?? Enumerable.Empty<RadioPreset>())
        {
            if (!string.IsNullOrEmpty(preset.Frequency))
            {
                Cmd(Digits(ufc.D, preset.Number));
                Cmd(ufc.PB01);

                InputFrequency(ufc, preset.Frequency);
                Cmd(ufc.PB10);
            }
        }
    }

    private Condition AMSelected(Device ufc)
    {
        return new Condition($"AMSelected('{ufc.Name}')");
    }

    private Condition IsRadioPresetOrFreqSelected(Device ufc, string radio, string mode)
    {
        return new Condition($"IsRadioPresetOrFreqSelected('{ufc.Name}','{radio}','{mode}')");
    }

    private Condition IsRadioGuardEnabledDisabled(Device ufc, string radio, string mode)
    {
        return new Condition($"IsRadioGuardEnabledDisabled('{ufc.Name}','{radio}','{mode}')");
    }
}
