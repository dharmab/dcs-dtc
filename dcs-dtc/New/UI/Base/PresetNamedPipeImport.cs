using DTC.New.Presets.V2.Base;
using DTC.Utilities;

namespace DTC.New.UI.Base;

/// <summary>
/// Imports presets that other programs send to the DTC-Preset-Import named pipe.
/// </summary>
internal class PresetNamedPipeImport
{
    private NamedPipeServer? namedPipeServer;
    private readonly AircraftRepository aircraftRepository;
    private readonly SynchronizationContext uiContext;

    /// <param name="uiContext">The context of the UI thread, which reads the preset lists.</param>
    public PresetNamedPipeImport(
        AircraftRepository aircraftRepository,
        SynchronizationContext uiContext
    )
    {
        this.aircraftRepository = aircraftRepository;
        this.uiContext = uiContext;
    }

    public void Start()
    {
        namedPipeServer = new NamedPipeServer("DTC-Preset-Import");
        namedPipeServer.OnMessageReceived += OnMessageReceived;
        namedPipeServer.Start();
    }

    public void Stop()
    {
        namedPipeServer?.Stop();
        namedPipeServer = null;
    }

    /// <summary>
    /// The pipe server calls this on a thread pool thread. The import adds to
    /// Aircraft.Presets, a List that the UI thread reads, so it runs on the UI thread.
    /// Send waits for the import to finish, so the reply to the client reports the result.
    /// </summary>
    internal void OnMessageReceived(NamedPipeServer.MessageReceivedEventArgs args)
    {
        uiContext.Send(_ => args.Success = Import(args.Message), null);
    }

    private bool Import(string json)
    {
        try
        {
            // V2 presets name their aircraft, so the loader reads the type from the file.
            var cfg = ConfigLoader.FromJson(json, typeof(Configuration));
            if (cfg == null)
            {
                return false;
            }
            var ac = aircraftRepository.GetAircraft(cfg.GetAircraftName());
            var date = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss");
            var p = ac.CreatePreset("Imported " + date, cfg);
            ac.PersistPreset(p);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
