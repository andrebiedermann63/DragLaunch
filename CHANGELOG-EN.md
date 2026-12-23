# DragLaunch – Version history

Newest version first. As of 23 Dec 2026

## Version 57
- **Paste a whole command:** if you paste a whole command into «Path / URL» in the properties window, e.g. `"…\Program.exe" /open "test1"`, DragLaunch splits it into path and arguments. Works for all programs. Paths in quotes (e.g. from «Copy as path» in Explorer) lose their quotes.

## Version 56
- **DragLaunch no longer pushes to the front:** when another program hides briefly, e.g. FastStone Capture before a capture, Windows passed the focus to DragLaunch and it ended up in front (and on the screenshot). Now it moves back behind the other windows right away. Setting under «Show via screen edge» → «Only come to the front when I call DragLaunch» (default: on).

## Version 55
- **Close all Explorer windows:** new function in the Windows features under «Tools». Closes all Explorer folder windows including tabs with one click; taskbar and desktop stay untouched. Right-click the tile to reopen the folders closed last.

## Version 54
- **Favourites tab with its own edge zone:** in the settings you can choose a tab as favourites tab and set own edge zones for it, like the normal ones on each of the four edges, e.g. bottom right. When the mouse stays there, DragLaunch appears right away with this tab. The normal edge zone brings the last used normal tab as before.
- The two zones are checked for overlaps; a button adjusts the normal zone automatically if needed. In the preview the favourites zone is striped blue and white.
- When a tab is renamed, the favourites tab and the start tab stay correctly assigned.

## Version 53
- **Launch log:** every tile start, every opened folder and every shut-down action is now written to `DragLaunch.log` with its time and trigger (click, menu, drop …). Shut down, restart etc. are marked `[ENERGIE]`. This makes it easy to see what DragLaunch started.
- **Protection against stray clicks:** a click within the first 0.4 seconds after DragLaunch has appeared at the screen edge no longer starts anything. Before, a click meant for the window underneath could hit a tile.
- Files dropped onto a tile for shut down, restart, sign out or hibernate no longer trigger it.

## Version 52
- **Bring a running program to the front:** If a tile's program is already running, a click brings its window to the front (even when minimised) instead of starting it again. Shift+click always starts anew. Set it for all tiles (settings) or per tile (right-click or properties). Applies to program tiles without arguments.
- **Volume tile:** new in the Windows features under «Tools». Shows the current volume, mouse wheel = louder/quieter, click = mute.
- **Copy path** in a tile's right-click menu.
- Long labels and hints in the properties window are no longer cut off.

## Version 51
- If Windows starts with a smaller resolution (e.g. because the monitor was still off while booting), DragLaunch is shown at full width again once the proper resolution is back, and can be dragged larger as usual. Before, only restarting DragLaunch helped.

## Version 50
- **Folder already open:** Clicking a folder tile brings an Explorer window that already shows this folder to the front instead of opening a second one. In the settings («Folders») you can choose «Always open a new window» instead, and per tile via right-click or the properties.
- **Shift+click** on a folder tile always opens the folder in a new window.

## Version 49
- Files dragged straight out of an archive (e.g. 7-Zip, WinRAR) onto a folder tile are now copied there. Before, nothing happened after unpacking.

## Version 48
- **Dropping files on a folder tile** now puts them into that folder, like in Explorer: moved on the same drive, otherwise copied. Shift always moves, Ctrl always copies. A note below the tile shows what will happen; Windows shows the progress and asks about equal names. To add a tile instead, drop on an empty spot.

## Version 47
- **Help:** New help window covering all features, organised by topic and with a search box. Open it via main menu → «Help… (F1)» or the **F1** key. In the settings, a tile's properties or the Windows features, F1 shows the matching chapter right away. The help works offline and can also be read on GitHub (HELP-EN.md).

## Version 46
- **Tooltips:** Hovering over a menu entry, a setting or a field in the properties shows a short text explaining what it does and when you need it.
- The menu entry for converting Start menu tiles now has a clearer name: «Switch Start menu tiles to real program paths…».
- Changed program texts now also reach existing language files. Texts you changed yourself are kept.

## Version 45
- New in the Windows features: **Disk Cleanup with system files**. Starts as administrator and shows the system files right away – no detour via “Clean up system files”.

## Version 44
- Programs dragged from the Start menu onto a tile are now stored with their real program path (e.g. `C:\Program Files\PhotoCraft\photocraft.exe` instead of a long `shell:AppsFolder\{…}` address). This makes “Run as administrator”, the running dot and opening files by drag & drop work reliably.
- For existing tiles: main menu → “Convert Start menu addresses to program paths”. A backup is created automatically first. Store apps, Steam games and websites stay unchanged.
- The README now names both inspirations: DragThing and CoolTabs by Alerma.

## Version 43
- All buttons in the About window are visible again; the “GitHub” button used to be cut off on the left.

## Version 42
- Programs whose icon Windows cannot read (e.g. EventGhost) now show their real icon at full size instead of a small framed one. DragLaunch reads the icon from the program file itself in that case.

## Version 41
- New built-in functions in the Windows features, without batch files or console windows:
  - Group “Repair”: **Restart Explorer**, **Restart Start menu and search**, **Refresh icon cache** (Windows and DragLaunch rebuild their icons), **Flush DNS cache**.
  - **Turn off display** (under “Power & session”): turns the monitors off, mouse or key wakes them.
  - **Clear clipboard** (under “Tools”).
- A small note appears briefly at the mouse pointer when done.

## Version 40
- Entries for which Windows only has a small icon now also appear without a white frame.

## Version 39
- More icons now appear without a white frame: screen savers (.scr) and Start menu entries Windows creates automatically, e.g. “Configure … Screen Saver”.

## Version 38
- New in every tile's properties: **Window – Normal, Minimised or Maximised**. A .cmd script, for example, can start straight in the taskbar without needing a shortcut.
- New in the main menu: **“Check for new version…”**. DragLaunch asks GitHub for the latest version and shows what is new; “Open download page” takes you straight to the download. Nothing is downloaded or installed automatically.
- The check can also run at startup (setting, off by default). DragLaunch then only speaks up when there is a new version, and only once per version.
- The About window now has buttons for the GitHub page and the update check, plus a licence note.

## Version 37
- Scheduled shut down and restart is back. New under “Scheduled”: “Other time …” lets you enter any hours and minutes (e.g. 6 hours 13 minutes), and the window shows right away at what time it will happen. The last time you entered is remembered.

## Version 36
- Scheduled shut down and restart has been removed again. DragLaunch stays a launcher; small dedicated tools do timers better. The shut down and restart tiles stay as they were.

## Version 35
- The note shown while dragging (“Open … in: …”) now uses the tile font size.
- New in the right-click menu of script tiles (.bat, .cmd, .ps1, .vbs, .reg): “Edit”.

## Version 34
- The Recycle Bin icon now reliably switches between empty and full.
- When dragging a tile out of the window it stays visible next to the mouse pointer; for cmd/PowerShell/Terminal a note shows which folder it will open in.

## Version 33
- Recycle Bin tile: shows full or empty, tooltip with count and size, empty it by right-click, drag files onto it to delete them to the Recycle Bin.
- Drag cmd, PowerShell or Terminal onto an Explorer window or the desktop: it opens right in that folder (also as administrator). Dropping a folder onto the tile works too.
- Running programs get a dot below their tile (can be turned off in the settings).
- Scheduled shut down and restart (15 minutes to 3 hours) with the remaining time on the tile; can be cancelled at any time.

## Version 32
- Tabs can be reordered by drag & drop: click a tab and drag it left or right.

## Version 31
- Command Prompt, PowerShell and Terminal are now also available “as administrator”.
- New in “Add Windows function”: Windows Tools, Turn Windows features on or off, User Accounts (netplwiz), Advanced system settings, Devices and Printers, Credential Manager, plus the folders Desktop, Documents, Pictures, AppData, Send to, Startup (all users), TEMP and Fonts.
- The search also finds program file names: “cmd” finds the Command Prompt.

## Version 30
- Shut down and restart now come in two variants each, with confirmation and immediately, with their own icons.
- For every tile, the properties set whether DragLaunch asks before starting (default, always, never).

## Version 29
- The tab shown after startup can be chosen in the settings (or, as before, the last used one).
- Settings: typing values keeps the focus in the field, multi-digit numbers can be entered in one go again.
- The edge zone display is wider and striped purple/yellow, so it is easy to see.
- Search in “Add Windows function” with several terms: “kurz izen” finds “Kurznotizen”.

## Version 28
- “Add Windows function”: the scroll bar behaves normally again when groups are collapsed.

## Version 27
- New group “Power & session” in “Add Windows function”: shut down, restart (also into advanced startup), sign out, hibernate, sleep, lock.
- DragLaunch asks before shutting down, restarting, signing out etc. (can be turned off in the settings).
- More tools: File Explorer, Notepad, Volume Mixer, Character Map, Magnifier, Remote Desktop, System Configuration, System Restore, DirectX Diagnostic Tool, Memory Diagnostic.

## Version 26
- Each backup is now a folder (DragLaunch_YYYYMMDD + letter) with the settings and all custom icons. Restoring brings both back.
- Older backups (settings only) can still be restored.
- build.bat warns if it was accidentally extracted into the program folder.

## Version 25
- The backup location can be chosen in the settings, e.g. a folder that is backed up anyway. Empty = as before in the “Backup” folder.
- When restoring, older backups in the previous location are listed too.

## Version 24
- Custom and local icons appear immediately; network icons load separately and no longer hold anything up.
- Network computers, shares and network drives are checked every 20 seconds: reachable shows the real icon, offline shows the globe.
- Network computers are checked faster (1.5 s at most).

## Version 23
- Twelve new click sounds (01 Tick … 12 Tick) replace the previous three.

## Version 22
- Select several tiles with Ctrl+click (Ctrl+A = all). Move the selection together, or copy it with Shift, also into another tab.
- Right-click the selection: open all, colour them together, remove the colour, move or copy to a tab, remove.
- “Add Windows function”: groups can be expanded and collapsed, with “Expand all” and “Collapse all” buttons.

## Version 21
- While the settings are open, red bars show the edge zones right at the screen edge.
- About 50 more Windows settings pages and Disk Cleanup in “Add Windows function”.

## Version 20
- Faster tab switching: tiles appear immediately, icons load in the background.
- Slow tab switches and icons are noted in the log.

## Version 19
- A small gap stays between tiles; colours fill only the tile itself.

## Version 18
- Network shares get a name automatically when dragged in.

## Version 17
- Short message “… is not reachable.” when a network target does not respond.

## Version 16
- Network computers and shell folders can be dragged in reliably.

## Version 15
- “Network” in “Add Windows function” under Folders.

## Version 14
- Tab colours; the text adapts automatically.
- Drag in and open network computers (\\SERVER).

## Version 13
- Labels turn black automatically on light tile colours.

## Version 12
- Tile colours.
- Adjustable menu font size.
- “Send to back” in the menu and with Esc.

## Version 11
- Backups in the “Backup” subfolder.
- Selectable click sound from the “Sound” folder.

## Version 10
- DragLaunch steps back after launching a program.
- The edge zone pauses while certain programs run (e.g. VR).
- Protection against hangs with unreachable network drives.

## Version 09
- Websites get their favicon automatically; “Reload favicon” in the right-click menu.

## Version 08
- After popping up, DragLaunch goes back behind when another window is clicked.

## Version 07
- German and English via language files, switchable in the settings.

## Version 06
- Shortcuts (.lnk, .url) are resolved when dragged in, and their icon is used.

## Version 05
- Store apps and Start menu entries with clean, frameless icons.

## Version 04
- Add Steam games.

## Version 03
- Program icons without white frames.

## Version 02
- Duplicate icons with Shift.

## Version 01
- First numbered version: About window, scalable dialogs.
