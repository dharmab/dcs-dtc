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
using DTC.Utilities;

namespace DTC.New.Presets.V2.Base
{
    /// <summary>
    /// Creates one instance of each aircraft, with presets in the given storage.
    /// </summary>
    public class AircraftRepository
    {
        private readonly FileStorage storage;

        // The named pipe import calls GetAircraft from another thread than the UI. Lazy
        // creates the aircraft once, and other threads wait until it finishes.
        // https://learn.microsoft.com/dotnet/framework/performance/lazy-initialization#thread-safe-initialization
        private readonly Lazy<Dictionary<string, Aircraft>> aircrafts;

        public AircraftRepository(FileStorage storage)
        {
            this.storage = storage;
            aircrafts = new(CreateAircrafts);
        }

        public Aircraft GetAircraft(string code)
        {
            return aircrafts.Value[code];
        }

        private Dictionary<string, Aircraft> CreateAircrafts()
        {
            var list = new Aircraft[]
            {
                new F16Aircraft(storage),
                new FA18Aircraft(storage),
                new F15EAircraft(storage),
                new AH64DAircraft(storage),
                new C130Aircraft(storage),
                new A10Aircraft(storage),
                new CH47FAircraft(storage),
                new AV8BAircraft(storage),
                new F14BUAircraft(storage),
                new OH58DAircraft(storage),
                new KA50Aircraft(storage),
            };
            return list.ToDictionary(ac => ac.GetAircraftModelName());
        }
    }
}
