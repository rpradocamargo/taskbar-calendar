using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace TaskbarCalendar
{
    /// <summary>The panel above the taskbar: the next meeting on top, the others below. The layout is ui/Flyout.xaml.</summary>
    sealed class Flyout
    {
        readonly App app;
        public readonly Window Window;
        Meeting next;

        public bool Visible { get { return Window.IsVisible; } }
        public DateTime HiddenAt { get; private set; }
        public event Action Hidden;

        public Flyout(App owner)
        {
            app = owner;
            Window = Ui.Load("Flyout.xaml");
            Window.Deactivated += delegate { Dismiss(); };
            Window.KeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Escape) Dismiss(); };
            Window.Closing += delegate(object o, System.ComponentModel.CancelEventArgs e) { e.Cancel = true; Dismiss(); };
            Click("GearBtn", delegate { Dismiss(); app.OpenMain(); });
            Click("CalendarBtn", delegate { Dismiss(); Links.Open(Links.Calendar); });
            Click("RefreshBtn", delegate { app.Sync.RefreshNow(); });
            Click("JoinBtn", delegate { Meeting m = next; Dismiss(); if (m != null && m.JoinUrl != null) Links.Open(m.JoinUrl); });
            F<Border>("Hero").MouseLeftButtonUp += delegate(object o, MouseButtonEventArgs e) { Meeting m = next; if (!e.Handled && m != null) { Dismiss(); Links.Open(Links.EventPage(m)); } };
        }

        T F<T>(string name) where T : class { return (T)Window.FindName(name); }
        void Click(string name, Action a) { F<Button>(name).Click += delegate { a(); }; }
        static Visibility On(bool on) { return on ? Visibility.Visible : Visibility.Collapsed; }

        public void Fill()
        {
            Settings s = app.Snapshot();
            DateTime now = DateTime.UtcNow;
            List<Meeting> list = app.Upcoming(s, now);
            next = Agenda.Pick(list, now);
            F<Button>("RefreshBtn").ToolTip = (Loc.T("Refresh") + "\n" + app.UpdatedText()).TrimEnd();
            if (next != null)
            {
                CalendarRef c = s.Find(next.CalKey);
                F<TextBlock>("HeroIn").Text = Agenda.Until(next, now);
                F<TextBlock>("HeroTitle").Text = next.Title;
                F<TextBlock>("HeroWhen").Text = Ui.When(next, now);
                Ui.Use(F<TextBlock>("HeroIn"), TextBlock.ForegroundProperty, (next.StartUtc - now).TotalMinutes <= Agenda.SoonMinutes ? "Accent" : "TextDim");
                F<System.Windows.Shapes.Ellipse>("HeroDot").Fill = Ui.Brush(c == null ? null : c.Color);
                F<Border>("Hero").ToolTip = c == null ? null : c.Name;
            }
            else
            {
                F<Border>("Hero").ToolTip = null;
                F<TextBlock>("HeroTitle").Text = Loc.T(app.Sync.Loaded ? "NoMeetings" : "Loading");
                F<TextBlock>("HeroWhen").Text = app.Sync.Loaded ? Loc.T("InDays") : "";
            }
            F<UIElement>("HeroDot").Visibility = On(next != null);
            F<TextBlock>("HeroIn").Visibility = On(next != null && F<TextBlock>("HeroIn").Text.Length > 0);
            F<Border>("Hero").Cursor = next != null ? Cursors.Hand : null;
            F<Button>("JoinBtn").Visibility = On(next != null && next.JoinUrl != null);
            string err = app.ErrorText(s);
            F<TextBlock>("ErrorText").Text = err ?? "";
            F<TextBlock>("ErrorText").Visibility = On(err != null);
            Ui.FillMeetings(F<StackPanel>("MeetingList"), list.Where(m => m != next).Take(40), s.Find, now, 20);
        }

        /// <param name="anchor">Widget bounds in screen pixels.</param>
        public void ShowAbove(System.Drawing.Rectangle anchor, int dpi)
        {
            double k = dpi / 96.0;
            System.Drawing.Rectangle wa = System.Windows.Forms.Screen.FromRectangle(anchor).WorkingArea;
            Window.Left = Math.Max(wa.Left, Math.Min(anchor.Left - 12 * k, wa.Right - Window.Width * k)) / k;
            Window.Top = wa.Bottom / k - 500;
            Window.Show();
            Window.UpdateLayout();
            Window.Top = wa.Bottom / k - Window.ActualHeight;
            Window.Activate();
            Ui.FadeIn((UIElement)Window.Content, F<TranslateTransform>("SlideIn"), 14);
        }

        public void Dismiss()
        {
            if (!Window.IsVisible) return;
            HiddenAt = DateTime.UtcNow;
            Window.Hide();
            if (Hidden != null) Hidden();
        }
    }
}
