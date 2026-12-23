# DragLaunch – Help

This help opens in DragLaunch with **F1** or via the main menu → «Help…». In a window (settings, properties, Windows features) F1 shows the matching chapter right away.

## Getting started {#start}

DragLaunch is a launcher with tiles and tabs. Each tile holds a program, a folder, a file, a website or a Windows function. One click starts it.

- **Add something:** drag a program, file or folder from Explorer, the Start menu or the browser onto a tile.
- **Ready-made entries:** main menu → «Add Windows feature…» offers Windows settings, tools, folders, Steam games, Store apps and built-in helpers.
- **Main menu:** the menu button at the top left (three lines) or right-click on an empty spot.
- **Showing:** DragLaunch appears when you hold the mouse at the screen edge for a moment (default: bottom). See «Showing at the screen edge».
- **Sending away:** press **Esc** or simply click into another window.

Hovering over a menu entry or a setting shows a short text explaining what it does.

## Tiles and tabs {#tiles}

- **Start:** click the tile. If the program is already running, the click brings its window to the front (even when minimised) instead of starting it again. **Shift+click** always starts anew. This applies to program tiles without arguments; set it for all tiles in the settings, per tile via right-click → «If the program is already running» or in the properties.
- **Move:** drag the tile to another place. If it is taken, the two swap.
- **Duplicate:** hold **Shift** while dragging.
- **To another tab:** hold the tile over a tab for a moment (the tab switches) or drop it right on the tab.
- **Several at once:** **Ctrl+click** selects tiles, **Ctrl+A** all in the tab. Selected tiles can be dragged, coloured, started, removed or moved to another tab together (right-click). **Esc** clears the selection.
- **Copy path:** right-click → «Copy path» puts the full path or web address on the clipboard.
- **Tile colour:** right-click → «Tile colour…», e.g. to form groups.
- **Close gaps:** main menu → «Compact icons (close gaps)».
- **Columns and rows:** drag the right window edge (columns) or the top edge (rows), or use the settings.

**Tabs**
- Right-click a tab: rename, new tab to the right, move, tab colour, delete.
- Tabs can be dragged to another position with the mouse.
- Which tab appears after starting is set in the settings.

## Drag and drop {#dragdrop}

- **Drag in:** from Explorer, Start menu, desktop or browser. The tile lands under the mouse, otherwise on the next free spot.
- **Shortcuts** (.lnk, .url) are resolved: the tile points straight at the target and keeps working if the shortcut is deleted.
- **Start menu programs** are stored with their real program path (e.g. `C:\Program Files\…\program.exe`). Switch older tiles with long «shell:AppsFolder» addresses via main menu → «Switch Start menu tiles to real program paths…». Store apps, Steam and websites stay unchanged.
- **Dropping a file on a program** opens it with that program. With **Shift** it is added as a new tile instead.
- **Dropping files on a folder tile** puts them into that folder, like in Explorer: on the same drive they are **moved**, to another drive or the network they are **copied**. With **Shift** they are always moved, with **Ctrl** always copied. A note below the tile shows what will happen before you let go. Windows shows the progress, asks about equal names, and everything can be undone in Explorer with Ctrl+Z. Files dragged straight out of an archive (e.g. from 7-Zip or WinRAR) are always copied.
- To **add something as a tile**, always drop it on an **empty spot**.
- **Websites** get the site's icon (favicon) automatically. Right-click → «Reload favicon» if it has changed.

## Tile properties {#tile}

Right-click a tile → «Properties…».

- **Label:** text below the icon.
- **Path / URL:** what is launched. Windows addresses like `ms-settings:windowsupdate`, `shell:startup` or `steam://…` work too. If you paste a whole command, e.g. `"G:\Port\App\Program.exe" /open "test1"`, DragLaunch splits it: the path stays here and `/open "test1"` goes into «Arguments». This also works without quotes if the program file exists (e.g. `C:\Program Files\…\app.exe -x`). A path in quotes only, e.g. from «Copy as path» in Explorer, simply loses its quotes. Web addresses and folders stay unchanged.
- **Arguments:** extra information for the program, usually empty.
- **Working folder:** folder the program starts in. Some programs need it.
- **Custom icon:** .ico, .png, .exe or `file,number`. Empty = Windows icon. Custom icons are copied into the `Icons` folder.
- **Run as administrator:** starts with administrator rights (Windows asks first).
- **Folder click:** folders only: open in Explorer or show the contents as a list.
- **Already open / running:** for folders: bring the existing Explorer window to the front or always open a new one. For programs (without arguments): bring the running window to the front or start again. Default = as in the settings.
- **Ask before starting:** default = only for shut down, restart etc.; or always or never.
- **Window:** Normal, Minimised or Maximised. «Minimised» e.g. starts a script straight in the taskbar.

More entries in the right-click menu: «Open file location», «Edit» (for .bat, .cmd, .ps1, .vbs, .reg), «Remove».

## Showing at the screen edge {#edge}

DragLaunch normally sits behind the other windows and comes to the front when the mouse stays in an **edge zone** for a moment.

- In the settings you choose the edges (bottom, top, left, right) and, per edge, the range in percent, e.g. 0–30 = only the left third.
- **Delay:** how long the mouse must stay at the edge. Prevents showing by accident.
- **Edge zone width:** how wide the sensitive strip is.
- While the settings are open, purple-yellow striped bars show the active zones on screen.
- **Not over full-screen apps** and **programs during which it does not show** (e.g. VR or games) prevent interruptions.
- **Send to back after launching:** DragLaunch makes room for the program it started.
- **Protection against stray clicks:** a click within the first 0.4 seconds after DragLaunch has appeared at the edge starts nothing. It was almost certainly meant for the window underneath.
- **Only come to the front when I call DragLaunch** (default: on): if the active window hides, minimises or closes, Windows often passes the focus to the next window, and that can be DragLaunch. Typical for screenshot tools such as FastStone Capture, which hide briefly before capturing. DragLaunch then moves back behind the other windows right away. Edge zone, clicking DragLaunch, Alt+Tab and the taskbar work as usual.

**Position:** distance from the left and bottom edge in the settings. Move it also with **Ctrl+drag** on an empty spot or by the frame. «Lock position» prevents moving it by accident.

**Favourites tab:** for a few tiles you need often, there is an own edge zone that shows DragLaunch right away with a chosen tab. Turn it on under settings → «Favourites tab»:
- **Which tab:** any existing tab, e.g. a tab of your own called «Favourites». If it is renamed, the choice is kept; if it is deleted, the favourites zone turns off.
- **Edge zones:** like the normal edge zones, each of the four edges can be turned on separately, each with a range in percent, e.g. bottom 70–100 % and also left 0–20 %. Delay and width apply as for the normal edge zone. In the preview the favourites zone is striped blue and white.
- The **normal edge zone** always brings the last used normal tab, not the favourites tab.
- The two zones must **not overlap** on the same edge (meeting is fine, e.g. 0–70 % and 70–100 %). If they overlap, a red note appears with an «Adjust automatically» button that shortens the normal zone. When closing the settings you are asked again.

## Smart tiles {#smart}

Some tiles show more than an icon:

- **Recycle Bin:** shows full or empty, the tooltip gives count and size. Right-click → «Empty Recycle Bin». Dragging files onto it deletes them to the Recycle Bin.
- **Command Prompt, PowerShell, Terminal:** dragging onto an Explorer window or the desktop opens them right in that folder. While dragging, a note shows which folder it will be.
- **Running programs** get a dot below the tile (can be turned off in the settings). A click brings their window to the front (see «Tiles and tabs»).
- **Volume:** shows the current volume or «muted» at the top. Mouse wheel over the tile = louder/quieter (2 % per notch), click = mute or unmute. Applies to Windows' default output device. Found in the Windows features under «Tools».
- **Close all Explorer windows:** closes all open Explorer folder windows including tabs with one click, cleanly as with the X. Taskbar, desktop, file dialogs of other programs and running copy operations stay untouched. A note shows how many windows were closed. Tidied up too fast? Right-click the tile → «Reopen last closed». Found in the Windows features under «Tools».
- **Shut down and restart:** right-click → «Scheduled» for 15 minutes to 3 hours or «Other time …» with hours and minutes. The time left is shown on the tile; cancel via right-click or the main menu. Files dropped onto them are ignored (also for sign out, hibernate and sleep).

## Windows features {#wintools}

Main menu → «Add Windows feature…» shows a list of ready-made entries in groups:

- **Settings and Control Panel** (Windows Update, Bluetooth, storage etc.)
- **Administration**, e.g. Disk Cleanup, also «with system files» (starts as administrator and shows the system files right away)
- **Power & session:** shut down, restart (with or without confirmation), sign out, lock, hibernate, turn off display
- **Repair:** restart Explorer, restart Start menu and search, refresh icon cache, flush DNS cache
- **Tools** (e.g. Command Prompt, also as administrator; clear clipboard; volume; close all Explorer windows), **Folders**, **Steam games**, **Installed apps**

Expand and collapse groups by clicking the heading. The search box finds several terms at once. Select entries (several with Ctrl or Shift) and click «Add», or double-click an entry. It lands on the next free spot and can then be moved anywhere. «Custom entry…» creates an empty tile.

The helpers under «Repair» run without batch files or console windows; afterwards a short note appears at the mouse pointer. Restarting Explorer closes open Explorer windows.

## Folder tiles {#folders}

- A click opens the folder in Explorer **or** shows its contents as a list for opening directly. The choice applies to all folders (settings) or per tile (right-click or properties).
- **Folder already open:** If the folder is already open in an Explorer window, DragLaunch brings that window to the front (even when minimised) instead of opening a second one. If you prefer a new window every time, change this in the settings, for all folders or per tile (right-click → «If the folder is already open» or properties). If the folder sits in an Explorer tab that is not currently shown, a new window opens.
- **Shift+click** on a folder tile always opens the folder in a new Explorer window, whatever is set (also for tiles that otherwise show the list).
- In the list, clicking a subfolder opens it.
- Dropping files on a folder tile moves or copies them there (see «Drag and drop»). If the folder is currently unreachable, nothing happens.
- Font and icon size of the list can be set.
- **Network drives** that are currently unreachable show a globe. DragLaunch checks regularly in the background and shows the right icon as soon as they are back.

## Settings {#settings}

Main menu → «Settings…». Every change applies immediately and is saved right away. Hovering over a setting shows a tooltip explaining what it does.

- **Appearance:** font and icon sizes, cell width, columns and rows, size of dialog windows, font size of menus.
- **Sound** when clicking, dropping and switching tabs. Put your own .wav files into the `Sound` folder.
- **Colours** of frame, background, tabs and labels.
- **Start:** tab after starting, confirmation before shutting down etc., running dot, update check at startup.
- **Position and showing:** see «Showing at the screen edge».
- **Folders:** see «Folder tiles».
- **Backup:** location of the backups.
- **Language:** German or English. Own languages: put an .ini file into the `Languages` folder.

## Backups and settings file {#backup}

- All settings and tiles are stored in **DragLaunch.ini** in the app folder (main menu → «Open app folder»). Custom icons are in the `Icons` folder.
- **Create a backup:** main menu → «Create settings backup». Each backup is a folder `DragLaunch_YYYYMMDDa` with INI and icons.
- **Restore:** main menu → «Restore backup…».
- Choose the location in the settings. A folder that is backed up anyway is safest.
- Before bigger changes (e.g. «Switch Start menu tiles to real program paths…») DragLaunch creates a backup itself.
- **Start with Windows:** main menu → «Start with Windows (autostart)».

## Updates {#update}

- Main menu or About window → «Check for new version…» asks GitHub for the latest version and shows what is new.
- «Open download page» takes you to the release page. Nothing is downloaded automatically.
- **Installing an update:** unzip the ZIP file over the existing DragLaunch folder. Settings, icons and backups are kept.
- In the settings the check can be turned on at startup (off by default). DragLaunch then only speaks up when there is a new version, and only once per version.

## Keyboard and mouse {#keys}

| Key / action | Effect |
| --- | --- |
| F1 | Help; in a window the matching chapter |
| Esc | send DragLaunch to the back; clears a selection |
| Ctrl+click | select a tile (without starting it) |
| Ctrl+A | select all tiles in the tab |
| Shift+click on a folder tile | always open the folder in a new Explorer window |
| Shift+click on a program tile | always start the program anew, even if it is running |
| Mouse wheel over the volume tile | louder / quieter |
| Shift while dragging | duplicate a tile |
| Shift when dropping on a program | add as a new tile instead of opening |
| Dropping files on a folder tile | move (same drive) or copy; Shift = move, Ctrl = copy |
| Ctrl+drag on an empty spot | move the window |
| Hold a tile over a tab | switch tab |
| Right-click on an empty spot | main menu |

## Questions and problems {#faq}

**DragLaunch does not appear at the screen edge.**
Check in the settings whether an edge is active and the mouse is in the set range. Is a program from the list «Do not show while these programs are running» or a full-screen app running?

**An icon has a white frame or is blurry.**
DragLaunch takes icons directly from the program file where possible. Where Windows only has a small icon, you can set a custom icon in the properties. Main menu → Windows features → «Refresh icon cache» helps when icons are outdated.

**«Run as administrator» or the running dot does not work for a tile.**
It probably comes from the Start menu. Main menu → «Switch Start menu tiles to real program paths…».

**A network drive shows a globe.**
The computer or drive is currently unreachable. As soon as it is back, the right icon appears by itself.

**DragLaunch is too narrow after switching on the monitor.**
If Windows starts with the monitor off, a smaller resolution applies for a moment. DragLaunch adapts as soon as the proper resolution is back. Otherwise drag the right edge once.

**Windows Defender reports DragLaunch as a threat.**
Self-built, unsigned programs are sometimes detected by mistake. In Windows Security under «Protection history», open the entry and choose «Allow» or «Restore». You can report false positives to Microsoft: https://www.microsoft.com/wdsi/filesubmission

**Windows shuts down unexpectedly.**
Open PowerShell and enter `Get-WinEvent -FilterHashtable @{LogName='System';Id=1074} -MaxEvents 5 | Format-List TimeCreated,Message`. If it shows `shutdown.exe`, the shutdown was started by a command. The launch log (see below) then shows whether it was a DragLaunch tile: such entries are marked `[ENERGIE]`. Tip: set «Ask before starting» to «Always» in the properties of shut-down tiles.

**Something does not work as expected.**
The app folder contains `DragLaunch.log`. It holds error messages and the **launch log**: every tile start, every opened folder and every click ignored by the click protection is listed with its time (lines with `START`), plus how it was triggered (click, menu, drop …). Once the file exceeds 1 MB it is set aside as `DragLaunch.old.log`. Please include it when reporting on GitHub.
