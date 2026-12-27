using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Taskbar Calendar")]
[assembly: AssemblyProduct("Taskbar Calendar")]
[assembly: AssemblyDescription("Your next Google Calendar meeting on the Windows 11 taskbar, with a notification before it starts")]
[assembly: AssemblyVersion("1.4.1.0")]
[assembly: AssemblyFileVersion("1.4.1.0")]
// Selects the modern .NET 4.8 behaviour, including the system's TLS defaults.
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]
// Load system DLLs only from System32, never from the program or current folder.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace TaskbarCalendar
{
    static class Program
    {
        // The first name of the app, kept so that an old copy and a new one never run together.
        const string Name = "BetterMeetingNotifications.5f0c1c1e";

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Contains("--check")) return Check();
            string restart = null;
            bool quit = args.Contains("--quit"), first;
            using (var mutex = new Mutex(true, @"Local\" + Name, out first))
            using (var open = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\" + Name + ".open"))
            using (var stop = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\" + Name + ".quit"))
            {
                if (!first) { (quit ? stop : open).Set(); return 0; }
                if (quit) return 0;
                if (!Startup.IsPackaged)
                {
                    const string old = "BetterMeetingNotifications";
                    Store.Adopt(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), old));
                    Startup.Adopt(old);
                }
                ServicePointManager.DefaultConnectionLimit = 8;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e) { Log.Write("ui: " + e.Exception); };
                using (var app = new App())
                {
                    SynchronizationContext ui = SynchronizationContext.Current;
                    new Thread(() =>
                    {
                        var handles = new WaitHandle[] { open, stop };
                        while (true)
                        {
                            int i;
                            try { i = WaitHandle.WaitAny(handles); } catch (ObjectDisposedException) { return; }
                            ui.Post(delegate { if (i == 0) app.OpenMain(); else app.Quit(); }, null);
                            if (i == 1) return;
                        }
                    }) { IsBackground = true, Name = "signals" }.Start();
                    if (Store.FirstRun) ui.Post(delegate { app.SetLook(s => { }); app.OpenMain(); }, null);
                    Application.Run(app);
                    restart = app.RestartWith;
                }
                GC.KeepAlive(mutex);
            }
            // Only now, with the mutex gone, can the new version take over.
            if (restart != null) Updater.Relaunch(restart);
            return 0;
        }

        /// <summary>"--check": the updater asks a downloaded version whether it can start here. Shows nothing and changes nothing.</summary>
        static int Check()
        {
            try
            {
                Ui.Prepare(new Settings());
                foreach (string f in new[] { "Main.xaml", "Flyout.xaml", "Reminder.xaml" }) Ui.Load(f);
                return 0;
            }
            catch (Exception e) { Log.Write("check: " + e.GetType().Name); return 1; }
        }
    }

    /// <summary>Ties everything together. Lives on the UI thread, which never waits for the network or Explorer.</summary>
    sealed class App : ApplicationContext
    {
        sealed class Listener : NativeWindow
        {
            readonly Action<int> onMessage;
            public Listener(Action<int> a) { onMessage = a; CreateHandle(new CreateParams { Caption = "TaskbarCalendarListener" }); }
            protected override void WndProc(ref Message m) { base.WndProc(ref m); onMessage(m.Msg); }
        }

        public readonly Sync Sync;
        readonly object cfgGate = new object();
        Settings cfg = Store.Load();
        readonly Widget widget = new Widget();
        readonly Listener listener;
        readonly SynchronizationContext ui;
        readonly System.Windows.Forms.Timer clock = new System.Windows.Forms.Timer { Interval = 5000 };
        readonly AutoResetEvent measure = new AutoResetEvent(false);
        readonly int taskbarCreated = Native.RegisterWindowMessage("TaskbarCreated");
        volatile bool stopping;
        Slot slot;
        Flyout flyout;
        MainWindow main;
        ContextMenuStrip menu;
        Meeting shown;
        Reminder reminder;
        readonly Announcer announcer = new Announcer();
        readonly AutoResetEvent updateNow = new AutoResetEvent(false);
        volatile bool updateReady;
        /// <summary>Set when the app closes to make way for a new version.</summary>
        public string RestartWith { get; private set; }

        public App()
        {
            Loc.Apply(cfg.Language);
            listener = new Listener(OnBroadcast);
            if (SynchronizationContext.Current == null) SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            ui = SynchronizationContext.Current;
            widget.Clicked += ToggleFlyout;
            widget.RightClicked += ShowMenu;
            clock.Tick += delegate { UpdateWidget(); Announce(); };
            clock.Start();
            Sync = new Sync(Snapshot);
            Sync.Changed += delegate { ui.Post(delegate { OnSynced(); }, null); };
            Sync.Start();
            var t = new Thread(WatchTaskbar) { IsBackground = true, Name = "taskbar" };
            t.SetApartmentState(ApartmentState.MTA);
            t.Start();
            SystemEvents.PowerModeChanged += OnPower;
            if (Updater.Available) new Thread(WatchUpdates) { IsBackground = true, Name = "updates" }.Start();
        }

        // ---- settings -------------------------------------------------------------------------------------

        public Settings Snapshot() { lock (cfgGate) return cfg.Copy(); }

        public void Apply(Action<Settings> change)
        {
            lock (cfgGate) { change(cfg); Store.Save(cfg); }
            Sync.RefreshNow();
            UpdateWidget();
        }

        /// <summary>Language or theme changed: everything visible is refreshed in place.</summary>
        public void SetLook(Action<Settings> change)
        {
            lock (cfgGate) { change(cfg); Store.Save(cfg); }
            Loc.Apply(Snapshot().Language);
            Ui.Prepare(Snapshot());
            if (main != null) main.Fill();
            UpdateWidget();
        }

        // ---- updates --------------------------------------------------------------------------------------

        public void SetAutoUpdate(bool on)
        {
            lock (cfgGate) { cfg.AutoUpdate = on; Store.Save(cfg); }
            if (on) updateNow.Set();
        }

        void WatchUpdates()
        {
            Updater.CleanUp(Updater.Exe);
            updateNow.WaitOne(TimeSpan.FromMinutes(1)); // the calendars come first
            while (!stopping)
            {
                try
                {
                    if (Snapshot().AutoUpdate && Updater.Fetch(Updater.Exe, Updater.Current, Updater.Works))
                    {
                        updateReady = true;
                        while (!stopping && Snapshot().AutoUpdate && updateReady) { ui.Post(delegate { TryUpdate(); }, null); updateNow.WaitOne(20000); }
                        updateReady = false;
                    }
                }
                catch (Exception e) { Log.Write("update: " + e.GetType().Name); } // offline, or a folder this user can't write to
                updateNow.WaitOne(TimeSpan.FromHours(6));
            }
        }

        /// <summary>Restarts into the new version, but never under the user's hands or close to a meeting.</summary>
        void TryUpdate()
        {
            if (stopping || !updateReady) return;
            if (main != null || (flyout != null && flyout.Visible) || (menu != null && menu.Visible) || (reminder != null && reminder.Showing)) return;
            Settings s = Snapshot();
            if (!s.AutoUpdate || !Sync.Loaded || Agenda.Near(Upcoming(s, DateTime.UtcNow), DateTime.UtcNow, s.NotifyMinutes)) return;
            updateReady = false;
            if (!Updater.Swap(Updater.Exe)) return;
            RestartWith = Updater.Exe;
            Quit();
        }

        // ---- taskbar --------------------------------------------------------------------------------------

        void WatchTaskbar()
        {
            TaskbarProbe probe = null;
            while (!stopping)
            {
                try
                {
                    if (probe == null) probe = new TaskbarProbe();
                    Slot s;
                    if (probe.TryMeasure(out s)) ui.Post(delegate { Place(s); }, null);
                }
                catch (Exception e)
                {   // Explorer restarting or busy: start over on the next round.
                    Log.Write("taskbar: " + e.GetType().Name);
                    probe = null;
                }
                measure.WaitOne(3000);
            }
        }

        void Place(Slot s)
        {
            if (stopping || (widget.Alive && s.Same(slot))) return;
            slot = s;
            UpdateWidget();
            try { widget.Attach(s); }
            catch (System.ComponentModel.Win32Exception e) { Log.Write("attach: " + e.NativeErrorCode); }
        }

        void OnBroadcast(int msg)
        {
            if (msg == taskbarCreated || msg == Native.WM_DISPLAYCHANGE) measure.Set();
            else if (msg == Native.WM_SETTINGCHANGE && Sync != null)
            {
                measure.Set();
                UpdateWidget();
                if (main != null && string.IsNullOrEmpty(cfg.Theme) && Ui.Dark == Theme.AppsLight) { Ui.Prepare(Snapshot()); main.Fill(); }
            }
        }

        void OnPower(object sender, PowerModeChangedEventArgs e) { if (e.Mode == PowerModes.Resume) { Sync.RefreshNow(); measure.Set(); } }

        // ---- content --------------------------------------------------------------------------------------

        void OnSynced()
        {
            UpdateWidget();
            Announce();
            if (flyout != null && flyout.Visible) flyout.Fill();
            if (main != null) main.Fill();
        }

        void UpdateWidget()
        {
            if (stopping) return;
            DateTime now = DateTime.UtcNow;
            var v = new WidgetView();
            shown = null;
            lock (cfgGate)
            {
                bool one = cfg.Pinned.Length > 0 && cfg.Find(cfg.Pinned) != null;
                if (cfg.Accounts.Count > 0) shown = Agenda.Pick(Agenda.Upcoming(Sync.Meetings(one ? new[] { cfg.Pinned } : cfg.ShownKeys()), now), now);
                if (shown != null)
                {
                    CalendarRef c = cfg.Find(shown.CalKey);
                    v.Title = shown.Title;
                    v.Detail = Agenda.Detail(shown, now, out v.Urgency);
                    v.Dot = Theme.Parse(c == null ? null : c.Color, Color.Gray);
                }
                else if (cfg.Accounts.Count == 0) { v.Title = Loc.T("NextUp"); v.Detail = Loc.T("ClickAdd"); }
                else if (!Sync.Loaded) { v.Title = Loc.T("NextUp"); v.Detail = Loc.T("Loading"); }
                else if (Sync.Errors.Count > 0) { v.Title = Loc.T("Unavailable"); v.Detail = Loc.T("ClickDetails"); }
                else { v.Title = Loc.T("NoMeetings"); v.Detail = Loc.T("InDays"); }
            }
            widget.Update(v, Theme.TaskbarLight, flyout != null && flyout.Visible);
        }

        void Announce()
        {
            if (stopping) return;
            DateTime now = DateTime.UtcNow;
            if (reminder != null) reminder.Tick(now);
            Settings s;
            lock (cfgGate) s = cfg;
            if (s.NotifyMinutes < 0 || !Sync.Loaded || !Reminder.ScreenFree()) return;
            s = Snapshot();
            foreach (Meeting m in announcer.Due(Upcoming(s, now), now, s.NotifyMinutes))
            {
                Ui.Prepare(s);
                if (reminder == null) reminder = new Reminder();
                reminder.Add(m, s.Find(m.CalKey), widget.ScreenBounds, slot.Dpi > 0 ? slot.Dpi : 96);
            }
        }

        void ToggleFlyout()
        {
            bool none;
            lock (cfgGate) none = cfg.Accounts.Count == 0;
            if (none) { OpenMain(); return; }
            if (flyout != null && (flyout.Visible || (DateTime.UtcNow - flyout.HiddenAt).TotalMilliseconds < 250)) { flyout.Dismiss(); return; }
            Ui.Prepare(Snapshot());
            if (flyout == null) { flyout = new Flyout(this); flyout.Hidden += UpdateWidget; }
            flyout.Fill();
            flyout.ShowAbove(widget.ScreenBounds, slot.Dpi > 0 ? slot.Dpi : 96);
            UpdateWidget();
        }

        public List<Meeting> Upcoming(Settings s, DateTime now) { return Agenda.Upcoming(Sync.Meetings(s.ShownKeys()), now); }

        public string UpdatedText() { DateTime ok = Sync.LastOkUtc; return ok == DateTime.MinValue ? "" : Loc.F("Updated", Agenda.Clock(ok.ToLocalTime())); }

        /// <summary>First calendar problem in plain words, or null.</summary>
        public string ErrorText(Settings s)
        {
            Dictionary<string, string> errors = Sync.Errors;
            Account bad = s.Accounts.FirstOrDefault(a => errors.ContainsKey(a.Key));
            if (bad == null) return null;
            string who = bad.Kind == "google" ? bad.Email : bad.Calendars.Select(c => c.Name).FirstOrDefault();
            return who + ": " + Loc.Error(errors[bad.Key]);
        }

        void ShowMenu()
        {
            if (flyout != null) flyout.Dismiss();
            if (menu != null) menu.Dispose();
            Settings s = Snapshot();
            Theme th = Theme.For(s.Theme == "light" || (s.Theme != "dark" && Theme.AppsLight));
            menu = new ContextMenuStrip { ShowImageMargin = false, ShowCheckMargin = false, Renderer = new MenuPainter(th), Font = new Font("Segoe UI", 9f), ForeColor = th.Text };
            if (shown != null && shown.JoinUrl != null) { string j = shown.JoinUrl; menu.Items.Add(Loc.T("Join") + ": " + Short(shown.Title), null, delegate { Links.Open(j); }); }
            menu.Items.Add(Loc.T("OpenCalendar"), null, delegate { Links.Open(Links.Calendar); });
            menu.Items.Add(Loc.T("Refresh"), null, delegate { Sync.RefreshNow(); });
            if (s.Accounts.Count > 0)
            {
                var sub = new ToolStripMenuItem(Loc.T("TaskbarTitle")) { ForeColor = th.Text };
                var dd = (ToolStripDropDownMenu)sub.DropDown;
                dd.ShowImageMargin = false; dd.ShowCheckMargin = true;
                AddPin(sub, th, Loc.T("AllCals"), "", s.Pinned);
                foreach (Account a in s.Accounts) foreach (CalendarRef c in a.Calendars)
                    if (c.Show || Settings.KeyOf(a, c) == s.Pinned) AddPin(sub, th, c.Name, Settings.KeyOf(a, c), s.Pinned);
                menu.Items.Add(sub);
            }
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Loc.T("NavSettings"), null, delegate { OpenMain(); });
            menu.Items.Add(Loc.T("TrayQuit"), null, delegate { Quit(); });
            Native.SetForegroundWindow(listener.Handle); // so that clicking elsewhere closes the menu
            Rectangle r = widget.ScreenBounds;
            menu.Show(new Point(Math.Max(r.Left, Cursor.Position.X), r.Top), ToolStripDropDownDirection.AboveRight);
        }

        void AddPin(ToolStripMenuItem parent, Theme th, string name, string key, string current)
        {
            var i = new ToolStripMenuItem(Short(name)) { Checked = key == current, ForeColor = th.Text };
            i.Click += delegate { Apply(s => s.Pinned = key); };
            parent.DropDownItems.Add(i);
        }

        static string Short(string s) { return (s.Length > 40 ? s.Substring(0, 39) + "…" : s).Replace("&", "&&"); }

        public void OpenMain()
        {
            Ui.Prepare(Snapshot());
            if (main == null)
            {
                main = new MainWindow(this);
                main.Window.Closed += delegate { main = null; };
            }
            if (!main.Window.IsVisible) main.Go("home");
            main.Window.Show();
            if (main.Window.WindowState == System.Windows.WindowState.Minimized) main.Window.WindowState = System.Windows.WindowState.Normal;
            main.Window.Activate();
        }

        public void Quit()
        {
            stopping = true;
            measure.Set();
            SystemEvents.PowerModeChanged -= OnPower;
            clock.Stop();
            Sync.Dispose();
            widget.Dispose();
            ExitThread();
        }

        sealed class MenuPainter : ToolStripProfessionalRenderer
        {
            readonly Theme th;
            public MenuPainter(Theme t) : base(new Colors(t)) { th = t; RoundedEdges = false; }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = th.Text; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                TextRenderer.DrawText(e.Graphics, "✓", e.Item.Font, e.ImageRectangle, th.Accent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            sealed class Colors : ProfessionalColorTable
            {
                readonly Theme t;
                public Colors(Theme th) { t = th; UseSystemColors = false; }
                Color Hi { get { return t.Light ? Color.FromArgb(0xe5, 0xe5, 0xe5) : Color.FromArgb(0x40, 0x40, 0x40); } }
                public override Color ToolStripDropDownBackground { get { return t.Card; } }
                public override Color ImageMarginGradientBegin { get { return t.Card; } }
                public override Color ImageMarginGradientMiddle { get { return t.Card; } }
                public override Color ImageMarginGradientEnd { get { return t.Card; } }
                public override Color MenuBorder { get { return t.Line; } }
                public override Color MenuItemBorder { get { return Hi; } }
                public override Color MenuItemSelected { get { return Hi; } }
                public override Color MenuItemSelectedGradientBegin { get { return Hi; } }
                public override Color MenuItemSelectedGradientEnd { get { return Hi; } }
                public override Color SeparatorDark { get { return t.Line; } }
                public override Color SeparatorLight { get { return t.Line; } }
            }
        }
    }
}
