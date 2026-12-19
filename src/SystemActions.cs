using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace DragLaunch
{
    /// <summary>
    /// Eingebaute Funktionen (Pfad "draglaunch:…"), ohne Batch-Dateien oder Konsolenfenster:
    /// Explorer / Startmenü neu starten, Icon-Cache erneuern, Bildschirm aus, DNS-Cache leeren, Zwischenablage leeren.
    /// </summary>
    public static class SystemActions
    {
        public const string Prefix = "draglaunch:";
        public const string RestartExplorer = Prefix + "restart-explorer";
        public const string RestartStartMenu = Prefix + "restart-startmenu";
        public const string RefreshIcons = Prefix + "refresh-icons";
        public const string MonitorOff = Prefix + "monitor-off";
        public const string FlushDns = Prefix + "flush-dns";
        public const string ClearClipboard = Prefix + "clear-clipboard";
        public const string Volume = Prefix + "volume";   // Lautstärke: Klick = stumm, Mausrad = lauter/leiser
        public const string CloseExplorer = Prefix + "close-explorer";   // alle Explorer-Ordnerfenster schliessen

        public static bool IsAction(string path) => path != null && path.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase);
        public static bool IsVolume(string path) => string.Equals(path?.Trim(), Volume, StringComparison.OrdinalIgnoreCase);
        public static bool IsCloseExplorer(string path) => string.Equals(path?.Trim(), CloseExplorer, StringComparison.OrdinalIgnoreCase);

        /// <summary>Führt die Funktion aus. Langsame Teile laufen im Hintergrund, die Oberfläche bleibt bedienbar.</summary>
        public static void Run(string path)
        {
            string a = path.Trim().ToLowerInvariant();
            try
            {
                switch (a)
                {
                    case RestartExplorer: Task.Run(DoRestartExplorer); break;
                    case RestartStartMenu: Task.Run(DoRestartStartMenu); break;
                    case RefreshIcons: Task.Run(DoRefreshIcons); break;
                    case MonitorOff: DoMonitorOff(); break;
                    case FlushDns: Task.Run(DoFlushDns); break;
                    case ClearClipboard: DoClearClipboard(); break;
                    case Volume: AudioVolume.ToggleMute(); break;
                    case CloseExplorer:
                        {
                            int n = ExplorerWindows.CloseAll();
                            Toast(L.F("sa.explorerclosed", n));
                            Log.Launch("(Funktion) " + n + " Explorer-Fenster geschlossen");
                            break;
                        }
                    default: Log.Note("Unbekannte Funktion: " + path); break;
                }
            }
            catch (Exception ex) { Log.Write("SystemAction " + a, ex); }
        }

        // ------------------------------------------------------------------ Explorer

        private static Process[] OwnSession(string name)
        {
            int session = Process.GetCurrentProcess().SessionId;
            return Process.GetProcessesByName(name).Where(p =>
            {
                try { return p.SessionId == session; } catch { return false; }
            }).ToArray();
        }

        private static void DoRestartExplorer()
        {
            try
            {
                foreach (Process p in OwnSession("explorer"))
                {
                    try { p.Kill(); p.WaitForExit(5000); } catch (Exception ex) { Log.Write("Explorer beenden", ex); }
                    finally { p.Dispose(); }
                }
                // Windows startet die Shell oft selbst wieder: bis 3 s warten, sonst selbst starten (sonst liefen zwei Explorer)
                for (int i = 0; i < 30; i++)
                {
                    Thread.Sleep(100);
                    var again = OwnSession("explorer");
                    bool running = again.Length > 0;
                    foreach (var p in again) p.Dispose();
                    if (running) { Toast(L.T("sa.explorerdone")); return; }
                }
                Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"))
                { UseShellExecute = true })?.Dispose();
                Toast(L.T("sa.explorerdone"));
            }
            catch (Exception ex) { Log.Write("Explorer neu starten", ex); Toast(L.T("sa.failed")); }
        }

        /// <summary>Startmenü und Suche neu starten: Windows startet beide beim nächsten Öffnen selbst wieder.</summary>
        private static void DoRestartStartMenu()
        {
            int n = 0;
            foreach (string name in new[] { "StartMenuExperienceHost", "SearchHost", "SearchApp" })
                foreach (Process p in OwnSession(name))
                {
                    try { p.Kill(); p.WaitForExit(3000); n++; } catch (Exception ex) { Log.Write("Beenden " + name, ex); }
                    finally { p.Dispose(); }
                }
            Toast(L.T("sa.startmenudone"));
        }

        // ------------------------------------------------------------------ Icons

        [DllImport("shell32.dll")]
        private static extern void SHChangeNotify(int eventId, uint flags, IntPtr item1, IntPtr item2);
        private const int SHCNE_ASSOCCHANGED = 0x08000000;

        private static void DoRefreshIcons()
        {
            try
            {
                string ie4 = Path.Combine(Environment.SystemDirectory, "ie4uinit.exe");
                if (File.Exists(ie4))
                {
                    using var p = Process.Start(new ProcessStartInfo(ie4, "-show") { UseShellExecute = false, CreateNoWindow = true });
                    p?.WaitForExit(10000);
                }
                SHChangeNotify(SHCNE_ASSOCCHANGED, 0, IntPtr.Zero, IntPtr.Zero);   // Explorer und Taskleiste zeichnen ihre Icons neu
            }
            catch (Exception ex) { Log.Write("Icon-Cache", ex); }
            // DragLaunch lädt seine eigenen Icons ebenfalls neu
            Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (Application.Current.MainWindow is MainWindow mw) mw.ReloadAll();
            }));
            Toast(L.T("sa.iconsdone"));
        }

        // ------------------------------------------------------------------ Bildschirm aus

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        private const uint WM_SYSCOMMAND = 0x0112;
        private const int SC_MONITORPOWER = 0xF170;

        private static void DoMonitorOff()
        {
            IntPtr hwnd = IntPtr.Zero;
            if (Application.Current?.MainWindow != null) hwnd = new WindowInteropHelper(Application.Current.MainWindow).Handle;
            if (hwnd == IntPtr.Zero) return;
            // kurz warten, sonst weckt das Loslassen der Maustaste die Bildschirme gleich wieder
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) };
            t.Tick += (s, e) =>
            {
                t.Stop();
                PostMessage(hwnd, WM_SYSCOMMAND, (IntPtr)SC_MONITORPOWER, (IntPtr)2);   // 2 = aus
            };
            t.Start();
        }

        // ------------------------------------------------------------------ DNS

        [DllImport("dnsapi.dll", EntryPoint = "DnsFlushResolverCache")]
        private static extern int DnsFlushResolverCache();

        private static void DoFlushDns()
        {
            bool ok;
            try { ok = DnsFlushResolverCache() != 0; }
            catch (Exception ex) { Log.Write("DNS-Cache", ex); ok = false; }
            Toast(ok ? L.T("sa.dnsdone") : L.T("sa.failed"));
        }

        // ------------------------------------------------------------------ Zwischenablage

        private static void DoClearClipboard()
        {
            try { Clipboard.Clear(); Toast(L.T("sa.clipdone")); }
            catch (Exception ex) { Log.Write("Zwischenablage", ex); Toast(L.T("sa.failed")); }
        }

        // ------------------------------------------------------------------ Kurze Rückmeldung

        /// <summary>Kleiner Hinweis beim Mauszeiger, verschwindet nach 1,8 s von selbst, nimmt keinen Fokus.</summary>
        public static void Toast(string text)
        {
            var app = Application.Current;
            if (app == null) return;
            app.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    var tb = new TextBlock
                    {
                        Text = text, Foreground = Brushes.White, FontFamily = new FontFamily("Segoe UI"),
                        FontSize = Math.Max(12, ConfigStore.Settings.FontSize), Margin = new Thickness(12, 6, 12, 7)
                    };
                    var w = new Window
                    {
                        WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent,
                        ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false, ShowActivated = false, Topmost = true,
                        SizeToContent = SizeToContent.WidthAndHeight, Focusable = false, IsHitTestVisible = false,
                        Content = new Border
                        {
                            Child = tb, CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1),
                            Background = new SolidColorBrush(Color.FromArgb(0xF0, 0x20, 0x20, 0x20)), BorderBrush = Brushes.Gray
                        }
                    };
                    var pos = System.Windows.Forms.Cursor.Position;   // physische Pixel
                    var src = PresentationSource.FromVisual(app.MainWindow);
                    double sx = src?.CompositionTarget?.TransformFromDevice.M11 ?? 1, sy = src?.CompositionTarget?.TransformFromDevice.M22 ?? 1;
                    w.Left = pos.X * sx + 16;
                    w.Top = pos.Y * sy + 16;
                    w.Show();
                    var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1800) };
                    t.Tick += (s, e) => { t.Stop(); w.Close(); };
                    t.Start();
                }
                catch (Exception ex) { Log.Write("Toast", ex); }
            }));
        }
    }
}
