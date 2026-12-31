"""Setzt das MOD-Eckband auf das Programmsymbol (Stil wie bei CrealityPrint-MCP).

Quelle: branding/icon-<groesse>.png (unveraendert). Ziel: src/BambuBar/Resources/CrealityMonitor.ico und .png.
Aufruf im Projektordner: python tools/mod/make_icon.py   (braucht Pillow und die Schrift Inter)
"""
import io
import struct
from pathlib import Path
from PIL import Image, ImageChops, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
FONT = "/usr/share/fonts/opentype/inter/Inter-ExtraBold.otf"
GRAPHITE, ORANGE, WHITE = (38, 42, 48, 255), (255, 122, 26, 255), (255, 255, 255, 255)
SIZES = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256]


def band(length, height, s, text):
    """Waagerechtes Band; ab 96 px dunkel mit orangen Kanten und Text, darunter einfach orange."""
    img = Image.new("RGBA", (length * s, height * s), GRAPHITE if text else ORANGE)
    if text:
        d = ImageDraw.Draw(img)
        edge = 5 * s
        d.rectangle([0, 0, length * s, edge], fill=ORANGE)
        d.rectangle([0, height * s - edge, length * s, height * s], fill=ORANGE)
        d.text((length * s / 2, height * s / 2), "MOD", font=ImageFont.truetype(FONT, 42 * s), fill=WHITE, anchor="mm")
    return img


def make(size):
    base = Image.open(ROOT / f"branding/icon-{size}.png").convert("RGBA")
    s = 2                                   # auf 1024 px zeichnen, dann verkleinern
    text = size >= 96
    strip = band(420, 62 if text else 84, s, text).rotate(-45, expand=True, resample=Image.BICUBIC)
    layer = Image.new("RGBA", (512 * s, 512 * s), (0, 0, 0, 0))
    cx, cy = (432, 80) if text else (436, 76)
    layer.paste(strip, (int(cx * s - strip.width / 2), int(cy * s - strip.height / 2)), strip)
    layer = layer.resize((size, size), Image.LANCZOS)
    # Das Band endet an der abgerundeten Kachel.
    layer.putalpha(ImageChops.multiply(layer.getchannel("A"), base.getchannel("A")))
    return Image.alpha_composite(base, layer)


def ico(images):
    head, body, offset = struct.pack("<HHH", 0, 1, len(images)), b"", 6 + 16 * len(images)
    for img in images:
        buf = io.BytesIO()
        img.save(buf, "PNG", optimize=True)
        data = buf.getvalue()
        head += struct.pack("<BBBBHHII", img.width % 256, img.height % 256, 0, 0, 1, 32, len(data), offset)
        body, offset = body + data, offset + len(data)
    return head + body


res = ROOT / "src/BambuBar/Resources"
(res / "CrealityMonitor.ico").write_bytes(ico([make(n) for n in SIZES]))
make(512).save(res / "CrealityMonitor.png", optimize=True)
