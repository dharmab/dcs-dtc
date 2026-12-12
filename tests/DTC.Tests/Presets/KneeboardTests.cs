using DTC.New.Presets.V2.Aircrafts.AH64D;
using DTC.New.Presets.V2.Aircrafts.F15E;
using DTC.New.Presets.V2.Aircrafts.F16;
using DTC.New.Presets.V2.Aircrafts.FA18;

namespace DTC.Tests.Presets;

/// <summary>
/// Compares the kneeboard page that DTC sends to DCS to a snapshot.
/// </summary>
public class KneeboardTests
{
    [Theory]
    [InlineData("F16C")]
    [InlineData("F16C-wingman")]
    [InlineData("FA18C")]
    [InlineData("F15E")]
    [InlineData("AH64D")]
    public void KneeboardMatchesSnapshot(string preset)
    {
        var cfg = Fixtures.LoadPreset(preset);

        var text = cfg switch
        {
            F16Configuration c => F16Kneeboard.GetKneeboardText(c),
            FA18Configuration c => FA18Kneeboard.GetKneeboardText(c),
            F15EConfiguration c => F15EKneeboard.GetKneeboardText(c),
            AH64DConfiguration c => AH64DKneeboard.GetKneeboardText(c),
            _ => throw new ArgumentException(preset),
        };

        Snapshot.MatchText(text, "kneeboard-" + preset + ".txt");
    }
}
