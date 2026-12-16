using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace BetterMeetingNotifications
{
    /// <summary>A problem worth showing to the user. The message is a key in Strings.txt.</summary>
    sealed class SyncException : Exception
    {
        public readonly bool SignInAgain;
        public SyncException(string m, bool signIn = false) : base(m) { SignInAgain = signIn; }
    }

    static class Http
    {
        const int MaxBytes = 60 * 1024 * 1024;
        public static bool AllowHttpForTests;

        /// <summary>Request limited in time and size. Redirects may only lead to https.</summary>
        public static T Send<T>(string url, string form, string bearer, Func<Stream, T> read)
        {
            for (int hop = 0; hop < 5; hop++)
            {
                Uri u;
                if (!Uri.TryCreate(url, UriKind.Absolute, out u) || (u.Scheme != "https" && !(AllowHttpForTests && u.IsLoopback))) throw new SyncException("ErrHttps");
                var q = (HttpWebRequest)WebRequest.Create(u);
                q.AllowAutoRedirect = false;
                q.Timeout = 30000; q.ReadWriteTimeout = 30000;
                q.UserAgent = "BetterMeetingNotifications/1.0";
                q.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                q.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
                if (bearer != null) q.Headers["Authorization"] = "Bearer " + bearer;
                if (form != null)
                {
                    byte[] b = Encoding.UTF8.GetBytes(form);
                    q.Method = "POST"; q.ContentType = "application/x-www-form-urlencoded"; q.ContentLength = b.Length;
                    using (Stream s = q.GetRequestStream()) s.Write(b, 0, b.Length);
                }
                using (var r = (HttpWebResponse)q.GetResponse())
                {
                    int code = (int)r.StatusCode;
                    if (code >= 300 && code < 400)
                    {
                        if (form != null || bearer != null || r.Headers["Location"] == null) throw new SyncException("ErrRedirect");
                        url = new Uri(u, r.Headers["Location"]).AbsoluteUri;
                        continue;
                    }
                    using (Stream s = r.GetResponseStream()) using (var lim = new Limited(s, MaxBytes)) return read(lim);
                }
            }
            throw new SyncException("ErrRedirect");
        }

        public static string ReadAll(Stream s) { using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd(); }

        public static string Body(WebException e)
        {
            if (e.Response == null) return "";
            try { using (Stream s = e.Response.GetResponseStream()) using (var l = new Limited(s, 65536)) return ReadAll(l); }
            catch (Exception) { return ""; }
        }

        sealed class Limited : Stream
        {
            readonly Stream s; long left;
            public Limited(Stream inner, long max) { s = inner; left = max; }
            public override int Read(byte[] b, int o, int c)
            {
                int n = s.Read(b, o, c);
                if ((left -= n) < 0) throw new SyncException("ErrBig");
                return n;
            }
            public override bool CanRead { get { return true; } }
            public override bool CanSeek { get { return false; } }
            public override bool CanWrite { get { return false; } }
            public override long Length { get { throw new NotSupportedException(); } }
            public override long Position { get { throw new NotSupportedException(); } set { throw new NotSupportedException(); } }
            public override void Flush() { }
            public override long Seek(long a, SeekOrigin b) { throw new NotSupportedException(); }
            public override void SetLength(long v) { throw new NotSupportedException(); }
            public override void Write(byte[] b, int o, int c) { throw new NotSupportedException(); }
        }
    }

    /// <summary>Google sign-in (OAuth for desktop apps: system browser, loopback redirect, PKCE) and the read-only Calendar API.</summary>
    static class Google
    {
        public static string AuthUrl = "https://accounts.google.com/o/oauth2/v2/auth",
                             TokenUrl = "https://oauth2.googleapis.com/token",
                             RevokeUrl = "https://oauth2.googleapis.com/revoke",
                             ApiUrl = "https://www.googleapis.com/calendar/v3/";
        const string Scope = "https://www.googleapis.com/auth/calendar.events.readonly https://www.googleapis.com/auth/calendar.calendarlist.readonly";

        sealed class Access { public string Token; public DateTime Expires; }
        static readonly Dictionary<string, Access> tokens = new Dictionary<string, Access>();

        static string B64(byte[] b) { return Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_'); }
        static string Rand() { var b = new byte[32]; using (var r = RandomNumberGenerator.Create()) r.GetBytes(b); return B64(b); }
        static string Esc(string s) { return Uri.EscapeDataString(s); }
        static string Iso(DateTime utc) { return utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture); }

        static Dictionary<string, object> Json(string s)
        {
            return new JavaScriptSerializer { MaxJsonLength = 64 * 1024 * 1024 }.DeserializeObject(s) as Dictionary<string, object> ?? new Dictionary<string, object>();
        }
        static string Str(Dictionary<string, object> d, string k) { object v; return d != null && d.TryGetValue(k, out v) && v != null ? Convert.ToString(v, CultureInfo.InvariantCulture) : null; }
        static Dictionary<string, object> Obj(Dictionary<string, object> d, string k) { object v; return d != null && d.TryGetValue(k, out v) ? v as Dictionary<string, object> : null; }
        static IEnumerable<Dictionary<string, object>> Items(Dictionary<string, object> d, string k)
        {
            object v = null;
            if (d != null) d.TryGetValue(k, out v);
            var a = v as object[];
            return a == null ? Enumerable.Empty<Dictionary<string, object>>() : a.OfType<Dictionary<string, object>>();
        }

        /// <summary>Reads the client ID and secret from the JSON file Google Cloud offers for download.</summary>
        public static bool ReadClientFile(string path, out string id, out string secret)
        {
            id = secret = null;
            if (new FileInfo(path).Length > 65536) return false;
            try
            {
                var d = Obj(Json(File.ReadAllText(path)), "installed");
                id = Str(d, "client_id"); secret = Str(d, "client_secret");
            }
            catch (ArgumentException) { }
            return id != null && secret != null;
        }

        /// <summary>Opens the browser for consent and returns the connected account. Blocks; run in the background.</summary>
        public static Account SignIn(string clientId, string clientSecret, Action<string> openBrowser, CancellationToken cancel)
        {
            string verifier = Rand(), state = Rand(), challenge, code;
            using (var sha = SHA256.Create()) challenge = B64(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier)));
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Server.ExclusiveAddressUse = true;
            listener.Start();
            string redirect = "http://127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port;
            try
            {
                openBrowser(AuthUrl + "?response_type=code&client_id=" + Esc(clientId) + "&redirect_uri=" + Esc(redirect) + "&scope=" + Esc(Scope)
                    + "&state=" + state + "&code_challenge=" + challenge + "&code_challenge_method=S256&access_type=offline&prompt=" + Esc("consent select_account"));
                code = WaitForCode(listener, state, cancel);
            }
            finally { listener.Stop(); }

            Dictionary<string, object> t = Token("grant_type=authorization_code&code=" + Esc(code) + "&redirect_uri=" + Esc(redirect)
                + "&client_id=" + Esc(clientId) + "&client_secret=" + Esc(clientSecret) + "&code_verifier=" + verifier);
            string refresh = Str(t, "refresh_token");
            if (refresh == null) throw new SyncException("ErrRefused");
            var acc = new Account { Key = Guid.NewGuid().ToString("N"), Kind = "google", Secret = Store.Protect(refresh) };
            Remember(acc.Key, t);
            UpdateCalendars(acc, clientId, clientSecret);
            return acc;
        }

        static string WaitForCode(TcpListener l, string state, CancellationToken cancel)
        {
            DateTime deadline = DateTime.UtcNow.AddMinutes(5);
            while (true)
            {
                while (!l.Pending())
                {
                    if (cancel.IsCancellationRequested) throw new OperationCanceledException();
                    if (DateTime.UtcNow > deadline) throw new SyncException("ErrTimeout");
                    Thread.Sleep(100);
                }
                using (TcpClient c = l.AcceptTcpClient())
                {
                    try
                    {
                        c.ReceiveTimeout = c.SendTimeout = 5000;
                        NetworkStream s = c.GetStream();
                        var buf = new byte[8192];
                        int n = 0, k;
                        string head = "";
                        while (n < buf.Length && head.IndexOf("\r\n\r\n", StringComparison.Ordinal) < 0 && (k = s.Read(buf, n, buf.Length - n)) > 0) { n += k; head = Encoding.ASCII.GetString(buf, 0, n); }
                        string[] req = head.Split('\r')[0].Split(' ');
                        var q = new Dictionary<string, string>();
                        int qm = req.Length > 1 ? req[1].IndexOf('?') : -1;
                        if (req[0] == "GET" && qm >= 0)
                            foreach (string kv in req[1].Substring(qm + 1).Split('&')) { int e = kv.IndexOf('='); if (e > 0) q[kv.Substring(0, e)] = Uri.UnescapeDataString(kv.Substring(e + 1).Replace('+', ' ')); }
                        string st, code, err;
                        bool mine = q.TryGetValue("state", out st) && st == state;
                        q.TryGetValue("code", out code);
                        q.TryGetValue("error", out err);
                        string msg = !mine ? "Nothing to see here." : code != null ? Loc.T("WebOk") : Loc.T("WebCancelled");
                        byte[] html = Encoding.UTF8.GetBytes("<!doctype html><meta charset=utf-8><title>Better Meeting Notifications</title><body style='font:18px Segoe UI,sans-serif;margin:15vh auto;max-width:30em;text-align:center'>" + msg);
                        byte[] hd = Encoding.ASCII.GetBytes("HTTP/1.1 " + (mine ? "200 OK" : "404 Not Found") + "\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: " + html.Length
                            + "\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nConnection: close\r\n\r\n");
                        s.Write(hd, 0, hd.Length); s.Write(html, 0, html.Length);
                        if (!mine) continue; // favicon requests, or something else poking the port
                        if (code != null) return code;
                        throw new SyncException(err == "access_denied" ? "ErrNotGranted" : "ErrRefused");
                    }
                    catch (IOException) { }
                }
            }
        }

        static Dictionary<string, object> Token(string form)
        {
            try { return Json(Http.Send(TokenUrl, form, null, Http.ReadAll)); }
            catch (WebException e)
            {
                string err = null;
                try { err = Str(Json(Http.Body(e)), "error"); } catch (ArgumentException) { }
                if (err == "invalid_grant") throw new SyncException("ErrExpired", true);
                if (err == "invalid_client" || err == "unauthorized_client") throw new SyncException("ErrClient", true);
                throw;
            }
        }

        static void Remember(string key, Dictionary<string, object> t)
        {
            int sec;
            int.TryParse(Str(t, "expires_in"), out sec);
            lock (tokens) tokens[key] = new Access { Token = Str(t, "access_token"), Expires = DateTime.UtcNow.AddSeconds(Math.Max(60, sec) - 60) };
        }

        static string AccessToken(Account a, string id, string secret)
        {
            lock (tokens) { Access t; if (tokens.TryGetValue(a.Key, out t) && t.Expires > DateTime.UtcNow) return t.Token; }
            string refresh = Store.Unprotect(a.Secret);
            if (string.IsNullOrEmpty(refresh)) throw new SyncException("ErrUnreadable", true);
            Dictionary<string, object> r = Token("grant_type=refresh_token&refresh_token=" + Esc(refresh) + "&client_id=" + Esc(id) + "&client_secret=" + Esc(secret));
            Remember(a.Key, r);
            return Str(r, "access_token");
        }

        static Dictionary<string, object> Get(Account a, string id, string secret, string path)
        {
            try { return Json(Http.Send(ApiUrl + path, null, AccessToken(a, id, secret), Http.ReadAll)); }
            catch (WebException e)
            {
                var r = e.Response as HttpWebResponse;
                if (r != null && r.StatusCode == HttpStatusCode.Unauthorized) lock (tokens) tokens.Remove(a.Key);
                if (r != null && r.StatusCode == HttpStatusCode.Forbidden)
                    throw new SyncException(Http.Body(e).Contains("accessNotConfigured") ? "ErrApiOff" : "ErrDenied");
                throw;
            }
        }

        /// <summary>Refreshes the account's calendar list. Only its own (primary) calendar starts ticked.</summary>
        public static void UpdateCalendars(Account a, string id, string secret)
        {
            var list = new List<CalendarRef>();
            string page = null;
            do
            {
                var d = Get(a, id, secret, "users/me/calendarList?maxResults=250&fields=nextPageToken,items(id,summary,summaryOverride,primary,backgroundColor)" + (page == null ? "" : "&pageToken=" + Esc(page)));
                foreach (var c in Items(d, "items"))
                {
                    string cid = Str(c, "id");
                    if (cid == null) continue;
                    bool primary = Str(c, "primary") == "True";
                    if (primary) a.Email = cid;
                    CalendarRef old = a.Calendars.FirstOrDefault(x => x.Id == cid);
                    list.Add(new CalendarRef { Id = cid, Name = Str(c, "summaryOverride") ?? Str(c, "summary") ?? cid, Color = Str(c, "backgroundColor"), Show = old != null ? old.Show : primary });
                }
                page = Str(d, "nextPageToken");
            } while (page != null);
            a.Calendars = list.OrderByDescending(c => c.Id == a.Email).ThenBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        public static List<Meeting> Events(Account a, CalendarRef cal, string id, string secret, DateTime fromUtc, DateTime toUtc)
        {
            var res = new List<Meeting>();
            string page = null;
            do
            {
                var d = Get(a, id, secret, "calendars/" + Esc(cal.Id) + "/events?singleEvents=true&orderBy=startTime&maxResults=250&timeMin=" + Esc(Iso(fromUtc)) + "&timeMax=" + Esc(Iso(toUtc))
                    + "&fields=nextPageToken,items(id,iCalUID,status,summary,location,description,htmlLink,hangoutLink,eventType,start,end,attendees(self,responseStatus),conferenceData(entryPoints(entryPointType,uri)))"
                    + (page == null ? "" : "&pageToken=" + Esc(page)));
                foreach (var e in Items(d, "items"))
                {
                    string type = Str(e, "eventType");
                    if (Str(e, "status") == "cancelled" || type == "workingLocation" || type == "birthday") continue;
                    if (Items(e, "attendees").Any(x => Str(x, "self") == "True" && Str(x, "responseStatus") == "declined")) continue;
                    DateTimeOffset s, f;
                    if (!DateTimeOffset.TryParse(Str(Obj(e, "start"), "dateTime"), CultureInfo.InvariantCulture, DateTimeStyles.None, out s)
                        || !DateTimeOffset.TryParse(Str(Obj(e, "end"), "dateTime"), CultureInfo.InvariantCulture, DateTimeStyles.None, out f) || f <= s) continue; // all-day
                    string video = Items(Obj(e, "conferenceData"), "entryPoints").Where(x => Str(x, "entryPointType") == "video").Select(x => Str(x, "uri")).FirstOrDefault();
                    string web = Str(e, "htmlLink"), title = (Str(e, "summary") ?? "").Trim();
                    res.Add(new Meeting
                    {
                        Uid = Str(e, "iCalUID") ?? Str(e, "id") ?? "",
                        Title = title.Length > 0 ? title : Loc.T("NoTitle"),
                        StartUtc = s.UtcDateTime, EndUtc = f.UtcDateTime,
                        JoinUrl = Links.FindJoin(Str(e, "hangoutLink"), video, Str(e, "location"), Str(e, "description")),
                        WebUrl = web != null && Links.IsGoogle(web) ? web : null
                    });
                }
                page = Str(d, "nextPageToken");
            } while (page != null);
            return res;
        }

        /// <summary>Best effort: tells Google to forget the sign-in when an account is removed.</summary>
        public static void Revoke(Account a)
        {
            lock (tokens) tokens.Remove(a.Key);
            string t = Store.Unprotect(a.Secret);
            if (string.IsNullOrEmpty(t)) return;
            try { Http.Send(RevokeUrl, "token=" + Esc(t), null, Http.ReadAll); } catch (Exception e) { Log.Write("revoke: " + e.GetType().Name); }
        }
    }
}
