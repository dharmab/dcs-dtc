namespace DTC.Utilities
{
    /// <summary>
    /// The app's settings, read from and saved to dtc-settings.json in a storage folder. Each
    /// setter saves the file.
    /// </summary>
    public class Settings
    {
        private readonly FileStorage storage;

        public Settings(FileStorage storage)
        {
            this.storage = storage;
        }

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
            public int HarrierCommandDelayMs;
            public int ChinookCommandDelayMs;
            public int TomcatCommandDelayMs;
            public int BlackSharkCommandDelayMs;
            public int KiowaCommandDelayMs;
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

        // The field is volatile, so that a thread that reads it outside the lock in LoadSettings
        // sees the settings only after they are fully read.
        private volatile SettingsData? currentSettings;

        public bool LuaInstallStable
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

        public bool LuaInstallOpenBeta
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

        public string? LuaInstallFolderStable
        {
            get { return Current.LuaInstallFolderStable; }
            set
            {
                Current.LuaInstallFolderStable = value;
                SaveSettings();
            }
        }

        public string? LuaInstallFolderOpenBeta
        {
            get { return Current.LuaInstallFolderOpenBeta; }
            set
            {
                Current.LuaInstallFolderOpenBeta = value;
                SaveSettings();
            }
        }

        public bool AlwaysOnTop
        {
            get { return Current.AlwaysOnTop; }
            set
            {
                Current.AlwaysOnTop = value;
                SaveSettings();
            }
        }

        public bool SkipDCSInstallCheck
        {
            get { return Current.SkipDCSInstallCheck; }
            set
            {
                Current.SkipDCSInstallCheck = value;
                SaveSettings();
            }
        }

        public int TCPSendPort
        {
            get { return Current.TCPSendPort; }
            set
            {
                Current.TCPSendPort = value;
                SaveSettings();
            }
        }

        public int UDPReceivePort
        {
            get { return Current.UDPReceivePort; }
            set
            {
                Current.UDPReceivePort = value;
                SaveSettings();
            }
        }

        public int StrikeEagleCommandDelayMs
        {
            get { return Current.StrikeEagleCommandDelayMs; }
            set
            {
                Current.StrikeEagleCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int ViperCommandDelayMs
        {
            get { return Current.ViperCommandDelayMs; }
            set
            {
                Current.ViperCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int ApacheCommandDelayMs
        {
            get { return Current.ApacheCommandDelayMs; }
            set
            {
                Current.ApacheCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int HornetCommandDelayMs
        {
            get { return Current.HornetCommandDelayMs; }
            set
            {
                Current.HornetCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int C130CommandDelayMs
        {
            get { return Current.C130CommandDelayMs; }
            set
            {
                Current.C130CommandDelayMs = value;
                SaveSettings();
            }
        }

        public int A10CommandDelayMs
        {
            get { return Current.A10CommandDelayMs; }
            set
            {
                Current.A10CommandDelayMs = value;
                SaveSettings();
            }
        }

        public int HarrierCommandDelayMs
        {
            get { return Current.HarrierCommandDelayMs; }
            set
            {
                Current.HarrierCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int ChinookCommandDelayMs
        {
            get { return Current.ChinookCommandDelayMs; }
            set
            {
                Current.ChinookCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int TomcatCommandDelayMs
        {
            get { return Current.TomcatCommandDelayMs; }
            set
            {
                Current.TomcatCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int BlackSharkCommandDelayMs
        {
            get { return Current.BlackSharkCommandDelayMs; }
            set
            {
                Current.BlackSharkCommandDelayMs = value;
                SaveSettings();
            }
        }

        public int KiowaCommandDelayMs
        {
            get { return Current.KiowaCommandDelayMs; }
            set
            {
                Current.KiowaCommandDelayMs = value;
                SaveSettings();
            }
        }

        public string? CaptureDialogShortcut
        {
            get { return Current.CaptureDialogShortcut; }
            set
            {
                Current.CaptureDialogShortcut = value;
                SaveSettings();
            }
        }

        public string? KneeboardDialogShortcut
        {
            get { return Current.KneeboardDialogShortcut; }
            set
            {
                Current.KneeboardDialogShortcut = value;
                SaveSettings();
            }
        }

        public int MainWindowX
        {
            get { return Current.MainWindowX; }
            set
            {
                Current.MainWindowX = value;
                SaveSettings();
            }
        }

        public int MainWindowY
        {
            get { return Current.MainWindowY; }
            set
            {
                Current.MainWindowY = value;
                SaveSettings();
            }
        }

        private void SaveSettings()
        {
            var json = Json.Serialize(Current);
            storage.PersistSettingsFile(json);
        }

        // An upload started from the cockpit reads settings on the UDP receive thread, not the UI
        // thread. Without the lock, two threads that load the settings first can both copy the
        // default settings file, and the second copy throws.
        private readonly object loadLock = new();

        /// <summary>
        /// Returns the settings, and reads them from the settings file on first use. Both the
        /// getters and the setters use it, so a setter that runs first does not find null.
        /// </summary>
        private SettingsData Current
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

        private SettingsData ReadSettings()
        {
            var json = storage.LoadSettingsFile();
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
            if (obj.HarrierCommandDelayMs < 150)
            {
                obj.HarrierCommandDelayMs = 150;
            }
            if (obj.ChinookCommandDelayMs < 150)
            {
                obj.ChinookCommandDelayMs = 150;
            }
            if (obj.TomcatCommandDelayMs < 150)
            {
                obj.TomcatCommandDelayMs = 150;
            }
            if (obj.BlackSharkCommandDelayMs < 150)
            {
                obj.BlackSharkCommandDelayMs = 150;
            }
            if (obj.KiowaCommandDelayMs < 150)
            {
                obj.KiowaCommandDelayMs = 150;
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
