# 태양의 대검 원화 v6: v5 의 B(흑일)를 다듬는다. 실행: python gen.py  (팔레트 v1 색만, 빛은 화면 왼쪽 위)
# "B 처럼 멋있는데 묘하게 별로, 더 멋지고 이쁘게"(디렉터). 도트 단위 좌우 대칭, 갈색 대신 남보라, 장식 정리. PROVISIONAL(확정 아님) 후보.
# 좌표: x = 가운데 열에서의 칸 수(음수가 빛 받는 쪽), y = 위에서부터의 칸. 기울기는 게임에서 돌려 쓴다.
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
WHITE = PALETTE['metal'][3]
G0, G1, G2 = PALETTE['gold']
V0, V1, V2 = PALETTE['volcano']
N0, N1, N2 = PALETTE['snow']                  # 남보라 → 연보라
L0, L1, L2 = PALETTE['lake']
C0 = PALETTE['crystal'][0]
ALLOWED = {c for group in PALETTE.values() for c in group}

W, H, CX = 43, 82, 21


def taper(points):
    """(y, 반폭) 을 직선으로 잇고 칸 수로 반올림한다. 계단이 고르게 떨어진다."""
    def at(y):
        if not points[0][0] <= y <= points[-1][0]:
            return None
        for (y0, w0), (y1, w1) in zip(points, points[1:]):
            if y <= y1:
                return int(w0 + (w1 - w0) * (y - y0) / (y1 - y0) + 0.5)
        return None
    return at


BLADE = taper([(25, 5), (30, 7), (36, 5), (58, 7), (64, 7), (77, 0)])


def blade(x, y, body, vein):
    """황금 날끝 + 어두운 두 면 + 가운데 빛줄기. body = (빛 면, 빛 면 능선, 그늘 면, 그늘 면 가장자리)."""
    hw = BLADE(y)
    if hw is None or abs(x) > hw:
        return None
    if abs(x) == hw:
        return WHITE if x < 0 else G1
    if abs(x) == hw - 1:
        return G2 if x < 0 else G0
    lit, lit_high, shade, shade_edge = body
    core, side = vein
    if 28 <= y <= 68:
        if x == 0:
            return WHITE if y in (34, 35, 46, 47, 58, 59) else core
        node = min(abs(y - n) for n in (34.5, 46.5, 58.5))
        if abs(x) == 1 or abs(x) + node <= 2.5:
            return side
    if x < 0:
        return lit_high if x == -2 and 28 <= y <= 68 else lit
    return shade_edge if x >= hw - 2 else shade


def halo(x, y):
    """가드: 가는 원 고리, 상하좌우 긴 살과 대각선 짧은 살. 고리 안은 비어 있다."""
    dx, dy = x, y - 22
    d = math.hypot(dx, dy)
    ax, ay = abs(dx), abs(dy)
    lit = dx + dy <= 0
    for side, length in (((dx, dy), 18), ):
        if ay <= 2 and 9 <= ax <= length and ay <= (length - ax) * 0.28:
            return (WHITE if ay == 0 and lit else G2) if lit else (G1 if dy <= 0 else G0)
    if 9 <= d and abs(ax - ay) <= 1.6 and d <= 14 and abs(ax - ay) <= (14 - d) * 0.5 + 0.3:
        return G2 if lit else G0
    if 7.4 <= d <= 9.9:
        if d >= 9.0:
            return G2 if lit else G0
        return WHITE if dx < 0 and dy < 0 and d < 8.4 else G2 if lit else G1
    return None


def gem(x, y):
    """고리 가운데 둥근 해 보석."""
    d = math.hypot(x, y - 22)
    if d > 5.2:
        return None
    if (x, y) in ((-2, 20), (-1, 20), (-2, 21)):
        return WHITE
    if d > 4.2:
        return V0 if x + (y - 22) > 0 else V1
    return V2 if math.hypot(x + 1, y - 21) <= 2.6 else V1


def spoke(x, y):
    """보석과 고리를 잇는 네 갈래."""
    d = math.hypot(x, y - 22)
    if 4.8 < d < 8 and (x == 0 or y == 22):
        return G1
    return None


def hilt(x, y):
    if 0 <= y <= 7:                              # 마름모 끝장식과 작은 보석
        hw = taper([(0, 0), (3, 3), (5, 2), (7, 1)])(y)
        if hw is not None and abs(x) <= hw:
            if abs(x) <= 1 and 2 <= y <= 4:
                return V2 if x <= 0 else V1
            return G2 if x < 0 else G1 if x == 0 else G0
    if 8 <= y <= 14 and abs(x) <= 1:             # 감은 손잡이
        band = (y + x) % 3 == 0
        return G1 if band and x <= 0 else G0 if band else N0 if x < 0 else INK2
    return None


def shards(x, y):
    """날과 나란히 떠 있는 칼날 조각: 긴 것 하나, 짧은 것 하나씩 좌우 대칭."""
    for inner, top, bottom, widest, belly in ((11, 33, 55, 3, 39), (10, 59, 68, 2, 62)):
        if top <= y <= bottom:
            hw = taper([(top, 1), (belly, widest), (bottom, 0)])(y)
            lean = int((y - top) / 9)            # 아래로 갈수록 날 쪽으로 살짝 모인다.
            ax = abs(x) + lean
            if inner <= ax <= inner + hw:
                if ax == inner:
                    return WHITE if x < 0 else G2
                if ax == inner + hw:
                    return G1 if x < 0 else G0
                return G2 if x < 0 else G1
    return None


def draw(body, vein, embers):
    im = Image.new('RGBA', (W, H))
    p = im.load()
    for y in range(H):
        for px in range(W):
            x = px - CX
            colour = gem(x, y) or halo(x, y) or spoke(x, y) or blade(x, y, body, vein) or hilt(x, y) or shards(x, y)
            if colour is None and y in (15, 16) and abs(x) <= 2:
                colour = G2 if x < 0 else G1
            if colour:
                p[px, y] = colour
    solid = im.copy().load()
    for y in range(H):
        for x in range(W):
            if not solid[x, y][3] and any(0 <= x + i < W and 0 <= y + j < H and solid[x + i, y + j][3]
                                          for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                p[x, y] = INK
    for x, y, colour in embers:                  # 외곽선 없는 불티
        if not p[x, y][3]:
            p[x, y] = colour
    used = {c for _, c in im.getcolors(W * H) if c[3]}
    assert used <= ALLOWED, used - ALLOWED
    return im


VARIANTS = (
    # 밤하늘: 남보라 날에 타오르는 빛줄기.
    ('B1', (N0, N1, INK2, C0), (V2, V1), ((3, 42, V2), (39, 36, V2), (6, 71, V1), (35, 66, V2), (30, 76, V1))),
    # 새벽: 연보라빛 백금 날에 황금 빛줄기(가장 밝고 화사하다).
    ('B2', (WHITE, N2, N1, N0), (V2, G1), ((3, 42, G2), (39, 36, WHITE), (6, 71, G2), (35, 66, WHITE), (30, 76, G2))),
    # 황혼: 짙은 진홍 날에 흰 노랑 빛줄기.
    ('B3', (V0, V1, C0, INK2), (WHITE, V2), ((3, 42, V2), (39, 36, V1), (6, 71, V2), (35, 66, V2), (30, 76, V1))),
)


def preview(images):
    sheet = Image.open(os.path.join(ROOT, 'Assets', '03.Art', 'Resources', 'Player', 'player_default.png')).convert('RGBA')
    body = sheet.crop((0, 0, 66, 66))
    old = Image.open(os.path.join(HERE, '..', 'sun-greatsword-v5', 'WPN_SunGreatsword_Idle_B.png')).convert('RGBA')
    weapons = [old] + images
    out = Image.new('RGBA', (4 * 92, 100), (95, 150, 80, 255))
    for n, im in enumerate(weapons):
        x, ground = 4 + n * 92, 94
        out.alpha_composite(im, (x + (43 - im.width) // 2, ground - 4 - im.height))
        out.alpha_composite(body, (x + 30, ground - 59))
    return out.resize((out.width * 5, out.height * 5), Image.NEAREST)


images = []
for name, body_colours, vein_colours, ember_points in VARIANTS:
    image = draw(body_colours, vein_colours, ember_points)
    image.save(os.path.join(HERE, f'WPN_SunGreatsword_Idle_{name}.png'))
    images.append(image)
    print(name, image.getbbox(), len({c for _, c in image.getcolors(9999) if c[3]}), 'colours')
preview(images).save(os.path.join(HERE, 'preview.png'))
