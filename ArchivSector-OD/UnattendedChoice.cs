namespace ArchivSector_OD
{
    // v4.0.5: what Unattended Mode makes of each kind of movie disc. The
    // first Blu-ray (and the first DVD) after Unattended is turned on opens
    // the usual Full Backup / Movie-Only dialog, with a line under each
    // button saying what will happen; the button clicked is remembered here
    // for every drive, and the next discs of that kind go straight to it.
    // Forgotten when Unattended is turned off, and when the app closes (it's
    // only kept in memory). Games always make a Full Backup, as before.
    public static class UnattendedChoice
    {
        // "bd" / "dvd" -> "full" (Full Backup / decrypted ISO), "raw" (DVD raw
        // sector ISO) or "mkv" (Movie-Only MKV).
        private static readonly Dictionary<string, string> choices = new();
        private static readonly object gate = new();

        // The header's Unattended pill listens, to show the choice.
        public static event Action? Changed;

        public static string? Get(string kind)
        {
            lock (gate) return choices.TryGetValue(kind, out var mode) ? mode : null;
        }

        public static void Set(string kind, string mode)
        {
            lock (gate) choices[kind] = mode;
            Changed?.Invoke();
        }

        public static void Clear()
        {
            bool had;
            lock (gate) { had = choices.Count > 0; choices.Clear(); }
            if (had) Changed?.Invoke();
        }

        public static string ModeName(string mode) => mode switch
        {
            "mkv" => "MKV",
            "raw" => "Raw ISO",
            _ => "Full Backup",
        };

        // For the pill: "Blu-ray: MKV · DVD: Full Backup", or "" with nothing chosen yet.
        public static string Summary()
        {
            lock (gate)
            {
                var parts = new List<string>();
                if (choices.TryGetValue("bd", out var bd)) parts.Add("Blu-ray: " + ModeName(bd));
                if (choices.TryGetValue("dvd", out var dvd)) parts.Add("DVD: " + ModeName(dvd));
                return string.Join(" · ", parts);
            }
        }
    }
}
