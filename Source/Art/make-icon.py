#!/usr/bin/env python3
"""About/ModIcon.png for Pass-Through Freezer, through branding/brand.py.

The building's own texture is a light face with few dark lines, so brand.py's icon turned it into a plain
parchment square (2027-01-01). This draws the icon's art instead: the freezer's front as a cabinet, a
snowflake on the top panel and the two sliding glass doors below, in the texture's light grey with ink lines.

    python3 make-icon.py [--art-out art.png]
"""
import argparse, math, os, sys, tempfile

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
MOD = os.path.abspath(os.path.join(HERE, "..", ".."))
sys.path.insert(0, os.path.join(MOD, "..", "..", "branding"))
import brand  # noqa: E402

S = 8  # art pixels per icon pixel
CASING, INK = (216, 218, 220, 255), (20, 17, 15, 255)


def art() -> Image.Image:
    """The freezer front on a 64-unit grid (the icon's own), drawn S times larger."""
    im = Image.new("RGBA", (64 * S, 64 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)

    def rect(x0, y0, x1, y1, fill):
        d.rectangle([x0 * S, y0 * S, x1 * S - 1, y1 * S - 1], fill=fill)

    def line(x0, y0, x1, y1, w=2.0):
        d.line([x0 * S, y0 * S, x1 * S, y1 * S], fill=INK, width=round(w * S))

    # the cabinet and its two feet
    rect(10, 4, 54, 56, CASING); rect(12, 56, 18, 60, CASING); rect(46, 56, 52, 60, CASING)
    # the top panel ends where the shelf's opening starts
    rect(10, 33, 54, 35, INK)
    # a six-armed snowflake on the top panel
    cx, cy, r = 32, 18.5, 11
    for k in range(3):
        a = math.pi / 2 + k * math.pi / 3
        dx, dy = r * math.cos(a), r * math.sin(a)
        line(cx - dx, cy - dy, cx + dx, cy + dy, 2.2)
        for sgn in (1, -1):
            out = math.atan2(sgn * dy, sgn * dx)
            bx, by = cx + sgn * dx * 0.55, cy + sgn * dy * 0.55
            for b in (0.9, -0.9):
                line(bx, by, bx + 4.5 * math.cos(out + b), by + 4.5 * math.sin(out + b))
    # the opening: two sliding glass doors, each with a glint
    rect(14, 38, 50, 40, INK); rect(14, 52, 50, 54, INK)
    rect(14, 38, 16, 54, INK); rect(48, 38, 50, 54, INK); rect(31, 38, 33, 54, INK)
    for x0 in (19, 35):
        line(x0 + 2, 49, x0 + 7, 43, 1.5)
    return im


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--art-out", help="also keep the art the icon is made from")
    ap.add_argument("--out", default=os.path.join(MOD, "About", "ModIcon.png"))
    a = ap.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        src = a.art_out or os.path.join(tmp, "art.png")
        art().save(src)
        brand.icon(src, a.out)
    print("wrote", a.out)


if __name__ == "__main__":
    main()
