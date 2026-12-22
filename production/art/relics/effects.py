"""유물 효과 그림. 좌표 원점은 그 효과가 놓인 땅이고, images[방향][프레임] 과 원점 자리를 함께 돌려준다. PROVISIONAL(확정 아님)."""
import math

from PIL import Image, ImageDraw

import arts
import facet as fc
from arts import C, FLAT, S, _bits, _flower, boom, flying, slashes, still

PAL, INK, INK2, M3 = fc.PAL, fc.INK, fc.INK2, fc.M3
GOLD, SNOW, LAVA, CR, WOOD, METAL, ICE = (PAL[k] for k in ('gold', 'snow', 'volcano', 'crystal', 'wood', 'metal', 'ice'))
BOLT_H = 420


def on_board(scale=1.0, flip=False):
    fc.use(fc.Pose((48, 48), 0, 0, flip, scale, S))


def wave():
    """근접 무기가 날리는 검기: 오른쪽으로 볼록한 각진 초승달."""
    def draw(i):
        k = fc.new()
        rim = [math.radians(a) for a in (-82, -50, -18, 18, 50, 82)]
        out = [(36 + math.cos(a) * 24, 48 + math.sin(a) * 31) for a in rim]
        mid = [(35 + math.cos(a) * 18, 48 + math.sin(a) * 29) for a in rim]
        back = [(33 + math.cos(a) * (8 - i), 48 + math.sin(a) * 27) for a in rim]
        for j in range(5):
            fc.poly(k, [out[j], out[j + 1], mid[j + 1], mid[j]], M3)
            fc.poly(k, [mid[j], mid[j + 1], back[j + 1], back[j]], ICE[2] if j < 3 else ICE[1])
        t = fc.new()
        for y, l in ((30, 16), (42, 26), (56, 22), (66, 12)):
            fc.poly(t, [(40 - l - i * 4, y), (42, y - 1.6), (42, y + 1.6)], ICE[1])
        t.alpha_composite(fc.outline(k, ICE[0]))
        return t
    return flying('Wave', draw, 2, 12)


def meteor():
    """오른쪽 위에서 왼쪽 아래로 떨어지는 별똥별."""
    def draw(d, i, t, im):
        u, v = .5, -.866
        for j, (l, w, col) in enumerate(((92, 13, LAVA[1]), (66, 9, LAVA[2]), (40, 5, M3))):
            l += (i * 7 + j * 5) % 11
            d.polygon([(C + v * w, C - u * w), (C + u * l, C + v * l), (C - v * w, C + u * w)], fill=col)
        on_board()
        k = fc.new()
        fc.star(k, (48, 48), 15, 8, 5, i * .42, GOLD)
        im.alpha_composite(fc.outline(k))
        fc.use(fc.Pose())
    return still('Meteor', draw, 3, 16, loop=True)


def moon():
    """떨어지는 달 조각: 깨진 면과 분화구."""
    def draw(d, i, t, im):
        for j, (dx, w, l) in enumerate(((-38, 12, 96), (0, 20, 140), (36, 13, 104), (-18, 7, 122), (20, 7, 126))):
            l += (i * 9 + j * 13) % 20
            d.polygon([(C + dx - w, C - 10), (C + dx + l * .22, C - l), (C + dx + w, C - 10)], fill=(CR[0], CR[1], CR[0], CR[2], CR[2])[j])
        on_board()
        k = fc.new()
        fc.disc(k, (48, 48), 55, SNOW)
        gone = (0, 0, 0, 0)
        fc.poly(k, [(66, -12), (110, -12), (110, 44), (86, 34), (80, 18), (70, 12)], gone)
        fc.poly(k, [(-12, 66), (0, 60), (8, 74), (24, 88), (22, 110), (-12, 110)], gone)
        fc.poly(k, [(66, -4), (70, 12), (80, 18), (86, 34), (99, 36), (82, 44), (72, 26), (60, 18)], SNOW[0])
        for x, y, r in ((30, 30, 12), (58, 58, 16), (26, 62, 7), (80, 66, 8), (56, 24, 5)):
            fc.disc(k, (x, y), r, (SNOW[2], SNOW[1], SNOW[0]))
            fc.disc(k, (x + 1, y + 2), r * .62, (SNOW[1], SNOW[0], SNOW[0]))
        im.alpha_composite(fc.outline(k))
        fc.use(fc.Pose())
    return still('Moon', draw, 3, 14, loop=True)


def moon_mark():
    """달이 떨어질 자리."""
    def draw(d, i, t, im):
        r = 112
        for q, col, w in ((r, CR[1], 3), (r - 6, CR[0], 2), (r * (.9 - .22 * i), CR[2], 3)):
            d.ellipse((C - q, C - q * FLAT, C + q, C + q * FLAT), outline=col, width=w)
        for j in range(12):
            a = j * math.pi / 6 + i * .13
            _flower(d, C + math.cos(a) * r, C + math.sin(a) * r * FLAT, 6, CR[2], n=4, flat=.6, deep=.4)
    return still('MoonMark', draw, 4, 12, loop=True, ground=True)


def bolt():
    """하늘에서 내리꽂히는 황금 벼락. 땅은 아래에서 40도트."""
    row = []
    for i in range(6):
        im = Image.new('RGBA', (170, BOLT_H))
        d = ImageDraw.Draw(im)
        x, y = 85, BOLT_H - 40
        width = (1.0, 1.35, .95, .6, .3, 0)[i]
        pts = [(x + (((j * 37 + i // 2 * 23) % 9) - 4) * (5 if j else 0), y - j * 48) for j in range(9)]
        if width:
            for w, col in ((15, GOLD[0]), (11, GOLD[1]), (7, GOLD[2]), (3.5, M3)):
                w *= width
                for a, b in zip(pts, pts[1:]):
                    d.polygon([(a[0] - w, a[1]), (b[0] - w * .8, b[1]), (b[0] + w * .8, b[1]), (a[0] + w, a[1])], fill=col)
            if i < 4:
                for j, s in ((2, 1), (4, -1), (6, 1)):
                    a = pts[j]
                    d.polygon([(a[0], a[1] - 5 * width), (a[0] + s * 46, a[1] + 34), (a[0], a[1] + 6 * width)], fill=GOLD[2])
        r = 24 + 7 * i
        d.ellipse((x - r, y - r * FLAT, x + r, y + r * FLAT), outline=GOLD[2] if i < 3 else GOLD[1], width=max(1, 5 - i))
        if i < 4:
            for q, col in ((30, GOLD[1]), (21, GOLD[2]), (11, M3)):
                _flower(d, x, y - 5, q * (1.1, 1.2, .8, .45)[i], col, n=5, ph=i * .4, deep=.4)
        _bits(d, x, y - 8, 46, i / 5, (M3, GOLD[2], GOLD[1]))
        row.append(im)
    return dict(name='Bolt', images=[row], fps=15, loop=False, ground=False, origin=(85, BOLT_H - 40))


def cut_marks():
    """쌓인 칼자국 1~9."""
    spots = ((-9, 4, 40), (8, -6, -35), (0, 10, 10), (-11, -9, -50), (11, 7, 55), (1, -14, 0), (-3, 0, -20), (13, -14, 30), (-13, 14, -10))

    def draw(d, i, t, im):
        for j, (dx, dy, deg) in enumerate(spots[:i + 1]):
            a, l = math.radians(deg), 11 if j < 6 else 14
            u, v = math.cos(a), -math.sin(a)
            x, y = C + dx, C + dy
            for w, col in ((3.2, INK), (2.1, LAVA[1]), (.9, M3 if i > 5 else LAVA[2])):
                e = l + w
                d.polygon([(x - u * e, y - v * e), (x - v * w, y + u * w), (x + u * e, y + v * e), (x + v * w, y - u * w)], fill=col)
    return still('CutMarks', draw, 9, 1)


def soldier():
    """태엽 병정: 걷는 네 칸. 오른쪽을 본다."""
    def draw(d, i, t, im):
        on_board(1.15)
        lift = (0, 1.5, 0, 1.5)[i]
        step = (5, 0, -5, 0)[i]
        key, legs, body, hat, face = (fc.new() for _ in range(5))
        fc.rod(key, (30, 36), (38, 36), 1.4, GOLD)
        turn = (6, 3, -6, -3)[i]
        fc.poly(key, [(27, 36 - turn), (31, 36 - turn * .4), (31, 36 + turn * .4), (27, 36 + turn)], GOLD[2])
        fc.poly(key, [(25, 36 - turn), (28, 36), (25, 36 + turn)], GOLD[1])
        for s, col in ((-1, INK2), (1, METAL[0])):
            x = 46 + s * step
            fc.poly(legs, [(44, 42), (50, 42), (x + 3, 50), (x + 7, 51), (x + 7, 54), (x - 3, 54)], col)
        y = -lift
        fc.disc(body, (47, 35 + y), 11, (LAVA[0], LAVA[1], LAVA[2]))
        fc.poly(body, [(36, 35 + y), (58, 33 + y), (58, 37 + y), (36, 39 + y)], GOLD[1])
        fc.poly(hat, [(40, 25 + y), (54, 25 + y), (53, 12 + y), (41, 12 + y)], METAL[0])
        fc.poly(hat, [(40, 25 + y), (44, 25 + y), (44, 12 + y), (41, 12 + y)], METAL[1])
        fc.poly(hat, [(39, 22 + y), (56, 22 + y), (56, 26 + y), (39, 26 + y)], GOLD[2])
        for x in (50, 55):
            fc.poly(face, [(x, 29 + y), (x + 3, 29 + y), (x + 3, 33 + y), (x, 33 + y)], M3)
        o = fc.new()
        for layer in (key, legs, body, hat):
            o.alpha_composite(fc.outline(layer))
        o.alpha_composite(face)
        fc.star(o, (47, 9 + y), 5 + i % 2, 2, 4, i * .5, (LAVA[1], LAVA[2], M3))
        fc.use(fc.Pose())
        im.alpha_composite(o)
    out = still('Soldier', draw, 4, 10, loop=True)
    out['origin'] = (C, C + 7)
    return out


def shadow_rise():
    """쓰러진 자리에서 솟는 그림자."""
    def draw(d, i, t, im):
        r = 26 + 10 * t
        d.ellipse((C - r, C - r * FLAT, C + r, C + r * FLAT), fill=INK if i < 5 else INK2)
        for j in range(7):
            a = j * 2.4
            x, y = C + math.cos(a) * 20, C + math.sin(a) * 9
            h = (18, 40, 56, 60, 48, 28, 10)[i] * (.6 + .4 * ((j * 3) % 5) / 4)
            for k, col in ((1, CR[0]), (.6, CR[1]), (.28, CR[2])):
                d.polygon([(x - 6 * k, y), (x + ((i + j) % 3 - 1) * 5, y - h * k), (x + 6 * k, y)], fill=col)
    return still('ShadowRise', draw, 7, 14)


def make():
    return [
        wave(), meteor(), boom('MeteorBurst', LAVA, 34, up=8), moon(), moon_mark(),
        boom('MoonBurst', (CR[0], SNOW[1], SNOW[2]), 108, frames=7, fps=13, smoke=(SNOW[0], CR[0]), up=26),
        bolt(), cut_marks(), slashes('CutBurst', LAVA, 62), soldier(), boom('SoldierBurst', LAVA, 62, fps=15),
        shadow_rise(), slashes('ShadowStrike', CR, 30, fps=22),
    ]
