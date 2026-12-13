namespace DTC.Utilities.Network;

public class CockpitInfoReceiver
{
    public class Data
    {
        public string? model;
        public string? latitude;
        public string? longitude;
        public string? elevation;
        public string? clock;
        public string? upload;
        public string? pilot;
        public string? cpg;
        public string? showDTC;
        public string? hideDTC;
        public string? toggleDTC;
    }

    private readonly UDPSocket socket = new UDPSocket();
    public event Action<Data>? DataReceived;

    public void Start(int port)
    {
        socket.StartReceiving("127.0.0.1", port, (string s) =>
        {
            var d = Json.Deserialize<Data>(s);
            if (d != null)
            {
                DataReceived?.Invoke(d);
            }
        });
    }

    public void Stop()
    {
        socket.Stop();
    }
}
