using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.AspNetCore.Components.WebView.Wpf;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Web.WebView2.Core;

namespace ArchivSector_OD
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            // v4.0 beta 4: no white flash at start-up. Before the page loads,
            // the window and the web view show the saved theme's own
            // background colour instead of WebView2's default white.
            // Beta 5 (.NET 10): the BlazorWebView now uses WebView2's
            // composition control, which can show one white frame before its
            // first picture. So WebView2 is also told the colour through its
            // environment setting (read when it starts), and the web view
            // stays see-through, showing the window's theme colour, until
            // the page has loaded.
            var bg = StartBackground();
            try { Environment.SetEnvironmentVariable("WEBVIEW2_DEFAULT_BACKGROUND_COLOR", $"FF{bg.R:X2}{bg.G:X2}{bg.B:X2}"); }
            catch { /* cosmetic */ }

            InitializeComponent();
            // v4.0.1: opens where it was last closed (the TargetFill window
            // from the right-click menu remembers its own spot).
            WindowPlacement.Remember(this, TargetFillService.StartupFolder() is null ? "Main" : "TargetFill");
            StartTaskbarProgress();

            Background = new System.Windows.Media.SolidColorBrush(bg);
            StateChanged += (_, _) => OnWindowStateChanged();
            blazorWebView.Opacity = 0;
            void ShowPage() { if (blazorWebView.Opacity < 1) blazorWebView.Opacity = 1; }
            // In case the page never says it has loaded: show it anyway.
            var showAnyway = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
            showAnyway.Tick += (_, _) => { showAnyway.Stop(); ShowPage(); };
            showAnyway.Start();
            blazorWebView.BlazorWebViewInitializing += (_, _) =>
            {
                try { blazorWebView.WebView.DefaultBackgroundColor = System.Drawing.Color.FromArgb(255, bg.R, bg.G, bg.B); }
                catch { /* cosmetic */ }
            };

            // Eager config-folder creation, matching the Python app's own
            // startup behavior: it creates %AppData%\ArchivSector-OD up
            // front and shows a visible error if that fails, instead of
            // only discovering a permissions problem silently the first
            // time Settings tries to save.
            try
            {
                var configDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ArchivSector-OD");
                Directory.CreateDirectory(configDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"ArchivSector-OD could not create its configuration folder:\n\n{ex.Message}\n\n" +
                    "Settings, History, and cached artwork may not save correctly. " +
                    "Check that you have write access to your AppData folder.",
                    "ArchivSector-OD — Startup Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }

            var services = new ServiceCollection();
            services.AddWpfBlazorWebView();

            // v3.3: errors inside a screen go to crash.log (CrashWatch.cs).
            services.AddSingleton<ILoggerFactory>(new CrashLoggerFactory());
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));

            // v3.3: if the screen's browser view (WebView2) crashes or is
            // killed, record why.
            blazorWebView.BlazorWebViewInitialized += (_, e) =>
            {
                try
                {
                    e.WebView.CoreWebView2.ProcessFailed += (_, f) =>
                        CrashWatch.ScreenProcessFailed(f.ProcessFailedKind.ToString(), f.Reason.ToString(), f.ExitCode, f.ProcessDescription);
                }
                catch { }
                // v4.0 beta 4: files dropped from Explorer onto a drop zone
                // (index.html sends them with postMessageWithAdditionalObjects).
                try { e.WebView.CoreWebView2.WebMessageReceived += OnWebMessage; }
                catch { }
                // Beta 6: kept for the window's own drag and drop (below).
                try { pageCore = e.WebView.CoreWebView2; }
                catch { }
                // Beta 5: the page has loaded, so the web view can be seen.
                try { e.WebView.CoreWebView2.NavigationCompleted += (_, _) => Dispatcher.BeginInvoke(new Action(ShowPage)); }
                catch { ShowPage(); }
            };
#if DEBUG
            services.AddBlazorWebViewDeveloperTools();
#endif
            blazorWebView.Services = services.BuildServiceProvider();

            // Beta 6: drag and drop from Explorer. Since .NET 10 the page is
            // drawn by WebView2's composition control, which doesn't receive
            // Explorer's drops by itself, so the burn queue's "drop them here"
            // stopped working in Beta 5. The window takes the drop instead,
            // asks the page which drop zone is under the pointer, and hands
            // the files to it (FileDrop), as the page did before.
            AllowDrop = true;
            PreviewDragEnter += OnWindowDragOver;
            PreviewDragOver += OnWindowDragOver;
            PreviewDragLeave += (_, _) => _ = DropZoneAtAsync(new Point(-1, -1), highlight: true);
            PreviewDrop += OnWindowDrop;
        }

        // ---- Drag and drop (beta 6) ----

        private CoreWebView2? pageCore;
        private DateTime lastDragMark;

        private static string[]? DroppedFiles(DragEventArgs e)
        {
            try { return e.Data.GetDataPresent(DataFormats.FileDrop) ? e.Data.GetData(DataFormats.FileDrop) as string[] : null; }
            catch { return null; }
        }

        private void OnWindowDragOver(object sender, DragEventArgs e)
        {
            if (DroppedFiles(e) is not { Length: > 0 }) return;
            // Copy is shown everywhere; a drop outside a drop zone is ignored.
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
            // Highlight the zone under the pointer, a few times a second at most.
            if ((DateTime.UtcNow - lastDragMark).TotalMilliseconds < 120) return;
            lastDragMark = DateTime.UtcNow;
            _ = DropZoneAtAsync(e.GetPosition(blazorWebView), highlight: true);
        }

        private async void OnWindowDrop(object sender, DragEventArgs e)
        {
            var files = DroppedFiles(e);
            if (files is not { Length: > 0 }) return;
            e.Handled = true;
            var at = e.GetPosition(blazorWebView);
            string zone = await DropZoneAtAsync(at, highlight: false);
            _ = DropZoneAtAsync(new Point(-1, -1), highlight: true);   // clear the highlight
            if (zone.Length > 0) FileDrop.Raise(zone, files);
        }

        // The data-file-drop name of the zone at this point of the web view
        // ("" when there's none); with highlight, the page also marks it.
        private async System.Threading.Tasks.Task<string> DropZoneAtAsync(Point at, bool highlight)
        {
            if (pageCore is null) return "";
            try
            {
                string js = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "window.archivsectorDropZoneAt ? window.archivsectorDropZoneAt({0}, {1}, {2}, {3}) : ''",
                    at.X, at.Y, blazorWebView.ActualWidth, highlight ? "true" : "false");
                string result = await pageCore.ExecuteScriptAsync(js);
                return System.Text.Json.JsonSerializer.Deserialize<string>(result) ?? "";
            }
            catch { return ""; }
        }

        // Beta 5 (.NET 10): Windows can show the new window for a moment,
        // white, before WPF has drawn anything in it. The window is kept
        // hidden from the screen (DWM "cloak") until its first picture is
        // drawn, or for 3 seconds at most, so it appears already themed.
        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
        private const int DWMWA_CLOAK = 13;

        // Beta 6: closing the window while a rip, burn or other job is running
        // asks first, saying what would be stopped. On "yes", the programs the
        // app started (MakeMKV, Redumper, mkvmerge, Subtitle Edit...) are
        // stopped too, instead of being left running in the background. With
        // nothing running, the window closes straight away as before.
        // v4.0.1: while a rip, burn, verify, copy or other job runs, the
        // app's taskbar button fills up with its progress (green), like a
        // File Explorer copy. When how far along isn't known, it shows a
        // moving bar instead. Checked once a second.
        private void StartTaskbarProgress()
        {
            try
            {
                TaskbarItemInfo = new System.Windows.Shell.TaskbarItemInfo();
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                timer.Tick += (_, _) =>
                {
                    try
                    {
                        var overall = RipActivity.Overall();
                        var info = TaskbarItemInfo;
                        if (info is null) return;
                        if (overall is null)
                        {
                            if (info.ProgressState != System.Windows.Shell.TaskbarItemProgressState.None)
                                info.ProgressState = System.Windows.Shell.TaskbarItemProgressState.None;
                        }
                        else if (overall < 0)
                        {
                            info.ProgressState = System.Windows.Shell.TaskbarItemProgressState.Indeterminate;
                        }
                        else
                        {
                            info.ProgressState = System.Windows.Shell.TaskbarItemProgressState.Normal;
                            info.ProgressValue = Math.Clamp(overall.Value, 0.01, 1);
                        }
                    }
                    catch { /* cosmetic */ }
                };
                timer.Start();
            }
            catch { /* cosmetic */ }
        }

        // v4.0.5: keyboard shortcuts (the list is in AppKeys.cs). The web
        // view hands these keys to the window first; a handled F5 also
        // stops it reloading the page.
        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            try
            {
                var key = e.Key == Key.System ? e.SystemKey : e.Key;
                var action = AppKeys.ActionFor(key, Keyboard.Modifiers);
                if (action is not null)
                {
                    e.Handled = true;
                    if (!e.IsRepeat) AppKeys.Raise(action);
                    return;
                }
            }
            catch { }
            base.OnPreviewKeyDown(e);
        }

        private bool closeConfirmed;

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            if (e.Cancel || closeConfirmed) return;

            List<(string Where, string What)> jobs;
            try { jobs = RipActivity.Running().Where(j => j.What != "info").ToList(); }
            catch { return; }
            if (jobs.Count == 0) return;

            static string Describe(string what) => what switch
            {
                "rip" => "a rip (or the ISO or SRT step after it)",
                "verify" => "the checksums of a rip",
                "burn" => "burning a disc",
                "queue" => "a burn queue",
                "copy" => "copying a disc",
                "read" => "reading a disc",
                "verify-disc" => "verifying a disc",
                "erase" => "erasing a disc",
                "health" => "a disc health check",
                "job" => "building an ISO",
                _ => "a job",
            };
            var lines = jobs
                .Select(j => "• " + (j.Where == "TargetFill" ? "TargetFill" : $"Drive {j.Where}:") + " " + Describe(j.What))
                .Distinct()
                .ToList();
            bool writing = jobs.Any(j => j.What is "burn" or "queue" or "copy" or "erase");

            string msg = "Still running:\n" + string.Join("\n", lines) + "\n\n" +
                "Closing now stops " + (lines.Count == 1 ? "it" : "them") + ". " +
                (writing ? "A write-once disc (CD-R, DVD±R, BD-R) that's being burned can't be used again afterwards. " : "") +
                "Anything unfinished stays in the output folder, incomplete.\n\nClose anyway?";
            var answer = MessageBox.Show(this, msg, "ArchivSector-OD", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
            if (answer != MessageBoxResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            closeConfirmed = true;
            LogService.Write("App", "Closed while running: " + string.Join("; ", lines.Select(l => l.TrimStart('•', ' '))));
            StopChildPrograms();
        }

        // The programs this app started (and theirs), except WebView2's own,
        // which closes with the window. Found by their parent process ID.
        private static void StopChildPrograms()
        {
            try
            {
                int me = Environment.ProcessId;
                foreach (var p in System.Diagnostics.Process.GetProcesses())
                {
                    using (p)
                    {
                        try
                        {
                            if (p.Id == me) continue;
                            var name = p.ProcessName;
                            if (name.Equals("msedgewebview2", StringComparison.OrdinalIgnoreCase)
                                || name.Equals("conhost", StringComparison.OrdinalIgnoreCase)) continue;
                            if (ParentId(p) != me) continue;
                            p.Kill(entireProcessTree: true);
                        }
                        catch { /* gone already, or not ours to stop */ }
                    }
                }
            }
            catch { /* best effort: the window closes either way */ }
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct ProcessBasicInformation
        {
            public IntPtr ExitStatus, PebBaseAddress, AffinityMask, BasePriority, UniqueProcessId, InheritedFromUniqueProcessId;
        }

        [System.Runtime.InteropServices.DllImport("ntdll.dll")]
        private static extern int NtQueryInformationProcess(IntPtr process, int infoClass, ref ProcessBasicInformation info, int size, out int returned);

        private static int ParentId(System.Diagnostics.Process p)
        {
            var info = new ProcessBasicInformation();
            int status = NtQueryInformationProcess(p.Handle, 0, ref info, System.Runtime.InteropServices.Marshal.SizeOf<ProcessBasicInformation>(), out _);
            return status == 0 ? info.InheritedFromUniqueProcessId.ToInt32() : -1;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            // v4.0.1: the title bar in the start theme's colours (the 🎨 menu
            // changes it afterwards, in AppShell.SetTheme).
            try { WpfTheme.TitleBarFor(this, AppShell.PickStartTheme(ConfigService.Load())); } catch { }
            IntPtr hwnd;
            try { hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle; }
            catch { return; }
            if (!SetCloak(hwnd, true)) return;
            bool shown = false;
            void Uncloak() { if (shown) return; shown = true; SetCloak(hwnd, false); }
            ContentRendered += (_, _) => Uncloak();
            var latest = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            latest.Tick += (_, _) => { latest.Stop(); Uncloak(); };
            latest.Start();
        }

        private static bool SetCloak(IntPtr hwnd, bool on)
        {
            try { int v = on ? 1 : 0; return DwmSetWindowAttribute(hwnd, DWMWA_CLOAK, ref v, sizeof(int)) == 0; }
            catch { return false; }
        }

        // Beta 5 (.NET 10): the page is drawn by WebView2 in a window of its
        // own (an invisible, see-through window over the app's page, owned
        // by WebView2's msedgewebview2 process, not by this window). Windows
        // doesn't hide it when the app is minimized, so it stayed over the
        // desktop at the app's size and caught the mouse: desktop icons
        // stopped responding until the app was restored or closed (beta 4,
        // on .NET 8, drew the page inside this window, so it never happened).
        // So while minimized, the web view is hidden, which tells WebView2 to
        // hide its window; if that window is still showing, it's hidden
        // directly, and shown again when the app comes back. Nothing in the
        // app stops while it's hidden: rips, burns and the log carry on.
        private readonly List<IntPtr> hiddenWebViewWindows = new();

        private void OnWindowStateChanged()
        {
            if (WindowState == WindowState.Minimized)
            {
                try { blazorWebView.Visibility = Visibility.Hidden; } catch { }
                // After WebView2 has had its turn to hide its own window.
                Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(HideStrayWebViewWindows));
            }
            else
            {
                ShowHiddenWebViewWindows();
                try { blazorWebView.Visibility = Visibility.Visible; } catch { }
            }
        }

        private void HideStrayWebViewWindows()
        {
            if (WindowState != WindowState.Minimized) return;
            uint browserPid;
            try { browserPid = (uint)blazorWebView.WebView.CoreWebView2.BrowserProcessId; }
            catch { return; }
            if (browserPid == 0) return;

            var found = new List<IntPtr>();
            try
            {
                EnumWindows((h, _) =>
                {
                    GetWindowThreadProcessId(h, out uint pid);
                    if (pid != browserPid || !IsWindowVisible(h) || IsIconic(h)) return true;
                    if (GetWindow(h, GW_OWNER) != IntPtr.Zero) return true;
                    var cls = new System.Text.StringBuilder(64);
                    GetClassName(h, cls, cls.Capacity);
                    if (cls.ToString().StartsWith("Chrome_WidgetWin", StringComparison.Ordinal)) found.Add(h);
                    return true;
                }, IntPtr.Zero);
            }
            catch { return; }

            foreach (var h in found)
            {
                try { if (ShowWindow(h, SW_HIDE) || !IsWindowVisible(h)) hiddenWebViewWindows.Add(h); }
                catch { }
            }
        }

        private void ShowHiddenWebViewWindows()
        {
            foreach (var h in hiddenWebViewWindows)
            {
                try { if (IsWindow(h)) ShowWindow(h, SW_SHOWNA); }
                catch { }
            }
            hiddenWebViewWindows.Clear();
        }

        private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hwnd, System.Text.StringBuilder className, int maxCount);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hwnd);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hwnd);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hwnd);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hwnd, uint command);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hwnd, int command);
        private const uint GW_OWNER = 4;
        private const int SW_HIDE = 0, SW_SHOWNA = 8;

        // "archivsector-drop:<zone>" with the dropped files attached: their
        // paths go to the panel that owns the zone (FileDrop). Every other
        // message is Blazor's own and is left alone.
        private static void OnWebMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            const string Prefix = "archivsector-drop:";
            string? msg;
            try { msg = e.TryGetWebMessageAsString(); } catch { return; }
            if (msg is null || !msg.StartsWith(Prefix, StringComparison.Ordinal)) return;
            var paths = new List<string>();
            try
            {
                if (e.AdditionalObjects is not null)
                    foreach (var o in e.AdditionalObjects)
                        if (o is CoreWebView2File f && !string.IsNullOrEmpty(f.Path)) paths.Add(f.Path);
            }
            catch { return; }
            FileDrop.Raise(msg.Substring(Prefix.Length), paths);
        }

        // Each theme's page background (--bg-root in app.css), for the moment
        // before the page is there; anything unknown gets Midnight's.
        private static System.Windows.Media.Color StartBackground()
        {
            string id = "console";
            // The theme the app will actually start in (a holiday theme in its week, too).
            try { id = AppShell.PickStartTheme(ConfigService.Load()); } catch { }
            string hex = id switch
            {
                "nova" => "#070d1a", "console" => "#0c0e11", "daylight" => "#f2f3ef", "rack" => "#18191b",
                "library" => "#161412", "swiss" => "#ffffff", "table" => "#f4f4f4", "neon" => "#100820",
                "catalog" => "#dfe0d8", "kiosk" => "#000000", "ultraviolet" => "#060109", "halloween" => "#120a05", "remembrance" => "#111111",
                "christmas" => "#0d1f16", "canada" => "#fbf4f4", "july4" => "#0b1733",
                _ => "#0a1022",
            };
            return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex);
        }
    }
}