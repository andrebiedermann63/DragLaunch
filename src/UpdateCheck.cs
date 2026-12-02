using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DragLaunch
{
    /// <summary>
    /// Prüft auf GitHub, ob es eine neuere Version gibt (Release-Tag "vNN").
    /// Lädt nichts herunter: bei einer neuen Version wird nur die Release-Seite im Browser geöffnet.
    /// </summary>
    public static class UpdateCheck
    {
        public const string RepoUrl = "https://github.com/andrebiedermann63/DragLaunch";
        public const string ReleasesUrl = RepoUrl + "/releases";
        private const string ApiLatest = "https://api.github.com/repos/andrebiedermann63/DragLaunch/releases/latest";

        public class Result
        {
            public bool Ok;            // GitHub hat geantwortet
            public int Latest;         // neueste veröffentlichte Version
            public string Notes = "";  // Release-Text
            public string Url = ReleasesUrl;
            public string Error = "";
        }

        public static async Task<Result> FetchAsync()
        {
            var r = new Result();
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                http.DefaultRequestHeaders.UserAgent.ParseAdd("DragLaunch/" + AppInfo.Version);
                http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
                string json = await http.GetStringAsync(ApiLatest).ConfigureAwait(false);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                string tag = root.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
                string digits = "";
                foreach (char c in tag) if (char.IsDigit(c)) digits += c; else if (digits.Length > 0) break;
                if (!int.TryParse(digits, out r.Latest)) { r.Error = "tag '" + tag + "'"; return r; }
                if (root.TryGetProperty("body", out var b)) r.Notes = (b.GetString() ?? "").Replace("\r\n", "\n").Trim();
                if (root.TryGetProperty("html_url", out var u) && !string.IsNullOrEmpty(u.GetString())) r.Url = u.GetString();
                r.Ok = true;
            }
            catch (Exception ex)
            {
                r.Error = ex.Message;
                Log.Note("Update-Prüfung: " + ex.Message);
            }
            return r;
        }

        /// <summary>Menü "Nach neuer Version suchen": zeigt immer ein Ergebnis.</summary>
        public static async void CheckManual(Window owner)
        {
            Result r = await FetchAsync();
            Show(owner, r, true);
        }

        /// <summary>Beim Start (Einstellung): meldet sich nur bei einer neuen Version, und pro Version nur einmal.</summary>
        public static async void CheckSilent(Window owner)
        {
            await Task.Delay(TimeSpan.FromSeconds(15));
            Result r = await FetchAsync();
            if (!r.Ok || r.Latest <= AppInfo.Version || r.Latest <= ConfigStore.Settings.UpdateSeen) return;
            ConfigStore.Settings.UpdateSeen = r.Latest;
            ConfigStore.Save();
            Show(owner, r, false);
        }

        private static void Show(Window owner, Result r, bool manual)
        {
            bool newer = r.Ok && r.Latest > AppInfo.Version;
            string head = !r.Ok ? L.T("upd.fail")
                        : newer ? L.F("upd.new", r.Latest.ToString("00"), AppInfo.Version.ToString("00"))
                        : L.F("upd.current", AppInfo.Version.ToString("00"));

            var w = new Window
            {
                Title = L.T("upd.title"),
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false,
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 13
            };
            if (owner != null && owner.IsVisible) { w.Owner = owner; w.WindowStartupLocation = WindowStartupLocation.CenterOwner; }
            else w.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var sp = new StackPanel { Margin = new Thickness(16), MaxWidth = 560 };
            sp.Children.Add(new TextBlock { Text = head, FontSize = 15, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
            if (!r.Ok)
                sp.Children.Add(new TextBlock { Text = L.T("upd.failhint"), TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Gray, Margin = new Thickness(0, 6, 0, 0) });
            if (newer && r.Notes.Length > 0)
                sp.Children.Add(new TextBox
                {
                    Text = r.Notes, IsReadOnly = true, TextWrapping = TextWrapping.Wrap,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    Width = 520, MaxHeight = 300, Margin = new Thickness(0, 10, 0, 0), Padding = new Thickness(4)
                });

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
            if (newer || !r.Ok)
            {
                var open = new Button { Content = L.T("upd.open"), Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 8, 0), IsDefault = newer };
                string url = r.Url;
                open.Click += (s, e) => { Launcher.Open(url); w.Close(); };
                buttons.Children.Add(open);
            }
            var close = new Button { Content = newer ? L.T("upd.later") : L.T("ok"), Width = 90, IsCancel = true, IsDefault = !newer };
            close.Click += (s, e) => w.Close();
            buttons.Children.Add(close);
            sp.Children.Add(buttons);

            w.Content = sp;
            UiScale.Apply(w);
            w.ShowDialog();
        }
    }
}
