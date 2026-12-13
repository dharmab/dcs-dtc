namespace DTC.Utilities
{
    /// <summary>
    /// Reads values from an INI file. This replaces the Windows GetPrivateProfileString
    /// function, so the app reads dtc.ini the same way on every OS.
    /// https://learn.microsoft.com/windows/win32/api/winbase/nf-winbase-getprivateprofilestring
    /// </summary>
    public static class IniFile
    {
        /// <summary>
        /// Returns the value of the first matching key in the first matching section, or an
        /// empty string if the file, section, or key doesn't exist. Section and key names are
        /// case-insensitive. Like GetPrivateProfileString, it trims whitespace around the value
        /// and removes one pair of matching quotes around it.
        /// </summary>
        public static string ReadValue(string path, string section, string key)
        {
            if (!File.Exists(path))
            {
                return "";
            }

            var inSection = false;
            foreach (var rawLine in File.ReadLines(path))
            {
                var line = rawLine.Trim();

                var isSectionHeader = line.StartsWith('[') && line.EndsWith(']');
                if (isSectionHeader)
                {
                    var sectionName = line[1..^1].Trim();
                    inSection = string.Equals(
                        sectionName,
                        section,
                        StringComparison.OrdinalIgnoreCase
                    );
                    continue;
                }

                if (!inSection)
                {
                    continue;
                }

                var separator = line.IndexOf('=');
                if (separator < 0)
                {
                    continue;
                }

                var keyName = line[..separator].Trim();
                if (string.Equals(keyName, key, StringComparison.OrdinalIgnoreCase))
                {
                    return Unquote(line[(separator + 1)..].Trim());
                }
            }

            return "";
        }

        private static string Unquote(string value)
        {
            var isLongEnough = value.Length >= 2;
            if (!isLongEnough)
            {
                return value;
            }

            var first = value[0];
            var isQuote = first == '"' || first == '\'';
            var isMatchingPair = isQuote && value[^1] == first;
            return isMatchingPair ? value[1..^1] : value;
        }
    }
}
