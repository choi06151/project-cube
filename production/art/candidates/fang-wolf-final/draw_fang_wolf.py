"""송곳니 늑대 무리 — 완성형 도트 시안 1장(사냥 자세). 도형 + 조명 계산으로 밑그림을 깔고 세부는 픽셀로 찍는다."""
import math, os, sys
from PIL import Image

W = H = 64
OUT = os.path.dirname(os.path.abspath(__file__))

def hexc(h):
    h = h.lstrip('#'); return tuple(int(h[i:i+2], 16) for i in (0, 2, 4)) + (255,)

OUTLINE = hexc('1e1a2c')
FUR = [hexc(c) for c in ('2f2d44', '4a4b66', '6c7290', '959cb4', 'c3c8d8')]
FUR_FAR = [hexc(c) for c in ('262438', '34344c', '4a4b66', '5f6482', '7a809c')]
WHITE = [hexc(c) for c in ('7d8099', 'aeb2c6', 'd9dce6', 'f4f5f9', 'ffffff')]
EAR_IN = hexc('b77a8c')
NOSE = hexc('17131f')
EYE = hexc('ffcf3a'); EYE_HI = hexc('fff4b8'); PUPIL = hexc('3a1e12')
FANG = hexc('f6f1df'); FANG_SH = hexc('bdb49a')
LEAF = [hexc(c) for c in ('2c5228', '4d8a36', '86c24c')]
CLAW = hexc('d8d2c0')
MOUTH = hexc('5a2234')

LIGHT = (-0.55, -0.65, 0.52)
ln = math.sqrt(sum(v * v for v in LIGHT)); LIGHT = tuple(v / ln for v in LIGHT)

region = [[None] * W for _ in range(H)]   # (order, ramp, shade_level)
order_counter = [0]

def shade_of(nx, ny):
    nz = max(0.0, 1 - nx * nx - ny * ny) ** 0.5
    d = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
    return d

def level(d, bias=0.0):
    d += bias
    if d > 0.88: return 4
    if d > 0.62: return 3
    if d > 0.25: return 2
    if d > -0.1: return 1
    return 0

def ellipse(cx, cy, rx, ry, ramp, bias=0.0, rot=0.0, clip=None):
    order_counter[0] += 1; o = order_counter[0]
    c, s = math.cos(rot), math.sin(rot)
    for y in range(H):
        for x in range(W):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            u = (dx * c + dy * s) / rx; v = (-dx * s + dy * c) / ry
            if u * u + v * v <= 1.0 and (clip is None or clip(x, y)):
                nx = u * c - v * s; ny = u * s + v * c
                region[y][x] = (o, ramp, level(shade_of(nx * 0.9, ny * 0.9), bias))
    return o

def poly(pts, ramp, lv, grad=None):
    order_counter[0] += 1; o = order_counter[0]
    n = len(pts)
    for y in range(H):
        for x in range(W):
            px, py = x + 0.5, y + 0.5; inside = False
            j = n - 1
            for i in range(n):
                xi, yi = pts[i]; xj, yj = pts[j]
                if (yi > py) != (yj > py) and px < (xj - xi) * (py - yi) / (yj - yi) + xi:
                    inside = not inside
                j = i
            if inside:
                region[y][x] = (o, ramp, grad(x, y) if grad else lv)
    return o

def stroke(points, radii, ramp, bias=0.0):
    """굵기가 변하는 곡선(꼬리)."""
    order_counter[0] += 1; o = order_counter[0]
    for y in range(H):
        for x in range(W):
            px, py = x + 0.5, y + 0.5
            best = None
            for i in range(len(points) - 1):
                (ax, ay), (bx, by) = points[i], points[i + 1]
                vx, vy = bx - ax, by - ay; L2 = vx * vx + vy * vy
                t = max(0, min(1, ((px - ax) * vx + (py - ay) * vy) / L2))
                qx, qy = ax + vx * t, ay + vy * t
                dist = math.hypot(px - qx, py - qy)
                r = radii[i] + (radii[i + 1] - radii[i]) * t
                if dist <= r:
                    k = (i + t) / (len(points) - 1)
                    nx, ny = (px - qx) / r, (py - qy) / r
                    if best is None or dist / r < best[0]:
                        best = (dist / r, k, nx, ny)
            if best:
                _, k, nx, ny = best
                rp = WHITE if k > 0.72 else ramp
                region[y][x] = (o, rp, level(shade_of(nx * 0.9, ny * 0.9), bias))
    return o

GROUND = 58

# ---- 먼 쪽 다리 (어둡게) ----
ellipse(23.5, 50, 3.6, 5, FUR_FAR, -0.1)
poly([(21, 52), (25, 52), (25.5, 57), (20.5, 57)], FUR_FAR, 1)
ellipse(23, 57, 3.2, 1.8, FUR_FAR, -0.2)
poly([(31.5, 48), (35.5, 48), (35, 57), (31, 57)], FUR_FAR, 1)
ellipse(32.5, 57, 3.8, 2.0, FUR_FAR, -0.2)

# ---- 꼬리 (낮게) ----
stroke([(16, 42), (11, 45), (7, 50), (5, 54)], [3.4, 3.6, 3.0, 2.0], FUR, 0.05)

# ---- 몸통 ----
body = ellipse(27, 45, 13, 8.2, FUR, 0.0, rot=0.10)
# 배·가슴 흰 털
ellipse(30, 50.5, 9.5, 3.6, WHITE, -0.25, rot=0.08, clip=lambda x, y: region[y][x] is not None and region[y][x][0] == body)

# ---- 가까운 뒷다리 ----
ellipse(17.5, 48, 6, 6.8, FUR, 0.05, rot=-0.2)
poly([(14, 51), (19.5, 51), (19, 57), (13.5, 57)], FUR, 2, grad=lambda x, y: 2 if x < 16 else 1)
ellipse(16, 57, 5.0, 2.6, FUR, 0.15)

# ---- 가까운 앞다리 (크고 뭉툭한 발) ----
ellipse(39, 45.5, 5.2, 5.5, FUR, 0.05)
poly([(35.5, 47), (42.5, 47), (42, 56), (36.5, 56)], FUR, 2, grad=lambda x, y: 3 if x < 38 else (2 if x < 41 else 1))
ellipse(40, 57, 5.4, 2.6, FUR, 0.15)

# ---- 머리 (크게) ----
head = ellipse(42, 36.5, 10.5, 9.2, FUR, 0.0)
# 볼·턱 흰 털
ellipse(45, 42.5, 6.5, 3.2, WHITE, -0.2, clip=lambda x, y: region[y][x] is not None and region[y][x][0] == head)

# ---- 귀 (뒤로 눕힘) ----
# 귀는 외곽선 뒤에 픽셀로 직접 찍는다(얇은 도형은 외곽선에 먹힌다).

# ---- 주둥이 ----
ellipse(51.5, 38.8, 6.2, 3.9, FUR, 0.08)
ellipse(51.8, 41.6, 5.2, 2.0, WHITE, -0.1)

def put(x, y, c, z=1000):
    region[y][x] = (z, None, c)

# ---- 외곽선: 빈칸과 닿는 칸을 외곽선으로 ----
img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
px = img.load()
for y in range(H):
    for x in range(W):
        r = region[y][x]
        if r is None: continue
        o, ramp, lv = r
        px[x, y] = ramp[lv] if ramp else lv

def filled(x, y):
    return 0 <= x < W and 0 <= y < H and region[y][x] is not None

# 앞에 그려진 부위와 만나는 뒤쪽 칸은 한 단계 어둡게(접촉 그늘)
dark = []
for y in range(H):
    for x in range(W):
        r = region[y][x]
        if r is None or r[1] is None: continue
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx_, ny_ = x + dx, y + dy
            if filled(nx_, ny_):
                q = region[ny_][nx_]
                if q[0] > r[0] + 0 and q[1] is not None and q[1] is not r[1] or (q[0] > r[0] and q[1] is r[1] and abs(q[2] - r[2]) <= 1 and dy < 0):
                    pass
        # 위 칸이 더 앞 부위면 그늘
        if filled(x, y - 1) and region[y - 1][x][0] > r[0] and region[y - 1][x][1] is not None:
            dark.append((x, y, r))
for x, y, r in dark:
    o, ramp, lv = r
    px[x, y] = ramp[max(0, lv - 2)]

for _ in range(2):
    for y in range(H):
        for x in range(W):
            if region[y][x] is not None and sum(filled(x+dx, y+dy) for dx, dy in ((1,0),(-1,0),(0,1),(0,-1))) <= 1:
                region[y][x] = None; px[x, y] = (0, 0, 0, 0)
outline = []
for y in range(H):
    for x in range(W):
        if region[y][x] is None: continue
        if any(not filled(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
            outline.append((x, y))
for x, y in outline:
    px[x, y] = OUTLINE

# 위쪽·왼쪽 외곽선은 빛을 받아 조금 밝게(선택적 외곽선)
for x, y in outline:
    if not filled(x, y - 1) and filled(x, y + 1) and region[y + 1][x][1] in (FUR, WHITE):
        if region[y][x][1] is FUR and x < 46:
            px[x, y] = FUR[0]

def P(x, y, c):
    px[x, y] = c

# ---- 세부 ----
# 귀 안쪽 분홍

# 코
for x, y in ((56, 36), (57, 36), (57, 37), (56, 37), (55, 36)):
    P(x, y, NOSE)
P(56, 36, hexc('4a4466'))
# 입선
for x in range(50, 56):
    P(x, 40, OUTLINE)
P(49, 41, OUTLINE)
# 아래턱 밖으로 삐져나온 송곳니 두 개
for x, y in ((51, 41), (51, 42), (51, 43), (54, 41), (54, 42)):
    P(x, y, FANG)
P(51, 44, FANG_SH); P(54, 43, FANG_SH)
P(50, 43, OUTLINE); P(52, 43, OUTLINE); P(52, 44, OUTLINE); P(50, 44, OUTLINE); P(51, 45, OUTLINE)
P(53, 42, OUTLINE); P(55, 42, OUTLINE); P(53, 43, OUTLINE); P(55, 43, OUTLINE); P(54, 44, OUTLINE)
# 눈 (노랑, 사냥꾼 눈매: 위가 눌린 모양)
for x, y in ((46, 33), (47, 33), (48, 33), (46, 34), (47, 34), (48, 34), (49, 34)):
    P(x, y, EYE)
P(47, 34, PUPIL); P(48, 34, PUPIL); P(46, 33, EYE_HI)
for x in range(45, 50):
    P(x, 32, OUTLINE)
P(50, 33, OUTLINE); P(45, 34, OUTLINE); P(46, 35, OUTLINE); P(47, 35, OUTLINE); P(48, 35, OUTLINE); P(49, 35, OUTLINE)
# 눈썹 털(찌푸림)
P(44, 31, FUR[1]); P(45, 31, FUR[1])
# 발가락 선과 발톱
for x, y in ((38, 57), (41, 57)):
    P(x, y, FUR[1])
for x in (37, 40, 43):
    P(x, 59 if False else 58, CLAW) if filled(x, 58) else None
for x, y in ((14, 57), (17, 57)):
    P(x, y, FUR[0])
# 등줄기 털 결(밝은 털 몇 가닥)
for x, y in ((20, 37), (21, 37), (26, 36), (31, 36), (32, 37)):
    if filled(x, y) and px[x, y] != OUTLINE: P(x, y, FUR[3])
# 등에 붙은 나뭇잎 한 장
leaf = [(24, 35, 2), (25, 35, 2), (23, 36, 1), (24, 36, 2), (25, 36, 1), (26, 36, 1), (24, 37, 1), (25, 37, 0), (26, 37, 0), (27, 36, 0)]
for x, y, k in leaf:
    P(x, y, LEAF[k])
P(23, 35, OUTLINE); P(22, 36, OUTLINE); P(26, 35, OUTLINE); P(27, 35, OUTLINE); P(28, 36, OUTLINE); P(27, 37, OUTLINE); P(25, 38, OUTLINE); P(24, 38, OUTLINE); P(23, 37, OUTLINE)
P(24, 34, OUTLINE); P(25, 34, OUTLINE)
# 귀: 뒤로 눕힌 두 귀. 먼 귀가 조금 낮고 어둡다.
EARS = {
    'O': OUTLINE, 'L': FUR[3], 'M': FUR[2], 'D': FUR[1], 'P': EAR_IN, 'p': hexc('8a5468'),
    'a': FUR_FAR[2], 'b': FUR_FAR[3], 'c': FUR_FAR[1],
}
FAR_EAR = [  # x 30..40, y 25..31
    "OO.........",
    "OaOO.......",
    ".OabOO.....",
    ".OcabbOO...",
    "..OcaabbO..",
    "...OcaabbO.",
    "....Occaab.",
]
NEAR_EAR = [  # x 32..46, y 21..29
    "OO.............",
    "OLOO...........",
    ".OLLOO.........",
    ".OLPPLOO.......",
    "..OLpPPLOO.....",
    "..OMLpPPPLOO...",
    "...OMLppPPLMOO.",
    "...OMMLLpPLLMMO",
    "....OMMMLLLMMMM",
]
for gy, row in enumerate(FAR_EAR):
    for gx, ch in enumerate(row):
        if ch != '.':
            P(30 + gx, 25 + gy, EARS[ch])
for gy, row in enumerate(NEAR_EAR):
    for gx, ch in enumerate(row):
        if ch != '.':
            P(32 + gx, 21 + gy, EARS[ch])
# 목 아래 털 뭉치(가슴 갈기)
for x, y, c in ((37, 44, WHITE[2]), (38, 45, WHITE[2]), (37, 46, WHITE[1]), (36, 45, OUTLINE), (36, 47, OUTLINE), (38, 47, WHITE[1])):
    P(x, y, c)
# 꼬리 털 삐침
for x, y, c in ((12, 41, OUTLINE), (12, 42, FUR[3]), (8, 46, OUTLINE), (9, 46, FUR[2])):
    P(x, y, c)

img.save(os.path.join(OUT, 'fang_wolf_final_64.png'))
img.resize((W * 8, H * 8), Image.NEAREST).save(os.path.join(OUT, 'fang_wolf_final_x8.png'))
print('ok')
