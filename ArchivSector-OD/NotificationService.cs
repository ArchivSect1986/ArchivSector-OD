using System.Diagnostics;
using System.IO;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace ArchivSector_OD
{
    // Ported from the Python app's show_toast_notification() --
    // native Windows 10/11 toast via the built-in WinRT APIs through
    // PowerShell, borrowing PowerShell's own registered AppId (a
    // well-established technique for apps without their own app
    // registration). Best-effort only: a missed notification should
    // never interrupt or fail a rip, so all errors are silently
    // swallowed, matching the Python app's own behavior exactly.
    public static class NotificationService
    {
        // v4.0.5: the app's own notification identity. Windows keeps an
        // app's notifications in the notification centre, under its name
        // and icon, once this is registered for the user (no admin needed):
        //   HKCU\Software\Classes\AppUserModelId\ArchivSect1986.ArchivSector-OD
        // If that ever fails, notifications go out under PowerShell's
        // identity as before.
        public const string AppId = "ArchivSect1986.ArchivSector-OD";
        private const string PowerShellAppId = @"{1AC14E77-02E7-4E5D-B744-2EB1AE5198B7}\WindowsPowerShell\v1.0\powershell.exe";
        private static string? registeredId;
        private static readonly object RegisterGate = new();

        private static string NotifierId()
        {
            lock (RegisterGate)
            {
                if (registeredId is not null) return registeredId;
                try
                {
                    string? icon = SaveIconPng();
                    using var key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\AppUserModelId\" + AppId);
                    key.SetValue("DisplayName", "ArchivSector-OD");
                    if (icon is not null) key.SetValue("IconUri", icon);
                    key.SetValue("IconBackgroundColor", "FF0A1022");
                    registeredId = AppId;
                }
                catch { registeredId = PowerShellAppId; }
                return registeredId;
            }
        }

        // The app icon as a PNG in %AppData%\ArchivSector-OD, for the
        // notification's header (Windows wants an image file for it).
        private static string? SaveIconPng()
        {
            try
            {
                var ico = Path.Combine(AppContext.BaseDirectory, "AppIcon.ico");
                if (!File.Exists(ico)) return null;
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ArchivSector-OD");
                Directory.CreateDirectory(dir);
                var png = Path.Combine(dir, "notify-icon.png");
                if (File.Exists(png) && File.GetLastWriteTimeUtc(png) >= File.GetLastWriteTimeUtc(ico)) return png;

                using (var src = File.OpenRead(ico))
                {
                    var decoder = new IconBitmapDecoder(src, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                    var frame = decoder.Frames.OrderByDescending(f => f.PixelWidth).First();
                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(frame));
                    using var dst = File.Create(png);
                    encoder.Save(dst);
                }
                return png;
            }
            catch { return null; }
        }

        /// <summary>
        /// v4.0.1: a Windows notification when a burn, burn queue, verify or
        /// copy finishes, if "Show a Windows notification" is on in Settings
        /// (the same setting as for rips). Shown in the background, so the
        /// job's own screen never waits for it.
        /// </summary>
        public static void JobFinished(string title, string message)
        {
            try
            {
                if (!ConfigService.Load().ToastNotifications) return;
                _ = Task.Run(() => Show("ArchivSector-OD — " + title, message));
            }
            catch { }
        }

        public static void Show(string title, string message)
        {
            try
            {
                var script = """
param(
    [string]$ToastTitle,
    [string]$ToastBody,
    [string]$AppId
)
[Windows.UI.Notifications.ToastNotificationManager, Windows.UI.Notifications, ContentType = WindowsRuntime] > $null
[Windows.Data.Xml.Dom.XmlDocument, Windows.Data.Xml.Dom.XmlDocument, ContentType = WindowsRuntime] > $null
$SafeTitle = [System.Security.SecurityElement]::Escape($ToastTitle)
$SafeBody = [System.Security.SecurityElement]::Escape($ToastBody)
$template = @"
<toast>
    <visual>
        <binding template="ToastGeneric">
            <text>$SafeTitle</text>
            <text>$SafeBody</text>
        </binding>
    </visual>
</toast>
"@
$xml = New-Object Windows.Data.Xml.Dom.XmlDocument
$xml.LoadXml($template)
$toast = New-Object Windows.UI.Notifications.ToastNotification $xml
[Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier($AppId).Show($toast)
""";
                var configDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ArchivSector-OD");
                Directory.CreateDirectory(configDir);
                var scriptPath = Path.Combine(configDir, "_toast_notify.ps1");
                File.WriteAllText(scriptPath, script);

                var psi = new ProcessStartInfo
                {
                    FileName = "powershell",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                psi.ArgumentList.Add("-NoProfile");
                psi.ArgumentList.Add("-NonInteractive");
                psi.ArgumentList.Add("-ExecutionPolicy");
                psi.ArgumentList.Add("Bypass");
                psi.ArgumentList.Add("-File");
                psi.ArgumentList.Add(scriptPath);
                // v4.0.5: under the app's own identity Windows already shows
                // "ArchivSector-OD" at the top, so the title doesn't repeat it.
                // (Under PowerShell's identity it keeps the app's name.)
                string id = NotifierId();
                const string prefix = "ArchivSector-OD — ";
                if (id == AppId && title.StartsWith(prefix, StringComparison.Ordinal)) title = title[prefix.Length..];
                psi.ArgumentList.Add("-ToastTitle");
                psi.ArgumentList.Add(title);
                psi.ArgumentList.Add("-ToastBody");
                psi.ArgumentList.Add(message);
                psi.ArgumentList.Add("-AppId");
                psi.ArgumentList.Add(id);   // v4.0.5

                using var proc = Process.Start(psi);
                proc?.WaitForExit(10000);
            }
            catch
            {
                // Best-effort only -- a missed notification should
                // never interrupt or fail a rip.
            }
        }
    }
}