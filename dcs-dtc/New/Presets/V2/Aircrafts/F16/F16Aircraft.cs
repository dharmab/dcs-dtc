using DTC.New.Presets.V2.Base;
using DTC.Utilities;

namespace DTC.New.Presets.V2.Aircrafts.F16;

public class F16Aircraft(FileStorage storage) : Aircraft(storage)
{
    public override string Name => "F-16C";

    public override Type GetAircraftConfigurationType()
    {
        return typeof(F16Configuration);
    }

    public override string GetAircraftModelName()
    {
        return "F16C";
    }

    public override Configuration NewConfiguration()
    {
        return new F16Configuration();
    }

    public override int GetMaxWaypointElevation()
    {
        return 80000;
    }

    public override int GetMinWaypointElevation()
    {
        return -1500;
    }
}
