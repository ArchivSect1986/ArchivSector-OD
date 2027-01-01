using System.Linq;
using System.Text.RegularExpressions;

namespace ArchivSector_OD
{
    // v4.0.5: the one rule for "which tracks of a language to keep", used by
    // the track picker's Quick pick buttons and by Unattended Mode, which
    // picks the tracks by itself (Settings -> Batch & drives -> "Tracks to
    // keep") instead of waiting at the track picker with no one there.
    //
    // A language keeps: its HD audio track (TrueHD / Atmos / DTS-HD / DTS:X /
    // LPCM) and its first DTS or Dolby Digital track (plays on anything),
    // its first full subtitle track and its first forced one. Commentary is
    // skipped. No HD track (or no DTS/DD one): its first audio track instead.
    public static class TrackAutoPick
    {
        public class Pick
        {
            public HashSet<string> AudioIds { get; set; } = new();
            public HashSet<string> SubIds { get; set; } = new();
            public string Reason { get; set; } = "";
        }

        // The languages offered in Settings, and the codes MakeMKV may
        // give each one (ISO 639-2 has two codes for some).
        public static readonly (string Name, string[] Codes)[] Languages =
        {
            ("English",    new[] { "eng", "en" }),
            ("French",     new[] { "fre", "fra", "fr" }),
            ("Spanish",    new[] { "spa", "es" }),
            ("German",     new[] { "ger", "deu", "de" }),
            ("Italian",    new[] { "ita", "it" }),
            ("Portuguese", new[] { "por", "pt" }),
            ("Dutch",      new[] { "dut", "nld", "nl" }),
            ("Japanese",   new[] { "jpn", "ja" }),
        };

        // Unattended Mode's choice, from Settings. Every track's ID when
        // it's set to "All tracks", or when the disc has nothing in the
        // chosen language (better too much than a silent movie).
        public static Pick ForUnattended(List<MakeMkvService.TrackInfo> tracks, AppConfig config)
        {
            var audio = tracks.Where(t => t.Type == "Audio").ToList();
            var subs = tracks.Where(t => t.Type == "Subtitles").ToList();
            var all = new Pick
            {
                AudioIds = audio.Select(t => t.StreamId).ToHashSet(),
                SubIds = subs.Select(t => t.StreamId).ToHashSet(),
            };

            if (!string.Equals(config.UnattendedTracks, "language", StringComparison.OrdinalIgnoreCase))
            {
                all.Reason = "set to keep all tracks";
                return all;
            }

            string lang = string.IsNullOrWhiteSpace(config.UnattendedTrackLanguage) ? "English" : config.UnattendedTrackLanguage.Trim();
            var codes = Languages.FirstOrDefault(l => l.Name.Equals(lang, StringComparison.OrdinalIgnoreCase)).Codes ?? Array.Empty<string>();
            bool IsMine(MakeMkvService.TrackInfo t)
            {
                var code = (t.LangCode ?? "").Trim();
                var name = (t.LangName ?? "").Trim();
                return codes.Any(c => c.Equals(code, StringComparison.OrdinalIgnoreCase))
                    || name.Equals(lang, StringComparison.OrdinalIgnoreCase)
                    || name.StartsWith(lang + " ", StringComparison.OrdinalIgnoreCase);
            }

            if (!audio.Concat(subs).Any(IsMine))
            {
                all.Reason = $"no {lang} tracks on this disc, so all tracks were kept";
                return all;
            }

            var pick = new Pick();
            var keepAudio = ChooseAudio(audio, IsMine);
            if (keepAudio is null)
            {
                pick.AudioIds = all.AudioIds;
                pick.Reason = $"{lang}; no {lang} audio on this disc, so all audio was kept";
            }
            else
            {
                pick.AudioIds = keepAudio.Select(t => t.StreamId).ToHashSet();
                pick.Reason = lang;
            }

            if (config.UnattendedKeepSubtitles)
                pick.SubIds = ChooseSubs(subs, IsMine).Select(t => t.StreamId).ToHashSet();
            else
                pick.Reason += ", no subtitles";
            return pick;
        }

        // The audio tracks to keep for a language, or null when it has no
        // audio track of its own (the caller then leaves audio as it is).
        public static List<MakeMkvService.TrackInfo>? ChooseAudio(List<MakeMkvService.TrackInfo> audio, Func<MakeMkvService.TrackInfo, bool> isMine)
        {
            var mine = audio.Where(isMine).ToList();
            if (mine.Count == 0) return null;
            var main = mine.Where(t => !IsCommentary(t)).ToList();
            if (main.Count == 0) main = mine;
            var hd = main.FirstOrDefault(IsHdAudio);
            var core = main.FirstOrDefault(IsDtsOrDolbyDigital);
            var keep = new List<MakeMkvService.TrackInfo>();
            if (hd is not null) keep.Add(hd);
            if (core is not null && !ReferenceEquals(core, hd)) keep.Add(core);
            if (keep.Count == 0) keep.Add(main[0]);
            return keep;
        }

        // A language's first full subtitle track and its first forced one.
        public static List<MakeMkvService.TrackInfo> ChooseSubs(List<MakeMkvService.TrackInfo> subs, Func<MakeMkvService.TrackInfo, bool> isMine)
        {
            var mine = subs.Where(isMine).ToList();
            var keep = new List<MakeMkvService.TrackInfo>();
            var full = mine.FirstOrDefault(t => !IsForced(t));
            var forced = mine.FirstOrDefault(IsForced);
            if (full is not null) keep.Add(full);
            if (forced is not null) keep.Add(forced);
            return keep;
        }

        private static string Describe(MakeMkvService.TrackInfo t) => $"{t.Descriptor} {t.LangName}";

        // Lossless / HD audio: Dolby TrueHD (and Atmos on it), DTS-HD Master
        // Audio or High Resolution, DTS:X, LPCM.
        public static bool IsHdAudio(MakeMkvService.TrackInfo t)
        {
            var d = Describe(t);
            return d.Contains("TrueHD", StringComparison.OrdinalIgnoreCase)
                || d.Contains("Atmos", StringComparison.OrdinalIgnoreCase)
                || d.Contains("DTS-HD", StringComparison.OrdinalIgnoreCase)
                || d.Contains("DTS:X", StringComparison.OrdinalIgnoreCase)
                || d.Contains("LPCM", StringComparison.OrdinalIgnoreCase)
                || d.Contains("Lossless", StringComparison.OrdinalIgnoreCase);
        }

        // The everyday kind that plays on anything: DTS (not DTS-HD / DTS:X)
        // or Dolby Digital (AC3), and Dolby Digital Plus when there's nothing else.
        public static bool IsDtsOrDolbyDigital(MakeMkvService.TrackInfo t)
        {
            if (IsHdAudio(t)) return false;
            var d = Describe(t);
            return d.Contains("DTS", StringComparison.OrdinalIgnoreCase)
                || d.Contains("Dolby Digital", StringComparison.OrdinalIgnoreCase)
                || d.Contains("AC3", StringComparison.OrdinalIgnoreCase)
                || d.Contains("AC-3", StringComparison.OrdinalIgnoreCase)
                || Regex.IsMatch(d, @"\bDD\b");
        }

        public static bool IsCommentary(MakeMkvService.TrackInfo t) =>
            Describe(t).Contains("comment", StringComparison.OrdinalIgnoreCase);

        public static bool IsForced(MakeMkvService.TrackInfo t) =>
            (t.Descriptor ?? "").Contains("forced", StringComparison.OrdinalIgnoreCase)
            || (t.LangName ?? "").Contains("forced", StringComparison.OrdinalIgnoreCase);
    }
}
