using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace TaskbarCalendar
{
    public sealed class CalendarRef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public bool Show { get; set; }
    }

    public sealed class Account
    {
        public string Key { get; set; }          // random id, used to refer to the account
        public string Kind { get; set; }         // "ics" or "google"
        public string Email { get; set; }
        public string Secret { get; set; }       // feed link or refresh token, encrypted with DPAPI
        public List<CalendarRef> Calendars { get; set; }
        public Account() { Calendars = new List<CalendarRef>(); }
    }

    public sealed class Settings
    {
        public List<Account> Accounts { get; set; }
        public string Pinned { get; set; }       // calendar shown on the taskbar, "" = all ticked calendars
        public string Language { get; set; }     // "" = follow Windows
        public string Theme { get; set; }        // "dark", "light" or "" = follow Windows
        public int NotifyMinutes { get; set; }   // before the start; 0 = at the start, -1 = never
        public bool AutoUpdate { get; set; }     // GitHub version only
        public Settings() { NotifyMinutes = 5; AutoUpdate = true; Accounts = new List<Account>(); Pinned = ""; }

        public static string KeyOf(Account a, CalendarRef c) { return a.Key + "|" + c.Id; }

        public CalendarRef Find(string key)
        {
            foreach (Account a in Accounts) foreach (CalendarRef c in a.Calendars) if (KeyOf(a, c) == key) return c;
            return null;
        }

        public IEnumerable<string> ShownKeys()
        {
            return Accounts.SelectMany(a => a.Calendars.Where(c => c.Show || KeyOf(a, c) == Pinned).Select(c => KeyOf(a, c)));
        }

        public Settings Copy()
        {
            var j = new JavaScriptSerializer();
            return j.Deserialize<Settings>(j.Serialize(this));
        }
    }

    static class Store
    {
        public static string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TaskbarCalendar");
        static string FilePath { get { return Path.Combine(Dir, "settings.json"); } }
        // Keeps the app's first name: changing it would make saved sign-ins unreadable.
        static readonly byte[] Entropy = Encoding.UTF8.GetBytes("BetterMeetingNotifications.v1");

        /// <summary>Up to 1.1.1 the app was called Better Meeting Notifications: takes over its settings folder.</summary>
        public static void Adopt(string oldDir)
        {
            try { if (!Directory.Exists(Dir) && Directory.Exists(oldDir)) Directory.Move(oldDir, Dir); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>True until something has been saved: the first start, when the window should open by itself.</summary>
        public static bool FirstRun { get { return !File.Exists(FilePath); } }

        public static string Protect(string s)
        {
            return string.IsNullOrEmpty(s) ? "" : Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(s), Entropy, DataProtectionScope.CurrentUser));
        }

        /// <summary>Null when the value was encrypted by another Windows user or PC.</summary>
        public static string Unprotect(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            try { return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(s), Entropy, DataProtectionScope.CurrentUser)); }
            catch (CryptographicException) { return null; }
            catch (FormatException) { return null; }
        }

        public static Settings Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new Settings();
                var s = new JavaScriptSerializer().Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
                s.Accounts = (s.Accounts ?? new List<Account>()).Where(a => a != null && a.Key != null && a.Calendars != null).ToList();
                s.Pinned = s.Pinned ?? "";
                return s;
            }
            catch (Exception e)
            {
                Log.Write("settings unreadable, kept as settings.bad.json: " + e.GetType().Name);
                try { File.Copy(FilePath, FilePath.Replace(".json", ".bad.json"), true); } catch (IOException) { }
                return new Settings();
            }
        }

        public static void Save(Settings s)
        {
            Directory.CreateDirectory(Dir);
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, new JavaScriptSerializer().Serialize(s));
            if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null); else File.Move(tmp, FilePath);
        }
    }

    /// <summary>Small local log. Never receives links, tokens or meeting details.</summary>
    static class Log
    {
        static readonly object gate = new object();
        public static void Write(string msg)
        {
            try
            {
                lock (gate)
                {
                    Directory.CreateDirectory(Store.Dir);
                    string f = Path.Combine(Store.Dir, "log.txt");
                    if (File.Exists(f) && new FileInfo(f).Length > 256 * 1024) File.Delete(f);
                    File.AppendAllText(f, DateTime.Now.ToString("s") + " " + msg + Environment.NewLine);
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
