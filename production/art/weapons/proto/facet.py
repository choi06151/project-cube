"""외관 시안(candidates/weapon-looks-v1)의 facet.py 를 대신하는 그리기 도구.

시안의 그림 함수는 96칸 아이콘 좌표로 그린다. 여기서는 같은 함수가 불려도 정한 각도·크기로 새로 찍히고,
빛은 언제나 화면 왼쪽 위에서 온다(비트맵 회전 없음). 색은 weapon-palette-v1 만 쓴다.
"""
import math
import os

import numpy as np
from PIL import Image

HERE = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'candidates', 'weapon-looks-v1'))
N = 96            # 시안 모듈이 읽는 아이콘 칸
SIZE = 176        # 찍는 판의 크기
PAL = {}
for _line in open(os.path.join(HERE, '..', 'weapon-palette-v1', 'palette.txt'), encoding='utf-8'):
    if _line.strip() and _line[0] != '#':
        _name, *_hex = _line.split()
        PAL[_name] = tuple(tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,) for h in _hex)
INK, INK2 = PAL['ink']
M3 = PAL['metal'][3]
ALLOWED = {c for group in PAL.values() for c in group}


class Pose:
    """아이콘 좌표 → 판 좌표."""

    def __init__(self, centre=(48, 48), axis=0, angle=0, flip=False, scale=1.0, size=SIZE):
        self.size, self.scale, self.c = size, scale, np.array(centre, float)
        a, b = math.radians(axis), math.radians(angle)
        to_axis = np.array([[math.cos(a), -math.sin(a)], [-math.sin(a), -math.cos(a)]])     # (x, 아래 y) → (앞, 왼쪽)
        out = np.array([[math.cos(b), -math.sin(b)], [-math.sin(b), -math.cos(b)]])         # (앞, 왼쪽) → (x, 아래 y)
        self.r = out @ np.diag([1, -1 if flip else 1]) @ to_axis
        self.inv = self.r.T

    def __call__(self, p):
        return self.r @ (np.array(p, float) - self.c) * self.scale + self.size / 2

    def back(self, x, y):
        q = np.stack([x + .5 - self.size / 2, y + .5 - self.size / 2]) / self.scale
        return self.inv[0, 0] * q[0] + self.inv[0, 1] * q[1] + self.c[0], self.inv[1, 0] * q[0] + self.inv[1, 1] * q[1] + self.c[1]


POSE = Pose()
_grid = {}


def use(pose):
    global POSE
    POSE = pose


def grid():
    if POSE.size not in _grid:
        y, x = np.mgrid[0:POSE.size, 0:POSE.size]
        _grid[POSE.size] = (x, y)
    return _grid[POSE.size]


def new():
    return Image.new('RGBA', (POSE.size, POSE.size))


def light(nx, ny):
    x, y = POSE.r[0, 0] * nx + POSE.r[0, 1] * ny, POSE.r[1, 0] * nx + POSE.r[1, 1] * ny
    return (-x * .6 - y * .8) / (math.hypot(x, y) + 1e-9)


def tone(nx, ny, r):
    l = light(nx, ny)
    return r[2] if l > .35 else r[1] if l > -.35 else r[0]


def outline(im, col=INK):
    a = np.array(im)
    m = a[..., 3] > 0
    p = np.pad(m, 1)
    a[(p[2:, 1:-1] | p[:-2, 1:-1] | p[1:-1, 2:] | p[1:-1, :-2]) & ~m] = col
    return Image.fromarray(a).copy()


def _dot(px, x, y, c):
    x, y = math.floor(x), math.floor(y)
    if 0 <= x < POSE.size and 0 <= y < POSE.size:
        px[x, y] = c


def put(px, x, y, c):
    _dot(px, *POSE((x + .5, y + .5)), c)


def poly(im, pts, col):
    """픽셀 중심이 안에 드는 칸만 칠한다."""
    pts = [POSE(p) for p in pts]
    px, n, size = im.load(), len(pts), POSE.size
    top, low = max(0, int(min(p[1] for p in pts)) - 1), min(size, int(max(p[1] for p in pts)) + 2)
    for y in range(top, low):
        xs = []
        for i in range(n):
            (x0, y0), (x1, y1) = pts[i], pts[(i + 1) % n]
            if (y0 <= y + .5) != (y1 <= y + .5):
                xs.append(x0 + (y + .5 - y0) * (x1 - x0) / (y1 - y0))
        xs.sort()
        for a, b in zip(xs[::2], xs[1::2]):
            for x in range(max(0, math.ceil(a - .5)), min(size, math.ceil(b - .5))):
                px[x, y] = col


def line(im, a, b, c):
    a, b = POSE(a), POSE(b)
    n = int(max(abs(a[0] - b[0]), abs(a[1] - b[1]))) + 1
    px = im.load()
    for i in range(n + 1):
        _dot(px, a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n, c)


def spike(im, base, tip, half, ramp):
    b, t = np.array(base, float), np.array(tip, float)
    d = (t - b) / np.linalg.norm(t - b)
    m = np.array([d[1], -d[0]])
    for s in (1, -1):
        poly(im, [b + m * half * s, t, b], tone(*(m * s), ramp))


def star(im, o, R, r, n, rot, ramp):
    o = np.array(o, float)
    for i in range(n):
        a = rot + i * 2 * math.pi / n
        tip = o + R * np.array([math.cos(a), math.sin(a)])
        for s in (1, -1):
            q = a + s * math.pi / n
            v = o + r * np.array([math.cos(q), math.sin(q)])
            m, e = (tip + v) / 2 - o, v - tip
            k = np.array([e[1], -e[0]])
            k *= 1 if k @ m > 0 else -1
            poly(im, [o, tip, v], tone(*k, ramp))


def _paint(im, mask, colour):
    a = np.array(im)
    a[mask] = colour
    im.paste(Image.fromarray(a))


def disc(im, o, r, ramp, hole=None):
    x, y = POSE.back(*grid())
    dx, dy = x - o[0], y - o[1]
    d = np.hypot(dx, dy)
    sx, sy = POSE.r[0, 0] * dx + POSE.r[0, 1] * dy, POSE.r[1, 0] * dx + POSE.r[1, 1] * dy
    l = (-sx * .6 - sy * .8) / r
    a = np.array(im)
    body = d <= r
    for m, c in ((body, ramp[0]), (body & (l > -.35), ramp[1]), (body & (l > .25), ramp[2])):
        a[m] = c
    if hole:
        a[body & (d <= hole[0] + 1.1)] = INK
        inner = body & (d <= hole[0])
        for m, c in ((inner, hole[1][0]), (inner & (l > -.2), hole[1][1]), (inner & (l > .12), hole[1][2])):
            a[m] = c
    im.paste(Image.fromarray(a))


def annulus(im, o, r0, mid, r1, ramp):
    """고리: 바깥 빗면과 안쪽 빗면."""
    x, y = POSE.back(*grid())
    dx, dy = x - o[0], y - o[1]
    d = np.hypot(dx, dy) + 1e-9
    sx, sy = POSE.r[0, 0] * dx + POSE.r[0, 1] * dy, POSE.r[1, 0] * dx + POSE.r[1, 1] * dy
    l = (-sx * .6 - sy * .8) / d
    l = np.where(d > mid, l, -l)
    body = (d >= r0) & (d <= r1)
    a = np.array(im)
    for m, c in ((body, ramp[0]), (body & (l > -.35), ramp[1]), (body & (l > .35), ramp[2])):
        a[m] = c
    im.paste(Image.fromarray(a))


def band(im, P, W, paint):
    """꺾인 선을 따라가는 띠. paint(s/w, n, 전체 진행, 끝까지 남은 길이, s, w)."""
    P = [np.array(p, float) for p in P]
    seg = []
    for a, b in zip(P, P[1:]):
        d = b - a
        L = np.linalg.norm(d) + 1e-9
        d /= L
        seg.append((a, d, L, np.array([d[1], -d[0]])))
    total = sum(s[2] for s in seg)
    acc = [sum(s[2] for s in seg[:i]) for i in range(len(seg))]
    x, y = POSE.back(*grid())
    best = np.full(x.shape, 1e9)
    which, along = np.zeros(x.shape, int), np.zeros(x.shape)
    for i, (p, d, L, n) in enumerate(seg):
        t = np.clip((x - p[0]) * d[0] + (y - p[1]) * d[1], 0, L)
        r = np.hypot(x - p[0] - d[0] * t, y - p[1] - d[1] * t)
        near = r < best - 1e-6
        best[near], which[near], along[near] = r[near], i, t[near]
    px = im.load()
    for Y, X in zip(*np.nonzero(best <= max(W))):
        i, t, r = which[Y, X], along[Y, X], best[Y, X]
        p, d, L, n = seg[i]
        vx, vy = x[Y, X] - p[0], y[Y, X] - p[1]
        q = vx * d[0] + vy * d[1]
        if (i == 0 and q < 0) or (i == len(seg) - 1 and q > L):
            continue
        w = W[i] + (W[i + 1] - W[i]) * t / L
        s = vx * n[0] + vy * n[1]
        if r <= w and abs(s) <= w:
            c = paint(s / w, n, (acc[i] + t) / total, total - acc[i] - t, s, w)
            if c:
                px[int(X), int(Y)] = c


def rod(im, a, b, half, ramp, rings=()):
    def paint(k, n, u, left, s, w):
        k = k if light(*n) >= 0 else -k
        r = ramp
        for x, y, q in rings:
            if x <= u <= y:
                r = q
        return r[2] if k > .42 else r[1] if k > -.35 else r[0]
    band(im, [a, b], [half, half], paint)


def two(front, back, core=None):
    def paint(k, n, u, left, s, w):
        if core and abs(s) < w * .30 and w > 2.6:
            return core
        return tone(*n, front) if k > 0 else tone(*(-n), back)
    return paint


def turn(p, deg, o=(48, 48)):
    a = math.radians(deg)
    return (o[0] + p[0] * math.cos(a) - p[1] * math.sin(a), o[1] + p[0] * math.sin(a) + p[1] * math.cos(a))


def layers(*ims):
    o = new()
    for i in ims:
        o.alpha_composite(outline(i))
    return o
