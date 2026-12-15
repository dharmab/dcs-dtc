using DTC.New.Presets.V2.Aircrafts.AH64D.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.AH64D;

public partial class AH64DUploader
{
    private void BuildTSD(bool pilot)
    {
        var tsd = config.TSD;
        if (!upload.TSD || tsd == null)
        {
            return;
        }

        MFDDevice display = pilot ? MFD_PLT_RIGHT : MFD_CPG_RIGHT;

        Cmd(display.TSD);
        ToggleButton(display, tsd.ShowPresentPosition, "PB4_13_b", display.T4);
        ToggleButton(display, tsd.ShowCentered, "PB9_21_b", display.R3);

        Cmd(display.B4);
        IfNot(
            LabelEqual(display, "PB23_15", GetMapType(tsd.MapType)),
            display.L2,
            GetMapTypeButton(display, tsd.MapType)
        );
        IfNot(
            LabelEqual(display, "PB11_7", GetMapOrientation(tsd.MapOrientation)),
            display.R5,
            GetMapOrientationButton(display, tsd.MapOrientation)
        );
        ToggleButton(display, tsd.MapShowGrid, "PB5_23_b", display.T5);
        IfNot(
            LabelEqual(display, "PB21_31", GetMapColorBand(tsd.MapElevationColorBand)),
            display.L4,
            GetMapColorBandButton(display, tsd.MapElevationColorBand)
        );
        if (tsd.MapType == MapType.Elevation)
            ToggleButton(display, tsd.MapElevationGray, "PB4_21_b", display.T4);
        Cmd(display.B4);

        Cmd(display.T3);
        If(LabelEqual(display, "PB17_21", "ATK"), display.B2);
        ToggleButton(display, tsd.NavPhaseShowWptData, "PB23_9_b", display.L2);
        ToggleButton(display, tsd.NavPhaseShowInactiveZones, "PB22_13_b", display.L3);
        ToggleButton(display, tsd.NavPhaseShowObstacles, "PB21_29_b", display.L4);
        ToggleButton(display, tsd.NavPhaseShowOtherStationCursor, "PB20_15_b", display.L5);
        ToggleButton(display, tsd.NavPhaseShowCursorInfo, "PB19_17_b", display.L6);

        ToggleButton(display, tsd.NavPhaseShowHSI, "PB10_23_b", display.R4);
        ToggleButton(display, tsd.NavPhaseShowEndurance, "PB11_25_b", display.R5);
        ToggleButton(display, tsd.NavPhaseShowWind, "PB12_27_b", display.R6);

        Cmd(display.T6);
        ToggleButton(display, tsd.NavPhaseShowControlMeasures, "PB23_11_b", display.L2);
        ToggleButton(display, tsd.NavPhaseShowFriendlyUnits, "PB22_13_b", display.L3);
        ToggleButton(display, tsd.NavPhaseShowEnemyUnits, "PB21_15_b", display.L4);
        ToggleButton(display, tsd.NavPhaseShowTargets, "PB20_17_b", display.L5);
        Cmd(display.T6);

        If(LabelEqual(display, "PB17_21", "NAV"), display.B2);

        ToggleButton(display, tsd.AttkPhaseShowCurrentRoute, "PB23_11_b", display.L2);
        ToggleButton(display, tsd.AttkPhaseShowInactiveZones, "PB22_13_b", display.L3);
        ToggleButton(display, tsd.AttkPhaseShowObstacles, "PB21_31_b", display.L4);
        ToggleButton(display, tsd.AttkPhaseShowOtherStationCursor, "PB20_15_b", display.L5);
        ToggleButton(display, tsd.AttkPhaseShowCursorInfo, "PB19_17_b", display.L6);

        ToggleButton(display, tsd.AttkPhaseShowHSI, "PB10_23_b", display.R4);
        ToggleButton(display, tsd.AttkPhaseShowEndurance, "PB11_25_b", display.R5);
        ToggleButton(display, tsd.AttkPhaseShowWind, "PB12_27_b", display.R6);

        Cmd(display.T6);
        ToggleButton(display, tsd.AttkPhaseShowControlMeasures, "PB23_11_b", display.L2);
        ToggleButton(display, tsd.AttkPhaseShowFriendlyUnits, "PB22_13_b", display.L3);
        ToggleButton(display, tsd.AttkPhaseShowEnemyUnits, "PB21_15_b", display.L4);
        ToggleButton(display, tsd.AttkPhaseShowTargets, "PB20_17_b", display.L5);
        ToggleButton(display, tsd.AttkPhaseShowShot, "PB9_23_b", display.R3);
        Cmd(display.T6);

        Cmd(display.T5);
        ToggleButton(display, tsd.ShowASEThreats, "PB23_15_b", display.L2);
        ToggleButton(display, tsd.ShowThreatRings, "PB11_43_b", display.R5);
        Cmd(display.T5);

        Cmd(display.T3);
        Cmd(display.B2);
    }

    private string GetMapColorBand(ColorBand colorBand)
    {
        switch (colorBand)
        {
            case ColorBand.Aircraft:
                return "A/C";
            case ColorBand.Elevation:
                return "ELEV";
            case ColorBand.None:
                return "NONE";
            default:
                throw new NotImplementedException();
        }
    }

    private Command GetMapColorBandButton(MFDDevice display, ColorBand colorBand)
    {
        switch (colorBand)
        {
            case ColorBand.Aircraft:
                return display.L3;
            case ColorBand.Elevation:
                return display.L4;
            case ColorBand.None:
                return display.L5;
            default:
                throw new NotImplementedException();
        }
    }

    private string GetMapOrientation(MapOrientation mapOrientation)
    {
        switch (mapOrientation)
        {
            case MapOrientation.HeadingUp:
                return "HDG-UP";
            case MapOrientation.TrackUp:
                return "TRK-UP";
            case MapOrientation.NorthUp:
                return "N-UP";
            default:
                throw new NotImplementedException();
        }
    }

    private Command GetMapOrientationButton(MFDDevice display, MapOrientation mapOrientation)
    {
        switch (mapOrientation)
        {
            case MapOrientation.HeadingUp:
                return display.R4;
            case MapOrientation.TrackUp:
                return display.R5;
            case MapOrientation.NorthUp:
                return display.R6;
            default:
                throw new NotImplementedException();
        }
    }

    private string GetMapType(MapType mapType)
    {
        switch (mapType)
        {
            case MapType.Elevation:
                return "DIG";
            case MapType.Chart:
                return "CHART";
            case MapType.Satellite:
                return "SAT";
            case MapType.Stick:
                return "STICK";
            default:
                throw new NotImplementedException();
        }
    }

    private Command GetMapTypeButton(MFDDevice display, MapType mapType)
    {
        switch (mapType)
        {
            case MapType.Elevation:
                return display.L2;
            case MapType.Chart:
                return display.L3;
            case MapType.Satellite:
                return display.L4;
            case MapType.Stick:
                return display.L5;
            default:
                throw new NotImplementedException();
        }
    }

    private void ToggleButton(MFDDevice display, bool condition, string label, Command command)
    {
        if (condition)
        {
            IfNot(LabelEqual(display, label, ""), command);
        }
        else
        {
            If(LabelEqual(display, label, ""), command);
        }
    }

    private Condition LabelEqual(MFDDevice display, string label, string value)
    {
        return new Condition($"LabelEqual('{display.Name}', '{label}', '{value}')");
    }
}
