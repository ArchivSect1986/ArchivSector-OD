using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ArchivSector_OD
{
    public partial class TrackPickerWindow : Window
    {
        public class TrackSelectionResult
        {
            public HashSet<string> ChosenAudioIds { get; set; } = new();
            public HashSet<string> ChosenSubIds { get; set; } = new();
            public string ChosenOutputName { get; set; } = "";
        }

        private readonly TaskCompletionSource<TrackSelectionResult?> tcs = new();
        public Task<TrackSelectionResult?> ResultTask => tcs.Task;

        private readonly string suggestedName;

        // v4.0.5: tells its checkbox when a quick-pick button changes it.
        private class TrackRow : INotifyPropertyChanged
        {
            public MakeMkvService.TrackInfo Track { get; set; } = null!;
            public string DisplayText { get; set; } = "";
            private bool isChecked = true;
            public bool IsChecked
            {
                get => isChecked;
                set { if (isChecked == value) return; isChecked = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked))); }
            }
            public event PropertyChangedEventHandler? PropertyChanged;
        }

        private List<TrackRow> audioRows = new();
        private List<TrackRow> subRows = new();

        public TrackPickerWindow(List<MakeMkvService.TrackInfo> tracks, string suggestedName)
        {
            InitializeComponent();
            // Beta 5: the theme picked in the 🎨 menu, followed while open.
            WpfTheme.Follow(this, WpfTheme.Apply(this));
            this.suggestedName = suggestedName;
            OutputNameBox.Text = suggestedName;

            audioRows = tracks.Where(t => t.Type == "Audio")
                .Select(t => new TrackRow { Track = t, DisplayText = BuildDisplay(t), IsChecked = true })
                .ToList();
            subRows = tracks.Where(t => t.Type == "Subtitles")
                .Select(t => new TrackRow { Track = t, DisplayText = BuildDisplay(t), IsChecked = true })
                .ToList();

            AudioList.ItemsSource = audioRows;
            SubList.ItemsSource = subRows;

            NoAudioText.Visibility = audioRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            NoSubText.Visibility = subRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            BuildQuickPick();
        }

        // v4.0.5: a button for each language on the disc (English first, then
        // the ones with the most tracks), plus All and No subtitles. A language
        // keeps: its best HD audio track (TrueHD / Atmos / DTS-HD / LPCM) and
        // its first DTS or Dolby Digital track (plays on anything), its first
        // full subtitle track and its first forced one (MakeMKV names those
        // "forced only"). Commentary tracks are skipped. When the disc has no
        // HD track (or no DTS/DD one), the first audio track of that language
        // is kept instead. If it has no audio track of its own (subtitles
        // only), the audio choice is left as it is, so the movie never ends up
        // silent.
        private void BuildQuickPick()
        {
            var langs = audioRows.Concat(subRows)
                .GroupBy(r => LangKey(r.Track))
                .Where(g => g.Key.Length > 0)
                .Select(g => new { Key = g.Key, Name = LangLabel(g.First().Track), Count = g.Count() })
                .OrderByDescending(l => l.Key is "eng" or "english")
                .ThenByDescending(l => l.Count)
                .ThenBy(l => l.Name)
                .ToList();

            if (audioRows.Count + subRows.Count == 0 || langs.Count == 0)
            {
                QuickPanel.Visibility = Visibility.Collapsed;
                return;
            }

            foreach (var l in langs)
            {
                var key = l.Key;
                var b = QuickButton($"{l.Name} ({l.Count})");
                b.ToolTip = $"Keep the {l.Name} HD audio and a {l.Name} DTS or Dolby Digital track, plus one {l.Name} subtitle track and its forced one (if the disc has them)";
                b.Click += (_, _) => PickLanguage(key);
                QuickPanel.Children.Add(b);
            }
            var all = QuickButton("All");
            all.ToolTip = "Keep every track";
            all.Click += (_, _) => { foreach (var r in audioRows.Concat(subRows)) r.IsChecked = true; };
            QuickPanel.Children.Add(all);

            var none = QuickButton("No subtitles");
            none.ToolTip = "Untick every subtitle track (audio stays as it is)";
            none.Click += (_, _) => { foreach (var r in subRows) r.IsChecked = false; };
            QuickPanel.Children.Add(none);
        }

        private static Button QuickButton(string text) => new Button
        {
            Content = text,
            Padding = new Thickness(10, 3, 10, 3),
            Margin = new Thickness(0, 0, 6, 6),
            MinWidth = 60,
        };

        private void PickLanguage(string key)
        {
            var myAudio = audioRows.Where(r => LangKey(r.Track) == key).ToList();
            if (myAudio.Count > 0)
            {
                var main = myAudio.Where(r => !IsCommentary(r.Track)).ToList();
                if (main.Count == 0) main = myAudio;
                var hd = main.FirstOrDefault(r => IsHdAudio(r.Track));
                var core = main.FirstOrDefault(r => IsDtsOrDolbyDigital(r.Track));
                var keep = new List<TrackRow>();
                if (hd is not null) keep.Add(hd);
                if (core is not null && !ReferenceEquals(core, hd)) keep.Add(core);
                if (keep.Count == 0) keep.Add(main[0]);
                foreach (var r in audioRows) r.IsChecked = keep.Contains(r);
            }

            var mine = subRows.Where(r => LangKey(r.Track) == key).ToList();
            var full = mine.FirstOrDefault(r => !IsForced(r.Track));
            var forced = mine.FirstOrDefault(r => IsForced(r.Track));
            foreach (var r in subRows) r.IsChecked = ReferenceEquals(r, full) || ReferenceEquals(r, forced);
        }

        private static string Describe(MakeMkvService.TrackInfo t) => $"{t.Descriptor} {t.LangName}";

        // Lossless / HD audio: Dolby TrueHD (and Atmos on it), DTS-HD Master
        // Audio or High Resolution, DTS:X, LPCM.
        private static bool IsHdAudio(MakeMkvService.TrackInfo t)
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
        private static bool IsDtsOrDolbyDigital(MakeMkvService.TrackInfo t)
        {
            if (IsHdAudio(t)) return false;
            var d = Describe(t);
            return d.Contains("DTS", StringComparison.OrdinalIgnoreCase)
                || d.Contains("Dolby Digital", StringComparison.OrdinalIgnoreCase)
                || d.Contains("AC3", StringComparison.OrdinalIgnoreCase)
                || d.Contains("AC-3", StringComparison.OrdinalIgnoreCase)
                || System.Text.RegularExpressions.Regex.IsMatch(d, @"\bDD\b");
        }

        private static bool IsCommentary(MakeMkvService.TrackInfo t) =>
            Describe(t).Contains("comment", StringComparison.OrdinalIgnoreCase);

        private static bool IsForced(MakeMkvService.TrackInfo t) =>
            (t.Descriptor ?? "").Contains("forced", StringComparison.OrdinalIgnoreCase)
            || (t.LangName ?? "").Contains("forced", StringComparison.OrdinalIgnoreCase);

        private static string LangKey(MakeMkvService.TrackInfo t)
        {
            var k = !string.IsNullOrWhiteSpace(t.LangCode) ? t.LangCode : t.LangName;
            return (k ?? "").Trim().ToLowerInvariant();
        }

        private static string LangLabel(MakeMkvService.TrackInfo t)
        {
            if (!string.IsNullOrWhiteSpace(t.LangName)) return t.LangName.Trim();
            return string.IsNullOrWhiteSpace(t.LangCode) ? "Unknown" : t.LangCode.Trim();
        }

        private static string BuildDisplay(MakeMkvService.TrackInfo t)
        {
            if (!string.IsNullOrWhiteSpace(t.Descriptor)) return t.Descriptor;
            if (!string.IsNullOrWhiteSpace(t.LangName)) return t.LangName;
            if (!string.IsNullOrWhiteSpace(t.LangCode)) return t.LangCode;
            return "Unknown language";
        }

        private void ExtractButton_Click(object sender, RoutedEventArgs e)
        {
            var chosenName = FileNamingService.SanitizeFilename(
                string.IsNullOrWhiteSpace(OutputNameBox.Text) ? suggestedName : OutputNameBox.Text.Trim());

            var result = new TrackSelectionResult
            {
                ChosenAudioIds = audioRows.Where(r => r.IsChecked).Select(r => r.Track.StreamId).ToHashSet(),
                ChosenSubIds = subRows.Where(r => r.IsChecked).Select(r => r.Track.StreamId).ToHashSet(),
                ChosenOutputName = chosenName,
            };
            tcs.TrySetResult(result);
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            tcs.TrySetResult(null);
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            tcs.TrySetResult(null);
            base.OnClosed(e);
        }
    }
}