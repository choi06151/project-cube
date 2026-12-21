"""Player sheet candidate v3: v2 side view (reference pixels) plus hand-drawn front and back views.

Outputs the full game sheet (56px, 36 columns, rows S/E/N/W) and separate Idle (4) and Move (8) sheets.
Front/back use only colours sampled from the director's reference.
"""
import importlib.util
import math
import os
import uuid

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
DEST = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-sheet-v3")

spec = importlib.util.spec_from_file_location("v2", os.path.join(OUT, "..", "player-sheet-v2", "gen", "sheet.py"))
v2 = importlib.util.module_from_spec(spec)
spec.loader.exec_module(v2)

N, COLS = v2.N, v2.COLS
OX, OY = 28 - 10, 50 - 33  # front/back: centred, feet on the same line as the side view

TARGET = {
    "K": "231e2a", "H": "dcc4b6", "h": "bda4a2", "d": "927880", "S": "f2cc7a", "s": "bc8a52",
    "P": "81618c", "p": "574068", "M": "9a7a82", "m": "675060", "C": "ecd09e", "c": "ccac90", "D": "2a242e",
}

FRONT = """
........KK..........
.......KHHK..KK.....
...KK..KHHKKKHhK....
...KHKKHHHHHHHdKKK..
....KHHHHHHhHHHhhK..
..KKHHHHHHhhHHHHhK..
...KHHHHHhHHHHHHhKK.
..KHHHHHhhHHHhHHHhK.
..KhHHHhdHHHhhHHhdK.
.KKhHHhdHHHhdHHhdhK.
..KhHhdSHHhdSHhdShK.
..KdHdSSdSSSSdSSdhK.
..KhdSKSSSSSSKSddK..
..KddSKSSSSSSKSdK...
...KdSKSSSSSSKSKK...
....KsSSSSSSSSsK....
.....KKssSSssKK.....
.....KpPPPPPPpK.....
....KpPPPPPPPPpK....
...KMKppppppppKMK...
..KMMMKCCCCCCKMMMK..
..KMmKDcCCCCcDKmMK..
.KcKmKDDDccDDDKmKcK.
.KcKMKDDDDDDDDKMKcK.
.KcKMKmmmSSmmmKMKcK.
.KcKKKDDDDDDDDKKKcK.
.KcK.KDDDKKDDDK.KcK.
..K..KDDDKKDDDK..K..
.....KDDK..KDDK.....
.....KmmK..KmmK.....
.....KMmK..KmMK.....
....KmMMK..KMMmK....
....KKKKK..KKKKK....
"""

BACK = """
........KK..........
.......KHHK..KK.....
...KK..KHHKKKHhK....
...KHKKHHHHHHHdKKK..
....KHHHHHHhHHHhhK..
..KKHHHHHHhhHHHHhK..
...KHHHHHhHHHHHHhKK.
..KHHHHHhhHHHhHHHhK.
..KhHHHhdHHHhhHHhdK.
.KKhHHhdHHHhdHHhdhK.
..KhHHHhHHHhHHHhhhK.
..KdHHhdHHhdHHhdhhK.
..KhhHhdHhhdHHhddK..
..KddhKhdHKdhhKhdK..
...KdKKddKhdKddKKK..
....K..KKdKKKKK.....
.......KKKKKK.......
.....KpPPPPPPpK.....
....KpPPPPPPPPpK....
...KMKPppppppPKMK...
..KMMKCPPPPPPCKMMK..
..KMKCCCPPPPCCCKMK..
..KmKCCCCPPCCCCKmK..
..KKCCCCPSSPCCCCKK..
..KcCCCPSCCSPCCCcK..
..KcCCCCPSSPCCCCcK..
.KcCCCcCCPPCCcCCCcK.
.KcCcKcCCCCCCcKcCcK.
.KKK.KKcCKKCcKK.KKK.
.....KmmK..KmmK.....
.....KMmK..KmMK.....
....KmMMK..KMMmK....
....KKKKK..KKKKK....
"""


def palette(pixels):
    """Each letter becomes the nearest colour actually present in the reference view."""
    used = set(pixels.values())
    out = {}
    for letter, value in TARGET.items():
        want = tuple(int(value[i:i + 2], 16) for i in (0, 2, 4))
        out[letter] = min(used, key=lambda c: sum((a - b) ** 2 for a, b in zip(c[:3], want)))
    return out


def cells(text, colours):
    rows = text.strip("\n").split("\n")
    assert len(rows) == 33 and all(len(r) == 20 for r in rows), [(i, len(r)) for i, r in enumerate(rows) if len(r) != 20]
    return {(x, y): colours[c] for y, row in enumerate(rows) for x, c in enumerate(row) if c != "."}


def upright(pixels, pose, step, leg_top):
    """Front or back frame. step: (bob, left leg lift, right leg lift, arm swing, flutter)."""
    bob, left, right, swing, flutter = step
    img = Image.new("RGBA", (N, N))

    def put(x, y, colour):
        if 0 <= x < N and 0 <= y < N:
            img.putpixel((x, y), colour)

    legs = {k: c for k, c in pixels.items() if k[1] >= leg_top and 4 <= k[0] <= 15}
    for (x, y), colour in legs.items():
        lift = left if x < 10 else right
        put(x + OX, y + OY - lift, colour)
    for (x, y), colour in pixels.items():
        if (x, y) in legs:
            continue
        dy = bob
        if y >= 20 and (x <= 5 or x >= 14):
            dy += swing if x < 10 else -swing  # arms swing against each other
        if y >= 24 and (x <= 3 or x >= 16):
            dy += flutter - round(pose["stream"] * 2)
        put(x + OX + pose["lean"] // 2, y + OY + dy, colour)
    return img


def steps():
    """Front/back limb motion per column, matching v2.animations()."""
    out = [((0, 0, 1, 1)[i], 0, 0, 0, (0, 0, 1, 0)[i]) for i in range(4)]
    out += [((1, 0, 0, 0, 1, 0, 0, 0)[i], (0, 1, 2, 1, 0, 0, 0, 0)[i], (0, 0, 0, 0, 0, 1, 2, 1)[i],
             (0, 1, 1, 0, 0, -1, -1, 0)[i], (0, 0, -1, -1, 0, 0, -1, -1)[i]) for i in range(8)]
    poses = v2.animations()
    out += [(p["bob"], 0, 0, 0, 0) for p in poses[12:35]]
    out.append((0, 3, 3, -1, -1))  # airborne
    assert len(out) == COLS
    return out


def side_poses():
    """v2 poses with a longer, higher walking stride."""
    poses = v2.animations()
    for i, p in enumerate(poses[4:12]):
        for leg in ("front", "back"):
            x, y = p[leg]
            p[leg] = (x * 2, y * 2)
    return poses


def write_asset(image, name):
    image.save(os.path.join(OUT, name))
    path = os.path.join(DEST, name)
    image.save(path)
    if not os.path.exists(path + ".meta"):
        with open(v2.META, encoding="utf-8") as source:
            meta = source.read().replace("0f4c662c0cbdf0c11828e10b0ad2f363", uuid.uuid4().hex)
        with open(path + ".meta", "w", encoding="utf-8", newline="\n") as target:
            target.write(meta)


def preview(sheet, first, count, millis, name):
    frames = []
    for i in range(count):
        canvas = Image.new("RGBA", (N * 4, N), (74, 90, 46, 255))
        for row in range(4):
            canvas.alpha_composite(sheet.crop(((first + i) * N, row * N, (first + i + 1) * N, (row + 1) * N)), (row * N, 0))
        frames.append(canvas.resize((N * 24, N * 6), Image.Resampling.NEAREST).convert("RGB"))
    frames[0].save(os.path.join(OUT, name), save_all=True, append_images=frames[1:], duration=millis, loop=0)


def main():
    side = v2.sample()
    colours = palette(side)
    front, back = cells(FRONT, colours), cells(BACK, colours)

    sheet = Image.new("RGBA", (N * COLS, N * 4))
    for col, (p, step) in enumerate(zip(side_poses(), steps())):
        east = v2.body(side, p)
        rows = (upright(front, p, step, 26), east, upright(back, p, step, 29), east.transpose(Image.Transpose.FLIP_LEFT_RIGHT))
        for row, frame in enumerate(rows):
            sheet.paste(frame, (col * N, row * N))

    os.makedirs(DEST, exist_ok=True)
    write_asset(sheet, "player_sheet_v3.png")
    write_asset(sheet.crop((0, 0, N * 4, N * 4)), "CHR_Player_Idle.png")
    write_asset(sheet.crop((N * 4, 0, N * 12, N * 4)), "CHR_Player_Move.png")
    preview(sheet, 0, 4, 180, "idle.gif")
    preview(sheet, 4, 8, 100, "move.gif")

    for name, image, scale in (("idle4dir.png", sheet.crop((0, 0, N, N * 4)), 8),
                               ("idle.png", sheet.crop((0, 0, N * 4, N * 4)), 5),
                               ("move.png", sheet.crop((N * 4, 0, N * 12, N * 4)), 4)):
        canvas = Image.new("RGBA", image.size, (74, 90, 46, 255))
        canvas.alpha_composite(image)
        if name == "idle4dir.png":  # one row is easier to compare
            row = Image.new("RGBA", (N * 4, N))
            for i in range(4):
                row.paste(canvas.crop((0, i * N, N, (i + 1) * N)), (i * N, 0))
            canvas = row
        canvas.resize((canvas.width * scale, canvas.height * scale), Image.Resampling.NEAREST).save(os.path.join(OUT, name))


if __name__ == "__main__":
    main()
