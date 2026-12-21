"""Player sheet candidate v5: the director's 4-direction reference pixels, 1:1.

No resampling. The front/back legs are redrawn by hand (see LEG); otherwise only the background, floating cube, back ring and sparks are removed
(the latter three are weapon/part references). Cells are 112px; rows S, E, N, W; 36 columns.
"""
import os
import uuid

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
DEST = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-sheet-v5")
META = os.path.join(ROOT, "Assets", "03.Art", "Player", "AshenCandidate", "ashen_idle_sheet.png.meta")

# the old explorer fills 50 of its 56px cell; this body is 59px, so a 66px cell gives the same on-screen height
N, COLS = 66, 36
FOOT_LINE = 59  # first empty row below the feet: the same pivot ratio as the 56px sheet
GAME = os.path.join(ROOT, "Assets", "03.Art", "Resources", "Player", "player_default.png")
UNIT = 2         # reference pixels moved per animation step
FAR_LEG = 5      # profile: how far ahead the far leg stands, so both legs read at rest

# traced on a 6x enlargement of the reference
BODY = {
    "front": [(122, 214), (138, 178), (170, 170), (206, 170), (226, 152), (264, 164), (276, 198), (303, 232),
              (300, 266), (272, 292), (294, 298), (295, 338), (276, 348), (296, 362), (325, 393), (338, 414),
              (340, 466), (308, 466), (292, 448), (278, 452), (274, 499), (168, 499), (168, 456), (136, 446),
              (131, 472), (98, 472), (86, 372), (138, 347), (168, 328), (141, 326), (141, 293), (186, 283),
              (164, 278), (122, 250)],
    "right": [(592, 232), (618, 207), (622, 173), (680, 154), (722, 160), (736, 188), (766, 212), (766, 264),
              (744, 272), (740, 295), (754, 300), (754, 364), (738, 368), (728, 398), (718, 420), (729, 500),
              (668, 500), (662, 452), (642, 452), (620, 490), (596, 484), (598, 442), (536, 439), (536, 401),
              (578, 371), (628, 348), (652, 343), (633, 325), (633, 293), (658, 283), (608, 272), (592, 252)],
    "back": [(1016, 214), (1046, 188), (1083, 154), (1132, 160), (1163, 186), (1199, 227), (1199, 266),
             (1178, 275), (1172, 291), (1141, 301), (1168, 306), (1168, 364), (1224, 393), (1243, 419),
             (1243, 462), (1212, 462), (1207, 446), (1175, 452), (1178, 500), (1058, 500), (1058, 468),
             (1014, 468), (1008, 474), (980, 474), (981, 408), (1028, 353), (1028, 305), (1073, 295),
             (1038, 280), (1016, 255)],
}
BODY["left"] = [(2218 - x, y) for x, y in BODY["right"]]


# The reference shows a small skin-coloured hand on the body; recolouring by brightness turned it into cloak cloth.
# Stamped by hand in cell coordinates (centre of the 5x5), alpha 254 so recolor.py keeps it.
HAND_COLOURS = {k: tuple(bytes.fromhex(v)) + (254,) for k, v in
                (("K", "1a1426"), ("l", "ffe27a"), ("m", "e0a83a"), ("d", "b57a4a"))}
HAND = (".KKK.",
        "KlllK",
        "KlmmK",
        "KmmdK",
        ".KKK.")
HAND_AT = {"front": (28, 43), "right": (35, 43), "back": (19, 47), "left": (30, 43)}


def add_hand(view, name):
    """Same view-to-cell offset as frame()."""
    bottom = max(y for _, y in view)
    soles = [x for x, y in view if y >= bottom - 1]
    cx, cy = HAND_AT[name]
    left = cx - 2 - round(N / 2 - 0.5 - (min(soles) + max(soles)) / 2.0)
    top = cy - 2 - (FOOT_LINE - 1 - bottom)
    for row, line in enumerate(HAND):
        for column, key in enumerate(line):
            if key != ".":
                view[(left + column, top + row)] = HAND_COLOURS[key]


def cut():
    ref = Image.open(os.path.join(OUT, "reference_4dir.png")).convert("RGB")
    background = ref.getpixel((3, 100))
    views = {}
    for name, polygon in BODY.items():
        big = Image.new("L", (ref.width * 6, ref.height * 6), 0)
        ImageDraw.Draw(big).polygon(polygon, fill=255)
        mask = big.resize(ref.size, Image.Resampling.BOX)
        inside = {(x, y) for y in range(ref.height) for x in range(ref.width) if mask.getpixel((x, y)) >= 128}

        def backdrop(p):
            return sum((a - b) ** 2 for a, b in zip(ref.getpixel(p), background)) < 16 ** 2

        # peel the backdrop from the outside in, so dark cloth enclosed by the body stays
        queue = [p for p in inside if backdrop(p) and any(
            (p[0] + dx, p[1] + dy) not in inside for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
        removed = set(queue)
        while queue:
            x, y = queue.pop()
            for q in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if q in inside and q not in removed and backdrop(q):
                    removed.add(q)
                    queue.append(q)

        pixels = {p: ref.getpixel(p) + (255,) for p in inside - removed}
        # the reference outline has almost the backdrop colour: put it back as one ring of ink
        edge = {(x + dx, y + dy) for (x, y), c in pixels.items() if sum(c[:3]) >= 160
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))}
        pixels.update({p: (35, 30, 42, 255) for p in edge if p not in pixels})
        left, top = min(x for x, _ in pixels), min(y for _, y in pixels)
        views[name] = {(x - left, y - top): c for (x, y), c in pixels.items()}
        add_hand(views[name], name)
    return views


# hand-placed palette pixels for the front/back legs; alpha 254 tells recolor.py to keep them as they are
LEG_COLOURS = {k: tuple(bytes.fromhex(v)) + (254,) for k, v in
               (("K", "1a1426"), ("d", "332a45"), ("m", "4a4f66"), ("p", "5b5f94"), ("g", "7d879e"))}
LEG_TOP = FOOT_LINE - 10
LEG = ("..KmmmdK.",
       "..KmmmdK.",
       "..KmmddK.",
       "..KpmmdK.",
       ".KgppppmK",  # boot cuff
       ".KKKKKKKK",
       ".KpppmmmK",
       "KpggppmmK",  # instep highlight, light from the top left
       "KmmmmmddK",
       ".KKKKKKK.")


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


def frame(view, profile, p):
    img = Image.new("RGBA", (N, N))
    bottom = max(y for _, y in view)
    soles = [x for x, y in view if y >= bottom - 1]
    centre = (min(soles) + max(soles)) / 2.0
    boots = {(x, y): c for (x, y), c in view.items() if y >= bottom - 7 and abs(x - centre) <= (7 if profile else 12)}
    body_centre = max(x for x, _ in view) / 2.0
    ox = round(N / 2 - 0.5 - centre)
    oy = FOOT_LINE - 1 - bottom

    def put(x, y, colour):
        if 0 <= x < N and 0 <= y < N:
            img.putpixel((x, y), colour)

    if profile:
        # the reference hides the far leg: draw it as a shaded copy behind the near one, stepping the opposite way
        stride = round(p["stride"] * 2 / 3)  # short steps keep both shins under the coat

        def leg(offset, lift, shade):
            for (x, y), c in boots.items():
                put(x + ox + offset, y + oy - lift, tuple(v * shade // 3 for v in c[:3]) + (255,))

        leg(FAR_LEG - stride, p["lift_b"], 2)
        leg(stride, p["lift_a"], 3)
    else:
        # one pixel per lift step: any higher and the coat swallows half of the boot
        for side, lift in ((-1, p["lift_a"]), (1, p["lift_b"])):
            start = min(x for x, _ in boots if (x - centre) * side > 0) + ox
            for row, line in enumerate(LEG):
                for column, key in enumerate(line):
                    if key != ".":
                        put(start + column, LEG_TOP + row - lift, LEG_COLOURS[key])

    for (x, y), c in view.items():
        if (x, y) in boots:
            continue
        reach = abs(x - body_centre) - 9
        dy = p["bob"] * UNIT
        if y >= 28 and reach > 0:  # cape flaps and sleeves follow the motion, more at the tips
            dy += round((p["sway"] - p["stream"]) * UNIT * min(1.0, reach / 9.0))
        put(x + ox + p["lean"] * (UNIT if profile else 1), y + oy + dy, c)
    shade_between_legs(img, min(x for x, _ in boots) + ox, max(x for x, _ in boots) + ox)
    return img


def shade_between_legs(img, left, right):
    """Closes holes right under the coat hem; lower down the two legs stay separate shapes."""
    for y in range(FOOT_LINE - 14, FOOT_LINE - 8):  # only under the coat hem: between the boots stays open
        solid = [x for x in range(max(0, left), min(N, right + 1)) if img.getpixel((x, y))[3]]
        for x in range(solid[0], solid[-1]) if solid else ():
            if not img.getpixel((x, y))[3]:
                img.putpixel((x, y), LEG_COLOURS["d"])


def write_asset(image, name):
    image.save(os.path.join(OUT, name))
    path = os.path.join(DEST, name)
    image.save(path)
    if not os.path.exists(path + ".meta"):
        with open(META, encoding="utf-8") as source:
            meta = source.read().replace("0f4c662c0cbdf0c11828e10b0ad2f363", uuid.uuid4().hex)
        meta = meta.replace("maxTextureSize: 2048", "maxTextureSize: 8192")  # the sheet is 4032px wide
        with open(path + ".meta", "w", encoding="utf-8", newline="\n") as target:
            target.write(meta)


def write_game_sheet(sheet):
    """The default character the game loads through Resources."""
    os.makedirs(os.path.dirname(GAME), exist_ok=True)
    sheet.save(GAME)
    if not os.path.exists(GAME + ".meta"):
        with open(os.path.join(DEST, "player_sheet_v5.png.meta"), encoding="utf-8") as source:
            meta = source.read()
        guid = meta.split("guid: ")[1].split()[0]
        with open(GAME + ".meta", "w", encoding="utf-8", newline="\n") as target:
            target.write(meta.replace(guid, uuid.uuid4().hex))


def on_grass(image, scale):
    canvas = Image.new("RGBA", image.size, (74, 90, 46, 255))
    canvas.alpha_composite(image)
    return canvas.resize((image.width * scale, image.height * scale), Image.Resampling.NEAREST)


def main():
    views = cut()
    mirror = Image.Transpose.FLIP_LEFT_RIGHT
    width = max(x for x, _ in views["left"])
    flipped_left = {(width - x, y): c for (x, y), c in views["left"].items()}  # animate facing right, flip back

    sheet = Image.new("RGBA", (N * COLS, N * 4))
    for col, p in enumerate(poses()):
        rows = (frame(views["front"], False, p), frame(views["right"], True, p),
                frame(views["back"], False, p), frame(flipped_left, True, p).transpose(mirror))
        for row, image in enumerate(rows):
            sheet.paste(image, (col * N, row * N))

    os.makedirs(DEST, exist_ok=True)
    write_asset(sheet, "player_sheet_v5.png")
    write_game_sheet(sheet)
    write_asset(sheet.crop((0, 0, N * 4, N * 4)), "CHR_Player_Idle.png")
    write_asset(sheet.crop((N * 4, 0, N * 12, N * 4)), "CHR_Player_Move.png")
    for first, count, millis, name in ((0, 4, 180, "idle.gif"), (4, 8, 100, "move.gif")):
        frames = []
        for i in range(count):
            row = Image.new("RGBA", (N * 4, N))
            for r in range(4):
                row.paste(sheet.crop(((first + i) * N, r * N, (first + i + 1) * N, (r + 1) * N)), (r * N, 0))
            frames.append(on_grass(row, 3).convert("RGB"))
        frames[0].save(os.path.join(OUT, name), save_all=True, append_images=frames[1:], duration=millis, loop=0)
    on_grass(sheet.crop((N * 4, 0, N * 12, N * 4)), 2).save(os.path.join(OUT, "move.png"))

    # reference (top) against the idle frames (bottom), same pixel scale
    ref = Image.open(os.path.join(OUT, "reference_4dir.png")).convert("RGBA")
    board = Image.new("RGBA", (ref.width, 190), ref.getpixel((3, 100)))
    board.paste(ref.crop((0, 0, ref.width, 90)), (0, 0))
    for row, name in enumerate(("front", "right", "back", "left")):
        xs = [x for x, _ in BODY[name]]
        cell = sheet.crop((0, row * N, N, (row + 1) * N))
        board.alpha_composite(cell, ((min(xs) + max(xs)) // 12 - N // 2, 80))
    board.resize((board.width * 6, board.height * 6), Image.Resampling.NEAREST).save(os.path.join(OUT, "compare.png"))


if __name__ == "__main__":
    main()
