# 태양의 대검(W014, 신화) 원화 후보 v4. 실행: python gen.py  (팔레트 v1 색만, 빛은 화면 좌상단)
# v3 는 "흐물흐물하고 터무니없이 크다"(디렉터). 직선만 쓰고, 채택한 직검(길이 56)과 주인공 키에 맞춘 크기(길이 약 72)로 그린다.
# 좌표: x = 중심에서 좌우(음수가 빛 받는 쪽), y = 손잡이 끝(0)에서 칼끝으로. PROVISIONAL(확정 아님) 후보.
import json
import math
import os

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..'))
RES = os.path.join(ROOT, 'Assets', '03.Art', 'Resources')


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


PALETTE = {}
with open(os.path.join(HERE, '..', 'weapon-palette-v1', 'palette.txt'), encoding='utf-8') as handle:
    for line in handle:
        if line.strip() and not line.startswith('#'):
            name, *colours = line.split()
            PALETTE[name] = [rgb(c) for c in colours]

INK, INK2 = PALETTE['ink']
M0, M1, M2, M3 = PALETTE['metal']
W0, W1, W2 = PALETTE['wood']
G0, G1, G2 = PALETTE['gold']
V0, V1, V2 = PALETTE['volcano']
ALLOWED = {c for group in PALETTE.values() for c in group}

TILT = math.radians(7.0)
W, H = 48, 86
OX, OY = 24 - math.sin(TILT) * 37, 4


def straight(points):
    """(y, 반폭) 점을 직선으로 잇는다. 범위 밖은 None."""
    def at(y):
        if not points[0][0] <= y <= points[-1][0]:
            return None
        for (y0, w0), (y1, w1) in zip(points, points[1:]):
            if y <= y1:
                return w0 + (w1 - w0) * (y - y0) / max(1e-6, y1 - y0)
        return None
    return at


def facets(x, hw, ramp):
    """마름모 단면: 빛 받는 날 → 면 → 능선(빛/그늘) → 면 → 그늘 날."""
    edge, lit, high, low, shade = ramp
    if x <= -hw + 1.5:
        return edge
    if x < -1.0:
        return lit
    if x <= 0.2:
        return high
    if x <= 1.3:
        return low
    if x < hw - 1.4:
        return shade
    return lit


STEEL = (M3, M2, M3, M0, M1)
DARK = (M1, W0, M0, INK, INK2)
GOLD = (M3, G2, M3, G0, G1)


def bar(x, y, x0, x1, y0, y1):
    return x0 <= x <= x1 and y0 <= y <= y1


def poly(x, y, points):
    inside = False
    for (ax, ay), (bx, by) in zip(points, points[1:] + points[:1]):
        if (ay > y) != (by > y) and x < ax + (bx - ax) * (y - ay) / (by - ay):
            inside = not inside
    return inside


def mirrored(x, y, points):
    return poly(abs(x), y, points)


def gem(x, y, cy, r):
    """마름모로 깎은 해 보석."""
    d = abs(x) + abs(y - cy)
    if d > r:
        return None
    if d <= r * 0.35 and x <= 0:
        return M3
    if y - cy <= 0:
        return V2 if x <= 0 else V1
    return V1 if x <= 0 else V0


def grip(x, y):
    if not bar(x, y, -2.0, 2.0, 5, 17):
        return None
    colour = W2 if x < -0.6 else W1 if x < 0.8 else W0
    return W0 if int(y + x * 0.5) % 4 >= 2 and x >= -0.6 else colour


def pommel(x, y):
    if mirrored(x, y, [(0, 0), (4.2, 3.5), (2.2, 6.5), (0, 6.5)]):
        return G2 if x < -0.5 else G1 if x < 1.5 else G0
    return None


def sunblade(x, y):
    """A 태양검: 곧은 강철 날, 뿌리에 황금 덧날, 각진 가드 가운데 해 보석. 직검의 큰 형제."""
    colour = None
    hw = straight([(22, 7.5), (60, 7.0), (74, 0.3)])(y)
    if hw is not None and abs(x) <= hw:
        colour = facets(x, hw, STEEL)
        if 30 <= y <= 56 and -0.8 <= x <= 1.3:
            colour = V2 if x <= 0.2 else V1
    if mirrored(x, y, [(0, 22), (7.6, 22), (7.6, 30), (4, 34), (2.5, 30), (0, 38)]):
        colour = G2 if x < -1 else G1 if x < 4 else G0
    if mirrored(x, y, [(0, 16), (5, 17), (13.5, 14.5), (12, 21), (9, 23), (0, 23)]):
        colour = G2 if y < 19 and x < 3 else G1 if y < 21 else G0
    return gem(x, y, 20.5, 5.2) or colour or grip(x, y) or pommel(x, y)


def eclipse(x, y):
    """B 흑요: 검은 날에 황금 날끝과 붉은 심, 각진 햇살 가드."""
    colour = None
    hw = straight([(21, 6.0), (28, 8.0), (58, 7.6), (73, 0.3)])(y)
    if hw is not None and abs(x) <= hw:
        colour = facets(x, hw, DARK)
        if abs(x) >= hw - 2.0:
            colour = G2 if x < 0 else G1
        if x <= -hw + 0.9:
            colour = M3
        if 27 <= y <= 60 and abs(x) <= 0.9:
            colour = V2 if x <= 0 else V1
    for rays in ([(0, 14), (6, 16), (14, 11), (10, 19), (15, 22), (8, 23), (10, 29), (4, 25), (0, 26)],):
        if mirrored(x, y, rays):
            colour = G2 if x < 0 and y < 20 else G1 if y < 23 and x < 6 else G0
    return gem(x, y, 20.5, 5.6) or colour or grip(x, y) or pommel(x, y)


def noon(x, y):
    """C 정오: 넓은 어깨에서 좁아지는 황금 날, 날 뿌리 양쪽의 홈, 짧고 두꺼운 가드."""
    colour = None
    hw = straight([(22, 8.6), (30, 8.6), (31, 6.0), (35, 6.0), (36, 8.0), (62, 6.4), (74, 0.3)])(y)
    if hw is not None and abs(x) <= hw:
        colour = facets(x, hw, GOLD)
        if 25 <= y <= 58 and abs(x) <= 1.4:
            colour = M3 if x < -0.3 else V2
    if mirrored(x, y, [(0, 17), (10, 17), (12.5, 20), (12.5, 24), (9, 24), (7, 22.5), (0, 23)]):
        colour = M2 if y < 19 else M1 if y < 22 else M0
        if abs(x) >= 9.5:
            colour = G2 if x < 0 else G0
    return gem(x, y, 20, 4.8) or colour or grip(x, y) or pommel(x, y)


def render(shape):
    im = Image.new('RGBA', (W, H))
    p = im.load()
    for py in range(H):
        for px in range(W):
            dx, dy = px + 0.5 - OX, py + 0.5 - OY
            colour = shape(dx * math.cos(TILT) - dy * math.sin(TILT), dx * math.sin(TILT) + dy * math.cos(TILT))
            if colour:
                p[px, py] = colour
    solid = im.copy().load()
    for y in range(H):                        # 두께: 아래·오른쪽으로 밀려 보이는 옆면
        for x in range(W):
            if not solid[x, y][3]:
                continue
            side = W0 if solid[x, y] in (W0, W1, W2) else G0 if solid[x, y] in (G0, G1, G2, V0, V1, V2) else M0
            for i, j in ((1, 0), (1, 1)):
                if x + i < W and y + j < H and not p[x + i, y + j][3]:
                    p[x + i, y + j] = side
    body = im.copy().load()
    for y in range(H):
        for x in range(W):
            if not body[x, y][3] and any(0 <= x + i < W and 0 <= y + j < H and body[x + i, y + j][3]
                                         for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                p[x, y] = INK
    used = {c for _, c in im.getcolors(W * H) if c[3]}
    assert used <= ALLOWED, used - ALLOWED
    return im.crop(im.getbbox())


def current_sword():
    """비교용: 지금 게임에 들어 있는 직검의 남쪽 대기 그림."""
    with open(os.path.join(RES, 'Weapons', 'TravelerSword', 'motion.json'), encoding='utf-8-sig') as handle:
        data = json.load(handle)
    atlas = Image.open(os.path.join(RES, 'Weapons', 'TravelerSword', 'atlas.png')).convert('RGBA')
    clip = next(c for c in data['clips'] if c['name'] == 'Idle' and c['direction'] == 'S')
    r = data['rects'][clip['frames'][0]['weapon']['i']]
    return atlas.crop((r['x'], atlas.height - r['y'] - r['h'], r['x'] + r['w'], atlas.height - r['y']))


def preview(candidates):
    sheet = Image.open(os.path.join(RES, 'Player', 'player_default.png')).convert('RGBA')
    body = sheet.crop((0, 0, 66, 66))
    weapons = [current_sword()] + candidates
    out = Image.new('RGBA', (4 * 90, 100), (95, 150, 80, 255))
    for n, im in enumerate(weapons):
        x, ground = 4 + n * 90, 94
        out.alpha_composite(im, (x + (30 - im.width) // 2 + 4, ground - 4 - im.height))
        out.alpha_composite(body, (x + 24, ground - 59))
    return out.resize((out.width * 5, out.height * 5), Image.NEAREST)


images = []
for letter, shape in zip('ABC', (sunblade, eclipse, noon)):
    image = render(shape)
    image.save(os.path.join(HERE, f'WPN_SunGreatsword_Idle_{letter}.png'))
    images.append(image)
    print(letter, image.size, len({c for _, c in image.getcolors(9999) if c[3]}), 'colours')
preview(images).save(os.path.join(HERE, 'preview.png'))
