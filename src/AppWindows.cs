using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace DragLaunch
{
    /// <summary>
    /// Hauptfenster eines laufenden Programms finden und nach vorne holen.
    /// Gesucht wird über den vollständigen Programmpfad; es zählen nur echte Programmfenster
    /// (sichtbar, ohne Besitzer, kein Werkzeugfenster, mit Titel, nicht auf einem anderen virtuellen Desktop).
    /// </summary>
    internal static class AppWindows
    {
        private delegate bool EnumProc(IntPtr hwnd, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumProc proc, IntPtr lParam);
        [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);
        [DllImport("user32.dll")] private static extern int GetWindowTextLength(IntPtr hwnd);
        [DllImport("dwmapi.dll")] private static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out int value, int size);
        [DllImport("kernel32.dll")] private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
        [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern bool QueryFullProcessImageName(IntPtr h, int flags, StringBuilder sb, ref int size);

        private const uint GW_OWNER = 4;
        private const int WS_EX_TOOLWINDOW = 0x00000080, DWMWA_CLOAKED = 14;

        /// <summary>Läuft das Programm mit einem eigenen Fenster, dieses nach vorne holen. true = erledigt.</summary>
        public static bool Activate(string exePath)
        {
            if (string.IsNullOrEmpty(exePath)) return false;
            try
            {
                HashSet<uint> pids = ProcessIds(exePath);
                if (pids.Count == 0) return false;
                IntPtr found = IntPtr.Zero;
                // EnumWindows liefert von oben nach unten: das erste passende ist das zuletzt benutzte Fenster
                EnumWindows((h, l) =>
                {
                    if (!Native.IsWindowVisible(h) || GetWindow(h, GW_OWNER) != IntPtr.Zero) return true;
                    if ((Native.GetWindowLong(h, Native.GWL_EXSTYLE) & WS_EX_TOOLWINDOW) != 0) return true;
                    if (GetWindowTextLength(h) == 0) return true;
                    if (DwmGetWindowAttribute(h, DWMWA_CLOAKED, out int cloaked, 4) == 0 && cloaked != 0) return true;
                    Native.GetWindowProcessId(h, out uint pid);
                    if (!pids.Contains(pid)) return true;
                    found = h;
                    return false;
                }, IntPtr.Zero);
                if (found == IntPtr.Zero) return false;
                Bring(found);
                return true;
            }
            catch (Exception ex) { Log.Write("Programmfenster suchen", ex); return false; }
        }

        /// <summary>Fenster wiederherstellen (falls minimiert) und in den Vordergrund holen.</summary>
        public static void Bring(IntPtr hwnd)
        {
            if (Native.IsIconic(hwnd)) Native.ShowWindow(hwnd, Native.SW_RESTORE);
            if (Native.SetForegroundWindow(hwnd)) return;
            // Windows verweigert den Vordergrund manchmal: kurz an die Eingabe des aktuellen Vordergrundfensters koppeln
            IntPtr fg = Native.GetForegroundWindow();
            uint fgThread = Native.GetWindowThreadProcessId(fg, IntPtr.Zero), me = Native.GetCurrentThreadId();
            if (fgThread != 0 && fgThread != me && Native.AttachThreadInput(me, fgThread, true))
            {
                try { Native.SetForegroundWindow(hwnd); }
                finally { Native.AttachThreadInput(me, fgThread, false); }
            }
        }

        private static HashSet<uint> ProcessIds(string exePath)
        {
            var set = new HashSet<uint>();
            string want = Path.GetFullPath(exePath);
            foreach (Process pr in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(want)))
            {
                try
                {
                    IntPtr h = OpenProcess(0x1000 /* PROCESS_QUERY_LIMITED_INFORMATION */, false, pr.Id);
                    if (h == IntPtr.Zero) continue;
                    try
                    {
                        var sb = new StringBuilder(1024);
                        int size = sb.Capacity;
                        if (QueryFullProcessImageName(h, 0, sb, ref size)
                            && string.Equals(sb.ToString(), want, StringComparison.OrdinalIgnoreCase))
                            set.Add((uint)pr.Id);
                    }
                    finally { CloseHandle(h); }
                }
                catch { }
                finally { pr.Dispose(); }
            }
            return set;
        }
    }
}
