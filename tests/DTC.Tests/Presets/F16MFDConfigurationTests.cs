using DTC.New.Presets.V2.Aircrafts.F16.Systems;

namespace DTC.Tests.Presets;

/// <summary>
/// Tests the page assignment behind the F-16C MFD page drop-downs.
/// </summary>
public class F16MFDConfigurationTests
{
    [Theory]
    // The page is already on another page number: the two swap.
    [InlineData(1, Page.SMS, Page.SMS, Page.HSD, Page.BLANK)]
    [InlineData(2, Page.HSD, Page.SMS, Page.HSD, Page.BLANK)]
    [InlineData(3, Page.HSD, Page.BLANK, Page.SMS, Page.HSD)]
    // The page is not on this MFD: only the selected page number changes.
    [InlineData(1, Page.TGP, Page.TGP, Page.SMS, Page.BLANK)]
    // BLANK can appear more than once, so it never swaps.
    [InlineData(1, Page.BLANK, Page.BLANK, Page.SMS, Page.BLANK)]
    // The page number already has the page.
    [InlineData(1, Page.HSD, Page.HSD, Page.SMS, Page.BLANK)]
    public void SetOrSwapPageKeepsPagesUnique(
        int number,
        Page value,
        Page page1,
        Page page2,
        Page page3
    )
    {
        var mfd = new MFDConfiguration(Page.HSD, Page.SMS, Page.BLANK, 1);

        mfd.SetOrSwapPage(number, value);

        Assert.Equal([page1, page2, page3], [mfd.Page1, mfd.Page2, mfd.Page3]);
        Assert.Equal(1, mfd.SelectedPage);
    }
}
