"""송곳니 늑대 — 시안 2. 둥근 덩어리 대신 각진 면으로, 웅크려 노려보는 사냥 자세."""
import os
from PIL import Image

W, H = 72, 52
OUT = os.path.dirname(os.path.abspath(__file__))

def hexc(h):
    h = h.lstrip('#'); return tuple(int(h[i:i+2], 16) for i in (0, 2, 4)) + (255,)

OUTLINE = hexc('120f1a')
FUR = [hexc(c) for c in ('1d1a29', '302e44', '4b4c66', '707693', '9ba3bd', 'cdd5e8')]
FAR = [hexc(c) for c in ('15121f', '1f1c2d', '2c2a3e', '3d3d56', '50526d', '666a86')]
PALE = [hexc(c) for c in ('5a5c74', '8a8ea6', 'b4b8ca', 'd6d9e4', 'eef0f6', 'ffffff')]
GUM = hexc('6e1f33'); GUM_D = hexc('3a0f1d'); TONGUE = hexc('a8384f')
FANG = hexc('f7f2e0'); FANG_S = hexc('b9b096')
EYE = hexc('ffb21f'); EYE_HI = hexc('fff1a8'); EYE_GLOW = hexc('ff7a1a')
LEAF = [hexc(c) for c in ('274a24', '467f31', '7fbf45')]

parts = []  # (pixels set, ramp, shading fn)
owner = [[-1] * W for _ in range(H)]
color = [[None] * W for _ in range(H)]

def inside(pts, px, py):
    n = len(pts); res = False; j = n - 1
    for i in range(n):
        xi, yi = pts[i]; xj, yj = pts[j]
        if (yi > py) != (yj > py) and px < (xj - xi) * (py - yi) / (yj - yi) + xi:
            res = not res
        j = i
    return res

def part(pts, ramp, top_bias=0.0, light_x=0.0, steps=(0.10, 0.30, 0.62, 0.84)):
    idx = len(parts); parts.append(ramp)
    cells = [(x, y) for y in range(H) for x in range(W) if inside(pts, x + 0.5, y + 0.5)]
    if not cells:
        return idx
    ys = [y for _, y in cells]; xs = [x for x, _ in cells]
    y0, y1 = min(ys), max(ys); x0, x1 = min(xs), max(xs)
    for x, y in cells:
        t = (y - y0) / max(1, y1 - y0) - top_bias
        t -= light_x * ((x1 - x) / max(1, x1 - x0) - 0.5)
        if t < steps[0]: lv = 4
        elif t < steps[1]: lv = 3
        elif t < steps[2]: lv = 2
        elif t < steps[3]: lv = 1
        else: lv = 0
        owner[y][x] = idx; color[y][x] = ramp[lv]
    return idx

GROUND = 48
# 먼 쪽 다리
part([(13, 34), (18, 34), (16, 41), (15, 47), (10, 47), (12, 41)], FAR)
part([(33, 33), (38, 33), (37, 40), (36, 47), (31, 47), (33, 40)], FAR)
# 꼬리: 낮게, 끝이 들쭉날쭉
part([(14, 25), (10, 27), (6, 31), (3, 36), (1, 42), (4, 40), (3, 44), (7, 39), (8, 42), (10, 36), (13, 32), (16, 29)], FUR, light_x=0.2)
# 몸통: 어깨가 높고 허리가 잘록, 엉덩이로 낮아진다
body = part([(13, 25), (20, 23), (28, 22), (36, 19), (43, 21), (46, 27), (44, 34), (38, 35), (31, 32), (24, 33), (18, 34), (12, 31), (11, 27)], FUR)
# 등 갈기(곤두선 털)
part([(20, 24), (22, 20), (24, 23), (26, 18), (28, 22), (30, 16), (32, 21), (34, 14), (36, 19), (38, 13), (40, 18), (42, 15), (43, 22), (20, 25)], FUR, top_bias=-0.15)
# 가까운 뒷다리: 접힌 허벅지 + 발
part([(10, 27), (17, 25), (22, 30), (21, 35), (18, 39), (19, 44), (21, 48), (13, 48), (15, 44), (14, 40), (11, 35), (9, 31)], FUR, light_x=0.25)
# 가까운 앞다리: 앞으로 내디딤
part([(38, 26), (45, 28), (45, 35), (44, 41), (46, 48), (38, 48), (40, 42), (39, 35), (37, 31)], FUR, light_x=0.3)
# 머리: 낮게 내리고 쐐기꼴 주둥이
head = part([(41, 22), (46, 19), (51, 20), (56, 23), (63, 26), (64, 28), (61, 29), (55, 29), (49, 31), (44, 31), (41, 28)], FUR, top_bias=0.05)
# 벌린 아래턱
part([(48, 31), (56, 31), (60, 32), (57, 34), (49, 34)], FUR, top_bias=-0.3)
# 귀: 뒤로 바짝 눕힘
part([(43, 22), (46, 20), (37, 15)], FAR)
part([(44, 22), (49, 20), (40, 13)], FUR, top_bias=-0.2)

img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = img.load()
for y in range(H):
    for x in range(W):
        if color[y][x]: px[x, y] = color[y][x]

def filled(x, y):
    return 0 <= x < W and 0 <= y < H and owner[y][x] >= 0

# 앞 부위 아래 칸은 그늘
for y in range(1, H):
    for x in range(W):
        o = owner[y][x]
        if o < 0: continue
        up = owner[y - 1][x]
        if up > o:
            ramp = parts[o]; cur = ramp.index(color[y][x]) if color[y][x] in ramp else 2
            px[x, y] = ramp[max(0, cur - 2)]
# 뒤 부위 옆 칸도 앞 부위 경계에 짙은 선
for y in range(H):
    for x in range(1, W - 1):
        o = owner[y][x]
        if o < 0: continue
        for dx in (-1, 1):
            n = owner[y][x + dx]
            if n > o + 0 and parts[n] is FUR and parts[o] is FUR and n not in (head,):
                pass

# 외곽선
edge = [(x, y) for y in range(H) for x in range(W) if filled(x, y)
        and any(not filled(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
for x, y in edge:
    px[x, y] = OUTLINE
# 윗면 외곽선 일부를 차가운 반사광으로(등 실루엣이 살아나게)
for x, y in edge:
    if not filled(x, y - 1) and filled(x, y + 1) and 18 <= x <= 44 and y <= 24 and (x + y) % 3:
        px[x, y] = FUR[2]

def P(x, y, c):
    if 0 <= x < W and 0 <= y < H: px[x, y] = c

def stamp(x0, y0, rows, pal):
    for gy, row in enumerate(rows):
        for gx, ch in enumerate(row):
            if ch != '.':
                P(x0 + gx, y0 + gy, pal[ch])

pal = {'O': OUTLINE, 'g': GUM, 'G': GUM_D, 't': TONGUE, 'F': FANG, 'f': FANG_S,
       'e': EYE, 'h': EYE_HI, 'r': EYE_GLOW, '0': FUR[0], '1': FUR[1], '2': FUR[2], '3': FUR[3], '4': FUR[4], '5': FUR[5],
       'w': PALE[3], 'W': PALE[4], 'p': PALE[1], 'l': LEAF[2], 'L': LEAF[1], 'k': LEAF[0]}

# 으르렁거리는 입: 윗잇몸과 송곳니, 혀
stamp(48, 28, [
    "..OOOOOOOOOOOO",
    ".OggFgggFgggOO",
    "OGGFFGtttFGGO.",
    "OGGFfGttGfGO..",
    ".OOOOOOOOOO...",
], pal)
# 콧등 주름(으르렁)
stamp(54, 23, ["0..0", ".1..0", "..."], pal)
# 코
stamp(62, 25, ["OO", "OOO"], pal)
# 눈: 찌푸린 눈매, 빛나는 호박색
stamp(48, 21, [
    "OO.....",
    ".OOOOO.",
    ".OhereO",
    "..OOOO.",
], pal)
P(47, 21, OUTLINE); P(50, 20, OUTLINE)
# 눈빛 번짐
P(54, 22, EYE_GLOW)
# 뺨·목 아래 흰 털(삐죽)
stamp(42, 30, ["ww.", "Www", ".wW", "pw."], pal)
# 배 흰 털 몇 가닥
for x in (26, 28, 30):
    P(x, 32, PALE[1]); P(x + 1, 33, OUTLINE)
# 꼬리 끝 흰 털
stamp(1, 40, ["O.", "wO", "Ww", ".W"], pal)
P(4, 43, PALE[2])
# 근육 결: 어깨와 허벅지 구분선
for x, y in ((38, 27), (37, 28), (37, 29), (36, 30)):
    P(x, y, FUR[1])
for x, y in ((19, 27), (20, 28), (21, 29)):
    P(x, y, FUR[1])
# 발톱
for x in (39, 41, 43, 45):
    P(x, 47, FANG_S)
for x in (14, 16, 18, 20):
    P(x, 47, FANG_S)
# 등 갈기에 걸린 나뭇잎 한 장
stamp(27, 18, [".O..", "OlLO", "OLkO", ".OO."], pal)
# 귀 끝 찢긴 홈
P(42, 15, (0, 0, 0, 0)); P(43, 16, OUTLINE)

img.save(os.path.join(OUT, 'fang_wolf_v2_72.png'))
img.resize((W * 8, H * 8), Image.NEAREST).save(os.path.join(OUT, 'fang_wolf_v2_x8.png'))
print('ok')
