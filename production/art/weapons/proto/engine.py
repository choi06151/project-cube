"""무기 시제품의 동작을 굽는 공용 엔진. 몸·초승달·일섬 효과는 직검·쌍단검의 것을 그대로 쓴다. 값은 PROVISIONAL(확정 아님)."""
import json
import math
import os
import sys

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import facet as fc
import looks

WEAPONS = os.path.normpath(os.path.join(HERE, '..'))
ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..'))
CANDIDATES = os.path.join(ROOT, 'production', 'art', 'candidates')
RES = os.path.join(ROOT, 'Assets', '03.Art', 'Resources', 'Weapons')

# 쌍단검 내보내기의 앞부분(몸 시트 읽기, 효과 도구, 8방향 배치)을 같은 이름 공간에서 받아 쓴다.
E = {'__file__': os.path.join(WEAPONS, 'shadow_daggers', 'export_game.py'), '__name__': 'daggers'}
_src = open(E['__file__'], encoding='utf-8').read()
exec(_src.split('add=PIECES.add')[0], E)
from atlas import DIRECTIONS, Pieces, write_atlas

E['FACE'].update({'SE': 315, 'NE': 45, 'NW': 135, 'SW': 225})
WPOS = dict(E['WPOS'])
WPOS.update({315: (-26, 10), 45: (-26, -10), 135: (26, -10), 225: (26, 10)})
SQ, GROUND, BC, BFOOT, BW, BH, BY, INK = (E[k] for k in ('SQ', 'GROUND', 'BC', 'BFOOT', 'BW', 'BH', 'BY', 'INK'))
silhouette, smooth, B = E['silhouette'], E['smooth'], E['B']
W = H = 1000
CX = CY = W // 2
E.update(W=W, H=H, CX=CX, CY=CY)
RETURN = 3
Z = 8
PAL = fc.PAL
WHITE = fc.M3


def palette(name):
    """효과 색: 흰 심, 밝은색, 중간색, 어두운색."""
    dark, mid, bright = PAL[name][:3]
    E.update(M3=WHITE, G2=bright, G1=mid, M2=bright, M1=mid, M0=dark)
    return dark, mid, bright


class Ctx(E['Ctx']):
    """조준 기준 좌표. off 만큼 앞으로 옮긴 몸을 원점으로 삼는다."""
    off = 0

    def __init__(self, d):
        self.d, self.aim, self.m = d, E['FACE'][d], -1 if d in ('W', 'NW', 'SW') else 1

    def g(self, f, l):
        a = math.radians(self.aim)
        l *= self.m
        f += self.off
        return f * math.cos(a) - l * math.sin(a), f * math.sin(a) + l * math.cos(a)

    def screen(self, deg=0):
        """조준 기준 각 → 화면 각(깊이가 눌린 만큼)."""
        a = math.radians(self.aim + deg * self.m)
        return math.degrees(math.atan2(math.sin(a) * SQ, math.cos(a)))


# 몸짓. 종류를 묶어 두면 같은 몸 그림을 나눠 써서 그림판이 작아진다.
POSES = {
    'wind': B(sy=.93, lean=-5, bob=1),
    'cut': B(sx=1.08, sy=.92, lean=8, stream=3, stride=3),
    'follow': B(lean=5, stream=2),
    'end': B(stream=1),
    'stand': B(),
    'crouch': B(sx=1.08, sy=.86, lean=-7, bob=1),
    'jump': B(sx=.92, sy=1.1, lift=2, stream=2),
    'slam': B(sx=1.18, sy=.8, lean=6, stream=3, bob=1),
    'lunge': B(sx=1.16, sy=.85, lean=14, stream=3, stride=3),
    'recoil': B(sx=1.05, sy=.94, lean=-7, stream=1),
}
_bodies = {}


def body(aim, pose):
    if (aim, pose) not in _bodies:
        _bodies[aim, pose] = E['body'](aim, POSES[pose])
    return _bodies[aim, pose]


def w(f, l=0, z=Z, a=0, flip=False, pull=0, look=None):
    """무기 한 자루: 앞, 왼쪽, 높이, 조준 기준 각."""
    return dict(f=f, l=l, z=z, a=a, flip=flip, pull=pull, look=look)


def fr(ms, ws, root=0, pose=None, fx=(), ghost=0, after=0, shake=0, hop=0, hits=(), shots=(), charge=None):
    return dict(ms=ms, ws=ws if isinstance(ws, (list, str)) else [ws], root=root, pose=pose, fx=list(fx), ghost=ghost, after=after,
                shake=shake, hop=hop, hits=list(hits), shots=list(shots), charge=charge)


def hit(end, half, damage, start=-10, **more):
    return dict(start=start, end=end, half=half, damage=damage, **more)


# ---------- 효과(앞의 네 가지는 채택된 사냥활 모션 B 에서 옮김) ----------
def _pen(L, name):
    return ImageDraw.Draw(L[name])


def gust(c, L, f, l, z, a, stage, r=13):
    d = _pen(L, 'front')
    for i, da in enumerate((-34, 0, 34)):
        q = math.radians(a + da)
        r0 = 4 + stage * 7
        r1 = r0 + (r if i == 1 else r * .7) * (1, .7, .35)[stage]
        d.polygon([c.pt(f + rr * math.cos(q + dd), l + rr * math.sin(q + dd), z) for rr, dd in ((r0, -.10), (r1, 0), (r0, .10))],
                  fill=(WHITE, E['G2'], E['G1'])[stage])


def wring(c, L, f, z, r, stage, l=0):
    """진행 방향에 수직으로 선 고리."""
    x, y = c.pt(f, l, z)
    a = math.radians(c.screen())
    u = (math.cos(a), -math.sin(a))
    v = (-u[1], u[0])
    pts = []
    for i in range(29):
        q = 2 * math.pi * i / 28
        m, n = r * .32 * math.cos(q), r * math.sin(q)
        pts.append((x + u[0] * m + v[0] * n, y + u[1] * m + v[1] * n))
    for i, pair in enumerate(zip(pts, pts[1:])):
        if stage == 2 and i % 3 == 2:
            continue
        _pen(L, 'back' if 7 <= i < 21 else 'front').line(pair, fill=(WHITE, E['G2'], E['G1'])[stage], width=(3, 2, 1)[stage])


def spiral(c, L, f0, f1, z, r, ph, stage):
    for s in (0, math.pi):
        prev = None
        for i in range(61):
            t = i / 60
            q = t * 12 + ph + s
            rr = r * (1 - t * .55)
            x, y = c.pt(f0 + (f1 - f0) * t, 0, z)
            ex, ey = c.pt(f0 + (f1 - f0) * t + 1, 0, z)
            dx, dy = ex - x, ey - y
            n = math.hypot(dx, dy) or 1
            p = (x - dy / n * rr * math.sin(q), y + dx / n * rr * math.sin(q))
            if prev and not (stage and i % 4 == 3):
                col = E['G1'] if stage else WHITE if math.cos(q) > .5 else E['G2']
                _pen(L, 'front' if math.cos(q) > 0 else 'back').line([prev, p], fill=col, width=1 if stage else 2)
            prev = p


def gather(c, L, f, l, z, k, ph):
    """한 점으로 빨려드는 줄기."""
    x, y = c.pt(f, l, z)
    d = _pen(L, 'front')
    for i in range(8):
        q = (ph + i / 8) % 1
        a = i * 2.4 + ph * 2
        r = (16 + 34 * k) * (1 - q) + 5
        a2, r2 = a + .5, r + 7 + 8 * k
        p = [(x + math.cos(a) * r, y + math.sin(a) * r * .8), (x + math.cos((a + a2) / 2) * (r + r2) / 2, y + math.sin((a + a2) / 2) * (r + r2) / 2 * .8),
             (x + math.cos(a2) * r2, y + math.sin(a2) * r2 * .8)]
        d.line(p, fill=WHITE if q > .6 else E['G2'] if i % 2 else E['G1'], width=2 if k > .6 and i % 2 else 1)
    R = 2 + int(5 * k)
    d.polygon([(x - R * 2, y), (x, y - R), (x + R * 2, y), (x, y + R)], fill=WHITE)


def bits(c, L, f, l, z, r, stage, seed=0, n=9):
    """튀는 각진 조각. stage 0 → 2 로 갈수록 멀리, 작게, 아래로."""
    d = _pen(L, 'front')
    x, y = c.pt(f, l, z)
    for i in range(n):
        a = i * 2.4 + seed * 1.3
        rr = r * (.45 + (i % 3) * .28) * (1, 1.45, 1.8)[stage]
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * .7 + stage * stage * 4
        s = (4.5, 3.2, 1.8)[stage] * (1 if i % 2 else .75)
        u, v = math.cos(a) * s, math.sin(a) * s
        d.polygon([(px + u * 1.8, py + v * 1.8), (px - v, py + u), (px - u, py - v), (px + v, py - u)], fill=(WHITE, E['G2'], E['G1'])[(i + stage) % 3])


def beam(c, L, f0, f1, z, wd, stage, bands=None, l=0):
    """굵은 광선. bands 를 주면 색 띠를 나란히 놓는다."""
    a, b = c.pt(f0, l, z), c.pt(f1, l, z)
    n = math.hypot(b[0] - a[0], b[1] - a[1]) or 1
    u, v = ((b[0] - a[0]) / n, (b[1] - a[1]) / n), (-(b[1] - a[1]) / n, (b[0] - a[0]) / n)
    wd *= (1, .7, .3)[stage]
    d = _pen(L, 'front')

    def strip(lo, hi, col, cap=1):
        p = [(a[0] + v[0] * lo * .4, a[1] + v[1] * lo * .4), (a[0] + u[0] * wd + v[0] * lo, a[1] + u[1] * wd + v[1] * lo),
             (b[0] - u[0] * wd * cap + v[0] * lo, b[1] - u[1] * wd * cap + v[1] * lo), (b[0] + v[0] * (lo + hi) / 4, b[1] + v[1] * (lo + hi) / 4),
             (b[0] - u[0] * wd * cap + v[0] * hi, b[1] - u[1] * wd * cap + v[1] * hi), (a[0] + u[0] * wd + v[0] * hi, a[1] + u[1] * wd + v[1] * hi),
             (a[0] + v[0] * hi * .4, a[1] + v[1] * hi * .4)]
        d.polygon(p, fill=col)
    if bands:
        k = len(bands)
        for i, col in enumerate(bands):
            strip(-wd + 2 * wd * i / k, -wd + 2 * wd * (i + 1) / k, col)
        strip(-wd * .3, wd * .3, WHITE)
    else:
        strip(-wd, wd, E['G1'])
        strip(-wd * .72, wd * .72, E['G2'])
        strip(-wd * .4, wd * .4, WHITE)


def breath(c, L, f0, f1, z, wd, i, stage):
    """앞으로 갈수록 벌어지는 숨결: 들쭉날쭉한 원뿔 세 겹과 날리는 얼음 조각."""
    a, b = c.pt(f0, 0, z), c.pt(f1, 0, z)
    n = math.hypot(b[0] - a[0], b[1] - a[1]) or 1
    v = (-(b[1] - a[1]) / n, (b[0] - a[0]) / n)
    d = _pen(L, 'front')
    size = (1, .65, .25)[stage]
    for k, far, col in ((1.0, 1.0, E['G1']), (.7, .93, E['G2']), (.36, .8, WHITE)):
        rim = []
        for s in (1, -1):
            side = []
            for j in range(11):
                t = j / 10
                r = (3 + wd * t ** .8) * k * size * (1 if (j + i) % 2 else .7)
                side.append((a[0] + (b[0] - a[0]) * t * far + v[0] * r * s, a[1] + (b[1] - a[1]) * t * far + v[1] * r * s))
            rim += side if s > 0 else side[::-1]
        d.polygon(rim, fill=col)
    for j in range(8):
        t = ((j * .37 + i * .23) % 1)
        x, y = c.pt(f0 + (f1 - f0) * t, math.sin(j * 2.4) * (8 + wd * 1.3 * t), z)
        r = 2.5 + 2 * t
        d.polygon([(x - r, y), (x, y - r * 1.6), (x + r, y), (x, y + r * 1.6)], fill=WHITE if j % 2 else E['G2'])


def zap(c, L, f0, f1, z, seed, stage, l0=0, l1=0, amp=9):
    pts = []
    for i in range(9):
        t = i / 8
        off = 0 if i in (0, 8) else math.sin(i * 12.9 + seed * 7.7) * amp
        x, y = c.pt(f0 + (f1 - f0) * t, l0 + (l1 - l0) * t, z)
        pts.append((x + off * .4, y + off))
    d = _pen(L, 'front')
    if stage == 0:
        d.line(pts, fill=E['G1'], width=4)
    d.line(pts, fill=WHITE if stage == 0 else E['G2'], width=2 if stage == 0 else 1)


def puff(c, L, f, l, z, r, stage):
    """터지는 불꽃 하나."""
    x, y = c.pt(f, l, z)
    d = _pen(L, 'front')
    r *= (1, 1.25, 1.1)[stage]
    cols = ((E['G1'], E['G2'], WHITE), (E['M0'], E['G1'], E['G2']), (fc.INK2, E['M0']))[stage]
    for k, col in enumerate(cols):
        q = r * (1 - k * .3)
        d.polygon([(x + q * (1 if i % 2 else .62) * math.cos(i * math.pi / 7 + k), y + q * (1 if i % 2 else .62) * math.sin(i * math.pi / 7 + k)) for i in range(14)], fill=col)


def tornado(c, L, f, z0, h, r, ph, stage=0):
    """위로 갈수록 넓은 회오리. 앞 반과 뒤 반을 나눠 그린다."""
    for j in range(7):
        t = j / 6
        x, y = c.pt(f, 0, z0 + h * t)
        rr = r * (.35 + .65 * t)
        x += math.sin(ph + j) * 3
        box = (x - rr, y - rr * .34, x + rr, y + rr * .34)
        s = (ph * 90 + j * 70) % 360
        for k in (0, 180):
            for layer, lo, hi in (('front', 0, 180), ('back', 180, 360)):
                a0, a1 = (s + k) % 360, (s + k) % 360 + 110
                for shift in (0, 360):
                    p, q = max(lo, a0 - shift), min(hi, a1 - shift)
                    if q > p:
                        _pen(L, layer).arc(box, p, q, fill=(WHITE if j % 3 == 0 else E['G2'] if j % 2 else E['G1']) if not stage else E['G1'], width=3 if not stage else 1)


def link(c, L, p0, p1, sag=6, kind='chain'):
    """두 점 사이의 사슬·밧줄. p=(f,l,z)."""
    a, b = c.pt(*p0), c.pt(*p1)
    chain_px(L, a, b, sag, kind)


def chain_px(L, a, b, sag=6, kind='chain'):
    n = max(2, int(math.hypot(b[0] - a[0], b[1] - a[1]) / 5))
    d = _pen(L, 'back')
    pts = [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n + sag * math.sin(math.pi * i / n)) for i in range(n + 1)]
    lo, hi = (PAL['metal'][0], PAL['metal'][2]) if kind == 'chain' else (PAL['wood'][1], PAL['gold'][2])
    for x, y in pts:
        d.ellipse((x - 3, y - 3, x + 3, y + 3), fill=INK)
    for i, (x, y) in enumerate(pts):
        r = 2 if i % 2 else 1
        d.ellipse((x - r, y - r, x + r, y + r), fill=hi if i % 2 else lo)


def whip(c, L, a, lag, reach, z=Z, stage=0, f0=14):
    """뻗은 채찍: 손잡이 쪽이 앞서고 끝이 늦게 따라온다. 각도는 조준 기준."""
    pts = []
    for i in range(15):
        t = i / 14
        q = math.radians(a - lag * t * t)
        r = 8 + reach * t
        x, y = c.pt(f0 + r * math.cos(q), r * math.sin(q), z)
        pts.append((x - CX + 300, y - CY + 300))
    old = fc.POSE
    fc.use(fc.Pose((300, 300), 0, 0, False, 1, 600))
    k, b, h = fc.new(), fc.new(), fc.new()
    for i in range(2, 14, 2):
        dx, dy = pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]
        n = math.hypot(dx, dy) or 1
        s = 1 if i % 4 else -1
        fc.spike(k, pts[i], (pts[i][0] - dy / n * 8 * s, pts[i][1] + dx / n * 8 * s), 2.6, PAL['gold'])
    fc.band(b, pts, [3.6 - 2.6 * i / 14 for i in range(15)], fc.two(PAL['forest'], PAL['forest']))
    fc.rod(h, pts[0], pts[2], 3, PAL['wood'], ((0, .25, PAL['gold']), (.8, 1, PAL['gold'])))
    im = fc.layers(k, b, h)
    fc.use(old)
    L['weapon'].alpha_composite(im, (CX - 300, CY - 300))


FX = {'cres': E['crescent'], 'line': E['spindle'], 'ring': E['ring'], 'dust': E['dust'], 'gust': gust, 'wring': wring, 'spiral': spiral,
      'gather': gather, 'bits': bits, 'beam': beam, 'breath': breath, 'zap': zap, 'puff': puff, 'tornado': tornado, 'link': link, 'whip': whip}


class Weapon:
    """한 무기의 외관·대기 자세·값. 동작은 moves.py 조각으로 weapons_*.py 가 짠다."""

    def __init__(self, key, name, look, colour, summary, help, idle, combo, special, shot_arts=(), length=60, rest=34, icon=None, chain=False, **motion):
        self.key, self.name, self.look, self.colour, self.idle, self.length = key, name, look, colour, idle, length
        self.combo, self.special, self.shot_arts, self.rest, self.icon, self.chain = combo, special, shot_arts, rest, icon, chain
        self.motion = dict(name=name, summary=summary, help=help, sound='Sword', pitch=1.0, heft=1.0, hitSpark=False, chargeFrames=4,
                           holdSeconds=.5, returnFrames=RETURN, dashPixels=0, restPixels=rest, lit=True)
        self.motion.update(motion)

    def idle_place(self, c, i):
        """대기 자리: [(화면 x, 깊이, 높이, 화면 각, 뒤집기, 당김, 외관)]"""
        x, dp = WPOS[c.aim]
        side = 1 if x < 0 else -1
        rx, rd = c.g(0, 0)
        x *= self.rest / 28
        a = 2 * math.pi * (i % 8) / 8
        out = []
        for dx, dz, ang, spin, bob, phase in self.idle:
            q = a + phase
            t = ang + (spin * i / 8 if abs(spin) >= 40 else spin * math.sin(q + 1))
            out.append((rx + x + dx * -side, rd + dp, 8 + dz + bob * math.sin(q), t if side > 0 else 180 - t, side < 0, 0, None))
        return out


def place(weapon, c, f, i):
    ws = f['ws']
    if ws == 'idle':
        return weapon.idle_place(c, i)
    if isinstance(ws[0], tuple):          # ('ret', 직전 자리, 진행)
        _, last, k = ws[0]
        out = []
        for u, v in zip(place(weapon, c, dict(ws=last), i), weapon.idle_place(c, 0)):
            q = ((v[3] - u[3] + 180) % 360) - 180
            out.append((u[0] + (v[0] - u[0]) * k, u[1] + (v[1] - u[1]) * k, u[2] + (v[2] - u[2]) * k + 10 * math.sin(math.pi * k), u[3] + q * k,
                        v[4] if k > .4 else u[4], 0, None))
        return out
    out = []
    for p in ws:
        x, dp = c.g(p['f'], p['l'])
        # 왼쪽 방향은 좌우가 뒤집히므로 날 방향도 뒤집는다.
        # 책은 겨눈 쪽으로 눕지 않고 늘 서 있다.
        angle = p['book'] if 'book' in p else c.aim + p['a'] * c.m
        out.append((x, dp, p['z'], angle, p['flip'] ^ (c.m < 0), p['pull'], p['look']))
    return out


def blank():
    return Image.new('RGBA', (W, H))


HALF = fc.SIZE // 2


def render(weapon, c, seq):
    out, hist, bhist = [], [], []
    for i, f in enumerate(seq):
        c.off = f['root']
        L = {k: blank() for k in ('shadow', 'after', 'back', 'weapon', 'front')}
        rx, rd = c.g(0, 0)
        ax, ay = round(CX + rx), round(CY - rd * SQ + GROUND)
        # 걸으며 쏘는 무기는 몸을 굽지 않고 게임의 걷는 몸을 그대로 둔다.
        bim = body(c.aim, f['pose']) if f['pose'] else None
        hop = f['hop']
        if f['after'] and bhist and bim:
            px, py, pim = bhist[-1]
            for k in range(f['after'], 0, -1):
                q = k / (f['after'] + 1)
                L['after'].alpha_composite(silhouette(pim, E['M0'] if k == 1 else fc.INK2),
                                           (round(ax + (px - ax) * q) - BC // 2, round(ay + (py - ay) * q) - BFOOT))
        cur, depth, angle = [], 0, 0
        for n, (x, dp, z, ang, flip, pull, look) in enumerate(place(weapon, c, f, i)):
            if look == '':          # 던져서 손에 없는 무기
                continue
            sx, sy = CX + x, CY - dp * SQ - z - hop
            cur.append((sx, sy, ang))
            depth += dp - rd
            angle = angle if n else ang
            img = lambda q: looks.image(look or weapon.look, q, flip, pull)
            if f['ghost'] and hist and n < len(hist[-1]):
                px, py, pa = hist[-1][n]
                for k in range(f['ghost'], 0, -1):
                    q = k / (f['ghost'] + 1)
                    L['back'].alpha_composite(silhouette(img(ang + (((pa - ang + 180) % 360) - 180) * q), E['M0'] if k > 1 else E['M1']),
                                              (round(sx + (px - sx) * q) - HALF, round(sy + (py - sy) * q) - HALF))
            L['weapon'].alpha_composite(img(ang), (round(sx) - HALF, round(sy) - HALF))
            k = max(.45, 1 - max(0, z + hop - 3) / 110)
            hx = max(6, weapon.length * .4 * (.35 + .65 * abs(math.cos(math.radians(ang)))) * k)
            gy = CY + GROUND - dp * SQ
            _pen(L, 'shadow').ellipse((CX + x - hx, gy - 2.5 * k, CX + x + hx, gy + 2.5 * k), fill=INK)
        if weapon.chain and len(cur) == 2:
            chain_px(L, cur[0][:2], cur[1][:2], 12 if f['ws'] == 'idle' else 4)
        if bim:
            br = max(6, 13 - hop / 8)
            _pen(L, 'shadow').ellipse((ax - br, ay - br * .3, ax + br, ay + br * .3), fill=INK)
        for kind, args in f['fx']:
            FX[kind](c, L, *args)
        if f['charge'] is not None and cur:
            E['glints'](c, L, cur[0][0], cur[0][1], f['charge'])
        out.append(dict(L=L, body=bim, hop=hop, ax=ax, ay=ay, root=(rx, rd), ms=f['ms'], shake=f['shake'], angle=angle, behind=bool(cur) and depth / len(cur) > 4))
        hist.append(cur)
        bhist.append((ax, ay - hop, bim) if bim else (0, 0, None))
    c.off = 0
    return out


def with_return(seq):
    last = seq[-1]
    pose = 'stand' if last['pose'] else None
    return list(seq) + [fr(32, [('ret', last['ws'], smooth((i + 1) / RETURN))], last['root'], pose, ghost=2 if i == 0 else 0) for i in range(RETURN)]


def step_data(seq, detonate=False):
    hits, shots = [], []
    for i, f in enumerate(seq):
        for h in f['hits']:
            hits.append({**h, 'frame': i, 'start': h['start'] + f['root'], 'end': h['end'] + f['root']})
        for s in f['shots']:
            shots.append({**s, 'frame': i})
    assert hits or shots
    return dict(hits=hits, shots=shots, detonate=detonate)


def export(weapon, preview=None):
    colours = palette(weapon.colour)
    pieces = Pieces()
    clips = []
    names = ['Idle'] + [f'Attack{i + 1}' for i in range(len(weapon.combo))] + ['Special']
    idle = [fr(110, 'idle') for _ in range(8)]
    seqs = [idle] + [with_return(s) for s in weapon.combo] + [with_return(weapon.special)]
    sheets = {}
    for d in DIRECTIONS:
        c = Ctx(d)
        for name, seq in zip(names, seqs):
            frames = []
            shown = render(weapon, c, seq)
            if preview and d in preview:
                sheets.setdefault(d, []).append((name, shown))
            for f in shown:
                out = dict(ms=f['ms'], angle=round(f['angle'], 1), shake=f['shake'], behind=f['behind'], rootX=round(f['root'][0], 2), rootY=round(f['root'][1], 2))
                for n, layer in f['L'].items():
                    box = layer.getbbox()
                    if box:
                        out[n] = dict(i=pieces.add(layer.crop(box)), x=box[0] - f['ax'], y=f['ay'] - box[3], on=True)
                if f['body']:
                    cell = Image.new('RGBA', (BW, BH))
                    cell.paste(f['body'], (0, BH - BY - BFOOT), f['body'])
                    # 뛰어오른 높이는 칸을 옮기지 않고 그림 안에서 올린다(발 피벗은 땅에 남는다).
                    if f['hop']:
                        up = Image.new('RGBA', (BW, BH))
                        up.paste(cell, (0, -round(f['hop'])), cell)
                        cell = up
                    out['body'] = dict(i=pieces.add(cell), x=-BW // 2, y=-BY, on=True)
                frames.append(out)
            clips.append(dict(name=name, direction=d, frames=frames))
    arts = []
    for art in weapon.shot_arts:
        cells = []
        for group in art['images']:
            for im in group:
                box = im.getbbox()
                cells.append(dict(i=pieces.add(im.crop(box)), x=box[0] - im.size[0] // 2, y=im.size[1] // 2 - box[3], on=True) if box else dict(i=0, x=0, y=0, on=False))
        arts.append(dict(name=art['name'], directions=len(art['images']), frames=len(art['images'][0]), fps=art['fps'], loop=art['loop'], ground=art['ground'], pieces=cells))
    motion = dict(weapon.motion)
    motion['combo'] = [step_data(s) for s in weapon.combo]
    motion['special'] = step_data(weapon.special, motion.pop('detonate', False))
    motion['restHands'] = json.load(open(os.path.join(RES, 'TravelerSword', 'motion.json'), encoding='utf-8'))['motion']['restHands']
    for s in motion['combo'] + [motion['special']]:
        for shot in s['shots']:
            assert shot['art'] < len(arts) and shot.get('burstArt', 0) <= len(arts) and shot.get('emit', 0) <= len(arts), shot
    icon = pieces.add(Image.open(weapon.icon).convert('RGBA'))
    folder = os.path.join(RES, weapon.key)
    height = write_atlas(folder, pieces.images, 8192, motion, clips, clip_names=names, hasIcon=True, icon=icon, shotArts=arts)
    write_meta(folder)
    palette(weapon.colour)
    seen = {c for im in pieces.images for _, c in im.getcolors(1 << 20) if c[3]}
    body_colours = {c for im in _bodies.values() for _, c in im.getcolors(9999)}
    strange = seen - fc.ALLOWED - body_colours
    print(f'{weapon.key:16} atlas 4096x{height} pieces {len(pieces.images)} frames {sum(len(s) for s in seqs)} off-palette {len(strange)}')
    return sheets


def write_meta(folder):
    """그림판 임포트 설정(Point·무압축·8192)을 쌍단검과 같게 둔다. 이미 있으면 그대로 둔다."""
    import uuid
    at = os.path.join(folder, 'atlas.png.meta')
    if os.path.exists(at):
        return
    text = open(os.path.join(RES, 'ShadowDaggers', 'atlas.png.meta'), encoding='utf-8').read()
    lines = text.split('\n')
    lines[1] = 'guid: ' + uuid.uuid4().hex
    open(at, 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))


def preview_sheet(weapon, sheets, path, cell=(300, 230), cols=9):
    """프레임을 한 장에 늘어놓는다(눈으로 확인용)."""
    rows = []
    for d, clips in sheets.items():
        for name, frames in clips:
            rows += [(d, name, f) for f in (frames[:2] if name == 'Idle' else frames)]
    cw, ch = cell
    sheet = Image.new('RGBA', (cw * cols, ch * math.ceil(len(rows) / cols)), (62, 72, 62, 255))
    for n, (d, name, f) in enumerate(rows):
        view = Image.new('RGBA', (W, H), (62, 72, 62, 255) if n % 2 else (58, 66, 58, 255))
        for layer in ('shadow', 'after', 'back'):
            view.alpha_composite(f['L'][layer])
        view.alpha_composite(f['body'] or body(E['FACE'][d], 'stand'), (f['ax'] - BC // 2, round(f['ay'] - BFOOT - f['hop'])))
        for layer in ('weapon', 'front'):
            view.alpha_composite(f['L'][layer])
        ox, oy = f['ax'] + (60 if d == 'E' else 0), f['ay'] - 30 + (40 if d == 'S' else 0)
        tile = view.crop((ox - cw // 2, oy - ch // 2, ox + cw // 2, oy + ch // 2))
        ImageDraw.Draw(tile).text((3, 2), f'{d} {name} {f["ms"]}', fill=(255, 255, 255, 255))
        sheet.paste(tile, ((n % cols) * cw, (n // cols) * ch))
    sheet.convert('RGB').save(path)
