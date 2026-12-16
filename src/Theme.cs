using System.Drawing;
using System.Globalization;

namespace BetterMeetingNotifications
{
    /// <summary>Windows theme settings and the colours of the right-click menu. The windows use ui/Dark.xaml and ui/Light.xaml.</summary>
    sealed class Theme
    {
        public bool Light;
        public Color Card, Text, Line, Accent;

        static bool Reg(string name)
        {
            object v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", name, 0);
            return v is int && (int)v == 1;
        }
        public static bool TaskbarLight { get { return Reg("SystemUsesLightTheme"); } }
        public static bool AppsLight { get { return Reg("AppsUseLightTheme"); } }

        public static Theme For(bool light)
        {
            return light ? new Theme { Light = true, Card = C(0xf9f9f9), Text = C(0x1a1a1a), Line = C(0xe0e0e0), Accent = C(0x0f7b3f) }
                         : new Theme { Card = C(0x2c2c2c), Text = C(0xffffff), Line = C(0x3d3d3d), Accent = C(0x5ee38a) };
        }
        static Color C(int rgb) { return Color.FromArgb(255, Color.FromArgb(rgb)); }

        public static Color Parse(string hex, Color fallback)
        {
            int v;
            return hex != null && hex.Length == 7 && int.TryParse(hex.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v) ? C(v) : fallback;
        }
    }
}
