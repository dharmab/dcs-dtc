using System.Globalization;

namespace DTC.New.Uploader.Aircrafts.F16;

public partial class F16Uploader
{
    public void BuildCMS()
    {
        if (!upload.CMS || config.CMS == null)
            return;

        Cmd(UFC.RTN);
        Cmd(UFC.RTN);

        Cmd(UFC.LIST);
        Cmd(UFC.D7);

        Cmd(Digits(UFC.D, IntegerString(config.CMS.ChaffBingo)));
        Cmd(UFC.ENTR);
        Cmd(UFC.DOWN);

        Cmd(Digits(UFC.D, IntegerString(config.CMS.FlareBingo)));
        Cmd(UFC.ENTR);
        Cmd(UFC.UP);

        Cmd(UFC.SEQ);

        for (var i = 0; i < config.CMS.Programs.Length; i++)
        {
            var program = config.CMS.Programs[i];
            if (!program.ToBeUpdated)
            {
                Cmd(UFC.INC);
                continue;
            }

            Cmd(Digits(UFC.D, IntegerString(program.ChaffBurstQty)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(Digits(UFC.D, BurstIntervalString(program.ChaffBurstInterval)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(Digits(UFC.D, IntegerString(program.ChaffSalvoQty)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(Digits(UFC.D, SalvoIntervalString(program.ChaffSalvoInterval)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(UFC.INC);
        }

        Cmd(UFC.SEQ);

        for (var i = 0; i < config.CMS.Programs.Length; i++)
        {
            var program = config.CMS.Programs[i];
            if (!program.ToBeUpdated)
            {
                Cmd(UFC.INC);
                continue;
            }

            Cmd(Digits(UFC.D, IntegerString(program.FlareBurstQty)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(Digits(UFC.D, BurstIntervalString(program.FlareBurstInterval)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(Digits(UFC.D, IntegerString(program.FlareSalvoQty)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(Digits(UFC.D, SalvoIntervalString(program.FlareSalvoInterval)));
            Cmd(UFC.ENTR);
            Cmd(UFC.DOWN);

            Cmd(UFC.INC);
        }

        Cmd(UFC.RTN);
    }

    private string BurstIntervalString(decimal v)
    {
        var str = v.ToString("00.000", CultureInfo.InvariantCulture);
        str = str.Replace(".", "");
        return str;
    }

    private string SalvoIntervalString(decimal v)
    {
        var str = v.ToString("00.00", CultureInfo.InvariantCulture);
        str = str.Replace(".", "");
        return str;
    }
}
