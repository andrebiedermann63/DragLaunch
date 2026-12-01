using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;

namespace DragLaunch
{
    /// <summary>
    /// Schwebendes Abbild der gezogenen Kachel, sobald die Maus das DragLaunch-Fenster verlässt
    /// (z.B. beim Ziehen von cmd auf ein Explorer-Fenster). Klickdurchlässig, nimmt keinen Fokus,
    /// liegt leicht versetzt neben dem Mauszeiger. Darunter optional ein Hinweis ("Hier öffnen: …").
    /// </summary>
    public sealed class DragGhost : Window
    {
        private readonly TextBlock _hint;
        private readonly Border _hintBox;
        private IntPtr _hwnd;

        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int index, int value);
        [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT p);
        [StructLayout(LayoutKind.Sequential)] private struct POINT { public int X, Y; }

        public DragGhost(ImageSource image, double width, double height, double fontSize)
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ShowActivated = false;
            Focusable = false;
            IsHitTestVisible = false;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            Left = -32000; Top = -32000;

            var sp = new StackPanel();
            sp.Children.Add(new System.Windows.Controls.Image { Source = image, Width = width, Height = height, Opacity = 0.85 });
            // Schriftgrösse wie die Kachel-Beschriftung (Einstellungen)
            _hint = new TextBlock { Foreground = Brushes.White, FontWeight = FontWeights.SemiBold, FontSize = Math.Max(11, fontSize), TextWrapping = TextWrapping.Wrap, MaxWidth = Math.Max(280, fontSize * 24) };
            _hintBox = new Border
            {
                Child = _hint,
                Background = new SolidColorBrush(Color.FromArgb(0xE6, 0x20, 0x20, 0x20)),
                BorderBrush = Brushes.Gold, BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4), Padding = new Thickness(6, 2, 6, 3),
                Margin = new Thickness(0, 3, 0, 0), HorizontalAlignment = HorizontalAlignment.Left,
                Visibility = Visibility.Collapsed
            };
            sp.Children.Add(_hintBox);
            Content = sp;

            SourceInitialized += (s, e) =>
            {
                _hwnd = new WindowInteropHelper(this).Handle;
                const int WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80, WS_EX_LAYERED = 0x80000, WS_EX_NOACTIVATE = 0x08000000;
                int ex = Native.GetWindowLong(_hwnd, Native.GWL_EXSTYLE);
                SetWindowLong(_hwnd, Native.GWL_EXSTYLE, ex | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_NOACTIVATE | Native.WS_EX_TOPMOST);
            };
        }

        public string Hint
        {
            set
            {
                _hint.Text = value ?? "";
                _hintBox.Visibility = string.IsNullOrEmpty(value) ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        /// <summary>Neben den Mauszeiger setzen (Bildschirmpixel), oder mit visible=false aus dem Bild schieben.</summary>
        public void Follow(bool visible)
        {
            if (_hwnd == IntPtr.Zero) return;
            int x = -32000, y = -32000;
            if (visible && GetCursorPos(out POINT p)) { x = p.X + 18; y = p.Y + 18; }
            Native.SetWindowPos(_hwnd, Native.HWND_TOPMOST, x, y, 0, 0, Native.SWP_NOSIZE | Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
        }
    }
}
