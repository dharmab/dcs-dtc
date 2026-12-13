namespace DTC.Utilities
{
    public static class Settings
    {
        private class SettingsData
        {
            public int TCPSendPort;
            public int UDPReceivePort;
            public int StrikeEagleCommandDelayMs;
            public int HornetCommandDelayMs;
            public int C130CommandDelayMs;
            public int A10CommandDelayMs;
            public int ViperCommandDelayMs;
            public int ApacheCommandDelayMs;
            public bool AlwaysOnTop;
            public bool SkipDCSInstallCheck;
            public string? LuaInstallFolderStable;
            public string? LuaInstallStable;
            public string? LuaInstallFolderOpenBeta;
            public string? LuaInstallOpenBeta;
            public string? CaptureDialogShortcut;
            public string? KneeboardDialogShortcut;
            public int MainWindowX;
            public int MainWindowY;
        }

        // volatile, so that a thread that reads it outside the lock in LoadSettings sees the
        // settings only after they are fully read.
        private static volatile SettingsData? currentSettings;

        public static bool LuaInstallStable
        {
            get
            {
                if (string.IsNullOrEmpty(Current.LuaInstallStable))
                {
                    return true;
                }

                return bool.Parse(Current.LuaInstallStable);
            }
            set
            {
                Current.LuaInstallStable = value.ToString();
                SaveSettings();
            }
        }

        public static bool LuaInstallOpenBeta
        {
            get
            {
                if (string.IsNullOrEmpty(Current.LuaInstallOpenBeta))
                {
                    return true;
                }

                return bool.Parse(Current.LuaInstallOpenBeta);
            }
            set
            {
                Current.LuaInstallOpenBeta = value.ToString();
                SaveSettings();
            }
        }

        public static string? LuaInstallFolderStable
        {
            get { return Current.LuaInstallFolderStable; }
            set
            {
                Current.LuaInstallFolderStable = value;
                SaveSettings();
            }
        }

        public static string? LuaInstallFolderOpenBeta
        {
            get { return Current.LuaInstallFolderOpenBeta; }
            set
            {
                Current.LuaInstallFolderOpenBeta = value;
                SaveSettings();
            }
        }

        public static bool AlwaysOnTop
        {
            get { return Current.AlwaysOnTop; }
            set
            {
                Current.AlwaysOnTop = value;
                SaveSettings();
            }
        }

        public static bool SkipDCSInstallCheck
        {
            get { return Current.SkipDCSInstallCheck; }
            set
            {
                Current.SkipDCSInstallCheck = value;
                SaveSettings();
            }
        }

        public static int TCPSendPort
        {
            get { return Current.TCPSendPort; }
            set
            {
                Current.TCPSendPort = value;
                SaveSettings();
            }
        }

        public static int UDPReceivePort
        {
            get { return Current.UDPReceivePort; }
            set
            {
                Current.UDPReceivePort = value;
                SaveSettings();
            }
        }

        public static int StrikeEagleCommandDelayMs
        {
            get { return Current.StrikeEagleCommandDelayMs; }
            set
            {
                Current.StrikeEagleCommandDelayMs = value;
                SaveSettings();
            }
        }

        public static int ViperCommandDelayMs
        {
            get { return Current.ViperCommandDelayMs; }
            set
            {
                Current.ViperCommandDelayMs = value;
                SaveSettings();
            }
        }

        public static int ApacheCommandDelayMs
        {
            get { return Current.ApacheCommandDelayMs; }
            set
            {
                Current.ApacheCommandDelayMs = value;
                SaveSettings();
            }
        }

        public static int HornetCommandDelayMs
        {
            get { return Current.HornetCommandDelayMs; }
            set
            {
                Current.HornetCommandDelayMs = value;
                SaveSettings();
            }
        }

        public static int C130CommandDelayMs
        {
            get { return Current.C130CommandDelayMs; }
            set
            {
                Current.C130CommandDelayMs = value;
                SaveSettings();
            }
        }

        public static int A10CommandDelayMs
        {
            get { return Current.A10CommandDelayMs; }
            set
            {
                Current.A10CommandDelayMs = value;
                SaveSettings();
            }
        }

        public static string? CaptureDialogShortcut
        {
            get { return Current.CaptureDialogShortcut; }
            set
            {
                Current.CaptureDialogShortcut = value;
                SaveSettings();
            }
        }

        public static string? KneeboardDialogShortcut
        {
            get { return Current.KneeboardDialogShortcut; }
            set
            {
                Current.KneeboardDialogShortcut = value;
                SaveSettings();
            }
        }

        public static int MainWindowX
        {
            get { return Current.MainWindowX; }
            set
            {
                Current.MainWindowX = value;
                SaveSettings();
            }
        }

        public static int MainWindowY
        {
            get { return Current.MainWindowY; }
            set
            {
                Current.MainWindowY = value;
                SaveSettings();
            }
        }

        private static void SaveSettings()
        {
            var json = Json.Serialize(Current);
            FileStorage.PersistSettingsFile(json);
        }

        // The named pipe import reads settings from another thread than the UI. Without the
        // lock, two threads that load settings first can both copy the default settings file,
        // and the second copy throws.
        private static readonly object loadLock = new();

        /// <summary>
        /// Returns the settings, and reads them from the settings file on first use. Both the
        /// getters and the setters use it, so a setter that runs first does not find null.
        /// </summary>
        private static SettingsData Current
        {
            get
            {
                var settings = currentSettings;
                if (settings != null)
                {
                    return settings;
                }

                lock (loadLock)
                {
                    settings = currentSettings;
                    if (settings != null)
                    {
                        return settings;
                    }

                    settings = ReadSettings();
                    currentSettings = settings;
                    SaveSettings();
                    return settings;
                }
            }
        }

        private static SettingsData ReadSettings()
        {
            var json = FileStorage.LoadSettingsFile();
            SettingsData? obj = null;
            try
            {
                obj = Json.Deserialize<SettingsData>(json);
            }
            catch { }

            if (obj == null)
            {
                obj = new SettingsData();
            }

            if (obj.TCPSendPort == 0)
            {
                obj.TCPSendPort = 43001;
            }
            if (obj.UDPReceivePort == 0)
            {
                obj.UDPReceivePort = 43000;
            }
            if (obj.StrikeEagleCommandDelayMs < 70)
            {
                obj.StrikeEagleCommandDelayMs = 70;
            }
            if (obj.ViperCommandDelayMs < 220)
            {
                obj.ViperCommandDelayMs = 220;
            }
            if (obj.ApacheCommandDelayMs < 100)
            {
                obj.ApacheCommandDelayMs = 100;
            }
            if (obj.HornetCommandDelayMs < 220)
            {
                obj.HornetCommandDelayMs = 220;
            }
            if (obj.C130CommandDelayMs < 150)
            {
                obj.C130CommandDelayMs = 150;
            }
            if (obj.A10CommandDelayMs < 150)
            {
                obj.A10CommandDelayMs = 150;
            }
            if (obj.CaptureDialogShortcut == null)
            {
                obj.CaptureDialogShortcut = "Ctrl+Shift+d";
            }
            if (obj.KneeboardDialogShortcut == null)
            {
                obj.KneeboardDialogShortcut = "Ctrl+Shift+k";
            }

            return obj;
        }
    }
}
