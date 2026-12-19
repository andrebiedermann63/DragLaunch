using System;
using System.Text;
using System.Windows.Threading;

namespace DragLaunch
{
    /// <summary>
    /// Prüft alle 40 ms, ob die Maus in einer aktiven Randzone des Hauptbildschirms steht.
    /// Bleibt sie dort länger als die eingestellte Verzögerung, wird Triggered ausgelöst
    /// (auch während man Dateien zieht - so kann man direkt auf DragLaunch ablegen).
    /// </summary>
    public class EdgeWatcher
    {
        private readonly DispatcherTimer _timer;
        private DateTime? _enteredAt;
        private bool _fired;
        private int _hit;   // 0 = keine Zone, 1 = normale Zone, 2 = Favoritenzone

        /// <summary>Ausgelöst nach der Verzögerung; true = Favoritenzone.</summary>
        public event Action<bool> Triggered;
        public Func<IntPtr> OwnHandle;

        public EdgeWatcher()
        {
            _timer = new DispatcherTimer(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(40) };
            _timer.Tick += Tick;
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();

        private void Tick(object sender, EventArgs e)
        {
            AppSettings s = ConfigStore.Settings;
            if (!Native.GetCursorPos(out var p)) return;
            int w = Native.GetSystemMetrics(Native.SM_CXSCREEN);
            int h = Native.GetSystemMetrics(Native.SM_CYSCREEN);

            int hit = Hit(s, p, w, h);
            if (hit != _hit)
            {
                // andere Zone (oder keine): neu zählen, damit der Wechsel normal → Favoriten am selben Rand auch auslöst
                _hit = hit;
                _enteredAt = null;
                _fired = false;
            }
            if (hit == 0) return;
            if (_fired) return;

            DateTime now = DateTime.UtcNow;
            if (_enteredAt == null) _enteredAt = now;
            if ((now - _enteredAt.Value).TotalMilliseconds < s.ActivationDelayMs) return;

            _fired = true;
            if (s.IgnoreFullscreen && ForegroundIsFullscreen(w, h)) return;
            if (PauseAppRunning(s.EdgePauseApps)) return;
            Triggered?.Invoke(hit == 2);
        }

        /// <summary>Welche Zone liegt unter dem Mauszeiger? Die Favoritenzone hat Vorrang.</summary>
        private static int Hit(AppSettings s, Native.POINT p, int w, int h)
        {
            int th = Math.Max(1, s.EdgeThickness);
            if (p.X < 0 || p.Y < 0 || p.X >= w || p.Y >= h) return 0;   // anderer Monitor
            double px = p.X * 100.0 / Math.Max(1, w - 1);
            double py = p.Y * 100.0 / Math.Max(1, h - 1);

            if (EdgeZones.FavActive(s))
                foreach (string side in EdgeZones.Sides)
                {
                    EdgeZone f = s.FavZoneOf(side);
                    if (f.Enabled && OnSide(side, f, p, w, h, th, px, py)) return 2;
                }
            foreach (string side in EdgeZones.Sides)
            {
                EdgeZone z = s.ZoneOf(side);
                if (z.Enabled && OnSide(side, z, p, w, h, th, px, py)) return 1;
            }
            return 0;
        }

        private static bool OnSide(string side, EdgeZone z, Native.POINT p, int w, int h, int th, double px, double py)
        {
            switch (side)
            {
                case "Top": return p.Y < th && Between(px, z);
                case "Left": return p.X < th && Between(py, z);
                case "Right": return p.X >= w - th && Between(py, z);
                default: return p.Y >= h - th && Between(px, z);
            }
        }

        private static bool Between(double v, EdgeZone z)
        {
            double a = Math.Min(z.From, z.To), b = Math.Max(z.From, z.To);
            return v >= a && v <= b;
        }

        /// <summary>Läuft eines der eingetragenen Programme (z.B. VPinballX_GL64, vrserver)?</summary>
        private static bool PauseAppRunning(string list)
        {
            if (string.IsNullOrWhiteSpace(list)) return false;
            foreach (string raw in list.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string name = raw.Trim();
                if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
                if (name.Length == 0) continue;
                try
                {
                    var procs = System.Diagnostics.Process.GetProcessesByName(name);
                    bool running = procs.Length > 0;
                    foreach (var p in procs) p.Dispose();
                    if (running) return true;
                }
                catch { }
            }
            return false;
        }

        private bool ForegroundIsFullscreen(int w, int h)
        {
            IntPtr fg = Native.GetForegroundWindow();
            if (fg == IntPtr.Zero || (OwnHandle != null && fg == OwnHandle())) return false;
            var cls = new StringBuilder(256);
            Native.GetClassName(fg, cls, cls.Capacity);
            string c = cls.ToString();
            if (c == "Progman" || c == "WorkerW" || c == "Shell_TrayWnd") return false;
            if (!Native.GetWindowRect(fg, out var r)) return false;
            return r.Left <= 0 && r.Top <= 0 && r.Right >= w && r.Bottom >= h;
        }
    }

    /// <summary>Hilfen für normale Randzonen und die Favoritenzone (Kollisionsprüfung, automatisch anpassen).</summary>
    public static class EdgeZones
    {
        public static readonly string[] Sides = { "Bottom", "Top", "Left", "Right" };

        /// <summary>Favoriten-Tab eingeschaltet und der gewählte Tab existiert noch?</summary>
        public static bool FavActive(AppSettings s) => s.FavEnabled && FavIndex(s) >= 0;

        public static int FavIndex(AppSettings s)
            => string.IsNullOrWhiteSpace(s.FavTab) ? -1
               : ConfigStore.Tabs.FindIndex(t => string.Equals(t.Name, s.FavTab, StringComparison.CurrentCultureIgnoreCase));

        private static void Range(EdgeZone z, out double a, out double b) { a = Math.Min(z.From, z.To); b = Math.Max(z.From, z.To); }

        /// <summary>Überschneidet sich die Favoritenzone einer Seite mit der normalen Zone derselben Seite? (Aneinanderstossen ist erlaubt.)</summary>
        public static bool Overlaps(AppSettings s, string side)
        {
            if (!s.FavEnabled) return false;
            EdgeZone n = s.ZoneOf(side), f = s.FavZoneOf(side);
            if (!n.Enabled || !f.Enabled) return false;
            Range(n, out double na, out double nb);
            Range(f, out double fa, out double fb);
            return Math.Max(na, fa) < Math.Min(nb, fb);
        }

        /// <summary>Seiten mit Überschneidung (leer = alles in Ordnung).</summary>
        public static System.Collections.Generic.List<string> OverlapSides(AppSettings s)
            => new System.Collections.Generic.List<string>(Array.FindAll(Sides, side => Overlaps(s, side)));

        public static bool Overlaps(AppSettings s) => OverlapSides(s).Count > 0;

        /// <summary>Normale Zone jeder betroffenen Seite so kürzen, dass sie an die Favoritenzone anstösst.</summary>
        public static void AutoFix(AppSettings s)
        {
            foreach (string side in OverlapSides(s))
            {
                EdgeZone n = s.ZoneOf(side);
                Range(n, out double na, out double nb);
                Range(s.FavZoneOf(side), out double fa, out double fb);
                double left = fa - na, right = nb - fb;   // was von der normalen Zone links bzw. rechts übrig bleibt
                if (left <= 0 && right <= 0) { n.Enabled = false; continue; }   // ganz überdeckt: normale Zone an diesem Rand aus
                if (left >= right) { n.From = na; n.To = fa; }
                else { n.From = fb; n.To = nb; }
            }
        }
    }
}
