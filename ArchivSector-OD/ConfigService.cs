using System.IO;
using System.Text.Json;

namespace ArchivSector_OD
{
    // The app's persisted config. Load() fails safe to defaults on
    // any error (missing file, corrupt JSON, permissions) so a broken
    // config file can never prevent the app from starting.
    public class AppConfig
    {
        public string Theme { get; set; } = "console";

        // v4.0: the last everyday (non-seasonal) theme picked. A seasonal
        // theme (Halloween, Canada Day...) is only offered around its date;
        // once that week is over, the app goes back to this one.
        public string RegularTheme { get; set; } = "";

        // v4.0: switch to a seasonal theme by itself when its week starts
        // (on by default; a tick box in the 🎨 menu). Picking an everyday
        // theme during that week means "not this one": it's remembered here
        // as "<theme id>:<year>" so the app doesn't switch again until next year.
        public bool AutoSeasonalTheme { get; set; } = true;
        public List<string> SeasonalDeclined { get; set; } = new();
        public string OutputBaseFolder { get; set; } = "";
        public string MakeMkvPathOverride { get; set; } = "";
        public string RedumperPathOverride { get; set; } = "";
        public string ImgBurnPathOverride { get; set; } = "";
        public string MkvmergePathOverride { get; set; } = "";
        public string SubtitleEditPathOverride { get; set; } = "";   // beta 6: Subtitle Edit, for SRT subtitles from a Movie-Only MKV
        public string LastSeenVersion { get; set; } = "";
        public string LastTab { get; set; } = "bays";   // v4.0.1: the tab the app opens on (bays, burn or fill)   // v4.0.1: the version that last ran, for "What's new" after an update
        public bool KeepSrtFiles { get; set; } = true;   // beta 6: once the SRTs are in the MKV, also keep the .srt files next to it
        public string SrtInMkv { get; set; } = "both";   // beta 6: after Make SRT, the MKV keeps "both" (SRT + the original picture subtitles), "srt" only, or "original" only
        public string RawgApiKey { get; set; } = "";
        public string SteamGridDbApiKey { get; set; } = "";   // beta 6: game box-art fallback when RAWG is down
        public string GameArtSource { get; set; } = "RAWG";   // beta 6: which game art source to try first ("RAWG" or "SteamGridDB"); the other is the fallback
        public string TmdbApiKey { get; set; } = "";

        public bool AutoCategorize { get; set; } = true;
        public bool AutoEject { get; set; } = true;
        public bool ToastNotifications { get; set; } = true;

        // Ported from the Python app's "sound_alerts" (on by default):
        // a system beep when a rip completes successfully.
        public bool SoundAlerts { get; set; } = true;

        // v3.3: which program burned ISOs ("Windows" or "ImgBurn"). No
        // longer read from v4.0 on (BurnWriter replaces it); kept so older
        // settings files load cleanly.
        public string BurnEngine { get; set; } = "";

        // v4.0: which program burns ISOs to blank discs -- "Own"
        // (ArchivSector-OD's own writer), "ImgBurn" or "Windows".
        // Remembered from the burn screens. Empty = not chosen yet: the
        // own writer. A disc the own writer doesn't handle, or a drive it
        // can't open, goes to ImgBurn (or Windows without ImgBurn).
        public string BurnWriter { get; set; } = "";

        // v3.3: move the ISO to the Recycle Bin after a burn that was
        // verified (every byte matched). Off by default.
        public bool DeleteIsoAfterBurn { get; set; } = false;

        // v4.0 beta 4: each drive model's read offset for music CDs, in
        // samples ("ASUS BW-16D1HT" -> 6), set in Read disc. Music read to
        // BIN/CUE (Read disc, Copy disc) is shifted back by it.
        public Dictionary<string, int> ReadOffsets { get; set; } = new();

        // v4.0 beta 4: where the BurnerMAX Payload Tool is (asked the first
        // time the Write panel opens it for an Xbox 360 XGD3 game). Not
        // shipped with the app: it's someone else's program.
        public string BurnerMaxPath { get; set; } = "";

        // v4.0 beta 4: drive models BurnerMAX has raised a DVD+R DL's
        // capacity on (learned when the Write panel sees it raised), so a
        // drive it doesn't work on can point to one it does.
        public List<string> BurnerMaxDrives { get; set; } = new();

        // v3.4: shortcuts the user said "No" to repointing ("<link>|<target>"),
        // so they aren't asked about again.
        public List<string> IgnoredShortcuts { get; set; } = new();

        // Ask GitHub for a newer release each time the app starts, and
        // offer to install it (Settings -> "Check for updates when the
        // app starts").
        public bool CheckForUpdatesOnStartup { get; set; } = true;

        // v4.0 beta 4: the Burn tab's 📜 Live log opens each time the tab is
        // shown (Settings -> "Open the Live log whenever the Burn tab is shown").
        public bool LiveLogOpensWithBurnTab { get; set; } = true;

        public bool AutoFetchMetadataArt { get; set; } = true;
        public bool BatchQueueMode { get; set; } = false;
        public bool MultiDriveBatchSync { get; set; } = false;
        public int MaxConcurrentRips { get; set; } = 1;

        // Header-level toggle, not a Settings preference -- the kind
        // of thing flipped on right before leaving a disc-swapping
        // session unattended, off when back. Persists across restarts
        // like everything else here, but lives in AppShell's header,
        // matching where the Python app puts its own equivalent.
        public bool UnattendedAutoStart { get; set; } = false;

        // v4.0.5: what Unattended Mode keeps when it picks a movie's tracks
        // by itself (Settings -> Batch & drives -> "Tracks to keep"):
        // "language" = one language's tracks, like its Quick pick button
        // in the track picker; "all" = every track. Only used while
        // Unattended is on: otherwise the track picker asks as always.
        public string UnattendedTracks { get; set; } = "language";
        public string UnattendedTrackLanguage { get; set; } = "English";
        public bool UnattendedKeepSubtitles { get; set; } = true;

        // v4.0.5: what Unattended Mode makes of a movie disc, set by the three
        // pills in the header: "Unattended" = "full", a Full Backup as always
        // (a Blu-ray's decrypted ISO, a DVD's raw sector ISO); "Unattended
        // MKV" = "mkv", a Movie-Only MKV of the main movie; "Unattended Both"
        // = "both", the Full Backup and then the MKV. Only one is on at
        // a time; with neither on (UnattendedAutoStart false), nothing starts
        // by itself and the bay's buttons ask as always.
        public string UnattendedMakes { get; set; } = "full";

        // v4.0.5: make the SRT subtitles by itself right after an Unattended
        // Movie-Only MKV (Settings -> Batch & drives), as if 📝 Make SRT had
        // been clicked. Off by default.
        public bool UnattendedMakeSrt { get; set; } = false;
        public string DriveBayStyle { get; set; } = "classic";   // beta 6: drive-bay layout: "classic", "faceplate", or "card"
        public int DriveBayCols { get; set; } = 2;               // columns for the faceplate/card styles (2 or 3)

        public Dictionary<string, string> BayLabels { get; set; } = new();

        public HashSet<string> ConfirmedOmniDriveLetters { get; set; } = new();
    }

    // The TargetFill tab's choices, remembered between runs like
    // TargetFill Pro's own config.json. Kept in their own file
    // (%AppData%\ArchivSector-OD\targetfill.json) so saving them never
    // races with Settings or the drive bays saving config.json.
    public class TargetFillSettings
    {
        public string Media { get; set; } = "Blu-ray BD-25";   // preset label, or "Custom"/"Custom USB"
        public double CustomOpticalGb { get; set; } = 32;
        public double CustomUsbGb { get; set; } = 64;
        public int Placement { get; set; } = 0;        // 0 Dual-Part Split, 1 Single: End, 2 Single: Start
        public int SplitPercent { get; set; } = 50;
        public bool Physical { get; set; } = false;
        public string VolumeLabel { get; set; } = "";
        public bool ExpertMode { get; set; } = false;
        public bool Manifest { get; set; } = true;
        public bool Verifier { get; set; } = true;
        public bool Catalog { get; set; } = true;
        public bool Preflight { get; set; } = true;
        public bool LbaReport { get; set; } = true;
        public bool AutoSpan { get; set; } = false;
        public bool Parity { get; set; } = false;
        public bool Noise { get; set; } = false;
        public bool PadIsoCopy { get; set; } = true;   // v3.3 "Pad an existing ISO": copy (true) or pad the original
        public bool Stealth { get; set; } = false;
        public bool Sound { get; set; } = true;        // "Audio Feedback Cues"
        public bool NewLook { get; set; } = true;      // beta 6 experiment: the new TargetFill screen (false = classic)

        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ArchivSector-OD", "targetfill.json");

        public static TargetFillSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var s = JsonSerializer.Deserialize<TargetFillSettings>(File.ReadAllText(FilePath));
                    if (s is not null) return s;
                }
            }
            catch { /* corrupt -- use defaults */ }
            return new TargetFillSettings();
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { /* best-effort */ }
        }
    }

    public static class ConfigService
    {
        private static string ConfigPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ArchivSector-OD", "config.json");

        public static AppConfig Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    var json = File.ReadAllText(ConfigPath);
                    var cfg = JsonSerializer.Deserialize<AppConfig>(json);
                    if (cfg is not null) return cfg;
                }
            }
            catch
            {
                // Corrupt or unreadable config -- fail safe to defaults
                // rather than block the app from starting.
            }
            return new AppConfig();
        }

        public static void Save(AppConfig config)
        {
            try
            {
                var dir = Path.GetDirectoryName(ConfigPath)!;
                Directory.CreateDirectory(dir);
                var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);
            }
            catch
            {
                // Best-effort -- a failed save shouldn't crash
                // whatever the user was doing when it happened.
            }
        }
    }
}
