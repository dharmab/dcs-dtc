using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.FA18;

public partial class FA18Uploader
{
    private void BuildRadios()
    {
        if (!upload.Radios || config.Radios == null)
        {
            return;
        }

        BuildRadio(1, config.Radios.Radio1, UFC.COM1, UFC.COM1INC);
        BuildRadio(2, config.Radios.Radio2, UFC.COM2, UFC.COM2INC);
    }

    private void BuildRadio(int radioId, Radio radio, Command toggleRadioCmd, Command radioIncCmd)
    {
        if (radio == null)
            return;

        if (radio.IsEmpty())
        {
            return;
        }

        if (radio.EnableGuard)
        {
            Cmd(toggleRadioCmd);
            If(RadioGuardDisabled(), UFC.OPT1);
        }

        if (radio.Presets != null && radio.Presets.Count > 0)
        {
            Cmd(toggleRadioCmd);
            foreach (var preset in radio.Presets)
            {
                var digits = GetDigitsFromFrequency(preset.Frequency);
                if (digits == null)
                    continue;

                Loop(30, InRadioChannel(radioId, Lua.Number(preset.Number)), radioIncCmd);
                Cmd(Wait());
                Cmd(Wait());
                Cmd(Wait());
                Cmd(Digits(UFC.D, digits));
                Cmd(UFC.ENT);
                Cmd(Wait());
            }
        }

        if (radio.Mode == RadioMode.Preset && radio.SelectedPreset != null)
        {
            Cmd(toggleRadioCmd);
            Loop(30, InRadioChannel(radioId, radio.SelectedPreset), radioIncCmd);
            Cmd(Wait());
            Cmd(Wait());
            Cmd(Wait());
        }
        else if (
            radio.Mode == RadioMode.Frequency
            && !string.IsNullOrEmpty(radio.SelectedFrequency)
        )
        {
            var digits = GetDigitsFromFrequency(radio.SelectedFrequency);
            if (digits != null)
            {
                Cmd(toggleRadioCmd);
                Loop(30, InRadioChannel(radioId, "M"), radioIncCmd);
                Cmd(Wait());
                Cmd(Wait());
                Cmd(Wait());
                Cmd(Digits(UFC.D, digits));
                Cmd(UFC.ENT);
                Cmd(Wait());
            }
        }
    }

    /// <summary>
    /// Returns the digits to type on the UFC for a frequency, or null if the frequency has no
    /// decimal point. The radios page always saves a decimal point, so only a hand-edited
    /// preset returns null.
    /// </summary>
    private static string? GetDigitsFromFrequency(string frequency)
    {
        var parts = frequency.Split('.');
        if (parts.Length != 2)
            return null;

        var a = parts[0];
        var b = parts[1];
        if (b.Length < 3)
            b += "0";
        return a + b;
    }

    private Condition InRadioChannel(int radio, string channel)
    {
        return new Condition($"InRadioChannel({Lua.Number(radio)}, '{channel}')");
    }

    private Condition RadioGuardDisabled()
    {
        return new Condition($"RadioGuardDisabled()");
    }
}
