namespace DTC.Utilities.Network;

/// <summary>
/// Sends an upload script to the DTC Lua scripts in DCS.
/// </summary>
public interface IScriptSender
{
    /// <summary>
    /// Sends the script. Throws a SocketException if DCS is not listening.
    /// </summary>
    void Send(string script);
}
