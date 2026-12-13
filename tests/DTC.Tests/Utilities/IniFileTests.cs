using DTC.Utilities;

namespace DTC.Tests.Utilities;

public class IniFileTests
{
    private static string WriteIni(string content)
    {
        var path = Path.Combine(
            TestEnvironment.StorageFolder,
            Guid.NewGuid().ToString("N") + ".ini"
        );
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void TheShippedFileHasAnEmptyStorageFolder()
    {
        var path = Path.Combine(FileStorage.GetCurrentFolder(), "dtc.ini");

        Assert.True(File.Exists(path));
        Assert.Equal("", IniFile.ReadValue(path, "DTC", "StorageFolder"));
    }

    [Theory]
    [InlineData("StorageFolder=D:\\DTC", "D:\\DTC")]
    [InlineData("StorageFolder = D:\\DTC  ", "D:\\DTC")]
    [InlineData("storagefolder=D:\\DTC", "D:\\DTC")]
    [InlineData("StorageFolder=\"D:\\My DTC\"", "D:\\My DTC")]
    [InlineData("StorageFolder='D:\\My DTC'", "'D:\\My DTC'")]
    [InlineData("StorageFolder=\"D:\\DTC'", "\"D:\\DTC'")]
    [InlineData("StorageFolder=a=b", "a=b")]
    [InlineData("StorageFolder=", "")]
    [InlineData("Other=D:\\DTC", "")]
    public void ReadsTheValueOfAKey(string line, string expected)
    {
        var path = WriteIni("[DTC]\n" + line + "\n");

        Assert.Equal(expected, IniFile.ReadValue(path, "DTC", "StorageFolder"));
    }

    [Fact]
    public void ReadsOnlyTheRequestedSection()
    {
        var path = WriteIni("[Other]\nKey=other\n[dtc]\nKey=dtc\n[Last]\nKey=last\n");

        Assert.Equal("dtc", IniFile.ReadValue(path, "DTC", "Key"));
        Assert.Equal("last", IniFile.ReadValue(path, "Last", "Key"));
        Assert.Equal("", IniFile.ReadValue(path, "Missing", "Key"));
    }

    [Theory]
    [InlineData("[DTC]\nKey=first\nKey=second\n")]
    [InlineData("[DTC]\nKey\n")]
    public void ThrowsForAnInvalidFile(string content)
    {
        var path = WriteIni(content);

        Assert.Throws<InvalidDataException>(() => IniFile.ReadValue(path, "DTC", "Key"));
    }

    [Fact]
    public void ReadsAFileWithAByteOrderMark()
    {
        var path = WriteIni("\uFEFF[DTC]\r\nKey=Dokumente\\DCS-DTC\r\n");

        Assert.Equal("Dokumente\\DCS-DTC", IniFile.ReadValue(path, "DTC", "Key"));
    }

    [Fact]
    public void ReturnsEmptyForAMissingFile()
    {
        var path = Path.Combine(TestEnvironment.StorageFolder, "missing.ini");

        Assert.Equal("", IniFile.ReadValue(path, "DTC", "Key"));
    }
}
