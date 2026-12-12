namespace DTC.Utilities
{
    public class Util
    {
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static bool IsValidInt(string text)
        {
            try
            {
                int.Parse(text);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidTime(string txt)
        {
            var parts = txt.Split(':');
            if (parts.Length < 3)
                return false;
            var hoursAreValid = IsIntegerInRange(parts[0], 23);
            var minutesAreValid = IsIntegerInRange(parts[1], 59);
            var secondsAreValid = IsIntegerInRange(parts[2], 59);
            return hoursAreValid && minutesAreValid && secondsAreValid;
        }

        /// <summary>
        /// Returns whether <paramref name="s"/> is an integer from 0 to <paramref name="max"/>.
        /// Allows surrounding spaces, which a partly filled masked text box contains.
        /// </summary>
        private static bool IsIntegerInRange(string s, int max)
        {
            var styles =
                System.Globalization.NumberStyles.AllowLeadingWhite
                | System.Globalization.NumberStyles.AllowTrailingWhite;
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            var isInteger = int.TryParse(s, styles, culture, out var value);
            return isInteger && value <= max;
        }

        public static string DecimalToString(decimal value)
        {
            return value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        }

        internal static string GetAppVersion()
        {
            var version = Application.ProductVersion;
            var parts = version.Split('+');
            if (parts.Length > 0)
            {
                return parts[0];
            }
            return "";
        }

        public static string MakeValidFileName(string name)
        {
            string invalidChars = System.Text.RegularExpressions.Regex.Escape(
                new string(Path.GetInvalidFileNameChars())
            );
            string invalidRegStr = string.Format(@"([{0}]*\.+$)|([{0}]+)", invalidChars);

            return System.Text.RegularExpressions.Regex.Replace(name, invalidRegStr, "");
        }
    }
}
