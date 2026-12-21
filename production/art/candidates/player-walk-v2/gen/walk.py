"""Whole-body run/walk candidates: rotated torso, jointed profile legs, swinging cape and arms."""
import math
import os
import sys

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
sys.path.insert(0, os.path.join(OUT, "..", "player-sheet-v5", "gen"))
sys.path.insert(0, os.path.join(OUT, "..", "player-palette-v1", "gen"))
import recolor  # noqa: E402
import sheet  # noqa: E402

N, FOOT = sheet.N, sheet.FOOT_LINE
C = sheet.LEG_COLOURS
MIRROR = Image.Transpose.FLIP_LEFT_RIGHT
GRASS = (74, 90, 46, 255)
HEAD = 27   # rows above this are the head
HIP = 46

VARIANTS = {
    # lean: degrees forward; stride / kick: foot travel and height; bounce: body travel; cape: lift and flutter
    "walk": dict(lean=5, stride=6, kick=4, bounce=1, squash=0.02, cape=(2, 5), arm=9, tilt=2, millis=90),
    "A": dict(lean=17, stride=8, kick=6, bounce=2, squash=0.05, cape=(7, 8), arm=18, tilt=5, millis=75),
    "B": dict(lean=9, stride=7, kick=7, bounce=4, squash=0.11, cape=(3, 13), arm=28, tilt=8, millis=80),
    "C": dict(lean=31, stride=10, kick=7, bounce=2, squash=0.04, cape=(12, 8), arm=10, tilt=4, millis=65),
}


def scale2x(image):
    w, h = image.size
    src = image.load()
    out = Image.new("RGBA", (w * 2, h * 2))
    dst = out.load()
    for y in range(h):
        for x in range(w):
            p = src[x, y]
            a, b = src[x, max(y - 1, 0)], src[min(x + 1, w - 1), y]
            c, d = src[max(x - 1, 0), y], src[x, min(y + 1, h - 1)]
            dst[2 * x, 2 * y] = a if c == a and c != d and a != b else p
            dst[2 * x + 1, 2 * y] = b if a == b and a != c and b != d else p
            dst[2 * x, 2 * y + 1] = c if d == c and d != b and c != a else p
            dst[2 * x + 1, 2 * y + 1] = d if b == d and b != a and d != c else p
    return out


def rotate(layer, degrees, pivot):
    """Clockwise, pixel-art safe (RotSprite): upscale with scale2x, rotate, sample pixel centres."""
    if abs(degrees) < 0.5:
        return layer
    big = scale2x(scale2x(scale2x(layer)))
    big = big.rotate(-degrees, Image.Resampling.NEAREST, center=(pivot[0] * 8, pivot[1] * 8))
    return big.resize(layer.size, Image.Resampling.NEAREST)


def turned(point, degrees, pivot):
    a = math.radians(degrees)
    x, y = point[0] - pivot[0], point[1] - pivot[1]
    return (pivot[0] + x * math.cos(a) - y * math.sin(a), pivot[1] + x * math.sin(a) + y * math.cos(a))


# Row and column shears move whole pixel runs, so clusters and outlines survive (rotation smeared them).
def lean_over(layer, degrees, pivot_y):
    """Rows above the pivot slide forward, rows below it backward."""
    slope = math.tan(math.radians(degrees))
    out = Image.new("RGBA", layer.size)
    for y in range(N):
        row = layer.crop((0, y, N, y + 1))
        out.paste(row, (round((pivot_y - y) * slope), y))
    return out


def lift_tail(layer, degrees, root_x):
    """Columns left of the root rise the farther they are from it."""
    slope = math.tan(math.radians(degrees))
    out = Image.new("RGBA", layer.size)
    for x in range(N):
        column = layer.crop((x, 0, x + 1, N))
        out.paste(column, (x, -round(max(0.0, root_x - x) * slope)))
    return out


def shifted(layer, dx, dy):
    out = Image.new("RGBA", layer.size)
    out.paste(layer, (round(dx), round(dy)))
    return out


def squashed(layer, factor, base):
    """Stretches vertically about the row `base`."""
    out = Image.new("RGBA", layer.size)
    src, dst = layer.load(), out.load()
    for y in range(N):
        source = round(base + (y - base) / factor)
        if 0 <= source < N:
            for x in range(N):
                dst[x, y] = src[x, source]
    return out


def split(view, profile):
    bottom = max(y for _, y in view)
    soles = [x for x, y in view if y >= bottom - 1]
    centre = (min(soles) + max(soles)) / 2.0
    ox, oy = round(N / 2 - 0.5 - centre), FOOT - 1 - bottom
    middle = max(x for x, _ in view) / 2.0
    parts = {name: Image.new("RGBA", (N, N)) for name in ("head", "torso", "cape", "arm")}
    for (x, y), c in view.items():
        if y >= bottom - 7 and abs(x - centre) <= (7 if profile else 12):
            continue  # legs are redrawn
        cx, cy = x + ox, y + oy
        if cy < HEAD:
            name = "head"
        elif profile and x < middle - 5 and cy >= 31:
            name = "cape"
        elif not profile and x < middle - 9 and cy >= 29:
            name = "cape"
        elif not profile and x > middle + 9 and cy >= 29:
            name = "arm"
        else:
            name = "torso"
        if not (0 <= cx < N and 0 <= cy < N):
            continue
        if profile and cy > HIP + (3 if name == "cape" else 0):
            continue  # the hem rides up while running, so the legs show
        parts[name].putpixel((cx, cy), c)
        # overlaps stay on the torso, so turning a part never opens a slit at the neck or the cape root
        edge = middle - 5 if profile else middle - 9
        if (name == "head" and cy >= HEAD - 5) or (name == "cape" and x >= edge - 5):
            parts["torso"].putpixel((cx, cy), c)
    return parts, middle + ox


def profile_leg(canvas, hip_x, hip_y, v, t, near):
    """One jointed leg. t in [0,0.5): planted and sweeping back; [0.5,1): swinging forward in an arc."""
    stride, kick = v["stride"], v["kick"]
    if t < 0.5:
        foot_x, raise_, bend = hip_x + stride * (1 - 4 * t), 0.0, 1.0
    else:
        s = (t - 0.5) * 2
        foot_x, raise_, bend = hip_x - stride * math.cos(math.pi * s), kick * math.sin(math.pi * s), 4.0
    foot = (foot_x, FOOT - 4 - raise_)
    knee = ((hip_x + foot[0]) / 2 + bend, (hip_y + foot[1]) / 2 + 1)
    heel_up = 2 if t >= 0.5 and t < 0.75 else 0  # toe points down as the foot leaves the ground
    jointed(canvas, (hip_x, hip_y), knee, foot, near, heel_up)


def jointed(canvas, hip, knee, foot, near, heel_up):
    """Thigh, shin and boot along the three given points."""
    cloth, boot, shine = (C["m"], C["p"], C["g"]) if near else (C["d"], C["m"], C["p"])
    draw = ImageDraw.Draw(canvas)
    for width, colour in ((7, C["K"]), (5, cloth)):
        draw.line([hip, knee, foot], fill=colour, width=width, joint="curve")
    x, y = round(foot[0]), round(foot[1])
    shape = [(x - 3, y - 1 - heel_up), (x + 2, y - 1), (x + 5, y + 1), (x + 5, y + 3), (x - 3, y + 3 - heel_up)]
    draw.polygon(shape, fill=boot, outline=C["K"])
    draw.line([(x - 1, y), (x + 2, y + 1)], fill=shine)


def front_leg(canvas, start, lift):
    for row, line in enumerate(sheet.LEG):
        for column, key in enumerate(line):
            if key != ".":
                canvas.putpixel((start + column, sheet.LEG_TOP + row - lift), C[key])
    for up in (1, 2, 3, 4, 5):
        for column, key in enumerate(sheet.LEG[0]):
            if key != ".":
                canvas.putpixel((start + column, sheet.LEG_TOP - lift - up), C[key])


def close_slits(image):
    """Rotating parts leaves one or two pixel cracks: paint them from whatever sits on both sides."""
    for _ in range(2):
        src = image.copy().load()
        for y in range(1, N - 1):
            for x in range(1, N - 1):
                if src[x, y][3]:
                    continue
                for a, b in ((src[x, y - 1], src[x, y + 1]), (src[x - 1, y], src[x + 1, y])):
                    if a[3] and b[3]:
                        image.putpixel((x, y), a if sum(a[:3]) >= sum(b[:3]) else b)
                        break
    return image


def frame(view, profile, v, i):
    parts, middle = split(view, profile)
    t = i / 8.0
    wave = 2 * math.pi * t
    canvas = Image.new("RGBA", (N, N))
    # two steps per cycle: low and squashed on contact (frames 0, 4), high and stretched between
    air = abs(math.sin(wave))
    dy = round(1 + v["bounce"] * (1 - air) - 1)
    stretch = 1 - v["squash"] + 2 * v["squash"] * air
    head_dy = round(1 + v["bounce"] * (1 - abs(math.sin(wave - math.pi / 4))))
    flutter = v["cape"][1] * math.sin(2 * wave - 1.2)

    if profile:
        hip = (middle - 1, HIP - 2 + dy)
        profile_leg(canvas, hip[0] - 1, hip[1], v, (t + 0.5) % 1, False)
        profile_leg(canvas, hip[0] + 1, hip[1], v, t, True)
        lean = v["lean"] + 3 * math.cos(2 * wave)
        shoulder = (middle - 3, 32)
        cape = lift_tail(parts["cape"], v["cape"][0] + flutter, shoulder[0])
        upper = Image.new("RGBA", (N, N))
        upper.alpha_composite(parts["torso"])
        upper.alpha_composite(cape)
        canvas.alpha_composite(shifted(lean_over(upper, lean, HIP), 0, dy))
        # the head only travels: turning it would smear the face
        nod = (HIP - HEAD) * math.tan(math.radians(lean))
        canvas.alpha_composite(shifted(parts["head"], nod, max(0, head_dy + (1 if v["lean"] > 12 else 0))))
    else:
        for side, phase in ((-1, t), (1, (t + 0.5) % 1)):
            lift = round(v["kick"] * max(0.0, -math.sin(2 * math.pi * phase)))
            start = round(middle - 1) - 9 if side < 0 else round(middle - 1) + 2
            front_leg(canvas, start, lift)
        tilt = v["tilt"] * math.sin(wave)
        pivot = (middle, HIP)
        left, right = (middle - 8, 31), (middle + 8, 31)
        upper = Image.new("RGBA", (N, N))
        upper.alpha_composite(parts["torso"])
        upper.alpha_composite(rotate(parts["arm"], -v["arm"] * max(0.0, math.sin(wave)), right))
        upper.alpha_composite(rotate(parts["cape"], v["cape"][0] * 0.4 + flutter, left))
        canvas.alpha_composite(shifted(lean_over(upper, tilt, HIP), 0, dy))
        nod = (HIP - HEAD) * math.tan(math.radians(tilt)) * 0.6
        canvas.alpha_composite(shifted(parts["head"], nod, max(0, head_dy + v["lean"] // 10)))
    return close_slits(canvas)


def board(cells, label):
    canvas = Image.new("RGBA", (N * 4, N), GRASS)
    for column, cell in enumerate(cells):
        canvas.alpha_composite(cell, (column * N, 0))
    canvas = canvas.resize((canvas.width * 4, canvas.height * 4), Image.Resampling.NEAREST).convert("RGB")
    ImageDraw.Draw(canvas).text((8, 6), label, fill=(255, 255, 255))
    return canvas


def tidy(image):
    """Rotation roughens the edges: drop stray ink and close the outline around every coloured pixel."""
    ink = recolor.INK
    for stray in (True, False):
        src = image.copy().load()
        for y in range(N):
            for x in range(N):
                sides = [src[i, j] for i, j in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1))
                         if 0 <= i < N and 0 <= j < N]
                if stray and src[x, y] == ink and sum(1 for c in sides if c[3]) <= 1:
                    image.putpixel((x, y), (0, 0, 0, 0))
                elif not stray and not src[x, y][3] and any(c[3] and c != ink for c in sides):
                    image.putpixel((x, y), ink)
    return image


def game_cells(views, flipped, v, i, ramps):
    """Front, right, back, left: the row order of the game sheet."""
    cells = (frame(views["front"], False, v, i), frame(views["right"], True, v, i),
             frame(views["back"], False, v, i), frame(flipped, True, v, i).transpose(MIRROR))
    return [tidy(recolor.recolour(cell, ramps)) for cell in cells]


RUN_COLUMN = sheet.COLS  # first column after the airborne pose (PlayerSheet.RunColumn)


def apply(walk="walk", run="A"):
    """Writes the walk into columns 4-11 and the run after the last column of the game sheet (after recolor.py)."""
    views = sheet.cut()
    width = max(x for x, _ in views["left"])
    flipped = {(width - x, y): c for (x, y), c in views["left"].items()}
    base = Image.open(recolor.GAME).convert("RGBA").crop((0, 0, sheet.COLS * N, 4 * N))
    game = Image.new("RGBA", ((RUN_COLUMN + 8) * N, 4 * N))
    game.paste(base, (0, 0))
    for name, first, file in ((walk, 4, "final_walk.gif"), (run, RUN_COLUMN, "final_run.gif")):
        frames = []
        for i in range(8):
            cells = game_cells(views, flipped, VARIANTS[name], i, recolor.VARIANTS["A"])
            for row, cell in enumerate(cells):
                game.paste(cell, ((first + i) * N, row * N))
            frames.append(board(cells, file[6:-4]))
        frames[0].save(os.path.join(OUT, file), save_all=True, append_images=frames[1:],
                       duration=90 if name == walk else 62, loop=0)  # the speeds the game plays them at
    game.save(recolor.GAME)


def main():
    views = sheet.cut()
    width = max(x for x, _ in views["left"])
    flipped = {(width - x, y): c for (x, y), c in views["left"].items()}
    ramps = recolor.VARIANTS["A"]
    strip = Image.new("RGB", (N * 8 * 3, N * 3 * 6))
    for row, (name, v) in enumerate(VARIANTS.items()):
        frames = []
        for i in range(8):
            cells = [recolor.recolour(cell, ramps) for cell in (
                frame(views["front"], False, v, i), frame(views["right"], True, v, i),
                frame(views["back"], False, v, i), frame(flipped, True, v, i).transpose(MIRROR))]
            frames.append(board(cells, name))
            for line, cell in enumerate((cells[1], cells[0])):
                side = Image.new("RGBA", (N, N), GRASS)
                side.alpha_composite(cell)
                strip.paste(side.resize((N * 3, N * 3), 0), (i * N * 3, (row * 2 + line) * N * 3))
        frames[0].save(os.path.join(OUT, f"run_{name}.gif"), save_all=True, append_images=frames[1:],
                       duration=v["millis"], loop=0)
    strip.save(os.path.join(OUT, "strip.png"))


if __name__ == "__main__":
    apply() if sys.argv[1:] == ["apply"] else main()
