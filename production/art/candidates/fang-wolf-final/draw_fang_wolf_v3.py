"""송곳니 늑대 — 시안 3. 실루엣을 줄 단위로 직접 잡고(부위 글자), 명암은 부위 안에서 위·왼쪽 빛으로 계산, 세부는 픽셀로 찍는다."""
import os
from PIL import Image

W, H = 48, 34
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
    3: [(25, 25, 'b'), (28, 28, 'b')],
    4: [(21, 21, 'b'), (24, 26, 'b'), (28, 29, 'b')],
    5: [(18, 19, 'b'), (21, 30, 'b')],
    6: [(14, 30, 'b'), (31, 32, 'h')],
    7: [(11, 30, 'b'), (31, 34, 'h')],
    8: [(9, 31, 'b'), (32, 37, 'h')],
    9: [(7, 31, 'b'), (32, 39, 'h')],
    10: [(6, 32, 'b'), (33, 41, 'h')],
    11: [(5, 32, 'b'), (33, 43, 'h')],
    12: [(5, 33, 'b'), (34, 45, 'h')],
    13: [(5, 33, 'b'), (34, 46, 'h')],
    14: [(4, 6, 't'), (7, 33, 'b'), (34, 46, 'h')],
    15: [(3, 6, 't'), (7, 33, 'b'), (34, 38, 'h'), (39, 45, 'm')],
    16: [(3, 6, 't'), (7, 29, 'b'), (30, 34, 'n'), (35, 38, 'h'), (39, 44, 'm')],
    17: [(2, 6, 't'), (7, 28, 'b'), (29, 34, 'n'), (35, 43, 'j')],
    18: [(2, 5, 't'), (6, 15, 'k'), (16, 28, 'b'), (29, 34, 'n'), (36, 41, 'j')],
    19: [(2, 5, 't'), (6, 15, 'k'), (16, 27, 'b'), (28, 34, 'n')],
    20: [(1, 4, 't'), (6, 15, 'k'), (18, 25, 'w'), (28, 33, 'n')],
    21: [(1, 4, 't'), (6, 14, 'k'), (16, 18, 'f'), (24, 27, 'f'), (28, 33, 'n')],
    22: [(1, 4, 't'), (6, 12, 'k'), (15, 18, 'f'), (24, 27, 'f'), (28, 32, 'n')],
    23: [(1, 3, 't'), (5, 10, 'k'), (15, 17, 'f'), (24, 26, 'f'), (28, 32, 'n')],
    24: [(1, 3, 't'), (4, 8, 'k'), (15, 17, 'f'), (24, 26, 'f'), (29, 32, 'n')],
    25: [(1, 2, 't'), (4, 7, 'k'), (15, 17, 'f'), (23, 26, 'f'), (29, 32, 'n')],
    26: [(4, 7, 'k'), (15, 17, 'f'), (23, 26, 'f'), (29, 32, 'n')],
    27: [(4, 7, 'k'), (15, 18, 'f'), (23, 25, 'f'), (29, 33, 'n')],
    28: [(4, 7, 'k'), (15, 18, 'f'), (22, 25, 'f'), (29, 34, 'n')],
    29: [(4, 8, 'k'), (15, 19, 'f'), (21, 25, 'f'), (29, 35, 'n')],
    30: [(3, 9, 'k'), (15, 19, 'f'), (21, 25, 'f'), (29, 36, 'n')],
    31: [(3, 9, 'k'), (15, 19, 'f'), (21, 25, 'f'), (29, 36, 'n')],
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

# 귀(머리 위, 뒤로 눕힘): 밝은 가장자리와 안쪽 그늘
stamp(31, 2, [
    "O.......",
    "O5O.....",
    "O4rO....",
    "O4rrOO..",
    ".O4rr3OO",
    "..O4332.",
], pal)
P(30, 3, OUTLINE); P(30, 4, OUTLINE); P(30, 5, OUTLINE)
# 갈기 끝을 빛으로 집어 곤두선 털이 보이게
for x, y in ((25, 4), (28, 4), (22, 5), (24, 5), (26, 5), (29, 5), (19, 6), (21, 6), (16, 7)):
    P(x, y, FUR[4])
for x, y in ((25, 3), (28, 3), (21, 4)):
    P(x, y, OUTLINE)
# 눈: 찌푸린 눈매, 빛나는 호박색
stamp(36, 9, [
    "OO....",
    ".OOOO.",
    ".Ohed.",
    "..OO..",
], pal)
P(42, 10, FUR[1])  # 콧등 주름
P(43, 11, FUR[1])
# 코
stamp(45, 11, ["OO", "OOO", "OO"], pal)
# 입: 으르렁. 위 잇몸, 위 송곳니, 혀
stamp(38, 14, [
    "OOOOOOOO",
    "OgFggFgO",
    "OGFtttO.",
    ".OOOOO..",
], pal)
# 아래턱 밖으로 솟은 두 송곳니(이름값)
stamp(39, 13, ["F...F", "F...F"], pal)
P(39, 15, FANG_S); P(43, 15, FANG_S)
# 턱·목 아래 흰 털(삐죽삐죽)
stamp(33, 17, ["w.", "Ww", "pW", ".p"], pal)
# 배 아래 털 가닥
for x in (19, 21, 23):
    P(x, 21, PALE[1])
# 꼬리 끝 흰 털
stamp(0, 23, ["O..", "wO.", "Ww.", "OWO"], pal)
# 근육 구분: 어깨 앞, 허벅지 뒤
for x, y in ((29, 10), (29, 11), (28, 12), (28, 13)):
    P(x, y, FUR[1])
for x, y in ((13, 12), (14, 13), (15, 14), (15, 15)):
    P(x, y, FUR[1])
# 발가락 구분
for x in (31, 33):
    P(x, 31, FUR[1])
for x in (5, 7):
    P(x, 31, FUR[1])
for x in (17,):
    P(x, 31, FAR[0])
for x in (23,):
    P(x, 31, FAR[0])
# 발톱
for x in (31, 33, 35):
    P(x, 32, FANG_S)
for x in (4, 6, 8):
    P(x, 32, FANG_S)
# 갈기에 걸린 나뭇잎
stamp(19, 4, ["OOO.", "OlLO", ".OkO", "..O."], pal)

img.save(os.path.join(OUT, 'fang_wolf_v3_48.png'))
img.resize((W * 10, H * 10), Image.NEAREST).save(os.path.join(OUT, 'fang_wolf_v3_x10.png'))
print('ok')
