// Renders the app's own windows with invented meetings for the README and the Store. Built and run by shots.ps1.
using System; using System.Drawing; using System.Globalization; using System.IO; using System.Net; using System.Net.Sockets; using System.Reflection; using System.Text; using System.Threading; using System.Windows; using System.Windows.Media.Imaging; using System.Windows.Threading;
using TaskbarCalendar;

static class Shots
{
    const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    static T Get<T>(object o, string f) { return (T)o.GetType().GetField(f, Any).GetValue(o); }
    static void Set(object o, string f, object v) { o.GetType().GetField(f, Any).SetValue(o, v); }
    static string Z(DateTime d) { return d.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'"); }
    static string Ev(string t, DateTime a, int min, string link) { return "BEGIN:VEVENT\r\nUID:" + t + "\r\nSUMMARY:" + t + "\r\nDTSTART:" + Z(a) + "\r\nDTEND:" + Z(a.AddMinutes(min)) + "\r\nDESCRIPTION:" + link + "\r\nEND:VEVENT\r\n"; }
    static void Settle() { for (int i = 0; i < 15; i++) { Thread.Sleep(25); Dispatcher.CurrentDispatcher.Invoke(new Action(delegate { }), DispatcherPriority.ApplicationIdle); } }

    static void Save(Window w, string file)
    {
        Settle();
        var r = (FrameworkElement)w.Content;
        var b = new RenderTargetBitmap((int)Math.Ceiling(2 * (r.ActualWidth + r.Margin.Left + r.Margin.Right)), (int)Math.Ceiling(2 * (r.ActualHeight + r.Margin.Top + r.Margin.Bottom)), 192, 192, System.Windows.Media.PixelFormats.Pbgra32);
        b.Render(r);
        var e = new PngBitmapEncoder();
        e.Frames.Add(BitmapFrame.Create(b));
        using (FileStream f = File.Create(file)) e.Save(f);
    }

    static void SaveWidget(WidgetView v, string file)
    {
        var w = new Widget();
        var slot = new Slot { Dpi = 192 };
        Set(w, "slot", slot); Set(w, "view", v);
        Set(w, "title", new Font("Segoe UI", 24, GraphicsUnit.Pixel)); Set(w, "detail", new Font("Segoe UI", 24, GraphicsUnit.Pixel));
        using (var bmp = new Bitmap(600, 80, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
        using (var fmt = new StringFormat(StringFormat.GenericTypographic) { Trimming = StringTrimming.EllipsisCharacter })
        {
            fmt.FormatFlags |= StringFormatFlags.NoWrap;
            using (Graphics g = Graphics.FromImage(bmp)) typeof(Widget).GetMethod("Paint", Any).Invoke(w, new object[] { g, 600, 80, 40, 20, fmt });
            bmp.Save(file);
        }
    }

    // args: output folder, language, then the 8 demo texts
    [STAThread]
    static int Main(string[] a)
    {
        string dir = a[0];
        Directory.CreateDirectory(dir);
        Store.Dir = Path.Combine(dir, "profile");
        if (Directory.Exists(Store.Dir)) Directory.Delete(Store.Dir, true);
        Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(a[1] == "zh-Hans" ? "zh-CN" : a[1] == "en" ? "en-GB" : a[1]);
        DateTime now = DateTime.Now, soon = now.Date.AddMinutes(Math.Ceiling((now.TimeOfDay.TotalMinutes + 1) / 5) * 5), t0 = soon.AddMinutes(20), d1 = now.Date.AddDays(1), d2 = now.Date.AddDays(2);
        string work = Ev(a[2], t0, 45, "https://meet.google.com/abc-defg-hij") + Ev(a[3], d1.AddHours(9), 30, "https://zoom.us/j/1") + Ev(a[4], d1.AddHours(14), 60, "https://teams.microsoft.com/l/meetup-join/1") + Ev(a[6], d2.AddHours(11), 30, "");
        string home = Ev(a[5], d1.AddHours(17), 60, "") + Ev(a[7], d2.AddHours(18), 60, "");

        Http.AllowHttpForTests = true;
        var srv = new TcpListener(IPAddress.Loopback, 0);
        srv.Start();
        new Thread(delegate()
        {
            while (true) using (TcpClient c = srv.AcceptTcpClient())
            {
                NetworkStream s = c.GetStream();
                var buf = new byte[4096];
                string q = Encoding.ASCII.GetString(buf, 0, s.Read(buf, 0, 4096));
                byte[] body = Encoding.UTF8.GetBytes("BEGIN:VCALENDAR\r\n" + (q.Contains("/work") ? work : home) + "END:VCALENDAR\r\n");
                byte[] head = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nConnection: close\r\nContent-Length: " + body.Length + "\r\n\r\n");
                s.Write(head, 0, head.Length); s.Write(body, 0, body.Length);
            }
        }) { IsBackground = true }.Start();

        var st = new Settings { Language = a[1], Theme = "dark" };
        foreach (string k in new[] { "work", "home" })
        {
            var acc = new Account { Key = k, Kind = "ics", Email = "", Secret = Store.Protect("http://127.0.0.1:" + ((IPEndPoint)srv.LocalEndpoint).Port + "/" + k) };
            acc.Calendars.Add(new CalendarRef { Id = "feed", Show = true, Name = k == "work" ? a[8] : a[9], Color = k == "work" ? "#33b679" : "#4285f4" });
            st.Accounts.Add(acc);
        }
        Store.Save(st);

        int code = 1;
        Updater.Available = Environment.GetEnvironmentVariable("GITHUB_VERSION") != null; // that one has a setting for updates
        var app = new App();
        Set(app, "stopping", true); // stays off the real taskbar
        Ui.Animate = false;
        var t = new System.Windows.Forms.Timer { Interval = 2500 };
        t.Tick += delegate
        {
            t.Stop();
            try
            {
                Ui.Prepare(app.Snapshot());
                var m = new MainWindow(app);
                Set(app, "main", m);
                m.Window.ShowActivated = false; m.Window.ShowInTaskbar = false; m.Window.WindowStartupLocation = WindowStartupLocation.Manual; m.Window.Left = -9000;
                m.Go("home"); m.Window.Show();
                var f = new Flyout(app);
                f.Window.ShowActivated = false; f.Window.Left = -9000; f.Fill(); f.Window.Show();
                foreach (string th in new[] { "dark", "light" })
                {
                    app.SetLook(s => s.Theme = th);
                    f.Fill();
                    Save(m.Window, Path.Combine(dir, "window-" + th + ".png"));
                    Save(f.Window, Path.Combine(dir, "flyout-" + th + ".png"));
                }
                app.SetLook(s => s.Theme = "dark");
                var r = new Reminder();
                var near = new Meeting { Title = a[2], JoinUrl = "https://meet.google.com/abc-defg-hij", StartUtc = soon.ToUniversalTime(), EndUtc = soon.AddMinutes(45).ToUniversalTime() };
                r.Add(near, st.Find("work|feed"), new Rectangle(-9000, 0, 100, 40), 96);
                Save(Get<Window>(r, "window"), Path.Combine(dir, "reminder.png"));
                foreach (DateTime s0 in new[] { t0, soon })
                {
                    var v = new WidgetView { Title = a[2], Dot = Theme.Parse("#33b679", Color.Gray) };
                    v.Detail = Agenda.Detail(new Meeting { StartUtc = s0.ToUniversalTime(), EndUtc = s0.AddMinutes(45).ToUniversalTime() }, DateTime.UtcNow, out v.Urgency);
                    SaveWidget(v, Path.Combine(dir, s0 == t0 ? "widget.png" : "widget-soon.png"));
                }
                code = 0;
            }
            catch (Exception e) { Console.WriteLine(e); }
            app.Quit();
        };
        t.Start();
        System.Windows.Forms.Application.Run(app);
        Directory.Delete(Store.Dir, true);
        return code;
    }
}
