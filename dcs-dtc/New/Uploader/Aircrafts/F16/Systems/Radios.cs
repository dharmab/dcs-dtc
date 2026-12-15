using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.F16;

public partial class F16Uploader
{
    public void BuildRadios()
    {
        if (!upload.Radios || config.Radios == null)
            return;

        Cmd(UFC.RTN);
        Cmd(UFC.RTN);

        BuildRadios(UFC.COM1, config.Radios.Radio1);
        BuildRadios(UFC.COM2, config.Radios.Radio2);
        Cmd(UFC.RTN);
    }

    private void BuildRadios(Command radioCmd, Radio radio)
    {
        if (radio == null)
            return;

        if (radio.IsEmpty())
        {
            return;
        }

        Cmd(radioCmd);

        if (radio.EnableGuard)
        {
            IfNot(RadioBoth(), UFC.SEQ);
        }

        if (radio.Mode == RadioMode.Preset && radio.SelectedPreset != null)
        {
            Cmd(Digits(UFC.D, radio.SelectedPreset));
            Cmd(UFC.ENTR);
            Cmd(radioCmd);
        }
        else if (
            radio.Mode == RadioMode.Frequency
            && !string.IsNullOrEmpty(radio.SelectedFrequency)
        )
        {
            var digits = GetDigitsFromFrequency(radio.SelectedFrequency);
            if (digits != null)
            {
                Cmd(Digits(UFC.D, digits));
                Cmd(UFC.ENTR);
                Cmd(radioCmd);
            }
        }

        if (radio.Presets != null && radio.Presets.Count > 0)
        {
            Cmd(UFC.DOWN);
            Cmd(UFC.DOWN);

            foreach (var preset in radio.Presets)
            {
                var digits = GetDigitsFromFrequency(preset.Frequency);
                if (digits == null)
                    continue;

                Cmd(Digits(UFC.D, IntegerString(preset.Number)));
                Cmd(UFC.ENTR);
                Cmd(UFC.DOWN);
                Cmd(Digits(UFC.D, digits));
                Cmd(UFC.ENTR);
                Cmd(UFC.UP);
            }
        }
    }

    /// <summary>
    /// Returns the digits to type on the UFC for a frequency, or null if the frequency has no
    /// decimal point, or has fewer than two decimals below 100 MHz. The radios page always
    /// saves three decimals, so only a hand-edited preset returns null.
    /// </summary>
    private static string? GetDigitsFromFrequency(string frequency)
    {
        var parts = frequency.Split('.');
        if (parts.Length != 2)
            return null;

        var a = parts[0];
        var b = parts[1];

        if (a.Length == 2)
        {
            if (b.Length < 2)
                return null;
            b = b.Substring(0, 2);
        }

        return a + b;
    }

    private Condition RadioBoth()
    {
        return new Condition("RadioBoth()");
    }
}
