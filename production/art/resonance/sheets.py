"""삼면 코어 공명 효과 그림. 좌표 규칙은 ../relics/effects.py 와 같다(41도트 = 월드 1). PROVISIONAL(확정 아님)."""
import math

import arts
import facet as fc
from arts import C, FLAT, S, _bits, _flower, boom, flames, slashes, still

PAL, INK, INK2, M3 = fc.PAL, fc.INK, fc.INK2, fc.M3
GRASS, FOREST, SNOW, ICE, LAVA, LAKE, SAND, CR, SPORE = (
    PAL[k] for k in ('grass', 'forest', 'snow', 'ice', 'volcano', 'lake', 'desert', 'crystal', 'mushroom'))
GOLD, WOOD = PAL['gold'], PAL['wood']


def ring(d, r, col, w=2):
    d.ellipse((C - r, C - r * FLAT, C + r, C + r * FLAT), outline=col, width=w)


def dashes(d, r, col, n, phase, w=3, fill=.5):
    for j in range(n):
        a = (j / n) * 360 + phase
        d.arc((C - r, C - r * FLAT, C + r, C + r * FLAT), a, a + 360 / n * fill, fill=col, width=w)


def gem(d, x, y, r, ramp, edge=INK):
    """위로 선 마름모 결정: 왼쪽이 밝다."""
    d.polygon([(x, y - r * 1.6 - 1.5), (x + r + 1.5, y - r * .4), (x, y + r * .8 + 1.5), (x - r - 1.5, y - r * .4)], fill=edge)
    d.polygon([(x, y - r * 1.6), (x, y + r * .8), (x - r, y - r * .4)], fill=ramp[2])
    d.polygon([(x, y - r * 1.6), (x + r, y - r * .4), (x, y + r * .8)], fill=ramp[0])
    d.polygon([(x, y - r * 1.6), (x + r * .5, y - r * .4), (x, y + r * .8)], fill=ramp[1])


def on_board(scale=1.0, flip=False):
    fc.use(fc.Pose((48, 48), 0, 0, flip, scale, S))


def awaken():
    """공명이 이루어진 순간: 세 조각이 모여 하나로 터진다."""
    ramps = (GOLD, ICE, CR)

    def draw(d, i, t, im):
        if i < 4:
            r = (74, 48, 24, 8)[i]
            for j, ramp in enumerate(ramps):
                a = j * 2 * math.pi / 3 - math.pi / 2 + i * .5
                gem(d, C + math.cos(a) * r, C - 30 + math.sin(a) * r * .7, 11, ramp)
            ring(d, 60 - i * 10, GOLD[1])
        else:
            k = i - 4
            q = (46, 40, 28, 16, 7)[k]
            for s, col in ((1, GOLD[1]), (.7, GOLD[2]), (.4, M3)):
                _flower(d, C, C - 30, q * s, col, n=8, ph=k * .2, deep=.35)
            ring(d, 40 + k * 17, GOLD[2] if k < 2 else GOLD[1], max(1, 5 - k))
            _bits(d, C, C - 30, 62, k / 4, (M3, GOLD[2], ICE[1], CR[1]), n=16)
    return still('Awaken', draw, 9, 12)


def gale():
    """발목을 감고 도는 바람."""
    def draw(d, i, t, im):
        for j, (r, up, col, w) in enumerate(((36, 0, GRASS[1], 3), (28, 12, GRASS[2], 3), (20, 24, M3, 2))):
            a = i * 60 + j * 110
            box = (C - r, C - up - r * FLAT, C + r, C - up + r * FLAT)
            d.arc(box, a, a + 130, fill=col, width=w)
            d.arc(box, a + 190, a + 260, fill=GRASS[1], width=2)
        for j in range(4):
            a = math.radians(i * 60 + j * 90)
            x, y = C + math.cos(a) * 40, C - 8 + math.sin(a) * 18
            d.polygon([(x - 5, y), (x, y - 3), (x + 5, y), (x, y + 3)], fill=GRASS[2 if j % 2 else 1])
    return still('Gale', draw, 6, 16, loop=True)


def whirlwind():
    """서 있는 회오리: 위로 갈수록 넓은 띠."""
    def draw(d, i, t, im):
        ring(d, 60, GRASS[1], 2)
        dashes(d, 60, GRASS[2], 3, i * 40, 3, .4)
        for j in range(8):
            y = C - j * 14
            r = 13 + j * 5.2
            x = C + math.sin(i * math.pi / 3 + j * .8) * (3 + j)
            box = (x - r, y - r * .34, x + r, y + r * .34)
            # 뒤쪽은 가늘게 비치고 앞쪽 띠만 두껍다. 띠마다 끊긴 자리가 돌아 속이 빈 바람으로 읽힌다.
            a = i * 60 + j * 47
            d.arc(box, 190, 350, fill=GRASS[0], width=2)
            d.arc((box[0] - 1, box[1], box[2] + 1, box[3] + 3), 5, 175, fill=INK, width=7)
            d.arc((box[0], box[1], box[2], box[3] + 2), 5, 175, fill=GRASS[1], width=5)
            g = 20 + (a % 110)
            d.arc((box[0], box[1], box[2], box[3] + 1), g, g + 50, fill=GRASS[2], width=4)
            d.arc((box[0], box[1], box[2], box[3]), g + 10, g + 32, fill=M3, width=2)
        for j in range(5):
            a = i * math.pi / 3 + j * 1.26
            h = 18 + j * 20
            x, y = C + math.cos(a) * (28 + j * 6), C - h + math.sin(a) * 9
            d.polygon([(x - 5, y + 1), (x, y - 4), (x + 5, y - 1), (x, y + 3)], fill=GRASS[2])
    return still('Whirlwind', draw, 6, 16, loop=True)


def wolf():
    """덤벼드는 유령 늑대. 오른쪽을 본다."""
    def draw(d, i, t, im):
        on_board(1.5)
        k = fc.new()
        stretch = (0, 4, 7, 4)[i]
        F = FOREST
        # 꼬리와 뒷몸은 불꽃처럼 흩어진다.
        for j, y in enumerate((38, 43, 48)):
            fc.poly(k, [(30, y), (12 - stretch - (i + j) % 3 * 3, y + 1 - j * 2), (32, y + 5)], F[0] if j % 2 else F[1])
        fc.poly(k, [(26, 38), (54, 33), (62, 40), (58, 50), (40, 50), (28, 48)], F[1])
        fc.poly(k, [(26, 38), (54, 33), (60, 38), (40, 41)], F[2])
        fc.poly(k, [(40, 50), (58, 50), (52, 53), (38, 52)], F[0])
        for x, dx, col in ((33, -9 - stretch, F[0]), (38, -5 - stretch, F[1]), (54, 9 + stretch, F[0]), (57, 14 + stretch, F[1])):
            fc.poly(k, [(x - 3, 47), (x + 3, 47), (x + dx + 2, 61), (x + dx - 2, 61)], col)
        fc.poly(k, [(56, 28), (66, 26), (74, 33), (84, 36), (82, 40), (68, 45), (58, 42)], F[1])
        fc.poly(k, [(56, 28), (66, 26), (74, 33), (66, 35)], F[2])
        fc.poly(k, [(66, 45), (80, 42 + i % 2 * 2), (76, 47 + i % 2 * 2), (66, 49)], F[0])
        fc.poly(k, [(57, 30), (58, 16), (64, 27)], F[2])
        fc.poly(k, [(63, 28), (67, 17), (70, 30)], F[1])
        o = fc.outline(k)
        fc.poly(o, [(68, 32), (73, 34), (69, 36)], M3)
        for x in (74, 78):
            fc.poly(o, [(x, 40), (x + 3, 39.5), (x + 1.5, 44)], M3)
        fc.use(fc.Pose())
        im.alpha_composite(o)
    out = still('Wolf', draw, 4, 16, loop=True)
    out['origin'] = (C, C + 20)
    return out


def bite():
    """위아래에서 맞물리는 이빨."""
    def draw(d, i, t, im):
        gap = (26, 10, 0, 3, 8)[i]
        if i < 4:
            for s in (-1, 1):
                for j in range(5):
                    x = C - 24 + j * 12
                    l = 17 - abs(j - 2) * 3
                    y = C - 18 + s * (gap + 3)
                    d.polygon([(x - 6, y + s * l), (x + 6, y + s * l), (x + s, y - s * 4)], fill=INK)
                    d.polygon([(x - 4, y + s * (l - 1.5)), (x + 1, y + s * (l - 1.5)), (x + s, y - s)], fill=M3)
                    d.polygon([(x + 1, y + s * (l - 1.5)), (x + 4, y + s * (l - 1.5)), (x + s, y - s)], fill=FOREST[2])
        if i >= 2:
            _bits(d, C, C - 18, 40, (i - 2) / 2, (M3, FOREST[2], FOREST[1]))
    return still('WolfBite', draw, 5, 16)


def mark():
    """사냥 표식: 머리 위의 발톱 자국."""
    def draw(d, i, t, im):
        y = C + (0, -1, -2, -1)[i]
        for w, col in ((3.4, INK), (1.8, FOREST[2])):
            for dx in (-8, 0, 8):
                d.polygon([(C + dx + 4, y - 11 - w), (C + dx + w, y), (C + dx - 4, y + 11 + w), (C + dx - w, y)], fill=col)
    return still('HuntMark', draw, 4, 8, loop=True)


def frost_aura(name, r):
    """주인공을 둘러싼 서릿발."""
    def draw(d, i, t, im):
        ring(d, r, ICE[1], 2)
        dashes(d, r - 6, SNOW[2], 9, i * 7, 2, .35)
        n = 16 if r > 100 else 10
        for j in range(n):
            a = j * 2 * math.pi / n + .1
            h = (6, 9, 7)[j % 3] * (1.0, 1.15, 1.25, 1.15)[(i + j) % 4]
            gem(d, C + math.cos(a) * r, C + math.sin(a) * r * FLAT, h * .62, ICE)
        for j in range(n):
            a, q = j * 2.4, r * (.25 + .6 * ((j * 5) % n) / n)
            x, y = C + math.cos(a) * q, C + math.sin(a) * q * FLAT - ((i * 3 + j * 5) % 12)
            _flower(d, x, y, 3.4, SNOW[2] if j % 2 else ICE[2], n=4, deep=.35)
    return still(name, draw, 4, 6, loop=True, ground=True)


def frost_burst():
    """언 적이 깨지며 사방으로 솟는 얼음 가시."""
    def draw(d, i, t, im):
        grow = (.45, .85, 1.0, 1.0, .85, .55, .25)[i]
        ring(d, 98 * min(1, .35 + i * .22), ICE[2] if i < 3 else ICE[1], max(1, 4 - i // 2))
        spots = [(a * math.pi / 5 + .2, r) for r, n in ((34, 10), (72, 10)) for a in range(n)]
        for a, r in sorted(spots, key=lambda s: math.sin(s[0]) * s[1]):
            x, y = C + math.cos(a) * r * min(1, .5 + i * .25), C + math.sin(a) * r * FLAT * min(1, .5 + i * .25)
            h = (34 if r < 50 else 25) * grow
            lean = math.cos(a) * 13 * grow
            w = 7 * min(1, grow + .2)
            d.polygon([(x - w - 1.5, y + 1.5), (x + lean, y - h - 2), (x + w + 1.5, y + 1.5)], fill=INK)
            d.polygon([(x - w, y), (x + lean, y - h), (x - w * .1, y)], fill=ICE[2])
            d.polygon([(x - w * .1, y), (x + lean, y - h), (x + w, y)], fill=ICE[1] if a < 3.2 else ICE[0])
        if i < 3:
            for s, col in ((1, ICE[1]), (.62, M3)):
                _flower(d, C, C - 16, (34, 28, 14)[i] * s, col, n=6, deep=.3, ph=i * .3)
        _bits(d, C, C - 20, 88, t, (M3, ICE[2], SNOW[1]), n=16, up=16)
    return still('FrostBurst', draw, 7, 15)


def lava_bomb():
    """비스듬히 떨어지는 용암 덩이."""
    def draw(d, i, t, im):
        for l, w, col in ((66, 12, LAVA[0]), (50, 9, LAVA[1]), (30, 5, LAVA[2])):
            l += (i * 7) % 9
            d.polygon([(C - w, C - 5), (C + l * .28, C - l), (C + w, C - 5)], fill=col)
        _flower(d, C, C - 3, 15.5, INK, n=6, ph=i * .5, deep=.86)
        _flower(d, C, C - 3, 13.5, LAVA[0], n=6, ph=i * .5, deep=.86)
        _flower(d, C - 3, C - 6, 8, LAVA[1], n=5, ph=i * .5, deep=.8)
        _flower(d, C - 4, C - 7, 4, LAVA[2], n=4, ph=i * .5, deep=.6)
    return still('LavaBomb', draw, 3, 14, loop=True)


def rain_cloud():
    """머리 위의 비구름. 원점은 구름 가운데다."""
    def draw(d, i, t, im):
        puffs = ((-32, 3, 15), (-15, -6, 20), (8, -9, 22), (29, 1, 16), (0, 6, 17))
        for grow, dy, ramp in ((2.5, 0, INK), (0, 0, LAKE[0]), (-3.5, -3, SNOW[0]), (-9, -7, SNOW[1])):
            for j, (x, y, r) in enumerate(puffs):
                q = r + grow + (1 if (i + j) % 3 == 0 else 0)
                if q > 3:
                    _flower(d, C + x, C + y + dy, q, ramp, n=6, ph=j * .4, deep=.88, flat=.78)
    return still('RainCloud', draw, 3, 5, loop=True)


def rain(name, r):
    """구름 아래 비가 닿는 자리: 고리와 떨어지는 빗줄기, 튀는 물."""
    def draw(d, i, t, im):
        ring(d, r, LAKE[1], 2)
        dashes(d, r, LAKE[2], 8, i * 9, 2, .3)
        n = 26 if r > 100 else 12
        for j in range(n):
            a, q = j * 2.4, r * math.sqrt((j + .5) / n) * .95
            x, y = C + math.cos(a) * q, C + math.sin(a) * q * FLAT
            k = (i + j * 3) % 6
            if k < 4:
                h = (4 - k) * 11
                d.line((x + h * .16, y - h - 11, x, y - h), fill=LAKE[2] if j % 3 else ICE[2], width=2)
            else:
                e = 3 + (k - 4) * 3
                d.arc((x - e, y - e * FLAT, x + e, y + e * FLAT), 0, 360, fill=ICE[2] if k == 4 else LAKE[2], width=1)
    return still(name, draw, 6, 14, loop=True, ground=True)


def ripple():
    """발밑에서 퍼지는 물파동. 0.45초에 다 퍼진다."""
    def draw(d, i, t, im):
        r = 139 * (i + 1) / 7
        for q, col, w in ((r, LAKE[0], 8), (r - 1, LAKE[1], 6), (r - 2, LAKE[2], 3), (r - 14, LAKE[1], 2)):
            if q > 4:
                ring(d, q, col, w if i < 5 else max(1, w // 2))
        n = 18
        for j in range(n):
            a = j * 2 * math.pi / n + i * .1
            x, y = C + math.cos(a) * r, C + math.sin(a) * r * FLAT
            h = (8, 12, 15, 14, 11, 7, 4)[i] * (1 if j % 2 else .65)
            d.polygon([(x - 5, y + 1), (x + math.cos(a) * 5, y - h), (x + 5, y + 1)], fill=LAKE[2] if j % 3 else M3)
    return still('Ripple', draw, 7, 15.5, ground=True)


def sand_guard():
    """모래 병사: 두건과 창. 오른쪽을 보며 걷는다."""
    def draw(d, i, t, im):
        on_board(1.2)
        lift = (0, 1.5, 0, 1.5)[i]
        step = (4, 0, -4, 0)[i]
        spear, legs, body, head = (fc.new() for _ in range(4))
        y = -lift
        fc.rod(spear, (60, 56 + y), (60, 14 + y), 1.3, WOOD)
        fc.spike(spear, (60, 16 + y), (60, 2 + y), 4, GOLD)
        for s, col in ((-1, SAND[0]), (1, GOLD[0])):
            x = 47 + s * step
            fc.poly(legs, [(43, 50), (51, 50), (x + 4, 62), (x - 3, 62)], col)
        fc.poly(body, [(38, 33 + y), (56, 33 + y), (54, 52 + y), (40, 52 + y)], GOLD[1])
        fc.poly(body, [(38, 33 + y), (44, 33 + y), (43, 52 + y), (40, 52 + y)], GOLD[2])
        fc.poly(body, [(51, 33 + y), (56, 33 + y), (54, 52 + y), (50, 52 + y)], GOLD[0])
        fc.poly(body, [(43, 42 + y), (54, 42 + y), (53, 55 + y), (45, 55 + y)], SAND[1])
        fc.poly(body, [(52, 36 + y), (62, 38 + y), (61, 42 + y), (52, 41 + y)], GOLD[1])
        fc.poly(head, [(36, 38 + y), (39, 15 + y), (48, 11 + y), (56, 15 + y), (58, 38 + y), (52, 34 + y), (42, 34 + y)], SAND[1])
        fc.poly(head, [(36, 38 + y), (39, 15 + y), (45, 12 + y), (43, 34 + y)], SAND[2])
        fc.poly(head, [(38, 28 + y), (42, 28 + y), (42, 31 + y), (37, 31 + y)], GOLD[2])
        fc.poly(head, [(46, 18 + y), (57, 18 + y), (57, 30 + y), (48, 31 + y)], INK2)
        o = fc.new()
        for layer in (spear, legs, body, head):
            o.alpha_composite(fc.outline(layer))
        for x in (50, 54):
            fc.poly(o, [(x, 22 + y), (x + 2.4, 22 + y), (x + 2.4, 26 + y), (x, 26 + y)], SAND[2])
        fc.use(fc.Pose())
        im.alpha_composite(o)
    out = still('SandGuard', draw, 4, 9, loop=True)
    out['origin'] = (C, C + 17)
    return out


def star_node():
    """허공에 박힌 별."""
    def draw(d, i, t, im):
        ring(d, 15 + i % 2 * 2, CR[1], 2)
        y = C - 20
        q = (15, 17, 18, 17)[i]
        for s, col in ((1.18, INK), (1, CR[1]), (.7, CR[2]), (.36, M3)):
            _flower(d, C, y, q * s, col, n=4, deep=.34)
    return still('StarNode', draw, 4, 8, loop=True)


def beam():
    """별과 별을 잇는 광선 한 토막(길이 24도트, 오른쪽으로 잇는다)."""
    def draw(d, i, t, im):
        w = (5, 6, 5, 4)[i]
        for q, col in ((w + 1.5, CR[0]), (w, CR[1]), (w * .55, CR[2]), (w * .22, M3)):
            d.rectangle((C, C - q, C + 23, C + q), fill=col)
        x = C + (i * 6) % 24
        d.polygon([(x - 4, C), (x, C - w - 3), (x + 4, C), (x, C + w + 3)], fill=M3)
    return still('Beam', draw, 4, 16, loop=True)


def mycelium():
    """발자국마다 번지는 균사와 작은 버섯."""
    def draw(d, i, t, im):
        r = (16, 28, 37, 37)[i]
        _flower(d, C, C, r + 2, INK2, n=8, flat=FLAT, deep=.76)
        _flower(d, C, C, r, SPORE[0], n=8, flat=FLAT, deep=.74)
        for j in range(6):
            a = j * math.pi / 3 + .3
            d.line((C, C, C + math.cos(a) * r * .8, C + math.sin(a) * r * .8 * FLAT), fill=SPORE[1], width=2)
        for j, (x, y, s) in enumerate(((-17, 2, 5), (6, -6, 7), (17, 7, 5))[:max(0, i)]):
            x, y = C + x, C + y
            d.rectangle((x - 1.5, y - s, x + 1.5, y), fill=M3)
            d.polygon([(x - s - 1, y - s + 1), (x, y - s * 2.2 - 1), (x + s + 1, y - s + 1)], fill=INK)
            d.polygon([(x - s, y - s), (x, y - s * 2.2), (x + s, y - s)], fill=SPORE[1])
            d.polygon([(x - s, y - s), (x, y - s * 2.2), (x, y - s)], fill=SPORE[2])
    return still('Mycelium', draw, 4, 10, ground=True)


def cocoon():
    """주인공을 감싼 포자 고치. 부화하기 직전에 부푼다."""
    def draw(d, i, t, im):
        k = (0, 1, 0, 2, 1, 4)[i]
        w, h = 25 + k, 33 + k
        y = C - 28
        d.ellipse((C - w - 4, C - 9, C + w + 4, C + 9), fill=INK2)
        for g, col in ((2, INK), (0, SPORE[0])):
            _flower(d, C, y, h + g, col, n=9, deep=.93)
        _flower(d, C - 4, y - 4, h - 7, SPORE[1], n=7, deep=.9)
        _flower(d, C - 9, y - 11, h - 20, SPORE[2], n=5, deep=.86)
        for j in range(5):
            x = C - 18 + j * 9
            d.line((x, y + h * .72, C + (x - C) * .4, y - h * .7), fill=SPORE[0], width=2)
        if i > 2:
            pts = [(C - 14, y - 9), (C - 5, y - 2), (C + 3, y - 12), (C + 14, y - 3)]
            d.line(pts, fill=M3, width=3 if i == 5 else 2)
    return still('Cocoon', draw, 6, 3.75)


def overload():
    """세 원소가 한 점에서 겹쳐 터진다."""
    ramps = (LAVA, ICE, SPORE)

    def draw(d, i, t, im):
        y = C - 18
        if i:
            ring(d, 90 * min(1, .35 + .2 * i), M3 if i < 3 else CR[1], max(1, 5 - i))
        if i < 5:
            for j, ramp in enumerate(ramps):
                a = j * 2 * math.pi / 3 + i * .45 - .5
                p = (4, 22, 36, 44, 50)[i]
                q = (26, 36, 34, 24, 13)[i]
                x, v = C + math.cos(a) * p, y + math.sin(a) * p * .7
                for s, col in ((1.08, INK), (1, ramp[0]), (.78, ramp[1]), (.46, ramp[2])):
                    _flower(d, x, v, q * s, col, n=7, ph=i * .3 + j, deep=.62)
            for s, col in ((1, CR[2]), (.6, M3)):
                _flower(d, C, y, (34, 30, 20, 11, 5)[i] * s, col, n=6, ph=i * .3, deep=.3)
        _bits(d, C, y, 84, t, (M3, LAVA[2], ICE[1], SPORE[1], CR[1]), n=20, up=14)
    return still('Overload', draw, 7, 15)


def make():
    fire = flames('FirePatch', 49)
    return [
        awaken(), gale(), whirlwind(), wolf(), bite(), mark(),
        frost_aura('FrostAura', 131), frost_aura('FrostAuraSmall', 82), frost_burst(),
        slashes('IceSlash', ICE, 62), lava_bomb(), boom('LavaBurst', LAVA, 53, up=12), fire,
        rain_cloud(), rain('Rain', 144), rain('RainSmall', 82), ripple(),
        sand_guard(), slashes('SandStrike', SAND, 30, fps=22), star_node(), beam(),
        mycelium(), cocoon(), boom('SporeBurst', SPORE, 118, fps=13, smoke=(SPORE[0], FOREST[0]), up=26), overload(),
    ]
