🌟 [BETA] ArchivSector-OD v4.0 Beta 6 | Optical Disc Ripping & Archival Control Center 🌟

Hey everyone! 👋

Welcome to **ArchivSector-OD v4.0 Beta 6**, a test version of v4.0! ⚠️ It's
a pre-release: everything should work, but this is the version where you
help find what doesn't. If you'd rather stay on a finished version, keep
v3.4.

Version 2.0 was a complete rewrite: the
app is now a native Windows program built in C# (.NET 10), replacing the old
Python/Tkinter version. Everything from v1.1 came along — the Blu-ray/4K UHD
and DVD backup pipelines, per-track Movie-Only MKV extraction, unattended
batch ripping, and the searchable archival history — with a new look and a
handful of improvements on top.

========================================================================
⚡ QUICK START
========================================================================

1. Unzip the whole folder, then double-click ArchivSector-OD.exe.
2. ⚠️ If Windows shows a blue "Windows protected your PC" screen, click
   "More info", then "Run anyway". This is normal for programs that
   aren't signed with a paid certificate, and you'll only see it once.
   (Full explanation under "How to Run" below.)
3. Open ⚙️ Settings → 🛠 Programs and point it at your tools (MakeMKV,
   mkvmerge, Redumper, and optionally ImgBurn and Subtitle Edit), then
   insert a disc.

Coming from v3.x? The app's update check doesn't offer betas, so this one
is a manual download: unzip it into a NEW folder (keep your v3.4 folder if
you want to go back). Your settings, history, and cached artwork are kept
-- they're stored separately in your AppData folder. When v4.0 itself is
released, the beta offers it to you by itself.

Already on an earlier beta? Replace that folder with this one.

📅 New builds come out on the 1st and 3rd Friday of each month (the
following Friday when that's a holiday).

========================================================================
🎨 NEW IN V4.0 BETA 6 — ARTWORK, DVD DECRYPTED ISO, SRT SUBTITLES & LAYOUTS
========================================================================

• 🔓 DVD Decrypted ISO (via MakeMKV): the DVD menu's MakeMKV button makes
  a single decrypted .iso straight away, with a progress bar.
• 🔥 TargetFill Build & Burn: builds the padded ISO and sends it straight
  to the Burn tab (every disc of a multi-disc set, one after another).
• 🔥 Burn this ISO: on the drive card after a Blu-ray Full Backup or a
  raw ISO dump, sends the ISO to the Burn tab's queue.
• 📝 SRT subtitles after a Movie-Only rip: every subtitle track becomes
  an .srt next to the MKV (Movie.eng.srt...), read by the OCR of your
  own copy of Subtitle Edit 4.0.x (free, set it in Settings → 🛠
  Programs; version 5 can't do it on its own, only ✍ Exact).
  ✍ Exact opens the MKV in Subtitle Edit for its letter-by-letter OCR.
  A choice under the button says what the MKV keeps afterwards: Both
  (the SRT tracks added beside the original subtitles, the default),
  SRT only (the originals replaced by the SRT) or Original only. Untick
  "Also keep the .srt files" to keep only the MKV. The card shows the subtitles read so far and about how long is left.
• Movie-Only MKVs and movie ISOs are named after the film the card shows
  ("Escape Plan - The Extractors (2019).mkv") instead of the disc's
  label, and the title picker names every title ("Title 1 · likely the
  film").
• The version number is on the status bar at the bottom of the window.
• 🎵 Album covers for music CDs, found on iTunes from the CD-Text.
• 🎮 SteamGridDB for game covers, as well as RAWG (free key in
  Settings → 🌐 Online lookups; choose which one is tried first).
• The film's year beside its title, and in the ISO's name
  ("Beauty and the Beast (2017).iso").
• "N versions found — pick one": when several films or games share a
  title, the drive card asks instead of guessing.
• Each disc keeps its own artwork, remembered by the disc's own ID, even
  when two films share a disc label or the label means nothing
  (DVD_ROM). Artwork folders are sorted by kind: games by console,
  movies, music.
• No automatic lookup for a disc with no real name (UNLABELED,
  DVD_VIDEO, DVD_ROM...), which used to find unrelated films and games.
• 📚 Burn queue: each burned disc gets the same summary card as the burn
  screen (▸ Summary), and 📋 Copy queue summary copies the whole queue.
• New drive bay layouts: Classic, Faceplate (each drive drawn like a
  real drive front) and Card (with cover art). The button in the Drive
  Bays header switches between them.
• Time left on rips: Movie-Only and Full Backup show the speed, the time
  so far and about how long is left (the ISO build and the own reader
  too), a Full Backup shows the file it's copying, and the log records
  how long each step took.
• Closing the window while a rip, burn or other job is running asks
  first, and on Yes stops the programs it started (MakeMKV and the rest)
  instead of leaving them running.
• A new TargetFill screen, the 🎨 Ultraviolet theme, and Console as the
  theme new installs start in.
• The Settings window opens as tall as its tallest section needs, so
  every setting shows without scrolling (never taller than the screen).
• A DVD raw ISO read without Redumper uses ArchivSector-OD's own reader
  (live progress and Cancel) instead of ImgBurn.
• 🐛 Fixed: two films with the same disc label shared one poster; the
  Live log was squished on some window sizes; warning lines showed as
  errors in the log; a music CD without CD-Text couldn't get an album
  cover (🎨 Fetch Metadata & Artwork now searches iTunes for the artist
  and album you type, and the CD remembers it); a 4K Blu-ray (BD-100)
  showed as "BD-128 Quad Layer" and its backup went into a BD-128
  folder; "Backup complete" named the deleted working folder instead of
  the ISO; a decrypted backup was reported as "No Redump match" (Redump
  doesn't list decrypted backups, so it now says N/A); dragging ISOs
  from Explorer onto the burn queue did nothing (since Beta 5); odd
  characters in MakeMKV's track names ("CCâ†'Text").

⚠ Known issues: SRT subtitles are read by OCR, which can misread a letter
  now and then: check them, or use ✍ Exact. If Subtitle Edit has never
  done OCR on your PC, open it once and OCR any subtitle with Tesseract
  first. Everything listed for Beta 5 still applies, except closing
  the app during a rip or burn: it now asks first.

========================================================================
⚙️ NEW IN V4.0 BETA 5 — SETTINGS, BURN SUMMARY & BLU-RAY ISO WITHOUT IMGBURN
========================================================================

• ⚙ A new Settings window: sections down the left (General, Appearance,
  Programs, Burning, Online lookups, Batch & drives, Redump checks,
  About & updates), shown one at a time, with a line of help under
  every setting.
• 🎨 Every separate window follows your theme (Settings, History, ISO
  Verifier, the pickers...), and changes with it while it's open.
• ⧉ Pop out the Live log into its own window, to watch a burn from
  another tab, over another program or on a second monitor.
• A summary card at the end of a burn from the burn screen: the image,
  the disc and drive, the writer, the speed chosen and the average
  reached, how long it took, and what the verify found. 📋 Copy summary
  puts it on the clipboard for a forum post or a bug report.
• 💿 Blu-ray Full Backup no longer needs ImgBurn: the decrypted disc is
  turned into a single ISO by ArchivSector-OD itself (UDF 2.50, the file
  system Blu-ray players need, at any size), with a progress bar and
  Cancel. ImgBurn is only used if the app's own build ever fails.
• 💿 BD-R DL (50 GB) is burned by the own writer: tested with a 42 GB
  Blu-ray backup on a Verbatim BD-R DL, matched sector for sector.
• Write speeds tell the truth: a speed the drive only reaches at the
  outer edge is shown as "up to 8x", and the log and summary card show
  the speed the drive actually set.
• Drive info shows a DVD's book type, the layers of a blank Blu-ray,
  and which write speeds are steady (Speed details).
• 🎮 BurnerMAX feels built in: after you close it, the DVD+R DL's
  capacity is checked again by itself and the XGD3 burn carries on.
• Copy disc recognises a movie disc and points you to the drive bay's
  Full Backup (a bought disc's exact copy wouldn't play).
• Both verifies count bad sectors exactly, and stop early on a
  hopeless disc instead of grinding on for an hour.
• Now built on .NET 10 (supported until November 2028). Still nothing
  to install: everything it needs is in the folder.
• 🐛 Fixed: a MakeMKV rip could freeze at 0% on a copy-protected disc.
• 🐛 Fixed: desktop icons stopped responding while ArchivSector-OD was
  minimized (new in the .NET 10 builds, found before release).
• 🐛 Fixed: a white flash at start-up, Copy in the Live log doubling
  line breaks, and drive names shown with padding in History.

⚠ Known issues: DVD-R DL still goes to ImgBurn (or Windows). Some drives
  read the start of a BD-R DL's second layer poorly: if a verify fails
  just past sector 12,219,392, check the disc in another drive first.
  Closing the app while a rip or burn is running stopped it without
  asking (fixed in Beta 6: it now asks first).

========================================================================
🎵 NEW IN V4.0 BETA 4 — MUSIC CDs, ACCURATERIP & XBOX 360 GAMES
========================================================================

• 🎵 Music CD (new Burn mode): make a music CD from WAV, FLAC, MP3,
  M4A/AAC or WMA files. Drop them in, reorder them, edit the track
  names (read from the tags), and burn with CD-Text. Files that aren't
  CD audio are converted by Windows itself, nothing to install.
• 🎯 AccurateRip (new Burn mode): check a music CD you've read against
  the AccurateRip database, track by track. The drive's offset is
  found automatically.
• 🛡 Secure read (Read disc and Copy disc): the CD is read twice and
  any sector that differs is re-read until one version clearly wins.
  It fixed two tracks on a worn test CD that read differently every
  time.
• 🎚 Read offset set automatically: music read to BIN/CUE is corrected
  for your drive's offset (looked up in AccurateRip's drive list, or
  learned), so it matches AccurateRip exactly.
• 🎮 Xbox 360 games (backups of games you own):
  - Burns .dvd layer break files, on the burn screen and in
    the queue.
  - Recognises Xbox 360 images by itself and sets the right layer
    break (XGD2 and XGD3).
  - Checks the game's security data before burning, so a bad download
    or unzip is caught instead of wasting a disc.
  - XGD3 games: opens your own copy of the BurnerMAX Payload Tool (not
    included) to raise the disc's capacity, then 🔄 Check again. It
    remembers which of your drives BurnerMAX works on.
  - Burns at the slowest speed the disc offers by default.
• 💿 CD-Text: shown in Drive info and on the drive card (the rip is
  named "Artist - Album"), kept by Copy disc, and burned from a .cue.
• Hidden tracks before track 1 are burned and copied.
• 🎞 Movie-Only extracts several films from one disc, each as its own
  MKV.
• Read disc saves music and mixed CDs as .bin + .cue, and PS1 games and
  Video CDs as .bin + .cue too (an ISO can't hold their video and XA
  audio).
• Verify disc accepts a .cue as well as an ISO.
• 📚 Burn queue: drag and drop files from Explorer, real speeds (16x,
  12x, 8x...) instead of Fastest/Middle/Slowest, and the queue is kept
  when you close the app.
• The tray is opened and closed before verifying, so
  the disc is read back fresh.
• 📜 Live log in the Burn tab: every drive's activity as it happens,
  with errors in red and a drive filter (it opens with the Burn tab;
  Settings can turn that off). 📄 Open log now shows the
  day's log in easy-to-read blocks, newest job first.
• The own writer reads ahead into an 80 MiB buffer, so a burner with
  a small buffer never waits for the hard drive.

========================================================================
📀 NEW IN V4.0 BETA 3 — DVD-RW, ENHANCED CDs & FASTER CD COPYING
========================================================================

• 💿 Enhanced CDs / CD-Extra (music plus a data session): Copy disc
  reads both sessions, and the own writer burns them in two sessions,
  verified.
• 🧽 DVD-RW: quick erase in about a minute, full erase in about 15
  minutes with a progress bar, done by ArchivSector-OD itself. The own
  writer burns a quick-erased DVD-RW, so no more hour-long erases.
• 🔁 Copy disc reads CDs about 7 times faster (a 66-minute game CD in
  2 minutes instead of 14).
• Fixed: an erase could freeze and stop part-way while another drive
  was in use. Two drives can now erase and burn side by side.
• Fixed: ImgBurn now accepts BIN/CUE images when it takes over.

========================================================================
💿 NEW IN V4.0 BETA 2 — BIN/CUE BURNING & COPY DISC
========================================================================

• 💿 Burn BIN/CUE CD images with the own writer: pick a .cue on the burn
  screen (or add it to the burn queue) with a blank CD-R or CD-RW in.
  Data tracks, music tracks, one .bin per track (Redumper) or one for
  the whole disc, track gaps, and music from .wav files. The verify
  checks data exactly and lines up the music first.
• 🔁 Copy disc (new Burn mode): an exact, verified copy of a data disc,
  a music CD, or a CD with data and music (many games). One drive
  (swap the discs when asked) or two, up to 10 copies.
• 🧽 Erase BD-RE and DVD+RW: quick (seconds) or full (can be stopped).
• Drive Bays: Eject/Close Tray follows the real tray, and a blank disc
  shows who made it and its write speeds.
• The verify shows the live speed, and runs at full speed after a
  slower burn.

========================================================================
🔥 NEW IN V4.0 BETA 1 — OUR OWN DISC WRITER, A BURN TAB & THEMES
========================================================================

• 🔥 A new Burn tab, with every disc recorder and five modes:
  - Write: burn ISOs, one at a time or as a queue.
  - Build ISO: make an ISO from a folder, padded to fill the disc.
  - Read disc: copy a data disc to an ISO.
  - Verify disc: compare a disc with its ISO, sector by sector.
  - Drive info: what your drive can do and everything about the disc
    in it, including who made it and its write speeds.
• ArchivSector-OD's own writer: the app now talks to the drive itself
  and uses the whole disc. It writes CD-R, CD-RW, DVD+R, DVD+R DL,
  DVD+RW, DVD-R, DVD-RW, BD-R and BD-RE, and it's the default. For a
  disc it can't burn, ImgBurn takes over automatically (or Windows,
  without ImgBurn). You can still pick ImgBurn or Windows yourself.
• Choose the write speed (or leave it on Fastest).
• 📚 Burn queue: several ISOs one after another, each verified, with
  an optional disc health check, then ejected for the next blank.
• 🧽 Erase CD-RW and DVD-RW (quick or full).
• Drive cards update by themselves when a tray opens or shuts, even
  with the drive's own button, and show who made the disc.
• TargetFill: "Use the blank disc in drive…" measures a blank disc's
  exact size and fills to it.
• 🎨 Eleven themes, plus holiday themes that come on by themselves for
  their week (🎃 Halloween, Remembrance Day, 🎄 Christmas, 🍁 Canada
  Day, Independence Day). Pick your usual theme during that week and
  it stays.
• Clearer messages when a disc fails, better movie artwork matches,
  and the CD-R size is now exactly what a blank 80-minute CD-R holds.

⚠ Known issues: dual-layer DVD-R DL and BD-R DL go to ImgBurn for now.
  XGD3 Xbox 360 games haven't been tested on a console yet (XGD2 games
  have), and BurnerMAX only works on some drives.

🙏 Please report what you find, good or bad, on GitHub (Issues → Bug
  report). Include Burn → Drive info → 📋 Copy report (your drive and
  disc), the disc brand, and that day's log from
  %AppData%\ArchivSector-OD\Logs. The own writer has been tested on an
  ASUS BW-16D1HT, so other drives are what's needed most.

========================================================================
🔗 NEW IN V3.4 — SHORTCUT CHECK & SMALL ADDITIONS
========================================================================

• If a shortcut on your Desktop, Start Menu or taskbar opens an older
  copy of ArchivSector-OD, the app offers to point it to the copy you're
  running, so your shortcut always opens the updated version.
• TargetFill: new "Blu-ray BD-25 (Windows burn)" size, for filling a
  BD-R to 100% and burning it without ImgBurn.
• Xbox 360 dumps that can't be named automatically get a
  "🔎 Look up Title ID" button to help find the game's name.

========================================================================
🔥 NEW IN V3.3 — BURN DISCS & PAD EXISTING ISOs
========================================================================

• 🔥 Burn ISOs to blank discs from the drive bay: put a blank CD-R,
  DVD±R or BD-R in and its bay offers "Burn an ISO to this disc".
  - Burns with ImgBurn (picked automatically when installed) or with
    Windows' built-in burning engine (nothing to install).
  - ImgBurn uses the whole disc. Windows keeps 768 MB of a BD-R spare,
    so a full BD-25 from TargetFill needs ImgBurn.
  - Verify reads the disc back and compares every byte with the ISO.
  - Optional: move the ISO to the Recycle Bin after a verified burn.
• 📀 Pad existing ISOs (TargetFill tab): add one or many ISOs and pad
  them, one at a time, to exactly 100% of a disc. Make padded copies
  or pad the originals; "Remove padding" undoes it.
• 📄 Logs are saved to %AppData%\ArchivSector-OD\Logs (30 days), with
  an "Open log" button in each bay. Crash reports are more complete.
• 🔎 Movie search: add the year in brackets, e.g. "One Hundred and One
  Dalmatians (1961)", and "101 Dalmatians" now finds both films.
• 🐛 Fixed: the window froze for a few seconds when a disc went in or a
  tray closed, and a blank disc couldn't be ejected.

========================================================================
🏷️ NEW IN V3.2 — GAME DUMPS NAME THEMSELVES
========================================================================

• When a game dump finishes and you haven't typed a name, it's renamed
  automatically:
  - Any console: matched against your imported Redump DATs, it gets
    Redump's exact name, e.g. "NHL 13 (USA, Europe) (En,Fr,...)".
  - Original Xbox: the real game name is read from inside the dump,
    even without a Redump match.
  - Xbox 360: the name comes from Redump's Xbox 360 DAT (free from
    redump.org - import it in Settings). The Title ID is shown in the
    log either way.
• The game's cover art is then fetched automatically from RAWG.
• A name you type yourself always wins.

========================================================================
🔬 NEW IN V3.1 — DISC HEALTH CHECK & BATCH TARGETFILL
========================================================================

• 🩺 Disc health check: a new button in every drive bay reads every
  sector of the disc and shows a live chart of how fast each part reads,
  from the inner edge to the outer edge (green = good, amber = slow,
  red = unreadable). Slow areas are often the first sign of wear or a
  disc starting to fail. You get a verdict (Healthy / Readable, with slow
  areas / Damaged) and a saved report, and it shows up in History.
  Works on Blu-ray, DVD and CD, including music CDs and PS1 games.
  Nothing is ever written to the disc.
• 📚 Batch TargetFill: in the TargetFill tab, add several folders and
  build all their ISOs (or pad them all) in one go.
• 🐛 Fixed: Generate .ISO Image could fail with "being used by another
  process" in v3.0. ISOs now build reliably and still fill the disc to
  exactly 100%.

========================================================================
🎯 NEW IN V3.0 — TARGETFILL BUILT IN
========================================================================

• A new 🎯 TargetFill tab (next to 💿 Drive Bays at the top) brings
  all of TargetFill Pro into the app. Pick a folder and a disc size and
  it pads the folder so the disc is filled to exactly 100%, with your
  data in the safe middle tracks and filler at the inner and outer edges.
• Presets from CD-R to BD-128, USB/drive sizes, and Custom Size.
  Dual-Part Split with TargetFill Pro's split balance presets (or any
  value on the slider), Single: End / Single: Start, and a live radial
  preview of the disc.
• Generate .ISO Image builds a ready-to-burn image filled to 100%, plus
  a printable disc label. Too big for one disc? It's split into several
  ISOs, each filled to 100% and labelled "DISC 1 OF N". Your own files
  are never changed.
• Generate Split Filler pads the folder itself (instant sparse files),
  Clean Fillers removes everything TargetFill added, and the ImgBurn
  button opens ImgBurn with everything already set up.
• Expert Mode has everything else from TargetFill Pro: Auto-Span into
  Disc_01, Disc_02… folders, PAR2 recovery files (needs par2.exe),
  random-data and stealth filler, an LBA zone report, disc label and
  jewel case images, the disc library catalog, the on-disc
  Verify_Disc.bat verifier and a pre-flight path check.
• Right-click any folder in File Explorer and pick "TargetFill
  (ArchivSector-OD)" (turn it on in Expert Mode; on Windows 11 it's
  under "Show more options"). It opens a TargetFill-only window.
• ❔ Instructions explains the multi-disc workflows step by step.
• "💿 Make archival backup disc" on every drive bay after a rip sends
  that rip straight to TargetFill. Backups show up in History.
• Works with the standalone TargetFill Pro: folders prepared by either
  one can be cleaned or rebuilt by the other.

========================================================================
🧹 NEW IN V2.4.1 (since v2.4)
========================================================================

• After a CD dump, the big raw files (.scram and .state, together about
  the size of the disc) are deleted automatically once the .bin/.cue
  are made. The small log files are kept.
• A CD with damaged spots no longer just fails: the app re-reads the
  damaged sectors (Redumper's refine step) and tries again. If it still
  can't be read, it tells you and suggests cleaning the disc.
• CD dump errors now show Redumper's actual error message.

========================================================================
💿 NEW IN V2.4 (since v2.3)
========================================================================

• CD dumps work. For CDs, Redumper's dump step only saves the raw read,
  so every CD dump (PS1 games, PC CDs) was reported as failed. The app
  now runs Redumper's second step itself and you get a .bin + .cue.
• PC game discs and other unrecognized data discs can be dumped: the
  🎮 Game Disc / Raw ISO button is no longer greyed out for them. They
  go into \Games\PC_and_Other and never start by themselves.
• Music CDs can be dumped too (an exact .bin/.cue copy, one .bin per
  track), into their own \Music_CDs folder. Type the album name in the
  File name box first -- every music CD is just called "Audio CD".
  Burned CDs full of MP3s (or other music files) go into \Music_CDs too.

========================================================================
🕹️ NEW IN V2.3 (since v2.2)
========================================================================

• PlayStation 4 discs are recognized as game discs (before, every rip
  button stayed greyed out for them). The bay shows the real game name,
  "PlayStation 4" and the serial (e.g. CUSA-36842), the ISO is named
  after the game, and dumps go into \Games\PlayStation 4.
• Xbox One discs are recognized too, with the real game name read from
  the disc. Multi-disc games get "(Disc 1)", "(Disc 2)" added so the
  discs don't overwrite each other. Dumps go into \Games\Xbox One.
• Original Xbox discs are recognized as game discs right away (before,
  they showed up as DVD movies), and an Xbox disc dumped through the
  DVD menu is moved to the right Games folder afterwards.
• One-click updates: the app checks for a new version when it starts
  and, if you say yes, downloads it, installs it and restarts by
  itself. Your settings and history are kept. You can turn the check
  off in Settings. (This works from v2.3 on -- getting to v2.3 is still
  a manual download.)
• Note: PS4 and Xbox One dumps are encrypted exact copies of the disc,
  for preservation and Redump verification. They can't be played or
  installed directly.
• Fixed: saved artwork was looked up by the disc's label, so one game's
  cover showed for every disc with a generic label like "DVD_ROM". Discs
  with a generic label now use their serial instead, or no saved art.

========================================================================
🎮 NEW IN V2.2 (since v2.1)
========================================================================

• Original Xbox and Xbox 360 discs are now identified after the dump,
  from Redumper's log. Windows can't see their game files, so the bay
  can't show the console beforehand -- but once the dump finishes, the
  console is shown on the bay and recorded in History, and a dump that
  went into \Games\General_Games is moved into \Games\Original Xbox or
  \Games\Xbox 360. This needs a drive Redumper can read Xbox discs on
  (e.g. one with OmniDrive firmware); on other drives they still go to
  General_Games.
• If Redumper reports the Xbox security sector as incomplete, the log
  says so: the game data is dumped, but the dump may not match Redump.

========================================================================
🔧 NEW IN V2.1 (since v2.0)
========================================================================

• PlayStation 1/2/3 game discs are identified automatically. The
  console and serial number show on the drive bay, and dumps go into
  \Games\<console> unless the bay has its own label.
• Name your game dumps: a "File name" box on the drive bay. Type a
  name before the dump, change it while it's running (even if Batch
  Queue or Unattended Mode started it), or rename it after it's done.
• History gets a Serial ID column, game rips are counted per console in
  the stats, and the filter searches serial numbers. Your existing
  history is converted automatically (a backup copy is kept).
• Fixed: tool paths pasted into Settings with quotation marks around
  them (which Windows adds when you use "Copy as path") were quietly
  ignored. The quotes are now removed automatically when you save.

========================================================================
🆕 NEW IN V2.0 (since v1.1)
========================================================================

🖥️ Rebuilt from the ground up
• New C# / .NET 8 app with a modern interface and three color themes
  (Midnight, Nova, Daylight). Opens maximized, with each drive bay shown
  as its own card.

✏️ Choose the MKV file name before ripping
• Movie-Only MKV now lets you edit the output name in the track picker
  before extraction starts. MakeMKV writes its own file name as usual,
  and it's renamed to your choice when it finishes.

🔒 Checksums for Movie-Only MKV
• Movie-Only output now always gets SHA1/MD5 checksums too. (The Redump
  match is still reported as "N/A (re-muxed)", since a re-muxed file can
  never match Redump's database.)

💡 Automatic LibreDrive confirmation
• When MakeMKV reports "Using LibreDrive mode" during a rip, the drive
  bay shows "✓ LibreDrive mode (MakeMKV)" and notes it in the log.

🔍 Smarter metadata search
• Common disc-label abbreviations are expanded before searching (XMAS →
  Christmas, VOL → Volume, PT → Part, COLL → Collection), and a search
  that finds nothing is retried with shorter versions of the title.

📁 Clearer folder names
• Blu-ray and 4K UHD rips now go into \BluRay_Movies instead of \Movies.
  Existing rips in \Movies aren't moved — rename that folder yourself if
  you want everything together.
• Full backups are always sorted into size folders (BD-25 / BD-50 /
  DVD-5 / DVD-9), not just in Unattended Mode, and Movie-Only MKVs get
  their own MKV folder — e.g. \BluRay_Movies\BD-50\Movie Name\ for a
  backup and \BluRay_Movies\MKV\Movie Name\ for the MKV, so the two
  never clash.

🔊 Sound on/off in Settings
• New "Play a sound when a rip completes" checkbox.

🔄 Check for Updates
• New button in Settings that checks GitHub for a newer release and
  offers to open its download page.

⚠️ Removed in v2.0
• iTunes movie search (the fallback when no TMDB key was set) — it
  stopped returning movie results. Movie artwork now needs a free TMDB
  API key.
• The read speed and file naming pattern options, which only existed in
  v1.1's config file. Dumps run at full speed, and files are named after
  the disc title.

========================================================================
⚡ ALL FEATURES
========================================================================

💿 Blu-ray / 4K UHD Backup Pipeline (MakeMKV)
• Direct 1:1 Backup: Full MakeMKV decrypt (AACS/BD+), turned into a
  single-file ISO by ArchivSector-OD itself (ImgBurn only as a fallback).
• Movie-Only MKV: Pick the main movie title from a list (sorted longest
  first) and extract it into a single, directly-playable .mkv — skips
  menus/extras.
• LibreDrive detection: shows whether the drive model is on the
  OmniDrive-compatible list, and confirms LibreDrive mode automatically
  when MakeMKV reports it.

📀 DVD Backup Pipeline
• Raw Sector ISO Dump: Byte-for-byte disc image via Redumper, falling
  back to ArchivSector-OD's own reader if Redumper isn't set up.
• Decrypted ISO: a single decrypted .iso of the disc, made by MakeMKV.
• Movie-Only MKV: Same MakeMKV-driven extraction, title picker, and
  track picker as the Blu-ray pipeline.

🎚️ Per-Track Audio/Subtitle Picker (Movie-Only MKV)
• Shows every individual audio/subtitle track — language, codec,
  bitrate, channels — matching MakeMKV's own info panel, not just
  grouped by language.
• mkvmerge does the real track trimming as a reliable post-processing
  pass, with per-language reconciliation to handle discs that author a
  full + "forced-only" companion subtitle pair per language.

🔁 Unattended Mode & Batch Queue Mode
• Unattended Mode (toggle in the top bar): auto-starts ripping the
  moment a disc is detected. Blu-rays always go Full Backup and DVDs
  always go Raw Sector ISO — no prompts. Each disc goes into its size
  folder and is named after the disc title. If that
  name already exists, the new rip is saved as "Title (2)", "(3)", etc.
  instead of overwriting. Low-disk-space and MakeMKV-license warnings
  are logged instead of stopping to ask.
• Batch Queue Mode: keeps auto-starting every disc you swap in, with a
  running per-drive "BATCH QUEUE: N DONE" counter and auto-eject between
  discs. (With Unattended Mode off, it still asks Full Backup vs
  Movie-Only for each disc.)
• Multi-Drive Batch Sync: optional cap on how many drive bays are
  allowed to rip at the same time — applies to auto-started rips,
  button clicks, and Retry Last Rip alike. Extra bays show "Queued for
  Multi-Drive Batch Sync" and start themselves the moment another bay's
  rip finishes. The footer shows how many are running and queued.

✅ Checksums & Redump Verification
• Generates SHA1 and MD5 checksums for every rip.
• Verifies straight dumps against imported Redump DAT files and reports
  an honest "N/A (re-muxed)" for Movie-Only MKV output instead of a
  misleading "No match."
• The result (✓ match / ⚠ no match / ℹ n/a) shows right in the drive
  bay when the rip finishes.

📊 Archival History — Stats & Export
• Searchable/filterable log of every rip: title, system, drive model,
  capacity, checksums, and Redump match.
• Stats bar: total rips, Redump match rate, total data archived (GB),
  and a breakdown by system — computed live from your full history.
• Export Filtered to CSV, Open CSV File, Search Redump.org, and Clear
  History (with an explicit confirmation and a reminder to export first).

🎮 Game Disc Archival
• Dedicated Redumper-driven pipeline for game discs, saved into
  \Games\<console> — PlayStation 1/2/3/4 and Xbox One discs are
  recognized automatically, with the serial number recorded for
  PlayStation and the real game name read from PS3, PS4 and Xbox One
  discs. PS4 and Xbox One dumps are encrypted exact copies for
  preservation and Redump verification -- they can't be played or
  installed directly. Rename a drive
  bay (e.g. "Xbox 360" or "Retro") and its games go into a folder with
  that name instead. Unrecognized discs go to \Games\General_Games.
  Original Xbox and Xbox 360 discs are identified once the dump
  finishes (from Redumper's log, on a drive that can read them, e.g.
  OmniDrive) and moved into their own console folder.
• File name box on the drive bay: name a game dump before, during, or
  after it rips.

🖼️ Metadata & Artwork
• Automatically looks up a disc when it goes in and shows its artwork
  on the drive bay: movie posters from TMDB, game covers from RAWG or
  SteamGridDB, album covers from iTunes. Manual search for all of them.
  Each disc remembers its own artwork. TMDB, RAWG and SteamGridDB need
  a free API key; iTunes needs none.

📝 SRT Subtitles (Movie-Only MKV)
• Every subtitle track of the MKV saved as an .srt next to it, read by
  the OCR of your own copy of Subtitle Edit 4.0.x, or opened in Subtitle Edit
  for its exact, letter-by-letter OCR.

🔔 Notifications & Convenience
• Windows notification and a completion sound when a rip finishes.
• Auto-eject the physical tray when a rip finishes.
• Eject / Close Tray button on every drive bay, even with no disc in.
• Auto-categorize output into \BluRay_Movies, \DVD_Movies, and \Games:
  full backups sorted by disc size (BD-25 / BD-50 / BD-100 / DVD-5 /
  DVD-9), Movie-Only MKVs in their own MKV folder.
• Duplicate-output warning before a rip starts.
• Retry Last Rip, for re-running the most recent job with one click.
• Click a drive bay's title to rename it — remembered across restarts.
• Process Telemetry log on every drive bay.
• ISO Verifier for checking existing ISO files.

⚙️ Settings
• A Settings window with sections down the left (General, Appearance,
  Programs, Burning, Online lookups, Batch & drives, Redump checks,
  About & updates) and a line of help under every setting.
• Redump DAT import, config folder shortcut, and a write diagnostic for
  tracking down antivirus/sandbox problems saving files.
• Check for Updates (also automatic at startup, can be turned off):
  asks GitHub whether a newer version is out and offers to download,
  install and restart into it with one click.

========================================================================
📁 PACKAGE CONTENTS & FILE EXPLANATIONS
========================================================================

• ArchivSector-OD.exe
  The application — double-click this to run it.

• wwwroot\ folder
  The app's interface files (layout, colors, and styling). Required.

• All the other .dll / .json files and language folders (cs, de, fr...)
  The built-in .NET 10 runtime and its libraries, bundled so you don't
  have to install .NET yourself. Required — leave them alone.

Keep everything in the folder together. Moving ArchivSector-OD.exe out
on its own will stop it from starting. To put it somewhere else, move
or copy the whole folder.

• README.txt
  Complete documentation and feature overview for this release.

• LICENSE
  The license ArchivSector-OD is shared under.

========================================================================
🚀 HOW TO RUN ARCHIVSECTOR-OD
========================================================================

1. Unzip the whole folder anywhere you like, then double-click
   "ArchivSector-OD.exe" — there's no installer, and you don't need to
   install .NET. Needs Windows 10 or 11 (64-bit) with the Microsoft Edge
   WebView2 Runtime, which Windows 11 and most up-to-date Windows 10
   PCs already have.

   ⚠️ The first time you run it, Windows may show a blue "Windows
   protected your PC" screen. That's Windows SmartScreen, which shows
   this for any program that isn't digitally signed with a paid
   certificate — it doesn't mean anything was found wrong with it.
   Click "More info", then "Run anyway". You'll only see this once.

2. Open ⚙️ Settings → 🛠 Programs and point it at your external tools:
   MakeMKV (makemkvcon64.exe), mkvmerge.exe (MKVToolNix), Redumper, and
   ImgBurn (and Subtitle Edit, for SRT subtitles). MakeMKV is found
   automatically if it's installed in the usual place. Add a free TMDB,
   RAWG and/or SteamGridDB API key in 🌐 Online lookups if you want
   artwork.
3. Insert a disc — ArchivSector-OD detects your optical drive(s)
   automatically and shows a Drive Bay card for each one.

------------------------------------------------------------
BUILDING FROM SOURCE (for developers)
------------------------------------------------------------
You'll need Windows 10/11, the .NET 10 SDK, and Visual Studio 2026 (or
later) with the ".NET desktop development" workload. Open the solution
and build, or publish a release build from a command prompt in the
project folder:
    dotnet publish -c Release -r win-x64 --self-contained true
If a build shows errors that don't make sense, delete the bin and obj
folders and Rebuild Solution. ArchivSector-OD relies on Windows-only
APIs (tray eject, registry, system sounds), so it only runs on Windows.

========================================================================
📀 SUPPORTED DISC TYPES
========================================================================
• DVD Video ------------------------------- (1:1 ISO or Movie-Only MKV)
• Blu-ray (BD-25 / BD-50) ------------------ (1:1 Decrypt or Movie-Only MKV)
• 4K UHD Blu-ray (LibreDrive-detected) ----- (1:1 Decrypt or Movie-Only MKV)
• Game Discs (PC / console, via Redumper) — (1:1 archival dump)
  Recognized: PS1, PS2, PS3, PS4, Original Xbox, Xbox One; Xbox 360
  after the dump (drive must be able to read them, e.g. OmniDrive).
  CDs come out as .bin + .cue, DVDs/Blu-rays as .iso.
• Other data discs (PC software etc.) ---- (1:1 archival dump)
• Music CDs ------------------------------ (1:1 .bin/.cue copy)

Blank discs it burns (own writer, whole disc):
• CD-R, CD-RW, DVD+R, DVD+R DL, DVD+RW, DVD-R, DVD-RW, BD-R, BD-R DL,
  BD-RE (anything else, e.g. DVD-R DL, goes to ImgBurn)
• ISO images on any of those, and BIN/CUE images (.bin or .wav) on
  CD-R/CD-RW
• Music CDs from WAV, FLAC, MP3, M4A/AAC or WMA files (Music CD mode)
• ImgBurn .dvd layer break files and Xbox 360 game images on DVD+R DL
  (XGD3 games need the disc's capacity raised with BurnerMAX first)

========================================================================
🔮 PLANNED — NOT YET BUILT
========================================================================

☁️ Cloud/NAS Mirror
• Auto-sync completed archives to a secondary backup location.
