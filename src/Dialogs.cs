using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace DragLaunch
{
    // =========================================================================
    //  Autostart über Verknüpfung im Autostart-Ordner
    // =========================================================================
    public static class Autostart
    {
        private static string LnkPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "DragLaunch.lnk");

        public static bool Exists => File.Exists(LnkPath);

        public static void Create()
        {
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(t);
            dynamic sc = shell.CreateShortcut(LnkPath);
            sc.TargetPath = Environment.ProcessPath;
            sc.WorkingDirectory = ConfigStore.AppDir;
            sc.Description = "DragLaunch";
            sc.Save();
        }

        public static void Remove()
        {
            if (File.Exists(LnkPath)) File.Delete(LnkPath);
        }
    }

    // =========================================================================
    //  Einfache Texteingabe
    // =========================================================================
    public static class InputBox
    {
        public static string Show(Window owner, string title, string prompt, string value)
        {
            var w = new Window
            {
                Title = title,
                Owner = owner,
                SizeToContent = SizeToContent.Height,
                Width = 360,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = owner != null && owner.IsVisible ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen,
                ShowInTaskbar = false,
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 13
            };
            var tb = new TextBox { Text = value ?? "", Margin = new Thickness(0, 6, 0, 12), Padding = new Thickness(2) };
            var ok = new Button { Content = L.T("ok"), Width = 80, IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
            var cancel = new Button { Content = L.T("cancel"), Width = 80, IsCancel = true };
            ok.Click += (s, e) => w.DialogResult = true;

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            var sp = new StackPanel { Margin = new Thickness(14) };
            sp.Children.Add(new TextBlock { Text = prompt });
            sp.Children.Add(tb);
            sp.Children.Add(buttons);
            w.Content = sp;
            w.Loaded += (s, e) => { tb.Focus(); tb.SelectAll(); };
            UiScale.Apply(w);
            return w.ShowDialog() == true ? tb.Text : null;
        }
    }

    // =========================================================================
    //  Zeit in Stunden und Minuten eingeben (zeitgesteuertes Herunterfahren)
    // =========================================================================
    public static class TimeInputBox
    {
        /// <summary>Gibt die Zeit in Minuten zurück, null = abgebrochen.</summary>
        public static int? Show(Window owner, string title, int startMinutes)
        {
            var w = new Window
            {
                Title = title,
                Owner = owner,
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = owner != null && owner.IsVisible ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen,
                ShowInTaskbar = false,
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 13
            };
            startMinutes = Math.Max(1, startMinutes);
            TextBox Num(int v) => new TextBox
            {
                Text = v.ToString(), Width = 54, Padding = new Thickness(2), TextAlignment = TextAlignment.Right,
                VerticalContentAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 6, 0)
            };
            var hh = Num(startMinutes / 60);
            var mm = Num(startMinutes % 60);
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(new TextBlock { Text = L.T("pw.in"), VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(hh);
            row.Children.Add(new TextBlock { Text = L.T("pw.hh"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
            row.Children.Add(mm);
            row.Children.Add(new TextBlock { Text = L.T("pw.mm"), VerticalAlignment = VerticalAlignment.Center });
            var at = new TextBlock { Margin = new Thickness(0, 8, 0, 12), Foreground = Brushes.Gray };

            var ok = new Button { Content = L.T("ok"), Width = 80, IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
            var cancel = new Button { Content = L.T("cancel"), Width = 80, IsCancel = true };
            int result = 0;
            int? Read()
            {
                if (!int.TryParse(hh.Text.Trim() == "" ? "0" : hh.Text.Trim(), out int h) || h < 0 || h > 99) return null;
                if (!int.TryParse(mm.Text.Trim() == "" ? "0" : mm.Text.Trim(), out int m) || m < 0 || m > 59) return null;
                int total = h * 60 + m;
                return total > 0 ? total : (int?)null;
            }
            void Update()
            {
                int? t = Read();
                ok.IsEnabled = t.HasValue;
                if (!t.HasValue) { at.Text = " "; return; }
                DateTime end = DateTime.Now.AddMinutes(t.Value);
                string clock = end.ToString("HH:mm");
                at.Text = end.Date == DateTime.Today ? L.F("pw.at", clock)
                        : end.Date == DateTime.Today.AddDays(1) ? L.F("pw.atnextday", clock)
                        : end.ToString("ddd dd.MM. HH:mm");
            }
            hh.TextChanged += (s, e) => Update();
            mm.TextChanged += (s, e) => Update();
            foreach (var tb in new[] { hh, mm })
            {
                tb.GotKeyboardFocus += (s, e) => ((TextBox)s).SelectAll();
                tb.PreviewMouseWheel += (s, e) =>   // Mausrad zählt hoch/runter
                {
                    var box = (TextBox)s;
                    int.TryParse(box.Text, out int v);
                    int max = box == hh ? 99 : 59;
                    v = Math.Max(0, Math.Min(max, v + (e.Delta > 0 ? 1 : -1)));
                    box.Text = v.ToString();
                    e.Handled = true;
                };
            }
            ok.Click += (s, e) => { if (Read() is int t) { result = t; w.DialogResult = true; } };

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            var sp = new StackPanel { Margin = new Thickness(14) };
            sp.Children.Add(row);
            sp.Children.Add(at);
            sp.Children.Add(buttons);
            w.Content = sp;
            Update();
            w.Loaded += (s, e) => { hh.Focus(); hh.SelectAll(); };
            UiScale.Apply(w);
            return w.ShowDialog() == true ? result : (int?)null;
        }
    }

    // =========================================================================
    //  Eigenschaften eines Icons
    // =========================================================================
    public class ItemPropertiesWindow : Window
    {
        private readonly ItemData _it;
        private readonly TextBox _label, _path, _args, _workDir, _icon;
        private readonly TextBlock _splitHint;

        /// <summary>"C:\…\app.exe" /x im Feld Pfad: Pfad und Argumente auf die beiden Felder verteilen.</summary>
        private void SplitPath()
        {
            if (!Launcher.SplitCommand(_path.Text, out string p, out string a)) return;
            if (p == _path.Text.Trim() && a.Length == 0) return;
            _path.Text = p;
            _path.CaretIndex = p.Length;
            if (a.Length == 0) return;
            _args.Text = a;
            _splitHint.Visibility = Visibility.Visible;
        }
        private readonly CheckBox _admin;
        private readonly ComboBox _folderMode;
        private readonly ComboBox _folderWin;
        private readonly ComboBox _confirm;
        private readonly ComboBox _show;
        private readonly Grid _grid = new Grid();

        public ItemPropertiesWindow(ItemData it)
        {
            _it = it;
            Title = L.F("props.title", it.Label);
            Width = 680;
            SizeToContent = SizeToContent.Height;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ShowInTaskbar = false;
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 13;

            _grid.Margin = new Thickness(14);
            // Bezeichnungen: so breit wie nötig (höchstens 240, dann Umbruch), damit nichts abgeschnitten wird
            _grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 110 });
            _grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _label = Row(L.T("props.label"), it.Label);
            _path = Row(L.T("props.path"), it.Path,
                Btn(L.T("props.file"), () => PickFile(_path, L.T("filter.all"))),
                Btn(L.T("props.folder"), () => PickFolder(_path)));
            Hint(L.T("props.pathhint"));
            _args = Row(L.T("props.args"), it.Arguments);
            _splitHint = Hint(L.T("props.splitdone"));
            _splitHint.Visibility = Visibility.Collapsed;
            // Ganzen Befehl eingefügt? Beim Einfügen und beim Verlassen des Feldes in Pfad und Argumente trennen
            DataObject.AddPastingHandler(_path, (s, e) => Dispatcher.BeginInvoke(new Action(SplitPath)));   // erst nach dem Einfügen trennen
            _path.LostFocus += (s, e) => SplitPath();
            _workDir = Row(L.T("props.workdir"), it.WorkDir, Btn("…", () => PickFolder(_workDir)));
            _icon = Row(L.T("props.icon"), it.IconFile,
                Btn("…", () => PickFile(_icon, L.T("filter.icons"), IconStore.Folder)));
            Hint(L.T("props.iconhint"));

            _admin = new CheckBox { Content = L.T("item.runadmin"), IsChecked = it.RunAsAdmin };
            SettingsWindow.SetTip(_admin, L.T("item.runadmin"), null);
            Place(null, _admin);

            _folderMode = new ComboBox
            {
                ItemsSource = new[] { L.T("props.fmdefault"), L.T("props.fmlist"), L.T("folder.open") },
                SelectedIndex = (int)it.FolderMode,
                HorizontalAlignment = HorizontalAlignment.Left,
                MinWidth = 260
            };
            Place(L.T("props.folderclick"), _folderMode);

            _folderWin = new ComboBox
            {
                ItemsSource = new[] { L.T("props.fmdefault"), L.T("folderwin.reuse"), L.T("props.fwnew") },
                SelectedIndex = (int)it.FolderWindow,
                HorizontalAlignment = HorizontalAlignment.Left,
                MinWidth = 260
            };
            Place(L.T("props.folderwin"), _folderWin);

            _confirm = new ComboBox
            {
                ItemsSource = new[] { L.T("props.cfdefault"), L.T("props.cfask"), L.T("props.cfnever") },
                SelectedIndex = (int)it.Confirm,
                HorizontalAlignment = HorizontalAlignment.Left,
                MinWidth = 260
            };
            Place(L.T("props.confirm"), _confirm);

            _show = new ComboBox
            {
                ItemsSource = new[] { L.T("props.wnormal"), L.T("props.wmin"), L.T("props.wmax") },
                SelectedIndex = (int)it.Show,
                HorizontalAlignment = HorizontalAlignment.Left,
                MinWidth = 260
            };
            Place(L.T("props.window"), _show);

            var ok = new Button { Content = L.T("ok"), Width = 90, IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
            var cancel = new Button { Content = L.T("cancel"), Width = 90, IsCancel = true };
            ok.Click += (s, e) => Commit();
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            _grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(buttons, _grid.RowDefinitions.Count - 1);
            Grid.SetColumnSpan(buttons, 3);
            _grid.Children.Add(buttons);

            Content = _grid;
            UiScale.Apply(this);
            Loaded += (s, e) => { _label.Focus(); _label.SelectAll(); };
        }

        private void Commit()
        {
            if (string.IsNullOrWhiteSpace(_path.Text))
            {
                MessageBox.Show(this, L.T("props.needpath"), "DragLaunch");
                return;
            }
            _it.Label = _label.Text.Trim();
            _it.Path = _path.Text.Trim().Trim('"');
            _it.Arguments = _args.Text.Trim();
            _it.WorkDir = _workDir.Text.Trim().Trim('"');
            string icon = _icon.Text.Trim().Trim('"');
            if (icon.Length > 0)
            {
                try { icon = IconStore.Collect(icon); }
                catch (Exception ex)
                {
                    MessageBox.Show(this, L.F("props.iconfail", ex.Message),
                        "DragLaunch", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            _it.IconFile = icon;
            _it.RunAsAdmin = _admin.IsChecked == true;
            _it.FolderMode = (FolderMode)Math.Max(0, _folderMode.SelectedIndex);
            _it.FolderWindow = (FolderWindowMode)Math.Max(0, _folderWin.SelectedIndex);
            _it.Confirm = (ConfirmMode)Math.Max(0, _confirm.SelectedIndex);
            _it.Show = (ShowMode)Math.Max(0, _show.SelectedIndex);
            DialogResult = true;
        }

        private TextBox Row(string label, string value, params Button[] buttons)
        {
            var tb = new TextBox { Text = value ?? "", VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(2) };
            var bp = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (Button b in buttons) bp.Children.Add(b);
            Place(label, tb, bp);
            return tb;
        }

        private void Place(string label, FrameworkElement control, FrameworkElement extra = null)
        {
            _grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            int r = _grid.RowDefinitions.Count - 1;
            if (label != null)
            {
                var tb = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 4, 12, 4),
                                         TextWrapping = TextWrapping.Wrap, MaxWidth = 240 };
                Grid.SetRow(tb, r);
                _grid.Children.Add(tb);
                SettingsWindow.SetTip(tb, label, "props.");
                SettingsWindow.SetTip(control, label, "props.");
            }
            control.Margin = new Thickness(0, 4, 0, 4);
            Grid.SetRow(control, r);
            Grid.SetColumn(control, 1);
            _grid.Children.Add(control);
            if (extra != null)
            {
                extra.Margin = new Thickness(6, 4, 0, 4);
                Grid.SetRow(extra, r);
                Grid.SetColumn(extra, 2);
                _grid.Children.Add(extra);
            }
        }

        private TextBlock Hint(string text)
        {
            _grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var tb = new TextBlock { Text = text, Foreground = Brushes.Gray, FontSize = 12, Margin = new Thickness(0, 0, 0, 4), TextWrapping = TextWrapping.Wrap };
            Grid.SetRow(tb, _grid.RowDefinitions.Count - 1);
            Grid.SetColumn(tb, 1);
            Grid.SetColumnSpan(tb, 2);   // Hinweis darf bis unter die Knöpfe reichen und bricht um
            _grid.Children.Add(tb);
            return tb;
        }

        private static Button Btn(string text, Action a)
        {
            var b = new Button { Content = text, Padding = new Thickness(8, 1, 8, 1), Margin = new Thickness(0, 0, 4, 0) };
            b.Click += (s, e) => a();
            return b;
        }

        private void PickFile(TextBox target, string filter, string defaultDir = null)
        {
            var d = new OpenFileDialog { Filter = filter, DereferenceLinks = false, CheckFileExists = true };
            try
            {
                string cur = ReferenceEquals(target, _icon) ? IconStore.Resolve(target.Text) : Environment.ExpandEnvironmentVariables(target.Text.Trim());
                if (File.Exists(cur)) d.InitialDirectory = Path.GetDirectoryName(cur);
                else if (defaultDir != null && Directory.Exists(defaultDir)) d.InitialDirectory = defaultDir;
            }
            catch { }
            if (d.ShowDialog(this) == true) target.Text = d.FileName;
        }

        private void PickFolder(TextBox target)
        {
            var d = new OpenFolderDialog();
            try
            {
                string cur = Environment.ExpandEnvironmentVariables(target.Text.Trim());
                if (Directory.Exists(cur)) d.InitialDirectory = cur;
            }
            catch { }
            if (d.ShowDialog(this) == true) target.Text = d.FolderName;
        }
    }

    // =========================================================================
    //  Backups verwalten
    // =========================================================================
    public class BackupWindow : Window
    {
        private readonly MainWindow _main;
        private readonly ListBox _list = new ListBox { MinHeight = 220 };

        private class Entry
        {
            public string Path;
            public override string ToString()
            {
                string name = System.IO.Path.GetFileName(Path);
                bool folder = Directory.Exists(Path);
                if (!folder) name = System.IO.Path.GetFileNameWithoutExtension(Path) + "  " + L.T("bw.inionly");
                // Liegt das Backup nicht im aktuellen Backup-Ordner, den Ordner dazuschreiben
                string where = string.Equals(System.IO.Path.GetDirectoryName(Path)?.TrimEnd('\\'), ConfigStore.BackupDir.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)
                    ? "" : "     [" + System.IO.Path.GetDirectoryName(Path) + "]";
                try
                {
                    DateTime t = folder ? File.GetLastWriteTime(System.IO.Path.Combine(Path, "DragLaunch.ini")) : File.GetLastWriteTime(Path);
                    return name + "     (" + t.ToString("dd.MM.yyyy HH:mm") + ")" + where;
                }
                catch { return name; }
            }
        }

        public BackupWindow(MainWindow main)
        {
            _main = main;
            Title = L.T("bw.title");
            Width = 480;
            Height = 420;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ShowInTaskbar = false;
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 13;

            var bNew = Btn(L.T("bw.new"), NewBackup);
            var bRestore = Btn(L.T("bw.restore"), Restore);
            var bDelete = Btn(L.T("bw.delete"), Delete);
            var bClose = Btn(L.T("close"), Close);
            bClose.IsCancel = true;

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
            buttons.Children.Add(bNew);
            buttons.Children.Add(bRestore);
            buttons.Children.Add(bDelete);
            buttons.Children.Add(bClose);

            var info = new TextBlock
            {
                Text = L.F("bw.info3", ConfigStore.BackupDir),
                TextWrapping = TextWrapping.Wrap,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var root = new DockPanel { Margin = new Thickness(14) };
            DockPanel.SetDock(info, Dock.Top);
            DockPanel.SetDock(buttons, Dock.Bottom);
            root.Children.Add(info);
            root.Children.Add(buttons);
            root.Children.Add(_list);
            Content = root;
            UiScale.Apply(this);

            _list.MouseDoubleClick += (s, e) => Restore();
            Fill();
        }

        private void Fill()
        {
            _list.Items.Clear();
            foreach (string p in ConfigStore.ListBackups()) _list.Items.Add(new Entry { Path = p });
            if (_list.Items.Count > 0) _list.SelectedIndex = 0;
        }

        private void NewBackup()
        {
            try { ConfigStore.CreateBackup(); Fill(); }
            catch (Exception ex) { MessageBox.Show(this, L.F("backup.failed", ex.Message), "DragLaunch"); }
        }

        private void Restore()
        {
            if (!(_list.SelectedItem is Entry e)) return;
            var r = MessageBox.Show(this,
                L.F("bw.restoreq", Path.GetFileNameWithoutExtension(e.Path)),
                L.T("bw.restoretitle"), MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (r == MessageBoxResult.Cancel) return;
            try
            {
                if (r == MessageBoxResult.Yes) ConfigStore.CreateBackup();
                ConfigStore.RestoreBackup(e.Path);
                _main.ReloadAll();
                MessageBox.Show(this, L.T("bw.restored"), "DragLaunch");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, L.F("bw.restorefail", ex.Message), "DragLaunch");
            }
        }

        private void Delete()
        {
            if (!(_list.SelectedItem is Entry e)) return;
            if (MessageBox.Show(this, L.F("bw.deleteq", Path.GetFileNameWithoutExtension(e.Path)),
                    "DragLaunch", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            try { ConfigStore.DeleteBackup(e.Path); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "DragLaunch"); }
            Fill();
        }

        private static Button Btn(string text, Action a)
        {
            var b = new Button { Content = text, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(6, 0, 0, 0) };
            b.Click += (s, e) => a();
            return b;
        }
    }
}
