"""송곳니 늑대 — 시안 4(늑대답게: 선 귀, 긴 주둥이, 긴 다리, 깊은 가슴, 위 송곳니). 실루엣을 줄 단위로 직접 잡고(부위 글자), 명암은 부위 안에서 위·왼쪽 빛으로 계산, 세부는 픽셀로 찍는다."""
import os
from PIL import Image

W, H = 50, 34
OUT = os.path.dirname(os.path.abspath(__file__))

def hexc(h):
    h = h.lstrip('#'); return tuple(int(h[i:i+2], 16) for i in (0, 2, 4)) + (255,)

OUTLINE = hexc('15111d')
FUR = [hexc(c) for c in ('252336', '3b3b55', '5a5e7c', '838ba8', 'aeb6cc', 'd6dceb')]
FAR = [hexc(c) for c in ('1a1828', '242337', '323249', '43455f', '565a76', '6b708d')]
PALE = [hexc(c) for c in ('6e7189', '9a9eb4', 'c0c4d3', 'dfe2ea', 'f2f3f7', 'ffffff')]
GUM = hexc('7a2438'); GUM_D = hexc('3d1020'); TONGUE = hexc('b0405a')
FANG = hexc('f8f3e2'); FANG_S = hexc('beb59a')
EYE = hexc('ffb423'); EYE_HI = hexc('fff3b0'); EYE_DEEP = hexc('d4631a')
LEAF = [hexc(c) for c in ('2a4d25', '4a8434', '86c64a')]

# (줄, [(시작, 끝, 부위)])  부위: t 꼬리, f 먼 다리, b 몸, w 배털, k 가까운 뒷다리, n 가까운 앞다리, h 머리, j 아래턱, m 입속
RUNS = {
    0: [(36, 36, 'h')],
    1: [(33, 33, 'f'), (35, 37, 'h')],
    2: [(32, 33, 'f'), (35, 37, 'h')],
    3: [(32, 33, 'f'), (34, 38, 'h')],
    4: [(32, 33, 'f'), (34, 38, 'h')],
    5: [(33, 38, 'h')],
    6: [(32, 40, 'h')],
    7: [(27, 31, 'b'), (32, 42, 'h')],
    8: [(14, 31, 'b'), (32, 45, 'h')],
    9: [(11, 31, 'b'), (32, 47, 'h')],
    10: [(9, 32, 'b'), (33, 47, 'h')],
    11: [(8, 33, 'b'), (34, 46, 'h')],
    12: [(6, 7, 't'), (8, 33, 'b'), (34, 45, 'j')],
    13: [(5, 7, 't'), (8, 34, 'b'), (35, 43, 'j')],
    14: [(4, 7, 't'), (8, 34, 'b'), (36, 40, 'j')],
    15: [(3, 7, 't'), (8, 34, 'b'), (27, 31, 'n')],
    16: [(3, 7, 't'), (8, 34, 'b'), (8, 15, 'k'), (27, 31, 'n')],
    17: [(2, 6, 't'), (16, 33, 'b'), (8, 16, 'k'), (27, 31, 'n')],
    18: [(2, 6, 't'), (20, 33, 'b'), (8, 16, 'k'), (27, 31, 'n')],
    19: [(2, 6, 't'), (23, 32, 'b'), (8, 16, 'k'), (27, 31, 'n')],
    20: [(2, 5, 't'), (25, 31, 'b'), (9, 16, 'k'), (21, 24, 'f'), (27, 31, 'n')],
    21: [(2, 5, 't'), (16, 19, 'f'), (10, 15, 'k'), (21, 24, 'f'), (27, 30, 'n')],
    22: [(2, 5, 't'), (15, 18, 'f'), (10, 14, 'k'), (21, 24, 'f'), (27, 30, 'n')],
    23: [(3, 5, 't'), (14, 17, 'f'), (9, 13, 'k'), (21, 24, 'f'), (27, 30, 'n')],
    24: [(3, 4, 't'), (14, 17, 'f'), (8, 12, 'k'), (21, 24, 'f'), (27, 30, 'n')],
    25: [(14, 17, 'f'), (8, 11, 'k'), (21, 24, 'f'), (27, 30, 'n')],
    26: [(14, 16, 'f'), (8, 11, 'k'), (21, 24, 'f'), (27, 30, 'n')],
    27: [(14, 16, 'f'), (8, 11, 'k'), (21, 23, 'f'), (27, 30, 'n')],
    28: [(14, 16, 'f'), (8, 11, 'k'), (21, 23, 'f'), (27, 30, 'n')],
    29: [(13, 17, 'f'), (8, 11, 'k'), (20, 24, 'f'), (27, 31, 'n')],
    30: [(13, 18, 'f'), (7, 12, 'k'), (20, 25, 'f'), (27, 33, 'n')],
    31: [(13, 18, 'f'), (7, 13, 'k'), (20, 25, 'f'), (27, 33, 'n')],
}
Z = {'t': 0, 'f': 1, 'b': 2, 'w': 3, 'k': 4, 'n': 5, 'h': 6, 'j': 7, 'm': 8}
RAMP = {'t': FUR, 'f': FAR, 'b': FUR, 'w': PALE, 'k': FUR, 'n': FUR, 'h': FUR, 'j': FUR, 'm': FUR}

grid = [[None] * W for _ in range(H)]
for y, runs in RUNS.items():
    for a, b, ch in runs:
        for x in range(a, b + 1):
            grid[y][x] = ch

def same(x, y, ch):
    return 0 <= x < W and 0 <= y < H and grid[y][x] == ch

def dist(x, y, dx, dy, ch):
    n = 0
    while same(x + dx * (n + 1), y + dy * (n + 1), ch):
        n += 1
    return n

img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = img.load()
level = [[0] * W for _ in range(H)]
for y in range(H):
    for x in range(W):
        ch = grid[y][x]
        if ch is None: continue
        du, dd = dist(x, y, 0, -1, ch), dist(x, y, 0, 1, ch)
        dl, dr = dist(x, y, -1, 0, ch), dist(x, y, 1, 0, ch)
        tv = du / max(1, du + dd)
        th = dl / max(1, dl + dr)
        c = 0.72 * tv + 0.28 * th
        if ch == 'j': c += 0.25
        lv = 4 if c < 0.14 else 3 if c < 0.34 else 2 if c < 0.6 else 1 if c < 0.84 else 0
        level[y][x] = lv
        px[x, y] = RAMP[ch][lv]

# 앞 부위와 맞닿은 뒤 부위 칸은 짙게(부위가 겹쳐 보이게)
for y in range(H):
    for x in range(W):
        ch = grid[y][x]
        if ch is None or ch == 'm': continue
        for dx, dy in ((0, -1), (1, 0), (-1, 0)):
            nx, ny = x + dx, y + dy
            if 0 <= nx < W and 0 <= ny < H and grid[ny][nx] and Z[grid[ny][nx]] > Z[ch] and grid[ny][nx] != 'm':
                px[x, y] = RAMP[ch][max(0, level[y][x] - 2)]
                break

def filled(x, y):
    return 0 <= x < W and 0 <= y < H and grid[y][x] is not None

edge = [(x, y) for y in range(H) for x in range(W) if filled(x, y)
        and any(not filled(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
for x, y in edge:
    px[x, y] = OUTLINE

def P(x, y, c):
    if 0 <= x < W and 0 <= y < H: px[x, y] = c

def stamp(x0, y0, rows, pal):
    for gy, row in enumerate(rows):
        for gx, ch in enumerate(row):
            if ch != '.':
                P(x0 + gx, y0 + gy, pal[ch])

pal = {'O': OUTLINE, 'g': GUM, 'G': GUM_D, 't': TONGUE, 'F': FANG, 'f': FANG_S,
       'e': EYE, 'h': EYE_HI, 'd': EYE_DEEP, 'w': PALE[3], 'W': PALE[4], 'p': PALE[1],
       'r': hexc('6b3550'), 'l': LEAF[2], 'L': LEAF[1], 'k': LEAF[0], '_': (0, 0, 0, 0),
       '0': FUR[0], '1': FUR[1], '2': FUR[2], '3': FUR[3], '4': FUR[4], '5': FUR[5]}

# 귀: 곧게 선 두 귀, 안쪽 그늘
stamp(35, 1, [".r.", ".r.", "rr."], pal)
P(36, 4, hexc('8a4a62'))
# 목 둘레 갈기(목털): 밝은 털끝 몇 가닥
for x, y in ((27, 8), (29, 7), (31, 8), (30, 9), (32, 10), (33, 13), (34, 15), (32, 16)):
    P(x, y, FUR[4] if y < 12 else PALE[2])
P(29, 6, OUTLINE); P(28, 7, OUTLINE); P(30, 7, OUTLINE)
# 눈: 날카로운 아몬드형, 호박색
stamp(37, 6, [
    "O....",
    ".OOOO",
    ".Ohed",
    "..OO.",
], pal)
P(43, 8, FUR[1]); P(44, 9, FUR[1])  # 콧등 주름
# 코
stamp(46, 9, ["OOO", "OOO"], pal)
# 으르렁: 입꼬리가 말려 올라가고 위 송곳니가 아래로 드러난다
stamp(38, 11, [
    "OOOOOOOOO",
    "OgFgggFgO",
    ".OFOOOFO.",
], pal)
P(39, 13, FANG_S); P(43, 13, FANG_S)
P(37, 11, OUTLINE); P(36, 10, FUR[1])
# 볼·목 아래 흰 털
stamp(33, 12, ["w", "Ww", ".pW", "..p"], pal)
# 배 아래 털
for x in (19, 21):
    P(x, 17, PALE[1])
# 꼬리 끝 흰 털
stamp(2, 21, ["Ow.", "wW.", "OWw", ".OO"], pal)
# 꼬리 털 가닥
P(4, 16, FUR[4]); P(3, 18, FUR[3])
# 어깨·허벅지 근육선
for x, y in ((26, 10), (26, 11), (25, 12), (25, 13)):
    P(x, y, FUR[1])
for x, y in ((13, 11), (14, 12), (15, 13), (15, 14)):
    P(x, y, FUR[1])
# 발가락과 발톱
for x in (29, 31):
    P(x, 31, FUR[1])
for x in (9, 11):
    P(x, 31, FUR[1])
for x in (28, 30, 32):
    P(x, 32, FANG_S)
for x in (8, 10, 12):
    P(x, 32, FANG_S)
# 등에 붙은 나뭇잎
stamp(18, 7, [".OO.", "OlLO", ".OkO"], pal)

img.save(os.path.join(OUT, 'fang_wolf_v4.png'))
img.resize((W * 10, H * 10), Image.NEAREST).save(os.path.join(OUT, 'fang_wolf_v4_x10.png'))
print('ok')
