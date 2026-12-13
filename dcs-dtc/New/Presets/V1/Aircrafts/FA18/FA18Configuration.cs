using DTC.Utilities;

namespace DTC.New.Presets.V1.Aircrafts.FA18;

public class FA18Configuration : IConfiguration
{
    public int Version { get; } = 1;

    public WaypointSystem Waypoints = new WaypointSystem();
    public SequenceSystem Sequences = new SequenceSystem();
    public PrePlannedSystem PrePlanned = new PrePlannedSystem();
    public RadioSystem Radios = new RadioSystem();
    public CMSystem CMS = new CMSystem();
    public MiscSystem Misc = new MiscSystem();

    public string ToJson()
    {
        var json = Json.Serialize(this);
        return json;
    }

    public string ToCompressedString()
    {
        var json = ToJson();
        return StringCompressor.CompressString(json);
    }

    public static FA18Configuration? FromJson(string s)
    {
        try
        {
            var cfg = Json.Deserialize<FA18Configuration>(s);
            if (cfg == null)
                return null;
            cfg.AfterLoadFromJson();
            return cfg;
        }
        catch
        {
            return null;
        }
    }

    public void AfterLoadFromJson()
    {
        FixWaypointCoordinateFormat();
    }

    private void FixWaypointCoordinateFormat()
    {
        if (this.Waypoints == null)
            return;

        foreach (var wpt in this.Waypoints.Waypoints)
        {
            if (!wpt.Latitude.Contains("°"))
            {
                var parts = wpt.Latitude.Split('.');
                wpt.Latitude = $"{parts[0]}°{parts[1]}.{parts[2]}’";
            }
            if (!wpt.Longitude.Contains("°"))
            {
                var parts = wpt.Longitude.Split('.');
                wpt.Longitude = $"{parts[0]}°{parts[1]}.{parts[2]}’";
            }
        }
    }

    public static FA18Configuration? FromCompressedString(string s)
    {
        try
        {
            var json = StringCompressor.DecompressString(s);
            var cfg = FromJson(json);
            return cfg;
        }
        catch
        {
            return null;
        }
    }

    public FA18Configuration Clone()
    {
        var json = ToJson();
        var cfg = FromJson(json)
            ?? throw new InvalidOperationException("The configuration could not be cloned.");
        return cfg;
    }

    IConfiguration IConfiguration.Clone()
    {
        return Clone();
    }
}
