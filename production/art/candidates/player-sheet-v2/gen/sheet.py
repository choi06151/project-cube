"""Player sheet candidate v2 (56px cells, 36 columns x 4 rows: S, E, N, W).

Pixels and colours are sampled from the director's reference crop (reference.png, 3.47 screen px per art
pixel); only the background and the floating hook are masked out. The weapon floats (design 2026-12-18),
so the body has no weapon arm: attacks are body control motions only.
S and E use the reference view as is, W mirrors it, N repaints the face as hair.
"""
import math
import os
import uuid

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
DEST = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-sheet-v2")
META = os.path.join(ROOT, "Assets", "03.Art", "Player", "AshenCandidate", "ashen_idle_sheet.png.meta")

N, COLS = 56, 36
PITCH, PHASE_X, PHASE_Y = 3.47, 1.71, 2.67
OX, OY = 8, 50 - 34  # feet sit on the game pivot, 6px above the cell bottom
COLOURS = 18

# kept columns per native row (inclusive); everything else is background or the hook
SPANS = {
    1: (22, 24), 2: (13, 25), 3: (12, 26), 4: (12, 26), 5: (13, 27), 6: (13, 27), 7: (10, 28), 8: (10, 29),
    9: (10, 29), 10: (9, 29), 11: (12, 28), 12: (12, 28), 13: (11, 27), 14: (12, 27), 15: (14, 28),
    16: (13, 28), 17: (13, 28), 18: (9, 28), 19: (5, 28), 20: (3, 26), 21: (1, 27), 22: (1, 27), 23: (1, 28),
    24: (1, 28), 25: (1, 28), 26: (7, 28), 27: (7, 26), 28: (8, 27), 29: (8, 29), 30: (8, 29), 31: (23, 29),
    32: (23, 27),
}
HOLES = {(x, y) for y in (24, 25) for x in (3, 4, 5)} | {(x, y) for y in (28, 29, 30, 31) for x in (12, 13, 18, 19, 20, 21, 22)}


def sample():
    crop = Image.open(os.path.join(OUT, "reference.png")).convert("RGB")

    def centres(phase, limit):
        out, k = [], phase - PITCH
        while k + PITCH / 2 < limit:
            if k + PITCH / 2 >= 0:
                out.append(int(k + PITCH / 2))
            k += PITCH
        return out

    xs, ys = centres(PHASE_X, crop.width), centres(PHASE_Y, crop.height)
    pixels = {}
    for y, (first, last) in SPANS.items():
        for x in range(first, last + 1):
            if (x, y) in HOLES:
                continue
            r, g, b = crop.getpixel((xs[x], ys[y]))
            if g > b + 14 and g >= r - 6:  # grass showing through a notch of the silhouette
                continue
            pixels[(x, y)] = (r, g, b)

    strip = Image.new("RGB", (len(pixels), 1))
    strip.putdata(list(pixels.values()))
    flat = strip.quantize(COLOURS, method=Image.Quantize.MEDIANCUT, kmeans=COLOURS).convert("RGB")
    out = {key: flat.getpixel((i, 0)) + (255,) for i, key in enumerate(pixels)}

    # the sampling grid misses the thin eye stroke, and the compressed crop breaks the outline: restore both
    ink = min(out.values(), key=lambda c: sum(c[:3]))
    out[(23, 13)] = out[(23, 14)] = ink
    edge = {(x + dx, y + dy) for (x, y), c in out.items() if sum(c[:3]) >= 170
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))}
    out.update({key: ink for key in edge if key not in out})
    return out


def back_view(front):
    """Same silhouette seen from behind: the face becomes hair."""
    hair = sorted({c for (x, y), c in front.items() if y <= 9 and sum(c[:3]) > 420}, key=lambda c: sum(c[:3]))
    light, mid, dark = hair[-1], hair[len(hair) // 2], hair[0]
    out = dict(front)
    for (x, y), c in front.items():
        r, g, b = c[:3]
        skin = r > 150 and g > 110 and b < 150 and r - b > 60
        eye = 22 <= x <= 25 and 11 <= y <= 15
        if 9 <= y <= 16 and 17 <= x <= 28 and (skin or eye):
            out[(x, y)] = light if y <= 11 else mid if y <= 13 else dark
    return out


def part(x, y):
    cape_edge = {18: 14, 19: 17, 20: 17, 21: 15, 22: 17, 23: 16, 24: 15, 25: 13}
    if y >= 18 and x <= cape_edge.get(y, 11 if y >= 26 else -1):
        return "cape"
    if y >= 26:
        return "front" if x >= 21 else "back"
    return "upper"


def body(pixels, pose):
    img = Image.new("RGBA", (N, N))
    for name in ("cape", "back", "front", "upper"):
        for (x, y), colour in pixels.items():
            if part(x, y) != name:
                continue
            if name == "upper":
                dx, dy = pose["lean"], pose["bob"]
            elif name == "cape":
                reach = max(0, 17 - x) / 16.0  # the tail tip moves most, the root stays with the torso
                dx = pose["lean"]
                dy = pose["bob"] + round(math.sin(pose["wave"] + x * 0.35) * 1.4 * reach - pose["stream"] * 3 * reach)
            else:
                step = pose[name]
                dx, dy = round(step[0] * max(0, y - 25) / 6.0), step[1]
            tx, ty = x + OX + dx, y + OY + dy
            if 0 <= tx < N and 0 <= ty < N:
                img.putpixel((tx, ty), colour)
    return img


def pose(bob=0, lean=0, wave=0.0, stream=0.0, front=(0, 0), back=(0, 0)):
    return {"bob": bob, "lean": lean, "wave": wave, "stream": stream, "front": front, "back": back}


def animations():
    """One pose per column, in PlayerSheet order."""
    out = [pose(bob=(0, 0, 1, 1)[i], wave=i * math.pi / 2) for i in range(4)]  # idle
    stride = [2, 1, 0, -1, -2, -1, 0, 1]
    out += [pose(bob=(1, 0, 0, 0, 1, 0, 0, 0)[i], wave=i * math.pi / 4, stream=0.25,  # walk
                 front=(stride[i], -1 if i in (6, 7) else 0), back=(-stride[i], -1 if i in (2, 3) else 0))
            for i in range(8)]
    # attack: draw in, then push the floating weapon away with the whole body; the cape answers the force
    out += [pose(bob=(0, 1, 0, 0, 1, 0)[i], lean=(-1, -2, 1, 2, 1, 0)[i], wave=i * 1.1,
                 stream=(0.1, 0.3, 1.0, 0.8, 0.4, 0.1)[i]) for i in range(6)]
    out += [pose(bob=(1, 2, 3, 1, 0)[i], lean=(0, -1, 0, 2, 3)[i], wave=i * 1.3,  # dash start
                 stream=(0, 0.1, 0.3, 0.8, 1)[i], front=(i // 2, 0), back=(-(i // 2), 0)) for i in range(5)]
    out += [pose(bob=(0, 0, 1, 1, 1, 0)[i], lean=2, wave=i * math.pi / 3, stream=1,  # cloud
                 front=(2, -2), back=(-3, -2)) for i in range(6)]
    out += [pose(bob=(0, 2, 3, 2, 1, 0)[i], lean=(2, 1, 0, 0, 0, 0)[i], wave=i * 1.2,  # dash end
                 stream=(0.8, 0.5, 0.2, 0.1, 0, 0)[i], front=((2, 2, 1, 1, 0, 0)[i], 0),
                 back=((-2, -2, -1, -1, 0, 0)[i], 0)) for i in range(6)]
    out.append(pose(lean=1, stream=0.8, front=(2, -3), back=(-2, -3)))  # airborne
    assert len(out) == COLS
    return out


def main():
    front = sample()
    back = back_view(front)
    sheet = Image.new("RGBA", (N * COLS, N * 4))
    for col, p in enumerate(animations()):
        east = body(front, p)
        rows = (east, east, body(back, p), east.transpose(Image.Transpose.FLIP_LEFT_RIGHT))
        for row, frame in enumerate(rows):
            sheet.paste(frame, (col * N, row * N))

    os.makedirs(DEST, exist_ok=True)
    sheet.save(os.path.join(OUT, "player_sheet_v2.png"))
    path = os.path.join(DEST, "player_sheet_v2.png")
    sheet.save(path)
    if not os.path.exists(path + ".meta"):
        with open(META, encoding="utf-8") as source:
            meta = source.read().replace("0f4c662c0cbdf0c11828e10b0ad2f363", uuid.uuid4().hex)
        with open(path + ".meta", "w", encoding="utf-8", newline="\n") as target:
            target.write(meta)

    def contact(columns, name, scale):
        canvas = Image.new("RGBA", (N * len(columns), N * 4), (74, 90, 46, 255))
        for i, col in enumerate(columns):
            canvas.alpha_composite(sheet.crop((col * N, 0, (col + 1) * N, N * 4)), (i * N, 0))
        canvas.resize((canvas.width * scale, canvas.height * scale), Image.Resampling.NEAREST).save(os.path.join(OUT, name))

    contact([0], "idle4dir.png", 8)
    contact(list(range(0, 18)), "motion.png", 3)

    # side by side with the reference for a fidelity check
    ref = Image.open(os.path.join(OUT, "reference.png")).convert("RGBA")
    ref = ref.resize((round(ref.width * 8 / PITCH), round(ref.height * 8 / PITCH)), Image.Resampling.NEAREST)
    mine = sheet.crop((0, N, N, N * 2)).resize((N * 8, N * 8), Image.Resampling.NEAREST)
    both = Image.new("RGBA", (ref.width + mine.width, max(ref.height, mine.height)), (74, 90, 46, 255))
    both.alpha_composite(ref, (0, 0))
    both.alpha_composite(mine, (ref.width, -(OY * 8) + 16))
    both.save(os.path.join(OUT, "compare.png"))


if __name__ == "__main__":
    main()
