namespace DTC.New.Presets.V2.Aircrafts.A10.Systems;

/// <summary>
/// A page that the MFCD's Display Program page can assign to OSB 12 to 15. BLANK clears the OSB.
/// </summary>
public enum Page
{
    BLANK = 0,
    TAD = 1,
    TGP = 2,
    MAV = 3,
    DSMS = 4,
    MSG = 5,
    CDU = 6,
    STAT = 7,
    COMM = 8,
    LOAD = 9,
}

/// <summary>
/// The pages of one MFCD. OSB 12 to 15 are the page buttons at the bottom of the MFCD, from
/// right to left.
/// </summary>
public class MFDConfiguration
{
    public const int FirstOSB = 12;
    public const int LastOSB = 15;

    public Page OSB12 { get; set; }
    public Page OSB13 { get; set; }
    public Page OSB14 { get; set; }
    public Page OSB15 { get; set; }

    /// <summary>
    /// The OSB, 12 to 15, whose page the MFCD shows after the upload.
    /// </summary>
    public int SelectedOSB { get; set; } = LastOSB;

    public Page GetPage(int osb)
    {
        return osb switch
        {
            12 => OSB12,
            13 => OSB13,
            14 => OSB14,
            15 => OSB15,
            _ => throw new ArgumentOutOfRangeException(nameof(osb), osb, "Not a page OSB."),
        };
    }

    private void SetPage(int osb, Page page)
    {
        switch (osb)
        {
            case 12:
                OSB12 = page;
                break;
            case 13:
                OSB13 = page;
                break;
            case 14:
                OSB14 = page;
                break;
            case 15:
                OSB15 = page;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(osb), osb, "Not a page OSB.");
        }
    }

    /// <summary>
    /// Assigns a page to an OSB. The MFCD can't have the same page on two OSBs, so if another
    /// OSB already has the page, the two pages swap. BLANK never swaps.
    /// </summary>
    public void SetOrSwapPage(int osb, Page page)
    {
        if (page != Page.BLANK)
        {
            for (var other = FirstOSB; other <= LastOSB; other++)
            {
                if (other != osb && GetPage(other) == page)
                {
                    SetPage(other, GetPage(osb));
                }
            }
        }

        SetPage(osb, page);
    }

    /// <summary>
    /// Returns <see cref="SelectedOSB"/> if it has a page, or else the first OSB from the left
    /// that has one. Returns null if all four are blank.
    /// </summary>
    public int? GetOSBToShow()
    {
        if (SelectedOSB is >= FirstOSB and <= LastOSB && GetPage(SelectedOSB) != Page.BLANK)
        {
            return SelectedOSB;
        }

        for (var osb = LastOSB; osb >= FirstOSB; osb--)
        {
            if (GetPage(osb) != Page.BLANK)
            {
                return osb;
            }
        }

        return null;
    }
}

public class MFDSystem
{
    // The defaults are the pages that the A-10C has at the start of a mission.
    public MFDConfiguration Left { get; set; } =
        new()
        {
            OSB12 = Page.MAV,
            OSB13 = Page.COMM,
            OSB14 = Page.DSMS,
            OSB15 = Page.TAD,
            SelectedOSB = 15,
        };

    public MFDConfiguration Right { get; set; } =
        new()
        {
            OSB12 = Page.MSG,
            OSB13 = Page.CDU,
            OSB14 = Page.STAT,
            OSB15 = Page.TGP,
            SelectedOSB = 15,
        };
}
