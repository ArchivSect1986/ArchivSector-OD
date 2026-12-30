using System.IO;

namespace ArchivSector_OD
{
    // v4.0.5: room for rewriting a big MKV.
    //
    // Trimming tracks and adding SRT subtitles both have mkvmerge write a
    // whole new copy of the MKV, which then replaces the old one. A 4K movie
    // can be 60-80 GB, so the drive needs that much free space again while
    // it works. When the MKV's own drive hasn't got it, the new copy is
    // written to another drive that has (in an "ArchivSector-OD temp"
    // folder), and then put back in place of the old one. When no drive has
    // room, Problem says so in plain words, before mkvmerge starts.
    public static class RewriteSpace
    {
        private const long Margin = 200L * 1024 * 1024;   // a little extra on top of the MKV's size

        public sealed record Plan(string? TempPath, bool OtherDrive, string? Problem);

        public static Plan For(string mkvPath, string suffix, Action<string>? log = null)
        {
            string full = Path.GetFullPath(mkvPath);
            string dir = Path.GetDirectoryName(full) ?? ".";
            string name = Path.GetFileNameWithoutExtension(full);
            string sameDirTemp = Path.Combine(dir, name + suffix);

            long size;
            string sameRoot;
            long sameFree;
            try
            {
                size = new FileInfo(full).Length;
                sameRoot = Path.GetPathRoot(full)!;
                sameFree = new DriveInfo(sameRoot).AvailableFreeSpace;
            }
            catch
            {
                return new Plan(sameDirTemp, false, null);   // can't tell: try beside the MKV
            }

            long need = size + Margin;
            if (sameFree >= need) return new Plan(sameDirTemp, false, null);

            // Another drive with room. The new copy is then moved back after the
            // old one is removed, so the MKV's own drive only needs a little
            // room for anything the new copy adds (SRT subtitles are small).
            DriveInfo? other = null;
            if (sameFree >= Margin)
            {
                try
                {
                    other = DriveInfo.GetDrives()
                        .Where(d => d.IsReady && d.DriveType == DriveType.Fixed
                                    && !string.Equals(d.RootDirectory.FullName, sameRoot, StringComparison.OrdinalIgnoreCase)
                                    && d.AvailableFreeSpace >= need)
                        .OrderByDescending(d => d.AvailableFreeSpace)
                        .FirstOrDefault();
                }
                catch { other = null; }
            }

            if (other is not null)
            {
                try
                {
                    string folder = Path.Combine(other.RootDirectory.FullName, "ArchivSector-OD temp");
                    Directory.CreateDirectory(folder);
                    log?.Invoke($"{Drive(sameRoot)} has {Gb(sameFree)} free, not enough for a second {Gb(size)} copy of {Path.GetFileName(full)}: " +
                                $"writing the new copy on {Drive(other.RootDirectory.FullName)} ({Gb(other.AvailableFreeSpace)} free) and moving it back after.");
                    return new Plan(Path.Combine(folder, name + suffix), true, null);
                }
                catch { /* fall through to the problem below */ }
            }

            return new Plan(null, false,
                $"not enough free space: rewriting the {Gb(size)} MKV needs about {Gb(need)} free while it works, " +
                $"and {Drive(sameRoot)} has {Gb(sameFree)} (no other drive has room either). Free up space, or move the MKV to a bigger drive, and try again");
        }

        /// <summary>
        /// Puts the new copy in place of the old MKV. Null when it worked,
        /// otherwise why not (the new copy is never lost: the message says where it is).
        /// </summary>
        public static string? Replace(string tempPath, string mkvPath, bool otherDrive, Action<string>? log = null)
        {
            if (!otherDrive)
            {
                try { File.Move(tempPath, mkvPath, overwrite: true); return null; }
                catch (Exception ex) { return $"the new MKV was made but couldn't replace the old one ({ex.Message}); it's at {tempPath}"; }
            }

            // On another drive: the old one goes first, so there's room for the new one.
            try { File.Delete(mkvPath); }
            catch (Exception ex) { return $"the new MKV was made but the old one couldn't be removed ({ex.Message}); the new one is at {tempPath}"; }
            try
            {
                log?.Invoke($"Moving the new copy back to {Path.GetDirectoryName(mkvPath)}…");
                File.Move(tempPath, mkvPath);
            }
            catch (Exception ex)
            {
                return $"the new MKV couldn't be moved back ({ex.Message}); it's at {tempPath}";
            }
            try
            {
                var folder = Path.GetDirectoryName(tempPath);
                if (folder is not null && Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
                    Directory.Delete(folder);
            }
            catch { }
            return null;
        }

        private static string Gb(long bytes) => $"{bytes / 1073741824.0:0.0} GB";
        private static string Drive(string root) => root.TrimEnd('\\');
    }
}
