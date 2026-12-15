namespace DTC.New.UI.Base.Systems.WaypointImport;

/// <summary>
/// Thrown by the waypoint import parsers when a file is not valid. The message is shown to the
/// user.
/// </summary>
internal class ImportFileException(string message) : Exception(message) { }
