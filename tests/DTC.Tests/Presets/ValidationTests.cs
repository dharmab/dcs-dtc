using DTC.New.Presets.V2.Aircrafts.AH64D.Systems;
using F15E = DTC.New.Presets.V2.Aircrafts.F15E.Systems;
using F16 = DTC.New.Presets.V2.Aircrafts.F16.Systems;
using FA18 = DTC.New.Presets.V2.Aircrafts.FA18.Systems;

namespace DTC.Tests.Presets;

/// <summary>
/// Tests the Set methods that the UI calls when the user edits a field. Each method stores a
/// valid value and returns the stored value, so an invalid entry reverts to the previous value.
/// </summary>
public class ValidationTests
{
    [Theory]
    [InlineData("123", "120")]
    [InlineData("125", "130")]
    [InlineData("500", "500")]
    [InlineData("50001", "500")]
    [InlineData("abc", "500")]
    public void F16CARAALOWRoundsToTens(string input, string expected)
    {
        Assert.Equal(expected, new F16.MiscSystem().SetCARAALOW(input));
    }

    [Theory]
    [InlineData("1511", "1511")]
    [InlineData("2888", "2888")]
    [InlineData("1988", "1688")]
    [InlineData("3111", "1688")]
    [InlineData("1110", "1688")]
    [InlineData("151", "1688")]
    [InlineData("1111", "1111")]
    [InlineData("2188", "2188")]
    [InlineData("1180", "1688")]
    [InlineData("1911", "1688")]
    [InlineData("188 ", "1688")]
    [InlineData(" 188", "1688")]
    [InlineData("+188", "1688")]
    [InlineData("12345", "1688")]
    [InlineData("", "1688")]
    public void LaserCodesAcceptOnlyValidCodes(string input, string expected)
    {
        Assert.Equal(expected, new F16.MiscSystem().SetTGPCode(input));
        Assert.Equal(expected, new F16.MiscSystem().SetLSTCode(input));
        Assert.Equal(expected, new FA18.MiscSystem().SetTGPCode(input));
        Assert.Equal(expected, new FA18.MiscSystem().SetLSTCode(input));
        Assert.Equal(expected, new F15E.MiscSystem().SetTGPCode(input));
    }

    [Theory]
    [InlineData("109.30", "109.30")]
    [InlineData("111.95", "111.95")]
    [InlineData("108.15", "108.15")]
    [InlineData("109.20", "108.10")]
    [InlineData("112.10", "108.10")]
    [InlineData("108", "108.10")]
    public void ILSFrequencyAcceptsOnlyILSChannels(string input, string expected)
    {
        Assert.Equal(expected, new F16.MiscSystem().SetILSFrequency(input));
        Assert.Equal(expected, new F15E.MiscSystem().SetILSFrequency(input));
    }

    [Fact]
    public void F16MiscSettersCheckRanges()
    {
        var misc = new F16.MiscSystem();

        Assert.Equal("99", misc.SetBullseyeWP("99"));
        Assert.Equal("99", misc.SetBullseyeWP("100"));
        Assert.Equal("359", misc.SetILSCourse("359"));
        Assert.Equal("359", misc.SetILSCourse("360"));
        Assert.Equal("126", misc.SetTacanChannel("126"));
        Assert.Equal("126", misc.SetTacanChannel("0"));
        Assert.Equal("99999", misc.SetBingo("99999"));
        Assert.Equal("99999", misc.SetBingo("100000"));
        Assert.Equal("80000", misc.SetMSLFloor("80000"));
        Assert.Equal("80000", misc.SetMSLFloor("80001"));
        Assert.Equal("176", misc.SetLaserStartTime("176"));
        Assert.Equal("176", misc.SetLaserStartTime("177"));
    }

    [Fact]
    public void F16CMSProgramSettersCheckRanges()
    {
        var program = new F16.CMSSystem().Programs[0];

        Assert.Equal("99", program.SetChaffBurstQty("99"));
        Assert.Equal("99", program.SetChaffBurstQty("100"));
        Assert.Equal("10.000", program.SetChaffBurstInterval("10"));
        Assert.Equal("10.000", program.SetChaffBurstInterval("0.019"));
        Assert.Equal("150.00", program.SetChaffSalvoInterval("150"));
        Assert.Equal("150.00", program.SetChaffSalvoInterval("0.49"));
        Assert.Equal("05", program.SetFlareSalvoQty("5"));
        Assert.Equal("00.500", program.SetFlareBurstInterval("0.5"));
        Assert.Equal("002.50", program.SetFlareSalvoInterval("2.5"));
        Assert.Equal("07", program.SetFlareBurstQty("7"));
    }

    [Fact]
    public void F16CMSBingoSettersKeepTheValueForInvalidInput()
    {
        var cms = new F16.CMSSystem();

        Assert.Equal("0", cms.SetChaffBingo("0"));
        Assert.Equal("99", cms.SetFlareBingo("99"));
        Assert.Equal("0", cms.SetChaffBingo("100"));
        Assert.Equal("99", cms.SetFlareBingo("-1"));
        Assert.Equal("0", cms.SetChaffBingo("x"));
        Assert.Equal("99", cms.SetFlareBingo(""));
    }

    [Theory]
    [InlineData("0.25", "0.25")]
    [InlineData("0.75", "0.75")]
    [InlineData("5.00", "5.00")]
    [InlineData("0.30", "1.00")]
    [InlineData("5.25", "1.00")]
    [InlineData("0.20", "1.00")]
    [InlineData("1,50", "1.00")]
    [InlineData("2", "1.00")]
    public void FA18CMSIntervalAcceptsQuarterSeconds(string input, string expected)
    {
        Assert.Equal(expected, new FA18.CMSystem().Programs[0].SetInterval(input));
    }

    [Fact]
    public void FA18CMSProgramQuantitiesCheckRanges()
    {
        var program = new FA18.CMSystem().Programs[0];

        Assert.Equal("99", program.SetChaffQty("99"));
        Assert.Equal("99", program.SetChaffQty("100"));
        Assert.Equal("00", program.SetFlareQty("0"));
        Assert.Equal("12", program.SetRepeat("12"));
    }

    [Fact]
    public void FA18MiscSettersCheckRanges()
    {
        var misc = new FA18.MiscSystem();

        Assert.Equal("0", misc.SetBullseyeWP("0"));
        Assert.Equal("0", misc.SetBullseyeWP("60"));
        Assert.Equal("0", misc.SetBullseyeWP("-1"));
        Assert.Equal("126", misc.SetTacanChannel("126"));
        Assert.Equal("126", misc.SetTacanChannel("127"));
        Assert.Equal("99999", misc.SetBingo("99999"));
        Assert.Equal("99999", misc.SetBaro("99999"));
        Assert.Equal("99999", misc.SetBaro("100000"));
        Assert.Equal("0", misc.SetRadar("0"));
    }

    [Fact]
    public void F15EMiscSettersRoundAndCheckRanges()
    {
        var misc = new F15E.MiscSystem();

        Assert.Equal("4500", misc.SetBingo("4550"));
        Assert.Equal("4500", misc.SetBingo("14001"));
        Assert.Equal("14000", misc.SetBingo("14000"));
        Assert.Equal("130", misc.SetCARAALOW("125"));
        Assert.Equal("130", misc.SetCARAALOW("15001"));
        Assert.Equal("126", misc.SetTacanChannel("126"));
    }

    [Theory]
    [InlineData('A', "1688", "1688", "1688")]
    [InlineData('A', "1789", "", "")]
    [InlineData('A', "5888", "5888", "5888")]
    [InlineData('A', "4299", "", "")]
    [InlineData('A', "16", "16", "")]
    [InlineData('A', "16a", "", "")]
    [InlineData('A', " 1688 ", "1688", "1688")]
    [InlineData('O', "1688", "", "")]
    [InlineData('I', "1688", "", "")]
    [InlineData('I', "16", "", "")]
    public void AH64DLaserCodeAcceptsOnlyCodesInTheAllowedRanges(
        char letter,
        string input,
        string returned,
        string stored
    )
    {
        var codes = new LaserCodesSystem();

        Assert.Equal(returned, codes.SetCode(letter, input));
        Assert.Equal(stored, codes.GetCode(letter));
    }

    [Fact]
    public void AH64DLaserCodeClearsOnEmptyInput()
    {
        var codes = new LaserCodesSystem();
        codes.SetCode('R', "1111");

        Assert.Equal("", codes.SetCode('R', null!));
        Assert.Equal("", codes.GetCode('R'));
    }

    [Fact]
    public void AH64DLaserLettersSkipIAndO()
    {
        Assert.Equal("ABCDEFGHJKLMNPQR", new string(LaserCodesSystem.Letters));
    }

    [Fact]
    public void FA18PrePlannedStoreTypeNames()
    {
        Assert.Equal(
            FA18.StationType.GBU31PP,
            FA18.PrePlannedSystem.StoreTypeFromString("GBU-31 V3/4 Penetrator")
        );
        Assert.Equal(FA18.StationType.EMPTY, FA18.PrePlannedSystem.StoreTypeFromString("Mk-82"));
        Assert.Equal("SLAM-ER", FA18.PrePlannedSystem.StoreTypeToString(FA18.StationType.SLAMER));
        Assert.Equal(
            "Empty/Other",
            FA18.PrePlannedSystem.StoreTypeToString(FA18.StationType.EMPTY)
        );
    }

    [Fact]
    public void FA18PrePlannedCoordinateCanBeEnabledWithLatLonAndElevation()
    {
        var coord = new FA18.PrePlannedCoordinate
        {
            Lat = "N 1",
            Lon = "E 1",
            Elev = 0,
        };
        Assert.True(coord.CanBeEnabled());

        coord.Elev = -1;
        Assert.False(coord.CanBeEnabled());

        coord.Elev = 10;
        coord.Enabled = true;
        Assert.True(
            coord.IsEqual(
                new FA18.PrePlannedCoordinate
                {
                    Lat = "N 1",
                    Lon = "E 1",
                    Elev = 10,
                }
            )
        );

        coord.Reset();
        Assert.Null(coord.Lat);
        Assert.False(coord.Enabled);
        Assert.False(coord.CanBeEnabled());
    }

    [Fact]
    public void FA18PrePlannedHasStations2378WithSixPointsAndFiveSteerpoints()
    {
        var system = new FA18.PrePlannedSystem();

        Assert.Equal(new[] { 2, 3, 7, 8 }, system.Stations.Keys);
        Assert.All(system.Stations.Values, s => Assert.Equal(6, s.PP.Count));
        Assert.All(system.Stations.Values, s => Assert.Equal(5, s.Steerpoints.Length));
        Assert.False(system.HasAnyPPEnabled());

        system.Stations[7].PP[4].Enabled = true;
        Assert.True(system.HasAnyPPEnabled());
    }

    [Fact]
    public void FA18HMDHasADefaultForEachRejectSetting()
    {
        Assert.Equal(36, FA18.HMDSystem.RejectSettingsNames.Length);
        Assert.Equal(
            FA18.HMDSystem.RejectSettingsNames.Length,
            FA18.HMDSystem.DefaultRejectSettings.Length
        );
    }

    [Fact]
    public void F16HARMTableCloneCopiesTheEmitters()
    {
        var table = new F16.HARMSystem().Tables[1];

        var clone = table.Clone();

        Assert.Equal(2, clone.TableNumber);
        Assert.Equal(new[] { 120, 119, 117, 121, 109 }, clone.Emitters);
        Assert.NotSame(table.Emitters, clone.Emitters);
    }

    [Fact]
    public void F16MFDPagesAreNumberedFromOne()
    {
        var mfd = new F16.MFDConfiguration(F16.Page.FCR, F16.Page.HSD, F16.Page.SMS, 1);

        mfd.SetPage(2, F16.Page.TGP);
        mfd.SetPage(4, F16.Page.WPN);

        Assert.Equal(F16.Page.FCR, mfd.GetPage(1));
        Assert.Equal(F16.Page.TGP, mfd.GetPage(2));
        Assert.Equal(F16.Page.SMS, mfd.GetPage(3));
        // Any number other than 1 and 2 reads page 3.
        Assert.Equal(F16.Page.SMS, mfd.GetPage(4));
    }

    [Fact]
    public void F15ESmartWeaponsKeepOneSettingPerStation()
    {
        var system = new F15E.SmartWeaponsSystem();
        system.Set(F15E.StationNames.LWING, new F15E.SmartWeaponSetting { Elevation = 1 });
        system.Set(F15E.StationNames.LWING, new F15E.SmartWeaponSetting { Elevation = 2 });

        Assert.Equal(2, system.Get(F15E.StationNames.LWING)!.GetFirst()!.Elevation);
        Assert.Null(system.Get(F15E.StationNames.RWING));

        system.ResetAll();
        Assert.Null(system.Get(F15E.StationNames.LWING)!.GetFirst());
    }

    [Fact]
    public void AH64DPointTypesMapToDCSPointTypes()
    {
        var expected = new Dictionary<string, string>
        {
            ["WP"] = "W",
            ["HZ"] = "H",
            ["GC"] = "C",
            ["FC"] = "C",
            ["EC"] = "C",
            ["TG"] = "T",
            ["TH"] = "T",
        };

        foreach (var (code, dcs) in expected)
        {
            Assert.Equal(dcs, new Waypoint { PointType = code }.GetDCSPointType());
        }
        Assert.Throws<NotImplementedException>(() =>
            new Waypoint { PointType = "XX" }.GetDCSPointType()
        );
    }

    [Fact]
    public void AH64DNewPointsHaveTheirListsPointType()
    {
        var wpt = new WaypointSystem().NewWaypoint();
        var cm = new ControlMeasures().NewWaypoint();
        var tgt = new Targets().NewWaypoint();

        Assert.Equal((1, "WP", "WP"), (wpt.Sequence, wpt.PointType, wpt.Identifier));
        Assert.Equal((51, "GC", "CP"), (cm.Sequence, cm.PointType, cm.Identifier));
        Assert.Equal((1, "TG", "TG"), (tgt.Sequence, tgt.PointType, tgt.Identifier));
    }

    [Fact]
    public void AH64DThreatIdentifiersAreSortedByName()
    {
        var threats = Identifiers.GetIdentifiers(PointType.Threat);

        Assert.Equal(threats.OrderBy(i => i.Name).Select(i => i.Code), threats.Select(i => i.Code));
        Assert.Contains(
            "WP - Waypoint",
            Identifiers.GetIdentifiers(PointType.Waypoint).Select(i => i.ToString())
        );
    }
}
