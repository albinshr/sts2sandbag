#!/usr/bin/env python3
"""Build the Steam Workshop cover from the bundled sandbag sprite."""
from pathlib import Path

from PIL import Image, ImageDraw, ImageEnhance, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parent.parent
SPRITE = ROOT / "art" / "sandbag.png"
OUT = ROOT / "workshop" / "image.png"
FONT = "/System/Library/Fonts/Supplemental/Impact.ttf"

GOLD = (255, 198, 55)
WHITE = (255, 246, 229)
RED = (232, 63, 53)
DARK = (12, 13, 24)


def font(size):
    return ImageFont.truetype(FONT, size)


def stroked_text(draw, xy, text, text_font, fill, anchor="mm", stroke=6):
    draw.text(xy, text, font=text_font, fill=fill, anchor=anchor,
              stroke_width=stroke, stroke_fill=(0, 0, 0))


def vertical_gradient(size, top, bottom):
    w, h = size
    img = Image.new("RGB", size)
    draw = ImageDraw.Draw(img)
    for y in range(h):
        t = y / max(1, h - 1)
        color = tuple(round(top[i] * (1 - t) + bottom[i] * t) for i in range(3))
        draw.line((0, y, w, y), fill=color)
    return img


def build_cover():
    w, h = 1024, 621
    img = vertical_gradient((w, h), (35, 22, 56), (105, 24, 32))

    # Diagonal dark stripes keep the background game-like without adding objects.
    overlay = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    stripes = ImageDraw.Draw(overlay)
    for x in range(-h, w + h, 92):
        stripes.polygon([(x, h), (x + h, 0), (x + h + 28, 0), (x + 28, h)], fill=(0, 0, 0, 28))
    img = Image.alpha_composite(img.convert("RGBA"), overlay)

    # Warm spotlight behind the bag.
    glow = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    glow_draw = ImageDraw.Draw(glow)
    glow_draw.ellipse((560, 28, 1070, 640), fill=(255, 157, 55, 92))
    glow = glow.filter(ImageFilter.GaussianBlur(70))
    img = Image.alpha_composite(img, glow)

    # Red impact slash behind the sprite.
    draw = ImageDraw.Draw(img)
    draw.polygon([(498, 495), (945, 66), (1018, 126), (570, 556)], fill=(170, 24, 38, 175))
    draw.polygon([(532, 510), (957, 112), (990, 140), (565, 540)], fill=(240, 65, 55, 145))

    # Sandbag sprite with a soft shadow and dark rim.
    bag = Image.open(SPRITE).convert("RGBA")
    target_h = 486
    scale = target_h / bag.height
    bag = bag.resize((round(bag.width * scale), target_h), Image.LANCZOS)
    bag = ImageEnhance.Contrast(bag).enhance(1.08)
    bx, by = 672, 92

    alpha = bag.getchannel("A")
    shadow = Image.new("RGBA", bag.size, (0, 0, 0, 145))
    shadow.putalpha(alpha.point(lambda a: round(a * 0.58)))
    shadow = shadow.filter(ImageFilter.GaussianBlur(12))
    img.alpha_composite(shadow, (bx + 10, by + 20))

    rim = Image.new("RGBA", bag.size, (42, 16, 22, 255))
    rim.putalpha(alpha)
    for ox, oy in ((-3, 0), (3, 0), (0, -3), (0, 3)):
        img.alpha_composite(rim, (bx + ox, by + oy))
    img.alpha_composite(bag, (bx, by))

    # Ground shadow.
    ground = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ground_draw = ImageDraw.Draw(ground)
    ground_draw.ellipse((620, 528, 990, 610), fill=(0, 0, 0, 130))
    ground = ground.filter(ImageFilter.GaussianBlur(18))
    img = Image.alpha_composite(img, ground)

    draw = ImageDraw.Draw(img)
    stroked_text(draw, (58, 68), "SANDBAG", font(122), GOLD, anchor="la", stroke=10)
    stroked_text(draw, (64, 198), "MODE", font(82), WHITE, anchor="la", stroke=8)

    badge = Image.new("RGBA", (332, 64), (0, 0, 0, 0))
    badge_draw = ImageDraw.Draw(badge)
    badge_draw.rounded_rectangle((0, 0, 331, 63), radius=12, fill=(205, 42, 43, 235), outline=(255, 180, 75, 255), width=4)
    img.alpha_composite(badge, (62, 304))
    draw = ImageDraw.Draw(img)
    stroked_text(draw, (228, 337), "TEST BUILDS", font(45), WHITE, anchor="mm", stroke=4)

    # Three simple card silhouettes point at the build-testing use without imitating real cards.
    card_layer = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    card_draw = ImageDraw.Draw(card_layer)
    for i, (cx, cy, angle) in enumerate(((145, 485, -10), (265, 505, 4), (385, 478, 12))):
        card = Image.new("RGBA", (92, 128), (0, 0, 0, 0))
        cdraw = ImageDraw.Draw(card)
        cdraw.rounded_rectangle((3, 3, 88, 124), radius=10, fill=(31, 38, 62, 230), outline=(236, 180, 73, 255), width=4)
        cdraw.rectangle((16, 18, 76, 58), fill=(111, 49, 67, 255))
        cdraw.line((18, 76, 74, 76), fill=(218, 218, 205, 255), width=4)
        cdraw.line((18, 91, 66, 91), fill=(160, 162, 157, 255), width=3)
        card = card.rotate(angle, expand=True, resample=Image.BICUBIC)
        card_layer.alpha_composite(card, (cx, cy))
    img = Image.alpha_composite(img, card_layer)

    img.convert("RGB").save(OUT, optimize=True)
    print(f"wrote {OUT}")


if __name__ == "__main__":
    build_cover()
