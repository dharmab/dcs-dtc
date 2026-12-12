using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.FA18.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.Utilities;
using FA18ConfigurationV1 = DTC.New.Presets.V1.Aircrafts.FA18.FA18Configuration;
using FA18ConfigurationV2 = DTC.New.Presets.V2.Aircrafts.FA18.FA18Configuration;

namespace DTC.New.Presets.V2.Base.V1V2;

internal class FA18V1V2Loader
{
    public static FA18ConfigurationV2 GetV2(string json)
    {
        var v1 = Json.Deserialize<FA18ConfigurationV1>(json)
            ?? throw new System.Text.Json.JsonException("The preset is null.");
        var v2 = new FA18ConfigurationV2();

        CopyUpload(v1, v2);
        CopyWaypoints(v1, v2);
        CopySequences(v1, v2);
        CopyPreplanned(v1, v2);
        CopyRadios(v1, v2);
        CopyCMS(v1, v2);
        CopyMisc(v1, v2);

        Cleanup(v2, json);

        return v2;
    }

    private static void Cleanup(FA18ConfigurationV2 v2, string json)
    {
        var originalCfg = Json.ParseObject(json);
        var anyNull = false;

        if (!originalCfg.ContainsKey("Waypoints"))
        {
            v2.Waypoints = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("Sequences"))
        {
            v2.Sequences = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("PrePlanned"))
        {
            v2.PrePlanned = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("Radios"))
        {
            v2.Radios = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("CMS"))
        {
            v2.CMS = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("Misc"))
        {
            v2.Misc = null;
            anyNull = true;
        }

        if (anyNull)
        {
            v2.FCR = null;
            v2.HMD = null;
            v2.WaypointsCapture = null;
            v2.Upload = null;
        }
    }

    private static void CopyMisc(FA18ConfigurationV1 v1, FA18ConfigurationV2 v2)
    {
        if (v1.Misc == null)
            return;

        // The V2 configuration is new, so ??= returns its system.
        var misc = v2.Misc ??= new();
        misc.Bingo = v1.Misc.Bingo;
        misc.BingoToBeUpdated = v1.Misc.BingoToBeUpdated;
        misc.BullseyeToBeUpdated = v1.Misc.BullseyeToBeUpdated;
        misc.BullseyeWP = v1.Misc.BullseyeWP;
        misc.BaroWarn = v1.Misc.BaroWarn;
        misc.BaroToBeUpdated = v1.Misc.BaroToBeUpdated;
        misc.RadarWarn = v1.Misc.RadarWarn;
        misc.RadarToBeUpdated = v1.Misc.RadarToBeUpdated;
        misc.BlimTac = v1.Misc.BlimTac;
        misc.TACANChannel = v1.Misc.TACANChannel;
        misc.TACANBand = (TACANBands)v1.Misc.TACANBand;
        misc.TACANToBeUpdated = v1.Misc.TACANToBeUpdated;
        misc.ILSToBeUpdated = v1.Misc.ILSToBeUpdated;
        misc.ILSChannel = v1.Misc.ILSChannel;
        misc.HideMapOnHSI = v1.Misc.HideMapOnHSI;
    }

    private static void CopyCMS(FA18ConfigurationV1 v1, FA18ConfigurationV2 v2)
    {
        if (v1.CMS == null)
            return;

        var cms = v2.CMS ??= new();
        for (var i = 0; i < v1.CMS.Programs.Length; i++)
        {
            var program = v1.CMS.Programs[i];
            if (program.ToBeUpdated)
            {
                cms.Programs[i].Number = program.Number;
                cms.Programs[i].FlareQty = program.FlareQty;
                cms.Programs[i].ChaffQty = program.ChaffQty;
                cms.Programs[i].Interval = program.Interval;
                cms.Programs[i].Repeat = program.Repeat;
                cms.Programs[i].ToBeUpdated = program.ToBeUpdated;
            }
        }
    }

    private static void CopyRadios(FA18ConfigurationV1 v1, FA18ConfigurationV2 v2)
    {
        if (v1.Radios == null)
            return;

        var radios = v2.Radios ??= new();
        CopyRadio(v1.Radios.COM1, radios.Radio1);
        CopyRadio(v1.Radios.COM2, radios.Radio2);
    }

    private static void CopyRadio(V1.Aircrafts.FA18.Radio radioV1, Radio radioV2)
    {
        for (var i = 0; i < radioV1.Channels.Length; i++)
        {
            var channel = radioV1.Channels[i];
            if (channel.ToBeUpdated)
            {
                radioV2.AddPreset(
                    new RadioPreset(channel.Channel)
                    {
                        Frequency = channel.Frequency.ToString(
                            "#.000",
                            CultureInfo.InvariantCulture
                        ),
                    }
                );
            }
        }

        if (radioV1.SelectedChannel != null)
        {
            radioV2.SelectedPreset = radioV1.SelectedChannel.Channel.ToString();
            radioV2.Mode = RadioMode.Preset;
        }
    }

    private static void CopyPreplanned(FA18ConfigurationV1 v1, FA18ConfigurationV2 v2)
    {
        if (v1.PrePlanned == null)
            return;

        var prePlanned = v2.PrePlanned ??= new();
        foreach (var kv in v1.PrePlanned.Stations)
        {
            var v1Station = v1.PrePlanned.Stations[kv.Key];
            var v2Station = prePlanned.Stations[kv.Key];

            StationType type;
            switch (kv.Value.stationType)
            {
                case V1.Aircrafts.FA18.StationType.GBU38:
                    type = StationType.GBU38;
                    break;
                case V1.Aircrafts.FA18.StationType.GBU32:
                    type = StationType.GBU32;
                    break;
                case V1.Aircrafts.FA18.StationType.GBU31NP:
                    type = StationType.GBU31NP;
                    break;
                case V1.Aircrafts.FA18.StationType.GBU31PP:
                    type = StationType.GBU31PP;
                    break;
                case V1.Aircrafts.FA18.StationType.JSOWA:
                    type = StationType.JSOWA;
                    break;
                case V1.Aircrafts.FA18.StationType.JSOWC:
                    type = StationType.JSOWC;
                    break;
                case V1.Aircrafts.FA18.StationType.SLAM:
                    type = StationType.SLAM;
                    break;
                case V1.Aircrafts.FA18.StationType.SLAMER:
                    type = StationType.SLAMER;
                    break;
                default:
                    type = StationType.EMPTY;
                    break;
            }
            v2Station.Type = type;

            for (var i = 0; i < v1Station.Steerpoints.Length; i++)
            {
                var v2Stpt = v2Station.Steerpoints[i];
                var v1Stpt = v1Station.Steerpoints[i];
                v2Stpt.UseCoordinate = v1Stpt.useCoordinate;
                v2Stpt.WaypointNumber = v1Stpt.waypointNumber;
                v2Stpt.Lat = v1Stpt.Lat;
                v2Stpt.Lon = v1Stpt.Lon;
                v2Stpt.Elev = v1Stpt.Elev;
                v2Stpt.Enabled = v1Stpt.Enabled;
            }

            foreach (var ppKV in v1Station.PP)
            {
                var v1PP = v1Station.PP[ppKV.Key];
                var v2PP = v2Station.PP[ppKV.Key];
                v2PP.Lat = v1PP.Lat;
                v2PP.Lon = v1PP.Lon;
                v2PP.Elev = v1PP.Elev;
                v2PP.Enabled = v1PP.Enabled;
            }
        }
    }

    private static void CopySequences(FA18ConfigurationV1 v1, FA18ConfigurationV2 v2)
    {
        if (v1.Sequences == null)
            return;
        var sequences = v2.Sequences ??= new();
        sequences.EnableUpload1 = v1.Sequences.EnableUpload1;
        sequences.EnableUpload2 = v1.Sequences.EnableUpload2;
        sequences.EnableUpload3 = v1.Sequences.EnableUpload3;
        sequences.Seq1.Mode = SequenceMode.UseSpecific;
        sequences.Seq2.Mode = SequenceMode.UseSpecific;
        sequences.Seq3.Mode = SequenceMode.UseSpecific;
        sequences.Seq1.Waypoints = new List<int>(v1.Sequences.Seq1._seq);
        sequences.Seq2.Waypoints = new List<int>(v1.Sequences.Seq2._seq);
        sequences.Seq3.Waypoints = new List<int>(v1.Sequences.Seq3._seq);
    }

    private static void CopyWaypoints(FA18ConfigurationV1 v1, FA18ConfigurationV2 v2)
    {
        if (v1.Waypoints == null)
            return;
        var waypoints = v2.Waypoints ??= new();
        waypoints.Waypoints.AddRange(v1.Waypoints.Waypoints.Select(CopyWaypoint));
    }

    private static Waypoint CopyWaypoint(V1.Aircrafts.FA18.Waypoint w)
    {
        var coord = Coordinate.Parse(w.Latitude, w.Longitude);
        var latlon = coord.ToHornetPreciseSteerpointFormat();
        var wpt = new Waypoint()
        {
            Sequence = w.Sequence,
            Name = w.Name,
            Latitude = latlon.Lat,
            Longitude = latlon.Lon,
            Elevation = w.Elevation,
        };

        return wpt;
    }

    private static void CopyUpload(FA18ConfigurationV1 v1, FA18ConfigurationV2 v2)
    {
        var upload = v2.Upload ??= new();
        if (v1.Waypoints != null)
            upload.Waypoints = v1.Waypoints.EnableUpload;
        if (v1.Sequences != null)
            upload.Sequences = v1.Sequences.EnableUpload;
        if (v1.PrePlanned != null)
            upload.PrePlanned = v1.PrePlanned.EnableUpload;
        if (v1.Radios != null)
            upload.Radios = v1.Radios.EnableUpload;
        if (v1.CMS != null)
            upload.CMS = v1.CMS.EnableUpload;
        if (v1.Misc != null)
            upload.Misc = v1.Misc.EnableUpload;
    }
}
