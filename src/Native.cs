using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace BetterMeetingNotifications
{
    /// <summary>Win32 declarations used by the widget. No hooks and no code injection into other processes.</summary>
    static class Native
    {
        [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; public POINT(int x, int y) { X = x; Y = y; } }
        [StructLayout(LayoutKind.Sequential)] public struct SIZE { public int W, H; public SIZE(int w, int h) { W = w; H = h; } }
        [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct BLENDFUNCTION { public byte Op, Flags, Alpha, Format; }
        [StructLayout(LayoutKind.Sequential)] public struct TRACKMOUSEEVENT { public int cbSize, dwFlags; public IntPtr hwnd; public int dwHoverTime; }

        public const int WS_CHILD = 0x40000000, WS_VISIBLE = 0x10000000, WS_CLIPSIBLINGS = 0x04000000;
        public const int WS_EX_LAYERED = 0x80000, WS_EX_NOACTIVATE = 0x08000000, WS_EX_TOOLWINDOW = 0x80;
        public const int WM_DESTROY = 2, WM_SETTINGCHANGE = 0x1A, WM_DISPLAYCHANGE = 0x7E, WM_MOUSEMOVE = 0x200, WM_LBUTTONUP = 0x202,
                         WM_RBUTTONUP = 0x205, WM_MOUSELEAVE = 0x2A3, WM_MOUSEACTIVATE = 0x21;
        public const uint SWP_NOSIZE = 1, SWP_NOMOVE = 2, SWP_NOACTIVATE = 0x10, SWP_SHOWWINDOW = 0x40, SWP_HIDEWINDOW = 0x80;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int RegisterWindowMessage(string s);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern int GetDpiForWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern int GetDpiForSystem();
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT t);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, IntPtr pos, ref SIZE size, IntPtr src, ref POINT srcPos, int key, ref BLENDFUNCTION bf, int flags);
        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int index);
        [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr h, int index, int value);
        [DllImport("shell32.dll")] public static extern int SHQueryUserNotificationState(out int state);
        [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] public static extern int SetWindowTheme(IntPtr h, string app, string ids);
        [DllImport("icu.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        public static extern int ucal_getWindowsTimeZoneID(string id, int len, StringBuilder win, int cap, ref int status);

        /// <summary>Paints a per-pixel-alpha bitmap as the whole content of a layered window.</summary>
        public static bool SetLayeredBitmap(IntPtr hwnd, Bitmap bmp)
        {
            IntPtr screen = GetDC(IntPtr.Zero), mem = CreateCompatibleDC(screen), hb = IntPtr.Zero, old = IntPtr.Zero;
            try
            {
                hb = bmp.GetHbitmap(Color.FromArgb(0));
                old = SelectObject(mem, hb);
                var size = new SIZE(bmp.Width, bmp.Height);
                var zero = new POINT(0, 0);
                var bf = new BLENDFUNCTION { Op = 0, Flags = 0, Alpha = 255, Format = 1 };
                return UpdateLayeredWindow(hwnd, screen, IntPtr.Zero, ref size, mem, ref zero, 0, ref bf, 2);
            }
            finally
            {
                if (hb != IntPtr.Zero) { SelectObject(mem, old); DeleteObject(hb); }
                DeleteDC(mem);
                ReleaseDC(IntPtr.Zero, screen);
            }
        }
    }

    // Minimal UI Automation (read-only) used to ask the taskbar where its buttons are.
    // Only the leading vtable slots are declared; unused ones are placeholders that keep the order.
    [ComImport, Guid("30cbe57d-d9d0-452a-ab13-7ac5ac4825ee"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomation
    {
        void _CompareElements(); void _CompareRuntimeIds(); void _GetRootElement();
        [return: MarshalAs(UnmanagedType.Interface)] IUIAutomationElement ElementFromHandle(IntPtr hwnd);
        void _ElementFromPoint(); void _GetFocusedElement(); void _GetRootElementBuildCache(); void _ElementFromHandleBuildCache();
        void _ElementFromPointBuildCache(); void _GetFocusedElementBuildCache(); void _CreateTreeWalker(); void _ControlViewWalker();
        void _ContentViewWalker(); void _RawViewWalker(); void _RawViewCondition(); void _ControlViewCondition(); void _ContentViewCondition();
        void _CreateCacheRequest(); void _CreateTrueCondition(); void _CreateFalseCondition();
        [return: MarshalAs(UnmanagedType.IUnknown)] object CreatePropertyCondition(int propertyId, [MarshalAs(UnmanagedType.Struct)] object value);
    }

    [ComImport, Guid("d22108aa-8ac5-49a5-837b-37bbb3d7591e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomationElement
    {
        void _SetFocus(); void _GetRuntimeId();
        [return: MarshalAs(UnmanagedType.Interface)] IUIAutomationElement FindFirst(int scope, [MarshalAs(UnmanagedType.IUnknown)] object condition);
        void _FindAll(); void _FindFirstBuildCache(); void _FindAllBuildCache(); void _BuildUpdatedCache();
        [return: MarshalAs(UnmanagedType.Struct)] object GetCurrentPropertyValue(int propertyId);
    }

    /// <summary>Where the widget may go, in screen pixels.</summary>
    struct Slot
    {
        public IntPtr Taskbar; public Rectangle Bar; public int Left, Right; public bool AlignRight; public int Dpi;
        public bool Same(Slot o) { return Taskbar == o.Taskbar && Bar == o.Bar && Left == o.Left && Right == o.Right && AlignRight == o.AlignRight && Dpi == o.Dpi; }
    }

    /// <summary>Finds free taskbar space. Call from a background thread: it talks to Explorer.</summary>
    sealed class TaskbarProbe
    {
        const int PropBounds = 30001, PropAutomationId = 30011, ScopeDescendants = 4;
        readonly IUIAutomation uia;
        readonly object condStart, condWidgets;
        IUIAutomationElement start_, widgets_;
        IntPtr knownBar;
        int age;

        public TaskbarProbe()
        {
            uia = (IUIAutomation)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("ff48dba4-60ef-4201-aa87-54103eef594e")));
            condStart = uia.CreatePropertyCondition(PropAutomationId, "StartButton");
            condWidgets = uia.CreatePropertyCondition(PropAutomationId, "WidgetsButton");
        }

        public bool TryMeasure(out Slot slot)
        {
            slot = new Slot();
            IntPtr bar = Native.FindWindow("Shell_TrayWnd", null);
            Native.RECT r;
            if (bar == IntPtr.Zero || !Native.GetWindowRect(bar, out r)) return false;
            slot.Taskbar = bar;
            slot.Bar = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
            slot.Dpi = Native.GetDpiForWindow(bar);
            if (slot.Dpi <= 0) slot.Dpi = 96;

            // Searching the taskbar is the costly part, so found buttons are kept and only re-read; search again now and then.
            if (bar != knownBar || start_ == null || ++age >= 20)
            {
                Release(ref start_); Release(ref widgets_);
                IUIAutomationElement root = uia.ElementFromHandle(bar);
                try { start_ = root.FindFirst(ScopeDescendants, condStart); widgets_ = root.FindFirst(ScopeDescendants, condWidgets); }
                finally { Release(ref root); }
                knownBar = bar; age = 0;
            }
            Rectangle start, widgets;
            bool hasStart = Bounds(start_, out start), hasWidgets = Bounds(widgets_, out widgets);
            if (!hasStart) { Release(ref start_); return false; }

            int gap = 8 * slot.Dpi / 96, mid = slot.Bar.Left + slot.Bar.Width / 2;
            if (start.Left - slot.Bar.Left > 60 * slot.Dpi / 96)
            {   // Centred icons: the free area is between the weather button (if any) and Start.
                slot.Left = hasWidgets && widgets.Left < start.Left ? widgets.Right + gap : slot.Bar.Left + gap;
                slot.Right = start.Left - gap;
            }
            else
            {   // Left-aligned icons: sit against the notification area instead.
                Native.RECT t;
                IntPtr tray = Native.FindWindowEx(bar, IntPtr.Zero, "TrayNotifyWnd", null);
                if (tray == IntPtr.Zero || !Native.GetWindowRect(tray, out t)) return false;
                slot.Right = (hasWidgets && widgets.Left > mid ? Math.Min(widgets.Left, t.Left) : t.Left) - gap;
                slot.Left = mid;
                slot.AlignRight = true;
            }
            return true;
        }

        static bool Bounds(IUIAutomationElement e, out Rectangle r)
        {
            r = Rectangle.Empty;
            var d = e == null ? null : e.GetCurrentPropertyValue(PropBounds) as double[];
            if (d == null || d.Length < 4 || d[2] < 1 || d[3] < 1) return false;
            r = new Rectangle((int)d[0], (int)d[1], (int)d[2], (int)d[3]);
            return true;
        }

        static void Release(ref IUIAutomationElement e) { if (e != null) Marshal.ReleaseComObject(e); e = null; }
    }
}
