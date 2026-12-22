#!/usr/bin/env python3
"""Build the Steam Workshop cover and previews from real screenshots in images/.

Usage: uv run --with pillow python3 scripts/build-workshop-image.py
"""
from pathlib import Path

from PIL import Image, ImageDraw, ImageEnhance, ImageFont

ROOT = Path(__file__).resolve().parent.parent
IMAGES = ROOT / "images"
OUT = ROOT / "workshop"
PREVIEWS = OUT / "previews"
FONT = "/System/Library/Fonts/Supplemental/Impact.ttf"

GOLD = (255, 205, 45)
WHITE = (255, 255, 255)
COVER_SIZE = (1024, 621)
# Tight crop around the impact, damage meter, and Workshop controls in the 1920x1080 source.
# Top edge stays below the version watermark (ends y144), bottom edge above the card glow
# (starts ~y845 near x950). Width narrowed from the left so the height fits that clean window
# at the cover aspect ratio.
COVER_CROP = (790, 150, 1900, 823)
STEAM_IMAGE_LIMIT = 1_000_000


def font(size):
    return ImageFont.truetype(FONT, size)


def stroked_text(draw, xy, text, text_font, fill, anchor="mm", stroke=6):
    draw.text(xy, text, font=text_font, fill=fill, anchor=anchor,
              stroke_width=stroke, stroke_fill=(0, 0, 0))


def enhance(img):
    img = ImageEnhance.Color(img).enhance(1.28)
    img = ImageEnhance.Contrast(img).enhance(1.13)
    return ImageEnhance.Sharpness(img).enhance(1.1)


def shade_left(img):
    img = img.convert("RGBA")
    overlay = Image.new("RGBA", img.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(overlay)
    width, _ = img.size
    for x in range(width):
        alpha = round(120 * max(0, 1 - x / (width * 0.56)))
        draw.line((x, 0, x, img.height), fill=(0, 0, 0, alpha))
    return Image.alpha_composite(img, overlay).convert("RGB")


def caption_bar(img, text, height_frac=0.078):
    width, height = img.size
    bar_height = round(height * height_frac)
    out = img.convert("RGBA")
    out.alpha_composite(Image.new("RGBA", (width, bar_height), (0, 0, 0, 172)), (0, height - bar_height))
    draw = ImageDraw.Draw(out)
    size = round(bar_height * 0.62)
    text_font = font(size)
    while size > 20 and draw.textlength(text.upper(), font=text_font) > width * 0.92:
        size = round(size * 0.92)
        text_font = font(size)
    stroked_text(draw, (width / 2, height - bar_height / 2), text.upper(), text_font,
                 WHITE, anchor="mm", stroke=max(3, size // 14))
    return out.convert("RGB")


def check_size(path):
    size = path.stat().st_size
    if size >= STEAM_IMAGE_LIMIT:
        raise RuntimeError(f"{path} is {size} bytes; Steam Workshop images must be under 1 MB")
    print(f"wrote {path.relative_to(ROOT)} ({size // 1024} KB)")


def build_cover():
    source = Image.open(IMAGES / "sandbag-impact.jpg").convert("RGB")
    img = source.crop(COVER_CROP).resize(COVER_SIZE, Image.LANCZOS)
    img = enhance(img)
    img = shade_left(img)
    draw = ImageDraw.Draw(img)
    title_font = font(110)
    stroked_text(draw, (48, 350), "TEST ANY\nBUILD", title_font, GOLD, anchor="lm", stroke=9)
    path = OUT / "image.png"
    img.save(path, optimize=True)
    check_size(path)


def save_preview(img, filename, caption=None):
    if caption:
        img = caption_bar(img, caption)
    path = PREVIEWS / filename
    img.save(path, quality=90, optimize=True, progressive=True)
    check_size(path)


def build_previews():
    PREVIEWS.mkdir(exist_ok=True)
    save_preview(
        Image.open(IMAGES / "sandbag-impact.jpg").convert("RGB"),
        "1-measure-every-hit.jpg",
        "Measure every hit",
    )
    save_preview(
        Image.open(IMAGES / "sandbox-controls.jpg").convert("RGB"),
        "2-tune-the-fight.jpg",
        "Tune energy, powers, and bag damage",
    )
    save_preview(
        Image.open(IMAGES / "card-compendium.jpg").convert("RGB"),
        "3-add-any-card.jpg",
        "Add any card, upgraded or normal",
    )
    save_preview(
        Image.open(IMAGES / "main-menu.jpg").convert("RGB"),
        "4-main-menu.jpg",
        "Open sandbag mode from the main menu",
    )


if __name__ == "__main__":
    build_cover()
    build_previews()
