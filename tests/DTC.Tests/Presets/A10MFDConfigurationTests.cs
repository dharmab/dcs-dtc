using DTC.New.Presets.V2.Aircrafts.A10.Systems;

namespace DTC.Tests.Presets;

/// <summary>
/// Tests the page assignment behind the A-10C MFD page drop-downs.
/// </summary>
public class A10MFDConfigurationTests
{
    private static MFDConfiguration Make()
    {
        return new()
        {
            OSB12 = Page.BLANK,
            OSB13 = Page.CDU,
            OSB14 = Page.TGP,
            OSB15 = Page.TAD,
            SelectedOSB = 14,
        };
    }

    [Theory]
    // The page is already on another OSB: the two swap.
    [InlineData(13, Page.TAD, Page.BLANK, Page.TAD, Page.TGP, Page.CDU)]
    [InlineData(12, Page.CDU, Page.CDU, Page.BLANK, Page.TGP, Page.TAD)]
    // The page is not on this MFCD: only the OSB changes.
    [InlineData(15, Page.MAV, Page.BLANK, Page.CDU, Page.TGP, Page.MAV)]
    // BLANK can appear more than once, so it never swaps.
    [InlineData(13, Page.BLANK, Page.BLANK, Page.BLANK, Page.TGP, Page.TAD)]
    // The OSB already has the page.
    [InlineData(14, Page.TGP, Page.BLANK, Page.CDU, Page.TGP, Page.TAD)]
    public void SetOrSwapPageKeepsPagesUnique(
        int osb,
        Page page,
        Page osb12,
        Page osb13,
        Page osb14,
        Page osb15
    )
    {
        var mfd = Make();

        mfd.SetOrSwapPage(osb, page);

        Assert.Equal([osb12, osb13, osb14, osb15], [mfd.OSB12, mfd.OSB13, mfd.OSB14, mfd.OSB15]);
    }

    [Theory]
    [InlineData(14, 14)]
    // OSB 12 is blank, and 0 is not a page OSB.
    [InlineData(12, 15)]
    [InlineData(0, 15)]
    public void GetOSBToShowSkipsABlankSelection(int selected, int expected)
    {
        var mfd = Make();
        mfd.SelectedOSB = selected;

        Assert.Equal(expected, mfd.GetOSBToShow());
    }

    [Fact]
    public void GetOSBToShowIsNullWhenAllPagesAreBlank()
    {
        Assert.Null(new MFDConfiguration().GetOSBToShow());
    }
}
