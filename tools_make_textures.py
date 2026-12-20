# -*- coding: utf-8 -*-
from __future__ import annotations

import math
import random
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

OUT = Path(__file__).resolve().parent / "assets" / "textures"
OUT.mkdir(parents=True, exist_ok=True)


def noise(rng, size, scale, base, spread):
    image = Image.new("RGB", (size, size))
    pixels = image.load()
    grid = [[rng.random() for _ in range(size // scale + 2)] for _ in range(size // scale + 2)]
    for y in range(size):
        for x in range(size):
            gx = x / scale
            gy = y / scale
            x0 = int(gx)
            y0 = int(gy)
            tx = gx - x0
            ty = gy - y0
            n00 = grid[y0][x0]
            n10 = grid[y0][x0 + 1]
            n01 = grid[y0 + 1][x0]
            n11 = grid[y0 + 1][x0 + 1]
            value = (n00 * (1 - tx) + n10 * tx) * (1 - ty) + (n01 * (1 - tx) + n11 * tx) * ty
            shade = int((value - 0.5) * spread)
            pixels[x, y] = tuple(max(0, min(255, channel + shade)) for channel in base)
    return image


def wood():
    rng = random.Random(4)
    image = noise(rng, 256, 8, (122, 82, 46), 28)
    draw = ImageDraw.Draw(image)
    for x in range(0, 256, 32):
        draw.rectangle((x, 0, x + 2, 255), fill=(78, 48, 26))
        for y in range(0, 256, 18):
            draw.line((x + 6, y, x + 26, y + 8), fill=(146, 102, 58), width=1)
    for _ in range(18):
        cx = rng.randint(8, 247)
        cy = rng.randint(8, 247)
        draw.ellipse((cx - 4, cy - 3, cx + 4, cy + 3), outline=(70, 42, 22))
    image.save(OUT / "wood.png")


def stone(name, base, mortar, seed):
    rng = random.Random(seed)
    image = noise(rng, 256, 10, base, 22)
    draw = ImageDraw.Draw(image)
    y = 0
    row = 0
    while y < 256:
        height = 28 + (row % 3) * 4
        x = -16 if row % 2 else 0
        while x < 256:
            width = 36 + rng.randint(0, 18)
            shade = rng.randint(-16, 16)
            color = tuple(max(0, min(255, channel + shade)) for channel in base)
            draw.rectangle((x + 2, y + 2, x + width - 2, y + height - 2), fill=color)
            x += width
        y += height
        row += 1
    draw.rectangle((0, 0, 255, 255), outline=mortar)
    image = image.filter(ImageFilter.SMOOTH)
    image.save(OUT / name)


def grass():
    rng = random.Random(9)
    image = noise(rng, 256, 6, (78, 128, 62), 26)
    draw = ImageDraw.Draw(image)
    for _ in range(900):
        x = rng.randint(0, 255)
        y = rng.randint(0, 255)
        draw.line((x, y, x + rng.randint(-2, 2), y - rng.randint(3, 8)), fill=(58, 108, 46))
    image.save(OUT / "grass.png")


def road():
    rng = random.Random(12)
    image = noise(rng, 256, 7, (132, 108, 72), 24)
    draw = ImageDraw.Draw(image)
    for _ in range(220):
        x = rng.randint(0, 255)
        y = rng.randint(0, 255)
        r = rng.randint(1, 3)
        tone = rng.randint(90, 150)
        draw.ellipse((x, y, x + r, y + r), fill=(tone, tone - 16, tone - 36))
    image.save(OUT / "road.png")


def cobble():
    rng = random.Random(15)
    image = noise(rng, 256, 8, (118, 112, 102), 18)
    draw = ImageDraw.Draw(image)
    for y in range(0, 256, 32):
        for x in range(0, 256, 32):
            ox = 8 if (y // 32) % 2 else 0
            shade = rng.randint(-12, 12)
            draw.rounded_rectangle((x + ox + 2, y + 2, x + ox + 28, y + 28), radius=6, fill=(126 + shade, 120 + shade, 110 + shade))
    image.save(OUT / "cobble.png")


def vines():
    image = Image.new("RGBA", (128, 256), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    rng = random.Random(33)
    x = 64
    for y in range(250, 8, -8):
        x += rng.randint(-6, 6)
        x = max(18, min(110, x))
        draw.line((x, y, x, y - 10), fill=(36, 78, 34, 230), width=3)
        leaf = (48, 110, 46, 230)
        draw.ellipse((x - 14, y - 8, x - 2, y + 4), fill=leaf)
        draw.ellipse((x + 2, y - 12, x + 16, y), fill=(58, 124, 52, 230))
    image.save(OUT / "vines.png")


def cracks():
    image = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    rng = random.Random(21)
    x, y = 40, 20
    for _ in range(18):
        nx = x + rng.randint(-18, 22)
        ny = y + rng.randint(8, 18)
        draw.line((x, y, nx, ny), fill=(42, 32, 26, 210), width=2)
        if rng.random() < 0.4:
            draw.line((nx, ny, nx + rng.randint(-16, 16), ny + rng.randint(4, 14)), fill=(42, 32, 26, 180), width=1)
        x, y = nx, ny
    image.save(OUT / "cracks.png")


def slate():
    rng = random.Random(27)
    image = noise(rng, 256, 8, (28, 24, 34), 16)
    draw = ImageDraw.Draw(image)
    for y in range(0, 256, 20):
        draw.line((0, y, 255, y), fill=(16, 14, 20), width=2)
        offset = 12 if (y // 20) % 2 else 0
        for x in range(offset, 256, 28):
            draw.line((x, y, x, y + 20), fill=(16, 14, 20), width=1)
    image.save(OUT / "slate.png")


if __name__ == "__main__":
    wood()
    stone("stone.png", (132, 126, 116), (78, 74, 68), 3)
    stone("castle_stone.png", (78, 72, 86), (32, 28, 38), 8)
    grass()
    road()
    cobble()
    vines()
    cracks()
    slate()
    print("textures", OUT)
