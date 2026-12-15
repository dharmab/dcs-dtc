namespace DTC.New.Presets.V2.Base.Systems;

/// <summary>
/// Validates the 4-digit TGP and LST laser codes of the F-16, F/A-18 and F-15E. The AH-64D
/// allows other codes and validates them in its <c>LaserCodesSystem</c>.
/// </summary>
public static class LaserCode
{
    /// <summary>
    /// Returns whether <paramref name="text"/> is exactly 4 digits, with a first digit of 1 or 2
    /// and other digits from 1 to 8.
    /// </summary>
    public static bool IsValid(string text)
    {
        if (text.Length != 4)
        {
            return false;
        }

        var firstDigitIsValid = text[0] == '1' || text[0] == '2';
        var otherDigitsAreValid = text.Skip(1).All(c => c >= '1' && c <= '8');
        return firstDigitIsValid && otherDigitsAreValid;
    }
}
