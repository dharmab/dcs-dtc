using DTC.New.Presets.V2.Base;
using DTC.Utilities.Network;

namespace DTC.Utilities;

/// <summary>
/// The storage, settings and connection to DCS that the app's pages share. Program.Main creates
/// one instance and passes it to the main form, which passes it to each page.
/// </summary>
public class AppServices
{
    private readonly Lazy<Emitter[]> emitters;

    public AppServices(FileStorage storage, Settings settings, IScriptSender sender)
    {
        Storage = storage;
        Settings = settings;
        Sender = sender;
        Aircraft = new AircraftRepository(storage);
        emitters = new(storage.LoadEmitters);
    }

    public FileStorage Storage { get; }

    public Settings Settings { get; }

    public IScriptSender Sender { get; }

    public AircraftRepository Aircraft { get; }

    /// <summary>
    /// The emitters that ship with the app, followed by the custom emitters in the storage
    /// folder. They are read on first use.
    /// </summary>
    public Emitter[] Emitters => emitters.Value;
}
