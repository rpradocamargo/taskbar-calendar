"""Draws icon.ico, ui/logo.png and the Store images (needs Pillow). Only needed to change the icon."""
from PIL import Image, ImageDraw
S = 1024
GREEN, BLACK = "#5ee38a", "#161a18"
im = Image.new("RGBA", (S, S)); d = ImageDraw.Draw(im)
d.rounded_rectangle((64, 110, 960, 970), 180, fill=BLACK, outline=GREEN, width=44)
d.rounded_rectangle((64, 110, 960, 390), 180, fill=GREEN); d.rectangle((64, 280, 960, 390), fill=GREEN)
for x in (310, 714): d.rounded_rectangle((x - 46, 40, x + 46, 240), 46, fill="white", outline=BLACK, width=14)
d.ellipse((330, 498, 694, 862), outline=GREEN, width=52)
d.line((512, 590, 512, 684, 584, 732), fill="white", width=52, joint="curve")
for x, y in ((512, 590), (584, 732)): d.ellipse((x - 26, y - 26, x + 26, y + 26), fill="white")
im.save("icon.ico", sizes=[(n, n) for n in (16, 20, 24, 32, 48, 64, 256)])
im.resize((256, 256), Image.LANCZOS).save("ui/logo.png", optimize=True)

def tile(w, h, path, scale=1.0):
    n = round(min(w, h) * scale); out = Image.new("RGBA", (w, h))
    out.paste(im.resize((n, n), Image.LANCZOS), ((w - n) // 2, (h - n) // 2)); out.save(path, optimize=True)
for w, h, name, s in ((50, 50, "StoreLogo", 1), (44, 44, "Square44x44Logo", 1), (150, 150, "Square150x150Logo", .62), (310, 150, "Wide310x150Logo", .62)):
    tile(w, h, f"packaging/Assets/{name}.png", s)
tile(44, 44, "packaging/Assets/Square44x44Logo.targetsize-44_altform-unplated.png")
tile(300, 300, "store/StoreIcon-300.png"); tile(1080, 1080, "store/BoxArt-1080.png", .8)
