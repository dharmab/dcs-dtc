using System.Net.Sockets;

namespace DTC.Utilities.Network;

/// <summary>
/// Sends upload scripts over TCP to the port that the settings set.
/// </summary>
public class TcpScriptSender : IScriptSender
{
    private readonly Settings settings;

    public TcpScriptSender(Settings settings)
    {
        this.settings = settings;
    }

    public void Send(string script)
    {
        using var tcpClient = new TcpClient("127.0.0.1", settings.TCPSendPort);
        using var ns = tcpClient.GetStream();
        using var sw = new StreamWriter(ns);
        sw.WriteLine(script);
        sw.Flush();
    }

    public void ShowMessage(string message)
    {
        // hook.lua receives messages on this port.
        new UDPSocket().Send("show_message:" + message, "127.0.0.1", 43001);
    }
}
