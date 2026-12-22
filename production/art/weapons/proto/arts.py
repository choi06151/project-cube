"""쏘거나 깔아 두는 것의 그림. images[방향][프레임], 가운데가 그 자리다. PROVISIONAL(확정 아님)."""
import math

import numpy as np
from PIL import Image, ImageDraw

import facet as fc
import looks

PAL, INK, INK2, M3 = fc.PAL, fc.INK, fc.INK2, fc.M3
S = 320
C = S // 2
FLAT = .5        # 바닥에 누운 원의 세로 비율


def art(name, images, fps=14, loop=True, ground=False):
    return dict(name=name, images=images, fps=fps, loop=loop, ground=ground)


def blank():
    im = Image.new('RGBA', (S, S))
    return im, ImageDraw.Draw(im)


def flying(name, draw, frames=1, fps=14, scale=1.0, turning=True):
    """draw(i) 는 오른쪽으로 날아가는 그림을 아이콘 좌표(가운데 48,48)로 그려 먹선까지 두른 판을 돌려준다."""
    out = []
    for k in range(8 if turning else 1):
        row = []
        for i in range(frames):
            fc.use(fc.Pose((48, 48), 0, k * 45, 90 < k * 45 < 270, scale))
            row.append(draw(i))
        out.append(row)
    fc.use(fc.Pose())
    return art(name, out, fps)


def still(name, draw, frames, fps=14, loop=False, ground=False):
    row = []
    for i in range(frames):
        im, d = blank()
        r = draw(d, i, i / max(1, frames - 1), im)
        row.append(r or im)
    return art(name, [row], fps, loop, ground)


# ---------- 날아가는 것 ----------
def arrow(length, head, feather, half=3.6, wood=PAL['wood']):
    def draw(i):
        a, b = 48 - length * .62, 48 + length * .38
        t, k = fc.new(), fc.new()
        fc.poly(t, [(a - 26, 48), (a + 8, 46.6), (a + 8, 49.4)], feather[1])          # 뒤에 끌리는 바람
        fc.rod(k, (a, 48), (b - 5, 48), 1.3, wood)
        fc.spike(k, (b - 9, 48), (b + 5, 48), half, head)
        for s in (1, -1):
            fc.poly(k, [(a + 7, 48), (a + 3, 48 + s * 5), (a - 4, 48 + s * 5), (a - 1, 48)], feather[2] if s < 0 else feather[1])
        t.alpha_composite(fc.outline(k))
        return t
    return draw


def star(ramp, r=7):
    def draw(i):
        t, k = fc.new(), fc.new()
        for n, (l, h) in enumerate(((26, 3.4), (15, 2.4))):
            fc.poly(t, [(48 - l - i * 2, 48), (48, 48 - h), (48, 48 + h)], ramp[1 + n])
        fc.star(k, (48, 48), r, r * .45, 5, i * math.radians(24), (ramp[1], ramp[2], M3))
        t.alpha_composite(fc.outline(k))
        return t
    return draw


def shard(ramp, l=13, h=3.6, tail=22):
    def draw(i):
        t, k = fc.new(), fc.new()
        fc.poly(t, [(48 - tail - i * 4, 48), (48, 48 - h * .6), (48, 48 + h * .6)], ramp[1])
        for tip in (48 + l, 48 - l * .7):
            fc.spike(k, (48, 48), (tip, 48), h, (ramp[1], ramp[2], M3))
        t.alpha_composite(fc.outline(k))
        return t
    return draw


def fireball(r=8):
    LAVA = PAL['volcano']

    def draw(i):
        t, k = fc.new(), fc.new()
        for s, l, col in ((-1, 26, LAVA[1]), (1, 24, LAVA[1]), (0, 34, LAVA[2])):
            fc.spike(t, (46, 48 + s * r * .45), (46 - l - (i * 5 % 9), 48 + s * r * .8 + (i % 2) * 2 - 1), r * .55, (LAVA[0], col, col))
        fc.disc(k, (48, 48), r, (INK, INK2, PAL['metal'][0]), (r * .5, (LAVA[1], LAVA[2], M3)))
        o = fc.outline(t)
        o.alpha_composite(fc.outline(k))
        return o
    return draw


def spore(ramp, r=5):
    def draw(i):
        k, t = fc.new(), fc.new()
        fc.disc(k, (48, 48), r + (i % 2) * .8, ramp)
        for j in range(2):
            fc.disc(t, (48 - 9 - j * 7, 48 + (3 if (i + j) % 2 else -3)), 2.2 - j * .7, ramp)
        o = fc.outline(t)
        o.alpha_composite(fc.outline(k))
        return o
    return draw


def spinning(name, look, frames=4, span=60, fps=20):
    return art(name, [[looks.image(look, -i * span / frames) for i in range(frames)]], fps)


def sawblade(name):
    """제자리에서 도는 차크람과 눈보라 톱니."""
    ICE = PAL['ice']

    def draw(d, i, t, im):
        for k in range(3):
            q = i * 30 + k * 120
            for r, col, wd in ((54, ICE[1], 6), (50, ICE[2], 3), (40, ICE[1], 2)):
                d.arc((C - r, C - r * .62, C + r, C + r * .62), q + (54 - r) * 2, q + 80, fill=col, width=wd)
        im.alpha_composite(looks.image('chakram', -i * 15), (C - fc.SIZE // 2, C - fc.SIZE // 2))
    return still(name, draw, 4, 20, loop=True)


def harpoon():
    out = []
    for k in range(8):
        im = looks.image('harpoon', k * 45).copy()
        a = math.radians(k * 45)
        rope = Image.new('RGBA', im.size)
        d = ImageDraw.Draw(rope)
        for col, w in ((INK, 4), (PAL['gold'][2], 2)):
            h = fc.SIZE / 2
            d.line([(h - math.cos(a) * r, h + math.sin(a) * r + 3 * math.sin(r / 9)) for r in range(34, 86, 3)], fill=col, width=w)
        rope.alpha_composite(im)
        out.append([rope])
    return art('Harpoon', out, 10)


# ---------- 자리에서 피어나는 것 ----------
def _flower(d, x, y, r, col, n=9, ph=0.0, flat=1.0, deep=.7):
    d.polygon([(x + r * (1 if i % 2 else deep) * math.cos(i * math.pi / n + ph), y + r * flat * (1 if i % 2 else deep) * math.sin(i * math.pi / n + ph))
               for i in range(2 * n)], fill=col)


def _bits(d, x, y, r, t, cols, n=12, seed=0, up=0):
    for i in range(n):
        a = i * 2.4 + seed
        q = r * (.55 + .2 * (i % 3)) * (.5 + t * .9)
        s = 4.6 * (1 - t) * (1 if i % 2 else .7)
        if s > .8:
            px, py = x + math.cos(a) * q, y + math.sin(a) * q * .7 - up * t + 26 * t * t
            u, v = math.cos(a) * s, math.sin(a) * s
            d.polygon([(px + u * 1.7, py + v * 1.7), (px - v, py + u), (px - u, py - v), (px + v, py - u)], fill=cols[i % len(cols)])


def boom(name, ramp, r, frames=7, fps=18, smoke=(INK2, PAL['metal'][0]), up=12):
    """폭발: 흰 심 → 색 덩어리 → 갈라지는 연기, 바닥에 퍼지는 고리."""
    def draw(d, i, t, im):
        x, y = C, C - up
        q = r * (.55, .95, 1.05, 1.0, .9, .75, .55)[min(i, 6)]
        w = r * (.5 + .6 * t)
        if i:
            d.ellipse((C - w, C - w * FLAT, C + w, C + w * FLAT), outline=ramp[2] if i < 3 else ramp[1], width=max(1, 4 - i // 2))
        if i < 3:
            for k, col in enumerate((ramp[0], ramp[1], ramp[2], M3)):
                _flower(d, x, y, q * (1 - k * (.2 if i else .12)), col, ph=i * .2, flat=.85)
        else:
            for j in range(6):
                a = j * math.pi / 3 + .4
                p = q * (.35 + .45 * t)
                s = r * .34 * (1.25 - t)
                _flower(d, x + math.cos(a) * p, y + math.sin(a) * p * .7 - 10 * t, s, ramp[1] if i == 3 else smoke[j % 2], n=5, deep=.82)
        _bits(d, x, y, r * 1.1, t, (M3, ramp[2], ramp[1]), up=20)
    return still(name, draw, frames, fps)


def flash(name, ramp, r, frames=5, fps=18):
    """작은 섬광: 네 갈래 별과 조각."""
    def draw(d, i, t, im):
        q = r * (1.1, 1.0, .7, .4, .2)[min(i, 4)]
        for k, col in ((1, ramp[1]), (.66, ramp[2]), (.36, M3)):
            _flower(d, C, C - 14, q * k, col, n=4, ph=i * .25, deep=.28)
        _bits(d, C, C - 14, r, t, (ramp[2], ramp[1]), n=7)
    return still(name, draw, frames, fps)


def slashes(name, ramp, r, frames=6, fps=20):
    """겹쳐 터지는 베임."""
    def draw(d, i, t, im):
        for j, a in enumerate((25, 155, 88)):
            k = i - j
            if not 0 <= k < 4:
                continue
            q = math.radians(a)
            wd = r * (.16, .12, .06, .03)[k]
            u, v = (math.cos(q) * r, -math.sin(q) * r * .7), (math.sin(q) * wd, math.cos(q) * wd)
            x, y = C, C - 16
            for s, col in ((1.8, ramp[0]), (1.2, ramp[1]), (.6, M3)):
                d.polygon([(x - u[0], y - u[1]), (x + v[0] * s, y + v[1] * s), (x + u[0], y + u[1]), (x - v[0] * s, y - v[1] * s)], fill=col)
        _bits(d, C, C - 16, r * .9, t, (M3, ramp[2], ramp[1]))
    return still(name, draw, frames, fps)


def vortex(name, ramp, r, frames=6, fps=14, middle=None, arms=3):
    """바닥에서 도는 소용돌이."""
    def draw(d, i, t, im):
        ph = -2 * math.pi / arms * i / frames
        d.ellipse((C - r, C - r * FLAT, C + r, C + r * FLAT), fill=ramp[0])
        for k in range(arms):
            for wd, off, col in ((9, 0, ramp[1]), (4, .16, ramp[2])):
                pts = []
                for j in range(19):
                    q = j / 18
                    a = ph + k * 2 * math.pi / arms + q * 3.6 + off
                    p = r * (.97 - .82 * q)
                    pts.append((C + math.cos(a) * p, C + math.sin(a) * p * FLAT, wd * (1 - q) * (.4 + .6 * min(1, q * 5)) + 1))
                for u, v in zip(pts, pts[1:]):
                    d.line((u[0], u[1], v[0], v[1]), fill=col, width=round(u[2]))
        d.arc((C - r, C - r * FLAT, C + r, C + r * FLAT), i * 60, i * 60 + 130, fill=M3, width=2)
        if middle:
            middle(d, i, im)
    return still(name, draw, frames, fps, loop=True, ground=True)


def orb(name, ramp, r, frames=6):
    def middle(d, i, im):
        y = C - 24 - (i % 2)
        for q, col in ((13, INK), (12, ramp[0]), (9.5, ramp[1]), (6, ramp[2]), (3, M3)):
            d.ellipse((C - q, y - q, C + q, y + q), fill=col)
        for j in range(5):
            a = j * 2 * math.pi / 5 + i * 2 * math.pi / 5 / frames
            _flower(d, C + math.cos(a) * 24, y + math.sin(a) * 10, 5, (ramp[2], M3)[j % 2], n=4, deep=.4)
    return vortex(name, ramp, r, frames, middle=middle)


def whirlpool(name, r):
    anchor = looks.image('anchor', -90)

    def middle(d, i, im):
        im.alpha_composite(anchor.crop((0, 0, fc.SIZE, fc.SIZE // 2 + 30)), (C - fc.SIZE // 2, C - fc.SIZE // 2 - 28 + (i // 3)))
        for j in range(6):
            a = j * math.pi / 3 + i * .17
            _flower(d, C + math.cos(a) * 24, C + 2 + math.sin(a) * 9, 5, (M3, PAL['ice'][2])[j % 2], n=4)
    return vortex(name, PAL['lake'], r, middle=middle)


def flames(name, r, frames=6, fps=12):
    LAVA = PAL['volcano']

    def draw(d, i, t, im):
        d.ellipse((C - r, C - r * FLAT, C + r, C + r * FLAT), fill=LAVA[0])
        d.ellipse((C - r * .8, C - r * FLAT * .8, C + r * .8, C + r * FLAT * .8), fill=LAVA[1])
        for j in sorted(range(9), key=lambda j: math.sin(j * 2.4) * (.4 + .5 * (j % 3) / 2)):
            a, p = j * 2.4, r * (.25 + .28 * (j % 3))
            x, y = C + math.cos(a) * p, C + math.sin(a) * p * FLAT
            h = 14 + 9 * ((i * 2 + j * 3) % 5) / 4
            lean = ((i + j) % 3 - 1) * 3
            for k, col in ((1, LAVA[1]), (.62, LAVA[2]), (.3, M3)):
                d.polygon([(x - 6 * k, y), (x + lean, y - h * k), (x + 6 * k, y), (x, y + 3 * k)], fill=col)
    return still(name, draw, frames, fps, loop=True, ground=True)


def ice_spikes(name, width, height, frames=8, fps=16):
    """땅에서 솟았다가 부서지는 얼음 가시 한 줄."""
    ICE = PAL['ice']

    def draw(d, i, t, im):
        grow = (.45, 1.0, 1.08, 1.0, 1.0, .85, .5, .2)[i]
        k = fc.Pose((C, C), 0, 0, False, 1, S)
        fc.use(k)
        o = fc.new()
        for j in (0, 4, 1, 3, 2):
            u = (j - 2) / 2
            e = fc.new()
            x, y = C + u * width, C + 4 + abs(u) * -5 + (j % 2) * 6
            h = height * (1 - .35 * abs(u)) * grow * (1 if j % 2 == 0 else .75)
            fc.spike(e, (x, y), (x + u * 14, y - h), 9 - abs(u) * 2, ICE)
            fc.spike(e, (x + 6, y + 2), (x + 13 + u * 8, y - h * .5), 5, ICE)
            o.alpha_composite(fc.outline(e))
        fc.use(fc.Pose())
        im.alpha_composite(o)
        if i > 0:
            _bits(d, C, C - height * .4, width, t, (M3, ICE[2], ICE[1]), up=14)
    return still(name, draw, frames, fps)


def arrow_rain(name, frames=9, fps=18):
    """하늘에서 비스듬히 꽂히는 달빛 화살."""
    CR, SN = PAL['crystal'], PAL['snow']

    def draw(d, i, t, im):
        q = 20 + min(i, 4) * 3
        d.ellipse((C - q, C - q * FLAT, C + q, C + q * FLAT), outline=CR[1] if i < 5 else CR[2], width=2 if i < 5 else 1)
        for j, (dx, dy, late) in enumerate(((0, 0, 0), (-15, 5, 1), (14, 7, 2))):
            k = i - late
            if k < 0 or k > 6:
                continue
            fall = max(0, 4 - k) * 34
            x, y = C + dx + fall * .25, C + dy - fall
            if k <= 4:
                d.line((x + 26, y - 104, x, y), fill=CR[1], width=3)
                d.line((x + 13, y - 52, x, y), fill=SN[2], width=2)
            d.line((x + 9, y - 36, x, y), fill=INK, width=5)
            d.line((x + 9, y - 36, x, y), fill=SN[2], width=2)
            d.polygon([(x, y + 2), (x - 5, y - 9), (x + 6, y - 7)], fill=CR[2], outline=INK)
            if 4 <= k:
                _flower(d, x, y, 15 - (k - 4) * 5, M3 if k == 4 else CR[2], n=4, deep=.35)
    return still(name, draw, frames, fps)


def cloud(name, ramp, r, frames=6, fps=12):
    """굴러가는 포자 구름."""
    def draw(d, i, t, im):
        for k, (grow, col) in enumerate(((3, INK), (0, ramp[0]), (-5, ramp[1]), (-11, ramp[2]))):
            for j in range(7):
                a = j * 2 * math.pi / 7
                q = r * (.36 + .05 * math.sin(i * math.pi / 3 + j * 2)) + grow
                x, y = C + math.cos(a) * r * .52, C - r * .35 + math.sin(a) * r * .3
                if k == 3 and j not in (3, 4, 5):
                    continue
                if q > 1:
                    _flower(d, x - (3 if k == 3 else 0), y - (4 if k == 3 else 0), q, col, n=6, ph=.3 * j, deep=.86)
        for j in range(5):
            q = (i / frames + j / 5) % 1
            x, y = C + math.sin(j * 2.6) * r * .8, C - r * .3 - q * r * .9
            d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=ramp[2])
    return still(name, draw, frames, fps, loop=True)


def turret(name, frames=6, fps=10):
    """눈 뜬 거대 독버섯. 부풀었다 줄며 포자를 뿜는다."""
    import mushroom

    def draw(d, i, t, im):
        s = 1.75 + (.12, .2, .1, 0, -.05, 0)[i]
        k = fc.Pose((48, 70), 0, 0, False, s, S)
        fc.use(k)
        o = fc.new()
        mushroom.shroom(o, (36, 66), -110, 7, PAL['mushroom'], 7, None)
        mushroom.shroom(o, (61, 67), -72, 6, PAL['mushroom'], 7, None)
        mushroom.shroom(o, (48, 50), -90, 17, (PAL['crystal'][0], PAL['crystal'][1], PAL['crystal'][1]), 20, PAL['mushroom'][2])
        fc.use(fc.Pose())
        d.ellipse((C - 40, C - 12, C + 40, C + 14), fill=INK2)
        im.alpha_composite(o)
        for j in range(6):
            q = (i / frames + j / 6) % 1
            d.ellipse((C + math.sin(j * 2.1) * 34 - 2, C - 60 - q * 34 - 2, C + math.sin(j * 2.1) * 34 + 2, C - 60 - q * 34 + 2), fill=PAL['mushroom'][1 + j % 2])
    return still(name, draw, frames, fps, loop=True)


def crack(name, r=38, frames=4, fps=8):
    """허공에 남은 검은 일식 균열: 초승달 틈과 붉은 테."""
    LAVA = PAL['volcano']

    def draw(d, i, t, im):
        x, y = C, C - 14
        for k, col in ((6 + i % 2, LAVA[0]), (4, LAVA[1]), (1.5, LAVA[2]), (0, INK)):
            pts = [(x + math.cos(a) * (r + k), y + math.sin(a) * (r + k) * .72) for a in np.linspace(math.radians(200), math.radians(340), 12)]
            back = [(x + math.cos(a) * (r + k), y + 14 + math.sin(a) * (r * .62 - k) * .72) for a in np.linspace(math.radians(340), math.radians(200), 12)]
            d.polygon(pts + back, fill=col)
        for j in range(4):
            q = (i / frames + j / 4) % 1
            px = x + (j - 1.5) * r * .5
            d.line((px, y - r * .6 - q * 14, px, y - r * .6 - q * 14 - 4), fill=LAVA[2] if j % 2 else LAVA[1], width=2)
    return still(name, draw, frames, fps, loop=True)


def line_crack(name, ramp, frames=4, fps=10):
    """곧 터질 자리의 가는 빛줄기."""
    def draw(d, i, t, im):
        for j in range(3):
            a = (.5, 2.4, 1.5)[j]
            l = 16 + 5 * ((i + j) % 3)
            x, y = C, C - 16
            d.line((x - math.cos(a) * l, y + math.sin(a) * l * .7, x + math.cos(a) * l, y - math.sin(a) * l * .7), fill=ramp[2] if (i + j) % 2 else M3, width=1)
    return still(name, draw, frames, fps, loop=True)


def sand_ghost(name, frames=4, fps=10):
    """베고 간 자리에 남은 모래 초승달."""
    SAND = PAL['gold']

    def draw(d, i, t, im):
        for j in range(16):
            a = math.radians(205 + j * 9)
            r = 30 + (j * 7 + i * 3) % 6
            x, y = C + math.cos(a) * r, C - 2 + math.sin(a) * r * .8
            s = 3 if (j + i) % 3 else 2
            d.rectangle((x, y, x + s, y + s - 1), fill=SAND[2] if j % 2 else SAND[1])
    return still(name, draw, frames, fps, loop=True)


def falling_bomb(name, frames=7, fps=16):
    """포물선으로 떨어지는 소이탄(발사 뒤 떨어질 자리에서 재생)."""
    LAVA = PAL['volcano']

    def draw(d, i, t, im):
        h = (1 - t) * 130
        w = 8 + 12 * t
        d.ellipse((C - w, C - w * FLAT, C + w, C + w * FLAT), outline=LAVA[1], width=2)
        x, y = C, C - h
        d.polygon([(x - 7, y), (x, y - 40), (x + 7, y)], fill=LAVA[1])
        d.polygon([(x - 4, y), (x, y - 26), (x + 4, y)], fill=LAVA[2])
        d.ellipse((x - 9, y - 9, x + 9, y + 9), fill=INK)
        d.ellipse((x - 7, y - 7, x + 7, y + 7), fill=INK2)
        d.ellipse((x - 4, y - 5, x + 3, y + 2), fill=LAVA[2])
    return still(name, draw, frames, fps)
