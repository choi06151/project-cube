"""Player sheet candidate v1 (56px cells, 36 columns x 4 rows: S, E, N, W).

The east idle pose is transcribed from the director's single reference crop (3.47 screen px per art pixel),
with the floating hook removed. South/north views and all motion are hand-authored from it.
"""
import math
import os
import uuid

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
DEST = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-sheet-v1")
META = os.path.join(ROOT, "Assets", "03.Art", "Player", "AshenCandidate", "ashen_idle_sheet.png.meta")

PALETTE = {
    "K": "231e2a", "H": "dcc4b6", "h": "bda4a2", "d": "927880", "S": "f2cc7a", "s": "bc8a52",
    "P": "81618c", "p": "574068", "M": "9a7a82", "m": "675060", "C": "ecd09e", "c": "ccac90", "D": "2a242e",
}
RGBA = {k: tuple(int(v[i:i + 2], 16) for i in (0, 2, 4)) + (255,) for k, v in PALETTE.items()}

N, COLS = 56, 36
OY = 50 - 32  # feet bottom sits on the game pivot, 6px above the cell bottom

EAST = """
..............................
......................KKK.....
...............KKKKKKKKhHK....
............KKKHHHHhHHKKdHK...
............KHHHHHHhhHHKdHK...
.............KHHHHHHHHHHKdHK..
.............KKHHHHHHHHHHhdK..
............KKhHHHHHHHHHHHHKK.
..........KKhHHHHHHHHHHHHHHhK.
............KKhHHHHhHHHHHKHHHK
..........KKhhhhhHHHHHHHKdKHHK
............KKddhhhHHHHKsSKhHK
...........KdddddhHHHhsKSSKhK.
............KKKddddhKsSKSSSKK.
..............KKKKddsSSKSSSK..
................KKKKsSSSSSSK..
.............KKKddmKKKKKKKKKK.
.............KMMMmKPPPPppMPPK.
...........KKKmMMmKKpPPPPPMMK.
......KKKKKPPpKKKKKCCCCCKPPmK.
.....KcccPPPppppKKcCCCCCcKKK..
..KKKCCccPPPPPmKcCCKKKKKDKKK..
.KCCCCCcPSSPCCCCCCKDDDKDpMMK..
.KcCKccCSccSCCCCCKKDDDDKmpMMK.
.KKK.KcCCPcCCCCKmMKDDDDKmMMMK.
.....KCCCCCCCCKmMMKDDDDKKmMMK.
......KCCCCCCKKmmKDDDDDDKKKKK.
......KCCCcKKmKKKKDDKKDDDDK...
.......KCCK.KmmmKKDK..KmmmDK..
.......KCK..KmmmKK....KmMMMK..
........K...KKKK......KmMMMmK.
......................KKKKKKK.
"""

FRONT_HALF = """
...........
........KKK
......KKHHH
.....KHHHHH
....KHHHHHH
...KHHHHHHH
...KHHHHHHH
..KHHHHHHHH
..KHHHHhHHH
..KhHHHhHHh
..KhHHKhHKh
..KhHKSSSSS
..KdhKSSKSS
..KddKSSKSS
...KdKsSSSS
....KKKsSSS
.....KKKKKK
....KMPPPPP
...KKPPPPpp
..KPPKpppMM
.KPPCKmKKCC
.KCCcKMMKcC
KCCCcKMmKKK
KCCcKKmKDDD
KCCcKmKKDDD
KCCcKKKKDDD
KCcKK.KKDDK
KcKK...KmmK
.......KMmK
......KmMMK
......KmMMK
......KKKKK
"""

BACK_HALF = """
...........
........KKK
......KKHHH
.....KHHHHH
....KHHHHHH
...KHHHHHHH
...KHHHHHHH
..KHHHHHHHH
..KHHHHhHHH
..KhHHHhHHh
..KhHHHHHHH
..KhHHHHHHh
..KdhHHhHHh
..KddhhHhHh
...KddhdhHd
....KKddKdd
.....KKKKKK
....KMPPPPP
...KPPPPPPP
..KCPPPpppp
.KCCCPPPPPP
.KCcCCPPPPP
KCCcCCCCPPS
KCcCCCCCPSC
KCcCCCCCCPS
KcCCCCCCCCP
.KcCCCCCCCC
.KKcCCKcCCK
...KKKKmMmK
......KmMMK
......KmMMK
......KKKKK
"""

# spiky, asymmetric hair for the two views the reference does not show (rows 1..)
FRONT_HAIR = """
............KKK.......
.......KKKKKKKHhK.....
.....KKHHHHHHHKdHK....
....KHHHHHHHHHHKdK....
..KKHHHHHHHHHHHHKHK...
...KHHHHHHHHHHHHHHHKK.
..KHHHHHHHHHHHHHHHhK..
.KKhHHHHHhHHHHHHHHHhK.
...KhHHHhHHHhHHHHHhK..
..KhHHhKhHHhKHhHHhhK..
..KhHhKSSKhSSSKhKhdK..
..KdhKSSKSSSSKSSKhdK..
..KddKSSKSSSSKSSKddK..
...KdKsSSSSSSSSsKdK...
"""

BACK_HAIR = """
............KKK.......
.......KKKKKKKHhK.....
.....KKHHHHHHHKdHK....
....KHHHHHHHHHHKdK....
..KKHHHHHHHHHHHHKHK...
...KHHHHHHHHHHHHHHHKK.
..KHHHHHHHHHHHHHHHhK..
.KKhHHHHHHHHHHHHHHHhK.
...KhHHHHHHHHHHHHHhK..
..KhHHHHHHhHHHHHHHhK..
..KhHHhHHhhHHHhHHhhK..
..KdhHhhHhhhHhhHhhdK..
..KddhhhhhdhhhhhhddK..
...KdKhdKhddKhdKhdK...
....K.KKdKKKKdKKK.....
"""

# copied from PlayerWeaponView.HandPixel: the weapon is drawn at these cell coordinates
IDLE_Y = [35, 34, 35, 36]
WALK_Y = [34, 34, 36, 36, 34, 35, 36, 35]
ATTACK = [
    [(45.5, 31), (48, 25), (39.5, 41), (26.5, 42), (36.5, 43), (43, 37)],
    [(39.5, 33), (34, 29), (47, 37), (50, 39), (45, 38), (43, 35.5)],
    [(45.5, 31), (48, 25), (39.5, 41), (26.5, 42), (36.5, 43), (43, 37)],
    [(16.5, 33), (22, 29), (9, 37), (6, 39), (11, 38), (13, 35.5)],
]


def cells(text, width):
    rows = text.strip("\n").split("\n")
    assert len(rows) == 32, len(rows)
    for r, row in enumerate(rows):
        assert len(row) == width, (r, len(row), row)
    return {(x, y): c for y, row in enumerate(rows) for x, c in enumerate(row) if c != "."}


def mirrored(half):
    left = cells(half, 11)
    full = dict(left)
    full.update({(21 - x, y): c for (x, y), c in left.items()})
    return full


def east_part(x, y):
    """Which layer an east-view cell belongs to."""
    cape_edge = {18: 14, 19: 17, 20: 17, 21: 15, 22: 17, 23: 16, 24: 15, 25: 13}
    if y >= 18 and x <= cape_edge.get(y, 11 if y >= 26 else -1):
        return "cape"
    if y >= 26:
        return "front" if x >= 20 else "back"
    return "upper"


def put(img, x, y, key):
    if 0 <= x < N and 0 <= y < N:
        img.putpixel((x, y), RGBA[key])


def body_east(pose):
    img = Image.new("RGBA", (N, N))
    layers = {"back": [], "cape": [], "front": [], "upper": []}
    for (x, y), c in cells(EAST, 30).items():
        layers[east_part(x, y)].append((x, y, c))
    ox = 8
    for name in ("cape", "back", "front", "upper"):
        for x, y, c in layers[name]:
            dx, dy = 0, 0
            if name == "upper":
                dx, dy = pose["lean"], pose["bob"]
            elif name == "cape":
                reach = max(0, 17 - x) / 16.0  # the tail tip moves most, the root stays with the torso
                dx = pose["lean"]
                dy = pose["bob"] + round(math.sin(pose["wave"] + x * 0.35) * 1.4 * reach - pose["stream"] * 3 * reach)
            else:
                step = pose[name]
                weight = max(0, y - 25) / 6.0  # the hip stays, the boot travels
                dx, dy = round(step[0] * weight), step[1]
            put(img, x + ox + dx, y + OY + dy, c)
    return img


def body_front(pose, half, hair):
    img = Image.new("RGBA", (N, N))
    parts = {k: c for k, c in mirrored(half).items() if k[1] > len(hair.strip("\n").split("\n"))}
    for y, row in enumerate(hair.strip("\n").split("\n"), start=1):
        parts.update({(x, y): c for x, c in enumerate(row) if c != "."})
    ox = 28 - 11
    for legs in (True, False):
        for (x, y), c in parts.items():
            is_leg = y >= 26 and 6 <= x <= 15
            if is_leg != legs:
                continue
            if legs:
                step = pose["front" if x >= 11 else "back"]
                dx, dy = 0, step[1] - (1 if step[0] > 1 else 0)
            else:
                flare = max(0, abs(x - 10.5) - 5) / 5.0 if y >= 19 else 0
                dx = 0
                dy = pose["bob"] + round((math.sin(pose["wave"] + x * 0.5) * 0.8 - pose["stream"] * 2) * flare)
            put(img, x + ox + dx, y + OY + dy, c)
    return img


def arm(shoulder, elbow, hand):
    """Outlined 2px sleeve with a 3x3 hand centred where the game puts the weapon grip."""
    img = Image.new("RGBA", (N, N))
    hx, hy = int(hand[0]), int(hand[1])
    sleeve = set()
    for (ax, ay), (bx, by) in ((shoulder, elbow), (elbow, (hx, hy))):
        steps = max(abs(bx - ax), abs(by - ay), 1)
        for i in range(steps + 1):
            x = round(ax + (bx - ax) * i / steps)
            y = round(ay + (by - ay) * i / steps)
            sleeve |= {(x, y), (x + 1, y), (x, y + 1), (x + 1, y + 1)}
    palm = {(hx + i, hy + j) for i in (-1, 0, 1) for j in (-1, 0, 1)}
    shape = sleeve | palm
    for x, y in shape:
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            if (x + dx, y + dy) not in shape:
                put(img, x + dx, y + dy, "K")
    for x, y in sleeve:
        put(img, x, y, "M" if (x, y - 1) not in sleeve else "m")
    for x, y in palm:
        put(img, x, y, "s" if y > hy else "S")
    return img


def pose(bob=0, lean=0, wave=0.0, stream=0.0, front=(0, 0), back=(0, 0)):
    return {"bob": bob, "lean": lean, "wave": wave, "stream": stream, "front": front, "back": back}


def animations():
    """(pose, hand override or None) per column, in PlayerSheet order."""
    out = []
    for i in range(4):  # idle
        out.append((pose(bob=(0, 0, 1, 1)[i], wave=i * math.pi / 2), ("idle", i)))
    stride = [2, 1, 0, -1, -2, -1, 0, 1]
    for i in range(8):  # walk
        out.append((pose(bob=(1, 0, 0, 0, 1, 0, 0, 0)[i], wave=i * math.pi / 4, stream=0.25,
                         front=(stride[i], -1 if i in (6, 7) else 0),
                         back=(-stride[i], -1 if i in (2, 3) else 0)), ("walk", i)))
    lean = [-1, -2, 2, 3, 1, 0]
    for i in range(6):  # attack
        out.append((pose(bob=(0, 0, 1, 1, 1, 0)[i], lean=lean[i], wave=i * 1.1, stream=(0, 0, .6, .8, .4, .1)[i],
                         front=(max(0, lean[i]), 0), back=(min(0, lean[i]), 0)), ("attack", i)))
    for i in range(5):  # dash start: crouch, then stretch forward
        out.append((pose(bob=(1, 2, 3, 1, 0)[i], lean=(0, -1, 0, 2, 3)[i], wave=i * 1.3,
                         stream=(0, .1, .3, .8, 1)[i], front=(i // 2, 0), back=(-(i // 2), 0)), ("idle", 0)))
    for i in range(6):  # cloud: legs tucked, cape streaming
        out.append((pose(bob=(0, 0, 1, 1, 1, 0)[i], lean=2, wave=i * math.pi / 3, stream=1,
                         front=(2, -2), back=(-3, -2)), ("idle", 0)))
    for i in range(6):  # dash end: land, squash, recover
        out.append((pose(bob=(0, 2, 3, 2, 1, 0)[i], lean=(2, 1, 0, 0, 0, 0)[i], wave=i * 1.2,
                         stream=(.8, .5, .2, .1, 0, 0)[i], front=((2, 2, 1, 1, 0, 0)[i], 0),
                         back=((-2, -2, -1, -1, 0, 0)[i], 0)), ("idle", 0)))
    out.append((pose(bob=0, lean=1, stream=0.8, front=(2, -3), back=(-2, -3)), ("idle", 0)))  # airborne
    assert len(out) == COLS
    return out


def frame(row, p, grip):
    kind, i = grip
    if kind == "attack":
        hand = ATTACK[row][i]
    else:
        hand = ({0: 41.5, 1: 41.5, 2: 41.5, 3: 14.5}[row], IDLE_Y[i] if kind == "idle" else WALK_Y[i])
    if row in (1, 3):
        body = body_east(p)
        if row == 3:
            body = body.transpose(Image.Transpose.FLIP_LEFT_RIGHT)
        shoulder = ((31 if row == 1 else 23) + (p["lean"] if row == 1 else -p["lean"]), 36 + p["bob"])
    else:
        body = body_front(p, FRONT_HALF, FRONT_HAIR) if row == 0 else body_front(p, BACK_HALF, BACK_HAIR)
        shoulder = (33, 37 + p["bob"])
    hx, hy = int(hand[0]), int(hand[1])
    sag = 1 if kind == "attack" else 3  # a resting arm bends; a striking arm is nearly straight
    elbow = ((shoulder[0] + hx) // 2, max(shoulder[1], hy) + sag)
    limb = arm(shoulder, elbow, hand)
    under, over = (limb, body) if row == 2 else (body, limb)
    under.alpha_composite(over)
    return under


def main():
    sheet = Image.new("RGBA", (N * COLS, N * 4))
    for col, (p, grip) in enumerate(animations()):
        for row in range(4):
            sheet.paste(frame(row, p, grip), (col * N, row * N))

    os.makedirs(DEST, exist_ok=True)
    sheet.save(os.path.join(OUT, "player_sheet_v1.png"))
    path = os.path.join(DEST, "player_sheet_v1.png")
    sheet.save(path)
    if not os.path.exists(path + ".meta"):
        with open(META, encoding="utf-8") as source:
            meta = source.read().replace("0f4c662c0cbdf0c11828e10b0ad2f363", uuid.uuid4().hex)
        with open(path + ".meta", "w", encoding="utf-8", newline="\n") as target:
            target.write(meta)

    used = {c for _, c in sheet.getcolors(maxcolors=256) if c[3]}
    assert used <= set(RGBA.values()), "off-palette colour"
    print("colours", len(used))

    def contact(columns, name, scale):
        canvas = Image.new("RGBA", (N * len(columns), N * 4), (62, 92, 52, 255))
        for i, col in enumerate(columns):
            canvas.alpha_composite(sheet.crop((col * N, 0, (col + 1) * N, N * 4)), (i * N, 0))
        canvas.resize((canvas.width * scale, canvas.height * scale), Image.Resampling.NEAREST).save(os.path.join(OUT, name))

    contact([0], "idle4dir.png", 8)
    contact(list(range(0, 18)), "motion.png", 3)
    contact(list(range(18, COLS)), "dash.png", 3)


if __name__ == "__main__":
    main()
