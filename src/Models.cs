using System.Collections.Generic;

namespace DragLaunch
{
    public enum FolderMode { Default = 0, Menu = 1, Open = 2 }

    /// <summary>Ordner schon offen bzw. Programm läuft schon: Standard (aus den Einstellungen), vorhandenes Fenster nach vorne, immer neu.</summary>
    public enum FolderWindowMode { Default = 0, Reuse = 1, New = 2 }

    public class ItemData
    {
        public string Path = "";
        public string Label = "";
        public string Arguments = "";
        public string WorkDir = "";
        public string IconFile = "";
        public int Col = -1;     // Kachel-Spalte (0-basiert)
        public int Row = -1;     // Kachel-Zeile (0-basiert)
        public double X;         // nur noch für Übernahme alter INI-Dateien
        public double Y;
        public bool RunAsAdmin;
        public FolderMode FolderMode = FolderMode.Default;
        public FolderWindowMode FolderWindow = FolderWindowMode.Default;   // Ordner schon offen: nach vorne holen oder neues Fenster
        public string TileColor = "";   // Hintergrundfarbe der Kachel (#RRGGBB), leer = keine
        public ConfirmMode Confirm = ConfirmMode.Default;   // Rückfrage vor dem Starten
        public ShowMode Show = ShowMode.Normal;              // Fenster beim Starten: normal, minimiert, maximiert

        /// <summary>Kopie aller Angaben (für Duplizieren mit Shift).</summary>
        public ItemData Clone() => (ItemData)MemberwiseClone();
    }

    /// <summary>Rückfrage vor dem Starten: Standard (nur Herunterfahren usw., je nach Einstellung), immer, nie.</summary>
    public enum ConfirmMode { Default, Ask, Never }

    /// <summary>Fensterart beim Starten (wie bei einer Verknüpfung "Ausführen:").</summary>
    public enum ShowMode { Normal, Minimized, Maximized }

    public class TabData
    {
        public string Name = "Neu";
        public string Color = "";   // Farbe des Tab-Reiters (#RRGGBB), leer = Standard
        public List<ItemData> Items = new List<ItemData>();
    }

    public class EdgeZone
    {
        public bool Enabled;
        public double From;   // Prozent der Randlänge (0..100)
        public double To;

        public EdgeZone(bool enabled, double from, double to)
        {
            Enabled = enabled; From = from; To = to;
        }
    }

    public class AppSettings
    {
        // Darstellung
        public double FontSize = 12;
        public double TabFontSize = 15;
        public int IconSize = 40;
        public int CellWidth = 78;
        public int MaxLabelLines = 3;
        public int Columns = 22;
        public int Rows = 2;
        public string Language = "";       // Name der Sprachdatei in "Languages" (leer = nach Windows-Sprache)
        public double DialogScale = 1.5;     // Vergrösserung der Dialogfenster (1.0 = normal)
        public bool ShowTiles = false;   // Kacheln immer dezent anzeigen (sonst nur beim Ziehen)
        public bool Debug = false;
        public string CustomColors = "";   // eigene Farben im Farbwähler (#RRGGBB, durch Komma getrennt)       // Diagnose-Protokoll DragLaunch_trace.log

        // Farben (#RRGGBB oder #AARRGGBB)
        public string FrameColor = "#D80000";
        public string BackgroundColor = "#050C05";
        public string TabTextColor = "#FFD24A";
        public string ActiveTabColor = "#3A0000";
        public string ActiveTabTextColor = "#FFFFFF";
        public string LabelColor = "#FFFFFF";

        // Position (Abstand in Pixel bei 100 % Skalierung)
        public double OffsetLeft = 6;
        public double OffsetBottom = 6;
        public bool UseWorkArea = false;      // false = ganzer Bildschirm, true = ohne Taskleiste
        public bool PositionLocked = false;
        public bool ShowInTaskbar = false;

        // Aktivierung über Bildschirmrand
        public int ActivationDelayMs = 400;
        public int EdgeThickness = 2;
        public bool ActivateFocus = false;    // Tastaturfokus übernehmen
        public bool IgnoreFullscreen = true;  // nicht über Vollbild-Apps (Spiele, VR, Videos)
        public string BackupFolder = "";      // leer = Ordner "Backup" im App-Ordner; sonst eigener Ort (auch %Variablen% oder relativ zum App-Ordner)
        public string EdgePauseApps = "";     // Randzone aus, solange eines dieser Programme läuft (Namen ohne .exe, Komma-getrennt)
        public bool StayBackUnasked = true;   // von Windows ungefragt aktiviert (z. B. weil sich ein anderes Fenster versteckt): gleich wieder nach hinten
        public bool BackAfterLaunch = true;   // nach dem Starten eines Elements hinter alle Fenster
        public bool ConfirmPower = true;      // vor Herunterfahren/Neustart/Abmelden/Ruhezustand/Energie sparen nachfragen
        public string PowerTimer = "";        // geplantes Herunterfahren/Neustarten: "s|2026-11-30T20:30:00" (s/r), leer = keins
        public bool UpdateCheck = false;      // beim Start auf GitHub nach neuer Version suchen
        public int UpdateSeen = 0;            // zuletzt gemeldete neue Version (pro Version nur einmal melden)
        public int PowerTimerLast = 60;       // zuletzt eingegebene eigene Zeit in Minuten
        public string StartTab = "";          // Tab nach dem Start (Name); leer = zuletzt verwendeter Tab
        public bool ShowRunning = true;       // laufende Programme mit Punkt markieren
        public string Sound = "";             // .wav im Ordner "Sound", leer = kein Sound
        public double ContextFontSize = 14;   // Schriftgrösse der Rechtsklick- und Hauptmenüs
        public EdgeZone Bottom = new EdgeZone(true, 0, 100);
        public EdgeZone Top = new EdgeZone(false, 0, 100);
        public EdgeZone Left = new EdgeZone(false, 0, 100);
        public EdgeZone Right = new EdgeZone(false, 0, 100);

        // Favoriten-Tab: eigene Randzone, die direkt einen bestimmten Tab zeigt
        public bool FavEnabled = false;
        public string FavTab = "";                              // Name des Favoriten-Tabs
        public EdgeZone FavBottom = new EdgeZone(true, 70, 100);   // Randzonen für den Favoriten-Tab, je Rand
        public EdgeZone FavTop = new EdgeZone(false, 0, 100);
        public EdgeZone FavLeft = new EdgeZone(false, 0, 100);
        public EdgeZone FavRight = new EdgeZone(false, 0, 100);
        public string NormalTab = "";                           // zuletzt benutzter normaler Tab (für die normale Randzone)

        /// <summary>Favoriten-Randzone einer Seite ("Bottom", "Top", "Left", "Right").</summary>
        public EdgeZone FavZoneOf(string side)
        {
            switch (side)
            {
                case "Top": return FavTop;
                case "Left": return FavLeft;
                case "Right": return FavRight;
                default: return FavBottom;
            }
        }

        /// <summary>Normale Randzone einer Seite ("Bottom", "Top", "Left", "Right").</summary>
        public EdgeZone ZoneOf(string side)
        {
            switch (side)
            {
                case "Top": return Top;
                case "Left": return Left;
                case "Right": return Right;
                default: return Bottom;
            }
        }

        // Ordner
        public bool FolderOpensMenu = true;
        public bool AppReuseWindow = true;      // Programm läuft schon: vorhandenes Fenster nach vorne holen (false = neu starten)
        public bool FolderReuseWindow = true;   // Ordner schon offen: vorhandenes Explorer-Fenster nach vorne holen (false = immer neues Fenster)
        public double MenuFontSize = 14;      // Schriftgrösse der Ordnerliste
        public int MenuIconSize = 24;         // Icongrösse der Ordnerliste   // Standard für Ordner: true = Pulldown-Liste, false = öffnen

        public int ActiveTab = 0;

        // Abgeleitete Grössen
        public double LineHeight => System.Math.Ceiling(FontSize * 1.3);
        public double CellHeight => IconSize + 10 + MaxLabelLines * LineHeight + 6;
    }
}
