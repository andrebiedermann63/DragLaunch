using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace DragLaunch
{
    /// <summary>
    /// Hilfe-Fenster: zeigt HELP-DE.md / HELP-EN.md (im App-Ordner, dieselben Dateien wie auf GitHub).
    /// Kapitel = "## Titel {#id}". Links Themenliste mit Suche, rechts der Text. F1 öffnet es in jedem Fenster
    /// mit dem passenden Kapitel (RegisterF1). Unterstützt: Absätze, "- " Listen, Tabellen, **fett**, `Code`, Links.
    /// </summary>
    public class HelpWindow : Window
    {
        private class Topic { public string Id = "", Title = "", Body = ""; }

        private static HelpWindow _open;
        private readonly List<Topic> _topics;
        private readonly ListBox _list = new ListBox { BorderThickness = new Thickness(0) };
        private readonly TextBox _search = new TextBox { Padding = new Thickness(3), Margin = new Thickness(0, 0, 0, 8) };
        private readonly FlowDocumentScrollViewer _view = new FlowDocumentScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, IsToolBarVisible = false
        };

        // ------------------------------------------------------------------ F1 überall

        private static bool _registered;

        /// <summary>F1 in jedem Fenster von DragLaunch öffnet die Hilfe beim passenden Kapitel.</summary>
        public static void RegisterF1()
        {
            if (_registered) return;
            _registered = true;
            EventManager.RegisterClassHandler(typeof(Window), Keyboard.PreviewKeyDownEvent, new KeyEventHandler((s, e) =>
            {
                if (e.Key != Key.F1 || s is HelpWindow) return;
                e.Handled = true;
                Open(TopicFor(s as Window));
            }));
        }

        private static string TopicFor(Window w)
        {
            switch (w)
            {
                case SettingsWindow _: return "settings";
                case ItemPropertiesWindow _: return "tile";
                case WindowsToolsWindow _: return "wintools";
                case BackupWindow _: return "backup";
                default: return "start";
            }
        }

        /// <summary>Hilfe öffnen (oder nach vorne holen) und Kapitel zeigen.</summary>
        public static void Open(string topicId = "start")
        {
            try
            {
                if (_open == null || !_open.IsLoaded)
                {
                    _open = new HelpWindow();
                    _open.Show();
                }
                if (_open.WindowState == WindowState.Minimized) _open.WindowState = WindowState.Normal;
                _open.Activate();
                _open.ShowTopic(topicId);
            }
            catch (Exception ex) { Log.Write("Hilfe öffnen", ex); }
        }

        // ------------------------------------------------------------------ Fenster

        private HelpWindow()
        {
            Title = L.T("help.title");
            Width = 980; Height = 680; MinWidth = 600; MinHeight = 400;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 14;
            ShowInTaskbar = true;
            try { Icon = Application.Current?.MainWindow?.Icon; } catch { }

            _topics = Load(out string file);

            var left = new DockPanel { Margin = new Thickness(10), Width = 260 };
            var searchLabel = new TextBlock { Text = L.T("help.search"), Margin = new Thickness(0, 0, 0, 3), Foreground = Brushes.Gray };
            DockPanel.SetDock(searchLabel, Dock.Top);
            DockPanel.SetDock(_search, Dock.Top);
            left.Children.Add(searchLabel);
            left.Children.Add(_search);
            left.Children.Add(_list);

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var sep = new Border { Width = 1, Background = new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD)), HorizontalAlignment = HorizontalAlignment.Right };
            Grid.SetColumn(left, 0); Grid.SetColumn(sep, 0); Grid.SetColumn(_view, 1);
            grid.Children.Add(left); grid.Children.Add(sep); grid.Children.Add(_view);
            Content = grid;

            _search.TextChanged += (s, e) => Filter();
            _list.SelectionChanged += (s, e) => { if (_list.SelectedItem is ListBoxItem li && li.Tag is Topic t) Render(t); };
            PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape) { Close(); e.Handled = true; } };
            Closed += (s, e) => { if (ReferenceEquals(_open, this)) _open = null; };

            if (_topics.Count == 0)
                RenderMissing(file);
            Filter();
            UiScale.Apply(this);
        }

        private void ShowTopic(string id)
        {
            if (_search.Text.Length > 0) _search.Text = "";
            foreach (ListBoxItem li in _list.Items)
                if (li.Tag is Topic t && t.Id.Equals(id, StringComparison.OrdinalIgnoreCase)) { _list.SelectedItem = li; li.BringIntoView(); return; }
            if (_list.Items.Count > 0 && _list.SelectedIndex < 0) _list.SelectedIndex = 0;
        }

        /// <summary>Themenliste nach Suchbegriffen filtern (alle Wörter müssen vorkommen, in Titel oder Text).</summary>
        private void Filter()
        {
            string[] terms = _search.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var current = (_list.SelectedItem as ListBoxItem)?.Tag as Topic;
            _list.Items.Clear();
            foreach (var t in _topics)
            {
                string hay = t.Title + "\n" + t.Body;
                if (terms.All(x => hay.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0))
                    _list.Items.Add(new ListBoxItem { Content = t.Title, Tag = t, Padding = new Thickness(6, 4, 6, 4) });
            }
            ListBoxItem keep = _list.Items.Cast<ListBoxItem>().FirstOrDefault(li => li.Tag == current);
            if (keep != null) _list.SelectedItem = keep;
            else if (_list.Items.Count > 0) _list.SelectedIndex = 0;
            else _view.Document = new FlowDocument(new Paragraph(new Run(L.T("help.nohits")) { Foreground = Brushes.Gray })) { PagePadding = new Thickness(24) };
        }

        // ------------------------------------------------------------------ Datei lesen

        private static List<Topic> Load(out string file)
        {
            bool de = L.Current.Equals("Deutsch", StringComparison.OrdinalIgnoreCase);
            file = Path.Combine(ConfigStore.AppDir, de ? "HELP-DE.md" : "HELP-EN.md");
            var list = new List<Topic>();
            try
            {
                if (!File.Exists(file)) return list;
                Topic cur = null;
                var body = new System.Text.StringBuilder();
                foreach (string raw in File.ReadAllLines(file))
                {
                    if (raw.StartsWith("## "))
                    {
                        if (cur != null) { cur.Body = body.ToString(); list.Add(cur); }
                        body.Clear();
                        string title = raw.Substring(3).Trim(), id = "";
                        var m = Regex.Match(title, @"\{#([\w-]+)\}\s*$");
                        if (m.Success) { id = m.Groups[1].Value; title = title.Substring(0, m.Index).Trim(); }
                        cur = new Topic { Id = id, Title = title };
                    }
                    else if (cur != null) body.AppendLine(raw);
                }
                if (cur != null) { cur.Body = body.ToString(); list.Add(cur); }
            }
            catch (Exception ex) { Log.Write("Hilfe lesen", ex); }
            return list;
        }

        // ------------------------------------------------------------------ Darstellung

        private void RenderMissing(string file)
        {
            var doc = NewDoc();
            doc.Blocks.Add(new Paragraph(new Run(L.F("help.missing", file))));
            var p = new Paragraph();
            p.Inlines.Add(Link(UpdateCheck.RepoUrl));
            doc.Blocks.Add(p);
            _view.Document = doc;
        }

        private FlowDocument NewDoc() => new FlowDocument
        {
            PagePadding = new Thickness(24, 16, 24, 24),
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 14,
            TextAlignment = TextAlignment.Left
        };

        private void Render(Topic t)
        {
            var doc = NewDoc();
            doc.Blocks.Add(new Paragraph(new Run(t.Title)) { FontSize = 22, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 10) });

            var lines = t.Body.Replace("\r", "").Split('\n');
            int i = 0;
            while (i < lines.Length)
            {
                string line = lines[i].TrimEnd();
                if (line.Trim().Length == 0) { i++; continue; }

                if (line.StartsWith("### "))
                {
                    doc.Blocks.Add(new Paragraph(new Run(line.Substring(4).Trim())) { FontSize = 16, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) });
                    i++;
                }
                else if (line.TrimStart().StartsWith("- "))
                {
                    var list = new List { MarkerStyle = TextMarkerStyle.Disc, Margin = new Thickness(0, 0, 0, 8), Padding = new Thickness(20, 0, 0, 0) };
                    while (i < lines.Length && lines[i].TrimStart().StartsWith("- "))
                    {
                        var p = new Paragraph { Margin = new Thickness(0, 0, 0, 3) };
                        AddInlines(p, lines[i].TrimStart().Substring(2).Trim());
                        list.ListItems.Add(new ListItem(p));
                        i++;
                    }
                    doc.Blocks.Add(list);
                }
                else if (line.StartsWith("|"))
                {
                    var table = new Table { CellSpacing = 0, Margin = new Thickness(0, 4, 0, 10), BorderBrush = Brushes.LightGray, BorderThickness = new Thickness(1) };
                    var group = new TableRowGroup();
                    table.RowGroups.Add(group);
                    bool header = true;
                    while (i < lines.Length && lines[i].StartsWith("|"))
                    {
                        string row = lines[i].Trim().Trim('|');
                        i++;
                        if (Regex.IsMatch(row, @"^[\s\-:|]+$")) continue;   // Trennzeile | --- |
                        var cells = row.Split('|');
                        while (table.Columns.Count < cells.Length) table.Columns.Add(new TableColumn());
                        var tr = new TableRow();
                        if (header) tr.Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0));
                        foreach (string c in cells)
                        {
                            var p = new Paragraph { Margin = new Thickness(6, 3, 6, 3) };
                            if (header) p.FontWeight = FontWeights.SemiBold;
                            AddInlines(p, c.Trim());
                            tr.Cells.Add(new TableCell(p) { BorderBrush = Brushes.LightGray, BorderThickness = new Thickness(0, 0, 1, 1) });
                        }
                        group.Rows.Add(tr);
                        header = false;
                    }
                    doc.Blocks.Add(table);
                }
                else
                {
                    // Absatz: aufeinanderfolgende Textzeilen
                    var p = new Paragraph { Margin = new Thickness(0, 0, 0, 8) };
                    var text = new List<string>();
                    while (i < lines.Length && lines[i].Trim().Length > 0 && !lines[i].TrimStart().StartsWith("- ")
                           && !lines[i].StartsWith("|") && !lines[i].StartsWith("### "))
                    {
                        text.Add(lines[i].Trim());
                        i++;
                    }
                    AddInlines(p, string.Join(" ", text));
                    doc.Blocks.Add(p);
                }
            }
            _view.Document = doc;
        }

        /// <summary>**fett**, `Code` und Webadressen als Links.</summary>
        private void AddInlines(Paragraph p, string s)
        {
            var rx = new Regex(@"\*\*(.+?)\*\*|`(.+?)`|(https?://[^\s)»]+)");
            int pos = 0;
            foreach (Match m in rx.Matches(s))
            {
                if (m.Index > pos) p.Inlines.Add(new Run(s.Substring(pos, m.Index - pos)));
                if (m.Groups[1].Success) p.Inlines.Add(new Bold(new Run(m.Groups[1].Value)));
                else if (m.Groups[2].Success)
                    p.Inlines.Add(new Run(m.Groups[2].Value) { FontFamily = new FontFamily("Consolas"), Background = new SolidColorBrush(Color.FromRgb(0xF2, 0xF2, 0xF2)) });
                else p.Inlines.Add(Link(m.Groups[3].Value));
                pos = m.Index + m.Length;
            }
            if (pos < s.Length) p.Inlines.Add(new Run(s.Substring(pos)));
        }

        private static Hyperlink Link(string url)
        {
            var h = new Hyperlink(new Run(url)) { Cursor = Cursors.Hand, ToolTip = url };
            h.Click += (s, e) => Launcher.Open(url);   // ausserhalb eines Navigationsfensters: selbst im Browser öffnen
            return h;
        }
    }
}
