"""채택된 외관(시안 함수)을 각도마다 새로 찍는다. 크기·중심은 PROVISIONAL(확정 아님)."""
import math
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import facet as fc          # 시안 모듈이 'from facet import *' 로 이 도구를 받게 먼저 싣는다

sys.path.insert(1, fc.HERE)
sys.path.insert(2, os.path.join(HERE, '..', '..', 'candidates', 'bow-motion-v1'))
import common, crystal, desert2, forest, icefield, lake, mushroom, snow, volcano
import bowart

PAL, INK, INK2, M3 = fc.PAL, fc.INK, fc.INK2, fc.M3
GOLD, WOOD, SNOW, CRYS, METAL = PAL['gold'], PAL['wood'], PAL['snow'], PAL['crystal'], PAL['metal']


def _chain(pts, n):
    P = np.array(pts, float)
    t = np.linspace(0, 1, 200)[:, None]
    C = (1 - t) ** 3 * P[0] + 3 * t * (1 - t) ** 2 * P[1] + 3 * t * t * (1 - t) * P[2] + t ** 3 * P[3]
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(C, axis=0), axis=1))]
    o = fc.new()
    for k in range(n + 1):
        i = min(199, int(np.searchsorted(L, L[-1] * k / n)))
        e = fc.new()
        fc.disc(e, C[i], 3.4 if k % 2 else 2.6, METAL[:3])
        o.alpha_composite(fc.outline(e))
    return o


def _eye(o, ramp=GOLD):
    e = fc.new()
    fc.annulus(e, lake.Z(0), 4, 6, 8, ramp)
    lake.add(o, e)


lake.chain, lake.eye = _chain, _eye


def sickle():
    """사슬쌍낫 한 자루(chain-scythes-v3 B 를 띠로 옮김)."""
    pom, neck = (40, 67), (27, 44)
    nodes = [neck, (26, 27), (38, 15), (56, 12), (73, 20), (85, 40)]
    wid = [4.6, 6.6, 7.0, 5.6, 3.4, .3]
    steel = METAL[:3]
    P = [np.array(p, float) for p in nodes]
    k = fc.new()
    for i in range(1, 4):
        d0, d1 = P[i] - P[i - 1], P[i + 1] - P[i]
        d0, d1 = d0 / np.linalg.norm(d0), d1 / np.linalg.norm(d1)
        o = np.array([d0[1] + d1[1], -d0[0] - d1[0]])
        o /= np.linalg.norm(o)
        fc.spike(k, P[i] + o * wid[i] * .35, P[i] + o * (wid[i] + 11.5 - i * 1.6) + d1 * (9 - i), 6.2 - i * .8, GOLD)

    def paint(s, n, u, left, d, w):
        if left < 4.5:
            return M3 if s < 0 else METAL[2]
        if s > .45 or w < 3.2 and s > 0:
            return fc.tone(*n, GOLD)
        if s < -.2:
            edge = fc.tone(*(-n), steel)
            return M3 if s < -.75 and edge != steel[0] else edge
        return INK if s > .1 else INK2
    b = fc.new()
    fc.band(b, nodes, wid, paint)
    h = fc.new()
    fc.rod(h, pom, neck, 2.8, WOOD, ((.62, .8, GOLD),))
    g = fc.new()
    fc.disc(g, neck, 5.8, GOLD, (2.5, PAL['grass']))
    fc.disc(g, pom, 3.6, GOLD)
    return fc.layers(k, h, b, g)


def moon(pull=0):
    """달빛 장궁. 시위를 당길 수 있다."""
    P = [(-16, 0), (-14, 14), (-7, 27), (5, 37), (18, 43)]
    W = [8.6, 7.8, 6.0, 3.6, .4]

    def paint(k, n, u, left, s, w):
        k, l = -k, fc.light(*(-n))
        if k > .62:
            return SNOW[2] if l > -.3 else SNOW[1]
        if k > -.1:
            return SNOW[1] if l > -.3 else SNOW[0]
        return SNOW[0] if k > -.62 else CRYS[0]
    T = forest.T
    s, b, g, k = fc.new(), fc.new(), fc.new(), fc.new()
    forest.string(s, 15, 41, CRYS[2]) if not pull else [fc.line(s, T(15, q * 41), T(15 + pull, 0), CRYS[2]) for q in (1, -1)]
    forest.limbs(b, P, W, paint)
    for x, y, r in ((-17, 17, 2.1), (-9, -27, 1.8)):
        fc.disc(b, T(x, y), r, (SNOW[0], SNOW[0], SNOW[1]))
    fc.rod(g, T(-16, -8.5), T(-16, 8.5), 7.6, (INK2,) + CRYS[:2], ((0, .18, GOLD), (.82, 1, GOLD)))
    fc.star(k, T(3, 0), 11, 4, 4, math.radians(24), GOLD)
    o = fc.layers(s, b, g, k)
    if pull > 18:
        r = fc.new()
        fc.rod(r, T(15 + pull, 0), T(-24, 0), 1.5, SNOW)
        fc.spike(r, T(-20, 0), T(-36, 0), 5, (CRYS[1], CRYS[2], M3))
        o.alpha_composite(fc.outline(r))
    return o


def prism():
    o = fc.new()
    crystal.pole(o, 48, crystal.BLACK)
    c = np.array(crystal.Y(74))
    for i, k in enumerate((PAL['volcano'], (GOLD[0], PAL['volcano'][2], GOLD[2]), PAL['grass'], PAL['ice'], CRYS)):
        a = math.radians(crystal.Y.deg - 100 + i * 50)
        u = np.array([math.cos(a), math.sin(a)])
        e = fc.new()
        fc.spike(e, c + u * 13, c + u * 28, 5.2, k)
        crystal.add(o, e)
    d, g, e = fc.new(), fc.new(), fc.new()
    fc.annulus(d, c, 13, 15.4, 18, GOLD)
    crystal.add(o, d)
    crystal.gem(g, crystal.Y, 60, 89, 7.6, CRYS, .5)
    crystal.add(o, g)
    fc.rod(e, crystal.Y(49), crystal.Y(56), 4.6, GOLD)
    crystal.add(o, e)
    return o


def scimitar():
    o = fc.new()
    desert2.scim(o, (20, 80), (64, 26), 1, spine=GOLD, spikes=True, K=.84)
    return o


# 이름: (그림 함수, 아이콘에서의 축 각도(화면 반시계), 회전 중심, 크기, 날이 앞서는 쪽: 1 반시계 / -1 시계 / 0 대칭 / 2 왼쪽을 볼 때 뒤집어 위아래를 지킴)
LOOKS = {
    'wand': (common.wandB, 50.6, (50, 46), .66, 0),
    'sickle': (sickle, 119.5, (48, 36), .62, -1),
    'whip': (forest.whipA, 58, (45, 52), .58, 0),
    'moonbow': (moon, 156, (38, 44), .76, 0),
    'chakram': (snow.chakA, 0, (48, 48), .60, 1),
    'hammer': (snow.hamA, 47.8, (48, 48), .86, 0),
    'katana': (icefield.katA, 38, (52, 47), .78, -1),
    'dragonspear': (icefield.spA, 45.3, (52, 45), .86, 2),
    'gauntlet': (volcano.gauC, 45, (52, 44), .46, 2),
    'cannon': (volcano.canA, 37.6, (50, 50), .74, 2),
    'harpoon': (lake.harA, 45.4, (52, 45), .80, 2),
    'anchor': (lake.ancA, -71.8, (46, 50), .84, 0),
    'scimitar': (scimitar, 50.8, (48, 46), .66, -1),
    'glaive': (desert2.glaB, 47.6, (52, 46), .90, -1),
    'rapier': (crystal.rapA, 45, (50, 47), .72, 0),
    'prism': (prism, 47.1, (48, 48), .68, 0),
    'scythe': (mushroom.scyA, 58, (46, 46), 1.12, 1),
    'tome': (mushroom.tomC, 90, (47, 54), .52, 0),
}
STEP = 6
_cache = {}


def image(name, angle, flip=False, pull=0):
    """무기 중심이 판 가운데인 그림."""
    if name == 'bow':
        fc.use(fc.Pose())
        key = ('bow', round(angle / 3) * 3 % 360, round(pull, 1))
        if key not in _cache:
            im = bowart.bow_img(angle, pull).copy()
            if pull > .9:          # 끝까지 당겼을 때만 화살이 걸려 있다
                a, back = math.radians(angle), bowart.nock(pull) * bowart.S
                im.alpha_composite(bowart.arrow_img(angle), (max(0, round(back * math.cos(a))), max(0, round(-back * math.sin(a)))),
                                   (max(0, -round(back * math.cos(a))), max(0, round(back * math.sin(a)))))
            _cache[key] = im
        return _cache[key]
    a = round(angle / STEP) * STEP % 360
    draw, axis, centre, scale, lead = LOOKS[name]
    flip = math.cos(math.radians(a)) < -.01 if lead == 2 else bool(flip) and lead != 0
    key = (name, a, flip, round(pull, 1))
    if key not in _cache:
        fc.use(fc.Pose(centre, axis, a, flip, scale))
        _cache[key] = draw(round(pull, 1) * 20) if name == 'moonbow' else draw()
        fc.use(fc.Pose())
    return _cache[key]


if __name__ == '__main__':
    from PIL import Image
    names = ['bow'] + list(LOOKS)
    s = fc.SIZE
    sheet = Image.new('RGBA', (s * 8, s * len(names)), (58, 66, 58, 255))
    for j, n in enumerate(names):
        for i in range(8):
            im = image(n, i * 45 if i < 7 else 0, i == 7)
            assert all(c in fc.ALLOWED for _, c in im.getcolors(9999) if c[3]), n
            sheet.alpha_composite(im, (i * s, j * s))
    out = sys.argv[1]
    for k in range(3):
        a = k * 7
        sheet.crop((0, a * s, s * 8, min(len(names), a + 7) * s)).save(f'{out}/looks{k}.png')
