"""Recolours the v5 player sheet with the director-approved palette (weapon-palette-v1) only.

Each source pixel is assigned a material, then a 3-step ramp by luminance; lone specks are merged into
their neighbours so the result reads as flat pixel clusters.
"""
import os
import uuid
from collections import Counter

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
SOURCE = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-sheet-v5", "player_sheet_v5.png")
GAME = os.path.join(ROOT, "Assets", "03.Art", "Resources", "Player", "player_default.png")
CHOSEN = "A"  # director's pick, 2026-12-21
DEST = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-palette-v1")
N, HEAD_BOTTOM = 66, 27  # cell size; rows above this are hair and face


def rgba(value):
    return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


INK = rgba("1a1426")
# Skin ramp. Exact matches are the hand stamped by sheet.py: compositing can lose its alpha marker.
HAND = tuple(rgba(c)[:3] for c in ("b57a4a", "e0a83a", "ffe27a"))
# material: (dark, mid, light), and the luminance where mid and light begin
THRESHOLDS = {"hair": (140, 180), "cloth": (68, 108), "cream": (150, 190), "skin": (125, 185)}
VARIANTS = {
    "A": {"hair": ("7d879e", "b9c4d4", "f4f1e4"), "cloth": ("332a45", "4a4f66", "5b5f94"),
          "cream": ("7d879e", "b9c4d4", "f4f1e4"), "skin": ("b57a4a", "e0a83a", "ffe27a")},
    "B": {"hair": ("5b5f94", "a3a8d6", "f3efff"), "cloth": ("332a45", "6a2fb0", "b45cf0"),
          "cream": ("b57a4a", "e0a83a", "ffe27a"), "skin": ("b57a4a", "e0a83a", "ffe27a")},
    "C": {"hair": ("7d879e", "b9c4d4", "f4f1e4"), "cloth": ("332a45", "4a2c2a", "7a4a33"),
          "cream": ("7a4a33", "b57a4a", "f4f1e4"), "skin": ("b57a4a", "e0a83a", "ffe27a")},
}


def stamped(colour):
    """The hand colour this pixel was stamped with, or None. Compositing shifts it by a step or two."""
    return next((c for c in HAND if all(abs(a - b) <= 3 for a, b in zip(colour, c))), None)


def material(colour, y):
    r, g, b = colour[:3]
    light = (r * 299 + g * 587 + b * 114) // 1000
    if light < 50:
        return None, light
    if r - b > 75 and r >= g and light > 100 and y < 36:
        return "skin", light
    if y < HEAD_BOTTOM and light > 105:
        return "hair", light
    if light > 140 and r - b > 8:
        return "cream", light
    return "cloth", light


def recolour(source, ramps):
    out = Image.new("RGBA", source.size)
    pixels, result = source.load(), out.load()
    for y in range(source.height):
        for x in range(source.width):
            if pixels[x, y][3] < 128:
                continue
            if pixels[x, y][3] == 254 or stamped(pixels[x, y]):  # hand-placed pixel: already a palette colour
                result[x, y] = (stamped(pixels[x, y]) or pixels[x, y][:3]) + (255,)
                continue
            kind, light = material(pixels[x, y], y % N)
            if kind is None:
                result[x, y] = INK
                continue
            mid, top = THRESHOLDS[kind]
            result[x, y] = rgba(ramps[kind][0 if light < mid else 1 if light < top else 2])

    # merge specks: an interior colour with no same-coloured side neighbour takes the local majority
    clean = out.copy()
    pixels, result = out.load(), clean.load()
    for y in range(1, source.height - 1):
        for x in range(1, source.width - 1):
            colour = pixels[x, y]
            sides = [pixels[x + 1, y], pixels[x - 1, y], pixels[x, y + 1], pixels[x, y - 1]]
            if colour[3] == 0 or colour == INK or colour in sides:
                continue
            solid = [c for c in sides if c[3] and c != INK]
            if solid:
                result[x, y] = Counter(solid).most_common(1)[0][0]
    merge_specks(clean)
    drawn, result = source.load(), clean.load()
    for y in range(source.height):
        for x in range(source.width):
            if drawn[x, y][3] == 254 or (drawn[x, y][3] >= 128 and stamped(drawn[x, y])):
                result[x, y] = (stamped(drawn[x, y]) or drawn[x, y][:3]) + (255,)
    return clean


def merge_specks(image, largest=3):
    """Repaints tiny same-colour islands with the colour around them; yellow face and hand pixels stay."""
    pixels, seen = image.load(), set()
    for y in range(image.height):
        for x in range(image.width):
            colour = pixels[x, y]
            if (x, y) in seen or colour[3] == 0 or colour == INK or colour[:3] in ((224, 168, 58), (255, 226, 122)):
                continue
            island, around, todo = [], Counter(), [(x, y)]
            seen.add((x, y))
            while todo:
                cx, cy = todo.pop()
                island.append((cx, cy))
                for nx, ny in ((cx + 1, cy), (cx - 1, cy), (cx, cy + 1), (cx, cy - 1)):
                    if not (0 <= nx < image.width and 0 <= ny < image.height):
                        continue
                    other = pixels[nx, ny]
                    if other == colour:
                        if (nx, ny) not in seen:
                            seen.add((nx, ny))
                            todo.append((nx, ny))
                    elif other[3] and other != INK:
                        around[other] += 1
            if len(island) <= largest and around:
                for point in island:
                    pixels[point] = around.most_common(1)[0][0]


def main():
    source = Image.open(SOURCE).convert("RGBA")
    os.makedirs(DEST, exist_ok=True)
    with open(GAME + ".meta", encoding="utf-8") as handle:
        meta = handle.read()
    guid = meta.split("guid: ")[1].split()[0]
    boards = [source.crop((0, 0, N, N * 4))]
    for name, ramps in VARIANTS.items():
        sheet = recolour(source, ramps)
        allowed = {INK, rgba("332a45"), rgba("4a4f66"), rgba("5b5f94"), rgba("7d879e")} | {rgba(c) for ramp in ramps.values() for c in ramp}
        used = {c for _, c in sheet.getcolors(maxcolors=1024) if c[3]}
        assert used <= allowed, used - allowed
        print(name, "colours", len(used))
        sheet.save(os.path.join(OUT, f"player_palette_{name}.png"))
        path = os.path.join(DEST, f"player_palette_{name}.png")
        sheet.save(path)
        if name == CHOSEN:
            sheet.save(GAME)
        if not os.path.exists(path + ".meta"):
            with open(path + ".meta", "w", encoding="utf-8", newline="\n") as handle:
                handle.write(meta.replace(guid, uuid.uuid4().hex))
        boards.append(sheet.crop((0, 0, N, N * 4)))

    # rows: current, A, B, C; columns: front, right, back, left
    board = Image.new("RGBA", (N * 4, N * (1 + len(VARIANTS))), (74, 90, 46, 255))
    for row, image in enumerate(boards):
        for i in range(4):
            board.alpha_composite(image.crop((0, i * N, N, (i + 1) * N)), (i * N, row * N))
    board.resize((board.width * 5, board.height * 5), Image.Resampling.NEAREST).save(os.path.join(OUT, "compare.png"))


if __name__ == "__main__":
    main()
