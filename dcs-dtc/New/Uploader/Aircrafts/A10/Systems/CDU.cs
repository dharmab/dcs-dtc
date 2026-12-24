using DTC.New.Presets.V2.Aircrafts.A10.Systems;

namespace DTC.New.Uploader.Aircrafts.A10;

public partial class A10Uploader
{
    private void BuildCDU()
    {
        if (!upload.CDU || config.CDU == null)
            return;

        Cmd(Call("SetCDUSpeed", CDUSpeedLabel(config.CDU.Speed)));
    }

    private static string CDUSpeedLabel(CDUSpeed speed)
    {
        return speed switch
        {
            CDUSpeed.TAS => "TAS",
            CDUSpeed.GS => "GS",
            _ => "IAS",
        };
    }
}
