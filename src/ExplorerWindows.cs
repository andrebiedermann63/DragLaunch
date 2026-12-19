using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace DragLaunch
{
    /// <summary>
    /// Offene Explorer-Fenster finden und nach vorne holen (Shell.Application.Windows).
    /// Windows 11 mit Tabs: Jeder Tab ist ein eigener Eintrag. Berücksichtigt wird nur der gerade
    /// sichtbare Tab eines Fensters; steckt der Ordner in einem verdeckten Tab, gilt er als nicht offen.
    /// </summary>
    internal static class ExplorerWindows
    {
        [ComImport, Guid("6D5140C1-7436-11CE-8034-00AA006009FA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IComServiceProvider
        {
            [PreserveSig] int QueryService(ref Guid service, ref Guid riid, out IntPtr obj);
        }

        // IShellBrowser erbt von IOleWindow: die erste eigene Methode ist GetWindow (Fenster des Tabs)
        [ComImport, Guid("000214E2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellBrowserWindow
        {
            [PreserveSig] int GetWindow(out IntPtr hwnd);
        }

        private static readonly Guid SID_STopLevelBrowser = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837");
        private static readonly Guid IID_IShellBrowser = new Guid("000214E2-0000-0000-C000-000000000046");

        /// <summary>Ist der Ordner in einem Explorer-Fenster sichtbar offen, dieses Fenster nach vorne holen. true = erledigt.</summary>
        public static bool Activate(string folder)
        {
            string want = Normalize(folder);
            if (want == null) return false;
            try
            {
                Type t = Type.GetTypeFromProgID("Shell.Application");
                if (t == null) return false;
                dynamic shell = Activator.CreateInstance(t);
                dynamic wins = shell.Windows();
                int n = wins.Count;
                for (int i = 0; i < n; i++)
                {
                    try
                    {
                        dynamic w = wins.Item(i);
                        if (w == null) continue;
                        string full = w.FullName;
                        if (full == null || !Path.GetFileName(full).Equals("explorer.exe", StringComparison.OrdinalIgnoreCase)) continue;
                        string path = w.Document.Folder.Self.Path;
                        if (!string.Equals(Normalize(path), want, StringComparison.OrdinalIgnoreCase)) continue;
                        if (!TabVisible((object)w)) continue;
                        long h = Convert.ToInt64((object)w.HWND);
                        IntPtr hwnd = new IntPtr(h);
                        if (hwnd == IntPtr.Zero) continue;
                        if (Native.IsIconic(hwnd)) Native.ShowWindow(hwnd, Native.SW_RESTORE);
                        Native.SetForegroundWindow(hwnd);
                        return true;
                    }
                    catch { /* Fenster wurde gerade geschlossen o.ä.: nächstes */ }
                }
            }
            catch { }
            return false;
        }

        /// <summary>Ordner der zuletzt mit CloseAll geschlossenen Fenster (für "wieder öffnen").</summary>
        public static System.Collections.Generic.List<string> LastClosed { get; } = new System.Collections.Generic.List<string>();

        /// <summary>
        /// Alle Explorer-Ordnerfenster (samt Tabs) ordentlich schliessen. Taskleiste, Desktop und Dateidialoge anderer
        /// Programme gehören nicht dazu. Die Ordner werden für "wieder öffnen" gemerkt. Rückgabe: Anzahl Fenster.
        /// </summary>
        public static int CloseAll()
        {
            var toClose = new System.Collections.Generic.List<object>();
            var paths = new System.Collections.Generic.List<string>();
            var windows = new System.Collections.Generic.HashSet<long>();
            try
            {
                Type t = Type.GetTypeFromProgID("Shell.Application");
                if (t == null) return 0;
                dynamic shell = Activator.CreateInstance(t);
                dynamic wins = shell.Windows();
                int n = wins.Count;
                for (int i = 0; i < n; i++)
                {
                    try
                    {
                        dynamic w = wins.Item(i);
                        if (w == null) continue;
                        string full = w.FullName;
                        if (full == null || !Path.GetFileName(full).Equals("explorer.exe", StringComparison.OrdinalIgnoreCase)) continue;
                        try
                        {
                            string p = w.Document.Folder.Self.Path;
                            if (!string.IsNullOrEmpty(p) && !paths.Contains(p, StringComparer.OrdinalIgnoreCase)) paths.Add(p);
                        }
                        catch { }
                        try { windows.Add(Convert.ToInt64((object)w.HWND)); } catch { }
                        toClose.Add(w);
                    }
                    catch { }
                }
                // erst sammeln, dann schliessen: die Liste ändert sich beim Schliessen
                foreach (dynamic w in toClose)
                {
                    try { w.Quit(); } catch { }
                }
            }
            catch (Exception ex) { Log.Write("Explorer-Fenster schliessen", ex); }
            if (paths.Count > 0)
            {
                LastClosed.Clear();
                LastClosed.AddRange(paths);
            }
            return windows.Count > 0 ? windows.Count : toClose.Count;
        }

        /// <summary>Zuletzt geschlossene Ordner wieder öffnen (je in einem eigenen Fenster).</summary>
        public static void ReopenLast()
        {
            foreach (string p in LastClosed.ToArray())
                Launcher.OpenFolder(p, true, ShowMode.Normal, "Wieder öffnen");
        }

        /// <summary>Ist der Tab dieses Eintrags der sichtbare Tab seines Fensters? Im Zweifel ja (ältere Windows ohne Tabs).</summary>
        private static bool TabVisible(object window)
        {
            try
            {
                if (!(window is IComServiceProvider sp)) return true;
                Guid sid = SID_STopLevelBrowser, iid = IID_IShellBrowser;
                if (sp.QueryService(ref sid, ref iid, out IntPtr pb) != 0 || pb == IntPtr.Zero) return true;
                try
                {
                    var sb = (IShellBrowserWindow)Marshal.GetObjectForIUnknown(pb);
                    if (sb.GetWindow(out IntPtr tab) != 0 || tab == IntPtr.Zero) return true;
                    return Native.IsWindowVisible(tab);
                }
                finally { Marshal.Release(pb); }
            }
            catch { return true; }
        }

        /// <summary>Pfad vergleichbar machen: vollständig, ohne abschliessenden Backslash (ausser "C:\").</summary>
        private static string Normalize(string p)
        {
            if (string.IsNullOrWhiteSpace(p) || p.StartsWith("::")) return null;
            try
            {
                p = Path.GetFullPath(Environment.ExpandEnvironmentVariables(p.Trim()));
                string root = Path.GetPathRoot(p);
                if (!string.Equals(p, root, StringComparison.OrdinalIgnoreCase)) p = p.TrimEnd('\\');
                return p;
            }
            catch { return null; }
        }
    }
}
