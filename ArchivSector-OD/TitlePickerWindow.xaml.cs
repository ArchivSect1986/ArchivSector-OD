using System.Windows;
using System.Windows.Threading;

namespace ArchivSector_OD
{
    public partial class TitlePickerWindow : Window
    {
        // The titles ticked, longest first (v4.0 beta 4: several, for a disc with
        // more than one film); null if cancelled.
        private readonly TaskCompletionSource<List<MakeMkvService.TitleInfo>?> tcs = new();
        public Task<List<MakeMkvService.TitleInfo>?> ResultTask => tcs.Task;

        private class TitleRow
        {
            public MakeMkvService.TitleInfo Title { get; set; } = null!;
            public string Name { get; set; } = "";
            public string Duration { get; set; } = "";
            public string SizeGb { get; set; } = "";
        }

        // v4.0.5: true when Unattended's countdown ran out and the ticked
        // title was started by itself (no one clicked).
        public bool PickedByCountdown { get; private set; }

        private readonly DispatcherTimer? countdown;
        private int secondsLeft;

        // v4.0.5: is the longest title clearly the movie? Not when it's short
        // (a TV or extras disc), or when other titles are about as long
        // (within 2 minutes) but differ in size: two cuts of the film, or a
        // disc hiding the real film among look-alike playlists. Two or three
        // titles of the same length AND size (within 2%) are copies of the
        // same movie (many 4K discs have one with another opening logo or
        // language), so the first is used. Unattended only starts a title by
        // itself when this says yes. "why" says what it decided, for the log.
        public static bool IsMainTitleClear(List<MakeMkvService.TitleInfo> titles, out string why)
        {
            why = "";
            if (titles.Count == 0) { why = "no titles"; return false; }
            var longest = titles[0];
            if (longest.Seconds < 40 * 60)
            {
                why = $"the longest title is only {FormatDuration(longest.Seconds)}, so this may be a TV or extras disc";
                return false;
            }
            var alike = titles.Where(t => longest.Seconds - t.Seconds < 120).ToList();
            if (alike.Count == 1) return true;

            bool sameSize = longest.SizeBytes > 0
                && alike.All(t => Math.Abs(t.SizeBytes - longest.SizeBytes) <= longest.SizeBytes * 0.02);
            if (alike.Count <= 3 && sameSize)
            {
                why = $"{alike.Count} titles are copies of the same movie (same length and size), so the first is used";
                return true;
            }

            string list = string.Join(", ", alike.Take(5).Select(t =>
                $"{(string.IsNullOrWhiteSpace(t.Name) ? "Title " + (titles.IndexOf(t) + 1) : t.Name.Trim())} ({FormatDuration(t.Seconds)}, {t.SizeBytes / (1024.0 * 1024 * 1024):F2} GB)"));
            why = $"{alike.Count} titles are about {FormatDuration(longest.Seconds)} long but not the same size: {list}"
                + (alike.Count > 5 ? ", …" : "");
            return false;
        }

        // countdownSeconds > 0 (Unattended Mode): the ticked title starts by
        // itself when the time runs out. Any click or key in the window stops
        // the countdown, and then it waits for Extract as usual.
        public TitlePickerWindow(List<MakeMkvService.TitleInfo> titles, int countdownSeconds = 0)
        {
            InitializeComponent();
            // Beta 5: the theme picked in the 🎨 menu, followed while open.
            WpfTheme.Follow(this, WpfTheme.Apply(this));

            // Beta 6: a title MakeMKV gives no name (every title on a DVD) is
            // called "Title 1", "Title 2"... in the list's order, and the first
            // one, the longest, is marked as likely the film, as the text above
            // the list explains. It isn't given the film's own name: on a disc
            // with several long cuts, that could name the wrong one.
            var rows = titles.Select((t, i) => new TitleRow
            {
                Title = t,
                Name = (string.IsNullOrWhiteSpace(t.Name) ? $"Title {i + 1}" : t.Name.Trim())
                       + (i == 0 ? " · likely the film" : ""),
                Duration = FormatDuration(t.Seconds),
                SizeGb = $"{t.SizeBytes / (1024.0 * 1024 * 1024):F2} GB"
            }).ToList();

            TitleList.ItemsSource = rows;
            if (rows.Count > 0) TitleList.SelectedItems.Add(rows[0]);   // the longest, ticked to start with
            UpdateButton();

            if (countdownSeconds > 0 && rows.Count > 0)
            {
                secondsLeft = countdownSeconds;
                countdown = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                countdown.Tick += (_, _) =>
                {
                    secondsLeft--;
                    if (secondsLeft <= 0)
                    {
                        countdown.Stop();
                        PickedByCountdown = true;
                        ExtractButton_Click(this, new RoutedEventArgs());
                        return;
                    }
                    ShowCountdown();
                };
                ShowCountdown();
                CountdownText.Visibility = Visibility.Visible;
                PreviewMouseDown += (_, _) => StopCountdown();
                PreviewKeyDown += (_, _) => StopCountdown();
                Loaded += (_, _) => countdown.Start();
            }
        }

        private string FirstTicked() =>
            TitleList.Items.OfType<TitleRow>().FirstOrDefault(r => TitleList.SelectedItems.Contains(r))?.Name.Replace(" · likely the film", "") ?? "";

        private void ShowCountdown() =>
            CountdownText.Text = $"🤖 Unattended: starting \"{FirstTicked()}\" in {secondsLeft} s. Click anywhere to stop and choose.";

        private void StopCountdown()
        {
            if (countdown is null || !countdown.IsEnabled) return;
            countdown.Stop();
            CountdownText.Text = "Countdown stopped: tick the titles you want and click Extract.";
            CountdownText.Foreground = (System.Windows.Media.Brush)FindResource("Muted");
        }

        private void TitleList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => UpdateButton();

        private void UpdateButton()
        {
            int n = TitleList.SelectedItems.Count;
            ExtractButton.Content = n <= 1 ? "Extract 1 Title" : $"Extract {n} Titles";
            ExtractButton.IsEnabled = n > 0;
        }

        private static string FormatDuration(int totalSeconds)
        {
            var span = TimeSpan.FromSeconds(totalSeconds);
            return span.Hours > 0 ? $"{span.Hours}h {span.Minutes}m" : $"{span.Minutes}m {span.Seconds}s";
        }

        private void ExtractButton_Click(object sender, RoutedEventArgs e)
        {
            // In the list's order (longest first), not the order they were ticked.
            var picked = TitleList.Items.OfType<TitleRow>().Where(r => TitleList.SelectedItems.Contains(r)).Select(r => r.Title).ToList();
            if (picked.Count == 0) return;
            tcs.TrySetResult(picked);
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            tcs.TrySetResult(null);
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            countdown?.Stop();
            tcs.TrySetResult(null);
            base.OnClosed(e);
        }
    }
}