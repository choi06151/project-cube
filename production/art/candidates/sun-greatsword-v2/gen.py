# 태양의 대검(W014, 신화) 원화 후보 v2. 실행: python gen.py  (팔레트 v1 색만, 빛은 화면 좌상단)
# v1 은 "멋이 없다"(디렉터). 어두운 몸 + 빛나는 날의 대비, 날카로운 실루엣, 떠 있는 조각으로 다시 그린다. PROVISIONAL(확정 아님) 후보.
# 좌표: x = 날 중심에서 좌우(음수가 빛 받는 쪽), y = 손잡이 끝(0)에서 칼끝으로.
import math
import os

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..'))


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


PALETTE = {}
with open(os.path.join(HERE, '..', 'weapon-palette-v1', 'palette.txt'), encoding='utf-8') as handle:
    for line in handle:
        if line.strip() and not line.startswith('#'):
            name, *colours = line.split()
            PALETTE[name] = [rgb(c) for c in colours]

INK, INK2 = PALETTE['ink']
M0, M1, M2, WHITE = PALETTE['metal']
W0, W1, W2 = PALETTE['wood']
G0, G1, G2 = PALETTE['gold']
V0, V1, V2 = PALETTE['volcano']
ALLOWED = {c for group in PALETTE.values() for c in group}

TILT = math.radians(7.0)
W, H = 90, 140
OX, OY = 45 - math.sin(TILT) * 66, 6


class Canvas:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H))
        self.draw = ImageDraw.Draw(self.im)

    @staticmethod
    def at(x, y):
        return (OX + x * math.cos(TILT) + y * math.sin(TILT), OY - x * math.sin(TILT) + y * math.cos(TILT))

    def poly(self, points, colour):
        self.draw.polygon([tuple(round(v) for v in self.at(x, y)) for x, y in points], fill=colour)

    def pair(self, points, lit, shade):
        """좌우 대칭 조각. 왼쪽(빛)과 오른쪽(그늘)의 색만 다르다. points 는 x >= 0 으로 적는다."""
        self.poly([(-x, y) for x, y in points], lit)
        self.poly(points, shade)

    def line(self, a, b, colour, width=1):
        self.draw.line([tuple(round(v) for v in self.at(*a)), tuple(round(v) for v in self.at(*b))], fill=colour, width=width)

    def disc(self, x, y, r, colour):
        cx, cy = self.at(x, y)
        self.draw.ellipse([round(cx - r), round(cy - r), round(cx + r), round(cy + r)], fill=colour)

    def ring(self, x, y, r, inner, lit, shade):
        cx, cy = self.at(x, y)
        p = self.im.load()
        for py in range(H):
            for px in range(W):
                dx, dy = px - cx, py - cy
                if inner <= math.hypot(dx, dy) <= r:
                    p[px, py] = lit if dx + dy < 0 else shade

    def sun(self, x, y, r):
        self.disc(x, y, r, V0)
        self.disc(x - 0.4, y - 0.4, r - 1, V1)
        self.disc(x - 0.8, y - 0.8, r * 0.62, V2)
        self.disc(x - 1.2, y - 1.2, r * 0.3, WHITE)

    def spike(self, x, y, angle, start, end, half, lit, shade):
        """중심 (x,y) 에서 angle(0=오른쪽, 90=아래) 로 뻗는 뾰족한 살. 반쪽씩 명암."""
        a = math.radians(angle)
        ux, uy = math.cos(a), math.sin(a)
        base = (x + ux * start, y + uy * start)
        tip = (x + ux * end, y + uy * end)
        for side, colour in ((1, lit), (-1, shade)):
            self.poly([tip, (base[0] + uy * half * side, base[1] - ux * half * side), base], colour)

    def finish(self, embers=()):
        p = self.im.load()
        body = self.im.copy().load()
        for y in range(H):
            for x in range(W):
                if body[x, y][3]:
                    continue
                if any(0 <= x + i < W and 0 <= y + j < H and body[x + i, y + j][3]
                       for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                    p[x, y] = INK
        for x, y, colour in embers:            # 외곽선 없는 불티(의도한 단일 픽셀)
            px, py = (round(v) for v in self.at(x, y))
            p[px, py] = colour
        used = {c for _, c in self.im.getcolors(W * H) if c[3]}
        assert used <= ALLOWED, used - ALLOWED
        return self.im.crop(self.im.getbbox())


def hilt(c, pommel):
    """긴 감은 손잡이와 마름모 끝장식."""
    c.pair([(0, 9), (2.6, 9), (2.6, 30), (0, 30)], W2, W0)
    for y in range(11, 29, 4):
        c.line((-2.6, y), (2.6, y + 2), G0)
    c.pair([(0, 0), (pommel, 6), (0, 13)], G2, G0)
    c.pair([(0, 3), (pommel - 3, 6), (0, 10)], V2, V1)


def eclipse():
    """A 일식: 검은 흑요 날에 황금 날끝, 가운데를 가르는 용암 균열, 가드의 검은 해와 불꽃 관."""
    c = Canvas()
    for angle, end in ((180, 25), (0, 25), (215, 21), (325, 21), (145, 17), (35, 17), (250, 17), (290, 17)):
        c.spike(0, 36, angle, 9, end, 3.6, G2 if 90 < angle < 300 else G1, G0)
    # 날: 황금 테두리 안에 검은 몸
    c.pair([(0, 38), (12, 40), (10, 54), (15, 62), (13, 96), (0, 122)], G2, G1)
    c.pair([(0, 40), (9, 42), (7, 55), (11.5, 63), (10, 94), (0, 114)], W0, INK2)
    c.pair([(0, 44), (6, 46), (4.5, 56), (8, 64), (7, 90), (0, 104)], INK2, INK)
    # 용암 균열
    path = [(0, 42), (-1.5, 54), (2, 62), (-2, 74), (1.5, 84), (-1, 96), (0, 112)]
    for a, b in zip(path, path[1:]):
        c.line(a, b, V1, 3)
    for a, b in zip(path, path[1:]):
        c.line(a, b, V2, 1)
    for a, b in (((2, 62), (7, 58)), ((-2, 74), (-8, 70)), ((1.5, 84), (7, 80)), ((-1, 96), (-6, 90))):
        c.line(a, b, V1)
    c.disc(0, 36, 10.5, V2)
    c.disc(0.6, 36.6, 9, V1)
    c.disc(1.2, 37.2, 7.5, INK)
    c.line((-4, 32), (-1, 31), WHITE)
    hilt(c, 7)
    return c.finish([(-18, 70, V2), (-20, 71, V1), (17, 56, V2), (-17, 92, V1), (15, 104, V2), (14, 106, V1), (-12, 110, V2)])


def halo():
    """B 광륜: 길고 곧은 백금 날, 날에서 떨어져 뜬 태양 고리와 양옆의 빛 칼날 조각."""
    c = Canvas()
    for angle, end in ((-90, 29), (180, 30), (0, 30), (135, 25), (45, 25), (225, 27), (315, 27)):
        c.spike(0, 38, angle, 17, end, 4.0, WHITE if 90 < angle < 300 or angle < 0 else G2, G1)
    c.ring(0, 38, 19, 14.5, G2, G0)
    c.ring(0, 38, 17, 16, WHITE, G1)
    # 날: 가는 허리에서 긴 칼끝
    c.pair([(0, 36), (9, 40), (6, 50), (7.5, 100), (0, 126)], G2, G1)
    c.pair([(0, 42), (4, 46), (3.5, 52), (4.5, 98), (0, 116)], WHITE, G2)
    c.line((0, 46), (0, 112), V2, 1)
    c.pair([(0, 32), (12, 34), (19, 26), (15, 42), (0, 46)], G2, G0)
    c.sun(0, 38, 6.5)
    # 떠 있는 조각 칼날(몸에서 떨어져 있다)
    for y0, gap, length in ((60, 12.5, 26), (90, 11.5, 14)):
        c.pair([(gap, y0), (gap + 4.5, y0 - 3), (gap + 3, y0 + length * 0.6), (gap, y0 + length)], G2, G1)
        c.pair([(gap + 1, y0 + 2), (gap + 2.5, y0 + 1), (gap + 1, y0 + length - 6)], WHITE, G2)
    hilt(c, 6)
    return c.finish([(-22, 84, G2), (21, 72, WHITE), (-16, 108, WHITE), (14, 118, G2), (19, 100, G2)])


def sunfang():
    """C 태양아: 두 갈래 어금니 날 사이에 떠 있는 작은 태양, 뒤로 휘어 솟는 거대한 초승 가드."""
    c = Canvas()
    # 초승 가드
    c.pair([(3, 30), (11, 30), (19, 23), (25, 8), (26, 28), (19, 40), (9, 44), (3, 44)], G2, G1)
    c.pair([(9, 37), (17, 33), (22, 24), (23, 30), (18, 38), (9, 41)], G1, G0)
    c.pair([(20, 37), (30, 44), (19, 45), (14, 42)], G2, G0)
    # 두 갈래 날(안쪽이 비어 있다)
    c.pair([(3, 42), (13, 42), (17, 58), (13, 70), (16, 82), (10, 108), (1, 128), (4, 100), (6, 86), (9, 68), (7, 52)], G2, G1)
    c.pair([(9, 46), (12, 46), (14, 58), (11, 70), (13, 82), (8, 102), (7, 96), (10, 82), (8, 70), (11, 58)], WHITE, G2)
    c.pair([(5, 52), (8, 54), (9, 68), (6, 86), (4, 98), (4, 84), (7, 68)], V1, V0)
    c.pair([(0, 40), (8, 42), (0, 54)], G1, G0)
    # 갈래 사이의 태양과 불꽃
    for angle, end in ((-90, 14), (90, 19), (180, 8), (0, 8), (135, 11), (45, 11), (225, 11), (315, 11)):
        c.spike(0, 70, angle, 4, end, 3.0, V2, V1)
    c.sun(0, 70, 7)
    c.sun(0, 34, 5)
    hilt(c, 6)
    return c.finish([(0, 94, V2), (-1, 101, V2), (1, 107, V1), (0, 116, V1), (-27, 52, V2), (27, 60, V1), (-22, 76, V1)])


def preview(candidates):
    sheet = Image.open(os.path.join(ROOT, 'Assets', '03.Art', 'Resources', 'Player', 'player_default.png')).convert('RGBA')
    body = sheet.crop((0, 0, 66, 66))
    out = Image.new('RGBA', (420, 150), (95, 150, 80, 255))
    for n, im in enumerate(candidates):
        x, ground = 6 + n * 140, 140
        out.alpha_composite(im, (x + (64 - im.width) // 2, ground - 6 - im.height))
        out.alpha_composite(body, (x + 62, ground - 59))
    return out.resize((out.width * 4, out.height * 4), Image.NEAREST)


images = []
for letter, build in zip('ABC', (eclipse, halo, sunfang)):
    image = build()
    image.save(os.path.join(HERE, f'WPN_SunGreatsword_Idle_{letter}.png'))
    images.append(image)
    print(letter, image.size, len({c for _, c in image.getcolors(20000) if c[3]}), 'colours')
preview(images).save(os.path.join(HERE, 'preview.png'))
