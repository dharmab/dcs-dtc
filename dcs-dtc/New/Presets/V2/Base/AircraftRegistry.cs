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

namespace DTC.New.Presets.V2.Base;

/// <summary>
/// Lists each aircraft that DTC supports. <see cref="ConfigLoader"/> reads it to find the
/// configuration type for a preset, and <see cref="AircraftRepository"/> reads it to create the
/// aircraft. To add an aircraft, add an entry here.
/// </summary>
public static class AircraftRegistry
{
    /// <summary>
    /// An aircraft's model name, which presets store in their <c>Aircraft</c> property, its
    /// configuration type, and a function that creates the aircraft with presets in a storage.
    /// </summary>
    public sealed record Entry(
        string ModelName,
        Type ConfigurationType,
        Func<FileStorage, Aircraft> Create
    );

    public static readonly IReadOnlyList<Entry> All =
    [
        new("F16C", typeof(F16Configuration), storage => new F16Aircraft(storage)),
        new("FA18C", typeof(FA18Configuration), storage => new FA18Aircraft(storage)),
        new("F15E", typeof(F15EConfiguration), storage => new F15EAircraft(storage)),
        new("AH64D", typeof(AH64DConfiguration), storage => new AH64DAircraft(storage)),
        new("C130", typeof(C130Configuration), storage => new C130Aircraft(storage)),
        new("A10", typeof(A10Configuration), storage => new A10Aircraft(storage)),
        new("CH47F", typeof(CH47FConfiguration), storage => new CH47FAircraft(storage)),
        new("AV8B", typeof(AV8BConfiguration), storage => new AV8BAircraft(storage)),
        new("F14BU", typeof(F14BUConfiguration), storage => new F14BUAircraft(storage)),
        new("OH58D", typeof(OH58DConfiguration), storage => new OH58DAircraft(storage)),
        new("KA50", typeof(KA50Configuration), storage => new KA50Aircraft(storage)),
    ];

    /// <summary>
    /// Returns the entry for <paramref name="modelName"/>, or throws
    /// <see cref="KeyNotFoundException"/> if DTC doesn't support that aircraft.
    /// </summary>
    public static Entry Get(string modelName)
    {
        var entry = All.FirstOrDefault(e => e.ModelName == modelName);
        if (entry == null)
        {
            throw new KeyNotFoundException($"DTC doesn't support the aircraft '{modelName}'.");
        }
        return entry;
    }
}
