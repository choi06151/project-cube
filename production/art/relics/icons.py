"""유물 12종 아이콘(32x32). 무기 아이콘과 같은 각진 면·왼쪽 위 빛·먹선. PROVISIONAL(확정 아님)."""
import math

import facet as fc

PAL, INK, INK2, M3 = fc.PAL, fc.INK, fc.INK2, fc.M3
METAL, GOLD, SNOW, LAVA, CR, WOOD, LAKE, ICE = (PAL[k] for k in ('metal', 'gold', 'snow', 'volcano', 'crystal', 'wood', 'lake', 'ice'))
STEEL = (METAL[1], METAL[2], METAL[3])
O = (16, 16)


def stack(*ims):
    o = fc.new()
    for im in ims:
        o.alpha_composite(fc.outline(im))
    return o


def trident():
    shaft, prongs, collar = fc.new(), fc.new(), fc.new()
    fc.rod(shaft, (4, 28), (14, 18), 1.6, WOOD)
    for base, tip, w in (((14, 18), (28, 4), 3.4), ((11, 14), (15, 2), 2.6), ((18, 21), (30, 17), 2.6)):
        fc.spike(prongs, base, tip, w, STEEL)
    fc.poly(collar, [(8, 14), (12, 11), (21, 20), (18, 24)], GOLD[1])
    fc.poly(collar, [(8, 14), (12, 11), (16, 15), (12, 18)], GOLD[2])
    return stack(shaft, prongs, collar)


def heart():
    im = fc.new()
    mid = (16, 14)
    rim = [(16, 10), (11, 5), (5, 6), (3, 12), (6, 19), (16, 28), (26, 19), (29, 12), (27, 6), (21, 5)]
    cols = (LAVA[1], LAVA[2], LAVA[2], LAVA[1], LAVA[1], LAVA[0], LAVA[0], LAVA[1], LAVA[1], LAVA[2])
    for a, b, c in zip(rim, rim[1:] + rim[:1], cols):
        fc.poly(im, [mid, a, b], c)
    fc.poly(im, [(7, 9), (10, 7), (12, 10), (9, 13)], M3)
    spring = fc.new()
    for x, y in ((20, 13), (18, 17), (15, 20)):
        fc.line(spring, (x, y), (x + 5, y + 2), INK)
    o = stack(im)
    o.alpha_composite(spring)
    return o


def hawk():
    wing, eye = fc.new(), fc.new()
    for i, (tip, w) in enumerate((((2, 5), 3), ((5, 1), 3), ((11, 1), 3))):
        fc.spike(wing, (14, 13), tip, w, (WOOD[1], WOOD[2], GOLD[2]))
    fc.poly(eye, [(3, 17), (13, 9), (24, 10), (30, 17), (20, 25), (10, 24)], GOLD[1])
    fc.poly(eye, [(3, 17), (13, 9), (24, 10), (17, 15)], GOLD[2])
    fc.poly(eye, [(10, 24), (20, 25), (30, 17), (18, 21)], GOLD[0])
    iris = fc.new()
    fc.disc(iris, (17, 17), 5.2, (LAVA[0], LAVA[1], LAVA[2]))
    fc.poly(iris, [(17, 12.6), (18.8, 17), (17, 21.4), (15.2, 17)], INK)
    fc.poly(iris, [(13.6, 14), (15.4, 13), (15.4, 15), (13.6, 16)], M3)
    return stack(wing, eye, iris)


def ring():
    band, head = fc.new(), fc.new()
    fc.annulus(band, (16, 17), 7, 9.5, 12.5, (ICE[0], ICE[1], ICE[2]))
    fc.poly(band, [(16, 17), (22, -2), (36, 2), (34, 15)], (0, 0, 0, 0))
    fc.poly(head, [(17, 1), (28, 7), (18, 13)], M3)
    fc.poly(head, [(18, 13), (28, 7), (20, 7)], ICE[1])
    gem = fc.new()
    fc.star(gem, (7, 24), 4.4, 2.4, 4, 0, (GOLD[0], GOLD[1], GOLD[2]))
    return stack(band, head, gem)


def belt():
    strap, buckle, gem = fc.new(), fc.new(), fc.new()
    fc.poly(strap, [(0, 12), (32, 10), (32, 21), (0, 23)], WOOD[1])
    fc.poly(strap, [(0, 12), (32, 10), (32, 12.5), (0, 14.5)], WOOD[2])
    fc.poly(strap, [(0, 20), (32, 18), (32, 21), (0, 23)], WOOD[0])
    corners = [(8, 7), (24, 6), (28, 11), (27, 23), (23, 27), (9, 27), (5, 22), (5, 11)]
    cols = (GOLD[2], GOLD[2], GOLD[1], GOLD[0], GOLD[0], GOLD[0], GOLD[1], GOLD[2])
    for a, b, c in zip(corners, corners[1:] + corners[:1], cols):
        fc.poly(buckle, [(16, 17), a, b], c)
    fc.poly(gem, [(16, 10), (22, 16.5), (16, 23), (10, 16.5)], LAVA[1])
    fc.poly(gem, [(16, 10), (16, 16.5), (10, 16.5)], LAVA[2])
    fc.poly(gem, [(16, 23), (16, 16.5), (22, 16.5)], LAVA[0])
    return stack(strap, buckle, gem)


def twins():
    def hood(x, ramp, eyes):
        k = fc.new()
        fc.poly(k, [(x, 3), (x + 7, 10), (x + 8, 28), (x - 8, 28), (x - 7, 10)], ramp[1])
        fc.poly(k, [(x, 3), (x - 7, 10), (x - 8, 28), (x - 3, 28), (x - 2, 12)], ramp[2])
        fc.poly(k, [(x + 4, 12), (x + 7, 10), (x + 8, 28), (x + 3, 28)], ramp[0])
        fc.poly(k, [(x, 9), (x + 4, 13), (x + 3, 19), (x - 3, 19), (x - 4, 13)], INK)
        for s in (-2, 1):
            fc.poly(k, [(x + s, 14), (x + s + 1.6, 14), (x + s + 1.6, 16), (x + s, 16)], eyes)
        return k
    return stack(hood(21, (INK, INK2, CR[0]), CR[2]), hood(11, (METAL[1], METAL[2], M3), GOLD[2]))


def chart():
    page, star, rolls = fc.new(), fc.new(), fc.new()
    fc.poly(page, [(5, 5), (27, 3), (28, 27), (6, 29)], LAKE[0])
    fc.poly(page, [(5, 5), (27, 3), (27.4, 12), (5.4, 15)], LAKE[1])
    for x, y in ((9, 10), (23, 21), (11, 23), (24, 8)):
        fc.poly(page, [(x, y), (x + 1.6, y), (x + 1.6, y + 1.6), (x, y + 1.6)], ICE[2])
    fc.poly(star, [(29, 2), (20, 14), (16, 11)], LAVA[1])
    fc.poly(star, [(27, 4), (19, 14), (17, 12)], LAVA[2])
    fc.star(star, (14, 18), 7.5, 3.3, 5, -math.pi / 2 - .3, GOLD)
    fc.rod(rolls, (3, 5), (28, 2.6), 2, (WOOD[1], WOOD[2], GOLD[2]))
    fc.rod(rolls, (4, 29.4), (29, 27), 2, (WOOD[0], WOOD[1], WOOD[2]))
    return stack(page, star, rolls)


def moon():
    trail, rock = fc.new(), fc.new()
    for a, b in (((15, 12), (28, 1)), ((20, 16), (31, 7)), ((11, 10), (19, 1))):
        fc.spike(trail, a, b, 3, (CR[0], CR[1], CR[2]))
    fc.disc(rock, (13, 19), 10.5, SNOW)
    fc.poly(rock, [(13, 8), (24, 8), (24, 17), (18, 15), (17, 11)], (0, 0, 0, 0))
    for x, y, r in ((9, 17, 2.6), (16, 22, 3), (10, 25, 1.6)):
        fc.disc(rock, (x, y), r, (SNOW[1], SNOW[0], SNOW[0]))
    return stack(trail, rock)


def wrath():
    cloud, bolt = fc.new(), fc.new()
    for x, y, r in ((9, 9, 6), (17, 7, 7), (24, 10, 5.5)):
        fc.disc(cloud, (x, y), r, (INK2, METAL[0], METAL[1]))
    fc.poly(bolt, [(17, 8), (24, 8), (19, 16), (25, 16), (11, 31), (15, 20), (9, 20)], GOLD[2])
    fc.poly(bolt, [(24, 8), (19, 16), (25, 16), (11, 31), (15, 20), (17, 18)], GOLD[1])
    fc.poly(bolt, [(17, 9), (20, 9), (13, 18), (11, 18)], M3)
    return stack(cloud, bolt)


def cuts():
    im, core = fc.new(), fc.new()
    for a, b, w in (((3, 19), (18, 3), 2.6), ((5, 28), (28, 5), 3.4), ((15, 30), (30, 14), 2.6)):
        mid = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2)
        for tip in (a, b):
            fc.spike(im, mid, tip, w, LAVA)
        fc.line(core, (mid[0] - 3, mid[1] + 3), (mid[0] + 3, mid[1] - 3), M3)
    o = stack(im)
    o.alpha_composite(core)
    return o


def legion():
    def ghost(x, y, s, ramp):
        k = fc.new()
        fc.poly(k, [(x, y - 9 * s), (x + 6 * s, y - 4 * s), (x + 6 * s, y + 7 * s), (x + 3 * s, y + 4 * s), (x, y + 8 * s), (x - 3 * s, y + 4 * s), (x - 6 * s, y + 7 * s), (x - 6 * s, y - 4 * s)], ramp[1])
        fc.poly(k, [(x, y - 9 * s), (x - 6 * s, y - 4 * s), (x - 6 * s, y + 7 * s), (x - 3 * s, y + 4 * s), (x - 1, y - 4 * s)], ramp[2])
        for q in (-3.4, 1):
            fc.poly(k, [(x + q * s, y - 3 * s), (x + (q + 2.4) * s, y - 2 * s), (x + (q + 2.4) * s, y), (x + q * s, y - s)], M3)
        return k
    back = (INK, INK2, CR[0])
    return stack(ghost(8, 14, .9, back), ghost(25, 13, .9, back), ghost(16, 19, 1.35, (CR[0], CR[0], CR[1])))


def bomber():
    key, feet, body, face, fuse = (fc.new() for _ in range(5))
    fc.rod(key, (24, 17), (29, 14), 1.2, GOLD)
    fc.annulus(key, (29, 10), 1, 2.4, 4, GOLD)
    fc.poly(feet, [(8, 26), (14, 26), (14, 31), (6, 31)], WOOD[1])
    fc.poly(feet, [(18, 26), (24, 26), (26, 31), (18, 31)], WOOD[2])
    fc.disc(body, (15, 18), 10, (INK2, METAL[0], METAL[1]))
    fc.poly(body, [(7, 12), (11, 9), (12, 12), (8, 15)], M3)
    fc.poly(face, [(9, 17), (13, 17), (13, 21), (9, 21)], LAVA[2])
    fc.poly(face, [(16, 17), (20, 17), (20, 21), (16, 21)], LAVA[2])
    fc.rod(fuse, (14, 8), (17, 4), 1.2, WOOD)
    spark = fc.new()
    fc.star(spark, (18, 3.4), 4, 1.7, 4, .2, (LAVA[1], LAVA[2], M3))
    return stack(key, feet, body, face, fuse, spark)


ALL = dict(C02=heart, C03=trident, C04=hawk, C05=ring, C06=chart, C09=belt, C12=moon, C15=twins, C17=cuts, C24=wrath, C25=bomber, C30=legion)


def draw(name):
    fc.use(fc.Pose(O, 0, 0, False, 1, 32))
    im = ALL[name]()
    fc.use(fc.Pose())
    return im
