"""Player body-only idle candidates A/B/C (PROVISIONAL, not adopted).

Shapes are vertices read off the Ashen Manifestation sheet, rasterized onto the 56px canvas by coverage
(no AA), one cluster per cloak tatter so each keeps its own lit edge.
"""
import os
from PIL import Image, ImageDraw

OUT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
N, SS, FRAMES = 56, 8, 8

def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)

P = {k: rgb(v) for k, v in dict(
    ol="15121d", d0="1e1a29", d1="2a2638", d2="39344a", d3="494260", d4="5b5375", d5="6f668a",
    h1="8a80a6", h2="aca1c8", ew="f8f4ff", e1="d9c8ff", e2="a487e0").items()}

BREATH = [0, 0, 1, 1, 1, 1, 0, 0]
SWAY = [0.0, 0.5, 0.9, 1.0, 0.6, 0.0, -0.5, -0.4]

class Canvas:
    def __init__(self, scale, origin, offset):
        self.img = Image.new("RGBA", (N, N), (0, 0, 0, 0))
        self.scale, self.origin, self.offset = scale, origin, offset

    def art(self, p):
        return ((p[0] - self.origin[0]) / self.scale + self.offset[0],
                (p[1] - self.origin[1]) / self.scale + self.offset[1])

    def mask(self, pts, cover=0.45):
        big = Image.new("L", (N * SS, N * SS), 0)
        ImageDraw.Draw(big).polygon([(x * SS, y * SS) for x, y in map(self.art, pts)], fill=255)
        small = big.resize((N, N), Image.BOX).load()
        return {(x, y) for y in range(N) for x in range(N) if small[x, y] >= cover * 255}

    def part(self, pts, base, rim=None, shades=(), edge="d0", cover=0.45):
        m = self.mask(pts, cover)
        px = self.img.load()
        near = ((1, 0), (-1, 0), (0, 1), (0, -1))
        if edge:
            ring = {(x + a, y + b) for x, y in m for a, b in near} - m
            for x, y in ring:
                if 0 <= x < N and 0 <= y < N:
                    px[x, y] = P[edge] if px[x, y][3] else P["ol"]
        for p in m:
            px[p] = P[base]
        for spts, col in shades:
            for p in self.mask(spts) & m:
                px[p] = P[col]
        if rim:
            for x, y in m:
                if (x, y - 1) not in m or (x - 1, y) not in m and (x - 1, y - 1) not in m:
                    px[x, y] = P[rim]

    def dots(self, pts, col):
        for p in pts:
            x, y = self.art(p)
            self.img.putpixel((int(x), int(y)), P[col])

def moved(pts, dx=0.0, dy=0.0):
    return [(x + dx, y + dy) for x, y in pts]

def swayed(pts, anchor, reach, dx, dy):
    """Cloth: vertices move more the farther they are from the collar."""
    out = []
    for x, y in pts:
        t = min(1.0, ((x - anchor[0]) ** 2 + (y - anchor[1]) ** 2) ** 0.5 / reach) ** 2
        out.append((x + dx * t, y + dy * t))
    return out

# ---------------------------------------------------------------- generic assembly
def draw(spec, f):
    s = spec["scale"]
    c = Canvas(s, spec["origin"], spec["offset"])
    head_dy = BREATH[f] * s
    neck_dy = BREATH[(f - 1) % FRAMES] * s

    def cloth(key, lag, base, rim, shade=None, shade_col="d2"):
        w = SWAY[(f - lag) % FRAMES]
        move = lambda q: swayed(q, spec["anchor"], spec["reach"], -w * s * 0.9, -w * s * 1.3)
        c.part(move(spec[key]), base, rim, [(move(shade), shade_col)] if shade else (), edge="d2")

    cloth("back", 3, "d1", None)
    for leg in spec["legs"]:
        c.part(leg, "d3", "d5", edge="ol")
    cloth("front", 4, "d3", "d5", spec.get("front_shade"), "d2")
    for key, lag, base, rim in (("t1", 2, "d4", "h2"), ("t2", 3, "d3", "d5"), ("t3", 2, "d4", "d5"),
                                ("t4", 1, "d3", "d4"), ("t5", 0, "d4", "h1")):
        if key in spec:
            cloth(key, lag, base, rim, spec.get(key + "_shade"), "d5" if base == "d4" else "d2")

    c.part(moved(spec["neck"], 0, neck_dy), "d0", edge=None)
    c.part(moved(spec["scarf_low"], 0, neck_dy), "d4", "h1",
           [(moved(spec["scarf_low_shade"], 0, neck_dy), "d3")])
    c.part(moved(spec["scarf_top"], 0, neck_dy), "d4", "h2")

    flick = SWAY[(f - 1) % FRAMES]
    hood = [(x, y - flick * s if x < spec["flame_x"] else y) for x, y in spec["hood"]]
    c.part(moved(hood, 0, head_dy), "d4", "h1",
           [(moved(spec["hood_light"], 0, head_dy), "d5"),
            (moved(spec["hood_dark"], 0, head_dy), "d2")], edge="ol")
    c.part(moved(spec["face"], 0, head_dy), "d0", edge=None)

    # eye: slanted almond, one blink per loop
    ex, ey = c.art(moved([spec["eye"]], 0, head_dy)[0])
    ex, ey = round(ex), round(ey)
    px = c.img.load()
    if f == 6:
        for dx, dy, col in ((0, 1, "e2"), (1, 1, "e2"), (2, 1, "e2")):
            px[ex + dx, ey + dy] = P[col]
    else:
        for dx, dy, col in ((0, 0, "e1"), (1, 0, "ew"), (1, 1, "ew"), (2, 1, "ew"), (3, 1, "e1"), (0, 1, "e2"),
                            (2, 2, "e2")):
            px[ex + dx, ey + dy] = P[col]
    return c.img

# ---------------------------------------------------------------- A: main illustration of the sheet
A = dict(
    scale=37.6, origin=(50, 62), offset=(12, 6), anchor=(1040, 740), reach=950, flame_x=720,
    back=[(1000, 740), (620, 900), (270, 1100), (330, 1260), (620, 1200), (480, 1470), (780, 1360), (790, 1530),
          (900, 1420), (1010, 1500), (1150, 1380), (1180, 1150), (1070, 760)],
    legs=[[(730, 1420), (830, 1420), (795, 1600), (790, 1690), (870, 1705), (870, 1755), (690, 1755), (710, 1580)],
          [(920, 1400), (1020, 1400), (1005, 1640), (1010, 1690), (1100, 1715), (1100, 1755), (915, 1755),
           (920, 1590)]],
    front=[(1040, 750), (1090, 900), (1150, 1040), (1200, 1150), (1205, 1350), (1150, 1280), (1160, 1430),
           (1095, 1600), (1065, 1440), (995, 1540), (960, 1420), (850, 1520), (870, 1380), (940, 1180),
           (990, 960), (1010, 790)],
    front_shade=[(1060, 850), (1100, 1100), (1060, 1420), (1020, 1150)],
    t1=[(1000, 745), (860, 735), (700, 800), (560, 880), (400, 900), (325, 960), (440, 965), (540, 945),
        (515, 1010), (650, 955), (780, 870), (900, 800)],
    t2=[(1010, 750), (900, 800), (780, 895), (620, 990), (430, 1055), (250, 1060), (130, 1140), (55, 1230),
        (45, 1335), (110, 1235), (200, 1180), (330, 1150), (300, 1200), (430, 1130), (580, 1080), (720, 1000),
        (880, 880)],
    t3=[(1030, 750), (920, 860), (800, 970), (680, 1070), (520, 1140), (390, 1230), (300, 1310), (265, 1410),
        (340, 1330), (430, 1300), (540, 1240), (505, 1310), (640, 1200), (770, 1090), (920, 920)],
    t4=[(1040, 765), (940, 920), (830, 1060), (690, 1220), (540, 1330), (430, 1440), (360, 1540), (345, 1650),
        (420, 1550), (500, 1490), (575, 1415), (575, 1480), (690, 1340), (830, 1180), (960, 960)],
    t5=[(1055, 775), (990, 930), (910, 1100), (800, 1270), (690, 1420), (620, 1540), (585, 1670), (660, 1590),
        (725, 1500), (735, 1560), (830, 1390), (930, 1190), (1040, 970), (1085, 830)],
    t5_shade=[(1045, 830), (950, 1090), (800, 1340), (900, 1190), (1040, 930)],
    neck=[(690, 390), (900, 450), (1060, 560), (1070, 600), (830, 570), (720, 500)],
    scarf_top=[(690, 545), (735, 520), (820, 540), (900, 585), (1010, 585), (1090, 605), (1085, 655), (990, 670),
               (880, 650), (800, 610), (700, 595)],
    scarf_low=[(615, 720), (660, 655), (725, 615), (800, 630), (900, 670), (1000, 670), (1100, 670), (1110, 745),
               (1000, 750), (880, 730), (760, 700), (690, 705)],
    scarf_low_shade=[(760, 680), (900, 710), (1100, 710), (1110, 750), (880, 735)],
    hood=[(505, 235), (600, 285), (700, 300), (690, 220), (620, 180), (710, 185), (660, 130), (590, 62),
          (690, 100), (750, 170), (840, 220), (885, 225), (880, 180), (950, 235), (1010, 285), (1075, 380),
          (1090, 480), (1055, 545), (1020, 480), (940, 420), (845, 385), (900, 480), (850, 490), (730, 420),
          (590, 360), (620, 340), (545, 300)],
    hood_light=[(720, 200), (870, 240), (990, 300), (1050, 380), (940, 320), (800, 300), (700, 310)],
    hood_dark=[(590, 340), (720, 340), (860, 390), (900, 480), (850, 490), (730, 420)],
    face=[(845, 385), (930, 400), (1000, 450), (1055, 545), (1045, 590), (960, 595), (890, 540), (850, 450)],
    eye=(915, 455),
)

# ---------------------------------------------------------------- B: the sheet's in-game idle sprite (compact)
B = dict(
    scale=12.9, origin=(75, 32), offset=(10, 7), anchor=(490, 275), reach=360, flame_x=375,
    back=[(490, 275), (320, 320), (140, 420), (220, 470), (200, 540), (330, 500), (350, 550), (430, 500),
          (470, 540), (530, 500), (520, 380)],
    legs=[[(315, 500), (358, 500), (325, 578), (342, 590), (342, 606), (264, 606), (270, 588), (296, 580)],
          [(408, 500), (450, 500), (445, 585), (470, 592), (470, 606), (406, 606)]],
    front=[(495, 285), (515, 380), (532, 430), (536, 520), (510, 495), (505, 540), (482, 500), (458, 545),
           (445, 505), (412, 540), (440, 440), (470, 340)],
    front_shade=[(500, 340), (515, 440), (500, 500), (485, 430)],
    t1=[(480, 278), (400, 262), (320, 288), (225, 298), (165, 318), (140, 352), (200, 335), (235, 352),
        (300, 328), (400, 305)],
    t2=[(488, 282), (400, 318), (320, 355), (220, 372), (130, 390), (95, 420), (72, 455), (125, 432),
        (180, 430), (170, 450), (265, 418), (360, 372)],
    t3=[(498, 282), (420, 345), (320, 412), (228, 448), (185, 482), (165, 520), (235, 482), (228, 515),
        (305, 460), (410, 385)],
    t4=[(500, 285), (450, 360), (370, 428), (270, 498), (218, 560), (262, 538), (258, 570), (335, 510),
        (425, 425)],
    t5=[(506, 290), (472, 375), (420, 448), (372, 515), (350, 565), (392, 540), (400, 560), (425, 500),
        (465, 440), (505, 345)],
    t5_shade=[(500, 330), (440, 445), (385, 525), (450, 450)],
    neck=[(380, 160), (470, 190), (505, 230), (500, 250), (420, 235), (385, 200)],
    scarf_top=[(322, 232), (350, 202), (400, 212), (450, 236), (508, 242), (506, 264), (440, 262), (380, 248),
               (325, 250)],
    scarf_low=[(312, 270), (330, 250), (375, 248), (440, 264), (515, 258), (515, 284), (440, 284), (370, 270),
               (320, 282)],
    scarf_low_shade=[(370, 266), (440, 276), (515, 272), (515, 286), (440, 286)],
    hood=[(285, 92), (330, 112), (368, 112), (345, 75), (300, 36), (348, 40), (388, 72), (412, 45), (442, 72),
          (478, 98), (510, 125), (526, 160), (524, 205), (502, 222), (490, 190), (445, 175), (455, 215),
          (405, 202), (350, 160), (303, 135), (340, 122)],
    hood_light=[(370, 70), (470, 110), (505, 160), (450, 135), (380, 115)],
    hood_dark=[(320, 130), (390, 135), (450, 175), (455, 215), (405, 202), (350, 160)],
    face=[(395, 165), (455, 175), (498, 195), (505, 225), (470, 238), (420, 228)],
    eye=(445, 186),
)

# ---------------------------------------------------------------- C: 2.5 head-tall take in the same language
C = dict(
    scale=10.0, origin=(0, 0), offset=(10, 7), anchor=(325, 285), reach=300, flame_x=130,
    back=[(320, 280), (150, 330), (60, 390), (150, 400), (170, 430), (250, 400), (300, 420), (360, 390),
          (345, 320)],
    legs=[[(185, 370), (222, 370), (215, 430), (236, 438), (236, 451), (178, 451), (182, 425)],
          [(275, 370), (312, 370), (312, 430), (340, 438), (340, 451), (278, 451)]],
    front=[(322, 288), (356, 340), (368, 408), (342, 390), (332, 425), (302, 388), (272, 418), (252, 385),
           (208, 412), (250, 350), (295, 300)],
    front_shade=[(325, 330), (350, 380), (332, 395), (305, 370)],
    t1=[(300, 290), (200, 278), (110, 298), (30, 292), (5, 322), (75, 318), (60, 345), (125, 335), (220, 322)],
    t2=[(310, 295), (200, 325), (100, 345), (45, 380), (25, 418), (90, 385), (100, 405), (160, 385),
        (250, 345)],
    t3=[(322, 296), (245, 345), (160, 378), (115, 430), (180, 400), (185, 435), (235, 390), (290, 345)],
    t3_shade=[(300, 320), (230, 365), (160, 400), (240, 380)],
    neck=[(220, 160), (310, 190), (340, 240), (330, 260), (250, 245)],
    scarf_top=[(128, 222), (170, 203), (240, 238), (332, 230), (342, 262), (250, 270), (170, 250), (130, 248)],
    scarf_low=[(108, 258), (135, 247), (180, 252), (250, 272), (348, 262), (348, 292), (250, 302), (165, 286),
               (112, 282)],
    scarf_low_shade=[(170, 270), (260, 290), (348, 280), (348, 295), (250, 304)],
    hood=[(0, 92), (60, 108), (110, 118), (92, 62), (55, 2), (112, 18), (142, 52), (182, 25), (208, 57),
          (255, 62), (305, 90), (338, 135), (350, 185), (332, 222), (305, 188), (232, 172), (260, 218),
          (210, 228), (150, 200), (90, 202), (35, 220), (88, 168), (28, 138)],
    hood_light=[(150, 60), (260, 80), (320, 130), (240, 115), (150, 100)],
    hood_dark=[(90, 160), (180, 160), (240, 175), (260, 218), (210, 228), (150, 200), (90, 202)],
    face=[(228, 172), (290, 182), (330, 208), (336, 235), (295, 252), (240, 238)],
    eye=(272, 194),
)

def main():
    for name, spec in (("A", A), ("B", B), ("C", C)):
        frames = [draw(spec, f) for f in range(FRAMES)]
        sheet = Image.new("RGBA", (N * FRAMES, N), (0, 0, 0, 0))
        gif = []
        for i, im in enumerate(frames):
            sheet.paste(im, (i * N, 0))
            bg = Image.new("RGBA", (N, N), rgb("34465a"))
            d = ImageDraw.Draw(bg)
            box = im.getbbox()
            d.rectangle([0, box[3] - 2, N, N], fill=rgb("4a6046"))
            d.ellipse([18, box[3] - 3, 42, box[3] + 1], fill=rgb("2f3f2c"))
            bg.alpha_composite(im)
            gif.append(bg.resize((N * 8, N * 8), Image.NEAREST).convert("RGB"))
        sheet.save(os.path.join(OUT, f"body-{name}-sheet.png"))
        gif[0].save(os.path.join(OUT, f"body-{name}.gif"), save_all=True, append_images=gif[1:], duration=140, loop=0)
        boxes = [im.getbbox() for im in frames]
        used = {c for im in frames for _, c in im.getcolors(10000) if c[3]}
        assert used <= set(P.values())
        assert all(b[0] > 0 and b[1] > 0 and b[2] < N and b[3] < N for b in boxes), boxes
        print(name, "height", boxes[0][3] - boxes[0][1], "width", boxes[0][2] - boxes[0][0], "colors", len(used))
    still = Image.new("RGB", (N * 8 * 3 + 16, N * 8), (16, 12, 24))
    for i, name in enumerate("ABC"):
        still.paste(Image.open(os.path.join(OUT, f"body-{name}.gif")).convert("RGB"), (i * (N * 8 + 8), 0))
    still.save(os.path.join(OUT, "compare.png"))

if __name__ == "__main__":
    main()
