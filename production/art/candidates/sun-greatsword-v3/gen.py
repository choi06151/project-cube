# 태양의 대검(W014, 신화) 원화 후보 v3. 실행: python gen.py  (팔레트 v1 색만, 빛은 화면 좌상단)
# v2 도 "넙대대하고 매력이 없다"(디렉터). 가늘고 긴 날, 좁은 허리와 날카로운 끝, 곡선·비대칭으로 흐름을 준다. PROVISIONAL(확정 아님) 후보.
# 좌표: x = 중심에서 좌우(음수가 빛 받는 쪽), y = 손잡이 끝(0)에서 칼끝으로.
import math
import os

from PIL import Image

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

TILT = math.radians(9.0)
W, H = 110, 170
OX, OY = 55 - math.sin(TILT) * 76, 10


def curve(points):
    """(y, x) 점을 부드럽게 잇는 x(y). 범위 밖은 None (Catmull-Rom)."""
    def at(y):
        if not points[0][0] <= y <= points[-1][0]:
            return None
        i = next(i for i in range(len(points) - 1) if y <= points[i + 1][0])
        (y0, x0), (y1, x1) = points[i], points[i + 1]
        span = y1 - y0
        m0 = (x1 - points[i - 1][1]) / (y1 - points[i - 1][0]) if i else (x1 - x0) / span
        m1 = (points[i + 2][1] - x0) / (points[i + 2][0] - y0) if i + 2 < len(points) else (x1 - x0) / span
        t = (y - y0) / span
        t2, t3 = t * t, t * t * t
        return ((2 * t3 - 3 * t2 + 1) * x0 + (t3 - 2 * t2 + t) * span * m0
                + (-2 * t3 + 3 * t2) * x1 + (t3 - t2) * span * m1)
    return at


class Canvas:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H))
        self.p = self.im.load()

    def each(self):
        for py in range(H):
            for px in range(W):
                dx, dy = px + 0.5 - OX, py + 0.5 - OY
                yield px, py, dx * math.cos(TILT) - dy * math.sin(TILT), dx * math.sin(TILT) + dy * math.cos(TILT)

    def fill(self, shade):
        for px, py, x, y in self.each():
            colour = shade(x, y)
            if colour:
                self.p[px, py] = colour

    def blade(self, left, ridge, right, colours, widen=1.35):
        """colours(x, y, 왼쪽 끝까지 거리, 오른쪽 끝까지 거리, 능선에서 거리) → 색."""
        def shade(x, y):
            a, b, m = left(y), right(y), ridge(y)
            if a is None or b is None:
                return None
            a, b = m + (a - m) * widen, m + (b - m) * widen
            if not a <= x <= b:
                return None
            return colours(x, y, x - a, b - x, x - m)
        self.fill(shade)

    def stroke(self, p0, p1, p2, p3, w0, w1, lit, shade, core=None):
        """굵기가 w0 → w1 로 변하는 곡선(3차 베지어). 뿔·날개·불꽃."""
        points = []
        for i in range(161):
            t = i / 160
            u = 1 - t
            x = u ** 3 * p0[0] + 3 * u * u * t * p1[0] + 3 * u * t * t * p2[0] + t ** 3 * p3[0]
            y = u ** 3 * p0[1] + 3 * u * u * t * p1[1] + 3 * u * t * t * p2[1] + t ** 3 * p3[1]
            points.append((x, y, (w0 + (w1 - w0) * t) / 2))
        for colour, shrink, move in ((shade, 0.0, 0.0), (lit, 0.9, -0.7), (core, 2.2, -0.6)):
            if not colour:
                continue
            for px, py, x, y in self.each():
                if any((x - cx - move) ** 2 + (y - cy - move) ** 2 <= max(0.0, r - shrink) ** 2
                       for cx, cy, r in points if r - shrink > 0.3):
                    self.p[px, py] = colour

    def sun(self, cx, cy, r):
        def shade(x, y):
            d = math.hypot(x - cx, y - cy)
            if d > r:
                return None
            glow = math.hypot(x - cx + r * 0.22, y - cy + r * 0.22)
            return WHITE if glow <= r * 0.3 else V2 if glow <= r * 0.6 else V1 if d <= r - 1.1 else V0
        self.fill(shade)

    def shard(self, cx, cy, length, width, lean, lit, shade):
        """떠 있는 가는 마름모 조각."""
        def colour(x, y):
            v = (y - cy) / (length / 2)
            if abs(v) > 1:
                return None
            u = x - cx - lean * (y - cy)
            if abs(u) > width / 2 * (1 - abs(v)) + 0.35:
                return None
            return lit if u < 0 else shade
        self.fill(colour)

    def finish(self, embers=()):
        body = self.im.copy().load()
        for y in range(H):
            for x in range(W):
                if body[x, y][3]:
                    continue
                if any(0 <= x + i < W and 0 <= y + j < H and body[x + i, y + j][3]
                       for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                    self.p[x, y] = INK
        for x, y, colour in embers:
            px = round(OX + x * math.cos(TILT) + y * math.sin(TILT))
            py = round(OY - x * math.sin(TILT) + y * math.cos(TILT))
            self.p[px, py] = colour
        used = {c for _, c in self.im.getcolors(W * H) if c[3]}
        assert used <= ALLOWED, used - ALLOWED
        return self.im.crop(self.im.getbbox())


def hilt(c, gem=V2):
    """가늘고 긴 감은 손잡이와 뾰족한 끝장식."""
    c.fill(lambda x, y: (G0 if (y + x) % 5 < 1.2 else W1 if x < -0.4 else W0) if 10 <= y <= 31 and abs(x) <= 2.1 else None)
    c.shard(0, 6, 15, 8, 0, G2, G0)
    c.shard(0, 6, 7, 3.6, 0, gem, V1)


def blacksun():
    """A 흑일: 가늘고 살짝 휜 흑요 날, 한쪽에만 흐르는 황금 날, 왼쪽으로 크게 솟는 초승 뿔(비대칭)."""
    c = Canvas()
    c.stroke((-2, 37), (-24, 40), (-32, 20), (-17, 2), 9, 0.6, G2, G0, G1)
    c.stroke((-12, 39), (-24, 45), (-28, 52), (-25, 60), 4, 0.6, G2, G0)
    left = curve([(33, -8), (48, -5), (80, -5.5), (108, -9), (126, -6), (148, 5)])
    ridge = curve([(33, 0), (60, 0.5), (90, -0.5), (120, 0.5), (148, 5)])
    right = curve([(33, 7), (42, 4), (52, 6), (90, 4.5), (120, 7), (134, 8), (148, 5)])
    c.blade(left, ridge, right, lambda x, y, dl, dr, d:
            (WHITE if dl < 1.1 else G2) if dl < 2.6 else
            (V2 if abs(d) < 0.6 and 40 < y < 128 else V1) if abs(d) < 1.3 and 38 < y < 134 else
            G0 if dr < 1.2 else INK2 if d < 0 else W0)
    c.stroke((2, 37), (13, 36), (17, 42), (15, 52), 6, 0.6, G1, G0)
    c.sun(0, 35, 6.5)
    for cy, x, size in ((58, 14, 13), (74, 12, 8), (86, 11.5, 5)):
        c.shard(x, cy, size, size * 0.34, -0.08, G2, G0)
    hilt(c)
    return c.finish([(-16, 74, V2), (-14, 90, V1), (-17, 104, V2), (14, 96, V2), (16, 112, V1), (-13, 122, V2), (13, 45, V2)])


def dawn():
    """B 서광: 바늘처럼 긴 백금 날에 뚫린 틈, 날을 감싸듯 흘러내리는 두 불꽃 날개, 비스듬히 뜬 태양 고리."""
    c = Canvas()

    def halo(x, y, front):
        u, v = x, (y - 38 - x * 0.22)
        d = math.hypot(u / 22.0, v / 8.0)
        if not 0.84 <= d <= 1.06 or (v > 0) != front:
            return None
        return WHITE if u < -9 else G2 if u < 6 else G1
    c.fill(lambda x, y: halo(x, y, False))
    for side in (-1, 1):
        lit, dark = (G2, G1) if side < 0 else (G1, G0)
        c.stroke((3 * side, 38), (22 * side, 44), (28 * side, 28), (25 * side, 8), 10, 0.6, lit, dark, WHITE if side < 0 else G2)
        c.stroke((4 * side, 42), (20 * side, 54), (30 * side, 46), (33 * side, 32), 7, 0.6, lit, dark)
        c.stroke((4 * side, 46), (13 * side, 56), (19 * side, 58), (23 * side, 52), 5, 0.6, lit, dark)
    left = curve([(34, -6), (46, -4), (66, -6.5), (96, -5), (120, -4), (150, 0)])
    right = curve([(34, 6), (46, 4), (66, 6.5), (96, 5), (120, 4), (150, 0)])
    c.blade(left, lambda y: 0.0, right, lambda x, y, dl, dr, d:
            None if 48 < y < 84 and abs(d) < 1.6 * math.sin(math.pi * (y - 48) / 36) + 0.3 else
            WHITE if dl < 1.6 else G2 if d < 0 else G0 if dr < 1.2 else G1)
    c.fill(lambda x, y: (V2 if x < 0 else V1) if 88 < y < 134 and abs(x) < 0.8 else None)
    c.sun(0, 37, 5.6)
    c.sun(0, 66, 2.6)
    c.fill(lambda x, y: halo(x, y, True))
    hilt(c, WHITE)
    return c.finish([(-12, 104, WHITE), (11, 116, G2), (-9, 128, G2), (16, 70, WHITE), (-18, 60, G2), (9, 138, WHITE)])


def hellflame():
    """C 겁화: 불길처럼 물결치는 가는 날, 오른쪽으로 벗겨져 오르는 불꽃 가닥, 길이가 다른 두 뿔."""
    c = Canvas()
    for p0, p1, p2, p3, w in (((1, 66), (20, 66), (8, 50), (19, 34), 11), ((0, 94), (22, 94), (9, 80), (22, 60), 10),
                              ((0, 118), (15, 116), (8, 106), (17, 92), 7), ((-1, 80), (-14, 78), (-7, 68), (-14, 56), 7)):
        c.stroke(p0, p1, p2, p3, w, 0.4, V1, V0, V2)
    wave = curve([(34, 0), (52, -2.5), (68, 2), (86, -2.5), (104, 2), (122, -1.5), (150, 2)])
    half = curve([(34, 7.5), (46, 4.5), (66, 6.5), (100, 5.5), (124, 4.5), (150, 0)])

    def edge(sign):
        return lambda y: None if wave(y) is None else wave(y) + sign * half(y)
    c.blade(edge(-1), wave, edge(1), lambda x, y, dl, dr, d:
            WHITE if dl < 1.2 else G2 if dl < 2.8 else
            (WHITE if y < 70 else V2) if abs(d) < 0.7 else V2 if abs(d) < 1.9 else
            G0 if dr < 1.2 else V1 if d < 0 else V0)
    c.stroke((-2, 36), (-19, 37), (-23, 20), (-15, 6), 8, 0.6, G2, G0, G1)
    c.stroke((2, 36), (13, 34), (17, 28), (14, 18), 6, 0.6, G1, G0)
    c.sun(0, 35, 5.8)
    hilt(c)
    return c.finish([(18, 30, V2), (22, 56, V2), (17, 80, V1), (21, 54, V1), (-11, 98, V2), (-13, 116, V1), (10, 130, V2), (-8, 140, V2)])


def preview(candidates):
    sheet = Image.open(os.path.join(ROOT, 'Assets', '03.Art', 'Resources', 'Player', 'player_default.png')).convert('RGBA')
    body = sheet.crop((0, 0, 66, 66))
    out = Image.new('RGBA', (420, 172), (95, 150, 80, 255))
    for n, im in enumerate(candidates):
        x, ground = 6 + n * 140, 164
        out.alpha_composite(im, (x + (68 - im.width) // 2, ground - 5 - im.height))
        out.alpha_composite(body, (x + 66, ground - 59))
    return out.resize((out.width * 4, out.height * 4), Image.NEAREST)


images = []
for letter, build in zip('ABC', (blacksun, dawn, hellflame)):
    image = build()
    image.save(os.path.join(HERE, f'WPN_SunGreatsword_Idle_{letter}.png'))
    images.append(image)
    print(letter, image.size, len({c for _, c in image.getcolors(20000) if c[3]}), 'colours')
preview(images).save(os.path.join(HERE, 'preview.png'))
