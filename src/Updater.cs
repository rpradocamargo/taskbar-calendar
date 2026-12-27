using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

namespace TaskbarCalendar
{
    /// <summary>
    /// Keeps the GitHub version up to date. The Store version is updated by the Store and never runs this.
    /// A new file replaces the running one only if it comes from the project's latest release over https, matches the SHA-256
    /// GitHub publishes for it, carries the version it claims, is newer, and starts (--check).
    /// </summary>
    static class Updater
    {
        public sealed class Release { public Version Version; public string Url, Sha256; }

        const string Asset = "TaskbarCalendar.exe";
        public static string Api = "https://api.github.com/repos/rpradocamargo/taskbar-calendar/releases/latest";
        public static string Downloads = "https://github.com/rpradocamargo/taskbar-calendar/releases/download/";
        public static bool Available = !Startup.IsPackaged;
        // Read once: after the swap the running file has another name.
        public static readonly string Exe = Process.GetCurrentProcess().MainModule.FileName;

        public static Version Current { get { Version v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version; return new Version(v.Major, v.Minor, v.Build); } }

        /// <summary>The release described by GitHub's answer, or null when it isn't one this app can use.</summary>
        public static Release Parse(string json)
        {
            var d = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string, object>;
            object tag, assets;
            if (d == null || !d.TryGetValue("tag_name", out tag) || !d.TryGetValue("assets", out assets) || !(assets is object[])) return null;
            Match m = Regex.Match(tag as string ?? "", @"^v(\d{1,5}\.\d{1,5}\.\d{1,5})$");
            if (!m.Success) return null;
            foreach (var a in ((object[])assets).OfType<Dictionary<string, object>>())
            {
                object name, digest;
                if (!a.TryGetValue("name", out name) || (name as string) != Asset || !a.TryGetValue("digest", out digest)) continue;
                Match h = Regex.Match(digest as string ?? "", "^sha256:([0-9a-f]{64})$");
                if (h.Success) return new Release { Version = new Version(m.Groups[1].Value), Url = Downloads + m.Value + "/" + Asset, Sha256 = h.Groups[1].Value };
            }
            return null;
        }

        /// <summary>Downloads a newer release next to the app and checks it. Returns true when it is ready to replace the running one.</summary>
        public static bool Fetch(string exe, Version current, Func<string, Version, bool> accept)
        {
            Release r = Parse(Http.Send(Api, null, null, Http.ReadAll));
            if (r == null || r.Version <= current) return false;
            string file = exe + ".new";
            bool ok = false;
            try
            {
                string sha = Http.Send(r.Url, null, null, s =>
                {
                    using (var f = new FileStream(file, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
                    {
                        s.CopyTo(f);
                        f.Position = 0;
                        using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
                    }
                });
                if (sha != r.Sha256) Log.Write("update " + r.Version + ": wrong checksum");
                else if (!accept(file, r.Version)) Log.Write("update " + r.Version + ": did not pass the check");
                else ok = true;
                return ok;
            }
            finally { if (!ok) Delete(file); }
        }

        /// <summary>The file says it is that version, and starts.</summary>
        public static bool Works(string file, Version version)
        {
            FileVersionInfo i = FileVersionInfo.GetVersionInfo(file);
            if (i.ProductName != "Taskbar Calendar" || new Version(i.FileMajorPart, i.FileMinorPart, i.FileBuildPart) != version) return false;
            using (Process p = Process.Start(new ProcessStartInfo(file, "--check") { UseShellExecute = false }))
            {
                if (p.WaitForExit(30000)) return p.ExitCode == 0;
                p.Kill();
                return false;
            }
        }

        /// <summary>Windows lets a running program be renamed, not overwritten. If the second step fails, the first is undone.</summary>
        public static bool Swap(string exe)
        {
            string old = exe + ".old", fresh = exe + ".new";
            if (!File.Exists(fresh) || !Delete(old)) return false;
            try { File.Move(exe, old); }
            catch (Exception e) { if (!FileProblem(e)) throw; Log.Write("update: " + e.GetType().Name); return false; }
            try { File.Move(fresh, exe); return true; }
            catch (Exception e)
            {
                File.Move(old, exe);
                if (!FileProblem(e)) throw;
                Log.Write("update: " + e.GetType().Name);
                return false;
            }
        }

        /// <summary>Starts the new version. If Windows refuses, the previous one comes back.</summary>
        public static void Relaunch(string exe)
        {
            try { using (Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false })) { } }
            catch (System.ComponentModel.Win32Exception e)
            {
                Log.Write("update start: " + e.NativeErrorCode);
                if (!Delete(exe)) return;
                File.Move(exe + ".old", exe);
                using (Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false })) { }
            }
        }

        /// <summary>Removes what an update left behind. The previous version may still be closing.</summary>
        public static void CleanUp(string exe)
        {
            Delete(exe + ".new");
            for (int i = 0; i < 20 && !Delete(exe + ".old"); i++) Thread.Sleep(500);
        }

        public static bool FileProblem(Exception e) { return e is IOException || e is UnauthorizedAccessException; }

        static bool Delete(string file)
        {
            try { File.Delete(file); return true; }
            catch (Exception e) { if (!FileProblem(e)) throw; return false; }
        }
    }
}
