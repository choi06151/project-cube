"""Player idle candidates A/B/C (PROVISIONAL, not adopted). Hand-authored 32 PPU pixel art."""
import os
from PIL import Image, ImageDraw

OUT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)

# Candidate palette. Body/sword/core share the dark ramp (AGENTS 3.3).
P = {k: rgb(v) for k, v in dict(
    ol="100c18", d0="1c1728", d1="2a2339", d2="3a314d", d3="4e4366", d4="675a84", d5="8677a3", d6="aa9cc6",
    ew="f6f2ff", ev="b79cff",
    m1="5d5478", m2="8d83ab", m3="c3bade", m4="ece8fb",
    g1="3f7a4c", g2="7fc774", o1="a9602f", o2="eda65a", b1="3c5590", b2="6f95dc").items()}

W, H = 56, 56                  # body canvas
CW, CH, OX, OY = 88, 68, 14, 8  # composite canvas, body origin inside it
FRAMES = 8

def blank(w=CW, h=CH):
    return Image.new("RGBA", (w, h), (0, 0, 0, 0))

def mv(pts, dx=0, dy=0):
    return [(x + OX + dx, y + OY + dy) for x, y in pts]

def part(dst, pts, color, shades=(), outline="ol"):
    """One cluster: 1px outline, fill, then shade polygons clipped to the shape."""
    mask = Image.new("1", dst.size, 0)
    ImageDraw.Draw(mask).polygon(pts, fill=1, outline=1)
    px, m = dst.load(), mask.load()
    w, h = dst.size
    if outline:
        for y in range(h):
            for x in range(w):
                if not m[x, y] and any(0 <= x + a < w and 0 <= y + b < h and m[x + a, y + b]
                                       for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                    px[x, y] = P[outline]
    layer = blank(*dst.size)
    ld = ImageDraw.Draw(layer)
    ld.polygon(pts, fill=P[color], outline=P[color])
    for spts, scol in shades:
        if len(spts) == 2:
            ld.line(spts, fill=P[scol])
        else:
            ld.polygon(spts, fill=P[scol], outline=P[scol])
    dst.paste(layer, (0, 0), mask)

def dots(dst, pts, color):
    for x, y in pts:
        dst.putpixel((x + OX, y + OY), P[color])

def cyc(f, table, lag=0):
    return table[(f - lag) % FRAMES]

BREATH = [0, 0, 1, 1, 1, 1, 0, 0]
FLAP = [0, 1, 2, 2, 1, 0, -1, -1]
BOB = [0, -1, -2, -2, -1, 0, 1, 1]

def legs(c, lx, rx, foot=51):
    for x in (lx, rx):
        part(c, mv([(x, 41), (x + 3, 41), (x + 3, foot - 2), (x + 5, foot - 1), (x + 5, foot), (x, foot)]), "d2",
             [(mv([(x, 42), (x, foot - 1)]), "d3")])

# ---------------------------------------------------------------- A: faithful to the concept sheet
def body_a(f):
    c = blank()
    b, w, w2 = cyc(f, BREATH), cyc(f, FLAP), cyc(f, FLAP, 2)
    # far cloak flap, long ragged, streaming back
    part(c, mv([(27, 27 + b), (20, 29 + b), (13, 34), (5 - w, 39 + w2), (13, 37), (7 - w2, 45), (16, 40),
                (15 - w, 49), (21, 43), (27, 39)]), "d2",
         [(mv([(25, 29 + b), (17, 33), (9 - w, 39 + w2), (18, 35)]), "d3")])
    legs(c, 25, 33)
    # main cloak
    part(c, mv([(27, 24 + b), (37, 25 + b), (40, 33), (39, 40), (41, 46), (36, 42), (35, 48), (31, 42),
                (27, 47 + (w > 1)), (27, 41), (20 - w, 46), (22, 39), (14 - w, 40 + w), (21, 34), (23, 28 + b)]), "d3",
         [(mv([(32, 28), (40, 33), (39, 40), (41, 46), (36, 42), (35, 48), (32, 40)]), "d2"),
          (mv([(27, 26 + b), (31, 26 + b), (24, 34), (15 - w, 40 + w), (21, 34), (23, 28 + b)]), "d4"),
          (mv([(30, 29), (25, 38), (20 - w, 45)]), "d4"),
          (mv([(29, 30), (26, 37)]), "d4"),
          (mv([(34, 30), (35, 40), (35, 46)]), "d1")])
    # scarf
    part(c, mv([(26, 22 + b), (38, 22 + b), (40, 26 + b), (33, 29 + b), (25, 27 + b)]), "d4",
         [(mv([(26, 23 + b), (37, 23 + b)]), "d5"), (mv([(28, 27 + b), (38, 25 + b)]), "d2")])
    # flame hood
    part(c, mv([(14 - w, 9 + b), (22, 12 + b), (19 - w2, 8 + b), (27, 11 + b), (31, 10 + b), (36, 11 + b),
                (40, 14 + b), (42, 18 + b), (40, 22 + b), (30, 24 + b), (24, 22 + b), (16 - w2, 22 + b),
                (23, 19 + b), (13 - w, 17 + b), (22, 16 + b)]), "d4",
         [(mv([(15 - w, 10 + b), (26, 13 + b), (33, 11 + b), (37, 13 + b), (30, 13 + b), (24, 15 + b)]), "d5"),
          (mv([(29, 11 + b), (34, 11 + b)]), "d6"),
          (mv([(17 - w2, 21 + b), (29, 19 + b), (33, 23 + b), (24, 22 + b)]), "d2")])
    part(c, mv([(31, 16 + b), (41, 17 + b), (40, 21 + b), (33, 22 + b)]), "d0", outline=None)
    if f == 6:
        dots(c, [(35, 19 + b), (36, 20 + b), (37, 20 + b)], "ev")
    else:
        dots(c, [(35, 18 + b), (36, 19 + b)], "ev")
        dots(c, [(36, 18 + b), (37, 19 + b), (38, 19 + b)], "ew")
    return c

# ---------------------------------------------------------------- B: corner hood, big head, readable
def body_b(f):
    c = blank()
    b, w, w2 = cyc(f, BREATH), cyc(f, FLAP), cyc(f, FLAP, 2)
    # separate tail cloth from the nape
    part(c, mv([(23, 29 + b), (16, 30 + w), (10, 33 + w2), (6, 32 + w2), (9, 36 + w2), (17, 34 + w), (24, 33 + b)]), "d3",
         [(mv([(22, 30 + b), (16, 31 + w), (10, 34 + w2)]), "d4")])
    legs(c, 23, 31)
    # short stepped cloak
    part(c, mv([(22, 27 + b), (37, 27 + b), (41, 41), (41, 45), (37, 45), (37, 42), (33, 42), (33, 46), (28, 46),
                (28, 43), (23, 43), (23, 46), (18, 46), (18, 42), (20, 36)]), "d2",
         [(mv([(22, 28 + b), (28, 28 + b), (22, 40), (19, 45), (19, 42), (20, 36)]), "d3"),
          (mv([(33, 30), (39, 40), (40, 44), (34, 40)]), "d1"),
          (mv([(28, 33), (28, 42)]), "d1")])
    part(c, mv([(21, 26 + b), (39, 26 + b), (39, 29 + b), (31, 32 + b), (22, 29 + b)]), "d4",
         [(mv([(22, 27 + b), (37, 27 + b)]), "d5")])
    # angular hood with one folded corner
    part(c, mv([(14, 9 + b + (w > 1)), (21, 8 + b), (36, 9 + b), (42, 14 + b), (42, 25 + b), (36, 28 + b),
                (23, 28 + b), (19, 23 + b), (20, 14 + b), (14, 13 + b + (w > 1))]), "d4",
         [(mv([(21, 9 + b), (36, 10 + b), (40, 13 + b), (27, 13 + b), (21, 15 + b)]), "d5"),
          (mv([(22, 9 + b), (33, 9 + b)]), "d6"),
          (mv([(14, 10 + b), (20, 9 + b), (20, 13 + b), (14, 13 + b)]), "d3"),
          (mv([(20, 19 + b), (25, 27 + b), (36, 27 + b), (23, 28 + b), (19, 23 + b)]), "d2")])
    part(c, mv([(27, 16 + b), (31, 14 + b), (38, 15 + b), (41, 18 + b), (40, 24 + b), (36, 26 + b), (29, 25 + b)]),
         "d0", outline="d2")
    if f == 6:
        dots(c, [(31, 21 + b), (32, 21 + b), (37, 21 + b), (38, 21 + b)], "ev")
    else:
        dots(c, [(31, 19 + b), (32, 19 + b), (31, 20 + b), (32, 20 + b),
                 (37, 19 + b), (38, 19 + b), (37, 20 + b), (38, 20 + b)], "ew")
        dots(c, [(31, 21 + b), (32, 21 + b), (37, 21 + b), (38, 21 + b)], "ev")
    return c

# ---------------------------------------------------------------- C: forward lean, long streamers
def body_c(f):
    c = blank()
    b = cyc(f, BREATH)
    a, m, z = cyc(f, FLAP), cyc(f, FLAP, 2), cyc(f, FLAP, 4)
    # three long streamers, travelling wave
    part(c, mv([(30, 25 + b), (19, 26 + a), (10, 24 + m), (1, 27 + z), (10, 28 + m), (18, 31 + a), (29, 31)]), "d2",
         [(mv([(28, 26 + b), (19, 27 + a), (10, 25 + m)]), "d3")])
    part(c, mv([(30, 30), (20, 34 + m), (12, 39 + z), (4, 39 + a), (11, 42 + z), (21, 40 + m), (30, 37)]), "d2",
         [(mv([(28, 31), (20, 35 + m), (12, 40 + z)]), "d3")])
    # legs: one forward, one back
    part(c, mv([(25, 40), (29, 40), (23, 49), (24, 51), (18, 51), (19, 48)]), "d1")
    part(c, mv([(33, 40), (37, 40), (38, 49), (41, 50), (41, 51), (35, 51)]), "d2", [(mv([(34, 42), (36, 49)]), "d3")])
    part(c, mv([(31, 23 + b), (41, 25 + b), (43, 33), (39, 39), (40, 45), (35, 41), (31, 46), (29, 40),
                (19 - a, 45 + m), (24, 36), (14 - m, 34 + a), (26, 29)]), "d3",
         [(mv([(31, 24 + b), (36, 26 + b), (28, 33), (15 - m, 34 + a), (26, 29)]), "d4"),
          (mv([(38, 30), (43, 33), (39, 39), (40, 45), (35, 40)]), "d2"),
          (mv([(34, 30), (27, 38), (20 - a, 44 + m)]), "d4"),
          (mv([(37, 29), (34, 39)]), "d1")])
    part(c, mv([(30, 22 + b), (42, 23 + b), (43, 27 + b), (35, 29 + b), (29, 27 + b)]), "d4",
         [(mv([(30, 23 + b), (41, 24 + b)]), "d5")])
    # mane swept back hard
    part(c, mv([(17 - a, 9 + b), (28, 12 + b), (33, 10 + b), (40, 12 + b), (45, 17 + b), (47, 21 + b), (44, 24 + b),
                (34, 25 + b), (27, 23 + b), (13 - z, 22 + b + (m > 0)), (25, 18 + b), (9 - m, 14 + b), (24, 14 + b)]), "d4",
         [(mv([(19 - a, 10 + b), (30, 13 + b), (36, 11 + b), (42, 14 + b), (33, 14 + b), (27, 16 + b)]), "d5"),
          (mv([(10 - m, 14 + b), (24, 15 + b), (29, 17 + b)]), "d5"),
          (mv([(32, 11 + b), (39, 12 + b)]), "d6"),
          (mv([(15 - z, 22 + b), (31, 21 + b), (37, 25 + b), (27, 23 + b)]), "d2")])
    part(c, mv([(35, 18 + b), (46, 20 + b), (44, 23 + b), (37, 23 + b)]), "d0", outline=None)
    dots(c, [(38, 19 + b), (39, 20 + b)], "ev")
    dots(c, [(39, 19 + b), (40, 20 + b), (41, 21 + b), (42, 21 + b)], "ew" if f != 6 else "ev")
    return c

# ---------------------------------------------------------------- sword and core layers
def sword(f, cx, cy, ang):
    """Greatsword drawn from hand-set vertices per angle (no runtime rotation)."""
    c = blank()
    d = cyc(f, BOB, 1)
    s = ang  # horizontal shift of the point relative to the pommel, in px
    def pt(u, v):  # u: across the blade, v: along it (-21 pommel .. 22 point)
        return (cx + u + round(-s * v / 43) + OX, cy + v + d + OY)
    def poly(uv):
        return [pt(u, v) for u, v in uv]
    part(c, poly([(-2, -21), (2, -21), (2, -18), (-2, -18)]), "m2", [(poly([(-2, -21), (1, -21)]), "m3")])
    part(c, poly([(-1, -17), (1, -17), (1, -11), (-1, -11)]), "d3", [(poly([(-1, -15), (1, -14)]), "d5")])
    part(c, poly([(-4, -8), (4, -8), (4, 15), (0, 22), (-4, 16)]), "m2",
         [(poly([(1, -8), (4, -8), (4, 15), (0, 22), (1, 14)]), "m1"),
          (poly([(-4, -8), (-3, -8), (-3, 16), (-4, 16)]), "m3"),
          (poly([(-3, 16), (0, 21)]), "m4"),
          (poly([(0, -6), (0, 10)]), "d3")])
    part(c, poly([(-7, -11), (7, -11), (7, -9), (2, -7), (-2, -7), (-7, -9)]), "m1",
         [(poly([(-7, -11), (6, -11)]), "m3")])
    glint = [None, None, None, -2, 4, 10, None, None][f]
    if glint is not None:
        for k in range(3):
            c.putpixel(pt(-3, glint + k), P["m4"])
    return c

def core(f, x, y):
    c = blank()
    y += cyc(f, BOB, 3)
    top = [(x + 5, y), (x + 10, y + 3), (x + 5, y + 6), (x, y + 3)]
    left = [(x, y + 3), (x + 5, y + 6), (x + 5, y + 11), (x, y + 8)]
    right = [(x + 5, y + 6), (x + 10, y + 3), (x + 10, y + 8), (x + 5, y + 11)]
    part(c, mv(top), "g1", [(mv([(x + 5, y + 1), (x + 8, y + 3), (x + 5, y + 5), (x + 2, y + 3)]), "g2")])
    part(c, mv(left), "o1", [(mv([(x + 1, y + 5), (x + 4, y + 7), (x + 4, y + 9), (x + 1, y + 7)]), "o2")], outline=None)
    part(c, mv(right), "b1", [(mv([(x + 6, y + 7), (x + 9, y + 5), (x + 9, y + 7), (x + 6, y + 9)]), "b2")], outline=None)
    ImageDraw.Draw(c).line(mv([(x, y + 3), (x + 5, y + 6), (x + 10, y + 3)]), fill=P["d4"])
    ImageDraw.Draw(c).line(mv([(x + 5, y + 6), (x + 5, y + 11)]), fill=P["d4"])
    return c

VARIANTS = {
    "A": (body_a, (52, 24, 5), (0, 13)),
    "B": (body_b, (53, 27, 0), (0, 0)),
    "C": (body_c, (55, 26, 16), (1, -2)),
}

def backdrop(f):
    bg = Image.new("RGBA", (CW, CH), rgb("39465a"))
    d = ImageDraw.Draw(bg)
    d.rectangle([0, 53, CW, CH], fill=rgb("4d6248"))
    d.line([0, 53, CW, 53], fill=rgb("6d8a5a"))
    d.ellipse([OX + 18, OY + 49, OX + 42, OY + 53], fill=rgb("34452f"))
    lift = 1 if cyc(f, BOB, 1) < 0 else 0
    d.ellipse([OX + 48 + lift, OY + 50, OX + 58 - lift, OY + 52], fill=rgb("3d5037"))
    return bg

def main():
    allowed = set(P.values())
    previews = {}
    for name, (body, sw, co) in VARIANTS.items():
        layers = {"body": [], "sword": [], "core": []}
        frames = []
        for f in range(FRAMES):
            lay = {"body": body(f), "sword": sword(f, *sw), "core": core(f, *co)}
            comp = backdrop(f)
            for key in ("core", "body", "sword"):
                layers[key].append(lay[key])
                comp.alpha_composite(lay[key])
            frames.append(comp.resize((CW * 6, CH * 6), Image.NEAREST).convert("RGB"))
            box = lay["body"].getbbox()
            used = {c for k in lay.values() for _, c in k.getcolors(10000) if c[3]}
            assert used <= allowed, used - allowed
            if f == 0:
                bodycolors = len([c for _, c in lay["body"].getcolors(10000) if c[3]])
                print(name, "body height", box[3] - box[1], "width", box[2] - box[0], "colors", bodycolors)
        frames[0].save(os.path.join(OUT, f"idle-{name}.gif"), save_all=True, append_images=frames[1:],
                       duration=140, loop=0)
        for key, imgs in layers.items():
            sheet = blank(CW * FRAMES, CH)
            for i, im in enumerate(imgs):
                sheet.paste(im, (i * CW, 0))
            sheet.save(os.path.join(OUT, f"idle-{name}-{key}-sheet.png"))
        previews[name] = frames
    # still comparison, frame 0
    still = Image.new("RGB", (CW * 6 * 3 + 16, CH * 6), (16, 12, 24))
    for i, name in enumerate(previews):
        still.paste(previews[name][0], (i * (CW * 6 + 8), 0))
    still.save(os.path.join(OUT, "compare.png"))

if __name__ == "__main__":
    main()
