using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace BetterMeetingNotifications
{
    /// <summary>A date/time exactly as written in the feed: wall time plus zone.</summary>
    struct IcsTime
    {
        public DateTime Wall; public TimeZoneInfo Zone; public bool DateOnly;
        public DateTime Utc { get { return ToUtc(Wall, Zone); } }

        public static DateTime ToUtc(DateTime wall, TimeZoneInfo z)
        {
            wall = DateTime.SpecifyKind(wall, DateTimeKind.Unspecified);
            // Clock-change gap: use the offset before it. Repeated hour: the first occurrence (RFC 5545 3.3.5).
            TimeSpan off = z.IsInvalidTime(wall) ? z.GetUtcOffset(wall.AddHours(-3))
                         : z.IsAmbiguousTime(wall) ? z.GetAmbiguousTimeOffsets(wall).Max() : z.GetUtcOffset(wall);
            return DateTime.SpecifyKind(wall - off, DateTimeKind.Utc);
        }
    }

    sealed class IcsCalendar { public string Name = ""; public List<Meeting> Meetings = new List<Meeting>(); }

    static class Ics
    {
        sealed class Prop { public string Name, Value; public Dictionary<string, string> Args = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); }

        sealed class Ev
        {
            public string Uid = "", Summary = "", Location = "", Description = "", Conference = "", Url = "", Status = "", Rule, Duration;
            public IcsTime? Start, End, RecurrenceId;
            public List<IcsTime> ExDates = new List<IcsTime>(), RDates = new List<IcsTime>();
            public bool Declined;
        }

        /// <summary>Reads a feed and returns the timed meetings overlapping [fromUtc, toUtc). All-day, cancelled and declined events are left out.</summary>
        public static IcsCalendar Parse(TextReader reader, string selfEmail, DateTime fromUtc, DateTime toUtc)
        {
            var cal = new IcsCalendar();
            var keep = new List<Ev>();
            var overridden = new Dictionary<string, HashSet<DateTime>>();
            TimeZoneInfo floating = TimeZoneInfo.Local;
            Ev ev = null;
            int nested = 0;
            bool sawCalendar = false;

            foreach (string line in Unfold(reader))
            {
                Prop p = Split(line);
                if (p == null) continue;
                if (p.Name == "BEGIN")
                {
                    if (p.Value == "VCALENDAR") sawCalendar = true;
                    else if (ev != null) nested++;
                    else if (p.Value == "VEVENT") ev = new Ev();
                    continue;
                }
                if (p.Name == "END")
                {
                    if (nested > 0) nested--;
                    else if (p.Value == "VEVENT" && ev != null)
                    {
                        if (ev.RecurrenceId != null)
                        {
                            HashSet<DateTime> set;
                            if (!overridden.TryGetValue(ev.Uid, out set)) overridden[ev.Uid] = set = new HashSet<DateTime>();
                            set.Add(ev.RecurrenceId.Value.Utc);
                        }
                        // Years of history are dropped here, so memory stays small on big calendars.
                        if (ev.Start != null && !ev.Start.Value.DateOnly && !ev.Declined && ev.Status != "CANCELLED"
                            && (ev.Rule != null || ev.RDates.Count > 0 || Overlaps(ev.Start.Value.Utc, Length(ev), fromUtc, toUtc)))
                            keep.Add(ev);
                        ev = null;
                    }
                    continue;
                }
                if (ev == null)
                {
                    if (p.Name == "X-WR-CALNAME") cal.Name = Text(p.Value);
                    else if (p.Name == "X-WR-TIMEZONE") floating = Zones.Find(p.Value) ?? floating;
                    continue;
                }
                if (nested > 0) continue;
                switch (p.Name)
                {
                    case "UID": ev.Uid = p.Value; break;
                    case "SUMMARY": ev.Summary = Text(p.Value); break;
                    case "LOCATION": ev.Location = Text(p.Value); break;
                    case "DESCRIPTION": ev.Description = Text(p.Value); break;
                    case "URL": ev.Url = p.Value; break;
                    case "X-GOOGLE-CONFERENCE":
                    case "X-MICROSOFT-SKYPETEAMSMEETINGURL": ev.Conference = p.Value; break;
                    case "STATUS": ev.Status = p.Value.ToUpperInvariant(); break;
                    case "RRULE": ev.Rule = p.Value; break;
                    case "DURATION": ev.Duration = p.Value; break;
                    case "DTSTART": ev.Start = Time(p, p.Value, floating); break;
                    case "DTEND": ev.End = Time(p, p.Value, floating); break;
                    case "RECURRENCE-ID": ev.RecurrenceId = Time(p, p.Value, floating); break;
                    case "EXDATE": foreach (string v in p.Value.Split(',')) Add(ev.ExDates, Time(p, v, floating)); break;
                    case "RDATE": foreach (string v in p.Value.Split(',')) Add(ev.RDates, Time(p, v.Split('/')[0], floating)); break;
                    case "ATTENDEE":
                        string stat;
                        if (!string.IsNullOrEmpty(selfEmail) && p.Args.TryGetValue("PARTSTAT", out stat) && stat == "DECLINED"
                            && p.Value.EndsWith(":" + selfEmail, StringComparison.OrdinalIgnoreCase)) ev.Declined = true;
                        break;
                }
            }
            if (!sawCalendar) throw new InvalidDataException("ErrNotCal");

            foreach (Ev e in keep)
            {
                TimeSpan len = Length(e);
                if (len <= TimeSpan.Zero) continue; // zero-length markers are not meetings
                HashSet<DateTime> skip = null;
                if (e.RecurrenceId == null) overridden.TryGetValue(e.Uid, out skip);
                foreach (DateTime s in Occurrences(e, fromUtc - len, toUtc))
                {
                    if (!Overlaps(s, len, fromUtc, toUtc) || (skip != null && skip.Contains(s))) continue;
                    cal.Meetings.Add(new Meeting
                    {
                        Uid = e.Uid,
                        Title = e.Summary.Trim().Length > 0 ? e.Summary.Trim() : Loc.T("NoTitle"),
                        StartUtc = s,
                        EndUtc = s + len,
                        JoinUrl = Links.FindJoin(e.Conference, e.Location, e.Url, e.Description)
                    });
                }
            }
            return cal;
        }

        static void Add(List<IcsTime> l, IcsTime? t) { if (t != null) l.Add(t.Value); }
        static bool Overlaps(DateTime s, TimeSpan len, DateTime from, DateTime to) { return s < to && s + len > from; }

        static TimeSpan Length(Ev e)
        {
            if (e.End != null) return e.End.Value.Utc - e.Start.Value.Utc;
            if (e.Duration != null)
            {
                string d = e.Duration.TrimStart('+');
                try { return d.EndsWith("W") ? TimeSpan.FromDays(7 * int.Parse(d.Trim('P', 'W'), CultureInfo.InvariantCulture)) : System.Xml.XmlConvert.ToTimeSpan(d); }
                catch (FormatException) { }
                catch (OverflowException) { }
            }
            return TimeSpan.Zero;
        }

        static IEnumerable<DateTime> Occurrences(Ev e, DateTime fromUtc, DateTime toUtc)
        {
            IcsTime st = e.Start.Value;
            if (e.Rule == null && e.RDates.Count == 0) return new[] { st.Utc };
            var set = new SortedSet<DateTime>();
            if (e.Rule == null) set.Add(st.Utc);
            else
                foreach (DateTime wall in Recurrence.Expand(e.Rule, st, ToWall(toUtc, st.Zone).AddDays(1)))
                {
                    DateTime u = IcsTime.ToUtc(wall, st.Zone);
                    if (u >= toUtc) break;
                    if (u > fromUtc) set.Add(u);
                }
            foreach (IcsTime r in e.RDates) if (!r.DateOnly) set.Add(r.Utc);
            foreach (IcsTime x in e.ExDates)
            {
                if (x.DateOnly) { DateTime d = x.Wall.Date; set.RemoveWhere(u => ToWall(u, st.Zone).Date == d); }
                else set.Remove(x.Utc);
            }
            return set;
        }

        static DateTime ToWall(DateTime utc, TimeZoneInfo z) { return TimeZoneInfo.ConvertTimeFromUtc(utc, z); }

        static IEnumerable<string> Unfold(TextReader r)
        {
            StringBuilder cur = null;
            string l;
            while ((l = r.ReadLine()) != null)
            {
                if (l.Length > 0 && (l[0] == ' ' || l[0] == '\t')) { if (cur != null && cur.Length < 200000) cur.Append(l, 1, l.Length - 1); continue; }
                if (cur != null) yield return cur.ToString();
                cur = new StringBuilder(l);
            }
            if (cur != null) yield return cur.ToString();
        }

        static Prop Split(string line)
        {
            bool quoted = false;
            int colon = -1;
            var cuts = new List<int>();
            for (int i = 0; i < line.Length && colon < 0; i++)
            {
                char c = line[i];
                if (c == '"') quoted = !quoted;
                else if (quoted) continue;
                else if (c == ';') cuts.Add(i);
                else if (c == ':') colon = i;
            }
            if (colon < 1) return null;
            cuts.Add(colon);
            var p = new Prop { Name = line.Substring(0, cuts[0]).ToUpperInvariant(), Value = line.Substring(colon + 1) };
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                string a = line.Substring(cuts[i] + 1, cuts[i + 1] - cuts[i] - 1);
                int eq = a.IndexOf('=');
                if (eq > 0) p.Args[a.Substring(0, eq)] = a.Substring(eq + 1).Trim('"');
            }
            return p;
        }

        static string Text(string v)
        {
            if (v.IndexOf('\\') < 0) return v;
            var sb = new StringBuilder(v.Length);
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] == '\\' && i + 1 < v.Length) { char n = v[++i]; sb.Append(n == 'n' || n == 'N' ? '\n' : n); }
                else sb.Append(v[i]);
            }
            return sb.ToString();
        }

        static IcsTime? Time(Prop p, string v, TimeZoneInfo floating)
        {
            DateTime d;
            v = v.Trim();
            if (DateTime.TryParseExact(v, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                return new IcsTime { Wall = d, Zone = floating, DateOnly = true };
            bool z = v.EndsWith("Z");
            if (!DateTime.TryParseExact(z ? v.Substring(0, v.Length - 1) : v, "yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return null;
            // Far-away years are junk data and would overflow zone arithmetic.
            if (d.Year < 1900 || d.Year > 9000) return null;
            string id;
            TimeZoneInfo zone = z ? TimeZoneInfo.Utc : p.Args.TryGetValue("TZID", out id) ? Zones.Find(id) ?? floating : floating;
            return new IcsTime { Wall = d, Zone = zone };
        }
    }

    static class Zones
    {
        static readonly Dictionary<string, TimeZoneInfo> cache = new Dictionary<string, TimeZoneInfo>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Accepts IANA names (through the ICU library in Windows) and Windows names. Null when unknown.</summary>
        public static TimeZoneInfo Find(string id)
        {
            lock (cache)
            {
                TimeZoneInfo z;
                if (cache.TryGetValue(id, out z)) return z;
                z = Try(id) ?? Try(FromIana(id));
                if (z == null) Log.Write("unknown time zone, using the calendar's own");
                if (cache.Count < 500) cache[id] = z;
                return z;
            }
        }

        static TimeZoneInfo Try(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (id == "UTC" || id == "GMT" || id == "Etc/UTC") return TimeZoneInfo.Utc;
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { return null; }
            catch (InvalidTimeZoneException) { return null; }
            catch (System.Security.SecurityException) { return null; }
        }

        static string FromIana(string id)
        {
            try
            {
                var sb = new StringBuilder(128);
                int status = 0, n = Native.ucal_getWindowsTimeZoneID(id, id.Length, sb, sb.Capacity, ref status);
                return status <= 0 && n > 0 ? sb.ToString() : null;
            }
            catch (DllNotFoundException) { return null; }
            catch (EntryPointNotFoundException) { return null; }
        }
    }

    /// <summary>RRULE expansion for the daily, weekly, monthly and yearly rules calendars produce.</summary>
    static class Recurrence
    {
        struct ByDay { public int N; public DayOfWeek D; }
        static readonly string[] Names = { "SU", "MO", "TU", "WE", "TH", "FR", "SA" };

        public static IEnumerable<DateTime> Expand(string rule, IcsTime start, DateTime limitWall)
        {
            var r = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string part in rule.Split(';')) { int i = part.IndexOf('='); if (i > 0) r[part.Substring(0, i)] = part.Substring(i + 1).ToUpperInvariant(); }

            string freq = Get(r, "FREQ") ?? "", s;
            int interval = 1, count = int.MaxValue;
            List<int> months = null, mdays = null, setpos = null;
            List<ByDay> days = null;
            DateTime until = DateTime.MaxValue;
            bool untilUtc = false, bad = false;
            try
            {
                if ((s = Get(r, "INTERVAL")) != null) interval = Math.Max(1, int.Parse(s, CultureInfo.InvariantCulture));
                if ((s = Get(r, "COUNT")) != null) count = int.Parse(s, CultureInfo.InvariantCulture);
                if ((s = Get(r, "UNTIL")) != null)
                {
                    untilUtc = s.EndsWith("Z");
                    until = s.Length == 8 ? DateTime.ParseExact(s, "yyyyMMdd", CultureInfo.InvariantCulture).AddDays(1).AddTicks(-1)
                                          : DateTime.ParseExact(s.TrimEnd('Z'), "yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture);
                }
                months = Ints(Get(r, "BYMONTH")); mdays = Ints(Get(r, "BYMONTHDAY")); setpos = Ints(Get(r, "BYSETPOS"));
                days = Days(Get(r, "BYDAY"));
            }
            catch (FormatException) { bad = true; }
            catch (OverflowException) { bad = true; }
            catch (ArgumentOutOfRangeException) { bad = true; }

            // Rules we cannot honour exactly show only the first occurrence rather than wrong ones.
            if (bad || !(freq == "DAILY" || freq == "WEEKLY" || freq == "MONTHLY" || freq == "YEARLY")
                || r.ContainsKey("BYWEEKNO") || r.ContainsKey("BYYEARDAY") || r.ContainsKey("BYHOUR") || r.ContainsKey("BYMINUTE") || r.ContainsKey("BYSECOND"))
            {
                Log.Write("unsupported recurrence rule: only its first occurrence is used");
                yield return start.Wall;
                yield break;
            }

            DateTime d0 = start.Wall.Date;
            TimeSpan tod = start.Wall.TimeOfDay;
            DayOfWeek wkst = DayOfWeek.Monday;
            if ((s = Get(r, "WKST")) != null && Array.IndexOf(Names, s) >= 0) wkst = (DayOfWeek)Array.IndexOf(Names, s);
            DateTime week0 = d0.AddDays(-(((int)d0.DayOfWeek - (int)wkst + 7) % 7));
            int emitted = 0;

            for (long n = 0; n < 200000; n++)
            {
                long step = n * interval;
                DateTime period = DateTime.MaxValue;
                try
                {
                    period = freq == "DAILY" ? d0.AddDays(step) : freq == "WEEKLY" ? week0.AddDays(7 * step)
                           : freq == "MONTHLY" ? new DateTime(d0.Year, d0.Month, 1).AddMonths(checked((int)step)) : new DateTime(d0.Year, 1, 1).AddYears(checked((int)step));
                }
                catch (ArgumentOutOfRangeException) { }
                catch (OverflowException) { }
                if (period > limitWall) yield break;

                List<DateTime> set = Candidates(freq, period, d0, months, mdays, days);
                if (setpos != null)
                {
                    var pick = new SortedSet<DateTime>();
                    foreach (int p in setpos) { int i = p > 0 ? p - 1 : set.Count + p; if (i >= 0 && i < set.Count) pick.Add(set[i]); }
                    set = pick.ToList();
                }
                foreach (DateTime day in set)
                {
                    if (day < d0) continue;
                    DateTime wall = day + tod;
                    if ((untilUtc ? IcsTime.ToUtc(wall, start.Zone) : wall) > until || emitted >= count) yield break;
                    emitted++;
                    yield return wall;
                }
            }
        }

        static List<DateTime> Candidates(string freq, DateTime p, DateTime d0, List<int> months, List<int> mdays, List<ByDay> days)
        {
            var res = new List<DateTime>();
            if (freq == "DAILY" || freq == "WEEKLY")
            {
                int len = freq == "DAILY" ? 1 : 7;
                for (int i = 0; i < len; i++)
                {
                    DateTime d = p.AddDays(i);
                    if (months != null && !months.Contains(d.Month)) continue;
                    if (freq == "DAILY" && mdays != null && !InMonthDays(d, mdays)) continue;
                    if (days != null ? days.Any(x => x.D == d.DayOfWeek) : freq == "DAILY" || d.DayOfWeek == d0.DayOfWeek) res.Add(d);
                }
                return res;
            }
            if (freq == "MONTHLY")
            {
                if (months == null || months.Contains(p.Month)) AddSpan(res, p, p.AddMonths(1), d0, mdays, days);
                return res;
            }
            // YEARLY
            if (months == null && days != null && mdays == null) { AddSpan(res, p, p.AddYears(1), d0, null, days); return res; }
            for (int m = 1; m <= 12; m++)
            {
                if (months != null ? !months.Contains(m) : mdays == null && m != d0.Month) continue;
                DateTime a = new DateTime(p.Year, m, 1);
                AddSpan(res, a, a.AddMonths(1), d0, mdays, days);
            }
            return res;
        }

        /// <summary>Days of [a, b) matching the rule; ordinals such as 2TU or -1FR count inside that span.</summary>
        static void AddSpan(List<DateTime> res, DateTime a, DateTime b, DateTime d0, List<int> mdays, List<ByDay> days)
        {
            for (DateTime d = a; d < b; d = d.AddDays(1))
            {
                if (mdays != null && !InMonthDays(d, mdays)) continue;
                if (days != null)
                {
                    int fwd = (d - a).Days / 7 + 1, back = -(((b - d).Days - 1) / 7 + 1);
                    if (!days.Any(x => x.D == d.DayOfWeek && (x.N == 0 || x.N == fwd || x.N == back))) continue;
                }
                else if (mdays == null && d.Day != d0.Day) continue;
                res.Add(d);
            }
        }

        static bool InMonthDays(DateTime d, List<int> l)
        {
            int back = d.Day - DateTime.DaysInMonth(d.Year, d.Month) - 1;
            return l.Contains(d.Day) || l.Contains(back);
        }

        static string Get(Dictionary<string, string> r, string k) { string v; return r.TryGetValue(k, out v) ? v : null; }
        static List<int> Ints(string s) { return s == null ? null : s.Split(',').Select(x => int.Parse(x, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)).ToList(); }

        static List<ByDay> Days(string s)
        {
            if (s == null) return null;
            var l = new List<ByDay>();
            foreach (string x in s.Split(','))
            {
                int d = x.Length >= 2 ? Array.IndexOf(Names, x.Substring(x.Length - 2)) : -1;
                if (d < 0) throw new FormatException();
                l.Add(new ByDay { D = (DayOfWeek)d, N = x.Length == 2 ? 0 : int.Parse(x.Substring(0, x.Length - 2), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture) });
            }
            return l;
        }
    }
}
