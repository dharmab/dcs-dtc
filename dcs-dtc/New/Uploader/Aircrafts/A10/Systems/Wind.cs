using System.Globalization;
using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.A10;

public partial class A10Uploader
{
    /// <summary>
    /// The number of altitudes on page 1 of the WIND and WNDEDIT pages. Page 2 has the others.
    /// </summary>
    private const int WindLevelsOnPage1 = 3;

    private void BuildWind()
    {
        if (!upload.Wind || config.Wind == null)
            return;

        // From the lowest altitude, so that each level has the same line on both pages even if
        // the CDU sorts them.
        var levels = config.Wind.GetLevelsToUpload();
        if (levels.Count == 0)
            return;

        Cmd(SYS.CDU_BTN_CLR);
        Cmd(Call("OpenWindPage"));

        // On another page, the same keys would change that page's data.
        If(OnCDUPage("WIND"), () =>
        {
            Cmd(Call("ClearWind"));

            ForEachWindLevel(
                levels,
                (level, line) =>
                {
                    TypeText(TwoDigits(level.GetCDUAltitude()!.Value), CduKey);
                    Cmd(line.Left);
                }
            );

            Cmd(Call("OpenWindEditPage"));
            If(OnCDUPage("WNDEDIT"), () =>
            {
                ForEachWindLevel(levels, EnterWindLevel);
                Cmd(Call("CloseWindEditPage"));
            });

            Cmd(Call("SetWindMode", WindModeLabel(config.Wind.Mode)));
        });
    }

    private void EnterWindLevel(WindLevel level, (Command Left, Command Right) line)
    {
        if (level.HasWind())
        {
            var direction = level.Direction!.Value % 360;
            TypeText(
                direction.ToString("000", CultureInfo.InvariantCulture)
                    + TwoDigits(level.Speed!.Value),
                CduKey
            );
            Cmd(line.Left);
        }

        if (level.HasTemperature())
        {
            var temperature = level.Temperature!.Value;
            TypeText(TwoDigits(Math.Abs(temperature)), CduKey);
            Cmd(line.Right);
            if (temperature < 0)
            {
                // The CDU has no minus key. With an empty scratchpad, the LSK changes the sign.
                Cmd(line.Right);
            }
        }
    }

    /// <summary>
    /// Shows the page of each level and calls <paramref name="enter"/> with the line select keys
    /// to the left and right of the level.
    /// </summary>
    private void ForEachWindLevel(
        List<WindLevel> levels,
        Action<WindLevel, (Command Left, Command Right)> enter
    )
    {
        EnterPage(1, 0, Math.Min(levels.Count, WindLevelsOnPage1));
        if (levels.Count > WindLevelsOnPage1)
        {
            EnterPage(2, WindLevelsOnPage1, levels.Count);
        }

        void EnterPage(int page, int start, int end)
        {
            Cmd(Call("SetCDUPageNumber", page));
            // On the wrong page, the same keys would replace other levels.
            If(OnCDUPageNumber(page), () =>
            {
                for (var i = start; i < end; i++)
                {
                    enter(levels[i], WindLine(i));
                }
            });
        }
    }

    private (Command Left, Command Right) WindLine(int index)
    {
        return index switch
        {
            0 or 4 => (SYS.CDU_LSK_L5, SYS.CDU_LSK_R5),
            1 or 5 => (SYS.CDU_LSK_L7, SYS.CDU_LSK_R7),
            2 or 6 => (SYS.CDU_LSK_L9, SYS.CDU_LSK_R9),
            3 => (SYS.CDU_LSK_L3, SYS.CDU_LSK_R3),
            _ => throw new ArgumentOutOfRangeException(nameof(index), index, "Not a wind level."),
        };
    }

    private static string TwoDigits(int number)
    {
        return number.ToString("00", CultureInfo.InvariantCulture);
    }

    private static string WindModeLabel(WindMode mode)
    {
        return mode switch
        {
            WindMode.None => "NONE",
            WindMode.Wind => "WIND",
            WindMode.Temp => "TEMP",
            _ => "BOTH",
        };
    }

    private static Condition OnCDUPage(string page)
    {
        return new Condition("OnCDUPage", page);
    }

    private static Condition OnCDUPageNumber(int number)
    {
        return new Condition("OnCDUPageNumber", number);
    }
}
