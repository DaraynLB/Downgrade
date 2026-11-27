"""Generates About/Preview.png from Art/workshop-preview.png, and the placeholder Reroll command icon.

Run from the repo root: python -I Art/make_images.py
Kept in Art/ (never published) so the images can be regenerated or replaced.
"""
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def font(size):
    for name in ("arialbd.ttf", "arial.ttf", "DejaVuSans-Bold.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default()


# Steam rejects Workshop previews over 1 MB. 800 px wide keeps full colour at about 0.9 MB.
PREVIEW_WIDTH = 800
PREVIEW_LIMIT = 1_000_000


def preview():
    """About/Preview.png from the Workshop artwork, kept at its own 3:2 shape (a 16:9 crop cuts the
    title or the signs)."""
    src = Image.open(os.path.join(ROOT, "Art", "workshop-preview.png")).convert("RGB")
    h = round(PREVIEW_WIDTH * src.height / src.width)
    out = os.path.join(ROOT, "About", "Preview.png")
    src.resize((PREVIEW_WIDTH, h), Image.LANCZOS).save(out, optimize=True)
    size = os.path.getsize(out)
    if size > PREVIEW_LIMIT:
        raise SystemExit(f"Preview.png is {size} bytes, over Steam's 1 MB limit: lower PREVIEW_WIDTH")


def icon():
    s = 256  # drawn large, scaled down to 64 for smooth edges
    img = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    c = (215, 215, 215, 255)
    # sword, diagonal from top-right to centre-left
    d.line([(200, 30), (80, 150)], fill=c, width=22)
    d.line([(60, 120), (110, 170)], fill=c, width=18)  # crossguard
    d.line([(80, 150), (45, 185)], fill=c, width=16)   # grip
    # downward arrow on the right
    d.rectangle([(170, 120), (206, 190)], fill=c)
    d.polygon([(140, 185), (236, 185), (188, 240)], fill=c)
    img = img.resize((64, 64), Image.LANCZOS)
    img.save(os.path.join(ROOT, "Textures", "UI", "Commands", "Downgrade_Reroll.png"))


if __name__ == "__main__":
    preview()
    icon()
    print("ok")
