"""Hero concept sheet: three blocky characters modelled as voxels and rendered from several angles (PROVISIONAL)."""
import math
import os
from PIL import Image, ImageDraw, ImageFont, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
CAPTURE = os.path.join(ROOT, "production", "evidence", "20261221-idle-ingame", "B.png")
PITCH = math.radians(24)

class Model:
    def __init__(self):
        self.v = {}
        self.glow = set()

    def box(self, x0, x1, y, y1, z0, z1, color, glow=False):
        for i in range(x0, x1):
            for j in range(y, y1):
                for k in range(z0, z1):
                    self.v[(i, j, k)] = color
                    (self.glow.add if glow else self.glow.discard)((i, j, k))

    def cut(self, *cells):
        for c in cells:
            self.v.pop(c, None)

    def chip(self, x0, x1, y0, y1, z0, z1):
        """Removes the 8 corner voxels so big cubes read soft-edged."""
        for i in (x0, x1 - 1):
            for j in (y0, y1 - 1):
                for k in (z0, z1 - 1):
                    self.v.pop((i, j, k), None)

def stone_vessel():
    m = Model()
    stone, dark, lite, scarf, scarf2 = (128, 137, 160), (52, 52, 74), (166, 176, 196), (238, 135, 52), (196, 92, 40)
    for x in (-4, 1):
        m.box(x, x + 3, 0, 4, -2, 2, dark)
        m.box(x, x + 3, 0, 2, 2, 3, dark)
    m.box(-4, 4, 4, 11, -3, 3, (74, 76, 104))
    m.box(-6, -4, 5, 9, -1, 2, stone)
    m.box(4, 6, 5, 9, -1, 2, stone)
    m.box(-5, 5, 11, 13, -4, 4, scarf)
    m.box(-4, 4, 10, 11, 3, 4, scarf2)
    m.box(1, 4, 8, 12, -6, -4, scarf2)
    m.box(1, 4, 8, 10, -9, -6, scarf)
    m.box(-7, 7, 13, 25, -6, 6, stone)
    m.chip(-7, 7, 13, 25, -6, 6)
    m.box(-7, 7, 24, 25, -5, 5, lite)
    m.cut((6, 24, 4), (5, 24, 5), (6, 24, 3), (6, 23, 5), (-7, 13, -5), (-7, 14, -6))
    m.box(-5, 5, 15, 22, 5, 6, (26, 24, 40))
    for x in (-4, 2):
        m.box(x, x + 2, 16, 20, 5, 6, (150, 245, 255), True)
    m.box(-2, -1, 22, 25, 5, 6, dark)
    m.box(-1, 0, 23, 25, 3, 5, dark)
    m.box(3, 6, 25, 26, -4, -1, (108, 160, 82))
    return m

def ember_spirit():
    m = Model()
    coal, coal2, red, orange, yellow = (58, 46, 66), (84, 66, 88), (214, 74, 52), (245, 138, 46), (255, 212, 84)
    for x in (-4, 1):
        m.box(x, x + 3, 0, 4, -2, 2, coal)
        m.box(x, x + 3, 0, 1, 2, 3, coal)
    m.box(-4, 4, 4, 11, -3, 3, coal2)
    m.box(-2, 2, 6, 9, 3, 4, orange, True)
    m.box(-6, -4, 6, 10, -1, 1, coal)
    m.box(4, 6, 6, 10, -1, 1, coal)
    m.box(-5, 5, 5, 11, -5, -3, (146, 54, 58))
    m.box(-4, 4, 3, 5, -6, -4, (146, 54, 58))
    m.box(-5, 5, 11, 13, -4, 4, red)
    m.box(-6, 6, 13, 23, -5, 5, coal2)
    m.chip(-6, 6, 13, 23, -5, 5)
    m.box(-5, 5, 15, 21, 4, 5, (30, 22, 36))
    for x in (-4, 2):
        m.box(x, x + 2, 16, 19, 4, 5, yellow, True)
    # angular flame swept back
    m.box(-4, 4, 23, 25, -4, 3, red, True)
    m.box(-3, 3, 24, 27, -5, 1, orange, True)
    m.box(-2, 2, 26, 29, -6, -1, orange, True)
    m.box(-1, 1, 28, 31, -8, -4, yellow, True)
    m.box(-5, -3, 22, 25, -5, -2, orange, True)
    m.box(3, 5, 23, 27, -4, -2, yellow, True)
    m.box(-1, 1, 30, 32, -9, -7, yellow, True)
    return m

def moss_wanderer():
    m = Model()
    boot, tunic, leaf, leaf2 = (92, 64, 50), (58, 128, 132), (116, 178, 76), (76, 138, 66)
    mask, mask2, skin, bag = (226, 214, 180), (186, 170, 140), (68, 56, 62), (170, 112, 62)
    for x in (-4, 1):
        m.box(x, x + 3, 0, 3, -2, 3, boot)
        m.box(x, x + 3, 3, 4, -1, 1, skin)
    m.box(-4, 4, 4, 11, -3, 3, tunic)
    m.box(-5, 5, 4, 6, -3, 3, tunic)
    m.box(-4, 4, 6, 7, 3, 4, bag)
    m.box(4, 7, 4, 9, -2, 2, bag)
    m.box(-6, -4, 6, 10, -1, 1, tunic)
    m.box(-6, -4, 5, 6, -1, 1, mask2)
    m.box(-6, 6, 10, 13, -4, 4, leaf2)
    m.box(-5, 5, 11, 13, -5, 5, leaf)
    m.box(-6, 6, 13, 23, -5, 4, skin)
    m.chip(-6, 6, 13, 23, -5, 4)
    m.box(-6, 6, 21, 24, -5, 4, leaf2)
    m.box(-5, 5, 23, 25, -4, 3, leaf)
    m.box(-7, -6, 16, 22, -3, 2, leaf2)
    m.box(6, 7, 16, 22, -3, 2, leaf2)
    m.box(-5, 5, 14, 21, 4, 6, mask)
    m.cut((-5, 14, 5), (4, 14, 5), (-5, 20, 5), (4, 20, 5))
    m.box(-1, 1, 14, 15, 5, 6, mask2)
    for x in (-4, 1):
        m.box(x, x + 3, 16, 19, 5, 6, (32, 40, 48))
        m.box(x + 1, x + 2, 16, 18, 5, 6, (188, 255, 150), True)
    m.box(0, 1, 25, 29, -1, 0, leaf2)
    m.box(1, 4, 28, 30, -1, 0, leaf, True)
    m.box(-3, 0, 27, 29, -1, 0, leaf, True)
    return m

# ---------------------------------------------------------------- renderer
FACES = {
    (1, 0, 0): [(1, 0, 0), (1, 1, 0), (1, 1, 1), (1, 0, 1)],
    (-1, 0, 0): [(0, 0, 0), (0, 0, 1), (0, 1, 1), (0, 1, 0)],
    (0, 1, 0): [(0, 1, 0), (0, 1, 1), (1, 1, 1), (1, 1, 0)],
    (0, 0, 1): [(0, 0, 1), (1, 0, 1), (1, 1, 1), (0, 1, 1)],
    (0, 0, -1): [(0, 0, 0), (0, 1, 0), (1, 1, 0), (1, 0, 0)],
}

def render(model, yaw, s, outline=True):
    a = math.radians(yaw)
    ca, sa, cp, sp = math.cos(a), math.sin(a), math.cos(PITCH), math.sin(PITCH)

    def project(x, y, z):
        xr, zr = x * ca + z * sa, -x * sa + z * ca
        return xr * s, (-y * cp + zr * sp) * s, zr * cp + y * sp

    polys = []
    for (x, y, z), color in model.v.items():
        for n, corners in FACES.items():
            if (x + n[0], y + n[1], z + n[2]) in model.v:
                continue
            nx, nz = n[0] * ca + n[2] * sa, -n[0] * sa + n[2] * ca
            if n[1] * sp + nz * cp <= 0.02:
                continue
            if (x, y, z) in model.glow:
                k = 1.0 if n[1] == 0 else 1.08
            elif n[1] == 1:
                k = 1.16
            else:
                k = 0.66 + 0.34 * max(0.0, -nx * 0.6 + nz * 0.8)
            # cool shadows, warm lights keep flat fills from looking grey
            tint = (1.03, 1.0, 0.96) if k > 1 else (0.95, 0.97, 1.07)
            fill = tuple(min(255, int(c * k * t)) for c, t in zip(color, tint))
            pts = [project(x + cx, y + cy, z + cz) for cx, cy, cz in corners]
            polys.append((sum(p[2] for p in pts) / 4, [(p[0], p[1]) for p in pts], fill))
    xs = [p[0] for _, pts, _ in polys for p in pts]
    ys = [p[1] for _, pts, _ in polys for p in pts]
    pad = 2
    img = Image.new("RGBA", (int(max(xs) - min(xs)) + pad * 2 + 1, int(max(ys) - min(ys)) + pad * 2 + 1))
    d = ImageDraw.Draw(img)
    for _, pts, fill in sorted(polys, key=lambda p: p[0]):
        d.polygon([(x - min(xs) + pad, y - min(ys) + pad) for x, y in pts], fill=fill, outline=fill)
    if outline:
        ring = img.split()[3].filter(ImageFilter.MaxFilter(3))
        base = Image.new("RGBA", img.size, (30, 22, 40, 255))
        base.putalpha(ring)
        base.alpha_composite(img)
        img = base
    return img

# ---------------------------------------------------------------- sheet layout
def font(size, bold=False):
    return ImageFont.truetype("C:/Windows/Fonts/malgunbd.ttf" if bold else "C:/Windows/Fonts/malgun.ttf", size)

def paste_bottom(sheet, img, cx, bottom, shadow=True):
    if shadow:
        ImageDraw.Draw(sheet).ellipse([cx - img.width * 0.34, bottom - img.width * 0.09,
                                       cx + img.width * 0.34, bottom + img.width * 0.07], fill=(30, 30, 46))
    sheet.alpha_composite(img, (int(cx - img.width / 2), int(bottom - img.height)))

def main():
    heroes = [
        ("1  돌 그릇", "큐브 세계에서 깨어난 돌 머리. 주황 스카프가 속도감과 눈에 띄는 색.", stone_vessel()),
        ("2  불씨 정령", "첫 모닥불에서 태어난 불씨. 뒤로 눕는 불꽃이 움직임을 보여줌.", ember_spirit()),
        ("3  이끼 방랑자", "돌 가면을 쓴 작은 탐험가. 동화풍 군계와 가장 부드럽게 어울림.", moss_wanderer()),
    ]
    W, ROW = 1800, 640
    sheet = Image.new("RGBA", (W, 90 + ROW * len(heroes)), (38, 40, 56, 255))
    d = ImageDraw.Draw(sheet)
    d.text((40, 24), "Project CUBE · 주인공 컨셉 시트 v1 (후보)", font=font(36, True), fill=(240, 236, 224))
    world = Image.open(CAPTURE).convert("RGBA")
    for row, (name, desc, model) in enumerate(heroes):
        top = 90 + row * ROW
        d.line([40, top, W - 40, top], fill=(92, 96, 124), width=2)
        d.text((40, top + 18), name, font=font(30, True), fill=(255, 205, 120))
        d.text((40, top + 62), desc, font=font(19), fill=(196, 198, 214))
        paste_bottom(sheet, render(model, -35, 13), 270, top + 590)
        for i, (yaw, label) in enumerate(((0, "정면"), (-45, "3/4"), (-90, "옆"), (180, "뒤"))):
            cx = 620 + i * 185
            paste_bottom(sheet, render(model, yaw, 6.5), cx, top + 355)
            d.text((cx, top + 376), label, font=font(17), fill=(176, 180, 200), anchor="mm")
        colors = sorted(set(model.v.values()), key=lambda c: sum(c))
        for i, c in enumerate(colors[:12]):
            d.rectangle([545 + i * 46, top + 440, 545 + i * 46 + 38, top + 478], fill=c)
        d.text((545, top + 508), "색 구성", font=font(17), fill=(176, 180, 200))
        # in-game size on a real capture of the current world
        ground = world.crop((760, 640, 1160, 900))
        small = render(model, -35, 1.55)
        scale = 126 / small.height
        small = small.resize((round(small.width * scale), 126), Image.NEAREST)
        paste_bottom(ground, small, 200, 190, shadow=True)
        sheet.alpha_composite(ground.resize((440, 286), Image.NEAREST), (1320, top + 120))
        d.text((1320, top + 420), "게임 화면 위 크기 (실제 캡처에 합성)", font=font(17), fill=(176, 180, 200))
    sheet.convert("RGB").save(os.path.join(OUT, "hero-sheet-v1.png"))
    print(sheet.size)

if __name__ == "__main__":
    main()
