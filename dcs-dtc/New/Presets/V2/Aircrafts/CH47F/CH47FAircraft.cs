using DTC.New.Presets.V2.Base;
using DTC.Utilities;

namespace DTC.New.Presets.V2.Aircrafts.CH47F;

public class CH47FAircraft(FileStorage storage) : Aircraft(storage)
{
    public override string Name => "CH-47F";

    public override Type GetAircraftConfigurationType()
    {
        return typeof(CH47FConfiguration);
    }

    public override string GetAircraftModelName()
    {
        return "CH47F";
    }

    public override Configuration NewConfiguration()
    {
        return new CH47FConfiguration();
    }

    public override int GetMaxWaypointElevation()
    {
        return 30000;
    }
}
