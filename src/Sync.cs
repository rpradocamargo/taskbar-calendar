using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace BetterMeetingNotifications
{
    /// <summary>Downloads every calendar in the background and keeps the last good copy of each in memory.</summary>
    sealed class Sync : IDisposable
    {
        public event Action Changed; // raised on the worker thread

        readonly Func<Settings> settings;
        readonly AutoResetEvent wake = new AutoResetEvent(false);
        readonly object gate = new object();
        readonly Dictionary<string, List<Meeting>> data = new Dictionary<string, List<Meeting>>();
        readonly Dictionary<string, string> errors = new Dictionary<string, string>();
        volatile bool stop;
        bool loaded;
        DateTime lastOk;

        /// <param name="get">Returns a private copy of the settings; called from the worker thread.</param>
        public Sync(Func<Settings> get) { settings = get; }

        public void Start() { new Thread(Loop) { IsBackground = true, Name = "sync" }.Start(); }
        public void RefreshNow() { wake.Set(); }
        public bool Loaded { get { lock (gate) return loaded; } }
        public DateTime LastOkUtc { get { lock (gate) return lastOk; } }
        public Dictionary<string, string> Errors { get { lock (gate) return new Dictionary<string, string>(errors); } }

        public List<Meeting> Meetings(IEnumerable<string> calKeys)
        {
            lock (gate) return calKeys.Distinct().Where(k => data.ContainsKey(k)).SelectMany(k => data[k]).ToList();
        }

        void Loop()
        {
            while (!stop)
            {
                bool ok = false;
                try { ok = RunOnce(); }
                catch (Exception e) { Log.Write("sync: " + e.GetType().Name); }
                if (Changed != null && !stop) Changed();
                wake.WaitOne(ok ? TimeSpan.FromMinutes(5) : TimeSpan.FromMinutes(1));
            }
        }

        /// <summary>False when something network-related failed and a quick retry makes sense.</summary>
        public bool RunOnce()
        {
            Settings s = settings();
            DateTime from = DateTime.UtcNow.AddHours(-1), to = DateTime.UtcNow.AddDays(14);
            var valid = new HashSet<string>(s.ShownKeys());
            bool ok = true;
            string secret = Store.Unprotect(s.ClientSecret) ?? "";
            foreach (Account a in s.Accounts)
            {
                string err = null;
                foreach (CalendarRef c in a.Calendars)
                {
                    string key = Settings.KeyOf(a, c);
                    if (!valid.Contains(key)) continue;
                    try
                    {
                        List<Meeting> list = a.Kind == "google" ? Google.Events(a, c, s.ClientId, secret, from, to) : Feed(Store.Unprotect(a.Secret), from, to).Meetings;
                        foreach (Meeting m in list) m.CalKey = key;
                        lock (gate) { data[key] = list; lastOk = DateTime.UtcNow; }
                    }
                    catch (Exception e)
                    {
                        err = Explain(e);
                        Log.Write("calendar update failed: " + e.GetType().Name + (e is WebException ? " " + ((WebException)e).Status : ""));
                        var se = e as SyncException;
                        if (se == null) ok = false;
                        else if (se.SignInAgain) break;
                    }
                }
                lock (gate) { if (err == null) errors.Remove(a.Key); else errors[a.Key] = err; }
            }
            lock (gate)
            {
                foreach (string k in data.Keys.Where(k => !valid.Contains(k)).ToList()) data.Remove(k);
                foreach (string k in errors.Keys.Where(k => s.Accounts.All(a => a.Key != k)).ToList()) errors.Remove(k);
                loaded = true;
            }
            return ok;
        }

        /// <summary>Error code for Loc.Error.</summary>
        public static string Explain(Exception e)
        {
            if (e is SyncException || e is InvalidDataException) return e.Message;
            var w = e as WebException;
            var r = w == null ? null : w.Response as HttpWebResponse;
            if (r != null && (r.StatusCode == HttpStatusCode.NotFound || r.StatusCode == HttpStatusCode.Forbidden || r.StatusCode == HttpStatusCode.Gone)) return "ErrLinkDead";
            if (r != null) return "ErrServer:" + (int)r.StatusCode;
            if (w != null) return "ErrOffline";
            return "ErrRead";
        }

        static readonly Regex GoogleFeed = new Regex(@"/calendar/ical/([^/]+)/", RegexOptions.IgnoreCase);

        /// <summary>Google puts the calendar's address in the link; it tells us which attendee is "me".</summary>
        public static string EmailOf(string url)
        {
            Match m = GoogleFeed.Match(url);
            string e = m.Success ? Uri.UnescapeDataString(m.Groups[1].Value) : "";
            return e.Contains("@") && !e.EndsWith("calendar.google.com", StringComparison.OrdinalIgnoreCase) ? e : "";
        }

        public static IcsCalendar Feed(string url, DateTime from, DateTime to)
        {
            if (string.IsNullOrEmpty(url)) throw new SyncException("ErrUnreadable", true);
            return Http.Send(url, null, null, s => { using (var r = new StreamReader(s, Encoding.UTF8)) return Ics.Parse(r, EmailOf(url), from, to); });
        }

        public void Dispose() { stop = true; wake.Set(); }
    }
}
