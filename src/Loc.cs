using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace BetterMeetingNotifications
{
    /// <summary>Every visible text in ten languages, from ui/Strings.txt. XAML reads them as {DynamicResource L.Key}.</summary>
    static class Loc
    {
        public static readonly string[] Codes = { "en", "es", "pt-BR", "de", "fr", "it", "ru", "ja", "ko", "zh-Hans" };
        public static readonly string[] Names = { "English", "Español", "Português (Brasil)", "Deutsch", "Français", "Italiano", "Русский", "日本語", "한국어", "简体中文" };
        static readonly Dictionary<string, string[]> all = Read();
        static volatile int index;

        public static int Index { get { return index; } }
        public static CultureInfo Culture { get { return CultureInfo.GetCultureInfo(Codes[index]); } }
        public static IEnumerable<string> Keys { get { return all.Keys; } }

        /// <summary>Empty = follow the Windows display language.</summary>
        public static void Apply(string code) { index = Resolve(string.IsNullOrEmpty(code) ? CultureInfo.CurrentUICulture.Name : code); }

        public static int Resolve(string name)
        {
            int i = Array.FindIndex(Codes, c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase));
            if (i < 0) i = Array.FindIndex(Codes, c => c.Split('-')[0] == name.Split('-')[0].ToLowerInvariant());
            return Math.Max(0, i);
        }

        public static string T(string key) { string[] v; return all.TryGetValue(key, out v) ? v[index] : key; }
        public static string F(string key, object arg) { return string.Format(CultureInfo.CurrentCulture, T(key), arg); }

        /// <summary>Text for an error code such as "ErrOffline" or "ErrServer:503".</summary>
        public static string Error(string code)
        {
            int i = code.IndexOf(':');
            return i < 0 ? T(code) : F(code.Substring(0, i), code.Substring(i + 1));
        }

        static Dictionary<string, string[]> Read()
        {
            var d = new Dictionary<string, string[]>();
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("Strings.txt"))
            using (var r = new StreamReader(s, Encoding.UTF8))
            {
                string l;
                while ((l = r.ReadLine()) != null)
                {
                    if (l.Length == 0 || l[0] == '#') continue;
                    string[] p = l.Replace("\\n", "\n").Split('|');
                    if (p.Length != Codes.Length + 1) throw new InvalidDataException("Strings.txt: " + p[0]);
                    d.Add(p[0], p.Skip(1).ToArray());
                }
            }
            return d;
        }
    }
}
