using System.Text;
using DTC.New.UI.Base.Systems.WaypointImport;

namespace DTC.Tests.UI.WaypointImport;

internal static class ImportRoutes
{
    /// <summary>
    /// Formats routes as text for a snapshot, one line for each route and waypoint.
    /// </summary>
    public static string ToText(ImportRoute[] routes)
    {
        var sb = new StringBuilder();
        foreach (var route in routes)
        {
            sb.AppendLine($"{route.Name} ({route.Aircraft})");
            foreach (var w in route.Waypoints)
            {
                sb.AppendLine(
                    $"  {w.Sequence} \"{w.Name}\" {w.CoordinateString} {w.Elevation} \"{w.TimeOverSteerpoint}\""
                );
            }
        }
        return sb.ToString();
    }
}
