using DTC.New.Presets.V2.Aircrafts.F15E.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.F15E;

public partial class F15EUploader : Base.Uploader
{
    private void BuildSmartWeapons()
    {
        var stations = config.SmartWeapons?.Stations;
        if (
            !upload.SmartWeapons
            || stations == null
            || stations.Count == 0
            || !stations.Any((kv) => kv.Value.Settings != null && kv.Value.Settings.Length > 0)
        )
        {
            return;
        }

        StartIf(InFrontCockpit());
        {
            BuildSmartWeapons(stations, FRMPD, UFC_PILOT);
        }
        EndIf();
        StartIf(InRearCockpit());
        {
            BuildSmartWeapons(stations, RRMPCD, UFC_WSO);
        }
        EndIf();
    }

    private void BuildSmartWeapons(
        Dictionary<string, SmartWeaponsStation> stations,
        MPDDevice display,
        UFCDevice devUFC
    )
    {
        NavigateToMainMenu(display);

        Cmd(display.PB11);
        Cmd(display.PB14);
        Cmd(display.PB14); //EDIT MSN

        foreach (var stationKey in StationNames.Ordered)
        {
            if (!stations.ContainsKey(stationKey))
            {
                continue;
            }

            var smartStation = stations[stationKey];
            if (smartStation.Settings == null || smartStation.Settings.Length == 0)
            {
                continue;
            }
            var coord = smartStation.Settings[0];
            string planeStation;
            switch (stationKey)
            {
                case StationNames.LWING:
                    planeStation = "2-1";
                    break;
                case StationNames.RWING:
                    planeStation = "8-1";
                    break;
                case StationNames.CENTERLINE:
                    planeStation = "5-1";
                    break;
                case StationNames.LCFTFRONT:
                    planeStation = "L1-3";
                    break;
                case StationNames.LCFTMID:
                    planeStation = "L1-2";
                    break;
                case StationNames.LCFTREAR:
                    planeStation = "L1-1";
                    break;
                case StationNames.RCFTFRONT:
                    planeStation = "R1-3";
                    break;
                case StationNames.RCFTMID:
                    planeStation = "R1-2";
                    break;
                case StationNames.RCFTREAR:
                    planeStation = "R1-1";
                    break;
                default:
                    continue;
            }
            planeStation = "STA-WPN: " + planeStation;

            Loop(SmartStationSelected(display, planeStation), display.PB02, Wait(250));
            StartIf(SmartStationSelected(display, planeStation));
            {
                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);

                InputCoordinate(devUFC, coord.Latitude);
                Cmd(display.PB08);
                Cmd(display.PB05);

                InputCoordinate(devUFC, coord.Longitude);
                Cmd(display.PB08);
                Cmd(display.PB05);

                Cmd(Digits(devUFC.D, coord.Elevation));
                Cmd(display.PB08);

                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);
                Cmd(display.PB05);

                Cmd(display.PB10);
                Cmd(Wait(2000));
            }
            EndIf();
        }
        Cmd(display.PB14);
    }

    private Condition SmartStationSelected(Device display, string station)
    {
        return new Condition($"SmartStationSelected('{display.Name}','{station}')");
    }
}
