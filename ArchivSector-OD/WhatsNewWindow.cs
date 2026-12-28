using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace ArchivSector_OD
{
    // v4.0.1: "What's new" after an update. The first time the app starts
    // on a newer version than it last ran (after a one-click update or a
    // new zip), it shows that version's release notes from GitHub, once.
    // A new install doesn't get it (there's nothing to compare with), and
    // with no internet it still says which version it is, with a link to
    // the notes. Built in code (no XAML file); colours come from the theme.
    //
    // The same window asks "Update now?" when Check for Updates (or the
    // start-up check) finds a newer version, with that version's notes.
    public sealed class WhatsNewWindow : Window
    {
        private static readonly HttpClient Http = CreateClient();

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ArchivSector-OD-WhatsNew");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return client;
        }

        /// <summary>
        /// Shows the window if this is the first start on a newer version.
        /// Called once, a few seconds after the app opens.
        /// </summary>
        public static async Task ShowIfUpdatedAsync()
        {
            try
            {
                var running = UpdateCheckService.CurrentVersion;
                var current = new Version(running.Major, running.Minor, Math.Max(running.Build, 0));
                string currentText = current.ToString(3);

                var config = ConfigService.Load();
                string last = config.LastSeenVersion ?? "";
                bool show;
                if (last.Length == 0)
                    show = UsedBefore();        // first start with this feature: show it to people who already had the app
                else if (Version.TryParse(last, out var lastVersion))
                    show = current > new Version(lastVersion.Major, lastVersion.Minor, Math.Max(lastVersion.Build, 0));
                else
                    show = false;

                if (last != currentText)
                {
                    var fresh = ConfigService.Load();
                    fresh.LastSeenVersion = currentText;
                    ConfigService.Save(fresh);
                }
                if (!show) return;

                string tag = "v" + currentText;
                var (notes, url) = await FetchNotesAsync(tag);
                Application.Current?.Dispatcher.Invoke(() =>
                {
                    var w = new WhatsNewWindow(
                        $"🎉 Updated to v{UpdateCheckService.CurrentVersionDisplay}",
                        notes is null
                            ? "The release notes couldn't be loaded just now (no internet?). They're on GitHub:"
                            : "Here's what's new in this version.",
                        notes, url, offerUpdate: false);
                    var owner = Application.Current.MainWindow;
                    if (owner is not null && owner.IsVisible) w.Owner = owner;
                    w.Show();
                });
            }
            catch { /* never in the way of starting the app */ }
        }

        // True when the app had already been used on this PC before this
        // start: its settings file is older than this run.
        private static bool UsedBefore()
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                           "ArchivSector-OD", "config.json");
                if (!File.Exists(path)) return false;
                var started = Process.GetCurrentProcess().StartTime;
                return File.GetCreationTime(path) < started.AddMinutes(-1);
            }
            catch { return false; }
        }

        /// <summary>
        /// Shows a newer version's notes and asks whether to update now.
        /// True when Update now was clicked. Opened with Show(), like every
        /// other window in the app, and waited for here.
        /// </summary>
        public static Task<bool> AskToUpdateAsync(UpdateCheckService.UpdateResult result, Window? owner)
        {
            string? notes = string.IsNullOrWhiteSpace(result.Notes) ? null : result.Notes;
            string url = string.IsNullOrWhiteSpace(result.ReleaseUrl)
                ? $"https://github.com/{UpdateCheckService.GitHubRepo}/releases/latest"
                : result.ReleaseUrl;
            var w = new WhatsNewWindow(
                $"⬆ v{result.LatestVersion} is available",
                $"You have v{UpdateCheckService.CurrentVersionDisplay}. Update now? The app will close, install the new " +
                "version and reopen by itself. Your settings, history and artwork are kept. " +
                "(You can turn off the start-up check in Settings.)" +
                (notes is null ? "" : "\n\nWhat's new:"),
                notes, url, offerUpdate: true);
            if (owner is not null && owner.IsVisible) w.Owner = owner;
            else w.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            w.Show();
            w.Activate();
            return w.answer.Task;
        }

        // Update now (true) or Not now / closed (false), in update mode.
        private readonly TaskCompletionSource<bool> answer = new();

        private static async Task<(string? Notes, string Url)> FetchNotesAsync(string tag)
        {
            string url = $"https://github.com/{UpdateCheckService.GitHubRepo}/releases/tag/{tag}";
            try
            {
                using var resp = await Http.GetAsync($"https://api.github.com/repos/{UpdateCheckService.GitHubRepo}/releases/tags/{tag}");
                if (!resp.IsSuccessStatusCode) return (null, url);
                using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
                var root = doc.RootElement;
                if (root.TryGetProperty("html_url", out var u) && u.GetString() is { Length: > 0 } html) url = html;
                string? body = root.TryGetProperty("body", out var b) ? b.GetString() : null;
                return (string.IsNullOrWhiteSpace(body) ? null : body, url);
            }
            catch { return (null, url); }
        }

        private WhatsNewWindow(string heading, string subtitle, string? notes, string url, bool offerUpdate)
        {
            Title = offerUpdate ? "ArchivSector-OD - Update available" : "ArchivSector-OD - What's new";
            Closed += (_, _) => answer.TrySetResult(false);
            Width = 640; Height = 600; MinWidth = 420; MinHeight = 300;
            string shownTheme = WpfTheme.Apply(this);
            SetResourceReference(BackgroundProperty, "Bg");
            SetResourceReference(ForegroundProperty, "Text");
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            try
            {
                var icon = Application.Current?.MainWindow?.Icon;
                if (icon is not null) Icon = icon;
            }
            catch { }

            var root = new DockPanel { Margin = new Thickness(20, 16, 20, 16) };

            var head = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            var title = new TextBlock { Text = heading, FontSize = 22, FontWeight = FontWeights.SemiBold };
            title.SetResourceReference(TextBlock.ForegroundProperty, "Text");
            var sub = new TextBlock
            {
                Text = subtitle,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0)
            };
            sub.SetResourceReference(TextBlock.ForegroundProperty, "TextSec");
            head.Children.Add(title);
            head.Children.Add(sub);
            DockPanel.SetDock(head, Dock.Top);
            root.Children.Add(head);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 12, 0, 0) };
            var full = new Button { Content = "📄 Full release notes", Margin = new Thickness(0, 0, 8, 0) };
            full.Click += (_, _) =>
            {
                try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
            };
            buttons.Children.Add(full);
            if (offerUpdate)
            {
                var later = new Button { Content = "Not now", MinWidth = 90, IsCancel = true, Margin = new Thickness(0, 0, 8, 0) };
                later.Click += (_, _) => Close();
                var update = new Button { Content = "⬆ Update now", MinWidth = 110, IsDefault = true };
                update.SetResourceReference(StyleProperty, "AccentButton");
                update.Click += (_, _) => { answer.TrySetResult(true); Close(); };
                buttons.Children.Add(later);
                buttons.Children.Add(update);
            }
            else
            {
                var ok = new Button { Content = "OK", MinWidth = 90, IsDefault = true, IsCancel = true };
                ok.SetResourceReference(StyleProperty, "AccentButton");
                ok.Click += (_, _) => Close();
                buttons.Children.Add(ok);
            }
            DockPanel.SetDock(buttons, Dock.Bottom);
            root.Children.Add(buttons);

            var panel = new StackPanel();
            if (notes is not null) AddNotes(panel, notes);
            var box = new Border { BorderThickness = new Thickness(1), Padding = new Thickness(14, 10, 14, 10) };
            box.SetResourceReference(Border.BackgroundProperty, "Panel");
            box.SetResourceReference(Border.BorderBrushProperty, "Edge");
            box.SetResourceReference(Border.CornerRadiusProperty, "Radius");
            box.Child = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            if (notes is not null) root.Children.Add(box);
            else
            {
                // No notes to show: a small window with just the message and
                // the buttons (otherwise the buttons stretch to fill it).
                root.LastChildFill = false;
                SizeToContent = SizeToContent.Height;
                MinHeight = 0;
            }

            Content = root;
            WpfTheme.Follow(this, shownTheme);   // a theme picked while it's open is followed
        }

        // The release notes are written in GitHub's Markdown. Headings,
        // list items and plain lines are shown; the ** and ` marks are
        // dropped and links show their text.
        private void AddNotes(StackPanel panel, string markdown)
        {
            foreach (var raw in markdown.Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.TrimEnd();
                if (line.Trim().Length == 0 || line.Trim() == "---") continue;

                bool heading = false, bullet = false;
                int indent = 0;
                var m = Regex.Match(line, @"^\s*#{1,6}\s+(.*)$");
                if (m.Success) { heading = true; line = m.Groups[1].Value; }
                else
                {
                    var b = Regex.Match(line, @"^(\s*)[\*\-]\s+(.*)$");
                    if (b.Success) { bullet = true; indent = b.Groups[1].Value.Length >= 2 ? 1 : 0; line = b.Groups[2].Value; }
                }
                line = Regex.Replace(line, @"\[([^\]]+)\]\(([^)]+)\)", "$1");   // [text](link) -> text
                line = line.Replace("**", "").Replace("`", "");

                var tb = new TextBlock { TextWrapping = TextWrapping.Wrap };
                if (heading)
                {
                    tb.Text = line;
                    tb.FontWeight = FontWeights.SemiBold;
                    tb.FontSize = 15;
                    tb.Margin = new Thickness(0, panel.Children.Count == 0 ? 0 : 12, 0, 4);
                    tb.SetResourceReference(TextBlock.ForegroundProperty, "Text");
                }
                else if (bullet)
                {
                    tb.Text = "•  " + line;
                    tb.Margin = new Thickness(8 + indent * 16, 2, 0, 2);
                    tb.SetResourceReference(TextBlock.ForegroundProperty, "TextSec");
                }
                else
                {
                    tb.Text = line;
                    tb.Margin = new Thickness(0, 4, 0, 4);
                    tb.SetResourceReference(TextBlock.ForegroundProperty, "TextSec");
                }
                panel.Children.Add(tb);
            }
        }
    }
}
