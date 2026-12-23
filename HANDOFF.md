# DragLaunch – Übergabe (HANDOFF)

**Stand:** Version 57 · 23.12.2026
**Zweck:** Damit ein neuer Chat ohne Vorgeschichte nahtlos weiterarbeiten kann. Bei **jeder** neuen Version aktualisieren.

---

## 1. Was ist DragLaunch?

Startleiste für Windows 11 im Stil des Mac-Klassikers **DragThing**. Ein rotes Fenster mit Tabs oben und darunter einem Raster aus **Kacheln**. Programme, Ordner, Dateien, Verknüpfungen und Weblinks werden hineingezogen und per Klick gestartet. Ersetzt beim Benutzer *Winstep Nexus/Tabs*: Dort lassen sich Icons nicht frei platzieren.

Der Benutzer schreibt Deutsch (Schweiz, also „ss“ statt „ß“). Er baut und testet selbst auf Windows 11, mit 4K-Monitor und 100 % Skalierung. Seine Themen sind u. a. VR-Pinball (Visual Pinball X), Steam/VR, Garmin/GPX und Elektronik (Arduino, KiCad, ESP32).

## 2. Funktionsumfang (alles umgesetzt)

**Kacheln und Tabs**
- Feste Kacheln, Lücken erlaubt. Beliebig viele Tabs (umbenennen, verschieben, löschen über Rechtsklick).
- **Tabfarbe** pro Tab (Rechtsklick → „Tabfarbe…“, `TabN.Color`). Der aktive Tab zeigt die Farbe dunkler (×0,6). Die Schrift wird bei zu wenig Kontrast automatisch schwarz oder weiss (`ReadableOn`, wie bei den Kacheln).
- Spalten und Zeilen kachelweise ändern: am **rechten** Rand für Spalten, am **oberen** Rand für Zeilen. Das Fenster bleibt links/unten verankert. Kacheln mit Icons werden nie abgeschnitten.
- Kachelraster wird beim Ziehen/Ändern dezent eingeblendet. Option „Kacheln immer anzeigen“.
- **Kachelfarbe** pro Icon (Rechtsklick → „Kachelfarbe…“ / „Kachelfarbe entfernen“). Wird in `ItemN.Color` gespeichert und beim Verschieben und Duplizieren mitgenommen (Feld `TileColor` in `ItemData`). Die Beschriftung bleibt in der eingestellten Farbe, solange der Kontrast nach WCAG mindestens 3:1 beträgt. Sonst wird automatisch Schwarz oder Weiss verwendet (`LabelBrushFor`).

**Drag & Drop**
- Reinziehen aus Explorer und Browser (FileDrop, URL). Das Icon landet in der Kachel unter der Maus, sonst in der nächsten freien.
- Icon ziehen = verschieben. Auf eine belegte Kachel = Plätze tauschen. **Shift** = duplizieren (Badge „+“).
- **Mehrfachauswahl** (`_sel`, nur im aktiven Tab, nicht gespeichert): Strg+Klick schaltet eine Kachel um (startet nicht), Strg+A wählt alle, Esc / Klick ins Leere / normaler Klick / Tabwechsel heben auf (ausser während eines Gruppen-Drags). Ausgewählte Kacheln: Rahmen in Tab-Schriftfarbe. Ziehen einer ausgewählten Kachel bewegt die Gruppe (`_group`, Zähl-Badge, Markierungen aller Ziel-Kacheln); Anordnung bleibt, Verschiebung wird ans Raster begrenzt (`GroupDelta`), im Weg liegende Kacheln weichen aus (`PlaceNear`). Shift = Gruppe kopieren, auf Tab loslassen = in den Tab. Rechtsklick → `ShowGroupMenu`: alle starten, Kachelfarbe / entfernen, in Tab verschieben/kopieren (`MoveOrCopyToTab`), Auswahl aufheben, entfernen (ohne Rückfrage).
- Über einem Tab halten = Tab wechselt. Auf einen Tab loslassen = dorthin verschieben.
- Dateien auf ein Programm-Icon = damit öffnen. Mit Shift stattdessen als Icon hinzufügen.
- `.url`- und `.lnk`-Verknüpfungen werden **aufgelöst** (Ziel, Argumente, Arbeitsordner, Icon), damit die Kachel unabhängig von der Verknüpfungsdatei ist. Bestehende Kacheln werden beim Start migriert.

**Einblenden**
- Das Fenster ist **nicht** topmost. Maus in einer Randzone des Hauptbildschirms halten: unten, oben, links oder rechts, jeweils mit Von/Bis in Prozent, Randbreite und Verzögerung (Standard 400 ms). Danach kommt das Fenster nach vorne, auch während eines Datei-Drags.
- Optional Fokus übernehmen. Standardmässig nicht über Vollbild-Apps.
- **Randzonen-Anzeige** (`EdgePreview.cs`): Solange die Einstellungen offen sind, zeigen lila/gelb gestreifte Balken (mind. 16 px) die aktiven Zonen direkt am Bildschirmrand (WinForms-Fenster, klickdurchlässig, ohne Fokus). Berechnung wie im `EdgeWatcher` (`GetSystemMetrics`), mindestens 8 px dick; aktualisiert bei jeder Änderung und bei Auflösungswechsel. Abschaltbar per Häkchen (nicht gespeichert).
- **Randzone pausieren:** `EdgePauseApps` (z.B. `VPinballX_GL64, VPinballX64`). Solange eines dieser Programme läuft, reagiert die Randzone nicht. Gedacht für VR, wo die Maus unbemerkt an den Rand gerät.
- **Nach dem Starten in den Hintergrund** (`BackAfterLaunch`, Standard an): Jeder erfolgreiche Start (Kachel, Ordnerliste, Explorer) löst `Launcher.Launched` aus, DragLaunch geht dann auf `HWND_BOTTOM`. Grund: VR-/Spiel-Fenster öffnen sich teils ohne Aktivierung und lagen sonst hinter DragLaunch.
- **Topmost-Wächter** (jede Sekunde): Hat das Fenster `WS_EX_TOPMOST`, wird es zurückgesetzt und einmal in `DragLaunch.log` notiert. Zusätzlich „In den Hintergrund“ im Menü und die **Esc**-Taste (`SendToBack`, `HWND_BOTTOM`).
- Ohne Fokus-Übernahme bleibt das vorherige Fenster aktiv. Deshalb beobachtet DragLaunch danach den nächsten Klick (`StartClickAwayWatch`): Bei einem Klick auf ein fremdes Fenster legt es sich direkt dahinter (`SetWindowPos(hwnd, fg)`). Klicks in DragLaunch beenden das Beobachten. Eigene Listen, Desktop und Taskleiste werden ignoriert.

**Position**
- Fester Abstand zum linken und unteren Rand. Bezug wahlweise Bildschirmrand oder Arbeitsbereich.
- Gerechnet in **physischen Pixeln** über `SetWindowPos`.
- Fenster verschieben: am Rahmen ziehen oder Strg+Ziehen auf einer leeren Stelle. Position sperrbar.

**Ordner**
- Klick öffnet den Ordner **oder** zeigt eine verschachtelte Pulldown-Liste. Die Wahl gilt global (Standard) oder pro Icon (Rechtsklick).
- Ordner schon offen (v50): `ExplorerWindows.Activate` holt ein vorhandenes Explorer-Fenster nach vorne, sonst neues Fenster. Global `FolderReuseWindow`, pro Kachel `FolderWindow` (Default/Reuse/New). Shift+Klick = immer neues Fenster (`Launcher.NewFolderWindow`). Alle Ordner-Öffnungen laufen über `Launcher.OpenFolder`.
- In der Liste öffnet ein Klick auf einen Unterordner diesen.
- **Netzwerk (nur teilweise):** Netzwerk-Computer wie `\\SERVER` lassen sich reinziehen und öffnen. Laut Test des Benutzers (Version 14) funktionieren **nicht**: „Netzwerk“ selbst reinziehen, und die Wahl „Liste anzeigen“ für `\\SERVER`. Der Benutzer verzichtet darauf. **Ersatz:** „Netzwerk“ steht in „Windows-Funktion hinzufügen“ unter Ordner (`shell:NetworkPlacesFolder`). Der Code (`ReadShellIdList`, `IsShellContainer`, `FillShell`) ist vorhanden, aber ungeprüft und nicht weiter verfolgen, ausser der Benutzer wünscht es.
- Schrift- und Icongrösse der Liste sind einstellbar.

**„Windows-Funktion hinzufügen…“** – durchsuchbarer Dialog mit Mehrfachauswahl:
- Gruppen sind auf- und zuklappbar (nur sichtbare Zeilen stehen in der ListBox – `Visibility.Collapsed` bringt den virtualisierten Rollbalken durcheinander; Klick auf die Überschrift, Knöpfe „Alle aufklappen“/„Alle zuklappen“); anfangs alles zu, Zustand bis zum Beenden gemerkt. Die Suche zeigt Treffer auch in zugeklappten Gruppen.
- Einstellungsseiten (`ms-settings:`, rund 65 Seiten, alphabetisch, nur offiziell dokumentierte Adressen) und Systemsteuerung (`.cpl`); Datenträgerbereinigung (`cleanmgr.exe`) unter Verwaltung. „Temporäre Dateien“ hat keine dokumentierte Adresse – nächstliegend „Speicher“ (`ms-settings:storagesense`).
- Alle `.msc` aus System32, mit Klartext
- Werkzeuge und Shell-Ordner
- **Steam-Spiele**: `libraryfolders.vdf` + `appmanifest_*.acf`, Start über `steam://rungameid/ID`, Icon aus der Spiel-.exe
- **Installierte Apps** aus `shell:AppsFolder`, inkl. Store-Apps
- „Eigener Eintrag…“

**Icons**
- Echte Windows-Icons ohne weissen „Jumbo“-Rahmen.
- Eigene Icons (ICO/PNG/JPG/EXE/DLL, auch `datei,index`) werden in den Unterordner **`Icons`** kopiert, in der INI steht ein relativer Pfad.
- ICO: Es wird die beste Variante gewählt (höchste Farbtiefe, passende Grösse).
- **Favicons:** Für Webadressen (http/https) ohne Icon lädt `FaviconFetcher` im Hintergrund die Seite, wertet `<link rel="icon"/"apple-touch-icon">` aus (grösstes zuerst, ohne SVG), sonst `/apple-touch-icon.png` und `/favicon.ico`. Das Bild wird in `Icons\<host>.png/.ico` gespeichert. Anfragen gehen nur an die Seite selbst, nicht an fremde Dienste. Rechtsklick „Favicon neu laden“. Ohne Treffer bleibt das Browser-Icon der .url.

**Einstellungen**
- Fenster mit Live-Übernahme: Schriftgrössen (inkl. Menüs: `ContextFontSize`, Standard 14), Icongrösse, Zellenbreite, maximale Zeilen unter dem Icon, Spalten/Zeilen, Farben per Windows-Farbwähler (eigene Farben werden gespeichert), Position, Randzonen, Ordner, Dialoggrösse (Standard 1.5), Sprache.

**INI**
- Alle Einstellungen und Kacheln in `DragLaunch.ini` im App-Ordner, **sofort** geschrieben (atomar über eine .tmp-Datei).
- Backup und Restore: `Backup\DragLaunch_JJJJMMTTa.ini`, `…b` usw. Alte Backups direkt im App-Ordner werden beim Start dorthin verschoben (`MoveOldBackups`).

**Sound**
- Einstellung `Sound=` (Dateiname aus dem Unterordner `Sound`, leer = kein Sound). Gespielt beim Klick auf ein Icon, beim Ablegen (Icon, Kopie, Explorer-Drop, Datei auf Programm) und beim Tab-Wechsel. Abspielen asynchron über winmm `PlaySound`.
- Zwölf Sounds vom Benutzer (`01 Tick.wav` … `12 Tick.wav`, mit Leerzeichen wie beim Benutzer) liegen in `src/Sound` und werden beim Build nach `App\Sound` kopiert. Die früheren drei (Klick, Plopp, Tick) sind entfernt; ist einer davon in der INI gewählt und nicht mehr vorhanden, wird beim Laden `01 Tick.wav` gesetzt.

**Sprachen**
- `Languages\Deutsch.ini` und `Languages\English.ini`, umschaltbar in den Einstellungen.
- Weitere `.ini`-Dateien im Ordner erscheinen automatisch in der Auswahl.

**Sonstiges**
- Autostart über eine Verknüpfung im Autostart-Ordner (Menü).
- About-Fenster mit Version.
- Eine Instanz pro App-Ordner. Eine hängende Instanz wird erkannt und kann beendet werden.
- App-Icon „Start-Raster“: rotes 3×3-Raster mit goldenem Play-Knopf.

## 3. Projektstruktur

```
DragLaunch/
  build.bat            Baut nach .\App (dotnet build, OHNE Runtime-Identifier/NuGet); beendet laufendes DragLaunch und startet es neu
  README.md            Anleitung für den Benutzer
  HANDOFF.md           diese Datei
  PROMPT.md            Start-Prompt für einen neuen Chat
  CHANGELOG-DE.md      Versionshistorie für Benutzer (Deutsch)
  INSTALL-DE.md        Installation und Updates für Benutzer (Deutsch)
  INSTALL-EN.md        Installation und Updates für Benutzer (Englisch)
  LICENSE              PolyForm Noncommercial 1.0.0 (Name und voller Text vom Benutzer einzusetzen)
  make_release.bat     Baut sauber nach Release\DragLaunch (ohne Benutzerdaten, ohne .pdb) + LIESMICH-README.txt, LICENSE.txt, CHANGELOGs und zippt zu Release\DragLaunch-<Version>-Windows.zip (Version aus der .csproj)
  LIESMICH-README.txt  Kurzanleitung DE/EN für die fertige ZIP (Desktop Runtime, Installation, Update)
  .gitignore           App/, Release/, src/bin/, src/obj/ – Benutzerdaten nie ins Repository
  CHANGELOG-EN.md      Versionshistorie für Benutzer (Englisch)
  docs/                Produktblätter DE/EN + Generator (make_sheets.py, assets/screenshot.png, assets/icon256.png)
  src/
    DragLaunch.csproj  net10.0-windows, WPF + WinForms (nur für ColorDialog), Version N.0.0, ApplicationIcon, Resources
    App.xaml(.cs)      Start, Single-Instance (Mutex/Events, Hänger-Erkennung), Fehlerbehandlung, Log (DragLaunch.log), Dbg (Trace bei Debug=1)
    MainWindow.xaml(.cs) Hauptfenster: Tabs, Kacheln, Drag&Drop, Greifer, Menüs, Positionierung, Kachel-Logik
    Models.cs          ItemData (Path, Label, Arguments, WorkDir, IconFile, Col, Row, RunAsAdmin, FolderMode), TabData, AppSettings, EdgeZone
    ConfigStore.cs     INI lesen/schreiben, Migrationen beim Laden, Backups, PeekLanguage
    Lang.cs            Sprachverwaltung L.T(key) / L.F(key, args); ALLE Texte (Schlüssel, Deutsch, Englisch) in der Liste Raw
    ShellIcons.cs      Icon-Beschaffung (IShellItemImageFactory, PrivateExtractIcons, ICO-Parser, Rahmen-Erkennung, AppsFolder-Auflösung), Caches thread-sicher (ConcurrentDictionary), ItemCache pro Kachel
    IconLoader.cs      Lädt Kachel-Icons auf eigenem STA-Hintergrund-Thread; Aufträge alter Tabs verfallen (Generation)
    IconStore.cs       Eigene Icons in den Ordner "Icons" übernehmen (Kopie oder PNG-Export)
    FaviconFetcher.cs  Favicon von Webseiten holen (HttpClient, HTML-Link-Auswertung, Formaterkennung)
    Launcher.cs        Starten (ShellExecute, runas, AppsFolder über explorer.exe), Ordner-Pulldown, Verknüpfungen auflösen, URL-Erkennung
    EdgeWatcher.cs     Randzonen-Überwachung (Timer 40 ms, GetCursorPos)
    SettingsWindow.cs  Einstellungsfenster (im Code gebaut, Debounce 350 ms)
    Dialogs.cs         Autostart, InputBox, ItemPropertiesWindow, BackupWindow
    EdgePreview.cs     Anzeige der Randzonen am Bildschirm, solange die Einstellungen offen sind
    SystemIcons\       Mitgelieferte Icons (Herunterfahren, Neu starten), werden nach App\SystemIcons kopiert
    DragGhost.cs       Schwebendes Kachel-Abbild beim Ziehen ausserhalb des Fensters
    PeIcons.cs         Icons selbst aus Programmdateien lesen (PE-Ressourcen -> .ico im Speicher), Rückfall wenn PrivateExtractIcons scheitert
    (Projektstamm) RELEASE-NOTES.md = Text des nächsten Releases; .github/workflows/release.yml = Release-Automatik
    HelpWindow.cs      Hilfe-Fenster (HELP-DE/EN.md, Themen + Suche, kleiner Markdown-Leser), F1 in allen Fenstern (RegisterClassHandler)
    SystemActions.cs   Eingebaute Funktionen "draglaunch:…" (Explorer/Startmenü neu starten, Icon-Cache, Bildschirm aus, DNS, Zwischenablage) + Toast
    UpdateCheck.cs     Prüfung auf neue Version (GitHub-API releases/latest, Tag vNN), Ergebnisfenster
    AppWindows.cs      Hauptfenster eines laufenden Programms finden und nach vorne holen
    AudioVolume.cs     Lautstärke/Stumm des Standard-Ausgabegeräts (Core Audio)
    ExplorerWindows.cs Offene Explorer-Fenster finden (Shell.Application.Windows) und nach vorne holen, nur sichtbarer Tab
    SmartTiles.cs      Schlaue Kacheln: Papierkorb, Konsolen im Explorer-Ordner, Läuft-Erkennung, Zeit-Herunterfahren
    WindowsTools.cs    Listen für „Windows-Funktion hinzufügen“ (statisch, MMC, Steam, AppsFolder) + Fenster
    About.cs           AppInfo.Version (ganzzahlig), UiScale (Dialog-Vergrösserung), AboutWindow
    Sounds.cs          Klick-Sound (winmm PlaySound, Auswahl aus dem Ordner Sound)
    Sound/*.wav        Mitgelieferte Sounds (werden nach App\Sound kopiert)
    ColorPicker.cs     Windows-Farbwähler (für Einstellungen und Kachelfarbe)
    Native.cs          P/Invoke
    DragLaunch.ico / DragLaunch256.png / DragLaunch-icon.svg   App-Icon
```

Laufzeit-Ordner beim Benutzer: `App\DragLaunch.exe` (+ .dll/.json), `DragLaunch.ini`, `Backup\` (Backups), `Icons\`, `Languages\`, `Sound\`, `DragLaunch.log` (nur bei Fehlern) und `DragLaunch_trace.log` (nur bei `Debug=1`).

## 4. INI-Format (DragLaunch.ini)

```ini
[Settings]
FontSize=18
TabFontSize=22
IconSize=70
CellWidth=95
MaxLabelLines=3
Columns=18
Rows=2
Language=            ; leer = nach Windows-Sprache
ShowTiles=1
DialogScale=1.5
CustomColors=#FFFFFF,...
FrameColor=#D80000
BackgroundColor=#050C05
TabTextColor=...
ActiveTabColor=...
ActiveTabTextColor=...
LabelColor=...
OffsetLeft=150
OffsetBottom=5
UseWorkArea=1
PositionLocked=0
ShowInTaskbar=0
ActivationDelayMs=400
EdgeThickness=2
ActivateFocus=0
IgnoreFullscreen=1
EdgeBottom=1
EdgeBottomFrom=10
EdgeBottomTo=40
...                  ; Top/Left/Right analog
EdgePauseApps=VPinballX_GL64, VPinballX64
ShowRunning=1        ; laufende Programme mit Punkt markieren
PowerTimer=          ; geplantes Herunterfahren/Neustarten (s|r + Zeitpunkt), leer = keins
PowerTimerLast=60    ; zuletzt eingegebene eigene Zeit in Minuten
UpdateCheck=0        ; 1 = beim Start (nach 15 s) auf GitHub nach neuer Version suchen
UpdateSeen=0         ; zuletzt gemeldete neue Version, damit jede nur einmal gemeldet wird
StartTab=            ; Tab nach dem Start (Name), leer = zuletzt verwendeter
ConfirmPower=1       ; vor Herunterfahren/Neustart/Abmelden usw. nachfragen
BackupFolder=        ; leer = App\Backup; sonst eigener Ordner (%Variablen%, relativ = ab App-Ordner)
BackAfterLaunch=1
Sound=01 Tick.wav    ; leer = kein Sound
ContextFontSize=14   ; Schrift der Menüs
FolderClick=Open|Menu
FolderWindow=Reuse|New   ; Ordner schon offen: Fenster nach vorne holen oder neues
AppWindow=Reuse|New      ; Programm läuft schon: Fenster nach vorne holen oder neu starten
MenuFontSize=18
MenuIconSize=32
Debug=1              ; optional

[Tabs]
Count=14
Active=9             ; 1-basiert

[Tab1]
Name=Util
ItemCount=12
Item1.Path=...       ; Datei, Ordner, URL, ms-settings:…, shell:AppsFolder\…, steam://rungameid/…, %SystemRoot%\…
Item1.Label=...
Item1.Arguments=...  ; optional
Item1.WorkDir=...    ; optional
Item1.Icon=Icons\x.png   ; optional, relativ zum App-Ordner
Item1.Col=0          ; Kachel-Spalte, 0-basiert
Item1.Row=0          ; Kachel-Zeile, 0-basiert
Item1.RunAsAdmin=1   ; optional
Item1.FolderClick=Menu|Open   ; optional, sonst globaler Standard
Item1.FolderWindow=Reuse|New  ; optional, sonst globaler Standard (gilt für Ordner und Programme)
Item1.Color=#204060  ; optional, Kachelfarbe
Item1.Confirm=Ask|Never     ; optional, Rückfrage vor dem Start
Item1.Window=Minimized|Maximized   ; optional, Fensterart beim Start (ProcessStartInfo.WindowStyle)
; je Tab zusätzlich optional: Color=#RRGGBB (Tabfarbe)
```

**Rückwärtskompatibilität:** Neue Schlüssel bekommen immer einen Standardwert, damit alte INIs ohne Anpassung weiterlaufen. Alte `X/Y`-Positionen werden in Kacheln umgerechnet (`NormalizeCells`).

Migrationen in `ConfigStore.Load()`:
- `shell:AppsFolder\steam://…` wird zu `steam://…`.
- Kacheln, die auf `.url`/`.lnk` zeigen, werden aufgelöst.
- Eigene Icons werden in den Ordner `Icons` eingesammelt.

## 5. Konventionen (wichtig!)

**Versionen**
- Nur **ganze Zahlen**, angezeigt als `01, 02, …`.
- Bei jeder Auslieferung `AppInfo.Version` in `src/About.cs` **und** `<Version>N.0.0</Version>` in `src/DragLaunch.csproj` erhöhen.

**Texte**
- **Keine festen UI-Texte** im Code. Neuer Text = neuer Eintrag `("schlüssel", "Deutsch", "English")` in `Lang.cs` → `Raw`. Im Code `L.T("schlüssel")` bzw. `L.F("schlüssel", args)`.
- Die Sprachdateien werden beim Start automatisch um neue Schlüssel ergänzt, Änderungen des Benutzers bleiben erhalten.

**Sprache und Stil**
- Deutsch in Schweizer Schreibweise: **ss statt ß**.

**Rückfragen**
- Beim Entfernen von Icons gibt es **keine** Rückfrage (Benutzerwunsch).

**Auslieferung**
- Immer die ganze ZIP mit Versionsnummer im Namen (`DragLaunch-NN.zip`, z. B. `DragLaunch-47.zip`) mit `src/`, `build.bat`, `README.md`, `HANDOFF.md`, `PROMPT.md`, `docs/`.
- **Ablauf neuer Versionen:** Claude schreibt den Projektstand direkt in den GitHub-Repository-Ordner des Benutzers (`G:\Daten\=WORK-USER\Dokumente\GitHub\DragLaunch`). Der Benutzer testet, startet `make_release.bat`, committet und pusht in GitHub Desktop und legt den Release `vNN` mit der ZIP an.
- **Veröffentlichung auf GitHub** (quelloffen, nicht kommerziell): README.md ist die zweisprachige Startseite (EN/DE). Jeder baut selbst mit `build.bat` (prüft .NET 10 SDK, Meldungen DE/EN); Updates = neue ZIP über den Ordner entpacken + `build.bat`, der Ordner `App` mit den Benutzerdaten bleibt unberührt. Keine persönlichen Daten (Rechnernamen, Benutzerpfade) in Code, Kommentaren und Doku.
- HANDOFF.md, PROMPT.md, INSTALL-DE/EN (falls Installation betroffen) und beide CHANGELOG-Dateien (DE/EN, benutzerfreundlich formuliert, neueste Version oben) bei jeder Version nachführen.
- Die Produktblätter (`python3 docs/make_sheets.py`) neu erzeugen, wenn sich Funktionen oder die Version ändern. Neuer Screenshot: `docs/assets/screenshot.png` ersetzen.

**Prüfen ohne Compiler**
- Im Claude-Arbeitsbereich gibt es **kein .NET/Windows**. Der Code kann dort nicht kompiliert werden.
- Vor der Auslieferung mindestens prüfen: Klammerbilanz pro Datei, alle `L.T`/`L.F`-Schlüssel in `Lang.cs` vorhanden.
- Der Benutzer baut mit `build.bat` und meldet Fehler zurück.

**Benutzerumgebung**
- .NET 10 SDK 10.0.404 installiert. Auf dem Benutzer-PC ist **keine NuGet-Quelle** eingerichtet, deshalb ohne `-r win-x64` / self-contained bauen.

- **Tooltips:** Zu jedem angezeigten Text `<schlüssel>` gehört bei Bedarf `<schlüssel>.tip` in `Lang.cs` (DE/EN). `L.TipFor(text, prefix)` findet ihn über den angezeigten Text; `MI()` (Menüs), `SettingsWindow.AddRow` (Präfix `s.`) und `Dialogs.Place` (Präfix `props.`) setzen ihn automatisch. **Jede neue Funktion bekommt ihren `.tip`** (und ab dem Hilfe-Fenster ihren Abschnitt in HELP-DE/EN.md). Gleicher Text mit anderer Bedeutung: Präfix entscheidet, sonst lieber kein Tooltip.
- **Hilfe:** `HELP-DE.md` / `HELP-EN.md` im Projektstamm (auf GitHub lesbar), per csproj neben die EXE kopiert. Kapitel = `## Titel {#id}`; F1 wählt das Kapitel nach Fenstertyp (`HelpWindow.TopicFor`: start, settings, tile, wintools, backup). Unterstützt nur: Absätze, `- ` Listen, Tabellen, `### `, **fett**, `Code`, Webadressen. **Jede neue Funktion bekommt ihren Abschnitt in beiden Dateien** (wie den Tooltip). Menünamen in der Hilfe genau wie in Lang.cs schreiben.
- **Sprachdateien nachführen:** `Languages\<Sprache>.ini` hat `[Strings]` (verwendete Texte) und `[Original]` (eingebauter Text beim letzten Schreiben). Ändert sich ein eingebauter Text und der Datei-Text ist noch der alte Original-Text, wird der neue übernommen; selbst angepasste Texte bleiben. Alte Dateien ohne `[Original]`: nur Schlüssel in `ChangedBeforeOriginal` werden ersetzt.

## 6. Stolpersteine, die schon einmal Probleme gemacht haben

- **Randloses WPF-Fenster und Auflösungswechsel:** WPF merkt sich die maximale Fenstergrösse aus `WM_GETMINMAXINFO` beim Erstellen. Ein Fenster mit `WindowStyle=None` (WS_POPUP, kein Rahmen) bekommt die Nachricht danach nie wieder, also bleibt `SizeToContent` auf die alte Bildschirmbreite begrenzt. Lösung: `RefreshSizeLimit` (Nachricht selbst senden).
- **HwndSource-Hooks erst in `SourceInitialized` anhängen:** Im Konstruktor ist das Fenster-Handle noch 0, `HwndSource.FromHwnd(0)` wirft „Hwnd mit dem Wert Null ist ungültig“ (v56-Testfehler).
- **Fokus-Weitergabe durch Windows:** Versteckt/minimiert/schliesst sich das aktive Fenster, aktiviert Windows das nächste in der Z-Reihenfolge – oft DragLaunch, wenn man es kurz vorher benutzt hat. Erkennbar an WM_ACTIVATE mit unsichtbarem/minimiertem/NULL-Vorgänger (siehe v56).
- **Explorer-Tabs (Windows 11):** `Shell.Application.Windows()` liefert jeden Tab als eigenen Eintrag mit dem HWND des ganzen Fensters. Einen bestimmten Tab auswählen geht nicht sauber; deshalb nur sichtbare Tabs als „offen“ werten.
- **Ablegen aus Archivprogrammen:** 7-Zip & Co. liefern Pfade im Temp-Ordner und löschen die Dateien, sobald `Drop` zurückkehrt. Solche Dateien im Drop-Handler selbst verarbeiten, nie per `Dispatcher.BeginInvoke` verschieben.

1. **`DpiChanged` ist ein Routed Event.** Jedes neue `Image` löst es aus, auch ohne echte Änderung. Ohne Filter (`OriginalSource == this` und tatsächlich geänderter DPI-Wert) entsteht eine **Endlosschleife**: Die Oberfläche friert ein.
2. **Nie** innerhalb von Layout- oder Größen-Ereignissen Kinder neu aufbauen oder das Fenster verschieben. Stattdessen `RenderLater()` / `PositionLater()` verwenden (Dispatcher, Priorität Loaded). Sonst kommt „Der Enumerator ist ungültig…“.
3. TextBlock mit Wrap und TextTrimming bei langen Wörtern war verdächtig für Hänger. Deshalb gibt es einen eigenen Umbruch (`WrapLabel`, bevorzugt nach Leerzeichen, `_`, `-` oder `.`).
4. Die Shell liefert über 48 px kleine Icons **mit weissem Rahmen** (Jumbo-Liste). Deshalb: `.exe/.cpl/.dll/.icl/.scr/.ocx` über `PrivateExtractIcons`, sonst `ShellNoFrame` (Rahmen-Erkennung, dann 48 px). Zwei Rahmenarten: alt = gefülltes weisses Quadrat (helle Ecken), neu (Windows 11, z. B. `shell:AppsFolder\Microsoft.AutoGenerated.{…}`) = dünne helle Linie rundherum mit durchsichtigem Inneren (`HasThinFrameLine`: helle Linie auf gleicher Höhe an allen vier Seiten, innen daneben nicht hell). Ist auch die 48-px-Abfrage gerahmt (Eintrag hat nur ein 32-px-Icon), werden 32, 24 und 16 px versucht. Scheitert `PrivateExtractIcons` (z. B. Icon-Ressourcen mit der Nummer 0, wie bei py2exe-Programmen wie EventGhost – `MAKEINTRESOURCE(0)` ist NULL), liest `PeIcons.ExtractIco` die Gruppe selbst aus der Datei und `FromIcoBytes` wählt die passende Grösse; erst danach kommt die Shell. `shell:AppsFolder\{KnownFolder}\…\x.exe` wird zuerst in einen echten Pfad aufgelöst.
5. `.cpl`/`.dll` liefern über die Shell nur ein generisches Icon, deshalb kommt das Icon aus der Ressource mit Index 0.
6. `string.GetHashCode()` ist pro Prozess zufällig. Für den Mutex-Namen wird deshalb FNV-1a verwendet.
7. Statische Felder werden in Textreihenfolge initialisiert (betraf `Lang.cs`: `_builtin` erst in `Load` setzen).
8. Ein WPF-`MenuItem` mit Untermenü löst kein `Click` aus. Lösung: `PreviewMouseLeftButtonUp` mit `OwningMenuItem`.
9. Die App wurde aus `App\` gestartet, während gebaut wurde: Datei gesperrt. `build.bat` beendet sie jetzt vorher.
10. Für `.url`-Dateien ohne Icon zeigt Windows nur ein weisses Blatt. Deshalb bei Webadressen kein Windows-Icon übernehmen, sondern das Favicon holen.
11. Nach passivem Einblenden (ohne Fokus) holt ein Klick auf das bereits aktive Fenster dieses **nicht** nach vorne, denn Windows ändert die Z-Reihenfolge nur bei einem Aktivierungswechsel. Gelöst mit der Klick-Beobachtung (siehe Einblenden).
12. **Netzlaufwerke** (z.B. `V:\`): Ist das Laufwerk nicht erreichbar, blockieren `File.Exists` und die Shell-Icons sehr lange. Deshalb `ShellIcons.Reachable()`: Netzwerk-Computer (`\\SERVER`) per TCP-Port 445 (1,5 s), Freigaben zuerst Rechner, dann Ordner (0,8 s), Netzlaufwerke Ordner (0,8 s). Ergebnis zwischengespeichert: erreichbar 60 s, nicht erreichbar 15 s. Nicht erreichbar → `OfflineIcon` (Weltkugel für Rechner/Ordner, sonst Dateityp), nie dauerhaft gespeichert. Netzwerk-Icons laden auf einem eigenen Thread (`IconLoader-Netz`), damit lokale und eigene Icons nicht warten. Der Hauptfenster-Timer `_netRetry` (20 s) prüft alle Netzwerk-Kacheln des aktiven Tabs erneut: wieder erreichbar → echtes Icon, weg → Weltkugel. Wartezeiten im Netz-Thread werden nicht protokolliert.
13. **Drop-Effekt:** Der Explorer erlaubt bei Netzwerk-Computern und Shell-Ordnern nur `Link`. Wird in DragOver fest `Copy` gesetzt, verweigert Windows das Ablegen. Deshalb `AcceptEffect` (Copy, sonst Link, sonst Move).
13a. `Path.GetFileName("\\\\SERVER\\Freigabe")` liefert einen leeren Text, weil das die Pfad-Wurzel ist. `MakeLabel` bestimmt den letzten Namensteil deshalb selbst.
13b. **Hänger-Protokoll:** Der Watchdog läuft immer und schreibt Hänger über 5 s nach `DragLaunch.log` (Beginn und Dauer). Die ausführliche Diagnose (`DragLaunch_trace.log`) gibt es weiterhin nur mit `Debug=1`.
13c. **Tab-Wechsel langsam:** Früher wurden alle Icons eines Tabs beim Zeichnen synchron im UI-Thread geladen (Shell, Netzlaufwerke, Cloud-Dateien). Nach jedem `ShellIcons.ClearCache()` (Favicon geholt, Eigenschaften geändert, DPI-Wechsel, Backup) dauerte der nächste Wechsel deshalb Sekunden. Seit 20: Kacheln sofort zeichnen, fehlende Icons über `IconLoader` im Hintergrund. Alles, was ShellIcons zurückgibt, muss **eingefroren** (`Freeze`) sein. Langsame Icons (> 1 s) und langsame Tab-Wechsel (> 0,4 s) stehen in `DragLaunch.log`.
13e. **Win32-Strukturen auf 64 Bit:** Kein `Pack=4` aus alten 32-Bit-Beispielen übernehmen (z.B. `SHQUERYRBINFO`), sonst stimmt `cbSize` nicht und die Funktion meldet E_INVALIDARG.
13d. **Doppelte Sprachschlüssel** in `Lang.cs` (`Raw`) lassen DragLaunch beim Start abstürzen (`ToDictionary`, Version 31: `wt.fonts`). Vor jeder Auslieferung auf doppelte Schlüssel prüfen.
14. Position: In WPF-Einheiten lag das Fenster bei gemischten DPI-Werten ausserhalb des Bildschirms. Deshalb physische Pixel mit `SetWindowPos`.

## 7. Versionsverlauf

| Version | Inhalt |
|---|---|
| 1.0.x (vor Umstellung) | Grundgerüst, Build-Fix, DPI-Endlosschleife, Diagnose |
| 1.1.x | Kachelraster, App-Icon, Farbwähler, Ordnerliste klickbar, Icons-Ordner, ICO-Auswahl |
| 1.2.x | Windows-Funktionen, Store-Apps, Grössen der Ordnerliste, .cpl-Icons, Entfernen ohne Rückfrage, MMC-Konsolen |
| 01 | Ganzzahlige Versionen, About-Fenster, Dialog-Vergrösserung |
| 02 | Duplizieren mit Shift |
| 03 | Keine weissen Rahmen um Programm-Icons |
| 04 | Steam-Spiele; Reparatur `shell:AppsFolder\steam://` |
| 05 | Rahmenlose Icons für `shell:AppsFolder`-Einträge (Known-Folder-Auflösung) |
| 06 | `.url`/`.lnk` beim Reinziehen auflösen, Icon übernehmen, Migration |
| 07 | Sprachdateien Deutsch/Englisch (`Languages\`), Umschaltung in den Einstellungen |
| 08 | Nach dem Einblenden geht DragLaunch beim Klick auf ein anderes Fenster wieder dahinter |
| 09 | Favicons von Webseiten automatisch laden, „Favicon neu laden“ im Rechtsklick-Menü |
| 10 | Nach dem Starten in den Hintergrund; Randzone pausieren bei bestimmten Programmen (VR); Schutz vor Hängern bei Netzlaufwerken; Hänger-Protokoll |
| 11 | Backups im Unterordner `Backup`; einstellbarer Klick-Sound aus dem Ordner `Sound` |
| 12 | Kachelfarben; Schriftgrösse der Menüs; Topmost-Wächter, „In den Hintergrund“ und Esc |
| 13 | Beschriftung passt sich hellen Kachelfarben an (Schwarz/Weiss nach Kontrast) |
| 14 | Tabfarben mit automatischer Schriftfarbe; Netzwerk-Computer (`\\SERVER`) reinziehen und öffnen (Netzwerk-Ordner und Liste funktionieren nicht, vom Benutzer verworfen) |
| 15 | „Netzwerk“ (`shell:NetworkPlacesFolder`) in „Windows-Funktion hinzufügen“ unter Ordner |
| 16 | Ablegen mit der von der Quelle erlaubten Art (Copy, sonst Link/Move), damit Netzwerk-Computer und Shell-Ordner abgelegt werden können |
| 17 | Kurze Meldung „… ist nicht erreichbar.“ bei Netzwerkfehlern (Sprachschlüssel `launch.unreachable`) |
| 18 | Netzwerk-Freigaben (`\\SERVER\Freigabe`) bekommen beim Reinziehen einen Namen; leere Beschriftungen werden beim Laden ergänzt |
| 19 | Kachelfläche (Farbe, Hover) auf den Kachelrahmen begrenzt (`TileInset` = 2 px), dadurch Zwischenräume |
| 20 | Schneller Tab-Wechsel: Icons im Hintergrund laden (`IconLoader`), aktiven Tab verzögert speichern (`ConfigStore.SaveSoon`, `Flush` beim Beenden), Sound im Hintergrund; langsame Wechsel und Icons werden protokolliert |
| 21 | Randzonen werden bei offenen Einstellungen am Bildschirmrand angezeigt; rund 50 weitere Windows-Einstellungsseiten und die Datenträgerbereinigung in „Windows-Funktion hinzufügen“ |
| 22 | Mehrfachauswahl mit Strg+Klick (Gruppe ziehen/kopieren, Kontextmenü: einfärben, starten, in Tab verschieben/kopieren, entfernen); „Windows-Funktion hinzufügen“ mit aufklappbaren Gruppen |
| 23 | Zwölf neue Klick-Sounds (01 Tick … 12 Tick) statt Klick/Plopp/Tick |
| 24 | Netzwerk-Icons auf eigenem Thread (eigene/lokale Icons zuerst); Netzwerk-Kacheln alle 20 s neu geprüft (echtes Icon ↔ Weltkugel); Netzwerk-Computer per Port 445 geprüft; Sounds mit Leerzeichen benannt |
| 25 | Backup-Speicherort in den Einstellungen wählbar (`BackupFolder`, leer = `App\Backup`); Wiederherstellen listet auch ältere Backups am Standard-Ort |
| 26 | Backups als Ordner `DragLaunch_JJJJMMTTa` mit `DragLaunch.ini` + Kopie von `Icons\`; Wiederherstellen kopiert INI und Icons zurück (vorhandene Icons bleiben); alte .ini-Backups weiter wiederherstellbar („nur Einstellungen“). `build.bat` bricht ab, wenn sie im Programmordner liegt (verhindert `App\App`). |
| 27 | Gruppe „Energie und Sitzung“ (Herunterfahren, Neu starten, erweiterte Startoptionen, Abmelden, Ruhezustand, Energie sparen, Sperren) mit Rückfrage (`ConfirmPower`, `Launcher.IsPowerAction`); weitere Werkzeuge (Explorer, Editor, Lautstärkemixer, Zeichentabelle, Lupe, Remotedesktop) und Verwaltung (msconfig, Systemwiederherstellung, dxdiag, Speicherdiagnose) |
| 28 | „Windows-Funktion hinzufügen“: Rollbalken springt nicht mehr bei zugeklappten Gruppen – ausgeblendete Zeilen werden aus der ListBox entfernt statt `Collapsed` (Liste `_all`), Auswahl und Scrollposition bleiben |
| 29 | Start-Tab wählbar (`StartTab`, Name; leer = zuletzt verwendet, angewendet in `ConfigStore.Load`); Einstellungen behalten beim Tippen den Fokus (`ApplyNow` stellt Fokus wieder her; EdgePreview-Balken werden wiederverwendet und ohne `TopMost`-Property erzeugt, das aktivierte sie); Randzonen-Anzeige 16 px, lila/gelb gestreift; Suche mit mehreren Begriffen (alle müssen vorkommen); `_netRetry`-Timer nur einmal anlegen |
| 30 | Herunterfahren und Neu starten je „mit Rückfrage“ und „sofort“, mit mitgelieferten Icons (`src\SystemIcons\*.ico`, beim Hinzufügen nach `Icons` übernommen); Rückfrage pro Kachel (`ItemData.Confirm` = Default/Ask/Never, INI `ItemN.Confirm`, im Eigenschaften-Dialog wählbar) |
| 31 | Eingabeaufforderung, PowerShell und Terminal auch als Administrator (`Entry.Admin` → `RunAsAdmin`); weitere Einträge: Windows-Tools, Windows-Features, netplwiz, Erweiterte Systemeinstellungen, Geräte und Drucker, Anmeldeinformationsverwaltung, Ordner (Desktop, Dokumente, Bilder, AppData, Senden an, Autostart alle, TEMP, Schriftarten); Suche findet auch Dateinamen/Argumente („cmd“); `Available` akzeptiert Ordner |
| 32 | Tabs per Drag & Drop umsortieren (Maus auf `TabStrip` gefangen, Live-Verschieben mit `MoveTabTo`, gespeichert beim Loslassen) |
| 33 | Schlaue Kacheln (`SmartTiles.cs`): Papierkorb (Icon voll/leer über `SHGetStockIconInfo`, Tooltip Anzahl/Grösse, Rechtsklick leeren mit Windows-Rückfrage, Dateien hineinziehen = löschen); cmd/PowerShell/Terminal auf Explorer-Fenster oder Desktop ziehen = dort öffnen (`ExplorerFolderUnderCursor`, Shell.Application, Tab per Fenstertitel), Ordner auf Konsolen-Kachel ziehen = dort öffnen; „Läuft“-Punkt (`ShowRunning`, Prozesspfade per `QueryFullProcessImageName`, alle 3 s im Hintergrund, Farbe = Beschriftungsfarbe); Herunterfahren/Neustart zeitgesteuert (Rechtsklick → Zeitgesteuert, `shutdown /t`, Restzeit-Badge, Abbrechen per Kachel oder Hauptmenü, `PowerTimer` in der INI) |
| 34 | Papierkorb-Icon wechselt jetzt (`SHQUERYRBINFO` ohne `Pack=4` – auf 64 Bit 24 Byte, sonst E_INVALIDARG; Papierkorb-Kacheln laden ihr Icon nicht über den IconLoader); schwebendes Abbild beim Ziehen ausserhalb des Fensters (`DragGhost.cs`, klickdurchlässig, 18 px neben dem Zeiger) mit Hinweis „… öffnen in: Ordner“ für Konsolen |
| 35 | Hinweis beim Ziehen in der Schriftgrösse der Kacheln (`FontSize`); Rechtsklick „Bearbeiten“ für Skripte (.bat .cmd .ps1 .vbs .reg; Windows-Verb „edit“, sonst Notepad) |
| 36 | Zeitgesteuertes Herunterfahren/Neustarten wieder entfernt (gehört nicht zum Launcher-Zweck; dafür gibt es eigene Tools). `PowerTimer` wird nicht mehr gelesen/geschrieben, Timer der schlauen Kacheln läuft nur noch alle 3 s |
| 37 | Zeitgesteuertes Herunterfahren/Neustarten wieder drin (Stand v35) plus „Andere Zeit …“: `TimeInputBox` in Dialogs.cs (Stunden 0–99, Minuten 0–59, Mausrad zählt, zeigt Endzeit an), letzte eigene Zeit in `PowerTimerLast` (Minuten) |
| 38 | Fensterart pro Kachel (`ItemData.Show` = Normal/Minimized/Maximized, INI `ItemN.Window`, im Eigenschaften-Dialog „Fenster“, wirkt über `ProcessStartInfo.WindowStyle`; Windows-Terminal als Standardkonsole kann „Minimiert“ ignorieren). Update-Prüfung `UpdateCheck.cs`: `https://api.github.com/repos/andrebiedermann63/DragLaunch/releases/latest`, Zahl aus `tag_name` mit `AppInfo.Version` verglichen, Fenster mit Release-Text und „Download-Seite öffnen“ (lädt nichts selbst); Hauptmenü und Info-Fenster; Einstellung `UpdateCheck` (Standard aus) prüft 15 s nach dem Start still und meldet jede Version nur einmal (`UpdateSeen`). Info-Fenster: GitHub-Knopf und Lizenzzeile |
| 39 | Weitere weisse Icon-Rahmen beseitigt: `.scr` (Bildschirmschoner) und `.ocx` holen ihr Icon wie `.exe` direkt aus der Datei; Rahmen-Erkennung erkennt zusätzlich den dünnen Windows-11-Rahmen (`HasThinFrameLine`), z. B. bei automatisch erzeugten Startmenü-Einträgen `Microsoft.AutoGenerated.{…}` |
| 40 | `ShellNoFrame`: Rahmen-Prüfung bei jeder Grösse und Rückfall auf 48 → 32 → 24 → 16 px, bis ein Icon ohne Rahmen kommt (AutoGenerated-Einträge haben oft nur 32 px, dann ist auch 48 px gerahmt) |
| 41 | Eingebaute Funktionen (`SystemActions.cs`, Pfad `draglaunch:<name>`, in `Launcher.Start` vor allem anderen abgefangen): `restart-explorer` (Explorer der eigenen Sitzung per `Process.Kill`, bis 3 s warten ob Windows ihn selbst startet, sonst `explorer.exe` starten), `restart-startmenu` (StartMenuExperienceHost/SearchHost/SearchApp beenden, Windows startet sie selbst), `refresh-icons` (`ie4uinit.exe -show` + `SHChangeNotify(SHCNE_ASSOCCHANGED)` + `MainWindow.ReloadAll`), `monitor-off` (`WM_SYSCOMMAND/SC_MONITORPOWER=2` an das eigene Fenster, 800 ms verzögert), `flush-dns` (`DnsFlushResolverCache` aus dnsapi.dll), `clear-clipboard`. Rückmeldung als kleiner Toast beim Mauszeiger (ohne Fokus, 1,8 s). In den Windows-Funktionen: neue Gruppe „Reparieren“, „Bildschirm aus“ unter Energie, „Zwischenablage leeren“ unter Werkzeuge; eigene Icons in `src\SystemIcons\` (mit PIL gezeichnet). Bewusst weggelassen: Grafiktreiber-Neustart (Tastendruck-Simulation, Defender) und TEMP leeren (Datenverlust) |
| 42 | Generischer Rückfall für Programm-Icons: `PeIcons.cs` liest RT_GROUP_ICON/RT_ICON direkt aus der PE-Datei (32/64 Bit, benannte und nummerierte Ressourcen, auch ID 0) und baut eine .ico im Speicher; `FromIconResource` nutzt das, wenn `PrivateExtractIcons` nichts liefert. `FromIco` → `FromIcoBytes` |
| 43 | Info-Fenster: Knöpfe in zwei Reihen (GitHub / Nach neuer Version suchen / App-Ordner als WrapPanel, darunter OK rechts), vorher wurde links ein Knopf abgeschnitten |
| 44 | Startmenü-Adressen `shell:AppsFolder\{Known-Folder-GUID}\…\x.exe` werden beim Hineinziehen durch den echten Pfad ersetzt (`Launcher.ResolveStartMenuPath`, nutzt `ShellIcons.ResolveAppsFolderFile`, nur wenn die Datei existiert; Arbeitsordner = Programmordner wenn leer). Hauptmenü „Startmenü-Adressen in Programmpfade umwandeln“ für bestehende Kacheln, vorher automatisches Backup, Toast mit Anzahl. Store-Apps (`…!App`), `Microsoft.AutoGenerated.{…}`, Steam und URLs bleiben unverändert. README nennt jetzt beide Vorbilder: DragThing und CoolTabs von Alerma |
| 45 | Windows-Funktionen: „Datenträgerbereinigung mit Systemdateien“ = `cleanmgr.exe` mit `A()` (als Administrator); elevated öffnet cleanmgr direkt im Modus „Systemdateien bereinigen“. Bewusst ohne `/LOWDISK`/`/VERYLOWDISK` (hakt alles an, je nach Windows auch „Downloads“) |
| 46 | Tooltips für Hauptmenü, Kachel-, Tab- und Auswahlmenü, Einstellungen und Eigenschaften (rund 80 `.tip`-Einträge, `L.TipFor`). „Startmenü-Adressen in Programmpfade umwandeln“ heisst jetzt „Startmenü-Kacheln auf echte Programmpfade umstellen…“. Sprachdateien mit Abschnitt `[Original]`, damit geänderte eingebaute Texte ankommen |
| 47 | Hilfe-Fenster (`HelpWindow.cs`): Hauptmenü „Hilfe… (F1)“ und F1 in jedem Fenster (Kapitel nach Fenstertyp), Themenliste mit Suche (alle Wörter), Inhalt aus `HELP-DE.md`/`HELP-EN.md` (13 Kapitel). Fehlt die Datei, Hinweis mit GitHub-Link. Tooltip „Windows-Funktion hinzufügen“ korrigiert (Einträge werden mit „Hinzufügen“/Doppelklick übernommen, nicht gezogen) |
| 48 | Dateien auf eine Ordner-Kachel ziehen = dorthin verschieben/kopieren wie im Explorer (`SmartTiles.DropFolder/ShouldMove/CopyOrMove`, SHFileOperation FO_MOVE/FO_COPY mit FOF_ALLOWUNDO). Ohne Taste: gleiches Laufwerk = verschieben, sonst kopieren; Shift = verschieben, Strg = kopieren. Hinweis-Popup unter der Kachel („Verschieben nach: …“). Nicht erreichbarer Netzordner: nichts tun, Hinweis. Dateien, die schon im Zielordner liegen, werden übersprungen. Als Kachel hinzufügen = auf leeren Platz ziehen (bewusst keine Alt-Taste) |
| 49 | Ordner-Kachel: Dateien aus dem Temp-Ordner (Archivprogramme wie 7-Zip/WinRAR packen beim Ziehen dorthin aus und löschen nach dem Drop wieder) werden sofort und synchron im Drop kopiert (`SmartTiles.FromTempFolder`), immer Kopieren, auch im Hinweis. Vorher: verzögerte Ausführung per BeginInvoke → Dateien schon weg → nichts passierte |
| 50 | Ordner schon offen: `ExplorerWindows.Activate` sucht in `Shell.Application.Windows()` (nur explorer.exe) nach `Document.Folder.Self.Path` (normalisiert, ohne End-Backslash) und holt das Fenster nach vorne (`SW_RESTORE` falls minimiert, `SetForegroundWindow`). Windows-11-Tabs: nur der sichtbare Tab zählt (`IServiceProvider.QueryService(SID_STopLevelBrowser, IShellBrowser)` → `GetWindow` → `IsWindowVisible`); verdeckter Tab = gilt als nicht offen. Neues Fenster = `explorer.exe "pfad"`. Einstellung `FolderWindow=Reuse|New`, pro Kachel `ItemN.FolderWindow`, Rechtsklickmenü und Eigenschaften. Shift+Klick = immer neues Fenster (auch bei Listen-Kacheln). Ordnerliste nutzt den globalen Standard |
| 51 | Fenster nach Auflösungswechsel zu schmal (Booten mit ausgeschaltetem 4K-Monitor): `RefreshSizeLimit` schickt `WM_GETMINMAXINFO` mit aktuellen `SM_CX/CYMAXTRACK`-Werten selbst ans Fenster und misst neu aus; aufgerufen bei `DisplaySettingsChanged` (sofort + 800 ms), WorkArea-/Bildschirmgrösse-Änderung, echter DPI-Änderung und beim Start des Grösserziehens |
| 52 | Laufendes Programm nach vorne: `Launcher.StartOrActivate` (Klick, Kontext „Öffnen“, Gruppe „Alle starten“) → `AppWindows.Activate(SmartTiles.TargetExe)`: PIDs per `GetProcessesByName` + `QueryFullProcessImageName`, `EnumWindows` (sichtbar, ohne Owner, kein Toolwindow, Titel, nicht DWM-cloaked), erstes = zuletzt benutzt; `SW_RESTORE` + `SetForegroundWindow` (Rückfall `AttachThreadInput`). Nur ohne Argumente (`CanActivate`), sonst würde z. B. steam.exe -applaunch Steam statt das Spiel zeigen. Kein Fenster gefunden (Tray-Programme) = normal starten. Global `AppWindow=Reuse|New` (`AppReuseWindow`), pro Kachel dasselbe Feld wie bei Ordnern (`ItemN.FolderWindow`), Shift+Klick = neu. Lautstärke-Kachel `draglaunch:volume` (`AudioVolume.cs`, Core Audio IAudioEndpointVolume, Gerät bei jedem Aufruf neu): Klick = stumm, Mausrad ±2 %, Badge oben (jede Sekunde aktualisiert), Icon `SystemIcons\Volume.ico`. „Pfad kopieren“ im Kachelmenü (nicht bei eingebauten Funktionen). Eigenschaften: Bezeichnungsspalte `Auto` (Min 110, Umbruch ab 240), Hinweise umbrechend über zwei Spalten, Fenster 680 breit. Release-Ablauf auf `actions/checkout@v7` und `actions/setup-dotnet@v6` (Node 24, Warnung weg) |
| 53 | Anlass: Windows fuhr unerwartet herunter (Ereignis 1074: shutdown.exe), Verdacht Zufallsklick auf Herunterfahren-Kachel beim Einblenden am Rand. **Start-Protokoll** `Log.Launch` (Zeile „START“ in DragLaunch.log; `Launcher.Start/StartOrActivate/OpenFolder/Open`, `SmartTiles.Schedule/Cancel`, Klicksperre) mit Auslöser `via` (Klick, Menü, Ablegen, Alle starten, Ordnerliste, Ordner auf Konsole, Öffnen) und Markern `[ENERGIE]`/`[Admin]`, auch „abgebrochen bei der Rückfrage“; Log über 1 MB → `DragLaunch.old.log` statt löschen. **Klicksperre**: `_edge.Triggered` merkt `_edgeShownAt`, wenn DragLaunch nicht schon unter dem Mauszeiger lag (`WindowFromPoint`/`GetAncestor`); Mausdruck auf Kachel < 400 ms danach = ignoriert (nur Klick, Ablegen bleibt erlaubt). `AcceptsFiles` = false für shutdown.exe, rundll32.exe und `IsPowerAction` |
| 54 | Favoriten-Tab: `FavEnabled`, `FavTab` (Name), Randzonen `FavBottom/FavTop/FavLeft/FavRight` (je Rand aktivierbar wie die normalen; INI `EdgeFavBottom`, `EdgeFavBottomFrom/To` …, über `ReadEdge/WriteEdge`), `NormalTab`. `EdgeWatcher.Hit` liefert 0/1/2 (Favoritenzone hat Vorrang), Zonenwechsel setzt Verzögerung neu; `Triggered(bool fav)` → `MainWindow.ShowTabForEdge` (Favoritenzone = Favoriten-Tab; normale Zone = `NormalTab`, aber nur wenn gerade der Favoriten-Tab offen ist), Tabwechsel dabei ohne Klick-Sound. `SelectTab` merkt `NormalTab`. `EdgeZones` (EdgeWatcher.cs): `FavActive/FavIndex/Overlaps(side)/OverlapSides/AutoFix` (Prüfung je Rand; Aneinanderstossen erlaubt; AutoFix kürzt die normale Zone auf die grössere Restseite, ganz überdeckt = normale Zone aus). Einstellungen: Abschnitt «Favoriten-Tab» mit rotem Hinweis + «Automatisch anpassen», beim Schliessen Rückfrage bei Überschneidung (Nein = Fenster bleibt offen). Vorschau blau-weiss (`Bar.Fav`). Umbenennen nimmt FavTab/StartTab/NormalTab mit; Löschen des Favoriten-Tabs schaltet die Zone aus (Toast) |
| 55 | „Alle Explorer-Fenster schliessen“ `draglaunch:close-explorer` (Windows-Funktionen → Werkzeuge, Icon `SystemIcons\CloseExplorer.ico`): `ExplorerWindows.CloseAll` sammelt alle `Shell.Application.Windows()`-Einträge von explorer.exe (inkl. Tabs), merkt die Ordner (`LastClosed`, nur im Speicher), ruft dann `Quit()` auf; Anzahl = verschiedene HWNDs. Toast + Start-Protokoll. Rechtsklick auf die Kachel: „Zuletzt geschlossene wieder öffnen (N)“ → `ReopenLast` (je ein neues Fenster über `Launcher.OpenFolder`) |
| 56 | Ungefragte Aktivierung (FastStone Capture versteckt sich vor der Aufnahme → Windows aktiviert das nächste Fenster = DragLaunch): `ActivationHook` (HwndSource-Hook auf WM_ACTIVATE) → `UnaskedActivation`: gewollt, wenn `_summonedAt` < 1,5 s (gesetzt in `BringToFront` und beim Start), Klick auf DragLaunch (Maus darüber + Taste gedrückt), vorheriges Fenster aus eigenem Prozess oder sichtbar und nicht minimiert (Alt+Tab, Taskleiste). Sonst `SendToBack` per Dispatcher + Log.Note. Einstellung `StayBackUnasked` (Standard ein) |
| 57 | Befehl im Feld „Pfad / URL“ trennen: `Launcher.SplitCommand` (Anführungszeichen → Inhalt = Pfad, Rest = Argumente; ohne Anführungszeichen längster Anfang mit Programmendung .exe/.bat/.cmd/.com/.ps1/.vbs/.lnk, der als Datei existiert; URLs/shell:/::{}/Ordner unverändert). Eigenschaften-Fenster: `DataObject.AddPastingHandler` (nach dem Einfügen per Dispatcher) und `LostFocus` → `SplitPath`; Argumente werden ersetzt, Hinweis „Befehl erkannt …“ unter dem Feld |

## 8. Offene Ideen / Backlog (nicht beauftragt, nur angeboten)

**Release-Automatik (ab v48):** `.github/workflows/release.yml` baut bei jedem Push auf `main`, der `src/DragLaunch.csproj`, `RELEASE-NOTES.md` oder die Ablaufdatei selbst ändert, auf `windows-latest` mit .NET 10, erstellt `DragLaunch-NN-Windows.zip` (wie `make_release.bat`) und veröffentlicht `vNN` mit dem Text aus `RELEASE-NOTES.md`. Erste Zeile dort muss `<!-- DragLaunch NN -->` sein = Freigabe; passt sie nicht, wird still übersprungen (Version hochgeladen, aber nicht veröffentlicht). Gibt es `vNN` schon, passiert nichts. Bei jeder Version, die veröffentlicht werden soll: RELEASE-NOTES.md neu schreiben (Änderungen seit dem letzten Release laut GitHub). **Noch offen:** Schreibzugriff für Claude (GitHub-Konto in Claude verbinden, dann `add_repo` mit push); bis dahin schreibt Claude in den lokalen Repository-Ordner und der Benutzer macht Commit + Push in GitHub Desktop.

- Rückgängig (Strg+Z) für Entfernen/Verschieben.
- `build-portable.bat` (self-contained). Braucht `dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org`.
- Veröffentlichung auf GitHub: englisches README mit GIF, LICENSE (MIT), GitHub Actions für Release-ZIPs, winget/Scoop, AlternativeTo, Code-Signierung (z. B. SignPath Foundation).
- Mehrere Monitore (Randzonen und Position derzeit nur auf dem Hauptbildschirm).
- Ausgegraute Steam-Kacheln für deinstallierte Spiele (vom Benutzer **nicht** gewünscht, nur Idee).
