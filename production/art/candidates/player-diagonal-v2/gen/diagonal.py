"""Diagonal views built from the reference pixels and moved by the same rig as the 4-direction sheet.

front-right = the front view turned (face pushed right, body narrowed); back-right = the mirrored back view
(its cape then trails behind) with a sliver of the side view's face. Left diagonals are mirrors.
Run after walk.py: python diagonal.py  ->  Resources/Player/player_default_diagonal.png
"""
import math
import os
import sys
import uuid

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
sys.path.insert(0, os.path.join(OUT, "..", "player-walk-v2", "gen"))
import walk  # noqa: E402
from walk import C, FOOT, HEAD, HIP, MIRROR, N, recolor, sheet  # noqa: E402

GAME = recolor.GAME
TARGET = os.path.join(os.path.dirname(GAME), "player_default_diagonal.png")
RUN_COLUMN, COLUMNS = walk.RUN_COLUMN, walk.RUN_COLUMN + 8


def in_cell(view):
    """The reference view placed in its cell, the way the 4-direction sheet places it."""
    bottom = max(y for _, y in view)
    soles = [x for x, y in view if y >= bottom - 1]
    centre = (min(soles) + max(soles)) / 2.0
    ox, oy = round(N / 2 - 0.5 - centre), FOOT - 1 - bottom
    boots = {(x, y) for x, y in view if y >= bottom - 7 and abs(x - centre) <= 12}
    return {(x + ox, y + oy): c for (x, y), c in view.items()
            if (x, y) not in boots and 0 <= x + ox < N and 0 <= y + oy < N}, round(max(x for x, _ in view) / 2.0 + ox)


def skin(c):
    return c[0] - c[2] > 75 and c[0] >= c[1] and sum(c[:3]) > 300


def narrowed(pixels, middle):
    """A turned body is narrower: drop one column on each side below the head."""
    gone = (middle - 5, middle + 4)
    out = {}
    for (x, y), c in pixels.items():
        if y >= HEAD:
            if x in gone:
                continue
            x += 1 if x < gone[0] else -1 if x > gone[1] else 0
        out[x, y] = c
    return out


def front_three_quarter(views):
    pixels, middle = in_cell(views["front"])
    turned = dict(pixels)
    for y in range(16, 25):  # the face block slides toward the cheek that faces away from us
        for x in range(27, 46):
            if (x, y) in pixels and (x - 3, y) in pixels and 30 <= x:
                turned[x, y] = pixels[x - 3, y]
            elif (x, y) in pixels and x < 30 and (x - 4, y) in pixels:
                turned[x, y] = pixels[x - 4, y]
    return narrowed(turned, middle), middle


def back_three_quarter(views):
    pixels, middle = in_cell(views["back"])
    pixels = {(2 * middle - x, y): c for (x, y), c in pixels.items()}
    side, _ = in_cell(views["right"])
    face = {p: c for p, c in side.items() if 16 <= p[1] < 25 and skin(c)}
    if face:
        right = max(x for x, _ in face)
        edge = max(x for x, y in pixels if 18 <= y < 23)
        for (x, y), c in face.items():
            if x > right - 4:
                pixels[x - right + edge, y] = c
    return narrowed(pixels, middle), middle


def split(pixels, middle):
    parts = {name: Image.new("RGBA", (N, N)) for name in ("head", "torso", "cape", "arm")}
    for (x, y), c in pixels.items():
        if not (0 <= x < N and 0 <= y < N):
            continue
        if y < HEAD:
            name = "head"
        elif x < middle - 8 and y >= 29:
            name = "cape"
        elif x > middle + 8 and y >= 29:
            name = "arm"
        else:
            name = "torso"
        if y > HIP + (8 if name == "cape" else 2):
            continue  # the hem rides up so the legs show, as in the side view
        parts[name].putpixel((x, y), c)
        if (name == "head" and y >= HEAD - 5) or (name == "cape" and x >= middle - 13):
            parts["torso"].putpixel((x, y), c)
    return parts


def stand(canvas, middle, up):
    """Standing: the same boots as the front view, the far foot set back."""
    far, near = (middle + 2, 2) if up < 0 else (middle - 8, 2)
    walk.front_leg(canvas, far, near)
    walk.front_leg(canvas, middle - 8 if up < 0 else middle + 1, 0)


def frame(view, up, v, i):
    """`up` is +1 walking toward the lower right, -1 toward the upper right. v None = idle frame i."""
    pixels, middle = view
    parts = split(pixels, middle)
    canvas = Image.new("RGBA", (N, N))
    if v is None:
        stand(canvas, middle, up)
        upper = Image.new("RGBA", (N, N))
        for name in ("torso", "cape", "arm", "head"):
            upper.alpha_composite(parts[name])
        canvas.alpha_composite(walk.shifted(upper, 0, (0, 0, 1, 1)[i]))
        return walk.close_slits(canvas)

    t = i / 8.0
    wave = 2 * math.pi * t
    air = abs(math.sin(wave))
    dy = round(1 + v["bounce"] * (1 - air) - 1)
    stretch = 1 - v["squash"] + 2 * v["squash"] * air
    head_dy = round(1 + v["bounce"] * (1 - abs(math.sin(wave - math.pi / 4))))
    flutter = v["cape"][1] * math.sin(2 * wave - 1.2)

    for near, hip_x, phase in ((False, middle - 3, (t + 0.5) % 1), (True, middle + 3, t)):
        layer = Image.new("RGBA", (N, N))
        walk.profile_leg(layer, hip_x, HIP - 2 + dy, v, phase, near)
        # the stride runs along the diagonal: a foot that is ahead sits lower (toward us) or higher (away)
        depth = math.cos(2 * math.pi * phase) * v["stride"] * 0.25 * up
        canvas.alpha_composite(walk.shifted(layer, 0, min(1, round(depth) - (0 if near else 1))))

    lean = v["lean"] * 0.8 + 3 * math.cos(2 * wave)
    shoulder = (middle - 5, 31)
    upper = Image.new("RGBA", (N, N))
    upper.alpha_composite(parts["torso"])
    upper.alpha_composite(walk.lift_tail(parts["cape"], v["cape"][0] * 0.8 + flutter, shoulder[0]))
    upper.alpha_composite(walk.rotate(parts["arm"], v["arm"] * math.sin(wave), (middle + 7, 31)))
    canvas.alpha_composite(walk.shifted(walk.lean_over(upper, lean, HIP), 0, dy))
    nod = (HIP - HEAD) * math.tan(math.radians(lean))
    canvas.alpha_composite(walk.shifted(parts["head"], nod, max(0, head_dy + (1 if v["lean"] > 12 else 0))))
    return walk.close_slits(canvas)


def on_grass(cells, scale):
    board = Image.new("RGBA", (N * len(cells), N), walk.GRASS)
    for i, cell in enumerate(cells):
        board.alpha_composite(cell, (i * N, 0))
    return board.resize((board.width * scale, N * scale), Image.Resampling.NEAREST)


def main():
    views = sheet.cut()
    down_view, up_view = front_three_quarter(views), back_three_quarter(views)
    out = Image.new("RGBA", (COLUMNS * N, 4 * N))
    jobs = {i: (None, i) for i in range(4)}
    jobs.update({4 + i: (walk.VARIANTS["walk"], i) for i in range(8)})
    jobs.update({RUN_COLUMN + i: (walk.VARIANTS["A"], i) for i in range(8)})
    for column, (v, i) in jobs.items():
        down, up = (walk.tidy(recolor.recolour(frame(view, sign, v, i), recolor.VARIANTS["A"]))
                    for view, sign in ((down_view, 1), (up_view, -1)))
        for row, cell in enumerate((down, up, up.transpose(MIRROR), down.transpose(MIRROR))):
            out.paste(cell, (column * N, row * N))
    out.save(TARGET)
    if not os.path.exists(TARGET + ".meta"):
        with open(GAME + ".meta", encoding="utf-8") as handle:
            meta = handle.read()
        with open(TARGET + ".meta", "w", encoding="utf-8", newline="\n") as handle:
            handle.write(meta.replace(meta.split("guid: ")[1].split()[0], uuid.uuid4().hex))

    base = Image.open(GAME).convert("RGBA")
    cell = lambda image, column, row: image.crop((column * N, row * N, (column + 1) * N, (row + 1) * N))
    # one turn in play order, so each diagonal sits between its two neighbours
    turn = lambda c: [cell(base, c, 0), cell(out, c, 0), cell(base, c, 1), cell(out, c, 1),
                      cell(base, c, 2), cell(out, c, 2), cell(base, c, 3), cell(out, c, 3)]
    on_grass(turn(0), 4).save(os.path.join(OUT, "eight.png"))
    for name, first, millis in (("walk", 4, 90), ("run", RUN_COLUMN, 62)):
        frames = [on_grass(turn(first + i), 4) for i in range(8)]
        frames[0].save(os.path.join(OUT, name + ".gif"), save_all=True, append_images=frames[1:], duration=millis, loop=0)
    board = Image.new("RGBA", (N * 8, N * 4), walk.GRASS)
    for k, (image, row) in enumerate(((base, 1), (out, 0), (base, 1), (out, 1))):
        first = 4 if k < 2 else RUN_COLUMN
        for i in range(8):
            board.alpha_composite(cell(image, first + i, row), (i * N, k * N))
    board.resize((N * 24, N * 12), Image.Resampling.NEAREST).save(os.path.join(OUT, "frames.png"))


if __name__ == "__main__":
    main()
