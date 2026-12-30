"""Generates the Angry Ball logo, app icons and Play Store banner (toy-box style). Needs Pillow.
Run from the repo root: python tools/make_branding.py"""
import os
from PIL import Image, ImageDraw, ImageFont, ImageFilter

INK = (0x3B, 0x2A, 0x1E); CREAM = (0xFF, 0xF9, 0xEC); CORAL = (0xF2, 0x5C, 0x54)
GREEN = (0x6C, 0xC2, 0x4A); GREEN_D = (0x4A, 0x8F, 0x33); AMBER = (0xFF, 0x9F, 0x1C)
FONT = "Assets/Resources/Fonts/LilitaOne-Regular.ttf"
S = 4  # supersampling


def font(px):
    return ImageFont.truetype(FONT, int(px))


def ball(d, cx, cy, r):
    d.ellipse([cx - r - r * .07, cy - r - r * .07, cx + r + r * .07, cy + r + r * .07], fill=INK)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(0xB0, 0x33, 0x2D))
    d.ellipse([cx - r, cy - r, cx + r * .88, cy + r * .88], fill=CORAL)
    d.ellipse([cx - r * .72, cy - r * .78, cx - r * .12, cy - r * .3], fill=(0xFF, 0x8D, 0x86))
    for sx in (-1, 1):
        ex = cx + sx * r * .36; ey = cy + r * .02
        d.ellipse([ex - r * .24, ey - r * .27, ex + r * .24, ey + r * .27], fill=INK)
        d.ellipse([ex - r * .19, ey - r * .22, ex + r * .19, ey + r * .22], fill=CREAM)
        d.ellipse([ex - r * .1 - sx * r * .03, ey - r * .02, ex + r * .1 - sx * r * .03, ey + r * .2], fill=INK)
        d.line([ex + sx * r * .34, ey - r * .62, ex - sx * r * .22, ey - r * .3],
               fill=INK, width=int(r * .14), joint="curve")
    d.arc([cx - r * .28, cy + r * .28, cx + r * .28, cy + r * .6], 200, 340, fill=INK, width=int(r * .08))


def outlined(d, xy, text, f, fill, w, anchor="mm", shadow=0):
    x, y = xy
    if shadow:
        d.text((x, y + shadow), text, font=f, fill=(0x8F, 0x2A, 0x25), anchor=anchor, stroke_width=w, stroke_fill=INK)
    d.text((x, y), text, font=f, fill=fill, anchor=anchor, stroke_width=w, stroke_fill=INK)


def canvas(w, h, bg=None):
    return Image.new("RGBA", (w * S, h * S), bg or (0, 0, 0, 0))


def down(im, size):
    return im.resize(size, Image.LANCZOS)


def sky(w, h):
    im = Image.new("RGBA", (w * S, h * S))
    px = ImageDraw.Draw(im)
    top, bot = (0xFF, 0xE7, 0xB8), (0xFF, 0xF3, 0xDC)
    for y in range(h * S):
        t = y / (h * S)
        px.line([0, y, w * S, y], fill=tuple(int(top[i] + (bot[i] - top[i]) * t) for i in range(3)) + (255,))
    return im


def platform(d, x0, y0, x1, y1, thick):
    r = (y1 - y0) * .35
    d.rounded_rectangle([x0, y0 + thick, x1, y1 + thick], r, fill=INK)
    d.rounded_rectangle([x0 + 4, y0 + thick - 4, x1 - 4, y1 + thick - 6], r, fill=GREEN_D)
    d.rounded_rectangle([x0, y0, x1, y1], r, fill=INK)
    d.rounded_rectangle([x0 + 8, y0 + 8, x1 - 8, y1 - 8], r * .8, fill=GREEN)


def icon_art(size, with_bg):
    im = canvas(size, size, (0xFF, 0xE7, 0xB8, 255) if with_bg else None)
    if with_bg:
        d = ImageDraw.Draw(im)
        d.ellipse([-size * S * .2, size * S * .62, size * S * 1.2, size * S * 1.6], fill=GREEN)
        d.ellipse([-size * S * .2, size * S * .62, size * S * 1.2, size * S * 1.6], outline=INK, width=int(size * S * .02))
    return im


def make_icon(path, size, scale, with_bg=True, with_fg=True):
    im = icon_art(size, with_bg)
    if with_fg:
        d = ImageDraw.Draw(im)
        c = size * S / 2
        ball(d, c, c * 1.02, size * S * scale)
    down(im, (size, size)).save(path)


def main():
    os.makedirs("docs/brand", exist_ok=True)
    os.makedirs("Assets/Icons", exist_ok=True)

    # App icons. Adaptive foreground keeps the ball inside the 66% safe zone.
    make_icon("docs/brand/icon-512.png", 512, .34)
    make_icon("Assets/Icons/icon-legacy.png", 512, .34)
    make_icon("Assets/Icons/icon-adaptive-bg.png", 432, 0, True, False)
    make_icon("Assets/Icons/icon-adaptive-fg.png", 432, .24, False, True)

    os.makedirs("Assets/Resources/UI", exist_ok=True)
    im = canvas(256, 256)
    ball(ImageDraw.Draw(im), 128 * S, 128 * S, 116 * S)
    down(im, (256, 256)).save("Assets/Resources/UI/ball.png")

    # Logo (transparent): ball above the wordmark.
    w, h = 900, 620
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    ball(d, w * S / 2, 170 * S, 140 * S)
    outlined(d, (w * S / 2, 400 * S), "ANGRY", font(150 * S), CORAL, 10 * S, shadow=10 * S)
    outlined(d, (w * S / 2, 535 * S), "BALL", font(150 * S), CORAL, 10 * S, shadow=10 * S)
    down(im, (w, h)).save("docs/brand/logo.png")

    # Play Store feature graphic, 1024x500.
    w, h = 1024, 500
    im = sky(w, h)
    d = ImageDraw.Draw(im)
    platform(d, 560 * S, 360 * S, 1000 * S, 420 * S, 26 * S)
    platform(d, -40 * S, 440 * S, 320 * S, 500 * S, 26 * S)
    ball(d, 800 * S, 280 * S, 76 * S)
    for cx, cy, r in ((120, 90, 40), (860, 70, 34), (940, 150, 24)):
        d.ellipse([(cx - r * 1.6) * S, (cy - r * .7) * S, (cx + r * 1.6) * S, (cy + r * .7) * S], fill=CREAM)
    outlined(d, (60 * S, 150 * S), "ANGRY BALL", font(130 * S), CORAL, 9 * S, anchor="lm", shadow=9 * S)
    outlined(d, (64 * S, 270 * S), "Tilt the island.", font(50 * S), CREAM, 5 * S, anchor="lm")
    outlined(d, (64 * S, 330 * S), "Guide the ball down.", font(50 * S), CREAM, 5 * S, anchor="lm")
    down(im.convert("RGB"), (w, h)).save("docs/brand/feature-graphic-1024x500.png")


if __name__ == "__main__":
    main()
