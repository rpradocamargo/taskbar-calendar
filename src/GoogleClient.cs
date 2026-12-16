using System.IO;
using System.Reflection;

namespace BetterMeetingNotifications
{
    /// <summary>
    /// The app's own registration at Google, so that people only have to sign in. It comes from google-client.txt (line 1: client ID,
    /// line 2: client secret), which is not in the repository; the official builds embed it. A desktop app cannot keep this "secret",
    /// and Google does not rely on it: it identifies the app and opens nobody's calendar. Sign-ins use PKCE.
    /// https://developers.google.com/identity/protocols/oauth2/native-app
    /// </summary>
    static class GoogleClient
    {
        public static string Id = "", Secret = "";

        static GoogleClient()
        {
            Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("google-client.txt");
            if (s == null) return;
            using (var r = new StreamReader(s)) { Id = (r.ReadLine() ?? "").Trim(); Secret = (r.ReadLine() ?? "").Trim(); }
        }
    }
}
