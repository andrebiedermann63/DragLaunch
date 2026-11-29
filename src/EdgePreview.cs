using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DragLaunch
{
    /// <summary>
    /// Zeigt die eingestellten Randzonen direkt am Bildschirmrand an, solange die Einstellungen offen sind.
    /// Gerechnet wird genau wie in EdgeWatcher (GetSystemMetrics, gleiche Pixel-Koordinaten wie GetCursorPos),
    /// deshalb passt die Anzeige zur aktuellen Auflösung. Die Balken sind klickdurchlässig und nehmen keinen Fokus.
    /// </summary>
    public static class EdgePreview
    {
        /// <summary>Mindestdicke der Anzeige, damit auch eine schmale Zone gut sichtbar ist.</summary>
        private const int MinVisible = 16;

        private static readonly List<Bar> Bars = new List<Bar>();
        private static bool _shown;

        public static bool Enabled { get; set; } = true;

        public static void Show() { _shown = true; Refresh(); }

        public static void Hide()
        {
            _shown = false;
            foreach (var b in Bars) { try { b.Close(); b.Dispose(); } catch { } }
            Bars.Clear();
        }

        /// <summary>
        /// Nach jeder Änderung der Einstellungen oder der Auflösung neu setzen. Die Balken werden wiederverwendet
        /// (nur verschoben und ein-/ausgeblendet), damit das Einstellungsfenster den Fokus nie verliert.
        /// </summary>
        public static void Refresh()
        {
            var rects = new List<Rectangle>();
            if (_shown && Enabled)
            {
                AppSettings s = ConfigStore.Settings;
                int w = Native.GetSystemMetrics(Native.SM_CXSCREEN);
                int h = Native.GetSystemMetrics(Native.SM_CYSCREEN);
                int t = Math.Max(Math.Max(1, s.EdgeThickness), MinVisible);
                if (s.Bottom.Enabled) { Span(s.Bottom, w, out int a, out int len); rects.Add(new Rectangle(a, h - t, len, t)); }
                if (s.Top.Enabled) { Span(s.Top, w, out int a, out int len); rects.Add(new Rectangle(a, 0, len, t)); }
                if (s.Left.Enabled) { Span(s.Left, h, out int a, out int len); rects.Add(new Rectangle(0, a, t, len)); }
                if (s.Right.Enabled) { Span(s.Right, h, out int a, out int len); rects.Add(new Rectangle(w - t, a, t, len)); }
            }
            try
            {
                while (Bars.Count < rects.Count) Bars.Add(new Bar());
                for (int i = 0; i < Bars.Count; i++)
                {
                    Bar b = Bars[i];
                    if (i < rects.Count)
                    {
                        Rectangle r = rects[i];
                        if (!b.Visible) b.Show();   // ohne Aktivierung (ShowWithoutActivation)
                        Native.SetWindowPos(b.Handle, Native.HWND_TOPMOST, r.X, r.Y, r.Width, r.Height,
                            Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
                        b.Invalidate();
                    }
                    else if (b.Visible) b.Hide();
                }
            }
            catch (Exception ex) { Log.Write("EdgePreview", ex); }
        }

        private static void Span(EdgeZone z, int length, out int start, out int len)
        {
            double from = Math.Min(z.From, z.To), to = Math.Max(z.From, z.To);
            start = (int)Math.Round(from * (length - 1) / 100.0);
            int end = (int)Math.Round(to * (length - 1) / 100.0);
            len = Math.Max(1, end - start + 1);
        }

        /// <summary>Klickdurchlässiger Balken ohne Fokus, abwechselnd lila und gelb gestreift.</summary>
        private sealed class Bar : Form
        {
            private const int Stripe = 28;
            private static readonly Color Purple = Color.FromArgb(128, 0, 200), Yellow = Color.FromArgb(255, 220, 0);

            public Bar()
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                BackColor = Purple;
                Opacity = 0.9;
                DoubleBuffered = true;
                Bounds = new Rectangle(-32000, -32000, 1, 1);
                // Kein "TopMost = true": das setzt WinForms mit Aktivierung und nimmt dem Einstellungsfenster den Fokus.
                // Ganz oben liegt der Balken über WS_EX_TOPMOST und SetWindowPos(HWND_TOPMOST, SWP_NOACTIVATE).
            }

            protected override bool ShowWithoutActivation => true;

            protected override CreateParams CreateParams
            {
                get
                {
                    const int WS_EX_TOOLWINDOW = 0x80, WS_EX_TRANSPARENT = 0x20, WS_EX_NOACTIVATE = 0x08000000, WS_EX_TOPMOST = 0x8;
                    var cp = base.CreateParams;
                    cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_TOPMOST;
                    return cp;
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                bool horizontal = ClientSize.Width >= ClientSize.Height;
                int length = horizontal ? ClientSize.Width : ClientSize.Height;
                using (var p = new SolidBrush(Purple))
                using (var y = new SolidBrush(Yellow))
                {
                    for (int pos = 0, i = 0; pos < length; pos += Stripe, i++)
                    {
                        Rectangle r = horizontal ? new Rectangle(pos, 0, Stripe, ClientSize.Height)
                                                 : new Rectangle(0, pos, ClientSize.Width, Stripe);
                        e.Graphics.FillRectangle(i % 2 == 0 ? p : y, r);
                    }
                }
            }

            protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }
        }
    }
}
