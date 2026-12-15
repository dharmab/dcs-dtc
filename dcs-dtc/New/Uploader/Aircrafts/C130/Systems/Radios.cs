using System.Globalization;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.C130;

public partial class C130Uploader
{
    private void BuildRadios()
    {
        if (!upload.Radios || config.Radios == null)
            return;

        BuildRadio(config.Radios.Radio1, 1);
        BuildRadio(config.Radios.Radio2, 2);
    }

    private void BuildRadio(Radio radio, int type)
    {
        if (radio == null)
            return;

        Cmd(CNI.CLR);

        Cmd(CNI.CommTune);
        if (type == 1)
        {
            Cmd(CNI.LSK_L1);
        }
        else
        {
            Cmd(CNI.LSK_L3);
        }

        Cmd(Wait(200));
        Cmd(new CustomCommand($"SetCNIPage1()"));

        if (radio.Mode == RadioMode.Frequency && !string.IsNullOrEmpty(radio.SelectedFrequency))
        {
            TypeText(radio.SelectedFrequency.ToString(), CniKey);
            Cmd(CNI.LSK_L1);
        }

        if (radio.Presets != null && radio.Presets.Count > 0)
        {
            var inPage = 1;
            var presets = radio.Presets.OrderBy(x => x.Number);

            foreach (var preset in presets)
            {
                var presetNo = preset.Number;
                var pageNo = Math.Ceiling((decimal)presetNo / 4);
                while (inPage < pageNo)
                {
                    Cmd(CNI.NextPage);
                    inPage++;
                }
                if (preset.Name != null && preset.Name.Length > 0)
                {
                    var name = preset.Name;
                    if (name.Length > 5)
                    {
                        name = name.Substring(0, 5);
                    }
                    if (name.Length < 5)
                    {
                        name = name.PadRight(5, '0');
                    }

                    TypeText(name, CniKey);
                }

                Cmd(CNI.BtnSlash);
                TypeText(preset.Frequency.ToString(), CniKey);

                var btn = presetNo - (int)Math.Round((pageNo - 1) * 4, 0);

                Cmd(CNI.GetCommand("LSK_L" + (btn + 1).ToString(CultureInfo.InvariantCulture)));
            }

            if (radio.Mode == RadioMode.Preset && radio.SelectedPreset != null)
            {
                TypeText(radio.SelectedPreset.ToString(), CniKey);
                Cmd(CNI.LSK_L1);
            }
        }
    }
}
