"""The two diagonal views (front-right, back-right) of the default player: idle, walk and run.

Hair comes from the current front/back cells; face, coat, cape, arms and boots are drawn here in the same palette.
The two left diagonals are mirrors. `sheet` writes the game's diagonal sheet (run after walk.py).
"""
import math
import os
import uuid

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
GAME = os.path.join(ROOT, "Assets", "03.Art", "Resources", "Player", "player_default.png")
N = 66
C = {k: tuple(bytes.fromhex(v)) + (255,) for k, v in (
    ("K", "1a1426"), ("d", "332a45"), ("m", "4a4f66"), ("p", "5b5f94"), ("g", "7d879e"),
    ("b", "b9c4d4"), ("w", "f4f1e4"), ("o", "e0a83a"), ("y", "ffe27a"))}


def part(img, colour, points, *details, outline=True):
    """One flat shape with its own 1px ink ring, then lighter/darker clusters clipped to the shape."""
    mask = Image.new("1", img.size, 0)
    ImageDraw.Draw(mask).polygon(points, fill=1, outline=1)
    inside = {(x, y) for y in range(N) for x in range(N) if mask.getpixel((x, y))}
    if outline:
        for x, y in inside:
            for q in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if q not in inside:
                    img.putpixel(q, C["K"])
    for p in inside:
        img.putpixel(p, C[colour])
    for shade, shape in details:
        detail = Image.new("1", img.size, 0)
        ImageDraw.Draw(detail).polygon(shape, fill=1, outline=1)
        for p in inside:
            if detail.getpixel(p):
                img.putpixel(p, C[shade])


def head(sheet, row, bottom):
    cell = sheet.crop((0, row * N, N, (row + 1) * N))
    out = Image.new("RGBA", (N, N))
    out.paste(cell.crop((0, 0, N, bottom)), (0, 0))
    return out


# stride/lift in px, bob = body dip, lean = how far the upper body tips forward, cape = (stretch, rise)
REST = dict(phase=0.0, stride=0, lift=0, bob=0, lean=0, cape=(0, 0), arm=0, wave=0)


def moved(points, dx=0, dy=0):
    return [(x + dx, y + dy) for x, y in points]


def offsets(p, up):
    """Offsets of each moving piece; "up" is +1 walking toward the lower right, -1 toward the upper right."""
    s, c = math.sin(p["phase"]), math.cos(p["phase"])
    legs = []
    for side in (1, -1):
        reach = p["stride"] * s * side
        lift = round(p["lift"] * max(0.0, c * side))
        legs.append((round(reach), min(1, round(reach * 0.3 * up) - lift)))  # feet stay on the ground line
    body = (p["lean"], round(p["bob"] * abs(c)) + (1 if p["lean"] > 1 else 0))
    swing = round(p["arm"] * s)
    wave = round(p["wave"] * math.sin(p["phase"] * 2))
    return legs, body, swing, wave


def stretched(points, p, wave, anchor=30, span=20):
    """The cape streams behind: the farther a point is from the shoulder, the more it moves."""
    out = []
    for x, y in points:
        t = min(1.0, max(0.0, (anchor - x) / span))
        out.append((x - round(p["cape"][0] * t), y - round((p["cape"][1] + wave) * t)))
    return out


def leg(img, offset, shin, shin_dark, boot, sole, lights):
    """The hip end stays put, the foot end moves."""
    dx, dy = offset
    top = shin[:2]
    part(img, "m", top + moved(shin[2:], dx, dy), ("d", shin_dark[:1] + moved(shin_dark[1:], dx, dy)))
    part(img, "p", moved(boot, dx, dy), ("m", moved(sole, dx, dy)), ("g", moved(lights, dx, dy)))


def front(sheet, p=REST):
    (near, far), (bx, by), swing, wave = offsets(p, 1)
    img = Image.new("RGBA", (N, N))
    # far boot sits higher and behind, near boot toes out to the lower right
    leg(img, far, [(27, 47), (31, 47), (31, 53), (27, 53)], [(27, 47), (31, 49), (27, 49)],
        [(26, 53), (31, 53), (33, 55), (33, 56), (26, 56)], [(26, 55), (33, 55), (33, 56), (26, 56)], [(29, 53), (31, 53)])
    leg(img, near, [(36, 48), (40, 48), (41, 54), (36, 54)], [(36, 48), (41, 50), (36, 50)],
        [(36, 54), (41, 54), (44, 56), (44, 58), (36, 58)], [(36, 57), (44, 57), (44, 58), (36, 58)], [(39, 54), (42, 55), (39, 55)])
    upper = Image.new("RGBA", (N, N))
    base, img = img, upper
    # far arm, mostly hidden behind the body
    part(img, "d", [(42, 34), (46, 36)] + moved([(49, 43), (49, 46), (45, 47), (42, 41)], -swing), ("m", [(44, 36), (47, 40), (45, 41)]))
    part(img, "b", moved([(45, 46), (49, 45), (49, 50), (46, 50)], -swing))
    # coat
    part(img, "m", [(30, 33), (42, 33), (45, 40), (47, 48), (42, 50), (39, 47), (36, 50), (25, 49), (27, 40)],
         ("d", [(27, 40), (32, 35), (31, 49), (25, 49)]), ("d", [(39, 40), (41, 41), (40, 49), (38, 46)]),
         ("p", [(42, 36), (44, 40), (44, 43), (42, 40)]), ("K", [(31, 34), (37, 34), (34, 41)]))
    # cape swept back from the sash, as large as the one in the front and side views
    part(img, "b", stretched([(29, 33), (33, 36), (30, 43), (25, 47), (21, 55), (17, 57), (17, 50), (9, 49), (8, 43), (13, 38), (21, 36), (26, 34)], p, wave),
         ("w", stretched([(8, 43), (12, 40), (16, 42), (15, 47), (9, 48)], p, wave)), ("w", stretched([(31, 35), (30, 42), (24, 46), (20, 54), (18, 55), (19, 47), (26, 40), (28, 34)], p, wave)),
         ("p", stretched([(16, 39), (24, 37), (22, 42), (18, 43), (17, 41)], p, wave)), ("m", stretched([(21, 36), (26, 35), (24, 37), (16, 39)], p, wave)),
         ("g", stretched([(23, 47), (21, 51), (21, 47)], p, wave)), ("p", stretched([(19, 46), (21, 46), (21, 48), (19, 48)], p, wave)))
    # collar and bib, turned to the right
    part(img, "w", [(32, 30), (42, 30), (42, 34), (33, 34)], ("b", [(32, 30), (34, 30), (34, 34), (33, 34)]))
    part(img, "m", [(27, 25), (43, 25), (44, 29), (31, 30), (27, 29)], ("p", [(34, 27), (40, 26), (41, 28), (35, 29)]))
    # near shoulder, the big one on the left; far shoulder barely shows
    part(img, "p", [(42, 27), (44, 27), (45, 30), (43, 32)])
    part(img, "p", [(24, 26), (29, 25), (31, 28), (30, 32), (25, 32), (23, 29)], ("g", [(25, 26), (29, 26), (28, 27), (25, 28)]),
         ("m", [(27, 31), (31, 29), (30, 32), (27, 32)]))
    # near arm and glove
    part(img, "m", [(25, 33), (30, 34)] + moved([(30, 40), (28, 43), (24, 42), (24, 37)], swing), ("p", [(25, 35), (28, 36), (27, 41), (25, 41)]))
    part(img, "w", moved([(24, 43), (28, 43), (28, 46), (25, 47)], swing), ("b", moved([(24, 43), (25, 46), (24, 45)], swing)))

    hair = head(sheet, 0, 25)
    px = hair.load()
    # the old face becomes fringe; the new one sits near the right edge
    for y in range(17, 25):
        for x in range(27, 46):
            if px[x, y][3] and px[x, y][:3] in (C["y"][:3], C["o"][:3], C["d"][:3]):
                px[x, y] = C["g"]
    part(hair, "y", [(35, 18), (43, 17), (43, 22), (41, 24), (35, 24), (33, 22)],
         ("o", [(33, 21), (35, 23), (41, 23), (41, 24), (35, 24)]), outline=False)
    for x, y in ((37, 19), (37, 20), (37, 21), (38, 20), (38, 21), (42, 18), (42, 19), (42, 20)):
        px[x, y] = C["K"]
    part(hair, "g", [(28, 14), (35, 15), (36, 18), (33, 21), (31, 18), (29, 19)], outline=False)
    part(hair, "w", [(29, 12), (41, 13), (40, 17), (37, 16), (35, 18), (34, 15), (30, 15)], outline=False)
    part(hair, "K", [(34, 24), (41, 24)], outline=False)
    img.alpha_composite(hair)
    base.alpha_composite(img, (bx, by))
    return base


def back(sheet, p=REST):
    (near, far), (bx, by), swing, wave = offsets(p, -1)
    img = Image.new("RGBA", (N, N))
    leg(img, near, [(37, 46), (41, 46), (42, 52), (37, 52)], [(37, 46), (42, 48), (37, 48)],
        [(37, 52), (42, 52), (44, 54), (44, 56), (37, 56)], [(37, 55), (44, 55), (44, 56), (37, 56)], [(40, 52), (42, 53)])
    leg(img, far, [(26, 49), (30, 49), (30, 54), (26, 54)], [(26, 49), (30, 51), (26, 51)],
        [(25, 54), (31, 54), (32, 56), (32, 58), (25, 58)], [(25, 57), (32, 57), (32, 58), (25, 58)], [(26, 54), (29, 54), (27, 55)])
    upper = Image.new("RGBA", (N, N))
    base, img = img, upper
    # coat behind the cape
    part(img, "m", [(27, 32), (43, 32), (45, 40), (45, 49), (38, 48), (36, 51), (24, 50), (25, 40)],
         ("d", [(39, 38), (45, 40), (45, 49), (40, 48)]))
    # far arm in front of the face side
    part(img, "d", [(43, 33), (46, 35)] + moved([(48, 42), (45, 44), (43, 39)], -swing), ("m", [(44, 34), (46, 36), (45, 39)]))
    part(img, "b", moved([(45, 44), (48, 43), (48, 47), (46, 47)], -swing))
    # near arm, hanging at the left
    part(img, "m", [(24, 33), (28, 34)] + moved([(25, 42), (22, 45), (19, 43), (20, 38)], swing), ("p", [(21, 37), (25, 35), (23, 41), (20, 42)]))
    part(img, "w", moved([(18, 44), (22, 45), (21, 50), (18, 50), (17, 47)], swing), ("b", moved([(21, 46), (22, 45), (21, 50), (20, 50)], swing)))
    # cape: the big cream panel, swinging out to the trailing side
    part(img, "b", stretched([(29, 36), (41, 35), (43, 40), (41, 46), (33, 50), (24, 49), (19, 53), (14, 55), (12, 50), (17, 49), (22, 43), (27, 40)], p, wave),
         ("w", stretched([(41, 40), (41, 46), (33, 50), (24, 49), (19, 52), (14, 54), (17, 50), (25, 45), (33, 44), (37, 39)], p, wave)),
         ("g", stretched([(29, 36), (36, 36), (34, 38), (29, 38)], p, wave)), ("p", stretched([(30, 36), (41, 35), (41, 36), (30, 37)], p, wave)))
    # scarf, seen from behind and a little from the right
    part(img, "p", [(27, 25), (42, 25), (45, 28), (43, 33), (29, 34), (25, 30)],
         ("g", [(28, 26), (33, 26), (31, 27), (28, 27)]), ("m", [(39, 27), (45, 28), (43, 33), (38, 33)]),
         ("d", [(29, 32), (43, 31), (43, 33), (29, 34)]))

    hair = head(sheet, 2, 25)
    # a sliver of cheek past the hair says the body is turned
    part(hair, "y", [(42, 19), (43, 19), (43, 21), (41, 23), (40, 22), (42, 21)],
         ("o", [(40, 22), (42, 21), (41, 23)]), outline=False)
    img.alpha_composite(hair)
    base.alpha_composite(img, (bx, by))
    return base


def on_grass(cells, scale):
    board = Image.new("RGBA", (N * len(cells), N), (74, 90, 46, 255))
    for i, cell in enumerate(cells):
        board.alpha_composite(cell, (i * N, 0))
    return board.resize((board.width * scale, N * scale), Image.Resampling.NEAREST)


SHEET = os.path.join(ROOT, "Assets", "03.Art", "Resources", "Player", "player_default_diagonal.png")
WALK = dict(stride=3, lift=3, bob=1, lean=1, cape=(2, 1), arm=1.5, wave=1)
RUN = dict(stride=5, lift=5, bob=2, lean=3, cape=(5, 6), arm=3, wave=2)
RUN_COLUMN, COLUMNS = 36, 44  # PlayerSheet.RunColumn


def write_sheet(source):
    """Same columns as the 4-direction sheet (idle 0-3, walk 4-11, run 36-43); rows SE, NE, NW, SW."""
    out = Image.new("RGBA", (COLUMNS * N, 4 * N))
    poses = {i: dict(REST, lean=0, bob=(0, 0, 1, 1)[i], phase=0.0) for i in range(4)}
    for i in range(8):
        poses[4 + i] = dict(WALK, phase=i * math.pi / 4)
        poses[RUN_COLUMN + i] = dict(RUN, phase=i * math.pi / 4)
    for column, p in poses.items():
        down, up = front(source, p), back(source, p)
        mirror = Image.Transpose.FLIP_LEFT_RIGHT
        for row, cell in enumerate((down, up, up.transpose(mirror), down.transpose(mirror))):
            assert {c for _, c in cell.getcolors(4096) if c[3]} <= set(C.values())
            out.paste(cell, (column * N, row * N))
    out.save(SHEET)
    if not os.path.exists(SHEET + ".meta"):
        with open(GAME + ".meta", encoding="utf-8") as handle:
            meta = handle.read()
        with open(SHEET + ".meta", "w", encoding="utf-8", newline="\n") as handle:
            handle.write(meta.replace(meta.split("guid: ")[1].split()[0], uuid.uuid4().hex))
    for name, first, millis in (("walk", 4, 90), ("run", RUN_COLUMN, 62)):
        frames = [on_grass([out.crop(((first + i) * N, r * N, (first + i + 1) * N, (r + 1) * N)) for r in range(4)], 5)
                  for i in range(8)]
        frames[0].save(os.path.join(OUT, name + ".gif"), save_all=True, append_images=frames[1:], duration=millis, loop=0)
    on_grass([out.crop(((first + i) * N, r * N, (first + i + 1) * N, (r + 1) * N))
              for first, r in ((4, 0), (RUN_COLUMN, 0)) for i in range(8)], 1)
    board = Image.new("RGBA", (N * 8, N * 4), (74, 90, 46, 255))
    for k, (first, r) in enumerate(((4, 0), (RUN_COLUMN, 0), (4, 1), (RUN_COLUMN, 1))):
        for i in range(8):
            board.alpha_composite(out.crop(((first + i) * N, r * N, (first + i + 1) * N, (r + 1) * N)), (i * N, k * N))
    board.resize((N * 8 * 3, N * 4 * 3), Image.Resampling.NEAREST).save(os.path.join(OUT, "frames.png"))


def main():
    sheet = Image.open(GAME).convert("RGBA")
    south, east, north, west = (sheet.crop((0, r * N, N, (r + 1) * N)) for r in range(4))
    down_right, up_right = front(sheet), back(sheet)
    mirror = Image.Transpose.FLIP_LEFT_RIGHT
    down_left, up_left = down_right.transpose(mirror), up_right.transpose(mirror)
    for cell in (down_right, up_right):
        assert {c for _, c in cell.getcolors(4096) if c[3]} <= set(C.values())
    strip = Image.new("RGBA", (N * 2, N))
    strip.paste(down_right, (0, 0))
    strip.paste(up_right, (N, 0))
    strip.save(os.path.join(OUT, "diagonal_cells.png"))
    # front, front-right, right: the middle one has to read as the step between its neighbours
    on_grass([south, down_right, east], 6).save(os.path.join(OUT, "front_row.png"))
    on_grass([north, up_right, east], 6).save(os.path.join(OUT, "back_row.png"))
    turn = [south, down_right, east, up_right, north, up_left, west, down_left]
    on_grass(turn, 4).save(os.path.join(OUT, "eight.png"))
    frames = [on_grass([cell], 6) for cell in turn]
    frames[0].save(os.path.join(OUT, "turn.gif"), save_all=True, append_images=frames[1:], duration=260, loop=0)
    # the game sheet now comes from player-diagonal-v2 (director: these flat shapes did not match the art style)


if __name__ == "__main__":
    main()
