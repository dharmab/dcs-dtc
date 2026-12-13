using Microsoft.Extensions.Configuration;

namespace DTC.Utilities
{
    /// <summary>
    /// Reads values from an INI file with the .NET INI configuration provider, so the app reads
    /// dtc.ini the same way on every OS.
    /// https://learn.microsoft.com/dotnet/core/extensions/configuration-providers#ini-configuration-provider
    /// </summary>
    public static class IniFile
    {
        /// <summary>
        /// Returns the value of a key in a section, or an empty string if the file, section, or
        /// key doesn't exist. Section and key names are case-insensitive, and double quotes
        /// around the value are removed. Throws InvalidDataException if the file is not valid
        /// INI, for example if it contains the same key twice or a line without "=".
        /// </summary>
        public static string ReadValue(string path, string section, string key)
        {
            var configuration = new ConfigurationBuilder()
                .AddIniFile(path, optional: true, reloadOnChange: false)
                .Build();
            return configuration[section + ConfigurationPath.KeyDelimiter + key] ?? "";
        }
    }
}
