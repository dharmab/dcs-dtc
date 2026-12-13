using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.F16.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.Utilities;
using F16ConfigurationV1 = DTC.New.Presets.V1.Aircrafts.F16.F16Configuration;
using F16ConfigurationV2 = DTC.New.Presets.V2.Aircrafts.F16.F16Configuration;

namespace DTC.New.Presets.V2.Base.V1V2;

internal class F16V1V2Loader
{
    public static F16ConfigurationV2 GetV2(string json)
    {
        var v1 = Json.Deserialize<F16ConfigurationV1>(json)
            ?? throw new System.Text.Json.JsonException("The preset is null.");
        var v2 = new F16ConfigurationV2();

        CopyUpload(v1, v2);
        CopyWaypoints(v1, v2);
        CopyRadios(v1, v2);
        CopyCMS(v1, v2);
        CopyMFDs(v1, v2);
        CopyHARM(v1, v2);
        CopyHTS(v1, v2);
        CopyMisc(v1, v2);

        Cleanup(v2, json);

        return v2;
    }

    private static void Cleanup(F16ConfigurationV2 v2, string json)
    {
        var originalCfg = Json.ParseObject(json);
        var anyNull = false;

        if (!originalCfg.ContainsKey("Waypoints"))
        {
            v2.Waypoints = null;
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
        if (!originalCfg.ContainsKey("MFD"))
        {
            v2.MFD = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("HARM"))
        {
            v2.HARM = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("HTS"))
        {
            v2.HTS = null;
            anyNull = true;
        }
        if (!originalCfg.ContainsKey("Misc"))
        {
            v2.Misc = null;
            anyNull = true;
        }

        if (anyNull)
        {
            v2.Datalink = null;
            v2.WaypointsCapture = null;
            v2.Upload = null;
        }
    }

    private static void CopyMisc(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        if (v1.Misc == null)
            return;

        // The V2 configuration is new, so ??= returns its system.
        var misc = v2.Misc ??= new();
        misc.Bingo = v1.Misc.Bingo;
        misc.BingoToBeUpdated = v1.Misc.BingoToBeUpdated;
        misc.BullseyeToBeUpdated = v1.Misc.BullseyeToBeUpdated;
        misc.BullseyeWP = v1.Misc.BullseyeWP;
        misc.CARAALOW = v1.Misc.CARAALOW;
        misc.CARAALOWToBeUpdated = v1.Misc.CARAALOWToBeUpdated;
        misc.MSLFloor = v1.Misc.MSLFloor;
        misc.MSLFloorToBeUpdated = v1.Misc.MSLFloorToBeUpdated;
        misc.LaserSettingsToBeUpdated = v1.Misc.LaserSettingsToBeUpdated;
        misc.TGPCode = v1.Misc.TGPCode;
        misc.LSTCode = v1.Misc.LSTCode;
        misc.LaserStartTime = v1.Misc.LaserStartTime;
        misc.TACANChannel = v1.Misc.TACANChannel;
        misc.TACANBand = (TACANBands)v1.Misc.TACANBand;
        misc.TACANToBeUpdated = v1.Misc.TACANToBeUpdated;
        misc.ILSFrequency = v1.Misc.ILSFrequency;
        misc.ILSCourse = v1.Misc.ILSCourse;
        misc.ILSToBeUpdated = v1.Misc.ILSToBeUpdated;
    }

    private static void CopyHTS(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        if (v1.HTS == null)
            return;

        var hts = v2.HTS ??= new();
        hts.ManualEmitters = v1.HTS.ManualEmitters;
        hts.ManualEmittersToBeUpdated = v1.HTS.ManualEmittersToBeUpdated;
        hts.EnabledClasses = v1.HTS.EnabledClasses;
        hts.ManualTableEnabledToBeUpdated = v1.HTS.ManualTableEnabledToBeUpdated;
        hts.ManualTableEnabled = v1.HTS.ManualTableEnabled;
    }

    private static void CopyHARM(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        if (v1.HARM == null)
            return;

        var harm = v2.HARM ??= new();
        for (var i = 0; i < v1.HARM.Tables.Length; i++)
        {
            var tableV1 = v1.HARM.Tables[i];
            var tableV2 = harm.Tables[i];
            tableV2.ToBeUpdated = tableV1.ToBeUpdated;
            tableV2.TableNumber = tableV1.TableNumber;
            tableV2.Emitters = tableV1.Emitters;
        }
    }

    private static void CopyMFDs(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        if (v1.MFD == null)
            return;

        var mfd = v2.MFD ??= new();
        for (var i = 0; i < v1.MFD.Configurations.Length; i++)
        {
            var cfgV1 = v1.MFD.Configurations[i];
            var cfgV2 = mfd.Configurations[i];
            cfgV2.Mode = (Mode)cfgV1.Mode;
            cfgV2.ToBeUpdated = cfgV1.ToBeUpdated;
            cfgV2.LeftMFD.SelectedPage = cfgV1.LeftMFD.SelectedPage;
            cfgV2.LeftMFD.Page1 = (Page)cfgV1.LeftMFD.Page1;
            cfgV2.LeftMFD.Page2 = (Page)cfgV1.LeftMFD.Page2;
            cfgV2.LeftMFD.Page3 = (Page)cfgV1.LeftMFD.Page3;
        }
    }

    private static void CopyRadios(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        if (v1.Radios == null)
            return;

        var radios = v2.Radios ??= new();
        CopyRadio(v1.Radios.COM1, radios.Radio1);
        CopyRadio(v1.Radios.COM2, radios.Radio2);
    }

    private static void CopyCMS(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        if (v1.CMS == null)
            return;

        var cms = v2.CMS ??= new();
        cms.ChaffBingo = v1.CMS.ChaffBingo;
        cms.FlareBingo = v1.CMS.FlareBingo;

        for (var i = 0; i < v1.CMS.Programs.Length; i++)
        {
            var program = v1.CMS.Programs[i];
            if (program.ToBeUpdated)
            {
                cms.Programs[i].Number = program.Number;
                cms.Programs[i].FlareBurstQty = program.FlareBurstQty;
                cms.Programs[i].FlareBurstInterval = program.FlareBurstInterval;
                cms.Programs[i].FlareSalvoQty = program.FlareSalvoQty;
                cms.Programs[i].FlareSalvoInterval = program.FlareSalvoInterval;
                cms.Programs[i].ChaffBurstQty = program.ChaffBurstQty;
                cms.Programs[i].ChaffBurstInterval = program.ChaffBurstInterval;
                cms.Programs[i].ChaffSalvoQty = program.ChaffSalvoQty;
                cms.Programs[i].ChaffSalvoInterval = program.ChaffSalvoInterval;
                cms.Programs[i].ToBeUpdated = program.ToBeUpdated;
            }
        }
    }

    private static void CopyWaypoints(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        if (v1.Waypoints == null)
            return;

        var waypoints = v2.Waypoints ??= new();
        waypoints.Waypoints.AddRange(v1.Waypoints.Waypoints.Select(CopyWaypoint));
    }

    private static void CopyUpload(F16ConfigurationV1 v1, F16ConfigurationV2 v2)
    {
        var upload = v2.Upload ??= new();
        if (v1.Waypoints != null)
            upload.Waypoints = v1.Waypoints.EnableUpload;
        if (v1.CMS != null)
            upload.CMS = v1.CMS.EnableUpload;
        if (v1.Radios != null)
            upload.Radios = v1.Radios.EnableUpload;
        if (v1.MFD != null)
            upload.MFDs = v1.MFD.EnableUpload;
        if (v1.Misc != null)
            upload.Misc = v1.Misc.EnableUpload;

        var harmUpload = false;
        var htsUpload = false;
        if (v1.HARM != null)
            harmUpload = v1.HARM.EnableUpload;
        if (v1.HTS != null)
            htsUpload = v1.HTS.EnableUpload;
        upload.HARMHTS = harmUpload || htsUpload;
    }

    private static void CopyRadio(V1.Aircrafts.F16.Radio radioV1, Radio radioV2)
    {
        for (var i = 0; i < radioV1.Channels.Length; i++)
        {
            var channel = radioV1.Channels[i];
            radioV2.AddPreset(
                new RadioPreset(channel.Channel)
                {
                    Frequency = channel.Frequency.ToString("#.00", CultureInfo.InvariantCulture),
                }
            );
        }

        if (radioV1.SelectedChannel != null)
        {
            radioV2.SelectedPreset = radioV1.SelectedChannel.Channel.ToString();
            radioV2.Mode = RadioMode.Preset;
        }
    }

    private static Waypoint CopyWaypoint(V1.Aircrafts.F16.Waypoint w)
    {
        var wpt = new Waypoint()
        {
            Sequence = w.Sequence,
            Name = w.Name,
            Latitude = w.Latitude,
            Longitude = w.Longitude,
            Elevation = w.Elevation,
            TimeOverSteerpoint = w.TimeOverSteerpoint == "00:00:00" ? null : w.TimeOverSteerpoint,
            UseOA = w.UseOA,
            UseVIP = w.UseVIP,
            UseVRP = w.UseVRP,
        };

        wpt.OffsetAimpoint1 = CopyOffset(w.OffsetAimpoint1);
        wpt.OffsetAimpoint2 = CopyOffset(w.OffsetAimpoint2);
        wpt.VIPtoTGT = CopyOffset(w.VIPtoTGT);
        wpt.VIPtoPUP = CopyOffset(w.VIPtoPUP);
        wpt.TGTtoVRP = CopyOffset(w.TGTtoVRP);
        wpt.TGTtoPUP = CopyOffset(w.TGTtoPUP);

        return wpt;
    }

    private static Offset? CopyOffset(V1.Aircrafts.F16.Offset? offset)
    {
        if (offset != null)
        {
            return new Offset()
            {
                Bearing = offset.Bearing,
                Elevation = offset.Elevation,
                Range = offset.Range,
            };
        }
        return null;
    }
}
