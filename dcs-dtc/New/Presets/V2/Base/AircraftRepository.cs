using DTC.Utilities;

namespace DTC.New.Presets.V2.Base
{
    /// <summary>
    /// Creates one instance of each aircraft in <see cref="AircraftRegistry"/>, with presets in
    /// the given storage.
    /// </summary>
    public class AircraftRepository
    {
        private readonly FileStorage storage;

        // The named pipe import calls GetAircraft from a thread other than the UI thread. Lazy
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
            return AircraftRegistry.All.ToDictionary(e => e.ModelName, e => e.Create(storage));
        }
    }
}
