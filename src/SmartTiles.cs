using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace DragLaunch
{
    /// <summary>
    /// "Schlaue Kacheln": Zusatzverhalten für bestimmte Ziele, erkannt am Pfad.
    /// Papierkorb (voll/leer, leeren, Dateien hineinziehen), Konsolen (cmd/PowerShell/Terminal im Ordner eines
    /// Explorer-Fensters öffnen), "Läuft"-Erkennung und zeitgesteuertes Herunterfahren/Neustarten.
    /// </summary>
    public static class SmartTiles
    {
        // ================================================================ Papierkorb

        public static bool IsRecycleBin(ItemData it)
        {
            string p = Launcher.Expand(it.Path) ?? "";
            return p.Equals("shell:RecycleBinFolder", StringComparison.OrdinalIgnoreCase)
                || p.IndexOf("645FF040-5081-101B-9F08-00AA002F954E", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // 64 Bit: natürliche Ausrichtung (24 Byte). Mit Pack=4 (20 Byte) meldet Windows E_INVALIDARG.
        [StructLayout(LayoutKind.Sequential)]
        private struct SHQUERYRBINFO { public int cbSize; public long i64Size; public long i64NumItems; }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHQueryRecycleBin(string pszRootPath, ref SHQUERYRBINFO info);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint flags);

        /// <summary>Anzahl Elemente und Grösse aller Papierkörbe (false bei Fehler).</summary>
        private static bool _rbLogged;

        public static bool RecycleInfo(out long count, out long bytes)
        {
            var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
            int hr = SHQueryRecycleBin(null, ref info);
            count = info.i64NumItems;
            bytes = info.i64Size;
            if (hr != 0 && !_rbLogged) { _rbLogged = true; Log.Note("SHQueryRecycleBin: 0x" + hr.ToString("X8")); }
            return hr == 0;
        }

        /// <summary>Papierkorb leeren. Windows zeigt dabei seine eigene Rückfrage (nicht rückgängig zu machen).</summary>
        public static void EmptyRecycleBin(IntPtr owner)
        {
            try { SHEmptyRecycleBin(owner, null, 0); }
            catch (Exception ex) { Log.Write("Papierkorb leeren", ex); }
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd; public uint wFunc;
            [MarshalAs(UnmanagedType.LPWStr)] public string pFrom;
            [MarshalAs(UnmanagedType.LPWStr)] public string pTo;
            public ushort fFlags; public bool fAnyOperationsAborted; public IntPtr hNameMappings;
            [MarshalAs(UnmanagedType.LPWStr)] public string lpszProgressTitle;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHFileOperation(ref SHFILEOPSTRUCT op);

        /// <summary>Dateien und Ordner in den Papierkorb verschieben (Windows fragt wie üblich nach).</summary>
        public static void DeleteToRecycleBin(IntPtr owner, IEnumerable<string> paths)
        {
            var list = paths.Where(p => File.Exists(p) || Directory.Exists(p)).ToList();
            if (list.Count == 0) return;
            const uint FO_DELETE = 3;
            const ushort FOF_ALLOWUNDO = 0x40;
            var op = new SHFILEOPSTRUCT
            {
                hwnd = owner,
                wFunc = FO_DELETE,
                pFrom = string.Join("\0", list) + "\0\0",   // doppelt nullterminierte Liste
                fFlags = FOF_ALLOWUNDO
            };
            try { SHFileOperation(ref op); }
            catch (Exception ex) { Log.Write("In Papierkorb", ex); }
        }

        // ================================================================ Dateien auf eine Ordner-Kachel ziehen

        /// <summary>
        /// Zielordner einer Ordner-Kachel (echter Pfad, auch Netzlaufwerke), sonst null.
        /// reachable = false, wenn der Ordner im Netz liegt und gerade nicht antwortet (dann nichts tun).
        /// </summary>
        public static string DropFolder(ItemData it, out bool reachable)
        {
            reachable = true;
            if (it == null || Launcher.IsUrl(it.Path) || IsRecycleBin(it)) return null;
            string p = Launcher.Expand(it.Path);
            if (string.IsNullOrEmpty(p) || p.StartsWith("::") || p.StartsWith("shell:", StringComparison.OrdinalIgnoreCase)) return null;
            if (Launcher.IsServerPath(p)) return null;            // \\Rechner allein ist kein Ordner zum Ablegen
            if (!ShellIcons.Reachable(p)) { reachable = false; return Launcher.FolderOf(it) != null ? p : null; }
            // DragOver kommt bei jeder Mausbewegung: Ergebnis kurz zwischenspeichern
            lock (DirCache)
                if (DirCache.TryGetValue(p, out var c) && (DateTime.UtcNow - c.At).TotalSeconds < 5) return c.IsDir ? p : null;
            bool isDir;
            try { isDir = Directory.Exists(p); } catch { isDir = false; }
            lock (DirCache) DirCache[p] = (isDir, DateTime.UtcNow);
            return isDir ? p : null;
        }

        private static readonly Dictionary<string, (bool IsDir, DateTime At)> DirCache =
            new Dictionary<string, (bool, DateTime)>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Dateien aus dem temporären Ordner von Windows: so liefern Archivprogramme (7-Zip, WinRAR …) ausgepackte Dateien.
        /// Sie löschen sie wieder, sobald das Ablegen beendet ist; also sofort und nur kopieren.
        /// </summary>
        public static bool FromTempFolder(IEnumerable<string> files)
        {
            string temp;
            try { temp = Path.GetFullPath(Path.GetTempPath()).TrimEnd('\\') + "\\"; } catch { return false; }
            return files.Any(f =>
            {
                try { return Path.GetFullPath(f).StartsWith(temp, StringComparison.OrdinalIgnoreCase); } catch { return false; }
            });
        }

        /// <summary>
        /// Windows-Regel ohne Taste: gleiches Laufwerk = verschieben, sonst kopieren. Shift = verschieben, Strg = kopieren.
        /// Dateien aus dem temporären Ordner (Archivprogramme) werden immer kopiert.
        /// </summary>
        public static bool ShouldMove(IEnumerable<string> files, string dest, bool shift, bool ctrl)
        {
            if (FromTempFolder(files)) return false;
            if (shift) return true;
            if (ctrl) return false;
            string root = Root(dest);
            return files.All(f => string.Equals(Root(f), root, StringComparison.OrdinalIgnoreCase));
        }

        private static string Root(string path)
        {
            try { return (Path.GetPathRoot(Path.GetFullPath(path)) ?? "").TrimEnd('\\'); } catch { return ""; }
        }

        /// <summary>Kopieren oder verschieben mit Windows-Fortschritt, Rückfrage bei gleichen Namen und Rückgängig (Strg+Z im Explorer).</summary>
        public static void CopyOrMove(IntPtr owner, IEnumerable<string> files, string dest, bool move)
        {
            string destFull;
            try { destFull = Path.GetFullPath(dest).TrimEnd('\\'); } catch { return; }
            // Dateien, die schon in diesem Ordner liegen, und den Zielordner selbst überspringen
            var list = files.Where(f =>
            {
                try
                {
                    string full = Path.GetFullPath(f).TrimEnd('\\');
                    string parent = (Path.GetDirectoryName(full) ?? "").TrimEnd('\\');
                    return (File.Exists(full) || Directory.Exists(full))
                           && !string.Equals(parent, destFull, StringComparison.OrdinalIgnoreCase)
                           && !string.Equals(full, destFull, StringComparison.OrdinalIgnoreCase);
                }
                catch { return false; }
            }).ToList();
            if (list.Count == 0) return;
            const uint FO_MOVE = 1, FO_COPY = 2;
            const ushort FOF_ALLOWUNDO = 0x40;
            var op = new SHFILEOPSTRUCT
            {
                hwnd = owner,
                wFunc = move ? FO_MOVE : FO_COPY,
                pFrom = string.Join("\0", list) + "\0\0",
                pTo = destFull + "\0\0",
                fFlags = FOF_ALLOWUNDO
            };
            try { SHFileOperation(ref op); }
            catch (Exception ex) { Log.Write(move ? "Verschieben" : "Kopieren", ex); }
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHSTOCKICONINFO
        {
            public uint cbSize; public IntPtr hIcon; public int iSysImageIndex; public int iIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szPath;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHGetStockIconInfo(uint siid, uint uFlags, ref SHSTOCKICONINFO psii);

        /// <summary>Windows-Icon für den leeren bzw. vollen Papierkorb als "Datei,Index" (für ShellIcons).</summary>
        public static string RecycleIconSource(bool full)
        {
            const uint SIID_RECYCLER = 31, SIID_RECYCLERFULL = 32, SHGSI_ICONLOCATION = 0;
            var info = new SHSTOCKICONINFO { cbSize = (uint)Marshal.SizeOf<SHSTOCKICONINFO>() };
            try
            {
                int hr = SHGetStockIconInfo(full ? SIID_RECYCLERFULL : SIID_RECYCLER, SHGSI_ICONLOCATION, ref info);
                if (hr == 0 && !string.IsNullOrEmpty(info.szPath))
                    return Environment.ExpandEnvironmentVariables(info.szPath) + "," + info.iIcon;
                Log.Note("SHGetStockIconInfo: 0x" + hr.ToString("X8"));
            }
            catch { }
            return null;
        }

        public static string FormatSize(long bytes)
        {
            string[] u = { "B", "KB", "MB", "GB", "TB" };
            double v = bytes; int i = 0;
            while (v >= 1024 && i < u.Length - 1) { v /= 1024; i++; }
            return (i == 0 ? v.ToString("0") : v.ToString("0.0")) + " " + u[i];
        }

        // ================================================================ Konsolen

        private static string ExeName(ItemData it) => Path.GetFileName(Launcher.Expand(it.Path) ?? "").ToLowerInvariant();

        /// <summary>cmd, PowerShell (alt und neu) oder Windows-Terminal?</summary>
        public static bool IsConsole(ItemData it)
        {
            string f = ExeName(it);
            return f == "cmd.exe" || f == "powershell.exe" || f == "pwsh.exe" || f == "wt.exe";
        }

        /// <summary>Argumente, damit die Konsole im Ordner startet (funktioniert auch "als Administrator").</summary>
        public static string ConsoleArgsFor(ItemData it, string folder)
        {
            switch (ExeName(it))
            {
                case "cmd.exe":
                    return "/k cd /d \"" + folder + "\"";
                case "powershell.exe":
                case "pwsh.exe":
                    return "-NoExit -Command \"Set-Location -LiteralPath '" + folder.Replace("'", "''") + "'\"";
                case "wt.exe":
                    // Backslash vor dem Schlussanführungszeichen verdoppeln (sonst wird es "escaped")
                    return "-d \"" + (folder.EndsWith("\\") ? folder + "\\" : folder) + "\"";
                default:
                    return "";
            }
        }

        /// <summary>Konsole in einem Ordner öffnen (Kachel-Argumente werden durch die Ordner-Argumente ersetzt).</summary>
        public static void OpenConsoleIn(ItemData it, string folder)
        {
            ItemData run = it.Clone();
            run.Arguments = ConsoleArgsFor(it, folder);
            run.WorkDir = folder;
            run.Confirm = ConfirmMode.Never;
            Launcher.Start(run, null, null, "Ordner auf Konsole");
        }

        [StructLayout(LayoutKind.Sequential)] private struct POINT { public int X, Y; }
        [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT p);
        [DllImport("user32.dll")] private static extern IntPtr WindowFromPoint(POINT p);
        [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr hwnd, uint flags);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr hwnd, StringBuilder sb, int max);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd, StringBuilder sb, int max);

        /// <summary>Oberstes Fenster unter dem Mauszeiger.</summary>
        public static IntPtr WindowUnderCursor()
        {
            GetCursorPos(out POINT p);
            IntPtr h = WindowFromPoint(p);
            return h == IntPtr.Zero ? h : GetAncestor(h, 2 /* GA_ROOT */);
        }

        /// <summary>
        /// Ordner, den das Explorer-Fenster (oder der Desktop) unter dem Mauszeiger zeigt; sonst null.
        /// Bei mehreren Explorer-Tabs im selben Fenster wird der Tab gewählt, dessen Name im Fenstertitel steht.
        /// </summary>
        public static string ExplorerFolderUnderCursor()
        {
            IntPtr root = WindowUnderCursor();
            if (root == IntPtr.Zero) return null;
            var cls = new StringBuilder(256);
            GetClassName(root, cls, cls.Capacity);
            string c = cls.ToString();
            if (c == "Progman" || c == "WorkerW")
                return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (c != "CabinetWClass" && c != "ExploreWClass") return null;

            var title = new StringBuilder(512);
            GetWindowText(root, title, title.Capacity);
            string t = title.ToString();
            string first = null, match = null;
            try
            {
                Type st = Type.GetTypeFromProgID("Shell.Application");
                dynamic shell = Activator.CreateInstance(st);
                foreach (dynamic w in shell.Windows())
                {
                    try
                    {
                        if (new IntPtr((long)w.HWND) != root) continue;
                        string path = (string)w.Document.Folder.Self.Path;
                        if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) continue;
                        first = first ?? path;
                        string name = (string)w.LocationName;
                        if (match == null && !string.IsNullOrEmpty(name) && t.StartsWith(name, StringComparison.CurrentCultureIgnoreCase))
                            match = path;
                    }
                    catch { }
                }
            }
            catch (Exception ex) { Log.Write("Explorer-Ordner suchen", ex); }
            return match ?? first;
        }

        // ================================================================ "Läuft"-Anzeige

        /// <summary>Programmdatei, die zur Kachel gehört (.exe direkt, über .lnk oder Startmenü-Eintrag), sonst null.</summary>
        public static string TargetExe(ItemData it)
        {
            try
            {
                string p = Launcher.Expand(it.Path);
                if (string.IsNullOrEmpty(p)) return null;
                if (p.StartsWith(@"shell:AppsFolder\", StringComparison.OrdinalIgnoreCase))
                    p = ShellIcons.ResolveAppsFolderFile(p) ?? "";
                if (p.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                    p = Launcher.ResolveLnk(p) ?? "";
                if (!p.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return null;
                string f = Path.GetFileName(p).ToLowerInvariant();
                // Hilfsprogramme, die nur kurz laufen bzw. immer laufen, nicht anzeigen
                if (f == "shutdown.exe" || f == "rundll32.exe" || f == "explorer.exe" || f == "control.exe") return null;
                return Path.GetFullPath(p);
            }
            catch { return null; }
        }

        [DllImport("kernel32.dll")] private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
        [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern bool QueryFullProcessImageName(IntPtr h, int flags, StringBuilder sb, ref int size);

        /// <summary>Vollständige Pfade aller laufenden Programme (Prozesse, auf die man zugreifen darf).</summary>
        public static HashSet<string> RunningExePaths()
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Process pr in Process.GetProcesses())
            {
                try
                {
                    IntPtr h = OpenProcess(0x1000 /* PROCESS_QUERY_LIMITED_INFORMATION */, false, pr.Id);
                    if (h == IntPtr.Zero) continue;
                    try
                    {
                        var sb = new StringBuilder(1024);
                        int size = sb.Capacity;
                        if (QueryFullProcessImageName(h, 0, sb, ref size)) set.Add(sb.ToString());
                    }
                    finally { CloseHandle(h); }
                }
                catch { }
                finally { pr.Dispose(); }
            }
            return set;
        }

        // ================================================================ Zeitgesteuert herunterfahren / neu starten

        /// <summary>'s' = Herunterfahren, 'r' = Neu starten, sonst null (auch nicht bei "erweiterte Startoptionen").</summary>
        public static char? PowerKind(ItemData it)
        {
            if (ExeName(it) != "shutdown.exe") return null;
            string a = " " + (Launcher.Expand(it.Arguments) ?? "").ToLowerInvariant() + " ";
            if (a.Contains(" /o") || a.Contains(" -o")) return null;
            if (a.Contains(" /s") || a.Contains(" -s")) return 's';
            if (a.Contains(" /r") || a.Contains(" -r")) return 'r';
            return null;
        }

        /// <summary>Geplanter Vorgang (aus der INI, übersteht einen Neustart von DragLaunch); false = keiner.</summary>
        public static bool Pending(out char kind, out DateTime due)
        {
            kind = ' '; due = DateTime.MinValue;
            string v = ConfigStore.Settings.PowerTimer ?? "";
            int bar = v.IndexOf('|');
            if (bar != 1) return false;
            if (!DateTime.TryParse(v.Substring(2), System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.RoundtripKind, out due)) return false;
            kind = v[0];
            if (due < DateTime.Now.AddSeconds(-30)) { ConfigStore.Settings.PowerTimer = ""; return false; }   // vorbei
            return true;
        }

        public static void Schedule(char kind, int minutes)
        {
            RunShutdown("/a");                                   // einen allfälligen alten Auftrag ersetzen
            int secs = Math.Max(1, minutes * 60);
            Log.Launch("[ENERGIE] (Zeitgesteuert) shutdown /" + kind + " in " + minutes + " Minuten");
            if (!RunShutdown("/" + kind + " /t " + secs)) return;
            ConfigStore.Settings.PowerTimer = kind + "|" + DateTime.Now.AddSeconds(secs).ToString("o", System.Globalization.CultureInfo.InvariantCulture);
            ConfigStore.Save();
        }

        public static void Cancel()
        {
            Log.Launch("[ENERGIE] (Abbrechen) geplantes Herunterfahren/Neustarten abgebrochen");
            RunShutdown("/a");
            ConfigStore.Settings.PowerTimer = "";
            ConfigStore.Save();
        }

        private static bool RunShutdown(string args)
        {
            try
            {
                var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "shutdown.exe"), args)
                { UseShellExecute = false, CreateNoWindow = true };
                using (Process p = Process.Start(psi)) p?.WaitForExit(5000);
                return true;
            }
            catch (Exception ex) { Log.Write("shutdown " + args, ex); return false; }
        }

        public static string FormatRemaining(DateTime due)
        {
            TimeSpan r = due - DateTime.Now;
            if (r < TimeSpan.Zero) r = TimeSpan.Zero;
            return r.TotalHours >= 1 ? ((int)r.TotalHours) + ":" + r.Minutes.ToString("00") + ":" + r.Seconds.ToString("00")
                                     : r.Minutes + ":" + r.Seconds.ToString("00");
        }
    }
}
