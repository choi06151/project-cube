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
    12: [(28, 28, 'h')],
    13: [(14, 20, 'b'), (25, 25, 'f'), (27, 29, 'h')],
    14: [(11, 23, 'b'), (24, 25, 'f'), (26, 30, 'h')],
    15: [(9, 24, 'b'), (25, 32, 'h')],
    16: [(8, 24, 'b'), (8, 12, 'k'), (25, 34, 'h')],
    17: [(7, 24, 'b'), (7, 13, 'k'), (25, 35, 'h')],
    18: [(7, 24, 'b'), (7, 14, 'k'), (25, 36, 'h')],
    19: [(4, 6, 't'), (7, 24, 'b'), (7, 14, 'k'), (25, 36, 'h')],
    20: [(2, 6, 't'), (7, 24, 'b'), (8, 15, 'k'), (26, 34, 'j')],
    21: [(0, 6, 't'), (8, 24, 'b'), (9, 16, 'k'), (20, 23, 'f'), (23, 33, 'n')],
    22: [(0, 3, 't'), (9, 23, 'b'), (10, 17, 'k'), (19, 22, 'f'), (22, 34, 'n')],
    23: [(12, 18, 'k'), (19, 22, 'f'), (22, 35, 'n')],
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

# 쓰러진 늑대: 엎드려 앞발에 턱을 묻고 숨이 멎었다. 눈은 X, 혀가 빠져나왔다.
# 눕힌 귀 안쪽
P(28, 13, hexc('6b3550')); P(25, 14, hexc('5a2e44'))
# X 눈
for x, y in ((29, 16), (31, 16), (30, 17), (29, 18), (31, 18)):
    P(x, y, OUTLINE)
# 코
P(36, 18, OUTLINE); P(37, 18, OUTLINE); P(37, 19, OUTLINE)
# 입선과 늘어진 혀
for x in range(30, 36):
    P(x, 19, OUTLINE)
P(34, 20, TONGUE); P(35, 20, TONGUE); P(35, 21, TONGUE)
P(36, 20, OUTLINE); P(36, 21, OUTLINE); P(35, 22, OUTLINE); P(34, 21, OUTLINE)
P(32, 20, FANG)
# 목 아래 흰 털
P(25, 19, PALE[2]); P(24, 20, PALE[1])
# 꼬리 끝 흰 털
P(0, 21, PALE[3]); P(1, 22, PALE[4]); P(1, 21, PALE[3])
# 앞발 발가락·발톱
P(30, 23, FUR[1]); P(33, 23, FUR[1])
for x in (31, 34, 36):
    P(x, 24, FANG_S)
# 등의 나뭇잎
stamp(15, 11, [".OO", "OlL", ".Ok"], pal)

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

img.save(os.path.join(OUT, 'fang_wolf_v5_dead.png'))
img.resize((W * 10, H * 10), Image.NEAREST).save(os.path.join(OUT, 'fang_wolf_v5_dead_x10.png'))
print('ok')
