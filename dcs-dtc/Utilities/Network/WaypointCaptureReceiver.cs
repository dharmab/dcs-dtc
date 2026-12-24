namespace DTC.Utilities.Network;

public class WaypointCaptureData
{
    public bool upload;

    /// <summary>
    /// True to upload the points without adding them to the preset. The script also sets upload.
    /// </summary>
    public bool jetOnly;
    public bool resetAllPP;
    public bool resetAllSmart;
    public WaypointCaptureWptData[] data = [];
}

/// <summary>
/// A point that the DCS capture script sends. The script sends the coordinate and elevation
/// of every point, and the other text fields only for some aircraft.
/// </summary>
public class WaypointCaptureWptData
{
    public string latitude = "";
    public string longitude = "";
    public string elevation = "";
    public bool target;
    public bool isOffset;
    public string? route;
    public bool pp;
    public int ppStation;
    public int ppNumber;
    public bool smart;
    public string? smartStation;
    public string? pointType;
    public string? identifier;
    public string? free;
}

public class WaypointCaptureReceiver
{
    public event Action<WaypointCaptureData>? DataReceived;
    public event Action<string, string>? KneeboardNotesReceived;

    private readonly UDPSocket socket = new UDPSocket();
    private bool running = false;

    public void Start()
    {
        if (running)
            return;

        socket.StartReceiving("127.0.0.1", 43002, (string s) =>
        {
            if (s.StartsWith("preset_name:"))
            {
                var i = s.IndexOf("|kneeboard_notes:");
                var p = s.Substring(0, i);
                p = p.Replace("preset_name:", "");
                var k = s.Substring(i);
                k = k.Replace("|kneeboard_notes:", "");

                KneeboardNotesReceived?.Invoke(p, k);
            }
            else
            {
                var d = Json.Deserialize<WaypointCaptureData>(s);
                if (d != null)
                {
                    DataReceived?.Invoke(d);
                }
            }
        });

        running = true;
    }

    public void Stop()
    {
        socket.Stop();
        running = false;
    }
}
