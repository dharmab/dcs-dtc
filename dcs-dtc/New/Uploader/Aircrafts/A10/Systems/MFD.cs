using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using DTC.New.Uploader.Base;

namespace DTC.New.Uploader.Aircrafts.A10;

public partial class A10Uploader
{
    private void BuildMFDs()
    {
        if (!upload.MFDs || config.MFD == null)
            return;

        BuildMFD(LMFCD, "LEFT", config.MFD.Left);
        BuildMFD(RMFCD, "RIGHT", config.MFD.Right);
    }

    /// <summary>
    /// Assigns the pages of an MFCD on its Display Program page, then shows the selected page.
    /// </summary>
    private void BuildMFD(MFCDDevice mfcd, string side, MFDConfiguration mfd)
    {
        Cmd(Call("OpenDisplayProgram", side));

        // On another page, such as DSMS, the same OSBs would change that page's settings.
        If(InDisplayProgram(side), () =>
        {
            for (var osb = MFDConfiguration.FirstOSB; osb <= MFDConfiguration.LastOSB; osb++)
            {
                Cmd(PageButton(mfcd, mfd.GetPage(osb)));
                Cmd(mfcd.OSB[osb]);
            }

            // With no page highlighted, a page OSB closes the Display Program page.
            if (mfd.GetOSBToShow() is int selected)
            {
                Cmd(mfcd.OSB[selected]);
            }
        });
    }

    /// <summary>
    /// Returns the OSB that highlights a page on the Display Program page. BLANK and a page
    /// that this version doesn't know use CLR.
    /// </summary>
    private static Command PageButton(MFCDDevice mfcd, Page page)
    {
        return page switch
        {
            Page.COMM => mfcd.OSB06,
            Page.STAT => mfcd.OSB07,
            Page.LOAD => mfcd.OSB08,
            Page.MAV => mfcd.OSB09,
            Page.CDU => mfcd.OSB16,
            Page.MSG => mfcd.OSB17,
            Page.DSMS => mfcd.OSB18,
            Page.TGP => mfcd.OSB19,
            Page.TAD => mfcd.OSB20,
            _ => mfcd.OSB10,
        };
    }

    private static Condition InDisplayProgram(string side)
    {
        return new Condition("InDisplayProgram", side);
    }
}
