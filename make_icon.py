"""Draws icon.svg, icon.ico, ui/logo.png and the Store images (needs Pillow and Chrome). Only needed to change the icon."""
import os, subprocess, tempfile
from PIL import Image
os.chdir(os.path.dirname(os.path.abspath(__file__)))
CHROME = os.environ.get("CHROME", r"C:\Program Files\Google\Chrome\Application\chrome.exe")

def svg(m, band, hands, w):
    """A calendar page with clock hands. m: margin, band: height of the header, w: thickness of the hands."""
    n = 1024 - 2 * m; r = round(n * .24)
    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1024 1024" width="1024" height="1024">
<defs>
<linearGradient id="page" x1=".15" y1="0" x2=".8" y2="1"><stop offset="0" stop-color="#5be88f"/><stop offset=".5" stop-color="#12b494"/><stop offset="1" stop-color="#0a6f9e"/></linearGradient>
<linearGradient id="band" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#a6fabf"/><stop offset="1" stop-color="#4fe3b0"/></linearGradient>
<linearGradient id="hands" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff"/><stop offset="1" stop-color="#e2f6f0"/></linearGradient>
<clipPath id="shape"><rect x="{m}" y="{m}" width="{n}" height="{n}" rx="{r}"/></clipPath>
</defs>
<g clip-path="url(#shape)"><rect x="{m}" y="{m}" width="{n}" height="{n}" fill="url(#page)"/><rect x="{m}" y="{m}" width="{n}" height="{band}" fill="url(#band)"/></g>
<path d="{hands}" fill="none" stroke="url(#hands)" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round"/>
</svg>
'''
LARGE = svg(48, 256, "M438 456V664L602 782", 116)
SMALL = svg(0, 256, "M448 448V704L640 800", 136)   # up to 24 px: fills the square, thicker hands

def render(text, tmp, name):
    page, png = os.path.join(tmp, name + ".html"), os.path.join(tmp, name + ".png")
    with open(page, "w", encoding="utf-8") as f: f.write("<!doctype html><style>body{margin:0}svg{display:block}</style>" + text)
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--default-background-color=00000000", "--window-size=1024,1024",
                    "--user-data-dir=" + os.path.join(tmp, "p" + name), "--screenshot=" + png, "file:///" + page.replace("\\", "/")],
                   check=True, timeout=60, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    with Image.open(png) as im: return im.convert("RGBA")

with open("icon.svg", "w", encoding="utf-8", newline="\n") as f: f.write(LARGE)
with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as tmp: large, small = render(LARGE, tmp, "large"), render(SMALL, tmp, "small")

def at(n): return (small if n <= 24 else large).resize((n, n), Image.LANCZOS)
sizes = (16, 20, 24, 32, 40, 48, 64, 256)
at(256).save("icon.ico", sizes=[(n, n) for n in sizes], append_images=[at(n) for n in sizes[:-1]])
at(256).save("ui/logo.png", optimize=True); at(256).save("docs/logo.png", optimize=True)

def tile(w, h, path, scale=1.0, back=None):
    n = round(min(w, h) * scale); out = Image.new("RGBA", (w, h), back)
    out.alpha_composite(at(n), ((w - n) // 2, (h - n) // 2)); out.save(path, optimize=True)
for w, h, name, s in ((50, 50, "StoreLogo", 1), (44, 44, "Square44x44Logo", 1), (150, 150, "Square150x150Logo", .62), (310, 150, "Wide310x150Logo", .62)):
    tile(w, h, f"packaging/Assets/{name}.png", s)
tile(44, 44, "packaging/Assets/Square44x44Logo.targetsize-44_altform-unplated.png")
tile(300, 300, "store/StoreIcon-300.png"); tile(1080, 1080, "store/BoxArt-1080.png", .8); tile(120, 120, "store/GoogleLogo-120.png", 1, "white")
