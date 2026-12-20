using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace DragLaunch
{
    /// <summary>
    /// Liest/schreibt alle Einstellungen und Icons in DragLaunch.ini im Ordner der App.
    /// Jede Änderung wird sofort geschrieben.
    /// </summary>
    public static class ConfigStore
    {
        public const string BaseName = "DragLaunch";
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static string AppDir => AppContext.BaseDirectory.TrimEnd('\\', '/');
        public static string IniPath => Path.Combine(AppDir, BaseName + ".ini");

        public static AppSettings Settings = new AppSettings();
        public static List<TabData> Tabs = new List<TabData>();

        private static bool _saveErrorShown;

        // ---------------------------------------------------------------- Laden

        public static void Load()
        {
            Settings = new AppSettings();
            Tabs = new List<TabData>();

            Dictionary<string, Dictionary<string, string>> ini = null;
            if (File.Exists(IniPath))
            {
                try { ini = Parse(File.ReadAllLines(IniPath, Encoding.UTF8)); }
                catch (Exception ex)
                {
                    MessageBox.Show(L.F("cfg.readfail", ex.Message), "DragLaunch");
                }
            }

            if (ini == null)
            {
                Tabs.Add(new TabData { Name = "Apps" });
                Tabs.Add(new TabData { Name = "Tools" });
                Save();
                return;
            }

            var s = Settings;
            Dictionary<string, string> g = Sec(ini, "Settings");
            s.FontSize = D(g, "FontSize", s.FontSize, 6, 40);
            s.TabFontSize = D(g, "TabFontSize", s.TabFontSize, 6, 40);
            s.IconSize = I(g, "IconSize", s.IconSize, 16, 256);
            s.CellWidth = I(g, "CellWidth", s.CellWidth, 30, 400);
            s.MaxLabelLines = I(g, "MaxLabelLines", s.MaxLabelLines, 0, 6);
            s.Columns = I(g, "Columns", s.Columns, 1, 100);
            s.Rows = I(g, "Rows", s.Rows, 1, 50);
            s.ShowTiles = B(g, "ShowTiles", s.ShowTiles);
            s.Language = S(g, "Language", s.Language);
            s.DialogScale = D(g, "DialogScale", s.DialogScale, 0.8, 3);
            s.Debug = B(g, "Debug", s.Debug);
            s.CustomColors = S(g, "CustomColors", s.CustomColors);

            s.FrameColor = S(g, "FrameColor", s.FrameColor);
            s.BackgroundColor = S(g, "BackgroundColor", s.BackgroundColor);
            s.TabTextColor = S(g, "TabTextColor", s.TabTextColor);
            s.ActiveTabColor = S(g, "ActiveTabColor", s.ActiveTabColor);
            s.ActiveTabTextColor = S(g, "ActiveTabTextColor", s.ActiveTabTextColor);
            s.LabelColor = S(g, "LabelColor", s.LabelColor);

            s.OffsetLeft = D(g, "OffsetLeft", s.OffsetLeft, -10000, 10000);
            s.OffsetBottom = D(g, "OffsetBottom", s.OffsetBottom, -10000, 10000);
            s.UseWorkArea = B(g, "UseWorkArea", s.UseWorkArea);
            s.PositionLocked = B(g, "PositionLocked", s.PositionLocked);
            s.ShowInTaskbar = B(g, "ShowInTaskbar", s.ShowInTaskbar);

            s.ActivationDelayMs = I(g, "ActivationDelayMs", s.ActivationDelayMs, 0, 10000);
            s.EdgeThickness = I(g, "EdgeThickness", s.EdgeThickness, 1, 50);
            s.ActivateFocus = B(g, "ActivateFocus", s.ActivateFocus);
            s.IgnoreFullscreen = B(g, "IgnoreFullscreen", s.IgnoreFullscreen);
            s.EdgePauseApps = S(g, "EdgePauseApps", s.EdgePauseApps);
            s.BackupFolder = S(g, "BackupFolder", s.BackupFolder);
            s.BackAfterLaunch = B(g, "BackAfterLaunch", s.BackAfterLaunch);
            s.StayBackUnasked = B(g, "StayBackUnasked", s.StayBackUnasked);
            s.ConfirmPower = B(g, "ConfirmPower", s.ConfirmPower);
            s.StartTab = S(g, "StartTab", s.StartTab);
            s.ShowRunning = B(g, "ShowRunning", s.ShowRunning);
            s.PowerTimer = S(g, "PowerTimer", s.PowerTimer);
            s.UpdateCheck = B(g, "UpdateCheck", s.UpdateCheck);
            s.UpdateSeen = I(g, "UpdateSeen", s.UpdateSeen, 0, 9999);
            s.PowerTimerLast = I(g, "PowerTimerLast", s.PowerTimerLast, 1, 99 * 60 + 59);
            s.Sound = S(g, "Sound", s.Sound);
            // Version 23: die drei alten Sounds wurden durch 01_Tick … 12_Tick ersetzt. Fehlt der gewählte alte Sound, den ersten neuen nehmen.
            if ((s.Sound == "Klick.wav" || s.Sound == "Plopp.wav" || s.Sound == "Tick.wav")
                && !File.Exists(Path.Combine(AppDir, "Sound", s.Sound)) && File.Exists(Path.Combine(AppDir, "Sound", "01 Tick.wav")))
                s.Sound = "01 Tick.wav";
            s.ContextFontSize = D(g, "ContextFontSize", s.ContextFontSize, 8, 40);
            ReadEdge(g, "Bottom", s.Bottom);
            ReadEdge(g, "Top", s.Top);
            ReadEdge(g, "Left", s.Left);
            ReadEdge(g, "Right", s.Right);
            s.FavEnabled = B(g, "FavEnabled", s.FavEnabled);
            s.FavTab = S(g, "FavTab", s.FavTab);
            ReadEdge(g, "FavBottom", s.FavBottom);   // Schlüssel EdgeFavBottom, EdgeFavBottomFrom, EdgeFavBottomTo …
            ReadEdge(g, "FavTop", s.FavTop);
            ReadEdge(g, "FavLeft", s.FavLeft);
            ReadEdge(g, "FavRight", s.FavRight);
            s.NormalTab = S(g, "NormalTab", s.NormalTab);

            s.MenuFontSize = D(g, "MenuFontSize", s.MenuFontSize, 8, 40);
            s.MenuIconSize = I(g, "MenuIconSize", s.MenuIconSize, 16, 64);
            s.FolderOpensMenu = !string.Equals(S(g, "FolderClick", "Menu"), "Open", StringComparison.OrdinalIgnoreCase);
            s.FolderReuseWindow = !string.Equals(S(g, "FolderWindow", "Reuse"), "New", StringComparison.OrdinalIgnoreCase);
            s.AppReuseWindow = !string.Equals(S(g, "AppWindow", "Reuse"), "New", StringComparison.OrdinalIgnoreCase);

            Dictionary<string, string> t = Sec(ini, "Tabs");
            int count = I(t, "Count", 0, 0, 200);
            s.ActiveTab = I(t, "Active", 1, 1, 200) - 1;

            for (int i = 1; i <= count; i++)
            {
                Dictionary<string, string> ts = Sec(ini, "Tab" + i);
                var tab = new TabData { Name = S(ts, "Name", "Tab " + i), Color = S(ts, "Color", "") };
                int ic = I(ts, "ItemCount", 0, 0, 5000);
                for (int k = 1; k <= ic; k++)
                {
                    string p = "Item" + k + ".";
                    string path = S(ts, p + "Path", "");
                    if (path.Length == 0) continue;
                    var it = new ItemData
                    {
                        Path = path,
                        Label = S(ts, p + "Label", ""),
                        Arguments = S(ts, p + "Arguments", ""),
                        WorkDir = S(ts, p + "WorkDir", ""),
                        IconFile = S(ts, p + "Icon", ""),
                        Col = I(ts, p + "Col", -1, -1, 1000),
                        Row = I(ts, p + "Row", -1, -1, 1000),
                        X = D(ts, p + "X", 0, -100000, 100000),
                        Y = D(ts, p + "Y", 0, -100000, 100000),
                        RunAsAdmin = B(ts, p + "RunAsAdmin", false),
                        TileColor = S(ts, p + "Color", ""),
                    };
                    string fm = S(ts, p + "FolderClick", "Default");
                    it.FolderMode = fm.Equals("Menu", StringComparison.OrdinalIgnoreCase) ? FolderMode.Menu
                                  : fm.Equals("Open", StringComparison.OrdinalIgnoreCase) ? FolderMode.Open
                                  : FolderMode.Default;
                    string fw = S(ts, p + "FolderWindow", "Default");
                    it.FolderWindow = fw.Equals("Reuse", StringComparison.OrdinalIgnoreCase) ? FolderWindowMode.Reuse
                                    : fw.Equals("New", StringComparison.OrdinalIgnoreCase) ? FolderWindowMode.New
                                    : FolderWindowMode.Default;
                    string cf = S(ts, p + "Confirm", "");
                    it.Confirm = cf.Equals("Ask", StringComparison.OrdinalIgnoreCase) ? ConfirmMode.Ask
                               : cf.Equals("Never", StringComparison.OrdinalIgnoreCase) ? ConfirmMode.Never
                               : ConfirmMode.Default;
                    string sw = S(ts, p + "Window", "");
                    it.Show = sw.StartsWith("Min", StringComparison.OrdinalIgnoreCase) ? ShowMode.Minimized
                            : sw.StartsWith("Max", StringComparison.OrdinalIgnoreCase) ? ShowMode.Maximized
                            : ShowMode.Normal;
                    tab.Items.Add(it);
                }
                Tabs.Add(tab);
            }

            if (Tabs.Count == 0) Tabs.Add(new TabData { Name = "Apps" });
            if (s.ActiveTab < 0 || s.ActiveTab >= Tabs.Count) s.ActiveTab = 0;
            // Fester Start-Tab (falls gewählt und noch vorhanden), sonst der zuletzt verwendete
            if (!string.IsNullOrWhiteSpace(s.StartTab))
            {
                int st = Tabs.FindIndex(x => string.Equals(x.Name, s.StartTab, StringComparison.CurrentCultureIgnoreCase));
                if (st >= 0) s.ActiveTab = st;
            }

            // Ältere Einträge reparieren: "shell:AppsFolder\steam://..." -> "steam://..."
            bool repaired = false;

            // Kacheln ohne Beschriftung (z.B. Netzwerk-Freigaben aus älteren Versionen) bekommen einen Namen
            foreach (TabData tab in Tabs)
                foreach (ItemData it in tab.Items)
                    if (string.IsNullOrWhiteSpace(it.Label) && !string.IsNullOrWhiteSpace(it.Path))
                    {
                        it.Label = Launcher.MakeLabel(Launcher.Expand(it.Path));
                        repaired = true;
                    }
            foreach (TabData tab in Tabs)
                foreach (ItemData it in tab.Items)
                    if (it.Path.StartsWith(@"shell:AppsFolder\", StringComparison.OrdinalIgnoreCase) && it.Path.Contains("://"))
                    {
                        it.Path = it.Path.Substring(@"shell:AppsFolder\".Length);
                        repaired = true;
                    }

            // Eigene Icons aus älteren Versionen in den Icons-Ordner übernehmen
            // Kacheln, die noch auf eine .url/.lnk-Verknüpfung zeigen, davon unabhängig machen
            foreach (TabData tab in Tabs)
                foreach (ItemData it in tab.Items)
                {
                    string p = Launcher.Expand(it.Path);
                    string ext = Path.GetExtension(p).ToLowerInvariant();
                    if ((ext != ".url" && ext != ".lnk") || !File.Exists(p)) continue;
                    ItemData r = Launcher.FromShortcut(p);
                    if (r == null) continue;
                    it.Path = r.Path;
                    if (string.IsNullOrEmpty(it.Arguments)) it.Arguments = r.Arguments;
                    if (string.IsNullOrEmpty(it.WorkDir)) it.WorkDir = r.WorkDir;
                    if (string.IsNullOrEmpty(it.IconFile)) it.IconFile = r.IconFile;
                    repaired = true;
                }

            if (IconStore.CollectAll() || repaired) Save();
            MoveOldBackups();
        }

        private static void ReadEdge(Dictionary<string, string> g, string name, EdgeZone z)
        {
            z.Enabled = B(g, "Edge" + name, z.Enabled);
            z.From = D(g, "Edge" + name + "From", z.From, 0, 100);
            z.To = D(g, "Edge" + name + "To", z.To, 0, 100);
        }

        /// <summary>Nur die Sprache aus der INI lesen (für Meldungen, bevor alles geladen ist).</summary>
        public static string PeekLanguage()
        {
            try
            {
                if (!File.Exists(IniPath)) return "";
                foreach (string line in File.ReadLines(IniPath, Encoding.UTF8))
                    if (line.TrimStart().StartsWith("Language=", StringComparison.OrdinalIgnoreCase))
                        return line.Substring(line.IndexOf('=') + 1).Trim();
            }
            catch { }
            return "";
        }

        // ---------------------------------------------------------------- Speichern

        private static System.Windows.Threading.DispatcherTimer _saveTimer;

        /// <summary>In 1,5 s speichern (mehrere schnelle Änderungen, z.B. Tab-Klicks, ergeben einen Schreibvorgang).</summary>
        public static void SaveSoon()
        {
            if (_saveTimer == null)
            {
                _saveTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1500) };
                _saveTimer.Tick += (s, e) => { _saveTimer.Stop(); Save(); };
            }
            _saveTimer.Stop();
            _saveTimer.Start();
        }

        /// <summary>Ausstehendes verzögertes Speichern sofort ausführen (beim Beenden).</summary>
        public static void Flush()
        {
            if (_saveTimer != null && _saveTimer.IsEnabled) { _saveTimer.Stop(); Save(); }
        }

        public static void Save()
        {
            _saveTimer?.Stop();   // ein direktes Speichern erledigt auch ein ausstehendes
            var s = Settings;
            var sb = new StringBuilder();
            sb.AppendLine("; DragLaunch Einstellungen - wird bei jeder Änderung automatisch geschrieben");
            sb.AppendLine("[Settings]");
            W(sb, "FontSize", s.FontSize);
            W(sb, "TabFontSize", s.TabFontSize);
            W(sb, "IconSize", s.IconSize);
            W(sb, "CellWidth", s.CellWidth);
            W(sb, "MaxLabelLines", s.MaxLabelLines);
            W(sb, "Columns", s.Columns);
            W(sb, "Rows", s.Rows);
            W(sb, "Language", s.Language);
            W(sb, "ShowTiles", s.ShowTiles);
            W(sb, "DialogScale", s.DialogScale);
            if (s.Debug) W(sb, "Debug", true);
            if (!string.IsNullOrEmpty(s.CustomColors)) W(sb, "CustomColors", s.CustomColors);
            W(sb, "FrameColor", s.FrameColor);
            W(sb, "BackgroundColor", s.BackgroundColor);
            W(sb, "TabTextColor", s.TabTextColor);
            W(sb, "ActiveTabColor", s.ActiveTabColor);
            W(sb, "ActiveTabTextColor", s.ActiveTabTextColor);
            W(sb, "LabelColor", s.LabelColor);
            W(sb, "OffsetLeft", s.OffsetLeft);
            W(sb, "OffsetBottom", s.OffsetBottom);
            W(sb, "UseWorkArea", s.UseWorkArea);
            W(sb, "PositionLocked", s.PositionLocked);
            W(sb, "ShowInTaskbar", s.ShowInTaskbar);
            W(sb, "ActivationDelayMs", s.ActivationDelayMs);
            W(sb, "EdgeThickness", s.EdgeThickness);
            W(sb, "ActivateFocus", s.ActivateFocus);
            W(sb, "IgnoreFullscreen", s.IgnoreFullscreen);
            W(sb, "EdgePauseApps", s.EdgePauseApps);
            W(sb, "BackupFolder", s.BackupFolder);
            W(sb, "BackAfterLaunch", s.BackAfterLaunch);
            W(sb, "StayBackUnasked", s.StayBackUnasked);
            W(sb, "ConfirmPower", s.ConfirmPower);
            W(sb, "StartTab", s.StartTab);
            W(sb, "ShowRunning", s.ShowRunning);
            W(sb, "PowerTimer", s.PowerTimer);
            W(sb, "PowerTimerLast", s.PowerTimerLast);
            W(sb, "UpdateCheck", s.UpdateCheck);
            W(sb, "UpdateSeen", s.UpdateSeen);
            W(sb, "Sound", s.Sound);
            W(sb, "ContextFontSize", s.ContextFontSize);
            WriteEdge(sb, "Bottom", s.Bottom);
            WriteEdge(sb, "Top", s.Top);
            WriteEdge(sb, "Left", s.Left);
            WriteEdge(sb, "Right", s.Right);
            W(sb, "FavEnabled", s.FavEnabled);
            W(sb, "FavTab", s.FavTab);
            WriteEdge(sb, "FavBottom", s.FavBottom);
            WriteEdge(sb, "FavTop", s.FavTop);
            WriteEdge(sb, "FavLeft", s.FavLeft);
            WriteEdge(sb, "FavRight", s.FavRight);
            W(sb, "NormalTab", s.NormalTab);
            W(sb, "FolderClick", s.FolderOpensMenu ? "Menu" : "Open");
            W(sb, "FolderWindow", s.FolderReuseWindow ? "Reuse" : "New");
            W(sb, "AppWindow", s.AppReuseWindow ? "Reuse" : "New");
            W(sb, "MenuFontSize", s.MenuFontSize);
            W(sb, "MenuIconSize", s.MenuIconSize);
            sb.AppendLine();

            sb.AppendLine("[Tabs]");
            W(sb, "Count", Tabs.Count);
            W(sb, "Active", s.ActiveTab + 1);
            sb.AppendLine();

            for (int i = 0; i < Tabs.Count; i++)
            {
                TabData tab = Tabs[i];
                sb.AppendLine("[Tab" + (i + 1) + "]");
                W(sb, "Name", tab.Name);
                if (!string.IsNullOrEmpty(tab.Color)) W(sb, "Color", tab.Color);
                W(sb, "ItemCount", tab.Items.Count);
                for (int k = 0; k < tab.Items.Count; k++)
                {
                    ItemData it = tab.Items[k];
                    string p = "Item" + (k + 1) + ".";
                    W(sb, p + "Path", it.Path);
                    W(sb, p + "Label", it.Label);
                    if (!string.IsNullOrEmpty(it.Arguments)) W(sb, p + "Arguments", it.Arguments);
                    if (!string.IsNullOrEmpty(it.WorkDir)) W(sb, p + "WorkDir", it.WorkDir);
                    if (!string.IsNullOrEmpty(it.IconFile)) W(sb, p + "Icon", it.IconFile);
                    W(sb, p + "Col", it.Col);
                    W(sb, p + "Row", it.Row);
                    if (it.RunAsAdmin) W(sb, p + "RunAsAdmin", true);
                    if (it.FolderMode != FolderMode.Default) W(sb, p + "FolderClick", it.FolderMode.ToString());
                    if (it.FolderWindow != FolderWindowMode.Default) W(sb, p + "FolderWindow", it.FolderWindow.ToString());
                    if (!string.IsNullOrEmpty(it.TileColor)) W(sb, p + "Color", it.TileColor);
                    if (it.Confirm != ConfirmMode.Default) W(sb, p + "Confirm", it.Confirm.ToString());
                    if (it.Show != ShowMode.Normal) W(sb, p + "Window", it.Show.ToString());
                }
                sb.AppendLine();
            }

            try
            {
                string tmp = IniPath + ".tmp";
                File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(true));
                File.Move(tmp, IniPath, true);
                _saveErrorShown = false;
            }
            catch (Exception ex)
            {
                if (!_saveErrorShown)
                {
                    _saveErrorShown = true;
                    MessageBox.Show(L.F("cfg.savefail", IniPath, ex.Message),
                                    "DragLaunch", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private static void WriteEdge(StringBuilder sb, string name, EdgeZone z)
        {
            W(sb, "Edge" + name, z.Enabled);
            W(sb, "Edge" + name + "From", z.From);
            W(sb, "Edge" + name + "To", z.To);
        }

        // ---------------------------------------------------------------- Backup

        /// <summary>Standard-Ablage: Ordner "Backup" im App-Ordner.</summary>
        public static string DefaultBackupDir => Path.Combine(AppDir, "Backup");

        /// <summary>
        /// Aktueller Backup-Ordner: in den Einstellungen gewählter Ort (BackupFolder), sonst der Standard.
        /// %Variablen% werden aufgelöst, ein relativer Pfad gilt ab dem App-Ordner.
        /// </summary>
        public static string BackupDir
        {
            get
            {
                string f = Settings?.BackupFolder?.Trim();
                if (string.IsNullOrEmpty(f)) return DefaultBackupDir;
                try
                {
                    f = Environment.ExpandEnvironmentVariables(f);
                    return Path.IsPathRooted(f) ? f : Path.GetFullPath(Path.Combine(AppDir, f));
                }
                catch { return DefaultBackupDir; }
            }
        }

        /// <summary>Backups älterer Versionen (direkt im App-Ordner) in den Ordner "Backup" verschieben.</summary>
        private static void MoveOldBackups()
        {
            try
            {
                var old = Directory.GetFiles(AppDir, BaseName + "_*.ini")
                    .Where(f => Path.GetFileNameWithoutExtension(f).Length >= BaseName.Length + 10).ToList();
                if (old.Count == 0) return;
                Directory.CreateDirectory(BackupDir);
                foreach (string f in old)
                {
                    string target = Path.Combine(BackupDir, Path.GetFileName(f));
                    if (!File.Exists(target)) File.Move(f, target);
                }
            }
            catch { }
        }

        /// <summary>
        /// Backup als Ordner "DragLaunch_JJJJMMTTa" (…b, …c) im Backup-Ordner: enthält DragLaunch.ini und eine Kopie
        /// des Icons-Ordners. So ist alles beisammen, auch wenn die Disk mit DragLaunch ausfällt.
        /// </summary>
        public static string CreateBackup()
        {
            Save();
            string dir = BackupDir;
            Directory.CreateDirectory(dir);
            string date = DateTime.Now.ToString("yyyyMMdd", Inv);
            string target = null;
            bool Free(string p) => !Directory.Exists(p) && !File.Exists(p + ".ini");
            for (char c = 'a'; c <= 'z' && target == null; c++)
            {
                string p = Path.Combine(dir, BaseName + "_" + date + c);
                if (Free(p)) target = p;
            }
            for (int n = 1; target == null; n++)
            {
                string p = Path.Combine(dir, BaseName + "_" + date + "z" + n);
                if (Free(p)) target = p;
            }
            Directory.CreateDirectory(target);
            File.Copy(IniPath, Path.Combine(target, BaseName + ".ini"));
            CopyDir(IconStore.Folder, Path.Combine(target, IconStore.FolderName));
            return target;
        }

        private static void CopyDir(string from, string to)
        {
            if (!Directory.Exists(from)) return;
            Directory.CreateDirectory(to);
            foreach (string f in Directory.GetFiles(from))
                File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
            foreach (string d in Directory.GetDirectories(from))
                CopyDir(d, Path.Combine(to, Path.GetFileName(d)));
        }

        private static bool IsBackupName(string name) => name.Length >= BaseName.Length + 10
            && name.StartsWith(BaseName + "_", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Alle Backups, neueste zuerst: Ordner (ab Version 26, mit Icons) und einzelne .ini-Dateien (ältere Versionen).
        /// Gesucht wird im gewählten Backup-Ordner und zusätzlich im Standard-Ordner.
        /// </summary>
        public static List<string> ListBackups()
        {
            try
            {
                MoveOldBackups();
                var dirs = new List<string> { BackupDir };
                if (!string.Equals(Path.GetFullPath(BackupDir).TrimEnd('\\'), Path.GetFullPath(DefaultBackupDir).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                    dirs.Add(DefaultBackupDir);
                var items = new List<string>();
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string d in dirs)
                {
                    try
                    {
                        if (!Directory.Exists(d)) continue;
                        foreach (string sub in Directory.GetDirectories(d, BaseName + "_*"))
                            if (IsBackupName(Path.GetFileName(sub)) && File.Exists(Path.Combine(sub, BaseName + ".ini"))
                                && names.Add(Path.GetFileName(sub)))
                                items.Add(sub);
                        foreach (string f in Directory.GetFiles(d, BaseName + "_*.ini"))
                            if (IsBackupName(Path.GetFileNameWithoutExtension(f)) && names.Add(Path.GetFileNameWithoutExtension(f)))
                                items.Add(f);
                    }
                    catch { }   // z.B. Netzlaufwerk nicht erreichbar
                }
                return items.OrderByDescending(p => Path.GetFileName(p).Replace(".ini", ""), StringComparer.OrdinalIgnoreCase).ToList();
            }
            catch { return new List<string>(); }
        }

        /// <summary>Backup-Ordner: INI ersetzen und die Icons zurückkopieren (vorhandene bleiben). Alte .ini-Backups: nur die INI.</summary>
        public static void RestoreBackup(string path)
        {
            if (Directory.Exists(path))
            {
                File.Copy(Path.Combine(path, BaseName + ".ini"), IniPath, true);
                CopyDir(Path.Combine(path, IconStore.FolderName), IconStore.Folder);
            }
            else File.Copy(path, IniPath, true);
            Load();
        }

        /// <summary>Backup löschen (Ordner samt Inhalt oder einzelne .ini).</summary>
        public static void DeleteBackup(string path)
        {
            if (Directory.Exists(path)) Directory.Delete(path, true);
            else File.Delete(path);
        }

        // ---------------------------------------------------------------- INI-Helfer

        private static Dictionary<string, Dictionary<string, string>> Parse(string[] lines)
        {
            var res = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> cur = null;
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#")) continue;
                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    string name = line.Substring(1, line.Length - 2).Trim();
                    if (!res.TryGetValue(name, out cur))
                    {
                        cur = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        res[name] = cur;
                    }
                    continue;
                }
                int eq = line.IndexOf('=');
                if (eq <= 0 || cur == null) continue;
                cur[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
            }
            return res;
        }

        private static Dictionary<string, string> Sec(Dictionary<string, Dictionary<string, string>> ini, string name)
        {
            return ini.TryGetValue(name, out var d) ? d : new Dictionary<string, string>();
        }

        private static string S(Dictionary<string, string> d, string k, string def)
            => d.TryGetValue(k, out var v) ? v : def;

        private static double D(Dictionary<string, string> d, string k, double def, double min, double max)
        {
            if (d.TryGetValue(k, out var v) && double.TryParse(v, NumberStyles.Float, Inv, out double r))
                return Math.Max(min, Math.Min(max, r));
            return def;
        }

        private static int I(Dictionary<string, string> d, string k, int def, int min, int max)
            => (int)Math.Round(D(d, k, def, min, max));

        private static bool B(Dictionary<string, string> d, string k, bool def)
        {
            if (!d.TryGetValue(k, out var v)) return def;
            v = v.Trim().ToLowerInvariant();
            return v == "1" || v == "true" || v == "ja" || v == "yes";
        }

        private static void W(StringBuilder sb, string k, object v)
        {
            string s;
            if (v is bool b) s = b ? "1" : "0";
            else if (v is double dd) s = dd.ToString("0.##", Inv);
            else if (v is IFormattable f) s = f.ToString(null, Inv);
            else s = v?.ToString() ?? "";
            s = s.Replace("\r", " ").Replace("\n", " ");
            sb.Append(k).Append('=').AppendLine(s);
        }
    }
}
