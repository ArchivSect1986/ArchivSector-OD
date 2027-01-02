# 📋 Changelog

All notable changes to **ArchivSector-OD** will be documented in this file. This project adheres to [Semantic Versioning](https://semver.org).

---

## v4.0.5 - 2027-01-08

Unattended Mode that can do the whole job by itself (Unattended MKV, Unattended Both, the title and tracks picked for you, SRT subtitles), disc badges, a 4K_Movies folder, and fixes and polish for v4.0.

### 🔧 Changed
* **A new app icon:** a blue disc with the A of ArchivSector-OD and one sector lit up, drawn sharp at every size Windows uses (from 16 to 256 pixels) with real transparency. The old one had a grey checkerboard printed into it, which showed as a grey box on the taskbar and desktop, and text too small to read.
* **Title bars in the theme's colours:** the main window and every separate window (Settings, History, ISO Verifier, the Live log pop-out, the pickers) had a white Windows title bar above a dark theme. The bar is now dark or light to match the theme, and on Windows 11 it takes the theme's own background and text colours. It changes with the theme picked in 🎨.

### ✨ Added
* **🎉 What's new after an update:** the first time the app starts on a newer version (after a one-click update or a new zip), a window shows that version's release notes from GitHub, once, with a link to the full notes. A new install doesn't show it, and with no internet it still says which version it is, with the link.
* **📄 Release notes before updating:** when Check for Updates (or the start-up check) finds a newer version, its release notes are shown with the Update now / Not now question, so you see what you're getting first.
* **🪟 Windows open where you left them:** the main window, Settings, History, ISO Verifier and the pop-out Live log remember their size and position (and whether the main window was maximized). If a monitor has been unplugged, a window opens in its usual place instead.
* **🖱 More drag and drop:** an image can now be dragged from File Explorer onto a drive bay's burn box (ISO, BIN/CUE or .dvd), the Verify card (ISO or BIN/CUE) and the ISO Verifier window (an ISO or a whole folder), as well as the burn queue, Music CD and AccurateRip. A ✖ Remove button takes a wrongly chosen image or folder off the Verify card and the ISO Verifier.
* **🔔 Windows notifications for burns, verifies and copies:** with "Show a Windows notification" on in Settings, a burn, a burn queue, Verify disc and Copy disc now show one when they finish (before, only rips did). They already played the finished sound.
* **🖼 Cover art in the drive bays:** a cover now fills its tile edge to edge (no frame around it), and clicking it opens the full-size cover. Click anywhere or press Esc to close it.
* **📊 Progress on the taskbar button:** while a rip, burn, burn queue, verify, copy, read or erase runs, the app's taskbar button fills up with its progress, like a File Explorer copy (a moving bar when how far along isn't known). With several drives busy, it shows their average.
* **⌨ Keyboard shortcuts:** F5 re-reads the drives (Drive Bays or Burn tab), Ctrl+1 / Ctrl+2 / Ctrl+3 switch to Drive Bays / Burn / TargetFill, Ctrl+S opens Settings, Ctrl+H History and Ctrl+L the live log in its own window. Hover over a tab or button to see its shortcut. F5 also no longer reloads the app's page.
* **🔔 Notifications under the app's own name:** they now show "ArchivSector-OD" with the app icon (instead of Windows PowerShell) and stay in the notification centre. The app registers itself for notifications for your user the first time one is shown; nothing needs admin rights. Reading a disc on the Burn tab now shows one too.
* **🌐 Quick pick for languages:** the audio and subtitle picker has a button for each language on the disc (English first), plus All and No subtitles. One click keeps that language's HD audio (TrueHD / Atmos / DTS-HD / LPCM) plus a DTS or Dolby Digital track that plays on anything, one subtitle track and its forced subtitles (when the disc has them); commentary tracks are skipped. You can still tick or untick any track afterwards.
* **🎞 A 4K_Movies folder:** with "Sort rips into sub-folders" on, 4K Ultra HD discs now go into their own 4K_Movies folder (full backups and Movie-Only MKVs, with the same subfolders inside), next to BluRay_Movies and DVD_Movies. The app tells a 4K disc by its BDMV\index.bdmv (a 4K disc's says "INDX0300"), or by its size when that can't be read.
* **🏷 Disc badges in the drive bays:** next to a disc's size, small badges show what it is: **4K** or **HD** for a Blu-ray, **DVD**, or the console for a game disc (PS1 to PS5, Xbox, Xbox 360, Xbox One, PC). A 4K disc also gets **HDR10**, **HDR10+** and/or **Dolby Vision**, read straight off the disc's clip files when it goes in, before anything is ripped (the log says it too).
* **📑 Opens on the last tab:** the app now opens on the tab you used last (Drive Bays, Burn or TargetFill).
* **🤖 Unattended Mode picks the tracks by itself:** with Unattended on, a Movie-Only rip no longer waits at the audio and subtitle picker with no one there. It keeps the tracks set in Settings → Batch & drives → "Tracks to keep": one language, the same way its Quick pick button does (English by default, with or without its subtitles), or all tracks. A disc with nothing in that language keeps every track. With Unattended off, the picker asks as always.
* **🤖 Unattended Mode starts the movie by itself:** with Unattended on, Movie-Only's title list counts down from 30 seconds with the longest title ticked, then starts it by itself. A click or key press in the list stops the countdown, so you can pick another or tick several. Two or three titles of the same length and size are copies of the same movie (many 4K discs have one), so the first is used. When it isn't clear which title is the movie (titles about as long but of different sizes, many look-alike titles, or the longest under 40 minutes), there's no countdown: it waits for you and shows a notification instead of guessing. With Unattended off, the list waits for you as always.
* **🤖 Unattended MKV:** a second switch at the top of the window, next to Unattended. With it on, every movie disc put in becomes a Movie-Only MKV of the main movie by itself: the title starts after the 30-second countdown and the tracks come from "Tracks to keep". Plain **Unattended** works as always (a Blu-ray's Full Backup, a DVD's raw sector ISO, no questions). Only one switch is on at a time, and games always make a Full Backup. With any of them on, a bay's Blu-ray / DVD button also goes straight to that (the title list, for Unattended MKV) instead of asking Full Backup or Movie-Only; the question only comes up with all of them off.
* **🤖 Unattended Both:** a third switch next to them. With it on, every movie disc put in gets both: the Full Backup first (a Blu-ray's decrypted ISO, a DVD's raw sector ISO), then a Movie-Only MKV of the main movie from the same disc, picked the same way as Unattended MKV. The disc stays in the drive in between and is ejected after the MKV (with "Eject the disc when a rip finishes" on). If the Full Backup doesn't finish, no MKV is made. Only one of the three switches is on at a time.
* **🤖 SRT subtitles made by themselves:** with "Make SRT subtitles by itself" ticked in Settings → Batch & drives (off by default), an Unattended MKV (Unattended MKV or Unattended Both) gets its SRT subtitles right after it's made, the same as clicking 📝 Make SRT, kept the way the SRT options are set. The next disc can go in meanwhile: it starts as soon as the SRTs are done, instead of being skipped because the drive was busy.

### 🐞 Fixed
* **The disc sometimes stayed in after a rip, with nothing saying why:** with "Eject the disc when a rip finishes" on, the eject was sent and never checked, so when the drive refused (another program had it open or had locked the tray) nothing showed it. The app now checks the tray really opened, tries once more after a few seconds, and otherwise says so in the log and on the bay ("⚠ Couldn't eject the disc: eject it yourself"). Each eject after a rip is also in the log now.
* **📝 Make SRT on an MKV that already had its SRTs** said "No .srt was made" and then suggested opening Subtitle Edit to set up its OCR, which had nothing to do with it. It now just says there's nothing left to convert.
* **Cancel did nothing while Movie-Only was scanning the titles:** the title list still came up afterwards. Now nothing goes on after the scan when Cancel was clicked during it.
* **Unattended started a cancelled disc again:** a drive reports "no disc" for a moment after MakeMKV stops, which Unattended took for a new disc, so a rip you cancelled started over by itself (and a finished one could too). Each disc is now started only once; a cancelled one is left alone until the next disc goes in (you can still click a button to rip it yourself).
* **Unattended could start before the disc was ready:** right after a disc went in, or when the app started with one in, the rip could begin before the drive had finished reading it, and MakeMKV stopped with just "Backup failed". Unattended now waits 10 seconds first, with a countdown on the bay and a ✖ Don't start button (Eject stops it too), and if a rip still stops within a minute (not cancelled), it tries once more.
* **A second rip could start on a drive that was already ripping:** while a Movie-Only run's title or track picker was open, the bay's Blu-ray / DVD / Game buttons still worked, so another click started a second MakeMKV on the same drive. The two fought over the disc and the output file ("being used by another process") and the first one stopped. The buttons are now greyed out for the whole job, pickers included, and a drive only runs one rip at a time. Different drives still rip side by side.
* **Why a MakeMKV rip failed was cut off:** only the last 300 characters of MakeMKV's output were kept, which usually left out the actual reason. The log now shows the lines that say what went wrong (for example "Encountered 15 errors of type 'Read Error'" or a failed write), and MakeMKV's whole output is saved to Logs\MakeMKV\ (the log line says where).
* **A movie's description in the drive bay ("Show details") was cut off mid-sentence:** it was saved cut down to 120 characters. The whole description is kept now (click 🎨 Fetch Metadata & Artwork again on a disc fetched before to get it). In the search results it's shortened with "…", and hovering shows all of it.
* **4K movies: tracks not trimmed and SRTs not added into the MKV when the drive was nearly full.** Both rewrite the whole MKV (60-80 GB for a 4K movie), which needs that much free space again while it works. When the MKV's drive hasn't got it, the new copy is now made on another drive that has room and then moved back. When no drive has room, the card says so plainly ("needs about 77.9 GB free, and C: has 31.0 GB") before starting, instead of a vague "exit 2" after several minutes. The SRT card also no longer counts "couldn't be added into the MKV" as a track that didn't convert.
* **"Active Jobs" at the bottom of the window** only counted rips in the drive bays. It now counts every job that's running: burns, burn queues, reads, verifies, copies, erases and TargetFill too.
* **"COM object that has been separated from its underlying RCW cannot be used" on the Burn tab:** when the Burn tab read the drives at the same moment as a drive bay checked for a blank disc (most likely right at start-up), one could pull Windows' disc-burning object out from under the other. They now each let go of only their own hold on it, and the drive scan tries once more if it's caught anyway. TargetFill and Build ISO got the same fix, for when both make an ISO at the same time.

### ✅ Tested
* **SRT subtitles from a Blu-ray:** 📝 Make SRT read a Blu-ray MKV's PGS subtitles with Subtitle Edit 4's OCR (only DVD VobSub subtitles had been tried before v4.0).

---

## v4.0.0 - 2026-12-18

**ArchivSector-OD v4.0**, the finished version of the six betas below, and the biggest update yet: ArchivSector-OD now **burns discs too**, with its own disc writer, so backing up a disc, burning it and checking it all happen in one program. Everything below is new since **v3.4**, and every beta's own entry lists it in full.

### ✨ Highlights
* **🔥 ArchivSector-OD's own disc writer** and a **Burn tab**: it talks to the drive itself and uses the whole disc, writing CD-R/RW, DVD±R, DVD±RW, DVD+R DL, BD-R (BD-R DL too) and BD-RE, verified sector by sector, with a **summary card** for every burn. ImgBurn or Windows takes over automatically for a disc it can't burn. *(Betas 1, 2 and 5)*
* **📚 Burn queue**, **BIN/CUE burning** (music tracks, CD-Text, hidden tracks, Enhanced CDs), **🔁 Copy disc**, **Build ISO**, **Read disc**, **Verify disc**, **🧽 Erase** and **Drive info**. *(Betas 1 to 4)*
* **🎵 Music CDs** from WAV, FLAC, MP3, M4A/AAC or WMA, **🎯 AccurateRip**, **🛡 secure read** and the read offset set automatically. *(Beta 4)*
* **🎮 Xbox 360 game backups:** .dvd layer break files, XGD2/XGD3 recognised by themselves, the security data checked before burning, and BurnerMAX help for XGD3. *(Betas 4 and 5)*
* **💿 Blu-ray Full Backup to a single ISO without ImgBurn**, and **🔓 DVD Decrypted ISO** via MakeMKV. *(Betas 5 and 6)*
* **📝 SRT subtitles** after a Movie-Only rip, with Subtitle Edit 4.0.x's OCR: the MKV can keep the SRT, the originals or both, and the .srt files are optional. *(Beta 6)*
* **🖼️ Artwork per disc**, album covers for music CDs, SteamGridDB for game covers, and movies named after the film. *(Beta 6)*
* **🎨 Twelve themes** with holiday themes, **three drive bay layouts**, a **new Settings window**, and a **📜 Live log** that pops out. *(Betas 1, 5 and 6)*
* **Now built on .NET 10** (supported until November 2028), still with nothing to install. *(Beta 5)*

### 🔧 Changed since Beta 6
* **The version number** is 4.0.0, and the app's update check now offers it to everyone on v2.3 or later, betas included. No problems were reported in Beta 6.

### 🐛 Fixed since Beta 6
* **A white flash when a separate window opened** (Settings, History, ISO Verifier, the Live log pop-out and the pickers): Windows painted the new window white for a moment before its theme was drawn. Each window now stays hidden until its first picture is ready, as the main window has since Beta 5.

### ⚠ Known issues
* **DVD-R DL** isn't written by the own writer yet: ImgBurn or Windows takes over for it. DVD+R DL is written by the own writer.
* **The start of a BD-R DL's second layer can be hard for some drives to read back.** If a verify fails only just past sector 12,219,392, check the disc in another drive before giving up on it.
* **An XGD3 Xbox 360 disc** (burned with its capacity raised) can't be verified in every drive, and **BurnerMAX** only works on some drives.
* **SRT subtitles are read by OCR**, which can misread a letter now and then: check them, or use **✍ Exact**. If Subtitle Edit has never done OCR on the PC, open it once and OCR any subtitle with Tesseract first.

### Reporting a problem
Open an issue on GitHub with **Burn → Drive info → 📋 Copy report**, the disc type and brand, and that day's log from `%AppData%\ArchivSector-OD\Logs`.

---

## v4.0.0-beta6 - 2026-12-04 (pre-release)

The sixth test version of v4.0, and the last one with new features: from here to v4.0 (planned for December 18) only fixes go in. Everything below is new since Beta 5. This one is mostly about **artwork** (album covers, a second source for game covers, and the right poster for every disc), **DVD Decrypted ISO**, **TargetFill Build & Burn**, **SRT subtitles** and **new drive bay layouts**.

### ✨ Added
* **🔓 DVD Decrypted ISO (via MakeMKV):** the DVD menu's MakeMKV button now makes a single decrypted `.iso` straight away (MakeMKV writes the finished DVD image itself), with a progress bar. The raw sector dump (Redumper) is still there for an exact copy.
* **🔥 TargetFill Build & Burn:** a new button beside **Generate .ISO Image** builds the padded ISO and sends it straight to the Burn tab. A set that needs several discs sends every ISO, one after another.
* **🔥 Burn this ISO** on the drive card after a Blu-ray Full Backup or a raw ISO dump: sends the finished ISO to the Burn tab's queue.
* **📝 SRT subtitles after a Movie-Only rip.** A DVD's or Blu-ray's subtitles are pictures, so they're read with the OCR of **Subtitle Edit** (free, a separate download, set in **Settings → 🛠 Programs**). **📝 Make SRT subtitles** saves every subtitle track as an `.srt` next to the MKV (`Movie.eng.srt`, `Movie.eng.forced.srt`…), the names Plex, Jellyfin and VLC pick up; **✍ Exact: open in Subtitle Edit** opens the MKV in Subtitle Edit's own window, where its OCR asks about any letter it doesn't know. The MKV itself isn't changed. Needs MKVToolNix (mkvmerge and mkvextract) too, and **Subtitle Edit 4.0.x** for Make SRT (its portable zip is fine): version 5 has no command line for it, so with 5 only ✍ Exact works.
* **🎵 Album covers for music CDs**, found on iTunes from the CD-Text's album and artist.
* **🎮 SteamGridDB for game covers**, as well as RAWG: add its free key in **Settings → 🌐 Online lookups** and choose which one is tried first (the other is the fallback). It's in the Fetch Metadata & Artwork window too.
* **The film's year** beside its title on the drive card, and in the name of the ISO it makes ("Beauty and the Beast (2017).iso").
* **"N versions found — pick one":** when the automatic lookup finds the same title from several years (a remake, a re-release), it no longer guesses: the drive card asks you to pick the one on this disc.
* **Each disc keeps its own artwork.** Once a poster is picked for a disc, it's remembered by the disc's own ID (its volume serial number), so the right one comes back after a restart or the next time the disc goes in, even when two different films share a disc label (the 1991 and 2017 *Beauty and the Beast*) or the label means nothing (DVD_ROM).
* **📚 Burn queue summary cards:** each burned disc in the queue gets the same summary card as the burn screen (**▸ Summary**, with **📋 Copy summary**), and **📋 Copy queue summary** copies the whole queue: every disc, and why any were skipped.
* **New drive bay layouts:** **Classic**, **Faceplate** (two or three per row) and **Card** (cover art with an artwork row). The button in the Drive Bays header switches between them. Cover art shows as a framed tile, with a labelled placeholder when there's none.
* **A new TargetFill screen** (on by default): a green main button, a red **🧹 Clean Fillers**, and **✕ Clear** to forget the chosen folder (nothing on disk is changed).
* **Time left on rips:** a Movie-Only rip or Full Backup shows its speed (MB/s, and x for the disc), the time so far and about how long is left, for example "12.40 / 38.60 GB (32%) · 23.1 MB/s (5.1x) · 9 min elapsed · about 19 min left". A Full Backup also shows the file it's copying right now ("📄 Copying BDMV\STREAM\00055.m2ts · 8.42 GB"). The ISO build and the own reader show the time left too, and the log records how long each step took and its average speed.
* **Closing the window while something is running asks first:** it lists what's still going (a rip, a burn, the queue, a TargetFill ISO…), warns that a write-once disc being burned can't be used again, and only closes on **Yes**. It then stops the programs it started (MakeMKV, Redumper, mkvmerge, Subtitle Edit…) instead of leaving them running in the background.
* **🎨 Ultraviolet**, a new theme. **Console** is the theme new installs start in (yours stays as it is).

### 🔧 Changed
* **The artwork folder is sorted by kind:** `art_cache\Game_Art\<console>` (PS1 to PS5, Xbox, Xbox 360, Xbox One, Other), `Movie_Art` and `Music_Art`. Art saved by earlier versions is still found. Game folders are named "Title (Year) [disc label]" ("NHL 13 (2012) [14719]") instead of only the disc's label, and the "Cached" link opens the folder the cover came from.
* **No automatic artwork lookup for a disc with no real name** (UNLABELED, DVD_VIDEO, BDROM, DVD_ROM, XBOX360…): searching for those found unrelated films and games. The log says it was skipped; 🎨 Fetch Metadata & Artwork still finds it by hand.
* **A DVD raw ISO read without Redumper** uses ArchivSector-OD's own reader, with live progress and Cancel, instead of ImgBurn.
* **A Blu-ray ISO's volume label** is the disc's own label, so the year in the file name doesn't get it cut off at 32 characters.
* **Only the open tab scrolls:** the header and footer stay put. Rip progress bars are drawn as lit segments, and the Verify disc tab has a green ✔.
* **The Settings window fits its settings:** it opens as tall as its tallest section needs, so every setting shows without scrolling (the Programs section has six programs now), and a setting added later makes it taller by itself. On a screen too small for it, it stops at the screen's height and scrolls.
* **The film's description** sits under its **Show details** link, beside the poster instead of under it.
* **📝 Make SRT can put the SRT subtitles into the MKV:** a choice under the button (remembered) says what the MKV keeps afterwards: **Both** (the SRT tracks added after the original PGS / VobSub ones, the default), **SRT only** (the originals that were converted are removed, with a warning that OCR mistakes can then only be undone by ripping again) or **Original only** (the MKV isn't changed). The SRT tracks are named like "English (SRT)" and never on by default, and the MKV is only replaced once mkvmerge has finished without an error. A tick box, **Also keep the .srt files next to the MKV** (on by default, remembered), can be unticked to keep only the MKV: the .srt files are then deleted once their subtitles are safely in it, and kept if adding them failed. With **Original only** they're always kept.
* **The Movie-Only title picker names every title:** a title MakeMKV gives no name (every title on a DVD) shows as "Title 1", "Title 2"… instead of "(unnamed title)", and the longest is marked "· likely the film".
* **A Movie-Only MKV is named after the film the card shows:** the name box starts with its TMDB title and year ("Escape Plan - The Extractors (2019)") instead of the disc's label ("VVS_LE_TOMBEAU_3_3072_SCN (2019)"). A colon, which Windows doesn't allow in a file name, becomes " - ", the way Plex and Jellyfin like film names. The name can still be changed before the rip starts.
* **A Blu-ray Full Backup, DVD Decrypted ISO or DVD raw dump of a film is named the same way:** "Escape Plan - The Extractors (2019).iso" instead of "ESCAPE PLAN EXTRACTORS (2019).iso", in a folder of the same name. The ISO's own volume label stays the disc's label. Games are named as before.
* **The version number is on the status bar** at the bottom of the window ("Active Bays: 4 • Discs Loaded: 4/4 • Active Jobs: 0 • v3.9.96"), so a screenshot or bug report shows which version it was.

### 🐛 Fixed
* **Two films with the same disc label shared one poster**, and the last one picked replaced the other (now each disc keeps its own, above).
* **The Live log was squished** into a thin strip on some window sizes.
* **A music CD without CD-Text got no album cover**, and **🎨 Fetch Metadata & Artwork** did nothing for it (most bought CDs have no CD-Text). It now opens the search window on iTunes, where you type the artist and album, and the cover you pick is remembered by the CD's track list, so it comes back by itself the next time the CD goes in.
* **A 4K Blu-ray was given the wrong disc size:** an 89.8 GB BD-100 showed as "BD-128 Quad Layer" on the drive card, and its Full Backup went into a BD-128 folder. Sizes are now measured against what each disc really holds, so it's a BD-100, BD-66 appears for the smaller 4K discs, and a full BD-25 or BD-50 is no longer put one size too high.
* **"Backup complete" named the deleted working folder** (`…\_temp_decrypt`) after a Blu-ray Full Backup or DVD Decrypted ISO, instead of the finished ISO. It now names the ISO.
* **A Blu-ray Full Backup or DVD Decrypted ISO said "⚠ No Redump match found"**, which can never match: Redump lists exact raw dumps, and these backups are decrypted. Their checksums are still worked out and saved, and the Redump check now says it doesn't apply (N/A in History).
* **Odd characters in MakeMKV's track names:** a closed-caption subtitle showed as "CCâ†'Text English" in the track picker. MakeMKV's output is now read as UTF-8, so it shows "CC→Text English", and accented film and track names come through right.
* **📝 Make SRT with Subtitle Edit 5 opened Subtitle Edit's own windows**, leaving the OCR and the saving to you: version 5 has no command line for it. The app now checks the version: with 5, Make SRT says to use Subtitle Edit 4.0.x (or ✍ Exact), and **Settings → 🛠 Programs** says so under its path.
* **Dragging ISOs from Explorer onto the burn queue did nothing** (since Beta 5): on .NET 10 the app's page is drawn in a way that doesn't receive drops by itself. The window now takes the drop and hands the files to the burn queue (or the Music CD list) under the pointer, which lights up as before.
* **📝 Make SRT looked frozen during the OCR:** the card said only "track 1 of 1" for minutes. It now shows how many subtitles the track holds, the time so far (ticking every second) and about how long is left, with a progress bar. Subtitle Edit 4 doesn't print its progress, so the time left is an estimate: from how long the tracks before it took, or about 0.2 seconds a subtitle for the first one.
* **Running 📝 Make SRT again on the same MKV added a second SRT track** of the same language: the SRT track from the earlier run is now replaced by the new one.
* **A line the app marks as a warning showed as an error** in the log (amber, not red, now), such as Movie-Only's "couldn't precisely trim" note.

### ✅ Tested
* **DVD Decrypted ISO:** a DVD movie straight to a single ISO.
* **TargetFill Build & Burn:** built the ISO and burned it from the Burn tab.
* **Blu-ray Full Backup:** a 38.6 GB Blu-ray to one ISO, the temporary decrypted folder cleaned up.
* **Artwork per disc:** four *Beauty and the Beast* discs (two 1991, two 2017) each came back with the right poster after restarts and re-inserts; a DVD_ROM game disc found its cover again by its ID.
* **SRT subtitles:** a DVD's English VobSub track read by Subtitle Edit 4.0.16's Tesseract OCR, with no Subtitle Edit window opening, and saved as `Spooky Buddies (2011).eng.srt` next to the MKV (about 4 minutes); **✍ Exact** opened the MKV in Subtitle Edit. The buttons were still there after the disc was ejected.
* **Burn queue summary card:** a 703 MB CD-RW burned from the queue, verified, and its summary copied.
* **No artwork lookup for a generic label:** an Xbox 360 disc labelled DVD_ROM was skipped, with no unrelated cover.
* **The desktop works while the app is minimized**, maximized first (the fix from Beta 5).
* **Time left on rips:** a Blu-ray Full Backup said "about 25 min left" two minutes in and finished decrypting 21 minutes after it started (30.97 GB at 26.4 MB/s on average, as the log recorded), with the 📄 line following MakeMKV from file to file; a Movie-Only rip showed its speed and time left the same way.
* **Blu-ray Full Backup of a 4K disc:** an 89.8 GB BD-100 was decrypted in 1 h 04 min (24.9 MB/s on average, in LibreDrive mode) and built into a single ISO in 4 minutes. Near the end the time left was right to the minute ("6 min left" at 21:36, done at 21:42).
* **The fixed Full Backup, on a BD-50:** a 31 GB Blu-ray was sorted into the BD-50 folder, decrypted in 21 min (26.4 MB/s on average) and built into one ISO in 19 seconds; "Backup complete" named the .iso, and the Redump check said N/A with the checksums saved.
* **Subtitle Edit 5 is caught:** with Subtitle Edit 5.4.0 picked in Settings, the line under its path turned amber and said it can't make SRTs on its own; back on 4.0.16 it went green again.
* **SRT into the MKV, both ways:** a DVD's English VobSub track (918 subtitles) was read in about 3 minutes and added into the MKV as "English (SRT)" with the VobSub kept (**Both**); run again on **SRT only**, the VobSub track was replaced by the SRT one. The .srt stayed next to the MKV both times.
* **Keeping only the MKV:** with **Also keep the .srt files next to the MKV** unticked, Make SRT put the SRT track into the MKV and left no .srt beside it; ticked again, the .srt was saved next to the MKV as before.
* **Drag and drop from Explorer onto the burn queue:** an ISO dragged in lit the queue up and was added, a .bin dropped with it was left out with a note, and the ISO burned to a CD-RW and verified.
* **Album cover for a music CD without CD-Text:** a Disney CD showing only "Audio CD" got its cover from iTunes through 🎨 Fetch Metadata & Artwork, and it came back by itself when the CD was ejected and put back in.
* **Closing during a rip asks first:** No kept the rip going; Yes closed the app and stopped MakeMKV with it.
* **The Settings window fits its settings:** it opened tall enough to show all six programs in 🛠 Programs, Subtitle Edit and BurnerMAX included, with no scroll bar.

### ⚠ Known issues
* **SRT subtitles are read by OCR**, which can misread a letter now and then: check them, or use **✍ Exact**. Subtitle Edit 4's command line reads with the OCR language last picked in its own window; if it has never done OCR on the PC, open it once and OCR any subtitle with Tesseract first.
* Everything listed for Beta 5 below still applies, except closing the app during a rip or burn: it now asks first (above).

---

## v4.0.0-beta5 - 2026-11-20 (pre-release)

The fifth test version of v4.0. Everything below is new since Beta 4. This one is mostly about **a new Settings window**, **a summary card at the end of a burn**, **Blu-ray Full Backup to a single ISO without ImgBurn**, and moving to **.NET 10**.

### ✨ Added
* **⚙ A new Settings window.** Sections down the left (General, Appearance, Programs, Burning, Online lookups, Batch & drives, Redump checks, About & updates), shown one at a time, with a line of help under every setting.
  * **Every program path says whether it's found:** a green ✓ when the program is found (by itself, or at the path you typed), an amber ⚠ when it isn't, updated as you type. Every path has a Browse button, and **BurnerMAX's** path can now be set here too.
  * **Appearance** shows the theme you're on and the holiday-theme switch. Themes are still picked with 🎨, where the whole app changes as you click.
  * **About** says what the app is, with buttons for the GitHub page, what's new and reporting a problem.
  * Closing with unsaved changes asks whether to save them first.
* **Every separate window follows the theme** picked in 🎨 (colours, font and corners) and changes with it while it's open: Settings, History, ISO Verifier, the Live log pop-out, Fetch Metadata & Artwork, and the title and track pickers for Movie-Only. History's table no longer stays white.
* **⧉ Pop out the Live log** into its own window, to watch a burn from another tab, over another program or on a second monitor. It follows the theme as well.
* **Book type in Drive info** (what a burned DVD tells players it is: a DVD+R burned as a DVD-ROM says so), and the size of layer 0 on a dual-layer disc. The burn log records the book type after a DVD+R burn.
* **A summary card at the end of a burn from the burn screen:** the image and its size, the disc and drive, the writer, the speed chosen and the average reached, how long it took, and what the verify found: ✓ every sector matches, or how many sectors differ or can't be read and where. **📋 Copy summary** puts it on the clipboard for a forum post or bug report, and **📄 Open log** opens the full log.
* **Drive info shows how many layers a blank Blu-ray has** (a BD-R DL reports itself as a plain BD-R, so it's worked out from its size): 1, 2 (50 GB), or 3 and 4 for BDXL.
* **Copy disc recognises a movie disc** (a DVD-Video or Blu-ray movie): a bought one is copy-protected and an exact copy won't play, so it points to the drive bay's Full Backup, then burning the ISO it makes. A Blu-ray with AACS isn't copied; a DVD-Video can still be copied when it's a home-made disc.
* **A BD-R DL whose verify fails just after the layer change** (sector 12,219,392) gets a hint to check it in another drive first: some drives read the start of the second layer poorly.
* **Verify disc spots a DVD+R DL burned with its capacity raised** (an Xbox 360 XGD3 game). If the differences start exactly where the blank's original layer 0 ended, it says the drive is reading the disc from the wrong place and the disc is probably fine, shown as a warning instead of an error.

### 🔧 Changed
* **Now built on .NET 10** (long-term support until November 2028), as .NET 8's support ended on 10 November 2026. The release zip still includes everything it needs: nothing to install. Music CD mode's audio decoding (NAudio) moved up to version 3.3.
* **The verify after burning counts bad sectors the same way as Verify disc:** sectors that read but differ and sectors that can't be read are counted separately and exactly, and the problem ranges are logged. (It used to count a whole 32-sector block as bad when one read failed.)
* **Both verifies stop early on a hopeless disc** (10,000 bad sectors, or 10 minutes re-reading unreadable ones) and say why, instead of grinding on for an hour.
* **Live log:** a long message wraps at the edge of the box, lined up under itself, so it can be read in full. The pop-out's buttons move to a second row when the window is narrow.
* **Blu-ray Full Backup no longer needs ImgBurn:** the decrypted disc is turned into a single ISO by ArchivSector-OD itself (UDF 2.50, the file system Blu-ray players need, at any size, BD-66 and BD-100 too), with a progress bar and Cancel. ImgBurn is only used if it's installed and the app's own build fails; with neither, the decrypted folder is kept as before.
* **The own writer calibrates the laser before the first write** (as ImgBurn does), and gives that first write 5 minutes: on a dual-layer BD-R calibration takes most of a minute, and the first write used to time out at sector 0. If the drive stops answering altogether, it stops at once and says the disc is still blank. The drive's own speeds are restored before each burn, so a speed another program left set can't hold it back.
* **Write speeds tell the truth:** a speed the drive only reaches at the outer edge of the disc (CAV) is listed as "up to 8x", and Drive info's new **Speed details** line says which speeds are steady. After asking for a speed, the own writer reads back what the drive actually set and shows it in the log and on the summary card ("8x chosen · drive set 6x").
* **Tidier drive names** on the drive cards and in the burn screen.
* **Only one Settings, History or ISO Verifier window** opens at a time: clicking again brings the open one to the front.
* **Saving Settings no longer overwrites** what the Burn tab changed while Settings was open.
* **BurnerMAX feels built in for XGD3 games:** after you close the BurnerMAX Payload Tool, ArchivSector-OD reads the DVD+R DL's capacity again on its own, so the burn carries straight on without a trip back to **Check again** (BurnerMAX stays your own separate copy; the app only watches for it to close).

### 🐛 Fixed
* **Copy in the Live log** doubled the line breaks of a report (Drive info pasted with a blank line between every row).
* **History showed drive names with the drive's padding and revision letter** ("ASUS DRW-24F1ST   d"). New rips are recorded with the tidy name ("ASUS DRW-24F1ST"), and older rows are shown that way too (the history file itself isn't changed).
* **The burn summary card** showed no disc type and a wrong average speed ("156.3x") once the disc had been burned.
* **A white flash at start-up on .NET 10.** The new .NET 10 window could show one white frame before the dark screen was drawn; the window now stays hidden until its first picture is ready, so it opens straight into its theme.
* **A MakeMKV rip could freeze at 0% on a copy-protected disc.** The disc floods MakeMKV's error output with read messages; the app read that output only after the normal output had finished, so once it filled up both sides waited on each other forever. Both are now read at the same time (Full Backup, Movie-Only, and the disc and title scans before them).
* **Desktop icons stopped responding while ArchivSector-OD was minimized** (new in Beta 5: Beta 4 didn't do it). Since the move to .NET 10, the app's page is drawn in a see-through window of its own, which Windows left over the desktop when the app was minimized, so it caught the mouse until the app was restored or closed. It's now hidden while the app is minimized; rips and burns carry on as before.

### ✅ Tested
* **BD-R DL (50 GB) is burned by the own writer:** a 42 GB Blu-ray backup on a Verbatim BD-R DL at 6x, and the disc matched the ISO sector for sector.
* **Blu-ray Full Backup to a single ISO without ImgBurn:** a 38.6 GB Blu-ray was decrypted by MakeMKV and turned into one ISO by ArchivSector-OD itself, and the temporary decrypted folder was cleaned up afterwards.

### ⚠ Known issues
* **DVD-R DL** isn't written by the own writer yet: ImgBurn or Windows takes over for it. (DVD-R DL blanks are rare now; DVD+R DL is written by the own writer.)
* **The start of a BD-R DL's second layer can be hard for some drives to read back.** On the test disc, the verify straight after burning found 23 unreadable sectors just after the layer change in the burning drive, while the same disc read perfectly in another drive. Other programs see the same thing (ImgBurn users report it with Verbatim BD-R DL discs). If a BD-R DL's verify fails only just past sector 12,219,392, check it in another drive before giving up on it.
* **A drive can stop answering when told to start writing on a BD-R DL** (seen once on one of two identical drives, with ImgBurn too). The own writer now stops by itself and says the disc is still blank: try another drive or disc.
* **Closing the app while a rip or burn is running stops it without asking.** Wait for it to finish first (a burn stopped part-way ruins a write-once disc). A warning comes in Beta 6.

### Reporting a problem
Same as before: open an issue on GitHub with **Burn → Drive info → 📋 Copy report**, the disc type and brand, and that day's log from `%AppData%\ArchivSector-OD\Logs`.

---

## v4.0.0-beta4 - 2026-11-06 (pre-release)

The fourth test version of v4.0. Everything below is new since Beta 3. This one is mostly about **music CDs** (reading them exactly, checking them against AccurateRip, making them from your own music files) and **Xbox 360 game discs**.

### ✨ Added
* **🎵 Music CD**, a new Burn mode: make a music CD from **WAV, FLAC, MP3, M4A/AAC or WMA** files. Add them or drop them (or a folder) in, reorder or remove tracks, and edit the names (read from the files' tags, or their file names). Files that aren't CD audio are converted by Windows itself, nothing extra to install. Choose 2-second gaps or none, CD-Text on or off, and the length is checked against 80 minutes. The CD goes to the burn queue (burned and verified there), or you can save its .cue.
* **🎯 AccurateRip**, a new Burn mode: check a music CD you've read against the AccurateRip database, track by track, with how many other people got the same result. The drive's offset is found automatically, both kinds of AccurateRip checksums are used, and CDs with a data track are looked up every way rippers list them. **Read disc** hands a fresh read straight to it.
* **🛡 Secure read** (optional) in **Read disc** and **Copy disc**: the CD is read twice and compared, and any sector that differs is re-read (with the drive's memory cleared) until one version wins a clear majority. Sectors that never settle are counted, listed in the log and shown in amber; in Copy disc they stop the copy, like unreadable ones. On a worn test CD it fixed two tracks that read differently every time.
* **🎚 Read offset for music CDs, set automatically.** Every drive shifts music by a few samples when reading. ArchivSector-OD now corrects it, so a CD read to BIN/CUE matches AccurateRip exactly. The offset is looked up for your drive model in AccurateRip's drive list, learned from an AccurateRip check if your drive isn't listed, or typed in Read disc. Data tracks are never shifted.
* **🎮 Xbox 360 games** (backups of games you own):
  * **.dvd layer break files** (the small file that names a dual-layer image and where its layer change goes, as made by ImgBurn and other tools) can be burned, on the burn screen and in the burn queue.
  * An Xbox 360 game image is **recognised by itself** and gets the right layer break: sector 1,913,760 for XGD2 games, 2,133,520 for XGD3.
  * **The game's security data (SS, DMI, PFI) is checked as soon as the image is picked.** An image with blank security data (a Redump image not yet run through abgx360, or a bad download or unzip) makes a disc the console only plays as a DVD video, so it isn't burned, by any writer, and the burn queue skips it with the reason.
  * **XGD3 games** need more room than a DVD+R DL normally gives. The burn screen checks the disc's capacity, opens **your own copy of the BurnerMAX Payload Tool** (it isn't included with ArchivSector-OD) to raise it, and **🔄 Check again** reads the new capacity. It remembers which of your drives BurnerMAX works on and points you to them.
  * Xbox games are **burned at the slowest speed the disc offers** by default (fast burns are what give "Disc Unrecognizable" on the console). You can still pick another speed.
* **💿 CD-Text** (album, artist and track names on a music CD): **Drive info** shows it, the **drive card** shows it and names the rip "Artist - Album", **Copy disc** keeps it, and the **own writer burns it** from a .cue's TITLE, PERFORMER and SONGWRITER lines, then reads it back and checks it.
* **Hidden tracks before track 1** (the "rewind past the start" bonus track on some CDs) are burned from a .cue (the layout EAC and ImgBurn use) and kept by **Copy disc**.
* **🎞 Movie-Only extracts several films from one disc**, each as its own MKV (double features, collections).
* **Verify disc accepts a .cue** as well as an ISO: it checks the CD's track list against the .cue, compares data exactly, and lines up the music before comparing it (the same check as after a burn).
* **Drag and drop on the burn queue:** drop ISOs, .cue files, .dvd files or a folder of them from Explorer. Other files are skipped and listed.
* **The burn queue is kept between runs:** the images still to burn come back when the app starts. Images that were moved or deleted are left out and noted.
* **📜 Live log** in the Burn tab: every drive's log lines as they happen, marked I/W/E (errors red, warnings amber, a passed verify green), with a drive filter, Copy and Clear. It opens whenever the Burn tab is shown; **Settings → "Open the Live log whenever the Burn tab is shown"** turns that off.
* **📄 Open log** button in the Burn tab, and the log now opens **easier to read**: one block per job (a burn, a queue, a verify, an erase…), newest job first, with I/W/E marks. The saved log file itself is unchanged.

### 🔧 Changed
* **Read disc saves music, mixed-mode and Enhanced CDs as .bin + .cue**, with CD-Text and sessions, named from the CD-Text.
* **PS1 games and Video CDs** (CDs with a "mode 2" data track) are read and copied as **.bin + .cue** instead of an ISO, so the video and XA audio sectors an ISO can't hold are kept.
* **The burn queue's speed list shows real speeds** (16x, 12x, 8x…) offered by the blank in the chosen drive, instead of Fastest / Middle / Slowest. Each disc gets the chosen speed, or the nearest slower one it offers.
* **ArchivSector-OD's own writer reads the ISO ahead into an 80 MiB buffer**, filled before the first write, so a burner with a small buffer never has to wait for the hard drive and stop the laser mid-burn. The log says whether the buffer ever ran dry.
* **The tray is opened and closed before verifying**, so the disc is read back fresh instead of from the drive's memory. A tray that won't close by itself is waited for.
* **The BIN/CUE verify is sturdier:** a sector that doesn't match is re-read on its own, after clearing the drive's memory and then at 8x, before it's counted as bad. The log and Verify disc list which sectors are bad.
* The burn queue says "images" instead of "ISOs" when it holds BIN/CUE or .dvd files.

### 🐛 Fixed
* **A file dropped on the window** (outside the burn queue) opened in place of the app.
* **The CD-Text check after burning** reported a difference for a long dash or curly quotes, which a CD can't hold. It now compares the text as it's actually written to the disc.
* **A white or navy flash** when the app started.
* **When the own writer couldn't start and ImgBurn couldn't burn the disc either**, the message still said ImgBurn had burned it. It now says neither could, and why.
* **A .dvd layer break file handed to ImgBurn** was refused ("isn't a disc image made of whole 2 KB sectors") before ImgBurn even opened.
* **A DVD-RW quick-formatted by Windows** ("Like a USB flash drive") now gets the erase advice straight away, instead of a pointless ImgBurn attempt.

### ✅ Resolved from Beta 3
* **Copy disc now keeps CD-Text and hidden tracks before track 1**, both listed as known issues in Beta 3.

### ⚠ Known issues
* **DVD-R DL** isn't written by the own writer yet: ImgBurn takes over for it. DVD+R DL is written by the own writer, Xbox games included. **BD-R DL** (50 GB) is written by the own writer like any BD-R, but it hasn't been tested on a real disc yet.
* **BurnerMAX only works on some drives**, and it has to be run by you. XGD2 and XGD3 games burned by the own writer have been tested on a console. For XGD3 discs, Verbatim-quality media and letting the verify finish are recommended: a cheaper disc that boots can still have a few unreadable spots later on.
* **An XGD3 disc (burned with its capacity raised) can't be verified in every drive.** An ASUS BW-16D1HT reads it with the blank disc's original layer size, so from sector 2,086,912 on it returns the wrong part of the disc and the verify reports millions of differences, even on a good disc. The drive that burned it (a DRW-24F1ST here) reads it correctly, and so does the verify straight after burning.
* **A DVD-RW in "overwrite" mode** (formatted that way by another program) needs a quick erase before burning. Windows' "Like a USB flash drive" format leaves it only partly formatted, and writing over a fully formatted one directly hasn't been tested on a real disc yet.

### Reporting a problem
Same as before: open an issue on GitHub with **Burn → Drive info → 📋 Copy report**, the disc type and brand, and that day's log from `%AppData%\ArchivSector-OD\Logs`.

---

## v4.0.0-beta3 - 2026-10-30 (pre-release)

The third test version of v4.0. Everything below is new since Beta 2.

### ✨ Added
* **💿 Enhanced CDs / CD-Extra** (music, then a data session with videos or extras, common on music CDs from about 1996 to 2005). **🔁 Copy disc** reads both sessions, and **ArchivSector-OD's own writer burns a two-session BIN/CUE**: the music session is left open, the data session is added exactly where it belongs, and the disc is closed. The verify checks both. A copy's .cue marks the sessions the same way ImgBurn does, so ImgBurn can burn it too.
* **🧽 DVD-RW erasing by ArchivSector-OD itself**, with the drive's own erase command: a **quick erase takes about a minute** (it used to need a full erase of up to an hour before the own writer could burn the disc), and a **full erase about 15 minutes**, now with a real progress bar. After an erase the disc is checked: if the drive stopped early, you're told the old contents are still there instead of "blank".

### 🔧 Changed
* **The own writer burns a quick-erased DVD-RW** ("disc at once", the way ImgBurn does), so a used DVD-RW only needs the one-minute quick erase.
* **🔁 Copy disc reads CDs about 7 times faster.** A slower speed left over from an earlier burn could stay in force; the drive's full speed is now restored before reading (a 66-minute game CD: 14 minutes 37 seconds before, 2 minutes 5 seconds now). The log shows the reading speed as it goes.
* **A DVD-RW in "overwrite" mode** (formatted that way by another program) is now written over directly by the own writer, like a DVD+RW, with no erase needed. This hasn't been tested on a real disc yet.

### 🐛 Fixed
* **An erase could freeze and stop part-way** when another drive was used at the same time (choosing an ISO for it, or burning in it): the progress stood still for minutes and the disc wasn't erased. Progress is now read the way ImgBurn reads it, and two drives can erase and burn side by side.
* **When ImgBurn took over a BIN/CUE burn, it refused the .cue** ("isn't a disc image made of whole 2 KB sectors"). ImgBurn now gets BIN/CUE images, and its result says "image" instead of "ISO".
* **The verify could misjudge where the music sits on a disc** when a track repeats exactly (a test tone), and report sectors that don't match. It now looks for the smallest shift first.
* Small log fixes: a single copy is logged as "Copy:" (not "Copy (the copy):"), and a BIN/CUE's real file size is logged.

### ⚠ Known issues
* **Dual-layer DVD-R DL and BD-R DL** aren't written by the own writer yet: ImgBurn takes over for those.
* **Copy disc** doesn't copy a CD with a hidden track before track 1, or the album and track names stored on some CDs (CD-Text), yet.

### Reporting a problem
Same as before: open an issue on GitHub with **Burn → Drive info → 📋 Copy report**, the disc type and brand, and that day's log from `%AppData%\ArchivSector-OD\Logs`.

---

## v4.0.0-beta2 - 2026-10-28 (pre-release)

The second test version of v4.0. Everything below is new since Beta 1.

### ✨ Added
* **💿 Burn BIN/CUE CD images with ArchivSector-OD's own writer.** Pick a **.cue** on the burn screen (or add it to the burn queue) with a blank CD-R or CD-RW in the drive. It's burned "session at once", the way ImgBurn burns BIN/CUE: data tracks, music tracks, one .bin per track (as Redumper writes them) or one for the whole disc, and track gaps. Music can also come from **.wav** files (CD-quality, 44.1 kHz 16-bit stereo). The verify compares every data sector exactly, and lines up the music first (every drive shifts it by a few samples) so a shift alone isn't counted as a fault. A .cue with FLAC or MP3 files explains how to convert them, or ImgBurn takes over.
* **🔁 Copy disc**, a new Burn mode: make an exact copy of a disc, verified. **Data discs** (as an ISO), **music CDs**, and **CDs with data and music tracks** (many games), which are read to a temporary .bin + .cue with their track gaps. Use **one drive** (it ejects the original and asks for a blank) or **two**, and make **up to 10 copies**. The temporary image is deleted afterwards, or kept if a copy didn't verify, so you can check it or burn it again without re-reading the original.
* **🧽 Erase for BD-RE and DVD+RW**, done by ArchivSector-OD itself: a quick erase wipes the start and end of the disc in seconds; a full erase also writes zeros over every sector, and can be stopped safely.
* **Drive Bays tab:** the ⏏ Eject / Close Tray button follows the real tray (even with the drive's own button), and a blank disc shows **who made it and its write speeds**.

### 🔧 Changed
* **The burn queue takes BIN/CUE images** as well as ISOs (they need a blank CD).
* **The verify shows the live speed** (over the last few seconds), so you see straight away if a drive slows down.

### 🐛 Fixed
* **The verify after a slower burn crawled along at the burn speed.** The drive is now set back to full speed once writing is done, and Verify disc sets it to full speed when it starts.

### ✅ Resolved from Beta 1
* The **CD-RW verify failures** listed as a known issue in Beta 1 were traced to a damaged image file, not to the drive or the discs: the same drive and CD-RWs burn and verify a full disc perfectly with a good image.

### ⚠ Known issues
* **Dual-layer DVD-R DL and BD-R DL** aren't written by the own writer yet: ImgBurn takes over for those.
* **A DVD-RW in "overwrite" mode** needs a full erase before the own writer can burn it.
* **Copy disc** doesn't copy CDs with more than one session (CD-Extra / Enhanced CD) or with a hidden track before track 1 yet.

### Reporting a problem
Same as Beta 1: open an issue on GitHub with **Burn → Drive info → 📋 Copy report**, the disc type and brand, and that day's log from `%AppData%\ArchivSector-OD\Logs`.

---

## v4.0.0-beta1 - 2026-10-27 (pre-release)

A test version of v4.0. Everything below is new since v3.4. Please report anything odd (see **Reporting a problem** at the end).

### ✨ Added
* **🔥 A new Burn tab**, with every disc recorder, the disc in each one, and five modes:
  * **Write:** burn ISOs, one at a time or as a queue.
  * **Build ISO:** make an ISO from a folder. It suggests the smallest disc that fits and pads the ISO to fill it exactly, and files of 2 GB or more are handled automatically.
  * **Read disc:** copy a data disc to an ISO (movie discs and music CDs are left to the drive bays).
  * **Verify disc:** compare a disc with its ISO, sector by sector, for discs burned earlier or by another program.
  * **Drive info:** everything the drive says about itself and the disc in it: what it can write, the disc's maker code and **who made it**, its write speeds, its exact size. **📋 Copy report** puts it on the clipboard.
* **ArchivSector-OD's own writer.** The app now talks to the drive itself instead of going through Windows or ImgBurn, and uses the whole disc. It writes **CD-R, CD-RW, DVD+R, DVD+R DL, DVD+RW, DVD-R, DVD-RW, BD-R and BD-RE**, and it's the default. If it can't burn a disc (a type it doesn't write yet, or a drive it can't open), **ImgBurn takes over automatically**, or Windows without ImgBurn. You can still pick ImgBurn or Windows yourself, and your choice is remembered. Stopping a burn on a BD-RE or DVD+RW is harmless: the disc can simply be written again.
* **Write speed choice:** the burn screen lists the speeds your drive offers for the disc in it, with **Fastest** as the default. The burn queue offers Fastest, Middle or Slowest, picked for each disc.
* **📚 Burn queue:** several ISOs burned one after another on one drive. After each disc it's verified, can get a disc health check, is ejected, and the next one starts when you put in a blank. Stop after the current disc, or stop now.
* **Disc health check after burning** (optional), on the burn screen and in the queue.
* **🧽 Erase** for CD-RW and DVD-RW (quick or full). BD-RE and DVD+RW don't need erasing: they're written over.
* **Drive cards look after themselves:** the ⏏ Eject / Close button follows the real tray, even when it's opened with the drive's own button or pushed shut by hand, and the card re-reads the disc by itself. The cards also show the disc's maker and write speeds.
* **TargetFill: 💿 Use the blank disc in drive…** measures the exact size of the blank disc in a drive and fills to it.
* **🎨 Themes:** eleven themes (Midnight, Nova, Console, Studio Light, Rack, Library, Swiss, Power Table, Neon, Catalog and Big Tiles), each with its own colours, fonts and corners. Plus **holiday themes** that come on by themselves for their week: 🎃 Halloween, Remembrance Day, 🎄 Christmas, 🍁 Canada Day and Independence Day. Pick your usual theme during that week and it stays; untick **Switch to holiday themes automatically** to turn them off.
* **A tidier top bar:** the tabs, the Unattended switch, and small icon buttons for History, ISO Verifier, Theme and Settings. Create Desktop Shortcut has moved to Settings.

### 🔧 Changed
* **Clearer messages when a disc fails while burning:** what happened in plain words, and what to try (another disc, a slower speed, or another drive).
* **Movie artwork (TMDB):** a film whose title matches exactly now comes first, ahead of sequels and spin-offs ("Jumanji" finds *Jumanji*, not *Jumanji: Open World*).
* **TargetFill's CD-R size** is now 736,960,512 bytes (359,844 sectors), what a blank 80-minute CD-R really holds. It was 5 sectors too big.

### 🐛 Fixed
* **Dark, hard-to-read text** in some places on the dark themes.
* **An erased BD-RE still showed "Has data"**, and a BD-RE showed the smaller Windows size instead of the whole disc.
* **A finished (closed) CD-RW or DVD-RW showed as "Not writable"** and couldn't be erased.

### ⚠ Known issues
* **CD-RW written over several times** may fail its verify in some drives (seen on old stock Verbatim High Speed CD-RW: first burns verify, rewrites can fail near the outer edge, with ImgBurn too). Try the disc in another drive, and use CD-R for anything important.
* **Dual-layer DVD-R DL and BD-R DL** aren't written by the own writer yet: ImgBurn takes over for those.
* **A DVD-RW in "overwrite" mode** needs a full erase before the own writer can burn it.
* The own writer has been tested on an **ASUS BW-16D1HT**. Other drives should work the same way, and that's exactly what this beta is for.

### Reporting a problem
Open an issue on GitHub (there's a bug report form) and include:
* your **drive model and firmware**: **Burn → Drive info → 📋 Copy report** gives you both, plus the disc's details;
* the **disc type and brand**;
* the **log** for that day, from `%AppData%\ArchivSector-OD\Logs`.

---

## v3.4 - 2026-10-17

### ✨ Added
* **Shortcut check:** if a Desktop, Start Menu or taskbar shortcut opens an older copy of ArchivSector-OD (one the updater doesn't reach, like an old folder in Downloads), the app offers to point it to the copy you're running. The older copy isn't deleted, and "No" is remembered.
* **New TargetFill disc size: "Blu-ray BD-25 (Windows burn)"** (24,220,008,448 bytes), exactly what Windows' own burning engine can write to a BD-R. Fill or pad to 100% and burn without ImgBurn.
* **🔎 Look up Title ID** for Xbox 360 dumps that couldn't be named automatically: searches the web for the game's Title ID (and copies it), so you can find the name and type it in.

---

## v3.3 - 2026-10-15

### ✨ Added
* **🔥 Burn ISOs to blank discs, right from the drive bay.** Put a blank CD-R, DVD±R or BD-R in a drive and its bay shows the disc type and free space, with a **Burn an ISO to this disc** button.
  * **Choose how to burn:** **ImgBurn** (picked automatically when it's installed) or **Windows' built-in burning engine** (nothing to install, progress shown in the bay). Your choice is remembered.
  * **Uses the whole disc with ImgBurn.** Windows keeps 768 MB of every BD-R spare for error handling, so a full BD-25 (25,025,314,816 bytes) can only be burned with ImgBurn. The bay shows both sizes, and an ISO that only fits with ImgBurn gets ImgBurn picked for it.
  * **Verify after burning:** the disc is read back and compared with the ISO byte for byte (by the app with Windows, or by ImgBurn's own verify with ImgBurn), so you know it's perfect before it goes on the shelf.
  * **Optional: move the ISO to the Recycle Bin** once the disc is burned and verified (only after every byte matched).
  * The PC is kept awake while burning, the bay is locked during the burn, and every burn is recorded in History.
* **📀 Pad existing ISOs** (TargetFill tab): add one or many ISOs and they're padded, one at a time with progress bars, to exactly 100% of the disc size you pick, by adding empty space at the end. Nothing inside an ISO moves, so movies and games still play. Make padded copies (recommended, originals untouched) or pad the originals instantly, and **↺ Remove padding** takes it back off.
* **📄 Saved logs:** everything the drive bays, TargetFill and burning report is saved to `%AppData%\ArchivSector-OD\Logs` (one file per day, kept for 30 days), so you can look back after closing the app. Each bay has an **Open log** button.
* **Better crash reports:** `%AppData%\ArchivSector-OD\crash.log` now also records errors inside the app's screens, the screen's browser view failing, and the app closing unexpectedly (with what Windows recorded about it).
* **Smarter movie search (TMDB):**
  * A year in brackets picks that year's film: "One Hundred and One Dalmatians (1961)" finds the 1961 film, not the 1996 remake.
  * Titles with numbers are also searched with the number in words: "101 Dalmatians" finds both films, and "Ocean's 11" also finds "Ocean's Eleven" (1960).
  * Up to 20 results instead of 10.

### 🐛 Fixed
* **The app froze for a few seconds when a disc was inserted or a tray was closed,** until the drive worked out what was in it. Drives are now checked in the background, so the window stays responsive.
* **A blank disc couldn't be ejected** with the bay's Eject button (Windows' normal eject does nothing for a disc with no file system), and the button could get stuck saying "Close Tray".

---

## v3.2 - 2026-10-13

### ✨ Added
* **Game dumps name themselves.** When a dump finishes and you haven't typed a name, it's renamed automatically (file and folder):
  * **Any console:** if the dump matches an imported Redump DAT, it gets Redump's exact name, e.g. "NHL 13 (USA, Europe) (En,Fr,De,Sv,Fi,Ru,Cs)".
  * **Original Xbox:** even without a Redump match, the real game name is read from inside the dump (e.g. "Madden NFL 2002").
  * **Xbox 360:** the game's Title ID and disc number are shown in the log. Xbox 360 games store their name encrypted, so 360 names come from Redump's Xbox 360 DAT (free from redump.org, imported in Settings).
* **Cover art for games:** once a game is named, its cover is fetched automatically from RAWG (needs a free RAWG key in Settings).
* A name you type in the bay's name box before or during the dump always wins.

### 🐛 Fixed
* The Disc health check button showed an empty box instead of its icon on some versions of Windows.

---

## v3.1 - 2026-10-12

### ✨ Added
* **🩺 Disc health check** in every drive bay. It reads every sector of the disc and shows, live, how fast each part of the disc reads, from the inner edge to the outer edge: green for good, amber for slow, red for unreadable. Slow areas are often the first sign of wear, dirt or a disc starting to fail, long before files stop opening. When it finishes, you get a verdict: **Healthy**, **Readable, with slow areas** or **Damaged**.
  * Works on Blu-ray, DVD and CD, including music CDs, and PS1 and other mixed CDs, which are read in raw mode like Redumper does.
  * A report listing the exact damaged areas and the read speed across the disc is saved to `%AppData%\ArchivSector-OD\HealthReports`, and the check is recorded in History.
  * Read-only: nothing is ever written to the disc. It can be stopped at any time, and the bay's rip buttons are locked while it runs.
* **📚 Batch TargetFill:** queue several folders in the TargetFill tab and build all their ISOs (or pad them all) in one go, with each folder named after itself. A folder that fails is marked and the batch carries on with the next one.

### 🐛 Fixed
* **Generate .ISO Image could fail** with "The process cannot access the file … because it is being used by another process" (v3.0). Windows' disc image builder was still holding the filler file when TargetFill resized it to fill the disc to exactly 100%. ISOs now build reliably and still come out exactly the disc's size.
* Temporary files from ISO builds are now cleaned up reliably.

### 🔜 Coming next
* Burning straight to a drive, blank-disc detection in the drive bays, and checking a disc right after it's burned.

---

## v3.0 - 2026-10-09

### ✨ Added
* **TargetFill is now built into ArchivSector-OD, with every feature of TargetFill Pro v3.0.4.** A new **🎯 TargetFill** tab (next to **💿 Drive Bays** in the header): pick a folder and a disc size, and it pads the folder so the disc is filled to exactly 100%, with filler at the start (lead-in) and/or end (lead-out) and your data in the middle tracks.
  * Presets for CD-R 700 MB, DVD-5, DVD-9, BD-25, BD-50, BD-100 and BD-128, USB/drive sizes from 16 GB to 2 TB, and a **Custom Size** for each.
  * Placement modes: **Dual-Part Split** with TargetFill Pro's split balance (Balanced 50/50, Outer Rim 25/75, Golden Sec 33/67, Inner Hub 75/25, Lead-In 10/90, or any value on the slider, with live Beginning/End sizes), **Single: End** and **Single: Start**, plus a live **radial track preview** (a drive bar for USB).
  * **Generate .ISO Image** builds a ready-to-burn image with Windows' built-in IMAPI2, padded to the exact disc size, plus a printable **disc label**. A folder too big for one disc is split into several ISOs (after showing what goes on each disc), each filled to 100% with a "DISC 1 OF N" label. If the folder has `Disc_01`, `Disc_02`… folders, it offers to build one ISO from each. Your files are hard-linked into a temporary staging folder (instant, no extra space) or copied when that isn't possible, and are never changed.
  * **Generate Split Filler** pads the folder itself, ready to burn with any software. For USB sticks and drives it fills up to the size you picked (or the free space), in files under 4 GB, with **Virtual (Sparse)** or **Physical (Blocks)** writing. **Clean Fillers** removes everything TargetFill added.
  * **🔥 ImgBurn** opens ImgBurn in Build mode with the folder's contents, UDF 2.60 and your volume label already set.
  * **Expert Mode** with all of TargetFill Pro's advanced options: pre-flight path scanner, LBA zone report in the manifest, audio cues, **Auto-Span** (copy an oversized folder into padded `Disc_01`, `Disc_02`… folders, or build the ISOs directly), real **PAR2 recovery files** (needs `par2.exe`), stealth filler names, random-data filler, the searchable disc library catalog and the on-disc `Verify_Disc.bat` verifier. Also **Export Disc Label** and **Export Jewel Case / Inlay** images, **View Disc Library Catalog**, and the right-click menu switch.
  * **Right-click menu:** "TargetFill (ArchivSector-OD)" on folders in File Explorer (turned on from Expert Mode; on Windows 11 it's under Show more options). It opens a TargetFill-only window with that folder, with no drive bays, so it never rips or updates alongside the main window.
  * A **❔ Instructions** page with TargetFill Pro's step-by-step multi-disc workflows.
  * All TargetFill choices are remembered between runs.
* **"💿 Make archival backup disc"** on every drive bay after a successful rip: opens TargetFill with that rip's folder, ready to burn a padded, self-verifying backup copy.
* TargetFill backups are recorded in **History** next to the rips, as "TargetFill backup (BD-25)" and so on.

### ⚙️ Changed
* Folders are fully compatible with the standalone TargetFill Pro: the same filler file names, hidden `.targetfill_generated` tracking file, manifest format, `Verify_Disc` scripts, PAR2 file names, label images and `TargetFill_DiscCatalog.csv` (including the shared master catalog in `%LOCALAPPDATA%\TargetFillPro`). A folder prepared by either one can be cleaned or rebuilt by the other.
* Discs are filled closer to 100% than TargetFill Pro managed. ISO images are measured as they're built and the filler is trimmed to the exact sector, so they come out 100% full. Padded folders now keep only the space the file system really needs, which works out to about 99.7% full on a CD and 99.9% on DVD and Blu-ray. The DVD-5 and DVD-9 presets now use the real recordable sizes (the smaller of the + and − formats, so an image fits both).
* The updater waits while a TargetFill job is running, and asks you to close any other ArchivSector-OD window first.

### 🐛 Fixed
* Turning Unattended Mode on or off, changing the theme, or saving Settings no longer overwrites drive bay names and OmniDrive confirmations saved since the app started.

---

## v2.4.1 - 2026-10-07

### ⚙️ Changed
* After a successful CD dump, the raw `.scram` and `.state` files are deleted automatically. Together they're about the size of the whole disc and are only needed to rebuild the image, which is already done (`.bin` + `.cue`). The small files (`.log`, `.toc`, `.fulltoc`, `.subcode`) are kept for verification and Redump submissions.

### 🐛 Fixed
* A CD read with damaged sectors made Redumper's `split` step stop with "data errors detected", and the dump failed. The app now runs Redumper's `refine` step, which re-reads only the damaged sectors, and then tries `split` again (the same dump → refine → split order Redumper's own full mode uses). If the disc still can't be read, it says so and suggests cleaning the disc; the `.scram` is kept so nothing is lost.
* CD dump error messages showed the start of Redumper's output and cut off the actual reason. They now show Redumper's last `error:` line.

---

## v2.4 - 2026-10-07

### ✨ Added
* PC game discs and other data discs the app doesn't recognize can now be dumped: the 🎮 Game Disc / Raw ISO button is no longer disabled for them, and so is the File name box. Dumps go into `Games\PC_and_Other\` (or the bay label's folder). Unrecognized discs are never auto-started, only dumped on a click.
* Music CDs can be dumped as an exact copy (`.bin` per track plus a `.cue`) into their own top-level `Music_CDs\` folder, recorded in History as "Audio CD". This isn't a music rip -- for playable FLAC/MP3 files, use a dedicated ripper. Music CDs are recognized by any `.cda` track file or the "Audio CD" label, with a backup check of Redumper's track list after the dump (all audio tracks = music CD).
* Data discs that hold music files (e.g. a burned CD of MP3s) also go into `Music_CDs\`, recorded as "Music CD (files)". A disc counts when at least 80% of its files are audio files (cover art, playlists and the like are ignored).

### 🐛 Fixed
* CD dumps were always reported as failed. For CDs, Redumper's `dump` step only writes the raw read (`.scram` and friends) and no image, while the app looked for an `.iso`. When a dump leaves a `.scram`, the app now runs Redumper's `split` step and uses the resulting `.bin`/`.cue` (the largest `.bin` is hashed and checked against Redump). This affected PS1 games and every other CD.

---

## v2.3 - 2026-10-05

### ✨ Added
* PlayStation 4 discs are recognized as game discs (a `PS4` folder next to `app` or `bd`). Before, they were classified as Unknown and every rip button stayed disabled. The bay shows "PlayStation 4", the serial from the `app\<serial>` folder (e.g. `CUSA-36842`) and the real game name from `bd\param.sfo`, the ISO is named after the game, and dumps go into `Games\PlayStation 4\`.
* Xbox One discs are recognized as game discs (an `MSXC` folder). The real game name is read from `MSXC\Metadata\catalog.js`, with " (Disc N)" added for multi-disc games so each disc gets its own name, and dumps go into `Games\Xbox One\`. Xbox One discs have no serial like PlayStation discs, so that stays blank. Xbox Series X|S discs likely use the same layout and would show as Xbox One.
* PS4 and Xbox One dumps are encrypted exact copies of the disc, for preservation and Redump verification; they can't be played or installed directly. The README says so.

* **One-click updates.** The app checks GitHub for a newer release when it starts (a few seconds after opening, silently if there's nothing new or no internet). If there is one, it asks; on **Yes** it downloads the release zip, checks it against GitHub's SHA-256 checksum, closes, installs the new files and reopens by itself. Check for Updates in Settings offers the same. It won't update while a rip or checksum is running, backs up the app folder first and restores it if installing fails, and leaves settings, history and artwork (in `%AppData%`) untouched. If the app's folder can't be written to (e.g. Program Files), it offers the download page instead. Turn the startup check off with "Check for updates when the app starts" in Settings. Updating *to* v2.3 is still done by hand, since older versions don't have this.
* Original Xbox discs are recognized as game discs before the dump. On a PC drive they only show a small video partition (a `VIDEO_TS` folder), so they were taken for DVD movies. The app now spots the factory timestamp volume label they use (month + 11 digits, e.g. `SEP13011042072`) and shows "Original Xbox" right away; a disc with only a tiny `VIDEO_TS` (under 50 MB) is treated as a game disc and identified from Redumper's log after the dump.

### 🐛 Fixed
* An Xbox disc dumped through the DVD menu's Raw Sector ISO option is now recognized from Redumper's log ("XGD detected") and moved from `DVD_Movies` into `Games\Original Xbox\` or `Games\Xbox 360\`.
* Saved artwork was looked up by the disc's volume label, so the last game saved under a generic label such as `DVD_ROM` showed its cover for every disc with that label. Discs with a generic label (`DVD_ROM`, `PS4VOLUME`, `XBOX360` and similar) now look up saved art by their serial, or skip it when there's no serial.

---

## v2.2 - 2026-10-05

### ✨ Added
* Original Xbox and Xbox 360 discs are now identified after the dump. Windows can't see their game files, so they can't be identified beforehand, but Redumper can read them on a supported drive (e.g. OmniDrive firmware) and writes `XGD detected (version: N)` to its log. After each game dump the app reads that line (XGD1 = Original Xbox, XGD2/XGD3 = Xbox 360), shows the console on the drive bay, records it in History, and moves a dump that landed in `Games\General_Games\` into `Games\Original Xbox\` or `Games\Xbox 360\`. Dumps in a folder chosen by a bay label, or with Auto-categorize off, are left where they are.
* When Redumper reports an Xbox security sector as incomplete, the log notes that the game data was dumped but the dump may not match Redump's database.

---

## v2.1 - 2026-10-01

### ✨ Added
* Game discs are now identified by console from their own files, the same way v1.1 did. PlayStation 1, 2 and 3 discs are recognized automatically. The console and the game's serial number (e.g. `SLUS-20062`, `BLUS-30001`) show on the drive bay, and game dumps go into `Games\<console>\` when the bay has no custom label. A bay label still wins, and discs that can't be identified still go to `Games\General_Games\`. Original Xbox and Xbox 360 detection is included too, but it only works when the drive can see the disc's game files, which a standard PC drive usually can't, so those discs normally show up as unrecognized.
* Game discs: a "File name" box on the drive bay. Type a name before the dump starts to use it instead of the disc title, or change it while a dump is running (including one that Batch Queue Mode or Unattended Mode started on its own) and it's applied when the dump finishes. After a dump, type a new name and click **Rename** to rename the folder and all its files; the History record is updated to match.
* Archival History: a new Serial ID column, filled in for PlayStation games (Xbox discs have no readable serial). Game rips record their console as the System, so the "By System" stats count PS1, PS2 and PS3 separately. The AACS Version column is now filled in for Blu-ray rips, and the filter also searches serial numbers.

### ⚙️ Changed
* The history file now uses the same columns, in the same order, as v1.1 ("Serial ID" added, "Output Path" renamed to "ISO File Path"). A history file from v2.0 is converted automatically the next time a rip is recorded, and a copy of the original is kept as `history.csv.v2.0-backup`.

### 🐛 Fixed
* Tool paths pasted into Settings with quotation marks around them (which Windows adds when you use "Copy as path", e.g. `"C:\redumper\redumper.exe"`) were quietly ignored, so the app fell back to searching the usual install locations instead. The quotes are now removed when you click Save Preferences, for the output folder and all four tool paths.

---

## v2.0 - 2026-09-29

### 🔖 Version
* Bumped from v1.1 to v2.0 for a complete rewrite: the app is now built in C# (.NET 8) as a WPF desktop app with a Blazor Hybrid interface, replacing the Python/Tkinter version. Everything in v1.1 was carried over; the differences are listed below. The Tkinter scroll-tearing workarounds from v1.1 no longer apply, since the interface no longer uses Tkinter.

### ✨ Added
* Movie-Only MKV: the output file name can now be edited in the track picker before extraction starts. MakeMKV still writes its own file name, which is renamed to the chosen one when it finishes.
* Movie-Only MKV output now always gets SHA1/MD5 checksums (the Redump match is still reported as "N/A (re-muxed)").
* Automatic LibreDrive confirmation: when MakeMKV reports "Using LibreDrive mode" during a rip, the drive bay shows "✓ LibreDrive mode (MakeMKV)" and notes it in the log.
* Metadata search: common disc-label abbreviations are expanded before searching (XMAS → Christmas, VOL → Volume, PT → Part, COLL → Collection), and a TMDB search that finds nothing is retried with up to three shorter versions of the title.
* Metadata search window: attribution links for TMDB and RAWG, as their terms of use require.
* Settings: a "Play a sound when a rip completes" checkbox (the sound was always on in v1.1, with no way to turn it off in Settings).
* Archival History: the filter also matches Drive Model.
* Startup: the config folder is created when the app starts, with a visible warning if that fails, instead of failing silently on the first save.
* The main window opens maximized.
* Settings: a "Check for Updates" button that checks GitHub for a newer release and offers to open its download page. It only reports; it never downloads or replaces files itself.

### ⚙️ Changed
* Blu-ray and 4K UHD rips now go into a `BluRay_Movies` folder instead of `Movies`, so it's clear next to `DVD_Movies`. Existing rips in `Movies` aren't moved; rename that folder yourself to keep everything together.
* Full backups (Blu-ray backup, DVD MakeMKV backup, DVD raw ISO) are now sorted into size folders (`BD-25`/`BD-50`/`DVD-5`/`DVD-9`) whenever Auto-categorize is on, not only in Unattended Mode, so attended and unattended backups end up in the same place.
* Movie-Only MKVs now go into their own `MKV` folder (e.g. `BluRay_Movies\MKV\Movie Name\`), so they don't mix with full backups, and a backup and an MKV of the same movie no longer trigger the duplicate warning.
* Batch Queue Mode's queued drives are shown with a banner on each waiting drive bay, plus a queued count in the footer, instead of a separate strip above the footer.
* After an attended rip, the result shows in the drive bay and the 📂 Output Folder button opens it, instead of an "Open this folder?" pop-up.
* Game dumps go into `Games\<bay label>\` when the bay has a custom label, otherwise `Games\General_Games\`. v1.1 could also fall back to the disc's detected system name, which this version doesn't extract.

### 🐛 Fixed
* Tray eject could report success without the tray actually opening, when Windows couldn't get an exclusive lock on the drive (often because the app's own drive polling had it open). The lock is now retried, and the log says exactly which step failed.
* The Eject / Close Tray button now follows the tray's real state: Eject is always available (including on an empty drive), and Close appears only once the tray is open.
* Retry Last Rip now goes through Multi-Drive Batch Sync's concurrent-rip limit, like every other way of starting a rip.

### 🗑️ Removed
* iTunes movie search, which v1.1 used when no TMDB key was set. In testing it returned no movie results at all, even for titles Apple sells. Movie artwork now needs a free TMDB API key; without one, auto-fetch is skipped with a note in the log.
* The read speed profile setting (Max / 8x / 4x for Redumper), which only existed in v1.1's config file with no Settings control. Dumps always run at the drive's full speed.
* The file naming pattern setting (`{Title}`, `{System}`, `{Serial}`), which also only existed in the config file. Output is always named after the disc title, falling back to a drive-letter and timestamp name when the disc has no usable title.

### ⚠️ Known Differences
* Disc serial numbers aren't extracted yet, so they aren't recorded in the history, and cached artwork is keyed by disc title instead of serial number.

---

## v1.1 - 2026-09-08

### 🔖 Version
* Bumped from v1.0 to v1.1 — first versioned release since Multi-Drive Batch Sync, the Unattended Mode overhaul (auto rip-mode, destination, naming, duplicate handling, and preflight confirmations), and the fixes below. Everything in this entry shipped under the old v1.0 label with no version bump at the time; this is the catch-up marker so future changes have an actual baseline to diff against instead of everything sitting under "1.0" indefinitely.

### 🐛 Fixed
* Replaced the failed event-loop fixes for scroll corruption with one that targets the actual mechanism. Confirmed via a second screen recording that `update()` didn't resolve it either — the corruption (white-striped or solid-color buttons with missing text) only ever appeared on whichever card was currently straddling the canvas's top clip boundary *while it was still moving*, and cleared the instant the scroll settled. That's Windows mis-painting a partially-clipped native child window during rapid repositioning — a rendering-layer issue neither `update_idletasks()` nor `update()` could touch, since both only affect Tk's own event queue. Fixed by locking `yscrollincrement` to one full card row's height (recomputed on every `bays_container` resize, so it tracks a card's log console expanding too), so every mouse-wheel scroll jumps straight to the next row boundary instead of passing through many small partially-clipped positions on the way. Not yet re-confirmed against a third recording. Known residual gap: this only covers mouse-wheel scrolling (`yview_scroll`) — dragging the scrollbar thumb directly (`yview_moveto`) isn't affected by `yscrollincrement` and could still land mid-row.
* Escalated the scroll-tearing fix from `update_idletasks()` to `update()` on all three scrollable canvases (main bays grid, Settings, MKV track picker) — reported as still occurring after the `update_idletasks()` attempt. Reasoning: `update_idletasks()` only processes Tk's own queued idle/geometry callbacks; it never touches the Windows-level paint/move messages for each drive bay card's embedded child window, which is the actual bottleneck when several mouse-wheel events queue up faster than Windows can finish repositioning/repainting each card. `update()` forces the full pending event queue to process, including that OS-level step. Guarded against reentrancy on the main bays canvas, since `update()` can itself process a second queued-up wheel event and re-enter the same handler before the first call returns. Not yet confirmed fixed — still needs a real run to verify.
* Confirmed the reported "screen tear" via frame-by-frame analysis of an actual screen recording (not assumed from the description) — it's a real Tkinter rendering lag, not just a subjective visual complaint. Drive bay cards are deeply nested Frames embedded in the bays canvas via `create_window`, not lightweight canvas-drawn shapes; scrolling fast enough queues mouse-wheel events ahead of Tkinter finishing each card's redraw, so for several frames at a time some cards showed blank space where their Optical Media Readout panel or Process Telemetry log should be, until the redraw caught up. Fixed by forcing `update_idletasks()` after every scroll step on all three scrollable canvases (main bays grid, Settings, and the MKV track picker), so redraws can't fall behind a burst of scroll events. Distinct from, and in addition to, the DPI-awareness fix below — that one addresses OS-level compositor stretching, this one addresses genuine Tk widget redraw lag; both could plausibly contribute to the same reported symptom.
* No Windows DPI awareness declared anywhere in the app — reported as a ~1 second screen-tearing effect while scrolling, on both the .py and the compiled .exe. Without declaring it, Windows renders the app at a virtualized resolution and has the OS compositor stretch that bitmap to match the display's actual scale factor (125%/150% is the norm on most modern displays); scrolling fast enough for Tkinter to redraw ahead of that stretched copy catching up is what showed up as tearing. Fixed with `SetProcessDpiAwareness(2)` (falling back to the older `SetProcessDPIAware()` on pre-8.1 Windows) called before any Tk window is created. Trade-off worth knowing: since the app's many fixed-pixel `.place()` layouts (Settings especially) now render at true pixel size instead of Windows' compensated-up size, the UI may look smaller on a scaled display than it did before — not verified against a real scaled display, since this was fixed from code review of a reported symptom, not a Windows environment.
* Settings' "Max concurrent rips" spinner was hardcoded to a max of 8, silently capping anyone with more than 8 drive bays below their actual drive count via the spinner arrows. Now scales to whichever is bigger: 8 as a sensible floor for a small setup, or the real number of detected bays for a larger one.
* Two more Unattended Mode blockers found in `_run_preflight_check` (shared by the Blu-ray/DVD pipeline): a "Low Disk Space — continue anyway?" confirmation and a "MakeMKV License Warning — continue anyway?" confirmation, neither gated on Unattended Mode. An auto-started rip could still silently stall on either one. Now: low disk space logs and skips that rip (safer than attempting one likely to fail partway through); the license warning — a heuristic, not a certainty — logs and proceeds. Scoped to the movie/DVD pipeline only; Retry Last Rip and the game-disc pipeline are unchanged and still ask interactively, matching how they've always worked.
* ImgBurn's BUILD (Blu-ray ISO staging) and READ (DVD ISO dump) calls were missing `/NOIMAGEDETAILS`. `/START` and `/CLOSESUCCESS` start the operation and close ImgBurn on success, but don't suppress the separate "Image Details" confirmation dialog ImgBurn shows once the build/read finishes — so every rip using ImgBurn still stopped and waited for someone to click OK, defeating Batch Queue Mode and Unattended Mode alike. Added to both call sites.
* `_advance_batch_queue` could re-enter itself: resuming a queued bay can flip its `is_ripping` to `True` mid-call, which fires another state-change signal and re-enters the same method while the outer pass is still iterating the bay list — a genuine race that could plausibly cause a queued bay to be skipped in the pass that mattered (reported: with 2 slots freed, drive F resumed but drive E stayed stuck with a loaded disc until manually ejected and reinserted). Fixed with a re-entrancy guard, and each pass now claims at most one freed slot, letting the newly-started bay's own state-change trigger the next pass instead of the same pass looping further.
* Added diagnostic logging for auto-triggered rips that clear the slot gate but never actually start (e.g. `tray_open` still `True`, or another of `_start_optical_pipeline`'s own early guards silently returning) — previously this failed with zero explanation, leaving a bay that looked hung with no way to tell why short of a full repro. Scoped to auto-triggered starts only, so a normal manual dialog cancel doesn't get flagged.
* The completion prompt ("Extraction Complete — open this folder?") was only skipped when Batch Queue Mode was on, even though it's just as blocking under Unattended Mode alone. Enabling Unattended Mode without also enabling Batch Queue Mode meant every auto-started rip finished by popping up a modal and sitting there — undoing the rest of Unattended Mode's walk-away behavior. Now skipped under either mode.
* Multi-Drive Batch Sync's concurrent-rip limit only applied to auto-started rips — clicking Movie/DVD/Game (or Retry Last Rip) yourself bypassed it entirely, since manual starts didn't go through the gate at all. All four rip-start paths (auto-detect, manual button, Retry) now share one gate, so the configured limit means "no more than N rips running at once," full stop, regardless of how each one was started. A manual click that can't start immediately is queued the same way an auto-started disc is — shown in the Batch Queue box, starts itself once a slot frees — instead of just being refused.
* Multi-Drive Batch Sync's concurrent-rip limit only counted bays where `is_ripping` was already `True`. Since that flag isn't set until *after* the rip-mode choice, destination picker, and naming dialog are all answered, several bays clearing the check in the same window (e.g. confirming multiple drives' auto-start prompts back to back) would all see a free slot and start simultaneously, ignoring the configured limit. Fixed by having a bay reserve its slot the moment it clears the check, not only once it's actually ripping.
* `_resolve_makemkv_disc_index()` matched drive letters with a trailing colon (`"D:"`) against MakeMKV's own `DRV:` robot-mode output, which reports the bare letter (`"D"`) — so the match never succeeded, on any system. Invisible on a single drive-bay setup (the fallback UI-order guess is always correct when there's only one drive), but with two or more drives of the same type, MakeMKV's own internal drive numbering doesn't always match this app's UI order, so Movie-Only MKV mode (and the BD/UHD full decrypt path, which shares the same resolver) could silently target the wrong physical drive and come back with "no titles found." Fixed by stripping `:`/`\` from both sides before comparing.

### ✨ Added
* Batch Queue box: a bar that appears just above the footer whenever one or more drive bays are waiting on Multi-Drive Batch Sync, listing each queued drive letter and its loaded disc title. Hidden automatically the moment nothing's queued.
* Multi-Drive Batch Sync: optional cap (1–8, configurable in Settings → Extra Features) on how many drive bays are allowed to rip at once under Batch Queue Mode. Bays that fill a disc past the limit show "WAITING FOR FREE DRIVE SLOT" and auto-start the moment another bay finishes, is canceled, or ejects — no manual restart needed.

### ⚙️ Changed
* Corrected the disc-capacity → media-type classification thresholds (`read_full_disc_info_worker`): dropped the invented "BD-66 Dual Layer" tier, corrected BD-100 to Triple Layer, and added a BD-128 Quad Layer tier at 119 GB. This is the same classification the disc-info panel already showed and Unattended Mode's auto-foldering now uses, so it affects both.
* Unattended Mode's auto-started rips now also skip the destination-folder picker and the naming prompt — sorted automatically into a size-based subfolder (`BD-25`/`BD-50`/`BD-100`/`BD-128`/`DVD-5`/`DVD-9`) under the existing Movies/DVD_Movies category folders, using the same disc-capacity classification already shown in the disc-info panel (`current_disc["layers"]`), and named from the existing naming-pattern setting. A collision with an existing archive is resolved by silently appending "(2)", "(3)", etc., instead of blocking on the overwrite-confirmation prompt.
* Unattended Mode's auto-started rips now always go Full Backup for movies and DVDs, skipping the Full Backup / Movie-Only rip-mode prompt entirely — there's often nobody there to answer it. Batch Queue Mode auto-starts (with Unattended Mode off) still ask, same as before; manual button clicks are unaffected either way.
* Refactored the disc-insertion auto-start logic (Unattended Mode / Batch Queue Mode) out of `_on_disc_inserted_async` and into a shared `DriveBayCard._try_batch_autostart()`, so the same method now handles both the original immediate auto-start and the new queued/deferred case.
* The app-level `on_state_change` callback each drive bay fires (rip start/finish/cancel, disc insert/eject) now also re-checks the Multi-Drive Batch Sync queue, in addition to its existing footer-stats refresh.

### 🗑️ Removed
* The "Auto Track-Profile Filtering [Planned]" placeholder — retired, not a bug waiting on a fix. MakeMKV's own developer (forum.makemkv.com) confirmed that as of release ~1.14.2, per-invocation profile-file selection rules are no longer applied at all; the equivalent now lives as a single static default rule set once in MakeMKV's own GUI (Preferences → Advanced → Expert Mode), applied to every future rip regardless of what's on each disc. Scripting around that would mean silently rewriting the user's global MakeMKV preferences before every rip — worse than today's approach, not better, and incompatible with the per-disc, per-language choices this app's track picker already offers. mkvmerge's post-extraction trim is the correct approach going forward, not a stopgap. Full history documented in `build_makemkv_track_profile`'s docstring.
* The "Multi-Drive Batch Sync [Planned]" placeholder from the Extra Features panel, now that the feature is implemented.

---

## - 2026-09-06

### ✨ Added
* Batch Queue Mode: skips the completion prompt and auto-continues ripping each disc you swap in, with a running per-drive session counter and auto-eject between discs.
* Archival History stats bar: total rips, Redump match rate, total data archived, and a breakdown by system, computed live from the full history log.
* "Export Filtered to CSV" — export exactly the filtered subset of the history you're currently viewing to its own CSV file.
* "Clear History" — permanently wipes the archival history log, with an explicit confirmation and a reminder to export first.
* Settings: collapsible "Extra Features" panel for less-common toggles (Unattended Mode, Auto-Fetch Metadata & Artwork, Batch Queue Mode). The Settings window widens when it's opened, keeping the main view uncluttered.
* Standalone Windows `.exe` build path (`build_exe.bat`, PyInstaller) so the app can be distributed without requiring Python on the end user's machine.

### ⚙️ Changed
* Consolidated the Blu-ray and DVD "Movie" ripping pipelines (`_start_movie_pipeline` and `_start_dvd_iso_pipeline`) into a single shared `_start_optical_pipeline(kind)`, removing duplicated preamble logic that had to be fixed twice with nothing enforcing they stayed in sync.

### 🗑️ Removed
* A stale "History Stats & Export" placeholder from the Extra Features panel, now that the feature is implemented.

---

## - 2026-09-04

### ✨ Added
* DVD Movie-Only MKV mode — the DVD button now offers the same "Direct 1:1 ISO Dump vs Movie Only (MKV)" choice previously exclusive to Blu-ray.
* Per-track audio/subtitle picker for Movie-Only MKV extraction, using SINFO stream-level scan data (language, codec, bitrate, channels, sample rate) matching MakeMKV's own info panel.
* mkvmerge (MKVToolNix) integration for reliable post-extraction track trimming, replacing an unreliable `--profile`-based MakeMKV filtering approach that accepted the flag but silently extracted every track anyway.
* Per-language track reconciliation to handle discs that author a duplicate "forced-only" companion PGS sub-stream per language, without blocking the trim for the whole disc.

### ⚙️ Changed
* Rewrote `_resolve_makemkv_disc_index()` and `_scan_all_movie_titles()` from `subprocess.run()` to `subprocess.Popen()` with iterative line reading and a watchdog thread, fixing hangs on large info-command output.

### 🐛 Fixed
* Naming dialog no longer says "(without .iso)" when the output is actually an MKV.
* Post-extraction rename now uses `os.replace()` instead of `os.rename()` (which failed on Windows if the destination already existed), and picks the correct file by newest modified time instead of `os.listdir()[0]`'s arbitrary order.
* Redump verification now reports an honest "N/A (re-muxed)" for MKV output instead of a misleading "No match" — re-muxed files can never match Redump's raw-dump database.
* The verification result now surfaces immediately at completion (toast + dialog) instead of sitting silently in the history CSV.

---

## - 2026-08-23

### ✨ Added
* Initial release of **ArchivSector-OD**.
* Core automation engine for handling sequential disc archiving workflows.
* User interface configuration screen for managing external third-party utility paths.
* Automated SHA1 and MD5 checksum file generation for data integrity verification.
* Multi-speed profile configuration options ranging from 4x to 16x CAV.

### ⚙️ Changed
* Updated UI layout from a vertical stack to a wider, side-by-side split layout for improved readability on modern monitors.

### 🔒 Security & Legal
* Explicitly separated external tools (**MakeMKV**, **Redumper**, **ImgBurn**) into user-defined local paths to ensure compliance with open-source licensing.
