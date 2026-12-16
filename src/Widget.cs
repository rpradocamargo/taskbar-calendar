using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace BetterMeetingNotifications
{
    /// <summary>What the taskbar shows.</summary>
    sealed class WidgetView
    {
        public string Title = "", Detail = "";
        public Color Bar = Color.Gray;
        public int Urgency; // 0 normal, 1 starting soon, 2 in progress
        public bool Same(WidgetView o) { return o != null && Title == o.Title && Detail == o.Detail && Bar == o.Bar && Urgency == o.Urgency; }
    }

    /// <summary>
    /// The strip on the taskbar: a transparent child window of the taskbar itself, so it hides, moves and
    /// goes behind full-screen apps together with it. Windows destroys it if Explorer restarts; the owner re-creates it.
    /// </summary>
    sealed class Widget : NativeWindow, IDisposable
    {
        public event Action Clicked, RightClicked;

        Slot slot;
        WidgetView view = new WidgetView();
        bool hover, pressedOpen, light;
        Font title, detail;
        int fontDpi;

        public bool Alive { get { return Handle != IntPtr.Zero && Native.IsWindow(Handle); } }
        public Rectangle ScreenBounds { get; private set; }

        public void Attach(Slot s)
        {
            if (Alive && s.Taskbar != slot.Taskbar) DestroyHandle();
            if (!Alive)
            {
                if (Handle != IntPtr.Zero) ReleaseHandle();
                CreateHandle(new CreateParams
                {
                    Caption = "BetterMeetingNotifications",
                    Parent = s.Taskbar,
                    Style = Native.WS_CHILD | Native.WS_CLIPSIBLINGS,
                    ExStyle = Native.WS_EX_LAYERED | Native.WS_EX_NOACTIVATE,
                    X = 0, Y = 0, Width = 1, Height = 1
                });
            }
            slot = s;
            Render();
        }

        public void Update(WidgetView v, bool lightTheme, bool open)
        {
            if (v.Same(view) && light == lightTheme && pressedOpen == open) return;
            view = v; light = lightTheme; pressedOpen = open;
            if (Alive) Render();
        }

        int Px(float v) { return (int)Math.Round(v * slot.Dpi / 96f); }

        void Render()
        {
            if (fontDpi != slot.Dpi)
            {
                DisposeFonts();
                title = new Font("Segoe UI", Px(12), FontStyle.Regular, GraphicsUnit.Pixel);
                detail = new Font("Segoe UI", Px(12), FontStyle.Regular, GraphicsUnit.Pixel);
                fontDpi = slot.Dpi;
            }
            int avail = Math.Min(slot.Right - slot.Left, Px(340)), h = slot.Bar.Height - Px(8);
            if (avail < Px(90) || h < Px(20) || view.Title.Length == 0)
            {
                Native.SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE | Native.SWP_HIDEWINDOW);
                ScreenBounds = Rectangle.Empty;
                return;
            }

            int textX = Px(16), padR = Px(10), w;
            using (var fmt = new StringFormat(StringFormat.GenericTypographic))
            {
                fmt.Trimming = StringTrimming.EllipsisCharacter;
                fmt.FormatFlags |= StringFormatFlags.NoWrap;
                using (var probe = new Bitmap(1, 1))
                using (var g = Graphics.FromImage(probe))
                {
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    float tw = Math.Max(g.MeasureString(view.Title, title, 10000, fmt).Width, g.MeasureString(view.Detail, detail, 10000, fmt).Width);
                    w = Math.Min(avail, textX + (int)Math.Ceiling(tw) + Px(2) + padR);
                }
                using (var bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
                {
                    using (var g = Graphics.FromImage(bmp)) Paint(g, w, h, textX, padR, fmt);
                    int x = slot.AlignRight ? slot.Right - w : slot.Left, y = slot.Bar.Top + (slot.Bar.Height - h) / 2;
                    ScreenBounds = new Rectangle(x, y, w, h);
                    Native.SetWindowPos(Handle, IntPtr.Zero, x - slot.Bar.Left, y - slot.Bar.Top, w, h, Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
                    Native.SetLayeredBitmap(Handle, bmp);
                }
            }
        }

        void Paint(Graphics g, int w, int h, int textX, int padR, StringFormat fmt)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            // Alpha 1 keeps the whole strip clickable while looking transparent.
            Color fill = !hover && !pressedOpen ? Color.FromArgb(1, 128, 128, 128)
                       : light ? Color.FromArgb(150, 255, 255, 255) : Color.FromArgb(22, 255, 255, 255);
            using (var path = Round(new RectangleF(0, 0, w - 1, h - 1), Px(4)))
            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            using (var path = Round(new RectangleF(Px(7), Px(6), Px(3), h - Px(12)), Px(3) / 2f))
            using (var b = new SolidBrush(view.Bar)) g.FillPath(b, path);

            Color fg = light ? Color.FromArgb(0x1a, 0x1a, 0x1a) : Color.White;
            Color dim = view.Urgency == 1 ? (light ? Color.FromArgb(0x9d, 0x5d, 0x00) : Color.FromArgb(0xff, 0xc8, 0x3d))
                      : view.Urgency == 2 ? (light ? Color.FromArgb(0x0f, 0x7b, 0x0f) : Color.FromArgb(0x6c, 0xcb, 0x5f))
                      : light ? Color.FromArgb(0x5d, 0x5d, 0x5d) : Color.FromArgb(0xc8, 0xc8, 0xc8);
            float lh = Px(16), top = (h - 2 * lh) / 2f;
            using (var b = new SolidBrush(fg)) g.DrawString(view.Title, title, b, new RectangleF(textX, top, w - textX - padR + Px(2), lh), fmt);
            using (var b = new SolidBrush(dim)) g.DrawString(view.Detail, detail, b, new RectangleF(textX, top + lh, w - textX - padR + Px(2), lh), fmt);
        }

        public static GraphicsPath Round(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            float d = Math.Max(1f, rad * 2);
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case Native.WM_MOUSEACTIVATE:
                    m.Result = (IntPtr)3; // MA_NOACTIVATE
                    return;
                case Native.WM_MOUSEMOVE:
                    if (!hover)
                    {
                        hover = true;
                        var t = new Native.TRACKMOUSEEVENT { dwFlags = 2, hwnd = Handle };
                        t.cbSize = System.Runtime.InteropServices.Marshal.SizeOf(t);
                        Native.TrackMouseEvent(ref t);
                        Render();
                    }
                    break;
                case Native.WM_MOUSELEAVE:
                    hover = false;
                    Render();
                    break;
                case Native.WM_LBUTTONUP:
                    if (Clicked != null) Clicked();
                    break;
                case Native.WM_RBUTTONUP:
                    if (RightClicked != null) RightClicked();
                    break;
            }
            base.WndProc(ref m);
        }

        void DisposeFonts()
        {
            if (title != null) title.Dispose();
            if (detail != null) detail.Dispose();
        }

        public void Dispose()
        {
            if (Alive) DestroyHandle();
            DisposeFonts();
        }
    }
}
