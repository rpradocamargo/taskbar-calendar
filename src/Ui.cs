using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TaskbarCalendar
{
    /// <summary>
    /// WPF side of the app: resources, theme and shared pieces. Nothing here loads until a window is opened,
    /// so the taskbar widget alone stays small.
    /// </summary>
    static class Ui
    {
        static System.Windows.Application app;
        public static bool Dark { get; private set; }
        public static bool Animate = true;

        static Stream Res(string name) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(name); }
        static T Xaml<T>(string name) { using (Stream s = Res(name)) return (T)XamlReader.Load(s); }

        public static void Prepare(Settings s)
        {
            if (app == null)
            {
                app = new System.Windows.Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly; // small, still windows: saves the memory of a GPU device
                app.DispatcherUnhandledException += delegate(object o, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) { Log.Write("ui: " + e.Exception); e.Handled = true; };
                for (int i = 0; i < 2; i++) app.Resources.MergedDictionaries.Add(new ResourceDictionary());
                SetTheme(s);
                SetLanguage();
                app.Resources.MergedDictionaries.Add(Xaml<ResourceDictionary>("Theme.xaml"));
            }
            else { SetTheme(s); SetLanguage(); }
        }

        static void SetTheme(Settings s)
        {
            Dark = s.Theme == "dark" || (s.Theme != "light" && !Theme.AppsLight);
            app.Resources.MergedDictionaries[0] = Xaml<ResourceDictionary>(Dark ? "Dark.xaml" : "Light.xaml");
            foreach (Window w in app.Windows) Frame(w);
        }

        static void SetLanguage()
        {
            var d = new ResourceDictionary();
            foreach (string k in Loc.Keys) d["L." + k] = Loc.T(k);
            app.Resources.MergedDictionaries[1] = d;
        }

        /// <summary>Builds a window from its XAML. Text boxes need the interop call because the app's loop is WinForms.</summary>
        public static Window Load(string name)
        {
            var w = Xaml<Window>(name);
            System.Windows.Forms.Integration.ElementHost.EnableModelessKeyboardInterop(w);
            w.SourceInitialized += delegate { Frame(w); };
            w.Icon = Image("icon.ico");
            var logo = w.FindName("Logo") as System.Windows.Controls.Image;
            if (logo != null) logo.Source = Image("logo.png");
            return w;
        }

        static void Frame(Window w)
        {
            IntPtr h = new WindowInteropHelper(w).Handle;
            if (h == IntPtr.Zero || w.AllowsTransparency) return;
            int dark = Dark ? 1 : 0, round = 2;
            Native.DwmSetWindowAttribute(h, 20, ref dark, 4);
            Native.DwmSetWindowAttribute(h, 33, ref round, 4);
        }

        static BitmapSource Image(string name)
        {
            using (Stream s = Res(name))
            {
                BitmapFrame f = BitmapDecoder.Create(s, BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames.OrderByDescending(x => x.PixelWidth).First();
                f.Freeze();
                return f;
            }
        }

        public static void Use(FrameworkElement e, DependencyProperty p, string key) { e.SetResourceReference(p, key); }
        public static Brush Brush(string hex)
        {
            System.Drawing.Color c = Theme.Parse(hex, System.Drawing.Color.Gray);
            var b = new SolidColorBrush(Color.FromRgb(c.R, c.G, c.B));
            b.Freeze();
            return b;
        }

        public static TextBlock Text(string s, string style)
        {
            var t = new TextBlock { Text = s, TextTrimming = TextTrimming.CharacterEllipsis };
            Use(t, FrameworkElement.StyleProperty, style);
            t.TextWrapping = TextWrapping.NoWrap;
            return t;
        }

        public static Button Button(string s, string style, Action click)
        {
            var b = new Button { Content = s, VerticalAlignment = VerticalAlignment.Center };
            Use(b, FrameworkElement.StyleProperty, style);
            b.Click += delegate { click(); };
            return b;
        }

        public static void FadeIn(UIElement e, TranslateTransform t, double from)
        {
            if (!Animate || !SystemParameters.ClientAreaAnimation) return;
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            e.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
            t.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(from, 0, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });
        }

        public static string When(Meeting m, DateTime nowUtc)
        {
            DateTime a = m.StartUtc.ToLocalTime(), b = m.EndUtc.ToLocalTime();
            return Agenda.Day(a, nowUtc.ToLocalTime()) + " " + Agenda.Clock(a) + " – " + Agenda.Clock(b);
        }

        /// <summary>Meetings grouped by day. Clicking a row opens the event; Join appears only when there is a call link.</summary>
        public static void FillMeetings(Panel host, IEnumerable<Meeting> list, Func<string, CalendarRef> cal, DateTime nowUtc, double pad)
        {
            host.Children.Clear();
            DateTime today = nowUtc.ToLocalTime().Date, last = DateTime.MinValue;
            foreach (Meeting m in list)
            {
                DateTime day = m.StartUtc.ToLocalTime().Date;
                if (day < today) day = today;
                if (day != last)
                {
                    TextBlock h = Text(Agenda.Day(day, today), "BodyStrong");
                    h.FontSize = 13; h.FontWeight = FontWeights.SemiBold; h.Margin = new Thickness(pad, last == DateTime.MinValue ? 4 : 12, pad, 4);
                    host.Children.Add(h);
                    last = day;
                }
                host.Children.Add(Row(m, cal(m.CalKey), nowUtc, pad));
            }
        }

        /// <summary>The calendar's color, level with the first line of text.</summary>
        public static System.Windows.Shapes.Ellipse Dot(CalendarRef c)
        {
            return new System.Windows.Shapes.Ellipse { Width = 8, Height = 8, Fill = Brush(c == null ? null : c.Color), VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 6, 10, 0) };
        }

        static FrameworkElement Row(Meeting m, CalendarRef c, DateTime nowUtc, double pad)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.Children.Add(Dot(c));
            var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            text.Children.Add(Text(m.Title, "BodyStrong"));
            DateTime a = m.StartUtc.ToLocalTime(), b = m.EndUtc.ToLocalTime();
            var when = new StackPanel { Orientation = Orientation.Horizontal };
            if (m.StartUtc <= nowUtc)
            {
                TextBlock live = Text(Loc.T("Now"), "Caption");
                live.Margin = new Thickness(0, 0, 8, 0);
                Use(live, TextBlock.ForegroundProperty, "Accent");
                when.Children.Add(live);
            }
            when.Children.Add(Text(Agenda.Clock(a) + " – " + Agenda.Clock(b), "Caption"));
            text.Children.Add(when);
            Grid.SetColumn(text, 1);
            g.Children.Add(text);
            if (m.JoinUrl != null)
            {
                string join = m.JoinUrl;
                Button j = Button("\uE714", "IconButton", delegate { Links.Open(join); });
                j.ToolTip = Loc.T("Join");
                System.Windows.Automation.AutomationProperties.SetName(j, Loc.T("Join"));
                j.Margin = new Thickness(8, 0, 0, 0);
                Grid.SetColumn(j, 2);
                g.Children.Add(j);
            }
            TextBlock open = Text("\uE76C", "Icon");
            open.FontSize = 10; open.Margin = new Thickness(8, 0, 0, 0); open.VerticalAlignment = VerticalAlignment.Center;
            Use(open, TextBlock.ForegroundProperty, "Muted");
            Grid.SetColumn(open, 3);
            g.Children.Add(open);
            var row = new Border { Child = g, ToolTip = c == null ? null : c.Name, CornerRadius = new CornerRadius(4), Background = Brushes.Transparent, Cursor = Cursors.Hand, Margin = new Thickness(pad - 8, 0, pad - 8, 0), Padding = new Thickness(8, 6, 8, 6) };
            row.MouseEnter += delegate { Use(row, Border.BackgroundProperty, "SubtleSelected"); };
            row.MouseLeave += delegate { row.Background = Brushes.Transparent; };
            string web = Links.EventPage(m);
            row.MouseLeftButtonUp += delegate(object o, MouseButtonEventArgs e) { if (!e.Handled) Links.Open(web); };
            return row;
        }
    }
}
