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

        // v4.0.5: the rule itself lives in TrackAutoPick, shared with
        // Unattended Mode, so both always keep the same tracks.
        private void PickLanguage(string key)
        {
            bool IsMine(MakeMkvService.TrackInfo t) => LangKey(t) == key;

            var keepAudio = TrackAutoPick.ChooseAudio(audioRows.Select(r => r.Track).ToList(), IsMine);
            if (keepAudio is not null)
                foreach (var r in audioRows) r.IsChecked = keepAudio.Contains(r.Track);

            var keepSubs = TrackAutoPick.ChooseSubs(subRows.Select(r => r.Track).ToList(), IsMine);
            foreach (var r in subRows) r.IsChecked = keepSubs.Contains(r.Track);
        }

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