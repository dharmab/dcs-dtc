using System.Reflection;
using DTC.New.Uploader.Aircrafts.A10;
using DTC.New.Uploader.Aircrafts.AH64D;
using DTC.New.Uploader.Aircrafts.CH47F;
using DTC.New.Uploader.Aircrafts.F15E;
using DTC.New.Uploader.Aircrafts.F16;
using DTC.New.Uploader.Aircrafts.FA18;
using DTC.New.Uploader.Base;

namespace DTC.Tests.Uploaders;

public class DeviceTests
{
    public static TheoryData<Type> Devices()
    {
        Type[] types;
        try
        {
            types = typeof(Device).Assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            // Outside Windows, the types that use Windows Forms fail to load. The devices don't
            // use Windows Forms, so they are in the loaded types.
            // https://learn.microsoft.com/dotnet/api/system.reflection.reflectiontypeloadexception.types
            types = e.Types.OfType<Type>().ToArray();
        }

        var devices = types.Where(type => type.IsSubclassOf(typeof(Device)) && !type.IsAbstract);
        return new TheoryData<Type>(devices);
    }

    /// <summary>
    /// A device creates its command groups when it is created. A group with two commands for
    /// the same key, such as OSB1 and OSB01, throws.
    /// </summary>
    [Theory]
    [MemberData(nameof(Devices))]
    public void EachDeviceCanBeCreated(Type deviceType)
    {
        Assert.NotNull(Activator.CreateInstance(deviceType));
    }

    [Fact]
    public void GroupReturnsTheCommandForANumber()
    {
        var cdu = new CH47FUploader.CDUDevice();

        Assert.Same(cdu.LSK_L3, cdu.LSK_L[3]);
        Assert.Same(cdu.LSK_R6, cdu.LSK_R[6]);
    }

    [Fact]
    public void GroupKeyHasNoLeadingZeros()
    {
        var mfd = new F16Uploader.LMFDDevice();

        Assert.Same(mfd.OSB01, mfd.OSB[1]);
        Assert.Same(mfd.OSB14, mfd.OSB[14]);
    }

    [Fact]
    public void GroupReturnsTheCommandForADigitOrALetter()
    {
        var cdu = new CH47FUploader.CDUDevice();

        Assert.Same(cdu.Btn7, cdu.Btn['7']);
        Assert.Same(cdu.Btn7, cdu.Btn[7]);
        Assert.Same(cdu.BtnA, cdu.Btn['A']);
        Assert.Null(cdu.Btn.Find('.'));
    }

    [Fact]
    public void GroupThrowsForAMissingKey()
    {
        var cdu = new CH47FUploader.CDUDevice();

        var e = Assert.Throws<ArgumentOutOfRangeException>(() => cdu.LSK_L[7]);
        Assert.Contains("Device CDU has no LSK_L key 7.", e.Message);
    }

    /// <summary>
    /// The F/A-18 UFC has D0 to D9 and DL, the datalink button. DL is not a digit key.
    /// </summary>
    [Fact]
    public void GroupHasNoLetterKeyForASingleLetterCommand()
    {
        var ufc = new FA18Uploader.UFCDevice();

        Assert.Same(ufc.D0, ufc.D['0']);
        Assert.Null(ufc.D.Find('L'));
    }

    [Fact]
    public void GroupNameHasNoTrailingUnderscore()
    {
        var sys = new A10Uploader.SYSDevice();

        Assert.Same(sys.CDU_BTN_Q, sys.CDU_BTN['Q']);
    }

    [Fact]
    public void LettersGroupHasTheSingleLetterCommands()
    {
        var keyboard = new AH64DUploader.KU_PILOTDevice();

        Assert.Same(keyboard.D, keyboard.Letters['D']);
        Assert.Null(keyboard.Letters.Find('1'));
    }

    [Fact]
    public void SharedTypeHasTheGroups()
    {
        F15EUploader.UFCDevice ufc = new F15EUploader.UFC_WSODevice();

        Assert.Same(ufc.D5, ufc.D['5']);
    }
}
