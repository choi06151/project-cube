"""Dash columns (PlayerSheet 18-34) for both game sheets, posed on the walk rig: wind up, lunge, skid to a stop.

Also writes the dust puff strip the dash leaves on the ground. Run by build.py, before the finishing pass.
"""
import math
import os
import sys
import uuid

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
CANDIDATES = os.path.dirname(os.path.dirname(HERE))
for folder in ("player-walk-v2", "player-diagonal-v2"):
    sys.path.insert(0, os.path.join(CANDIDATES, folder, "gen"))
import diagonal  # noqa: E402
import walk  # noqa: E402
from walk import FOOT, HEAD, HIP, MIRROR, N, recolor, sheet  # noqa: E402

FIRST = 18
ANKLE = FOOT - 4


def key(lean, crouch, cape, near, far, arm=0, nod=0):
    """near/far = (forward, raised) of each foot from the hip; cape = degrees lifted behind."""
    return dict(lean=lean, crouch=crouch, cape=cape, near=near, far=far, arm=arm, nod=nod)


# wind up (5): sink and coil back, then throw the weight forward
START = [key(-3, 1, -2, (3, 0), (-3, 0), -6),
         key(-7, 3, -8, (4, 0), (-4, 0), -14, 1),
         key(5, 4, -4, (5, 0), (-5, 0), -8, 1),
         key(20, 3, 12, (7, 0), (-8, 2), 14, 1),
         key(29, 2, 24, (9, 2), (-10, 3), 26, 1)]
# burst (6): a long low lunge, only the cape and the legs flutter
BURST = [key(31, 3, cape, near, far, 30, 1) for cape, near, far in (
    (28, (10, 3), (-11, 3)), (33, (11, 2), (-10, 4)), (30, (10, 3), (-11, 5)),
    (25, (9, 2), (-12, 4)), (29, (10, 1), (-11, 3)), (32, (11, 2), (-10, 3)))]
# brake (6): heels dug in, body thrown back, cape carried past, then stand up
STOP = [key(-11, 4, 20, (9, 0), (-5, 0), 20),
        key(-13, 4, 6, (9, 0), (-4, 0), 8, 1),
        key(-8, 3, -10, (7, 0), (-4, 0), -12, 1),
        key(-4, 2, -8, (5, 0), (-3, 0), -10),
        key(-1, 1, -3, (4, 0), (-2, 0), -4),
        key(0, 0, 0, (3, 0), (-2, 0))]
POSES = START + BURST + STOP


def trailing(layer, root, factor):
    """Pulls the cape out behind: a deliberate smear, so it may widen the pixel columns."""
    left = layer.crop((0, 0, root, N))
    wide = left.resize((round(root * factor), N), Image.Resampling.NEAREST)
    out = layer.copy()
    out.paste((0, 0, 0, 0), (0, 0, root, N))
    out.alpha_composite(wide.crop((max(0, wide.width - root), 0, wide.width, N)), (max(0, root - wide.width), 0))
    return out


def profile(parts, middle, pose, slope=0.0):
    """Side and diagonal views. `slope` = how far a forward foot drops (toward us) or rises (away) on a diagonal."""
    canvas = Image.new("RGBA", (N, N))
    dy = pose["crouch"]
    hip_y = HIP - 2 + dy
    for near, side, (forward, raised) in ((False, -2, pose["far"]), (True, 2, pose["near"])):
        foot = (middle + side + forward, min(ANKLE + 1, ANKLE - raised + round(forward * slope)))
        bend = 5 if forward > 3 else 2  # the front knee drives, the back leg trails straighter
        knee = ((middle + side + foot[0]) / 2 + bend - (3 if forward < 0 else 0), (hip_y + foot[1]) / 2 + 1)
        walk.jointed(canvas, (middle + side, hip_y), knee, foot, near, 3 if raised > 1 else 0)
    upper = Image.new("RGBA", (N, N))
    upper.alpha_composite(parts["torso"])
    stretch = 1 + max(0.0, pose["cape"] - 12) / 40.0  # only the fast frames smear
    upper.alpha_composite(walk.lift_tail(trailing(parts["cape"], int(middle - 3), stretch), pose["cape"], middle - 5))
    upper.alpha_composite(walk.rotate(parts["arm"], pose["arm"], (middle + 7, 31)))
    canvas.alpha_composite(walk.shifted(walk.lean_over(upper, pose["lean"], HIP), 0, dy))
    nod = (HIP - HEAD) * math.tan(math.radians(pose["lean"]))
    canvas.alpha_composite(walk.shifted(parts["head"], nod, dy + pose["nod"]))
    return walk.close_slits(canvas)


def facing(parts, middle, pose, toward):
    """Front (toward = +1) and back (-1): the lean reads as the head and shoulders dipping and the legs splitting."""
    canvas = Image.new("RGBA", (N, N))
    dy = pose["crouch"]
    stride = max(0, pose["near"][0] - 3)
    for side, raised in ((-1, pose["near"][1]), (1, pose["far"][1] + stride // 2)):
        start = round(middle - 1) - 9 - stride // 4 if side < 0 else round(middle - 1) + 2 + stride // 4
        walk.front_leg(canvas, start, raised)
    lean = pose["lean"]
    flare = pose["cape"]
    upper = Image.new("RGBA", (N, N))
    upper.alpha_composite(parts["torso"])
    upper.alpha_composite(walk.rotate(parts["arm"], -max(0, flare) * 1.1, (middle + 8, 31)))
    upper.alpha_composite(walk.rotate(parts["cape"], flare * 1.1, (middle - 8, 31)))
    canvas.alpha_composite(walk.shifted(upper, 0, dy))
    dip = round(toward * lean / 8.0)
    canvas.alpha_composite(walk.shifted(parts["head"], 0, dy + pose["nod"] + max(-1, dip)))
    return walk.close_slits(canvas)


def paint(cell):
    return walk.tidy(recolor.recolour(cell, recolor.VARIANTS["A"]))


def dust():
    """Six frames of a low puff that grows and breaks up: two flat palette tones, no soft edges."""
    light, shade = recolor.rgba("b9c4d4"), recolor.rgba("7d879e")
    strip = Image.new("RGBA", (6 * 32, 16))
    for i in range(6):
        frame = Image.new("RGBA", (32, 16))
        draw = ImageDraw.Draw(frame)
        grow, rise = 2 + i, i // 2
        for x, size in ((10 - i, grow), (16, grow + 1 - i // 2), (22 + i, grow - 1)):
            r = max(1, min(5, size) - max(0, i - 3) * 2)
            draw.ellipse([x - r, 13 - r - rise, x + r, 13 + max(0, r - 2) - rise], fill=shade)
            draw.ellipse([x - r + 1, 13 - r - rise, x + r - 1, 12 - rise], fill=light)
        strip.paste(frame, (i * 32, 0))
    return strip


def save_with_meta(image, path):
    image.save(path)
    if not os.path.exists(path + ".meta"):
        with open(recolor.GAME + ".meta", encoding="utf-8") as handle:
            meta = handle.read()
        with open(path + ".meta", "w", encoding="utf-8", newline="\n") as handle:
            handle.write(meta.replace(meta.split("guid: ")[1].split()[0], uuid.uuid4().hex))


def main():
    views = sheet.cut()
    width = max(x for x, _ in views["left"])
    flipped = {(width - x, y): c for (x, y), c in views["left"].items()}
    straight = {name: walk.split(views[name], name == "right") for name in ("front", "right", "back")}
    straight["left"] = walk.split(flipped, True)
    down_view, up_view = diagonal.front_three_quarter(views), diagonal.back_three_quarter(views)
    down = (diagonal.split(*down_view), down_view[1])
    up = (diagonal.split(*up_view), up_view[1])

    main_path = recolor.GAME
    diagonal_path = diagonal.TARGET
    base = Image.open(main_path).convert("RGBA")
    slanted = Image.open(diagonal_path).convert("RGBA")
    for i, pose in enumerate(POSES):
        x = (FIRST + i) * N
        rows = (facing(*straight["front"], pose, 1), profile(*straight["right"], pose),
                facing(*straight["back"], pose, -1), profile(*straight["left"], pose).transpose(MIRROR))
        for row, cell in enumerate(rows):
            base.paste(paint(cell), (x, row * N))
        south_east = paint(profile(*down, pose, 0.3))
        north_east = paint(profile(*up, pose, -0.3))
        for row, cell in enumerate((south_east, north_east, north_east.transpose(MIRROR), south_east.transpose(MIRROR))):
            slanted.paste(cell, (x, row * N))
    base.save(main_path)
    slanted.save(diagonal_path)
    save_with_meta(dust(), os.path.join(os.path.dirname(main_path), "dash_dust.png"))


if __name__ == "__main__":
    main()
