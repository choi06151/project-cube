# 태양의 대검 원화 v7: 디렉터가 고른 방향(v5 의 B 흑일)을 그대로 두고 덧붙인다. 실행: python gen.py  PROVISIONAL(확정 아님) 후보.
import math
import os

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
V5 = os.path.join(HERE, '..', 'sun-greatsword-v5')
with open(os.path.join(V5, 'gen.py'), encoding='utf-8') as handle:
    source = handle.read()
namespace = {'__file__': os.path.join(V5, 'gen.py')}
exec(source[:source.rindex('\nimages = []')], namespace)
g = namespace
base = g['eclipse_shards']
mirrored, straight, facets = g['mirrored'], g['straight'], g['facets']
V0, V1, V2, G0, G1, G2, M3, INK = (g[n] for n in ('V0', 'V1', 'V2', 'G0', 'G1', 'G2', 'M3', 'INK'))

CRACK = straight([(26, -0.5), (34, 1.4), (42, -1.4), (51, 1.2), (60, -0.8), (70, 0)])
BLADE = straight([(23, 5.0), (30, 7.6), (36, 5.6), (58, 7.4), (76, 0.4)])
BRANCHES = (((1.4, 34), (4.6, 31)), ((-1.4, 42), (-4.8, 39)), ((1.2, 51), (5.0, 47.5)), ((-0.8, 60), (-4.2, 57)))


def near(x, y, a, b, width):
    (ax, ay), (bx, by) = a, b
    t = max(0.0, min(1.0, ((x - ax) * (bx - ax) + (y - ay) * (by - ay)) / ((bx - ax) ** 2 + (by - ay) ** 2)))
    return math.hypot(x - ax - (bx - ax) * t, y - ay - (by - ay) * t) <= width


def molten(x, y):
    """1단계: 균열에 흰 심과 잔가지, 날 끝 흰 섬광."""
    hw = BLADE(y)
    if hw is not None and abs(x) <= hw - 1.6 and y >= 27:
        crack = CRACK(y)
        if crack is not None:
            if abs(x - crack) <= 0.6 and any(abs(y - n) <= 2.2 for n in (34, 42, 51, 60)):
                return M3
            if abs(x - crack) <= 1.6:
                return V2 if abs(x - crack) <= 0.9 else V1
        if any(near(x, y, a, b, 0.65) for a, b in BRANCHES):
            return V1
    if hw is not None and abs(x) <= hw and y >= 68 and x <= 0.5:
        return M3 if y >= 71 else G2
    return None


def rays(x, y):
    """2단계: 고리 뒤로 긴 햇살 네 갈래(좌우·위 대각)."""
    for points in ([(8, 20), (22, 21), (8, 23)], [(5, 16), (15, 3), (9, 18)]):
        if mirrored(x, y, points):
            return G2 if x < 0 else G0
    return None


def extra_shards(x, y):
    """2단계: 바깥쪽 작은 칼날 조각."""
    for points in ([(17, 29), (20, 26), (17.6, 41)], [(14, 62), (16.4, 60), (13.4, 70)]):
        if mirrored(x, y, points):
            return G2 if x < 0 else G1
    return None


def flames(x, y):
    """3단계: 날 가장자리에서 위로 벗겨져 오르는 불꽃."""
    for points in ([(6, 40), (12.5, 31), (10, 40), (7, 47)], [(6.5, 54), (10, 45), (10.5, 55), (6.5, 62)],
                   [(4.5, 66), (9.5, 57), (8, 66), (3, 72)]):
        if mirrored(x, y, points):
            inner = mirrored(x, y, [((px * 0.8 + 1.4), py + 2) for px, py in points])
            return V2 if inner else V1 if x < 0 else V0
    return None


def level1(x, y):
    colour = base(x, y)
    hot = molten(x, y)
    # 보석·고리를 덮지 않도록 날 구간에서만 바꾼다.
    return hot if hot and colour and y >= 30 else colour


def level2(x, y):
    return level1(x, y) or extra_shards(x, y) or rays(x, y)


def level3(x, y):
    return level2(x, y) or flames(x, y)


W, H = 62, 92
g['W'], g['H'] = W, H
g['OX'], g['OY'] = W // 2 - math.sin(g['TILT']) * 37, 5

BASE_EMBERS = ((1, 45, V2), (2, 62, V1), (30, 30, V2), (29, 55, V2), (6, 71, V1), (25, 72, V2))
MORE_EMBERS = ((10, 79, V1), (52, 14, V2), (8, 30, G2), (48, 70, V2), (14, 86, V2), (50, 46, V1), (3, 20, V2))

images = []
for name, shape, embers in (('B1', level1, BASE_EMBERS), ('B2', level2, BASE_EMBERS + MORE_EMBERS),
                            ('B3', level3, BASE_EMBERS + MORE_EMBERS)):
    image = g['render'](shape)
    g['spark'](image, embers)
    image.save(os.path.join(HERE, f'WPN_SunGreatsword_Idle_{name}.png'))
    images.append(image)
    print(name, image.size, len({c for _, c in image.getcolors(9999) if c[3]}), 'colours')

sheet = Image.open(os.path.join(g['RES'], 'Player', 'player_default.png')).convert('RGBA')
body = sheet.crop((0, 0, 66, 66))
old = Image.open(os.path.join(V5, 'WPN_SunGreatsword_Idle_B.png')).convert('RGBA')
out = Image.new('RGBA', (4 * 96, 104), (95, 150, 80, 255))
for n, im in enumerate([old] + images):
    x, ground = 4 + n * 96, 98
    out.alpha_composite(im, (x + (48 - im.width) // 2, ground - 4 - im.height))
    out.alpha_composite(body, (x + 36, ground - 59))
out.resize((out.width * 5, out.height * 5), Image.NEAREST).save(os.path.join(HERE, 'preview.png'))
