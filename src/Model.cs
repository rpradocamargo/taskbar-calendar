using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace TaskbarCalendar
{
    sealed class Meeting
    {
        public string Uid = "", Title = "", JoinUrl, WebUrl, CalKey = "";
        public DateTime StartUtc, EndUtc;
    }

    static class Agenda
    {
        public const int SoonMinutes = 10;

        /// <summary>Meetings that have not ended, in order, with the same meeting from two calendars shown once.</summary>
        public static List<Meeting> Upcoming(IEnumerable<Meeting> all, DateTime nowUtc)
        {
            var seen = new HashSet<string>();
            var res = new List<Meeting>();
            foreach (var m in all.Where(x => x.EndUtc > nowUtc).OrderBy(x => x.StartUtc).ThenBy(x => x.EndUtc).ThenBy(x => x.Title, StringComparer.Ordinal))
                if (seen.Add((m.Uid.Length > 0 ? m.Uid : m.Title) + "|" + m.StartUtc.Ticks)) res.Add(m);
            return res;
        }

        /// <summary>The next meeting wins once it is about to start; until then the one in progress stays visible.</summary>
        public static Meeting Pick(List<Meeting> upcoming, DateTime nowUtc)
        {
            Meeting next = upcoming.FirstOrDefault(m => m.StartUtc > nowUtc);
            Meeting current = upcoming.LastOrDefault(m => m.StartUtc <= nowUtc);
            if (current == null) return next;
            return next != null && (next.StartUtc - nowUtc).TotalMinutes <= SoonMinutes ? next : current;
        }

        public static string Clock(DateTime local) { return local.ToString("t", CultureInfo.CurrentCulture); }

        /// <summary>"in 25m", "45m left", or nothing from a day ahead, where the date says enough.</summary>
        public static string Until(Meeting m, DateTime nowUtc)
        {
            double mins = (m.StartUtc - nowUtc).TotalMinutes;
            return mins <= 0 ? Loc.F("Left", Span((m.EndUtc - nowUtc).TotalMinutes))
                : mins < 24 * 60 ? Loc.F("In", Span(mins)) : "";
        }

        public static string Span(double minutes)
        {
            int m = Math.Max(1, (int)Math.Ceiling(minutes));
            string h = Loc.F("Hours", m / 60), r = Loc.F("Minutes", m % 60);
            return m < 60 ? r : m % 60 == 0 ? h : h + " " + r;
        }

        public static string Day(DateTime localDay, DateTime localToday)
        {
            int d = (localDay.Date - localToday.Date).Days;
            return d == 0 ? Loc.T("Today") : d == 1 ? Loc.T("Tomorrow") : localDay.ToString(Loc.T("DayFormat"), Loc.Culture);
        }

        /// <summary>True from shortly before a meeting is announced until it is no longer announced: a restart then could lose or repeat it.</summary>
        public static bool Near(IEnumerable<Meeting> upcoming, DateTime nowUtc, int notifyMinutes)
        {
            return upcoming.Any(m => m.StartUtc <= nowUtc.AddMinutes(Math.Max(0, notifyMinutes) + 2) && m.StartUtc > nowUtc.AddMinutes(-Announcer.LateMinutes));
        }

        const string Gap = "\u2003"; // countdown and start time sit apart, like two columns

        public static string Detail(Meeting m, DateTime nowUtc, out int urgency)
        {
            DateTime start = m.StartUtc.ToLocalTime(), now = nowUtc.ToLocalTime();
            double mins = (m.StartUtc - nowUtc).TotalMinutes;
            urgency = 0;
            if (mins <= 0) { urgency = 2; return Loc.F("Left", Span((m.EndUtc - nowUtc).TotalMinutes)); }
            if (mins <= SoonMinutes) urgency = 1;
            if (start.Date == now.Date || mins < 120) return Loc.F("In", Span(mins)) + Gap + Clock(start);
            return Day(start, now) + " " + Clock(start);
        }
    }

    static class Links
    {
        public const string Donate = "https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6",
                            Project = "https://github.com/rpradocamargo/taskbar-calendar",
                            Calendar = "https://calendar.google.com/calendar/r";

        public static string EventPage(Meeting m)
        {
            return m.WebUrl ?? Calendar + "/day/" + m.StartUtc.ToLocalTime().ToString("yyyy/M/d", CultureInfo.InvariantCulture);
        }

        static readonly Regex Url = new Regex(@"https://[^\s<>""'\\]+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>First video-call link in the given texts. Only known providers over https are accepted.</summary>
        public static string FindJoin(params string[] texts)
        {
            foreach (string t in texts)
            {
                if (string.IsNullOrEmpty(t)) continue;
                foreach (Match m in Url.Matches(t))
                {
                    string u = m.Value.Replace("&amp;", "&").TrimEnd('.', ',', ';', ')', ']', '>');
                    if (IsMeeting(u)) return u;
                }
            }
            return null;
        }

        static bool Host(string host, string domain) { return host == domain || host.EndsWith("." + domain, StringComparison.Ordinal); }

        public static bool IsMeeting(string url)
        {
            Uri u;
            if (!Uri.TryCreate(url, UriKind.Absolute, out u) || u.Scheme != "https" || u.UserInfo.Length > 0 || !u.IsDefaultPort) return false;
            string h = u.Host.ToLowerInvariant(), p = u.AbsolutePath;
            if (h == "meet.google.com") return Regex.IsMatch(p, @"^/([a-z]{3}-[a-z]{4}-[a-z]{3}|lookup/[\w-]+)/?$");
            if (Host(h, "zoom.us")) return Regex.IsMatch(p, @"^/(j|w|my|s|wc)/");
            if (h == "teams.microsoft.com" || h == "teams.live.com") return p.StartsWith("/l/meetup-join/", StringComparison.Ordinal) || p.StartsWith("/meet/", StringComparison.Ordinal);
            if (Host(h, "webex.com")) return p.Length > 1 && !p.EndsWith(".png", StringComparison.Ordinal);
            return false;
        }

        public static bool IsGoogle(string url)
        {
            Uri u;
            return Uri.TryCreate(url, UriKind.Absolute, out u) && u.Scheme == "https" && u.UserInfo.Length == 0 && (u.Host == "www.google.com" || u.Host == "calendar.google.com");
        }

        /// <summary>Opens a web page in the default browser. Anything that is not plain https is refused.</summary>
        public static void Open(string url)
        {
            Uri u;
            if (!Uri.TryCreate(url, UriKind.Absolute, out u) || u.Scheme != "https") return;
            try { using (System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(u.AbsoluteUri) { UseShellExecute = true })) { } }
            catch (Exception e) { Log.Write("open link: " + e.GetType().Name); }
        }
    }
}
