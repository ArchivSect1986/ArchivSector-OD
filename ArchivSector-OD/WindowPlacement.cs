using System.IO;
using System.Text.Json;
using System.Windows;

namespace ArchivSector_OD
{
    // v4.0.1: windows open where you left them. Each window's size and
    // position (and whether it was maximized) is saved when it closes and
    // used the next time it opens. Kept in its own small file,
    // %AppData%\ArchivSector-OD\windows.json, so it never gets in the way
    // of the settings in config.json. A saved spot that's no longer on any
    // screen (a monitor was unplugged) is ignored and the window opens in
    // its usual place.
    public static class WindowPlacement
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ArchivSector-OD", "windows.json");

        private static readonly object Gate = new();

        public sealed class Spot
        {
            public double Left { get; set; }
            public double Top { get; set; }
            public double Width { get; set; }
            public double Height { get; set; }
            public bool Maximized { get; set; }
        }

        /// <summary>
        /// Puts the window where it was last time, and saves where it is
        /// when it closes. Call in the window's constructor, before it's shown.
        /// </summary>
        public static void Remember(Window w, string key)
        {
            try
            {
                var spot = Read().TryGetValue(key, out var s) ? s : null;
                if (spot is not null && Fits(w, spot))
                {
                    w.WindowStartupLocation = WindowStartupLocation.Manual;
                    w.WindowState = WindowState.Normal;
                    w.Left = spot.Left;
                    w.Top = spot.Top;
                    w.Width = spot.Width;
                    w.Height = spot.Height;
                    if (spot.Maximized && w.ResizeMode != ResizeMode.NoResize)
                        w.WindowState = WindowState.Maximized;
                }
            }
            catch { /* the window just opens in its usual place */ }

            w.Closed += (_, _) => Save(w, key);
        }

        private static void Save(Window w, string key)
        {
            try
            {
                // RestoreBounds: the normal size and position, even when the
                // window is maximized or minimized as it closes.
                var r = w.WindowState == WindowState.Normal
                    ? new Rect(w.Left, w.Top, w.ActualWidth, w.ActualHeight)
                    : w.RestoreBounds;
                if (r.IsEmpty || double.IsNaN(r.Left) || r.Width < 50 || r.Height < 50) return;

                lock (Gate)
                {
                    var all = Read();
                    all[key] = new Spot
                    {
                        Left = Math.Round(r.Left),
                        Top = Math.Round(r.Top),
                        Width = Math.Round(r.Width),
                        Height = Math.Round(r.Height),
                        Maximized = w.WindowState == WindowState.Maximized,
                    };
                    Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                    File.WriteAllText(FilePath, JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true }));
                }
            }
            catch { /* not saved this time */ }
        }

        private static Dictionary<string, Spot> Read()
        {
            lock (Gate)
            {
                try
                {
                    if (File.Exists(FilePath))
                        return JsonSerializer.Deserialize<Dictionary<string, Spot>>(File.ReadAllText(FilePath)) ?? new();
                }
                catch { }
                return new();
            }
        }

        // The saved spot is still sensible: big enough for the window, and
        // its title bar is on the screens Windows has now.
        private static bool Fits(Window w, Spot s)
        {
            if (s.Width < 50 || s.Height < 50) return false;
            if (!double.IsNaN(w.MinWidth) && s.Width < w.MinWidth) s.Width = w.MinWidth;
            if (!double.IsNaN(w.MinHeight) && s.Height < w.MinHeight) s.Height = w.MinHeight;

            double left = SystemParameters.VirtualScreenLeft, top = SystemParameters.VirtualScreenTop;
            double right = left + SystemParameters.VirtualScreenWidth, bottom = top + SystemParameters.VirtualScreenHeight;
            // At least 100 px of the title bar on screen, so it can be dragged.
            bool across = s.Left + s.Width - 100 > left && s.Left + 100 < right;
            bool down = s.Top >= top - 10 && s.Top + 30 < bottom;
            if (!across || !down) return false;

            // Never bigger than all the screens together.
            s.Width = Math.Min(s.Width, SystemParameters.VirtualScreenWidth);
            s.Height = Math.Min(s.Height, SystemParameters.VirtualScreenHeight);
            return true;
        }
    }
}
