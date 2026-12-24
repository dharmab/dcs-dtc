namespace DTC.Utilities.Network;

/// <summary>
/// Sends upload scripts and messages to the DTC Lua scripts in DCS.
/// </summary>
public interface IScriptSender
{
    /// <summary>
    /// Sends the script. Throws a SocketException if DCS is not listening.
    /// </summary>
    void Send(string script);

    /// <summary>
    /// Shows a message in the cockpit for a few seconds. Does nothing if DCS is not running.
    /// </summary>
    void ShowMessage(string message);
}
