"""Three walk-cycle candidates for the director to pick from. The game sheet is not touched."""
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
MIRROR = Image.Transpose.FLIP_LEFT_RIGHT
BOB = (1, 0, -1, 0, 1, 0, -1, 0)
STRIDE = (3, 2, 0, -2, -3, -2, 0, 2)

# body / lift are pixels per frame (body: + is down); right foot repeats the left half a cycle later
VARIANTS = {
    "A": dict(body=BOB, lift=(0, 0, 0, 0, 0, 1, 3, 1), sway=(0, 1, 1, 0, 0, -1, -1, 0), arm=1,
              wave=1.5, stream=1, lean=1, nod=0, millis=90),
    "B": dict(body=(1, -2, -3, -1, 1, -2, -3, -1), lift=(0, 0, 0, 0, 0, 2, 4, 2), sway=(0,) * 8, arm=2,
              wave=2.5, stream=0, lean=0, nod=0, millis=90),
    "C": dict(body=(2, 0, -1, 0, 2, 0, -1, 0), lift=(0, 0, 0, 0, 1, 3, 4, 2), sway=(0,) * 8, arm=2,
              wave=2.0, stream=3, lean=4, nod=1, millis=70),
}


def frame(view, profile, v, i):
    img = Image.new("RGBA", (N, N))
    bottom = max(y for _, y in view)
    soles = [x for x, y in view if y >= bottom - 1]
    centre = (min(soles) + max(soles)) / 2.0
    boots = {(x, y): c for (x, y), c in view.items() if y >= bottom - 7 and abs(x - centre) <= (7 if profile else 12)}
    body_centre = max(x for x, _ in view) / 2.0
    ox = round(N / 2 - 0.5 - centre)
    oy = FOOT - 1 - bottom
    lift_a, lift_b = v["lift"][i], v["lift"][(i + 4) % 8]

    def put(x, y, colour):
        if 0 <= x < N and 0 <= y < N:
            img.putpixel((x, y), colour)

    if profile:
        def leg(offset, lift, shade):
            top = min(y for _, y in boots)
            for (x, y), c in boots.items():
                colour = tuple(t * shade // 3 for t in c[:3]) + (255,)
                put(x + ox + offset, y + oy - lift, colour)
                if y == top:  # stretch the shin up so a raised body never leaves a slit above the boot
                    for up in (1, 2, 3):
                        put(x + ox + offset, y + oy - lift - up, colour)

        stride = STRIDE[i]
        leg(sheet.FAR_LEG - stride, lift_b, 2)
        leg(stride, lift_a, 3)
    else:
        for side, lift in ((-1, lift_a), (1, lift_b)):
            start = min(x for x, _ in boots if (x - centre) * side > 0) + ox
            for row, line in enumerate(sheet.LEG):
                for column, key in enumerate(line):
                    if key != ".":
                        put(start + column, sheet.LEG_TOP + row - lift, sheet.LEG_COLOURS[key])
            for up in (1, 2, 3):
                for column, key in enumerate(sheet.LEG[0]):
                    if key != ".":
                        put(start + column, sheet.LEG_TOP - lift - up, sheet.LEG_COLOURS[key])

    body = v["body"][i]
    head = v["body"][(i - 1) % 8] + v["nod"]  # the head arrives one frame late
    sway = 0 if profile else v["sway"][i]
    swing = round(v["arm"] * math.cos(2 * math.pi * i / 8))

    def place(x, y, dx, dy, colour):
        lean = round(v["lean"] * max(0, FOOT - (y + oy)) / FOOT) if profile else 0
        put(x + ox + dx + lean, y + oy + dy, colour)

    pixels = [(p, c) for p, c in view.items() if p not in boots]
    for (x, y), c in pixels:
        if y + oy < 24:
            continue
        reach = abs(x - body_centre) - 9
        dx, dy = sway, body
        if y + oy >= 28 and reach > 0:
            tip = min(1.0, reach / 9.0)
            trailing = profile and x < body_centre  # profile: only the cape behind trails
            if not profile and x > body_centre:
                dy += swing
            elif not profile or trailing:  # the leading hand stays put in profile, or it tears off the sleeve
                dy += round(tip * (v["wave"] * math.sin(2 * math.pi * i / 4 - reach / 5.0) - v["stream"]))
                if trailing:
                    dx -= round(tip * v["stream"])
                    place(x, y, dx + 1, dy, c)  # stretched columns would otherwise leave slits
        place(x, y, dx, dy, c)
    for (x, y), c in pixels:
        if y + oy < 27:
            place(x, y, sway, head, c)
    sheet.shade_between_legs(img, min(x for x, _ in boots) + ox, max(x for x, _ in boots) + ox)
    return img


def rows(views, v, i):
    width = max(x for x, _ in views["left"])
    flipped = {(width - x, y): c for (x, y), c in views["left"].items()}
    return (frame(views["front"], False, v, i), frame(views["right"], True, v, i),
            frame(views["back"], False, v, i), frame(flipped, True, v, i).transpose(MIRROR))


def board(cells, label):
    canvas = Image.new("RGBA", (N * 4, N), (74, 90, 46, 255))
    for column, cell in enumerate(cells):
        canvas.alpha_composite(cell, (column * N, 0))
    canvas = canvas.resize((canvas.width * 4, canvas.height * 4), Image.Resampling.NEAREST).convert("RGB")
    ImageDraw.Draw(canvas).text((8, 6), label, fill=(255, 255, 255))
    return canvas


def save_gif(frames, name, millis):
    frames[0].save(os.path.join(OUT, name), save_all=True, append_images=frames[1:], duration=millis, loop=0)


def main():
    views = sheet.cut()
    ramps = recolor.VARIANTS["A"]
    strip = Image.new("RGB", (N * 8 * 3, N * 3 * 3))
    for row, (name, v) in enumerate(VARIANTS.items()):
        frames = []
        for i in range(8):
            cells = [recolor.recolour(cell, ramps) for cell in rows(views, v, i)]
            frames.append(board(cells, name))
            side = Image.new("RGBA", (N, N), (74, 90, 46, 255))
            side.alpha_composite(cells[1])
            strip.paste(side.resize((N * 3, N * 3), 0), (i * N * 3, row * N * 3))
        save_gif(frames, f"walk_{name}.gif", v["millis"])
    strip.save(os.path.join(OUT, "strip_side.png"))

    game = Image.open(recolor.GAME).convert("RGBA")
    now = [board([game.crop(((4 + i) * N, r * N, (5 + i) * N, (r + 1) * N)) for r in range(4)], "now")
           for i in range(8)]
    save_gif(now, "walk_now.gif", 90)


if __name__ == "__main__":
    main()
