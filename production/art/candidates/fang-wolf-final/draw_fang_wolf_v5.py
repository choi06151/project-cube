"""송곳니 늑대 — 시안 5 — 배율 1, 키 26px(귀 끝~발톱). 시안 4(늑대답게: 선 귀, 긴 주둥이, 긴 다리, 깊은 가슴, 위 송곳니). 실루엣을 줄 단위로 직접 잡고(부위 글자), 명암은 부위 안에서 위·왼쪽 빛으로 계산, 세부는 픽셀로 찍는다."""
import os
from PIL import Image

W, H = 40, 27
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
Z = {'t': 0, 'f': 1, 'b': 2, 'w': 3, 'k': 4, 'n': 5, 'h': 6, 'j': 7, 'm': 8}
RAMP = {'t': FUR, 'f': FAR, 'b': FUR, 'w': PALE, 'k': FUR, 'n': FUR, 'h': FUR, 'j': FUR, 'm': FUR}

# (줄, [(시작, 끝, 부위)]) 부위: t 꼬리, f 먼 귀·다리, b 몸, k 가까운 뒷다리, n 가까운 앞다리, h 머리, j 아래턱, m 입속
RUNS = {
    0: [(25, 25, 'f'), (29, 29, 'h')],
    1: [(25, 26, 'f'), (28, 30, 'h')],
    2: [(25, 27, 'f'), (28, 31, 'h')],
    3: [(25, 27, 'f'), (28, 31, 'h')],
    4: [(26, 27, 'f'), (28, 32, 'h')],
    5: [(22, 25, 'b'), (26, 33, 'h')],
    6: [(11, 25, 'b'), (26, 35, 'h')],
    7: [(9, 26, 'b'), (27, 37, 'h')],
    8: [(7, 26, 'b'), (27, 37, 'h')],
    9: [(6, 6, 't'), (7, 27, 'b'), (28, 29, 'j'), (30, 36, 'm')],
    10: [(5, 6, 't'), (7, 28, 'b'), (29, 35, 'j')],
    11: [(4, 6, 't'), (7, 28, 'b'), (30, 33, 'j')],
    12: [(3, 5, 't'), (13, 28, 'b'), (6, 12, 'k'), (23, 25, 'n')],
    13: [(3, 5, 't'), (14, 28, 'b'), (6, 13, 'k'), (23, 25, 'n')],
    14: [(2, 5, 't'), (17, 27, 'b'), (7, 13, 'k'), (23, 25, 'n')],
    15: [(2, 5, 't'), (20, 26, 'b'), (8, 13, 'k'), (14, 16, 'f'), (19, 21, 'f'), (23, 25, 'n')],
    16: [(2, 5, 't'), (9, 12, 'k'), (14, 16, 'f'), (19, 21, 'f'), (23, 25, 'n')],
    17: [(2, 4, 't'), (9, 11, 'k'), (14, 16, 'f'), (19, 21, 'f'), (23, 25, 'n')],
    18: [(2, 4, 't'), (8, 10, 'k'), (13, 15, 'f'), (19, 21, 'f'), (23, 25, 'n')],
    19: [(2, 4, 't'), (7, 9, 'k'), (13, 15, 'f'), (19, 21, 'f'), (23, 25, 'n')],
    20: [(3, 4, 't'), (7, 9, 'k'), (13, 15, 'f'), (19, 21, 'f'), (23, 25, 'n')],
    21: [(7, 9, 'k'), (13, 15, 'f'), (19, 21, 'f'), (23, 25, 'n')],
    22: [(7, 9, 'k'), (13, 15, 'f'), (18, 21, 'f'), (23, 26, 'n')],
    23: [(6, 10, 'k'), (12, 16, 'f'), (18, 22, 'f'), (23, 27, 'n')],
}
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

# 귀 안쪽
P(29, 2, hexc('8a4a62')); P(29, 3, hexc('6b3550')); P(30, 3, hexc('6b3550'))
P(26, 2, hexc('5a2e44')); P(26, 3, hexc('5a2e44'))
# 목털: 밝은 털끝
for x, y in ((22, 5), (24, 6), (26, 8), (27, 11)):
    P(x, y, FUR[4] if y < 9 else PALE[2])
P(23, 4, OUTLINE)
# 눈: 찌푸린 아몬드형
stamp(29, 5, [
    "O...",
    ".OOO",
    ".hed",
], pal)
P(34, 6, FUR[1])  # 콧등 주름
# 코
stamp(37, 7, ["OO", "OO"], pal)
P(38, 7, OUTLINE); P(38, 8, OUTLINE)
# 으르렁: 잇몸 한 줄 + 위 송곳니 둘
stamp(29, 8, [
    "OOOOOOOO",
    "OgFgggFO",
    ".OFOOOFO",
], pal)
P(31, 10, FANG_S); P(35, 10, FANG_S)
# 볼·목 아래 흰 털
stamp(26, 10, ["w.", "Ww", ".p"], pal)
# 꼬리 끝 흰 털
stamp(2, 18, ["wO", "Ww", "OW"], pal)
P(4, 13, FUR[4])
# 어깨·허벅지 근육선
P(21, 9, FUR[1]); P(21, 10, FUR[1]); P(20, 11, FUR[1])
P(11, 9, FUR[1]); P(12, 10, FUR[1]); P(12, 11, FUR[1])
# 발가락과 발톱
P(25, 23, FUR[1]); P(8, 23, FUR[1])
for x in (23, 25, 27):
    P(x, 24, FANG_S)
for x in (6, 8, 10):
    P(x, 24, FANG_S)
# 등의 나뭇잎
stamp(15, 5, [".OO", "OlL", ".Ok"], pal)

# 애니메이션이 쓰는 위치(시안 5 좌표)
META = {
    'leg_top': {'far_hind': 15, 'far_front': 15, 'near_hind': 12, 'near_front': 12},
    'ground_row': 24,
    'attach': {'head': 29, 'near_front': 24, 'far_front': 20, 'near_hind': 9, 'far_hind': 14, 'tail': 4},
    'tilt_center': 16, 'tilt_span': 13,
    'far_ear_max_y': 4, 'far_hind_max_x': 17,
    'jaw_from': (28, 9), 'gum_row': 9, 'gum_x': (30, 36), 'fang_x': (31, 35),
    'eye_row': 7, 'eye_x': (30, 31, 32), 'eye_glow': (33, 6),
}

img.save(os.path.join(OUT, 'fang_wolf_v5.png'))
img.resize((W * 10, H * 10), Image.NEAREST).save(os.path.join(OUT, 'fang_wolf_v5_x10.png'))
print('ok')
