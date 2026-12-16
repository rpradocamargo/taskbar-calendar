using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace BetterMeetingNotifications
{
    /// <summary>Calendars, options, language and theme in one small column. The layout is ui/Main.xaml.</summary>
    sealed class MainWindow
    {
        sealed class Choice { public string Key, Name; public override string ToString() { return Name; } }

        static readonly string[] Palette = { "#33b679", "#4285f4", "#f4511e", "#8e24aa", "#f6bf26", "#039be5", "#e67c73", "#7986cb" };
        static readonly int[] Notify = { -1, 0, 1, 2, 5, 10, 15 };
        readonly App app;
        public readonly Window Window;
        string page = "home";
        bool filling;
        CancellationTokenSource signIn;

        public MainWindow(App owner)
        {
            app = owner;
            Window = Ui.Load("Main.xaml");
            Version v = Assembly.GetExecutingAssembly().GetName().Version;
            F<System.Windows.Documents.Run>("VersionText").Text = "v" + v.ToString(3);

            Click("BackBtn", delegate { Go("home"); });
            Click("Minimize", delegate { Window.WindowState = WindowState.Minimized; });
            Click("CloseBtn", delegate { Window.Close(); });
            Click("Donate", delegate { Links.Open(Links.Donate); });
            F<System.Windows.Documents.Hyperlink>("GitHub").Click += delegate { Links.Open(Links.Project); };
            Click("AddLinkBtn", delegate { Go("link"); });
            Click("AddGoogleBtn", delegate { Go("google"); });
            Click("OpenGoogleSettings", delegate { Links.Open("https://calendar.google.com/calendar/r/settings"); });
            Click("OpenCloud", delegate { Links.Open("https://console.cloud.google.com/apis/credentials"); });
            Click("LinkAdd", AddLink);
            Click("LoadJson", LoadFile);
            Click("GoogleGo", SignIn);
            F<TextBox>("LinkBox").KeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Enter) AddLink(); };
            Window.Closed += delegate { if (signIn != null) signIn.Cancel(); };

            var lang = F<ComboBox>("LanguageBox");
            foreach (string n in Loc.Names) lang.Items.Add(n);
            lang.SelectionChanged += delegate { if (!filling && lang.SelectedIndex >= 0) app.SetLook(s => s.Language = Loc.Codes[lang.SelectedIndex]); };
            var theme = F<CheckBox>("ThemeToggle");
            OnToggle(theme, on => app.SetLook(s => s.Theme = on ? "light" : "dark"));
            F<TextBlock>("Moon").MouseLeftButtonUp += delegate { app.SetLook(s => s.Theme = "dark"); };
            F<TextBlock>("Sun").MouseLeftButtonUp += delegate { app.SetLook(s => s.Theme = "light"); };

            var pin = F<ComboBox>("PinBox");
            pin.SelectionChanged += delegate { var c = pin.SelectedItem as Choice; if (!filling && c != null) app.Apply(s => s.Pinned = c.Key); };
            var notify = F<ComboBox>("NotifyBox");
            notify.SelectionChanged += delegate { int i = notify.SelectedIndex; if (!filling && i >= 0) app.Apply(s => s.NotifyMinutes = Notify[i]); };
            var start = F<CheckBox>("StartSwitch");
            OnToggle(start, on => { Task.Run(() => Startup.Set(on)).ContinueWith(t => ShowStartup(t), TaskScheduler.FromCurrentSynchronizationContext()); });
            Task.Run(() => Startup.Get()).ContinueWith(t => ShowStartup(t), TaskScheduler.FromCurrentSynchronizationContext());
        }

        T F<T>(string name) where T : class { return (T)Window.FindName(name); }
        void Click(string name, Action a) { F<Button>(name).Click += delegate { a(); }; }
        void OnToggle(ToggleButton b, Action<bool> a)
        {
            b.Checked += delegate { if (!filling) a(true); };
            b.Unchecked += delegate { if (!filling) a(false); };
        }
        static void Show(UIElement e, bool on) { e.Visibility = on ? Visibility.Visible : Visibility.Collapsed; }

        public void Go(string p)
        {
            if (signIn != null && p != "google") { signIn.Cancel(); signIn = null; }
            bool changed = page != p;
            page = p;
            foreach (string n in new[] { "Home", "Link", "Google" }) Show(F<FrameworkElement>("Page" + n), n.ToLowerInvariant() == p);
            Show(F<Button>("BackBtn"), p != "home");
            Show(F<Image>("Logo"), p == "home");
            if (changed)
            {
                if (p == "link") { F<TextBox>("LinkBox").Text = ""; Note("LinkNote", "", false); }
                if (p == "google")
                {
                    Settings s = app.Snapshot();
                    F<TextBox>("IdBox").Text = s.ClientId ?? "";
                    F<PasswordBox>("SecretBox").Password = Store.Unprotect(s.ClientSecret) ?? "";
                    Note("GoogleNote", "GoogleNote", false);
                    F<Button>("GoogleGo").IsEnabled = true;
                }
                Ui.FadeIn(F<Grid>("PageHost"), F<TranslateTransform>("PageShift"), 6);
            }
            Fill();
        }

        /// <summary>Brings every page up to date with the settings and the latest sync.</summary>
        public void Fill()
        {
            filling = true;
            try
            {
                Settings s = app.Snapshot();
                F<TextBlock>("PageTitle").Text = page == "link" ? Loc.T("AddLink") : page == "google" ? Loc.T("ConnectGoogle") : "Better Meeting Notifications";
                F<ComboBox>("LanguageBox").SelectedIndex = Loc.Index;
                F<CheckBox>("ThemeToggle").IsChecked = !Ui.Dark;
                Ui.Use(F<TextBlock>("Moon"), TextBlock.ForegroundProperty, Ui.Dark ? "Accent" : "Muted");
                Ui.Use(F<TextBlock>("Sun"), TextBlock.ForegroundProperty, Ui.Dark ? "Muted" : "Accent");

                bool any = s.Accounts.Count > 0;
                F<TextBlock>("UpdatedText").Text = any ? app.UpdatedText() : "";
                Show(F<TextBlock>("EmptyText"), !any);
                if (noteName != null) F<TextBlock>(noteName).Text = Loc.Error(noteKey);
                FillCalendars(s);

                // never under the user's hands: a sync may finish while a list is open
                if (!F<ComboBox>("PinBox").IsDropDownOpen && !F<ComboBox>("NotifyBox").IsDropDownOpen) FillChoices(s);
                F<TextBlock>("StartNote").Text = startNote == null ? "" : Loc.T(startNote);
                Show(F<TextBlock>("StartNote"), startNote != null);
            }
            finally { filling = false; }
        }

        void FillChoices(Settings s)
        {
            var pin = F<ComboBox>("PinBox");
            pin.Items.Clear();
            pin.Items.Add(new Choice { Key = "", Name = Loc.T("AllCals") });
            pin.SelectedIndex = 0;
            foreach (Account a in s.Accounts) foreach (CalendarRef c in a.Calendars)
            {
                string key = Settings.KeyOf(a, c);
                if (!c.Show && key != s.Pinned) continue;
                int i = pin.Items.Add(new Choice { Key = key, Name = c.Name });
                if (key == s.Pinned) pin.SelectedIndex = i;
            }
            var notify = F<ComboBox>("NotifyBox");
            notify.Items.Clear();
            foreach (int n in Notify)
            {
                notify.Items.Add(n < 0 ? Loc.T("NotifyOff") : n == 0 ? Loc.T("NotifyStart") : Loc.F("NotifyBefore", Loc.F("Minutes", n)));
                if (n == s.NotifyMinutes) notify.SelectedIndex = notify.Items.Count - 1;
            }
        }

        // ---- calendars ------------------------------------------------------------------------------------

        void FillCalendars(Settings s)
        {
            var host = F<StackPanel>("AccountList");
            host.Children.Clear();
            Dictionary<string, string> errors = app.Sync.Errors;
            foreach (Account a in s.Accounts)
            {
                string err;
                errors.TryGetValue(a.Key, out err);
                if (a.Kind == "google")
                {
                    host.Children.Add(Row(a.Email, err, null, RemoveButton(a), null));
                    foreach (CalendarRef c in a.Calendars) host.Children.Add(Row(c.Name, null, c.Color, null, Switch(Settings.KeyOf(a, c), c)));
                }
                else
                {
                    CalendarRef c = a.Calendars[0];
                    host.Children.Add(Row(c.Name, err, c.Color, RemoveButton(a), Switch(Settings.KeyOf(a, c), c)));
                }
            }
        }

        static Grid Row(string title, string error, string color, FrameworkElement remove, FrameworkElement toggle)
        {
            var g = new Grid { MinHeight = 38 };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            if (color != null) g.Children.Add(new Ellipse { Width = 10, Height = 10, Fill = Ui.Brush(color), Margin = new Thickness(0, 0, 12, 0) });
            var t = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            t.Children.Add(new TextBlock { Text = title, TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = color == null ? FontWeights.SemiBold : FontWeights.Normal });
            if (error != null)
            {
                TextBlock c = Ui.Text(Loc.Error(error), "Caption");
                c.TextWrapping = TextWrapping.Wrap;
                Ui.Use(c, TextBlock.ForegroundProperty, "Danger");
                t.Children.Add(c);
            }
            Grid.SetColumn(t, 1);
            g.Children.Add(t);
            if (remove != null) { Grid.SetColumn(remove, 2); remove.Margin = new Thickness(8, 0, 0, 0); g.Children.Add(remove); }
            if (toggle != null) { Grid.SetColumn(toggle, 3); toggle.Margin = new Thickness(10, 0, 0, 0); g.Children.Add(toggle); }
            return g;
        }

        CheckBox Switch(string key, CalendarRef c)
        {
            var sw = new CheckBox { IsChecked = c.Show, VerticalAlignment = VerticalAlignment.Center };
            Ui.Use(sw, FrameworkElement.StyleProperty, "Switch");
            System.Windows.Automation.AutomationProperties.SetName(sw, c.Name);
            OnToggle(sw, on => { app.Apply(s => { CalendarRef r = s.Find(key); if (r != null) r.Show = on; if (!on && s.Pinned == key) s.Pinned = ""; }); });
            return sw;
        }

        Button RemoveButton(Account a)
        {
            bool sure = false;
            Button b = null;
            b = Ui.Button("\uE74D", "IconButton", delegate
            {
                if (!sure) { sure = true; Ui.Use(b, FrameworkElement.StyleProperty, "GhostButton"); b.Content = Loc.T("RemoveSure"); b.ToolTip = null; Ui.Use(b, Control.ForegroundProperty, "Danger"); return; }
                app.Apply(s => { s.Accounts.RemoveAll(x => x.Key == a.Key); if (s.Pinned.StartsWith(a.Key + "|", StringComparison.Ordinal)) s.Pinned = ""; });
                if (a.Kind == "google") Task.Run(() => Google.Revoke(a));
                Fill();
            });
            b.ToolTip = Loc.T("Remove");
            System.Windows.Automation.AutomationProperties.SetName(b, Loc.T("Remove"));
            return b;
        }

        string noteName, noteKey;
        void Note(string name, string key, bool bad)
        {
            noteName = name; noteKey = key;
            F<TextBlock>(name).Text = Loc.Error(key);
            Ui.Use(F<TextBlock>(name), TextBlock.ForegroundProperty, bad ? "Danger" : "TextDim");
        }

        void AddLink()
        {
            string u = F<TextBox>("LinkBox").Text.Trim();
            var add = F<Button>("LinkAdd");
            if (!add.IsEnabled) return;
            if (u.StartsWith("webcal://", StringComparison.OrdinalIgnoreCase)) u = "https://" + u.Substring(9);
            if (!u.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) { Note("LinkNote", "NeedHttps", true); return; }
            add.IsEnabled = false;
            Note("LinkNote", "Checking", false);
            Task.Run(() => Sync.Feed(u, DateTime.UtcNow, DateTime.UtcNow.AddDays(14))).ContinueWith(t =>
            {
                add.IsEnabled = true;
                if (page != "link" || !Window.IsVisible) { if (t.IsFaulted) Log.Write("link check: " + t.Exception.InnerException.GetType().Name); return; }
                if (t.IsFaulted) { Note("LinkNote", Sync.Explain(t.Exception.InnerException), true); return; }
                string email = Sync.EmailOf(u), name = t.Result.Name.Length > 0 ? t.Result.Name : email.Length > 0 ? email : new Uri(u).Host;
                var acc = new Account { Key = Guid.NewGuid().ToString("N"), Kind = "ics", Email = email, Secret = Store.Protect(u) };
                app.Apply(s =>
                {
                    acc.Calendars.Add(new CalendarRef { Id = "feed", Name = name, Show = true, Color = Palette[s.Accounts.Count % Palette.Length] });
                    s.Accounts.Add(acc);
                });
                Go("home");
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        void LoadFile()
        {
            var f = new Microsoft.Win32.OpenFileDialog { Filter = "JSON (*.json)|*.json" };
            if (f.ShowDialog(Window) != true) return;
            string i = null, x = null;
            bool ok = false;
            try { ok = Google.ReadClientFile(f.FileName, out i, out x); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            if (ok) { F<TextBox>("IdBox").Text = i; F<PasswordBox>("SecretBox").Password = x; }
            Note("GoogleNote", ok ? "FileOk" : "FileBad", !ok);
        }

        void SignIn()
        {
            string i = F<TextBox>("IdBox").Text.Trim(), x = F<PasswordBox>("SecretBox").Password.Trim();
            if (i.Length == 0 || x.Length == 0) { Note("GoogleNote", "NeedClient", true); return; }
            app.Apply(s => { s.ClientId = i; s.ClientSecret = Store.Protect(x); });
            F<Button>("GoogleGo").IsEnabled = false;
            Note("GoogleNote", "Waiting", false);
            var mine = signIn = new CancellationTokenSource();
            Task.Run(() => Google.SignIn(i, x, Links.Open, mine.Token)).ContinueWith(t =>
            {
                Exception problem = t.IsFaulted ? t.Exception.InnerException : null;
                if (signIn != mine || t.IsCanceled || !Window.IsVisible) return; // the user left this page
                F<Button>("GoogleGo").IsEnabled = true;
                signIn = null;
                if (problem != null) { Note("GoogleNote", Sync.Explain(problem), true); return; }
                Account acc = t.Result;
                app.Apply(s =>
                {
                    Account old = s.Accounts.FirstOrDefault(a => a.Kind == "google" && a.Email == acc.Email);
                    if (old == null) { s.Accounts.Add(acc); return; }
                    // Same account again: renew the sign-in and keep the user's choices.
                    old.Secret = acc.Secret;
                    foreach (CalendarRef c in acc.Calendars) { CalendarRef o = old.Calendars.FirstOrDefault(y => y.Id == c.Id); if (o != null) c.Show = o.Show; }
                    old.Calendars = acc.Calendars;
                });
                Go("home");
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        // ---- start with Windows ---------------------------------------------------------------------------

        string startNote;
        void ShowStartup(Task<Startup.State> t)
        {
            if (t.IsFaulted) { Log.Write("startup: " + t.Exception.InnerException.GetType().Name); return; }
            filling = true;
            F<CheckBox>("StartSwitch").IsChecked = t.Result == Startup.State.On;
            filling = false;
            startNote = t.Result == Startup.State.BlockedByUser ? "StartBlocked" : t.Result == Startup.State.BlockedByPolicy ? "StartPolicy" : null;
            Fill();
        }
    }
}
