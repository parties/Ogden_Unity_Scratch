# Draws the Mini Pacman sprites as white shapes, so each SpriteRenderer's
# Color tints them. Black parts (eyes, outlines) stay black under any tint.
#
#   uv run --with pillow python Tools/minipacman_sprites.py
#
# Writes Assets/Demos/MiniPacman/Sprites/*.png and a contact sheet to
# $TMPDIR/minipacman-sheet.png. Shapes are drawn on a 4x canvas and shrunk with
# BOX, which keeps clean edges and a clear transparent border.

import math
import os
import sys

from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "Assets", "Demos", "MiniPacman", "Sprites")
K = 4  # supersampling

WHITE = (255, 255, 255, 255)
BLACK = (0, 0, 0, 255)


def canvas(w, h):
    img = Image.new("RGBA", (w * K, h * K), (0, 0, 0, 0))
    return img, ImageDraw.Draw(img)


def save(img, name, w, h):
    small = img.resize((w, h), Image.Resampling.BOX)
    path = os.path.join(OUT, name)
    small.save(path)
    return path, small


def square():
    # A full 64 x 64 square: walls tile edge to edge, and the door fills its cell.
    img, d = canvas(64, 64)
    d.rectangle([0, 0, 64 * K - 1, 64 * K - 1], fill=WHITE)
    return save(img, "Square.png", 64, 64)


def circle():
    # Pellets: a circle with a 4-pixel clear border.
    img, d = canvas(64, 64)
    p = 4 * K
    d.ellipse([p, p, 64 * K - 1 - p, 64 * K - 1 - p], fill=WHITE)
    return save(img, "Circle.png", 64, 64)


def pacman():
    # 52 pixels across on a 64 canvas: 0.8 units at 64 pixels per unit, so it
    # matches a Circle Collider 2D of radius 0.4. Mouth faces right.
    img, d = canvas(64, 64)
    p = 6 * K
    box = [p, p, 64 * K - 1 - p, 64 * K - 1 - p]
    d.pieslice(box, start=35, end=325, fill=WHITE)
    # Eye
    cx, cy, r = 34 * K, 20 * K, 3 * K
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=BLACK)
    return save(img, "Pacman.png", 64, 64)


def ghost():
    # Dome on top, three bumps at the bottom, two eyes. 52 pixels wide.
    img, d = canvas(64, 64)
    left, right, top, bottom = 6 * K, 58 * K, 6 * K, 58 * K
    w = right - left
    d.ellipse([left, top, right, top + w], fill=WHITE)
    d.rectangle([left, top + w // 2, right, bottom - 5 * K], fill=WHITE)
    bump = w / 3
    for i in range(3):
        x0 = left + i * bump
        d.pieslice([x0, bottom - 10 * K, x0 + bump, bottom], start=0, end=180, fill=WHITE)
    for ex in (24, 40):
        cx, cy = ex * K, 26 * K
        d.ellipse([cx - 6 * K, cy - 7 * K, cx + 6 * K, cy + 7 * K], fill=BLACK)
    return save(img, "Ghost.png", 64, 64)


def star():
    # The goal: a five-pointed star, 56 pixels across.
    img, d = canvas(64, 64)
    cx, cy = 32 * K, 33 * K
    outer, inner = 28 * K, 12 * K
    pts = []
    for i in range(10):
        r = outer if i % 2 == 0 else inner
        a = -math.pi / 2 + i * math.pi / 5
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    d.polygon(pts, fill=WHITE)
    return save(img, "Star.png", 64, 64)


def find_font():
    for f in [
        "/System/Library/Fonts/Supplemental/Arial Black.ttf",
        "/System/Library/Fonts/Supplemental/Arial Bold.ttf",
        "/Library/Fonts/Arial Bold.ttf",
    ]:
        if os.path.exists(f):
            return f
    sys.exit("No bold font found")


def banner(text, name):
    # 1000 x 240 at 100 pixels per unit: 10 x 2.4 units. A dark plate keeps the
    # words readable over the maze; the white letters take the tint.
    w, h = 1000, 240
    img, d = canvas(w, h)
    d.rounded_rectangle([0, 0, w * K - 1, h * K - 1], radius=40 * K, fill=(0, 0, 0, 200))
    font = ImageFont.truetype(find_font(), 150 * K)
    box = d.textbbox((0, 0), text, font=font, stroke_width=8 * K)
    tw, th = box[2] - box[0], box[3] - box[1]
    x = (w * K - tw) / 2 - box[0]
    y = (h * K - th) / 2 - box[1]
    d.text((x, y), text, font=font, fill=WHITE, stroke_width=8 * K, stroke_fill=BLACK)
    return save(img, name, w, h)


def sheet(images):
    # Everything on a dark background, tinted the way the scene tints it.
    tints = {
        "Square.png": (40, 70, 230), "Circle.png": (255, 220, 170), "Pacman.png": (255, 230, 0),
        "Ghost.png": (255, 60, 60), "Star.png": (80, 255, 120),
        "Win.png": (255, 230, 0), "Lose.png": (255, 70, 70),
    }
    W = 1100
    out = Image.new("RGBA", (W, 900), (20, 20, 28, 255))
    x, y = 20, 20
    for name, img in images:
        t = tints[name]
        px = img.load()
        tinted = img.copy()
        tp = tinted.load()
        for j in range(img.height):
            for i in range(img.width):
                r, g, b, a = px[i, j]
                tp[i, j] = (r * t[0] // 255, g * t[1] // 255, b * t[2] // 255, a)
        if img.width > 200:
            x = 20
            y += 140 if y < 140 else 0
            out.alpha_composite(tinted, (x, y))
            y += img.height + 20
        else:
            big = tinted.resize((128, 128), Image.Resampling.NEAREST)
            out.alpha_composite(big, (x, y))
            x += 150
    return out


def main():
    os.makedirs(OUT, exist_ok=True)
    made = [square(), circle(), pacman(), ghost(), star(),
            banner("YOU WIN", "Win.png"), banner("YOU LOSE", "Lose.png")]
    for path, img in made:
        bbox = img.getchannel("A").getbbox()
        print(os.path.relpath(path, os.path.join(HERE, "..")), img.size, "alpha bbox", bbox)
    s = sheet([(os.path.basename(p), i) for p, i in made])
    dest = os.path.join(os.environ.get("TMPDIR", "/tmp"), "minipacman-sheet.png")
    s.save(dest)
    print("sheet", dest)


if __name__ == "__main__":
    main()
