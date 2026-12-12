using System.Runtime.CompilerServices;

namespace DTC.Tests;

/// <summary>
/// Compares output to a file in the Snapshots folder next to the calling test.
/// Set the UPDATE_SNAPSHOTS environment variable to 1 to write the output to the file instead.
/// Review the diff of the snapshot files before you commit them.
/// </summary>
internal static class Snapshot
{
    /// <summary>
    /// Compares a Lua script line by line. Leading and trailing whitespace and blank lines are
    /// ignored, because the uploaders indent the script with the indentation of their source code
    /// and Lua ignores it.
    /// </summary>
    public static void MatchLua(string actual, string name, [CallerFilePath] string callerPath = "")
    {
        var lines = SplitLines(actual).Select(line => line.Trim()).Where(line => line.Length > 0);
        Match(string.Join("\n", lines) + "\n", name + ".lua", callerPath);
    }

    public static void MatchText(
        string actual,
        string fileName,
        [CallerFilePath] string callerPath = ""
    )
    {
        Match(string.Join("\n", SplitLines(actual)), fileName, callerPath);
    }

    private static void Match(string actual, string fileName, string callerPath)
    {
        var dir = Path.Combine(Path.GetDirectoryName(callerPath)!, "Snapshots");
        var path = Path.Combine(dir, fileName);

        var update = Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1";
        if (update)
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(path, actual);
            return;
        }

        Assert.True(
            File.Exists(path),
            $"Snapshot {path} does not exist. Run the tests with UPDATE_SNAPSHOTS=1 to create it."
        );
        // Git may check out the snapshot with CRLF line endings on Windows.
        var expected = string.Join("\n", SplitLines(File.ReadAllText(path)));
        Assert.Equal(expected, actual);
    }

    private static string[] SplitLines(string s)
    {
        return s.ReplaceLineEndings("\n").Split('\n');
    }
}
