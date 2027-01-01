using System.IO;

namespace ArchivSector_OD
{
    // v4.0.5: HDR10, HDR10+ and Dolby Vision on a 4K Blu-ray, read straight
    // off the disc when it goes in, before anything is ripped.
    //
    // Each clip on a Blu-ray has a small BDMV\CLIPINF\*.clpi file describing
    // its streams, and it isn't encrypted. On a 4K disc (version "0300")
    // each HEVC video stream carries a "dynamic range type": 0 = SDR,
    // 1 = HDR10, 2 = Dolby Vision (the Dolby Vision layer is a second video
    // stream next to the HDR10 one, so such discs show both), plus an
    // HDR10+ flag. Only the big clips (the movie itself, not menus or
    // trailers) are looked at.
    public static class HdrInfoService
    {
        public sealed record HdrInfo(bool Sdr, bool Hdr10, bool HdrPlus, bool DolbyVision)
        {
            public bool Any => Hdr10 || HdrPlus || DolbyVision;

            /// <summary>"HDR10 · HDR10+ · Dolby Vision", "SDR", or "" when nothing was found.</summary>
            public string Label
            {
                get
                {
                    var parts = new List<string>();
                    if (Hdr10) parts.Add("HDR10");
                    if (HdrPlus) parts.Add("HDR10+");
                    if (DolbyVision) parts.Add("Dolby Vision");
                    if (parts.Count == 0 && Sdr) parts.Add("SDR");
                    return string.Join(" · ", parts);
                }
            }
        }

        private const long MainClipBytes = 1L * 1024 * 1024 * 1024;   // clips of 1 GB or more: the movie

        /// <summary>Null when the disc isn't a 4K Blu-ray or couldn't be read.</summary>
        public static HdrInfo? Detect(string driveLetter)
        {
            try
            {
                string root = driveLetter.TrimEnd(':', '\\') + ":\\";
                string clipDir = Path.Combine(root, "BDMV", "CLIPINF");
                string streamDir = Path.Combine(root, "BDMV", "STREAM");
                if (!Directory.Exists(clipDir)) return null;

                var clips = Directory.GetFiles(clipDir, "*.clpi")
                    .Select(c => new { Path = c, Size = StreamSize(streamDir, Path.GetFileNameWithoutExtension(c)) })
                    .ToList();
                if (clips.Count == 0) return null;

                var pick = clips.Where(c => c.Size >= MainClipBytes).Select(c => c.Path).ToList();
                if (pick.Count == 0)
                    pick = clips.OrderByDescending(c => c.Size).Take(3).Select(c => c.Path).ToList();

                bool uhd = false, sdr = false, hdr10 = false, hdrPlus = false, dv = false;
                foreach (var clip in pick)
                {
                    var r = ReadClip(clip);
                    if (r is null) continue;
                    uhd = true;
                    sdr |= r.Value.sdr; hdr10 |= r.Value.hdr10; hdrPlus |= r.Value.hdrPlus; dv |= r.Value.dv;
                }
                if (!uhd) return null;
                return new HdrInfo(sdr, hdr10, hdrPlus, dv);
            }
            catch { return null; }
        }

        private static long StreamSize(string streamDir, string name)
        {
            try
            {
                var f = new FileInfo(Path.Combine(streamDir, name + ".m2ts"));
                return f.Exists ? f.Length : 0;
            }
            catch { return 0; }
        }

        // Reads one .clpi. Null unless it's a 4K clip ("HDMV0300") with HEVC video.
        private static (bool sdr, bool hdr10, bool hdrPlus, bool dv)? ReadClip(string path)
        {
            byte[] b;
            try
            {
                var len = new FileInfo(path).Length;
                if (len < 40 || len > 8 * 1024 * 1024) return null;
                b = File.ReadAllBytes(path);
            }
            catch { return null; }

            if (System.Text.Encoding.ASCII.GetString(b, 0, 8) != "HDMV0300") return null;

            bool sdr = false, hdr10 = false, hdrPlus = false, dv = false, anyHevc = false;
            try
            {
                int p = (int)Be32(b, 12);          // program info start
                if (p <= 0 || p + 6 > b.Length) return null;
                p += 4;                            // length
                p += 1;                            // reserved
                int programs = b[p++];
                for (int i = 0; i < programs; i++)
                {
                    if (p + 8 > b.Length) break;
                    p += 4;                        // SPN program sequence start
                    p += 2;                        // program map PID
                    int streams = b[p++];
                    p += 1;                        // number of groups
                    for (int s = 0; s < streams; s++)
                    {
                        if (p + 3 > b.Length) break;
                        p += 2;                    // stream PID
                        int infoLen = b[p];
                        int info = p + 1;
                        if (info + infoLen > b.Length) break;
                        int type = b[info];
                        // HEVC: [type][format | frame rate][aspect ratio | flags]
                        //       [dynamic range | colour space][cr flag | HDR10+ flag | ...]
                        if (type == 0x24 && infoLen >= 4)
                        {
                            anyHevc = true;
                            int range = b[info + 3] >> 4;
                            if (range == 0) sdr = true;
                            else if (range == 1) hdr10 = true;
                            else if (range == 2) dv = true;
                            if (infoLen >= 5 && (b[info + 4] & 0x40) != 0) hdrPlus = true;
                        }
                        p = info + infoLen;
                    }
                }
            }
            catch { return null; }

            return anyHevc ? (sdr, hdr10, hdrPlus, dv) : null;
        }

        private static uint Be32(byte[] b, int o) =>
            (uint)(b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]);
    }
}
