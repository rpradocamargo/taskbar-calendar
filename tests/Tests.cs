using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TaskbarCalendar
{
    static class Tests
    {
        static int failed, passed;
        static void Is(string what, object got, object want)
        {
            if (Equals(got, want)) { passed++; return; }
            failed++;
            Console.WriteLine("FAIL " + what + "\n   got:  " + got + "\n   want: " + want);
        }

        static DateTime U(string s) { return DateTime.ParseExact(s, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal); }
        static string Cal(string body) { return "BEGIN:VCALENDAR\r\nX-WR-CALNAME:me@x.com\r\nX-WR-TIMEZONE:America/Sao_Paulo\r\n" + body.Replace("\n", "\r\n") + "\r\nEND:VCALENDAR\r\n"; }
        static string Ev(string lines) { return "BEGIN:VEVENT\n" + lines + "\nEND:VEVENT"; }
        static string Run(string body, string from, string to)
        {
            return string.Join(" ", Ics.Parse(new StringReader(Cal(body)), "me@x.com", U(from), U(to)).Meetings.OrderBy(m => m.StartUtc).Select(m => m.StartUtc.ToString("MM-dd'T'HH:mm", CultureInfo.InvariantCulture)));
        }

        static int Main(string[] args)
        {
            Store.Dir = Path.Combine(Path.GetTempPath(), "TaskbarCalendarTests" + System.Diagnostics.Process.GetCurrentProcess().Id);
            try
            {
                if (args.Length == 2 && args[0] == "--expand") { Expand(args[1]); return 0; }
                Parser(); Choosing(); LinkRules(); Storage(); GoogleFlow(); Updates();
            }
            finally { if (Directory.Exists(Store.Dir)) Directory.Delete(Store.Dir, true); }
            Console.WriteLine(passed + " passed, " + failed + " failed");
            return failed == 0 ? 0 : 1;
        }

        /// <summary>Used to compare with another implementation: each line is "zone|dtstart|rule|fromUtc|toUtc".</summary>
        static void Expand(string file)
        {
            foreach (string line in File.ReadAllLines(file))
            {
                string[] p = line.Split('|');
                string body = Ev("UID:a\nSUMMARY:x\nDTSTART;TZID=" + p[0] + ":" + p[1] + "\nDURATION:PT1M\nRRULE:" + p[2]);
                Console.WriteLine(string.Join(",", Ics.Parse(new StringReader(Cal(body)), "", U(p[3]), U(p[4])).Meetings.Select(m => m.StartUtc.ToString("yyyyMMdd'T'HHmm", CultureInfo.InvariantCulture))));
            }
        }

        static void Parser()
        {
            const string sp = "DTSTART;TZID=America/Sao_Paulo:20261216T153000\nDTEND;TZID=America/Sao_Paulo:20261216T163000";
            Is("IANA zone", Run(Ev("UID:1\nSUMMARY:A\n" + sp), "2026-12-16 00:00", "2026-12-17 00:00"), "12-16T18:30");
            Is("Windows zone", Run(Ev("UID:1\nDTSTART;TZID=\"India Standard Time\":20261216T153000\nDURATION:PT1H"), "2026-12-16 00:00", "2026-12-17 00:00"), "12-16T10:00");
            Is("floating uses calendar zone", Run(Ev("UID:1\nDTSTART:20261216T153000\nDURATION:PT1H"), "2026-12-16 00:00", "2026-12-17 00:00"), "12-16T18:30");
            Is("all-day skipped", Run(Ev("UID:1\nDTSTART;VALUE=DATE:20261216\nDTEND;VALUE=DATE:20261217"), "2026-12-16 00:00", "2026-12-17 00:00"), "");
            Is("cancelled skipped", Run(Ev("UID:1\nSTATUS:CANCELLED\n" + sp), "2026-12-16 00:00", "2026-12-17 00:00"), "");
            Is("declined skipped", Run(Ev("UID:1\nATTENDEE;CN=\"Me: you; them\";PARTSTAT=DECLINED:mailto:ME@x.com\n" + sp), "2026-12-16 00:00", "2026-12-17 00:00"), "");
            Is("others declined kept", Run(Ev("UID:1\nATTENDEE;PARTSTAT=DECLINED:mailto:notme@x.com\n" + sp), "2026-12-16 00:00", "2026-12-17 00:00"), "12-16T18:30");
            Is("alarm inside event ignored", Run(Ev("UID:1\n" + sp + "\nBEGIN:VALARM\nDURATION:PT5M\nSUMMARY:no\nEND:VALARM"), "2026-12-16 00:00", "2026-12-17 00:00"), "12-16T18:30");
            Is("in progress kept", Run(Ev("UID:1\n" + sp), "2026-12-16 19:00", "2026-12-17 00:00"), "12-16T18:30");

            string weekly = Ev("UID:w\nDTSTART;TZID=America/New_York:20261026T090000\nDTEND;TZID=America/New_York:20261026T093000\nRRULE:FREQ=WEEKLY;BYDAY=MO,WE\nEXDATE;TZID=America/New_York:20261028T090000");
            Is("weekly across clock change, EXDATE", Run(weekly, "2026-10-26 00:00", "2026-11-05 00:00"), "10-26T13:00 11-02T14:00 11-04T14:00");
            string moved = weekly + "\n" + Ev("UID:w\nRECURRENCE-ID;TZID=America/New_York:20261102T090000\nDTSTART;TZID=America/New_York:20261103T110000\nDTEND;TZID=America/New_York:20261103T113000");
            Is("moved occurrence", Run(moved, "2026-10-26 00:00", "2026-11-05 00:00"), "10-26T13:00 11-03T16:00 11-04T14:00");
            string dropped = weekly + "\n" + Ev("UID:w\nSTATUS:CANCELLED\nRECURRENCE-ID:20261102T140000Z\nDTSTART:20261102T140000Z\nDTEND:20261102T143000Z");
            Is("cancelled occurrence", Run(dropped, "2026-10-26 00:00", "2026-11-05 00:00"), "10-26T13:00 11-04T14:00");
            Is("unsupported rule shows first only", Run(Ev("UID:1\n" + sp + "\nRRULE:FREQ=HOURLY"), "2026-12-16 00:00", "2026-12-18 00:00"), "12-16T18:30");
            Is("garbage survives", Run("junk\n:::\n" + Ev("DTSTART:99999999T999999\nRRULE:FREQ=") + "\n" + Ev("UID:1\nRRULE:FREQ=DAILY;COUNT=x\n" + sp), "2026-12-16 00:00", "2026-12-17 00:00"), "12-16T18:30");

            Meeting m = Ics.Parse(new StringReader(Cal(Ev("UID:1\nSUMMARY:Plan\\, do\\; review \n \\\\ done\nDESCRIPTION:Join: https://meet.goo\n gle.com/abc-defg-hij\\nBye\n" + sp))), "", U("2026-12-16 00:00"), U("2026-12-17 00:00")).Meetings[0];
            Is("escapes and folding", m.Title, "Plan, do; review \\ done");
            Is("folded link", m.JoinUrl, "https://meet.google.com/abc-defg-hij");
            bool threw = false;
            try { Ics.Parse(new StringReader("<html>login</html>"), "", U("2026-12-16 00:00"), U("2026-12-17 00:00")); } catch (InvalidDataException) { threw = true; }
            Is("HTML is not a calendar", threw, true);
            Is("email from link", Sync.EmailOf("https://calendar.google.com/calendar/ical/me%40x.com/private-abc/basic.ics"), "me@x.com");
            Is("no email for group calendar", Sync.EmailOf("https://calendar.google.com/calendar/ical/c_1%40group.calendar.google.com/private-abc/basic.ics"), "");
        }

        static Meeting M(string id, string s, string e) { return new Meeting { Uid = id, Title = id, StartUtc = U(s), EndUtc = U(e) }; }

        static void Choosing()
        {
            var list = new[] { M("b", "2026-12-16 15:00", "2026-12-16 16:00"), M("a", "2026-12-16 13:00", "2026-12-16 14:30"), M("b", "2026-12-16 15:00", "2026-12-16 16:00") };
            Func<string, string> pick = t => { DateTime n = U(t); Meeting m = Agenda.Pick(Agenda.Upcoming(list, n), n); return m == null ? "-" : m.Uid; };
            Is("duplicates merged", Agenda.Upcoming(list, U("2026-12-16 12:00")).Count, 2);
            Is("before", pick("2026-12-16 12:00"), "a");
            Is("during", pick("2026-12-16 13:30"), "a");
            Is("between", pick("2026-12-16 14:30"), "b");
            Is("after all", pick("2026-12-16 16:00"), "-");
            list[1].EndUtc = U("2026-12-16 15:30");
            Is("next takes over when soon", pick("2026-12-16 14:50"), "b");
            Is("still current before that", pick("2026-12-16 14:49"), "a");

            Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-BR");
            int u;
            DateTime local = new DateTime(2026, 12, 16, 14, 25, 8, DateTimeKind.Local), now = local.ToUniversalTime();
            var x = new Meeting { StartUtc = new DateTime(2026, 12, 16, 15, 30, 0, DateTimeKind.Local).ToUniversalTime() };
            x.EndUtc = x.StartUtc.AddHours(1);
            Loc.Apply("en");
            Is("same text as the Mac", Agenda.Detail(x, now, out u), "in 1h 5m\u200315:30"); Is("calm", u, 0);
            Is("soon", Agenda.Detail(x, x.StartUtc.AddMinutes(-10), out u), "in 10m\u200315:30"); Is("soon colour", u, 1);
            Is("now", Agenda.Detail(x, x.StartUtc.AddMinutes(15), out u), "45m left"); Is("now colour", u, 2);
            Loc.Apply("pt-PT"); Is("nearest language", Loc.Codes[Loc.Index], "pt-BR"); Is("translated", Agenda.Detail(x, now, out u), "em 1h 5min\u200315:30");
            foreach (string code in Loc.Codes)
            {   // a broken placeholder or date format would only show in that language
                Loc.Apply(code);
                foreach (string k in new[] { "In", "Left", "Hours", "Minutes", "Updated", "ErrServer" }) Is(code + " " + k, Loc.F(k, "7").Contains("7"), true);
                Is(code + " day", Agenda.Day(now.AddDays(5), now).Contains(now.AddDays(5).Day.ToString()), true);
            }
            Loc.Apply("en");
            var an = new Announcer(); var one = new[] { x };
            Is("too early to notify", an.Due(one, x.StartUtc.AddMinutes(-6), 5).Count, 0);
            Is("never", an.Due(one, x.StartUtc, -1).Count, 0);
            Is("notify 5 min before", an.Due(one, x.StartUtc.AddMinutes(-5), 5).Count, 1);
            Is("only once", an.Due(one, x.StartUtc.AddMinutes(-4), 5).Count, 0);
            Is("again when moved", an.Due(new[] { new Meeting { StartUtc = x.StartUtc.AddMinutes(1), EndUtc = x.EndUtc } }, x.StartUtc, 5).Count, 1);
            Is("at the start", new Announcer().Due(one, x.StartUtc.AddSeconds(-1), 0).Count + new Announcer().Due(one, x.StartUtc, 0).Count, 1);
            Is("late after sleep", new Announcer().Due(one, x.StartUtc.AddMinutes(4), 0).Count, 1);
            Is("too late", new Announcer().Due(one, x.StartUtc.AddMinutes(5), 0).Count, 0);
            Is("notification on by default", new Settings().Copy().NotifyMinutes, 5);
            Loc.Apply("xx"); Is("unknown language", Loc.Index, 0);
            Is("tomorrow", Agenda.Detail(x, now.AddDays(-1), out u), "Tomorrow 15:30");
            Is("later", Agenda.Detail(x, now.AddDays(-3), out u), "Wed 16 Dec 15:30");
        }

        static void LinkRules()
        {
            foreach (string ok in new[] { "https://meet.google.com/abc-defg-hij", "https://us02web.zoom.us/j/123?pwd=x", "https://teams.microsoft.com/l/meetup-join/19%3a", "https://acme.webex.com/meet/joe" }) Is(ok, Links.IsMeeting(ok), true);
            foreach (string bad in new[] { "http://meet.google.com/abc-defg-hij", "https://meet.google.com.evil.com/abc-defg-hij", "https://evilzoom.us/j/1", "https://meet.google.com@evil.com/abc-defg-hij", "https://zoom.us:8443/j/1", "file:///c:/x", "javascript:alert(1)", "https://support.google.com/meet" }) Is(bad, Links.IsMeeting(bad), false);
            Is("picks the real one", Links.FindJoin(null, "Help https://support.google.com/a/x, join <a href=\"https://zoom.us/j/9?a=1&amp;b=2\">"), "https://zoom.us/j/9?a=1&b=2");
        }

        static void Storage()
        {
            var s = new Settings();
            var a = new Account { Key = "k", Kind = "ics", Secret = Store.Protect("https://secret.example/x") };
            a.Calendars.Add(new CalendarRef { Id = "feed", Name = "Ação & “x”", Show = true });
            s.Accounts.Add(a);
            Store.Save(s); Store.Save(s);
            string raw = File.ReadAllText(Path.Combine(Store.Dir, "settings.json"));
            Is("link not on disk in clear", raw.Contains("secret.example"), false);
            Settings b = Store.Load();
            Is("round trip", Store.Unprotect(b.Accounts[0].Secret), "https://secret.example/x");
            Is("names", b.Accounts[0].Calendars[0].Name, "Ação & “x”");
            Is("updates are on by default", b.AutoUpdate, true);
            File.WriteAllText(Path.Combine(Store.Dir, "settings.json"), raw.Replace("\"AutoUpdate\":true,", "").Replace(",\"AutoUpdate\":true", ""));
            Is("settings from before 1.4.0", File.ReadAllText(Path.Combine(Store.Dir, "settings.json")).Contains("AutoUpdate") + " " + Store.Load().AutoUpdate, "False True");
            s.AutoUpdate = false; Store.Save(s);
            Is("updates stay off", Store.Load().AutoUpdate, false);
            Is("tampered secret", Store.Unprotect("AAAA"), null);
            string now = Store.Dir;
            Store.Dir = now + "New";
            Store.Adopt(now);
            Is("old settings folder is taken over", Store.Unprotect(Store.Load().Accounts[0].Secret), "https://secret.example/x");
            Is("old folder is gone", Directory.Exists(now), false);
            Directory.CreateDirectory(now);
            Store.Adopt(now);
            Is("existing settings are never replaced", Store.Load().Accounts.Count, 1);
            Directory.Delete(now);
            Directory.Move(Store.Dir, now);
            Store.Dir = now;
            File.WriteAllText(Path.Combine(Store.Dir, "settings.json"), "{broken");
            Is("broken file", Store.Load().Accounts.Count, 0);
        }

        // ---- updates --------------------------------------------------------------------------------------

        static string Json(string tag, string sha, string name = "TaskbarCalendar.exe") { return "{\"tag_name\":\"" + tag + "\",\"assets\":[{\"name\":\"x.txt\",\"digest\":null},{\"name\":\"" + name + "\",\"digest\":\"sha256:" + sha + "\",\"browser_download_url\":\"https://evil.example/a.exe\"}]}"; }

        static void Updates()
        {
            byte[] body = Encoding.ASCII.GetBytes("new version");
            string sha, zero = new string('0', 64), json = null;
            using (var h = System.Security.Cryptography.SHA256.Create()) sha = BitConverter.ToString(h.ComputeHash(body)).Replace("-", "").ToLowerInvariant();

            Updater.Release r = Updater.Parse(Json("v1.10.0", sha));
            Is("release", r.Version + " " + r.Sha256, "1.10.0 " + sha);
            Is("download address is fixed to the project", r.Url, "https://github.com/rpradocamargo/taskbar-calendar/releases/download/v1.10.0/TaskbarCalendar.exe");
            Is("odd tags ignored", new[] { "1.2.3", "v1.2", "v1.2.3-beta", "v1.2.3/../../x", "" }.Count(x => Updater.Parse(Json(x, sha)) != null), 0);
            Is("no checksum, no update", Updater.Parse(Json("v2.0.0", "")), null);
            Is("other file ignored", Updater.Parse(Json("v2.0.0", sha, "Other.exe")), null);
            Is("not a release", Updater.Parse("{\"message\":\"rate limit\"}") ?? Updater.Parse("[]"), null);

            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int downloads = 0, send = body.Length;
            string code = "200 OK";
            new Thread(() =>
            {
                while (true)
                {
                    TcpClient c;
                    try { c = l.AcceptTcpClient(); } catch (SocketException) { return; }
                    using (c)
                    {
                        NetworkStream n = c.GetStream();
                        var q = new byte[4096];
                        bool api = Encoding.ASCII.GetString(q, 0, n.Read(q, 0, q.Length)).StartsWith("GET /latest");
                        if (!api) downloads++;
                        byte[] b = api ? Encoding.UTF8.GetBytes(json) : body, hd = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + "\r\nConnection: close\r\nContent-Length: " + b.Length + "\r\n\r\n");
                        n.Write(hd, 0, hd.Length); n.Write(b, 0, api ? b.Length : send);
                    }
                }
            }) { IsBackground = true }.Start();
            string api0 = Updater.Api, down0 = Updater.Downloads, at = "http://127.0.0.1:" + ((IPEndPoint)l.LocalEndpoint).Port + "/", exe = Path.Combine(Store.Dir, "App.exe");
            Http.AllowHttpForTests = true;
            Updater.Api = at + "latest"; Updater.Downloads = at;
            Directory.CreateDirectory(Store.Dir);
            File.WriteAllText(exe, "old version");
            var now = new Version(1, 4, 0);
            Func<string, Version, bool> yes = (f, v) => true;

            json = Json("v1.4.0", sha);
            Is("same version", Updater.Fetch(exe, now, yes), false);
            json = Json("v1.3.9", sha);
            Is("never goes back", Updater.Fetch(exe, now, yes), false);
            Is("nothing downloaded without need", downloads, 0);
            json = Json("v1.4.1", zero);
            Is("wrong checksum refused", Updater.Fetch(exe, now, yes), false);
            Is("wrong file removed", File.Exists(exe + ".new"), false);
            json = Json("v1.4.1", sha);
            Is("file that does not start refused", Updater.Fetch(exe, now, (f, v) => false), false);
            Is("and removed", File.Exists(exe + ".new"), false);
            send = 4;
            bool cut = false;
            try { cut = !Updater.Fetch(exe, now, yes); } catch (Exception e) { cut = e is WebException || e is IOException; }
            Is("cut download refused", cut + " " + File.Exists(exe + ".new"), "True False");
            send = body.Length;
            code = "503 Busy";
            bool busy = false;
            try { Updater.Fetch(exe, now, yes); } catch (WebException) { busy = true; }
            Is("server problem", busy, true);
            code = "200 OK";
            Is("nothing to swap", Updater.Swap(exe), false);
            Is("good download", Updater.Fetch(exe, now, yes), true);
            using (File.Open(exe, FileMode.Open, FileAccess.Read, FileShare.Read)) Is("locked app stays", Updater.Swap(exe) + " " + new StreamReader(File.Open(exe, FileMode.Open, FileAccess.Read, FileShare.Read)).ReadToEnd(), "False old version");
            GC.Collect(); GC.WaitForPendingFinalizers();
            Is("swapped", Updater.Swap(exe) + " " + File.ReadAllText(exe) + " / " + File.ReadAllText(exe + ".old"), "True new version / old version");
            File.WriteAllText(exe + ".new", "x");
            Updater.CleanUp(exe);
            Is("left tidy", File.Exists(exe) + " " + File.Exists(exe + ".old") + " " + File.Exists(exe + ".new"), "True False False");
            Is("another program is not accepted", Updater.Works(Path.Combine(Environment.SystemDirectory, "where.exe"), now), false);
            l.Stop();
            Http.AllowHttpForTests = false; Updater.Api = api0; Updater.Downloads = down0;

            DateTime t = U("2026-12-26 12:00");
            Func<int, bool> near = m => Agenda.Near(new[] { new Meeting { StartUtc = t.AddMinutes(m) } }, t, 5);
            Is("no restart around a meeting", string.Join(",", new[] { -6, -4, 0, 6, 8 }.Select(near)), "False,True,True,True,False");
        }

        // ---- a small stand-in for Google ------------------------------------------------------------------

        static readonly List<string> seen = new List<string>();
        static bool revoked;

        static void GoogleFlow()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            string b = "http://127.0.0.1:" + ((IPEndPoint)l.LocalEndpoint).Port + "/";
            new Thread(() => { while (true) { TcpClient c; try { c = l.AcceptTcpClient(); } catch (SocketException) { return; } Serve(c); } }) { IsBackground = true }.Start();
            bool threw = false;
            try { Http.Send(b + "api/x", null, null, Http.ReadAll); } catch (SyncException) { threw = true; }
            Is("plain http refused", threw, true);

            Http.AllowHttpForTests = true;
            GoogleClient.Id = "cid"; GoogleClient.Secret = "sec";
            Google.AuthUrl = b + "auth"; Google.TokenUrl = b + "token"; Google.RevokeUrl = b + "revoke"; Google.ApiUrl = b + "api/";
            string challenge = null;
            Account acc = Google.SignIn(url =>
            {
                Dictionary<string, string> q = Query(url.Substring(url.IndexOf('?') + 1));
                challenge = q["code_challenge"];
                Is("read-only scopes", q["scope"].Split(' ').All(x => x.EndsWith(".readonly")), true);
                new Thread(() =>
                {
                    // A forged callback must be ignored; the real one follows.
                    try { new WebClient().DownloadString(q["redirect_uri"] + "/?code=evil&state=wrong"); } catch (WebException) { }
                    new WebClient().DownloadString(q["redirect_uri"] + "/?state=" + q["state"] + "&code=good");
                }).Start();
            }, CancellationToken.None);
            Dictionary<string, string> tok = Query(seen.First(x => x.StartsWith("POST /token")).Split('\n').Last());
            Is("forged code ignored", tok["code"], "good");
            using (var sha = System.Security.Cryptography.SHA256.Create())
                Is("PKCE matches", Convert.ToBase64String(sha.ComputeHash(Encoding.ASCII.GetBytes(tok["code_verifier"]))).TrimEnd('=').Replace('+', '-').Replace('/', '_'), challenge);
            Is("account", acc.Email, "me@x.com");
            Is("only own calendar ticked", string.Join(",", acc.Calendars.Select(c => c.Name + ":" + c.Show)), "Me:True,Colleague:False");

            var set = new Settings();
            set.Accounts.Add(acc);
            var sync = new Sync(() => set);
            Is("sync ok", sync.RunOnce(), true);
            List<Meeting> got = sync.Meetings(set.ShownKeys());
            Is("pages, all-day, declined, cancelled", string.Join(",", got.Select(m => m.Title)), "One,Two");
            Is("offset time", got[0].StartUtc, U("2026-12-16 18:30"));
            Is("meet link", got[0].JoinUrl, "https://meet.google.com/abc-defg-hij");
            Is("bad web link dropped", got[1].WebUrl, null);

            revoked = true;
            acc.Key = "fresh"; // forces a token refresh
            sync.RunOnce();
            Is("expired sign-in explained", sync.Errors["fresh"], "ErrExpired");
            l.Stop();
            Http.AllowHttpForTests = false;
        }

        static Dictionary<string, string> Query(string s) { return s.Split('&').ToDictionary(x => x.Split('=')[0], x => Uri.UnescapeDataString(x.Split('=')[1])); }

        static void Serve(TcpClient c)
        {
            using (c)
            {
                NetworkStream s = c.GetStream();
                var sb = new StringBuilder();
                var buf = new byte[4096];
                int want = -1;
                while (true)
                {
                    int n = s.Read(buf, 0, buf.Length);
                    if (n <= 0) break;
                    sb.Append(Encoding.UTF8.GetString(buf, 0, n));
                    string t = sb.ToString();
                    int h = t.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                    if (h >= 0 && want < 0) { int k = t.IndexOf("Content-Length: ", StringComparison.OrdinalIgnoreCase); want = h + 4 + (k < 0 ? 0 : int.Parse(t.Substring(k + 16).Split('\r')[0])); if (t.Contains("100-continue")) { byte[] go = Encoding.ASCII.GetBytes("HTTP/1.1 100 Continue\r\n\r\n"); s.Write(go, 0, go.Length); } }
                    if (want >= 0 && sb.Length >= want) break;
                }
                string req = sb.ToString(), status = "200 OK", body = "{}";
                seen.Add(req);
                if (req.StartsWith("POST /token")) { if (revoked) { status = "400 Bad Request"; body = "{\"error\":\"invalid_grant\"}"; } else body = "{\"access_token\":\"at\",\"expires_in\":3600,\"refresh_token\":\"rt\"}"; }
                else if (!req.Contains("Authorization: Bearer at")) status = "401 Unauthorized";
                else if (req.Contains("calendarList")) body = "{\"items\":[{\"id\":\"peer@x.com\",\"summary\":\"Colleague\"},{\"id\":\"me@x.com\",\"summary\":\"Me\",\"primary\":true,\"backgroundColor\":\"#112233\"}]}";
                else if (req.Contains("pageToken=p2")) body = "{\"items\":[{\"id\":\"2\",\"summary\":\"Two\",\"htmlLink\":\"https://evil.example/\",\"start\":{\"dateTime\":\"2026-12-16T20:00:00Z\"},\"end\":{\"dateTime\":\"2026-12-16T21:00:00Z\"}},{\"id\":\"3\",\"summary\":\"No\",\"attendees\":[{\"self\":true,\"responseStatus\":\"declined\"}],\"start\":{\"dateTime\":\"2026-12-16T20:00:00Z\"},\"end\":{\"dateTime\":\"2026-12-16T21:00:00Z\"}}]}";
                else if (req.Contains("/events?")) body = "{\"nextPageToken\":\"p2\",\"items\":[{\"id\":\"0\",\"summary\":\"Day\",\"start\":{\"date\":\"2026-12-16\"},\"end\":{\"date\":\"2026-12-17\"}},{\"id\":\"9\",\"status\":\"cancelled\"},{\"id\":\"1\",\"summary\":\"One\",\"hangoutLink\":\"https://meet.google.com/abc-defg-hij\",\"start\":{\"dateTime\":\"2026-12-16T15:30:00-03:00\"},\"end\":{\"dateTime\":\"2026-12-16T16:30:00-03:00\"}}]}";
                byte[] b = Encoding.UTF8.GetBytes(body), hd = Encoding.ASCII.GetBytes("HTTP/1.1 " + status + "\r\nContent-Type: application/json\r\nConnection: close\r\nContent-Length: " + b.Length + "\r\n\r\n");
                s.Write(hd, 0, hd.Length); s.Write(b, 0, b.Length);
            }
        }
    }
}
