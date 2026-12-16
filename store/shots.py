"""Builds Shots.cs, renders every language and composes the Store screenshots and README images (needs Pillow)."""
import os, subprocess, sys, tempfile
from PIL import Image, ImageDraw, ImageFilter, ImageFont
from listings import LISTINGS

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
W, H, BAR = 1920, 1080, 96
FONTS = {"ja": "YuGothB.ttc", "ko": "malgunbd.ttf", "zh-Hans": "msyhbd.ttc"}

def build(exe):
    net = os.path.join(os.environ["WINDIR"], r"Microsoft.NET\Framework64\v4.0.30319")
    refs = ["System", "System.Core", "System.Xml", "System.Drawing", "System.Windows.Forms", "System.Security", "System.Web.Extensions", "System.Xaml"]
    wpf = ["PresentationCore", "PresentationFramework", "WindowsBase", "WindowsFormsIntegration", "UIAutomationProvider", "UIAutomationTypes"]
    files = lambda d: [os.path.join(ROOT, d, f) for f in os.listdir(os.path.join(ROOT, d))]
    subprocess.run([os.path.join(net, "csc.exe"), "/nologo", "/utf8output", "/codepage:65001", "/nowarn:0649", "/optimize+", "/out:" + exe, "/main:Shots",
        "/win32manifest:" + os.path.join(ROOT, "app.manifest"), "/resource:%s,icon.ico" % os.path.join(ROOT, "icon.ico")]
        + ["/r:%s.dll" % r for r in refs] + ["/r:" + os.path.join(net, "WPF", r + ".dll") for r in wpf]
        + ["/resource:%s,%s" % (f, os.path.basename(f)) for f in files("ui")] + files("src") + [os.path.join(ROOT, "store", "Shots.cs")], check=True)

def backdrop():
    im = Image.new("RGB", (W, H), "#0b0f0d")
    glow = Image.new("RGB", (W, H)); d = ImageDraw.Draw(glow)
    d.ellipse((-500, 350, 900, 1500), fill="#14532f"); d.ellipse((1300, -500, 2400, 400), fill="#0f3d24")
    im = Image.blend(im, Image.composite(glow, im, Image.new("L", (W, H), 255)).filter(ImageFilter.GaussianBlur(220)), .75)
    return im

def taskbar(im, widget):
    d = ImageDraw.Draw(im)
    d.rectangle((0, H - BAR, W, H), fill="#1b1f1d"); d.line((0, H - BAR, W, H - BAR), fill="#2c332f", width=2)
    im.paste(widget, (28, H - BAR + 8), widget)
    for i in range(7): d.rounded_rectangle((760 + i * 64, H - BAR + 28, 800 + i * 64, H - BAR + 68), 9, fill="#333b37")

def text(im, s, xy, size, lang, center=False):
    f = ImageFont.truetype(FONTS.get(lang, "seguisb.ttf"), size); d = ImageDraw.Draw(im)
    room = (W - 120) if center else (W - xy[0] - 60)
    while max(d.textlength(l, f) for l in s.split("\n")) > room: size -= 2; f = f.font_variant(size=size)
    d.multiline_text(xy, s, "white", f, anchor="ma" if center else "lm", align="center" if center else "left", spacing=size * .3)

def window(im, path, x, y, scale=1.0):
    p = Image.open(path).convert("RGBA")
    if scale != 1: p = p.resize((round(p.width * scale), round(p.height * scale)), Image.LANCZOS)
    mask = Image.new("L", p.size); ImageDraw.Draw(mask).rounded_rectangle((0, 0, p.width - 1, p.height - 1), 16, fill=255)
    sh = Image.new("RGBA", im.size); ImageDraw.Draw(sh).rounded_rectangle((x, y + 14, x + p.width, y + p.height + 14), 20, fill=(0, 0, 0, 170))
    im.paste(Image.new("RGB", im.size), (0, 0), sh.filter(ImageFilter.GaussianBlur(26)).getchannel("A")); im.paste(p, (x, y), mask)
    return p.size

def compose(src, lang, caps, out):
    r = lambda n: os.path.join(src, n)
    for i, (pop, wid) in enumerate((("flyout-dark.png", "widget.png"), ("reminder.png", "widget-soon.png"))):
        im = backdrop(); taskbar(im, Image.open(r(wid)).convert("RGBA")); p = Image.open(r(pop)).convert("RGBA")
        im.paste(p, (4, H - BAR - p.height), p); text(im, caps[i], (800, 480), 88, lang); im.save(os.path.join(out, ("1-taskbar", "2-notification")[i] + ".png"), optimize=True)
    im = backdrop(); text(im, caps[2], (W // 2, 50), 56, lang, True)
    s = min(.92, 880 / Image.open(r("window-dark.png")).height)
    w = round(880 * s); window(im, r("window-dark.png"), W // 2 - w - 40, 160, s); window(im, r("window-light.png"), W // 2 + 40, 160, s)
    im.save(os.path.join(out, "3-calendars.png"), optimize=True)

with tempfile.TemporaryDirectory() as tmp:
    exe = os.path.join(tmp, "shots.exe"); build(exe)
    for lang in sys.argv[1:] or LISTINGS:
        x, src, out = LISTINGS[lang], os.path.join(tmp, lang), os.path.join(ROOT, "store", "screenshots", lang)
        os.makedirs(out, exist_ok=True); subprocess.run([exe, src, lang] + x["demo"], check=True); compose(src, lang, x["shots"], out); print(lang)
        if lang == "en":
            for t in ("dark", "light"): Image.open(os.path.join(src, "window-%s.png" % t)).save(os.path.join(ROOT, "docs", "window-%s.png" % t), optimize=True)
            Image.open(os.path.join(out, "1-taskbar.png")).resize((1440, 810), Image.LANCZOS).save(os.path.join(ROOT, "docs", "taskbar.png"), optimize=True)
