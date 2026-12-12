using DTC.New.Presets.V2.Aircrafts.A10;
using DTC.New.Presets.V2.Aircrafts.AH64D;
using DTC.New.Presets.V2.Aircrafts.AV8B;
using DTC.New.Presets.V2.Aircrafts.C130;
using DTC.New.Presets.V2.Aircrafts.CH47F;
using DTC.New.Presets.V2.Aircrafts.F14BU;
using DTC.New.Presets.V2.Aircrafts.F15E;
using DTC.New.Presets.V2.Aircrafts.F16;
using DTC.New.Presets.V2.Aircrafts.FA18;
using DTC.New.Presets.V2.Aircrafts.KA50;
using DTC.New.Presets.V2.Aircrafts.OH58D;

namespace DTC.New.Presets.V2.Base
{
    internal static class AircraftRepository
    {
        // The named pipe import calls GetAircraft from another thread than the UI. Lazy
        // creates the aircraft once, and other threads wait until it finishes.
        // https://learn.microsoft.com/dotnet/framework/performance/lazy-initialization#thread-safe-initialization
        private static readonly Lazy<Dictionary<string, Aircraft>> aircrafts = new(CreateAircrafts);

        public static Aircraft GetAircraft(string code)
        {
            return aircrafts.Value[code];
        }

        private static Dictionary<string, Aircraft> CreateAircrafts()
        {
            var list = new Aircraft[]
            {
                new F16Aircraft(),
                new FA18Aircraft(),
                new F15EAircraft(),
                new AH64DAircraft(),
                new C130Aircraft(),
                new A10Aircraft(),
                new CH47FAircraft(),
                new AV8BAircraft(),
                new F14BUAircraft(),
                new OH58DAircraft(),
                new KA50Aircraft(),
            };
            return list.ToDictionary(ac => ac.GetAircraftModelName());
        }
    }
}
