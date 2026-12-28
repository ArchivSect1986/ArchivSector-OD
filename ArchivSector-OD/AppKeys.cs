using System.Windows.Input;

namespace ArchivSector_OD
{
    // v4.0.5: keyboard shortcuts for the main window.
    //
    //   F5         re-read the drives (on the Drive Bays or Burn tab)
    //   Ctrl+1/2/3 Drive Bays / Burn / TargetFill
    //   Ctrl+S     Settings
    //   Ctrl+H     History
    //   Ctrl+L     the live log, in its own window
    //
    // The main window catches the keys (MainWindow.OnPreviewKeyDown) and
    // passes the action on here; AppShell does it. F5 is always taken, so
    // it can never reload the app's page.
    public static class AppKeys
    {
        public static event Action<string>? Pressed;

        /// <summary>The action for a key press, or null when it isn't a shortcut.</summary>
        public static string? ActionFor(Key key, ModifierKeys mods)
        {
            if (key == Key.F5 && mods == ModifierKeys.None) return "refresh";
            if (mods != ModifierKeys.Control) return null;
            return key switch
            {
                Key.D1 or Key.NumPad1 => "tab:bays",
                Key.D2 or Key.NumPad2 => "tab:burn",
                Key.D3 or Key.NumPad3 => "tab:fill",
                Key.S => "settings",
                Key.H => "history",
                Key.L => "livelog",
                _ => null,
            };
        }

        public static void Raise(string action)
        {
            try { Pressed?.Invoke(action); } catch { }
        }
    }
}
