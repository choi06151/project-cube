"""Player sheet candidate v4: all views sampled from the director's 4-direction reference.

Only the body is kept: the floating cube, back ring and sparks are weapon/part references, not body.
Rows S, E, N, W (W mirrors E). 56px cells, 36 columns.
"""
import math
import os
import uuid

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
DEST = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-sheet-v4")
META = os.path.join(ROOT, "Assets", "03.Art", "Player", "AshenCandidate", "ashen_idle_sheet.png.meta")

N, COLS = 56, 36
ZOOM = 6             # polygons below are traced on a 6x enlargement of the reference
PITCH = 10.2         # one art pixel in that enlargement
FOOT_LINE = 50       # first empty row below the feet (game pivot)

BODY = {
    "front": [(125, 215), (140, 180), (170, 175), (205, 175), (225, 155), (262, 168), (272, 200), (300, 235),
              (297, 265), (268, 290), (292, 300), (292, 338), (272, 346), (292, 362), (322, 395), (337, 415),
              (337, 464), (310, 464), (292, 445), (276, 450), (272, 497), (170, 497), (170, 455), (136, 442),
              (130, 470), (100, 470), (88, 374), (140, 350), (170, 330), (143, 325), (143, 295), (190, 285),
              (168, 280), (125, 250)],
    "side": [(595, 232), (620, 210), (625, 176), (680, 156), (720, 163), (732, 190), (764, 214), (764, 262),
             (742, 270), (737, 295), (752, 300), (752, 362), (736, 366), (726, 396), (714, 420), (726, 498),
             (670, 498), (664, 450), (642, 450), (618, 488), (598, 482), (600, 440), (538, 437), (538, 403),
             (580, 373), (630, 350), (655, 345), (635, 325), (635, 295), (660, 285), (612, 272), (595, 252)],
    "back": [(1018, 215), (1048, 190), (1084, 156), (1130, 163), (1160, 188), (1196, 228), (1196, 264),
             (1176, 272), (1170, 290), (1140, 300), (1166, 306), (1166, 366), (1222, 395), (1240, 420),
             (1240, 460), (1214, 460), (1208, 442), (1172, 450), (1176, 498), (1060, 498), (1060, 466),
             (1012, 466), (1008, 472), (982, 472), (983, 410), (1030, 355), (1030, 305), (1075, 295),
             (1040, 280), (1018, 255)],
}


PALETTE = {
    "K": "231e2a", "D": "3b2d40", "m": "5d4560", "p": "73578a", "P": "8f6d9e", "M": "8f7280",
    "d": "a48a8c", "h": "bfa6a2", "H": "dcc4b6", "c": "d3b08c", "C": "efd4a0", "S": "f6cf6c", "s": "c08c48",
}
RGBA = {k: tuple(int(v[i:i + 2], 16) for i in (0, 2, 4)) + (255,) for k, v in PALETTE.items()}


def nearest(colour):
    return min(RGBA.values(), key=lambda c: sum((a - b) ** 2 for a, b in zip(c[:3], colour[:3])))


# the face is only a few reference pixels and blurs away when sampled: (first column, row, letters)
FACE = {
    "front": [(13, 9, "sSSSs"), (13, 10, "SKSKS"), (13, 11, "SKSKS"), (13, 12, "sSSSs")],
    "side": [(19, 9, "SS"), (18, 10, "SSKS"), (18, 11, "SSKS"), (18, 12, "sSS")],
}


def sample():
    ref = Image.open(os.path.join(OUT, "reference_4dir.png")).convert("RGB")
    big = ref.resize((ref.width * ZOOM, ref.height * ZOOM), Image.Resampling.BICUBIC)
    background = ref.getpixel((3, 100))
    raw = {}
    for name, polygon in BODY.items():
        mask = Image.new("L", big.size, 0)
        ImageDraw.Draw(mask).polygon(polygon, fill=255)
        left, top = min(x for x, _ in polygon), 155
        pixels = {}
        for row in range(34):
            for col in range(27):
                x, y = int(left + (col + 0.5) * PITCH), int(top + (row + 0.5) * PITCH)
                if y >= big.height or not mask.getpixel((x, y)):
                    continue
                patch = big.crop((x - 2, y - 2, x + 3, y + 3)).resize((1, 1), Image.Resampling.BOX).getpixel((0, 0))
                if sum((a - b) ** 2 for a, b in zip(patch, background)) > 15 ** 2:
                    pixels[(col, row)] = patch
        raw[name] = pixels

    # crisp clusters: snap to the reference's key colours instead of keeping blurred in-between tones
    views = {name: {k: nearest(c) for k, c in pixels.items()} for name, pixels in raw.items()}

    for name, rows in FACE.items():
        for first, row, letters in rows:
            views[name].update({(first + i, row): RGBA[c] for i, c in enumerate(letters)})

    ink = min((c for v in views.values() for c in v.values()), key=lambda c: sum(c[:3]))
    for view in views.values():  # redraw the outline the dark background swallowed
        edge = {(x + dx, y + dy) for (x, y), c in view.items() if sum(c[:3]) >= 160
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))}
        view.update({key: ink for key in edge if key not in view})
    return views


def pose(bob=0, stride=0, lift_a=0, lift_b=0, lean=0, sway=0, stream=0):
    return dict(bob=bob, stride=stride, lift_a=lift_a, lift_b=lift_b, lean=lean, sway=sway, stream=stream)


def poses():
    """One pose per column, in PlayerSheet order. Body control only: the weapon floats and moves on its own."""
    out = [pose(bob=(0, 0, 1, 1)[i], sway=(0, 0, 1, 0)[i]) for i in range(4)]
    out += [pose(bob=(1, 0, 0, 0, 1, 0, 0, 0)[i], stride=(3, 2, 0, -2, -3, -2, 0, 2)[i],
                 lift_a=(0, 0, 0, 0, 0, 1, 2, 1)[i], lift_b=(0, 1, 2, 1, 0, 0, 0, 0)[i],
                 sway=(0, -1, -1, 0, 0, -1, -1, 0)[i]) for i in range(8)]
    out += [pose(bob=(0, 1, 0, 0, 1, 0)[i], lean=(-1, -2, 1, 2, 1, 0)[i], stream=(0, 0, 2, 2, 1, 0)[i])
            for i in range(6)]
    out += [pose(bob=(1, 2, 3, 1, 0)[i], lean=(0, -1, 0, 2, 3)[i], stream=(0, 0, 1, 2, 2)[i]) for i in range(5)]
    out += [pose(bob=(0, 0, 1, 1, 1, 0)[i], lean=2, lift_a=2, lift_b=2, stride=2, stream=(2, 3, 2, 1, 2, 3)[i])
            for i in range(6)]
    out += [pose(bob=(0, 2, 3, 2, 1, 0)[i], lean=(2, 1, 0, 0, 0, 0)[i], stream=(2, 1, 0, 0, 0, 0)[i])
            for i in range(6)]
    out.append(pose(lift_a=3, lift_b=3, lean=1, stream=2))  # airborne
    assert len(out) == COLS
    return out


def frame(view, name, p):
    img = Image.new("RGBA", (N, N))
    bottom = max(y for _, y in view)
    soles = [x for x, y in view if y == bottom]
    sole_centre = (min(soles) + max(soles)) / 2.0
    # only what sits under the legs: cape tips reaching the same rows stay with the cape
    boots = {(x, y): c for (x, y), c in view.items() if y >= bottom - 3 and abs(x - sole_centre) <= 7}
    centre = (min(x for x, _ in boots) + max(x for x, _ in boots)) / 2.0
    body_centre = (min(x for x, _ in view) + max(x for x, _ in view)) / 2.0
    ox = round(27.5 - centre)
    oy = FOOT_LINE - 1 - bottom

    def put(x, y, colour):
        if 0 <= x < N and 0 <= y < N:
            img.putpixel((x, y), colour)

    if name == "side":
        # one boot is visible in profile: the far leg is a shaded copy stepping the opposite way
        far = -p["stride"]
        if p["stride"] or p["lift_b"]:
            for (x, y), c in boots.items():
                put(x + ox + far, y + oy - p["lift_b"], tuple(v * 2 // 3 for v in c[:3]) + (255,))
        for (x, y), c in boots.items():
            put(x + ox + p["stride"], y + oy - p["lift_a"], c)
    else:
        for (x, y), c in boots.items():
            put(x + ox, y + oy - (p["lift_a"] if x < centre else p["lift_b"]), c)

    for (x, y), c in view.items():
        if (x, y) in boots:
            continue
        reach = abs(x - body_centre) - 5
        dy = p["bob"]
        if y >= 17 and reach > 0:  # cape flaps and sleeves follow the motion, more at the tips
            dy += round((p["sway"] - p["stream"]) * min(1.0, reach / 5.0))
        put(x + ox + (p["lean"] if name == "side" else p["lean"] // 2), y + oy + dy, c)
    return img


def write_asset(image, name):
    image.save(os.path.join(OUT, name))
    path = os.path.join(DEST, name)
    image.save(path)
    if not os.path.exists(path + ".meta"):
        with open(META, encoding="utf-8") as source:
            meta = source.read().replace("0f4c662c0cbdf0c11828e10b0ad2f363", uuid.uuid4().hex)
        with open(path + ".meta", "w", encoding="utf-8", newline="\n") as target:
            target.write(meta)


def on_grass(image, scale):
    canvas = Image.new("RGBA", image.size, (74, 90, 46, 255))
    canvas.alpha_composite(image)
    return canvas.resize((image.width * scale, image.height * scale), Image.Resampling.NEAREST)


def preview(sheet, first, count, millis, name):
    frames = []
    for i in range(count):
        row = Image.new("RGBA", (N * 4, N))
        for r in range(4):
            row.paste(sheet.crop(((first + i) * N, r * N, (first + i + 1) * N, (r + 1) * N)), (r * N, 0))
        frames.append(on_grass(row, 6).convert("RGB"))
    frames[0].save(os.path.join(OUT, name), save_all=True, append_images=frames[1:], duration=millis, loop=0)


def main():
    views = sample()
    sheet = Image.new("RGBA", (N * COLS, N * 4))
    for col, p in enumerate(poses()):
        side = frame(views["side"], "side", p)
        rows = (frame(views["front"], "front", p), side, frame(views["back"], "back", p),
                side.transpose(Image.Transpose.FLIP_LEFT_RIGHT))
        for row, image in enumerate(rows):
            sheet.paste(image, (col * N, row * N))

    os.makedirs(DEST, exist_ok=True)
    write_asset(sheet, "player_sheet_v4.png")
    write_asset(sheet.crop((0, 0, N * 4, N * 4)), "CHR_Player_Idle.png")
    write_asset(sheet.crop((N * 4, 0, N * 12, N * 4)), "CHR_Player_Move.png")
    preview(sheet, 0, 4, 180, "idle.gif")
    preview(sheet, 4, 8, 100, "move.gif")
    four = Image.new("RGBA", (N * 4, N))
    for i in range(4):
        four.paste(sheet.crop((0, i * N, N, (i + 1) * N)), (i * N, 0))
    on_grass(four, 8).save(os.path.join(OUT, "idle4dir.png"))
    on_grass(sheet.crop((N * 4, 0, N * 12, N * 4)), 4).save(os.path.join(OUT, "move.png"))


if __name__ == "__main__":
    main()
