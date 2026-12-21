# 태양의 대검 원화 후보 v5. 실행: python gen.py
# v4 는 "크기는 괜찮은데 멋이 없어졌다"(디렉터). 크기·직선은 v4 그대로, 갈라진 날·떠 있는 조각·빛나는 심·불티를 더한다. PROVISIONAL(확정 아님) 후보.
import os

HERE = os.path.dirname(os.path.abspath(__file__))
with open(os.path.join(HERE, '..', 'sun-greatsword-v4', 'gen.py'), encoding='utf-8') as handle:
    source = handle.read()
exec(source[:source.index('images = []')])        # 팔레트·면 나눔·손잡이·외곽선은 v4 와 같다.
HERE = os.path.dirname(os.path.abspath(__file__))
W, H = 60, 90
OX, OY = 30 - math.sin(TILT) * 37, 4


def ridge(x, y, top, left, right, ramp):
    """좌우 끝이 직선인 비대칭 날 조각. left/right 는 straight() 로 만든 x(y)."""
    a, b = left(y), right(y)
    if a is None or b is None or not a <= x <= b:
        return None
    edge, lit, high, low, shade = ramp
    middle = (a + b) / 2
    if x - a < 1.3:
        return edge
    if x < middle - 0.6:
        return lit
    if x < middle + 0.5:
        return high
    if b - x < 1.2:
        return low
    return shade


def shard(x, y, points, lit, shade):
    """본체에서 떨어져 뜬 각진 조각. x >= 0 으로 적으면 양쪽에 생긴다."""
    if not mirrored(x, y, points):
        return None
    return lit if x < 0 else shade


def fang(x, y):
    """A 태양아: 둘로 갈라진 날 사이에 해가 떠 있고, 가드가 위로 꺾여 솟는다."""
    colour = None
    outer = straight([(23, 8.5), (30, 9.5), (44, 7.0), (50, 9.5), (76, 0.6)])(y)
    inner = straight([(23, 1.0), (30, 4.2), (46, 4.2), (60, 0.0), (76, 0.0)])(y)
    if outer is not None and inner is not None and inner <= abs(x) <= outer:
        gap = abs(x) - inner
        if gap < 1.1 and y < 60:
            colour = V2 if x < 0 else V1
        elif outer - abs(x) < 1.4:
            colour = M3 if x < 0 else G0
        else:
            colour = G2 if x < 0 else G1
        if y >= 60:
            colour = facets(x, outer, GOLD)
    if mirrored(x, y, [(0, 17), (6, 18), (12, 13), (16, 4), (15.5, 16), (18.5, 20), (12, 24), (5, 25), (0, 25)]):
        colour = G2 if x < 0 and y < 20 else G1 if y < 21.5 else G0
    d = abs(x) + abs(y - 38)
    if d <= 5.2:
        colour = M3 if d <= 1.8 else V2 if d <= 3.4 else V1
    elif abs(x) <= 0.7 and 43 <= y <= 56:
        colour = V2 if y < 50 else V1
    return gem(x, y, 20.5, 4.4) or colour or grip(x, y) or pommel(x, y)


def eclipse_shards(x, y):
    """B 흑일: 검은 날의 균열이 타오르고, 각진 해 고리와 떠 있는 황금 칼날 조각이 감싼다."""
    colour = None
    hw = straight([(23, 5.0), (30, 7.6), (36, 5.6), (58, 7.4), (76, 0.4)])(y)
    if hw is not None and abs(x) <= hw:
        colour = facets(x, hw, DARK)
        if hw - abs(x) < 1.5:
            colour = M3 if x < -hw + 0.8 else G2 if x < 0 else G1
        crack = straight([(26, -0.5), (34, 1.4), (42, -1.4), (51, 1.2), (60, -0.8), (70, 0)])(y)
        if crack is not None and abs(x - crack) <= 1.1:
            colour = V2 if abs(x - crack) <= 0.5 else V1
    # 팔각 해 고리(가운데가 뚫림)
    d = max(abs(x), abs(y - 21), (abs(x) + abs(y - 21)) * 0.72)
    if 6.4 <= d <= 9.4:
        colour = G2 if x + (y - 21) < 0 else G0 if x + (y - 21) > 7 else G1
    for points in ([(8, 19), (17, 21), (8, 23)], [(6, 14.5), (13, 8), (9.5, 16.5)], [(6, 27.5), (13, 34), (9.5, 25.5)]):
        if mirrored(x, y, points):
            colour = G2 if x < 0 else G1
    colour = shard(x, y, [(11, 37), (15.5, 33), (14, 49), (10.5, 56)], G2, G1) or colour
    colour = shard(x, y, [(10, 59), (12.8, 58), (10.2, 68)], G2, G0) or colour
    return gem(x, y, 21, 4.6) or colour or grip(x, y) or pommel(x, y)


def corona(x, y):
    """C 광륜: 백금 날 양옆에 날개처럼 층진 칼날, 가드 뒤로 뻗는 햇살."""
    colour = None
    if mirrored(x, y, [(0, 8), (3, 16), (11, 6), (8, 17), (20, 15), (9, 21), (17, 29), (7, 26), (8, 34), (0, 27)]):
        colour = G2 if x < 0 and y < 22 else G1 if y < 24 else G0
    hw = straight([(22, 6.0), (62, 5.0), (76, 0.3)])(y)
    if hw is not None and abs(x) <= hw:
        colour = facets(x, hw, GOLD)
        if 28 <= y <= 66 and abs(x) <= 1.1:
            colour = M3 if x < 0 else V2
    for points in ([(6.5, 28), (15, 36), (11, 38), (12.5, 51), (8, 42), (6.5, 40)], [(6.5, 45), (10.5, 52), (7.5, 62), (6, 52)]):
        colour = shard(x, y, points, M3, G1) or colour
    return gem(x, y, 21, 5.8) or colour or grip(x, y) or pommel(x, y)


def spark(image, points):
    """외곽선 없는 불티. 좌표는 완성 그림 기준."""
    for x, y, colour in points:
        if 0 <= x < image.width and 0 <= y < image.height and not image.getpixel((x, y))[3]:
            image.putpixel((x, y), colour)


images = []
for letter, shape, embers in (
        ('A', fang, ((3, 40, V2), (2, 47, V1), (33, 33, V2), (32, 56, V1), (6, 66, V2), (27, 70, V2))),
        ('B', eclipse_shards, ((1, 45, V2), (2, 62, V1), (30, 30, V2), (29, 55, V2), (6, 71, V1), (25, 72, V2))),
        ('C', corona, ((3, 46, V2), (33, 40, M3), (6, 60, M3), (30, 63, V2), (9, 70, G2)))):
    image = render(shape)
    spark(image, embers)
    image.save(os.path.join(HERE, f'WPN_SunGreatsword_Idle_{letter}.png'))
    images.append(image)
    print(letter, image.size, len({c for _, c in image.getcolors(9999) if c[3]}), 'colours')
preview(images).save(os.path.join(HERE, 'preview.png'))
