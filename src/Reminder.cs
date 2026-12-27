using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace TaskbarCalendar
{
    /// <summary>Decides which meetings to announce. Each one is announced once; a moved meeting counts as new.</summary>
    sealed class Announcer
    {
        public const int LateMinutes = 5; // still worth saying when the PC was asleep or full screen at the right moment
        readonly HashSet<string> done = new HashSet<string>();

        static string Key(Meeting m) { return (m.Uid.Length > 0 ? m.Uid : m.Title) + "|" + m.StartUtc.Ticks; }

        public List<Meeting> Due(IEnumerable<Meeting> upcoming, DateTime nowUtc, int minutes)
        {
            if (minutes < 0) return new List<Meeting>();
            return upcoming.Where(m => m.StartUtc <= nowUtc.AddMinutes(minutes) && m.StartUtc > nowUtc.AddMinutes(-LateMinutes) && done.Add(Key(m))).ToList();
        }
    }

    /// <summary>Small cards above the taskbar. They never take the keyboard focus and stay until answered or the meeting is well under way.</summary>
    sealed class Reminder
    {
        sealed class Card { public Meeting M; public TextBlock When; public Border View; }

        readonly Window window;
        readonly StackPanel host;
        readonly List<Card> cards = new List<Card>();
        System.Drawing.Rectangle anchor;
        double scale = 1;

        public Reminder()
        {
            window = Ui.Load("Reminder.xaml");
            host = (StackPanel)window.FindName("Cards");
            window.SourceInitialized += delegate
            {
                IntPtr h = new WindowInteropHelper(window).Handle;
                Native.SetWindowLong(h, -20, Native.GetWindowLong(h, -20) | Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW);
            };
            window.Closing += delegate(object o, System.ComponentModel.CancelEventArgs e) { e.Cancel = true; };
            window.SizeChanged += delegate { Place(); };
        }

        public bool Showing { get { return cards.Count > 0; } }

        /// <summary>False while a game, a film or a presentation fills the screen.</summary>
        public static bool ScreenFree()
        {
            int s;
            return Native.SHQueryUserNotificationState(out s) != 0 || (s != 2 && s != 3 && s != 4);
        }

        public void Add(Meeting m, CalendarRef c, System.Drawing.Rectangle widget, int dpi)
        {
            anchor = widget;
            scale = dpi / 96.0;
            var card = new Card { M = m, When = new TextBlock { FontSize = 13, FontWeight = FontWeights.SemiBold } };
            Ui.Use(card.When, TextBlock.ForegroundProperty, "Accent");
            var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            text.Children.Add(card.When);
            text.Children.Add(new TextBlock { Text = m.Title, FontSize = 15, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, MaxHeight = 42, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 2, 0, 2) });
            TextBlock sub = Ui.Text(Agenda.Clock(m.StartUtc.ToLocalTime()) + " – " + Agenda.Clock(m.EndUtc.ToLocalTime()), "Caption");
            text.Children.Add(sub);

            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.Children.Add(Ui.Dot(c));
            Grid.SetColumn(text, 1);
            g.Children.Add(text);
            if (m.JoinUrl != null)
            {
                Button j = Ui.Button(Loc.T("Join"), "PrimaryButton", delegate { Remove(card); Links.Open(m.JoinUrl); });
                j.Margin = new Thickness(12, 0, 0, 0);
                Grid.SetColumn(j, 2);
                g.Children.Add(j);
            }
            Button x = Ui.Button("\uE711", "IconButton", delegate { Remove(card); });
            x.FontSize = 12;
            x.Margin = new Thickness(6, 0, -8, 0);
            x.ToolTip = Loc.T("Dismiss");
            System.Windows.Automation.AutomationProperties.SetName(x, Loc.T("Dismiss"));
            Grid.SetColumn(x, 3);
            g.Children.Add(x);

            card.View = new Border { Child = g, ToolTip = c == null ? null : c.Name, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Padding = new Thickness(16, 12, 16, 12), Margin = new Thickness(12, 12, 12, 0), Cursor = Cursors.Hand };
            card.View.Effect = new DropShadowEffect { BlurRadius = 20, ShadowDepth = 4, Direction = 270, Opacity = 0.35, Color = Colors.Black };
            Ui.Use(card.View, Border.BackgroundProperty, "Popup");
            Ui.Use(card.View, Border.BorderBrushProperty, "PopupStroke");
            card.View.MouseLeftButtonUp += delegate(object o, MouseButtonEventArgs e) { if (!e.Handled) { Remove(card); Links.Open(Links.EventPage(m)); } };
            cards.Add(card);
            host.Children.Add(card.View);
            Tick(DateTime.UtcNow);
            if (!window.IsVisible)
            {
                window.Show();
                Place();
                Ui.FadeIn(host, (TranslateTransform)window.FindName("SlideIn"), 14);
            }
        }

        /// <summary>Keeps the countdown right and takes away cards nobody needs any more.</summary>
        public void Tick(DateTime nowUtc)
        {
            foreach (Card c in cards.ToList())
                if (nowUtc > c.M.StartUtc.AddMinutes(Announcer.LateMinutes) || nowUtc > c.M.EndUtc) Remove(c);
                else c.When.Text = c.M.StartUtc <= nowUtc ? Loc.T("Now") : Loc.F("In", Agenda.Span((c.M.StartUtc - nowUtc).TotalMinutes));
        }

        void Remove(Card c)
        {
            cards.Remove(c);
            host.Children.Remove(c.View);
            if (cards.Count == 0) window.Hide();
        }

        void Place()
        {
            System.Drawing.Rectangle wa = System.Windows.Forms.Screen.FromRectangle(anchor).WorkingArea;
            window.Left = Math.Max(wa.Left, Math.Min(anchor.Left - 12 * scale, wa.Right - window.Width * scale)) / scale;
            window.Top = wa.Bottom / scale - window.ActualHeight;
        }
    }
}
