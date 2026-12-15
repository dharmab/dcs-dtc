using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.OH58D.Systems;
using DTC.New.Presets.V2.Base.Systems;
using DTC.New.Uploader.Base;
using DTC.Utilities;

namespace DTC.New.Uploader.Aircrafts.OH58D;

public partial class OH58DUploader
{
    private void BuildWaypoints(bool pilot)
    {
        if (upload.Waypoints && config.Waypoints != null && config.Waypoints.HasWaypoints())
        {
            UploadPoints(config.Waypoints, true);
        }
    }

    /// <summary>
    /// Returns the keyboard key for a character, or null for a character without a key.
    /// </summary>
    private ICommand? KeyboardKey(char c)
    {
        return c switch
        {
            >= '0' and <= '9' => Keyboard.FindCommand("Num" + c),
            '.' => Keyboard.NumDecimal,
            ' ' => Keyboard.Space,
            '-' => Keyboard.Minus,
            _ => Keyboard.FindCommand(c.ToString()),
        };
    }

    private void UploadPoints(WaypointSystem<Waypoint> wptList, bool fullSync)
    {
        Cmd(new CustomCommand($"ToWpPage()"));
        // return ;
        foreach (var wpt in wptList.Waypoints)
        {
            Cmd(LineAddress.L1);
            Cmd(Keyboard.LineClear);
            TypeText(wpt.Sequence.ToString(CultureInfo.InvariantCulture) + "W", KeyboardKey);
            Cmd(Keyboard.Enter);

            Cmd(LineAddress.L2);
            Cmd(Keyboard.LineClear);
            var coord = Coordinate.Parse(wpt.Latitude, wpt.Longitude).ToDegreesMinutesSeconds();
            TypeText(new string(coord.Lat.Where(char.IsLetterOrDigit).ToArray()), KeyboardKey);
            Cmd(Keyboard.Enter);

            Cmd(LineAddress.L3);
            Cmd(Keyboard.LineClear);
            TypeText(new string(coord.Lon.Where(char.IsLetterOrDigit).ToArray()), KeyboardKey);
            Cmd(Keyboard.Enter);

            Cmd(LineAddress.L4);
            Cmd(Keyboard.LineClear);
            TypeText(wpt.Elevation.ToString(CultureInfo.InvariantCulture), KeyboardKey);
            Cmd(Keyboard.Enter);

            Cmd(LineAddress.R5);

            Cmd(Wait(500));
        }
        //    strToCmd(kuris.ToString());
        //    Cmd(UFC.ENTER);
        //    Cmd(ODU.OPT2);

        //    var coord = Coordinate.FromString(wpt.Latitude, wpt.Longitude);
        //    var k = coord.ToDegreesMinutesSeconds();
        //    var X = k.Lat.Replace(".", "").Replace("'", "").Replace("\"", "").Replace("�", "").Replace(" ", "").Replace("�", "").Replace("�","");
        //    var Y = k.Lon.Replace(".", "").Replace("'", "").Replace("\"", "").Replace("�", "").Replace(" ", "").Replace("�", "").Replace("�", ""); ;

        //    strToCmd(X);
        //    Cmd(UFC.ENTER);
        //    strToCmd(Y);
        //    Cmd(UFC.ENTER);
        //    Cmd(ODU.OPT3);
        //    strToCmd(wpt.Elevation.ToString(CultureInfo.InvariantCulture));
        //    Cmd(UFC.ENTER);
        //    Cmd(ODU.OPT1);
        //    kuris++;
        //}

        //Cmd(MPCD.L2);
    }
}
