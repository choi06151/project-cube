"""무기 시제품이 나눠 쓰는 동작 조각: 휘두르기·찌르기·내려찍기·돌기·모으기·쏘기.

거리는 도트, 각도는 겨눈 쪽 기준 도(양수는 화면 반시계). 값은 모두 PROVISIONAL(확정 아님).
"""
import math

from engine import Z, fr, hit, looks, w

GROUND_Z = 26        # 몸 가운데에서 땅까지


def cos(a):
    return math.cos(math.radians(a))


def sin(a):
    return math.sin(math.radians(a))


def leads(look, a0, a1):
    """날이 휘두르는 쪽을 보게 뒤집어야 하는가."""
    return (a1 - a0) * looks.LOOKS[look][4] < 0


# ---------- 근접 ----------
def swing(look, a0, a1, root, r=46, R=92, th=20, dmg=1.0, slow=1.0, tilt=0, cf=8, shake=2, extra=(), half=None, reach=0, more=None):
    """몸 앞에서 크게 휘두르기. root=(시작, 끝) 전진."""
    s = 1 if a1 > a0 else -1
    flip = leads(look, a0, a1)
    at = lambda a, z=Z: w(cf + r * cos(a), r * sin(a), z + tilt * sin(a), a, flip)
    mid = a0 + (a1 - a0) * .5
    p, q = root
    return [
        fr(round(50 * slow), at(a0 - s * 22, Z + 4), p, 'wind'),
        fr(30, at(mid), q, 'cut', [('cres', (cf, Z, R, th, a0 - s * 10, mid + s * 14, 0, tilt))], ghost=3, after=1, shake=shake,
           hits=[hit(R + cf + reach, half or R * .72, dmg, **(more or {}))]),
        fr(40, at(a1), q, 'cut', [('cres', (cf, Z, R + 2, th, a0, a1 + s * 6, 0, tilt)), *extra], ghost=3, shake=shake),
        fr(round(45 * slow), at(a1 + s * 8), q, 'follow', [('cres', (cf, Z, R + 2, th, a0, a1 + s * 6, 1, tilt))], ghost=1),
        fr(round(40 * slow), at(a1 + s * 12), q, 'end', [('cres', (cf, Z, R + 2, th, a0, a1 + s * 6, 2, tilt))]),
    ]


def thrust(root, l=0, out=62, tip=120, th=9, dmg=1.0, quick=False, extra=(), angle=0, half=20, more=None):
    """찌르기. quick 이면 당김이 짧다."""
    p, q = root
    k = .6 if quick else 1
    return [
        fr(round(45 * k), w(6, l * 1.4 + 6, Z, angle + 5), p, 'wind'),
        fr(30, w(out, l, Z, angle), q, 'lunge', [('line', ((out - 20, l, Z), (tip + 14, l, Z), th, 0)), *extra], ghost=3, after=1, shake=2,
           hits=[hit(tip + 10, half, dmg, **(more or {}))]),
        fr(round(45 * k), w(out + 5, l, Z, angle), q, 'lunge', [('line', ((out + 10, l, Z), (tip + 18, l, Z), th, 1))]),
        fr(round(45 * k), w(out - 22, l, Z, angle), q, 'follow', ghost=1),
    ]


def slam(root, dist=70, dmg=2.0, R=54, more=None):
    """머리 위로 들어 올렸다가 내리찍기."""
    p, q = root
    return [
        fr(110, w(-4, 0, 50, 112), p, 'jump', hop=14, ghost=1),
        fr(30, w(dist * .55, 0, 46, 46), (p + q) // 2, 'jump', hop=8, ghost=3),
        fr(45, w(dist, 0, -8, -14), q, 'slam', [('cres', (4, 20, dist + 34, 22, 100, 0, 0, 40)), ('ring', (dist, R * .7, 0)), ('bits', (dist, 0, -12, R * .7, 0))],
           ghost=3, after=2, shake=6, hits=[hit(dist + R, R, dmg, start=dist - R, **(more or {}))]),
        fr(110, w(dist, 0, -8, -14), q, 'slam', [('ring', (dist, R, 1)), ('bits', (dist, 0, -12, R * .7, 1)), ('dust', (dist, 0))], shake=4),
        fr(70, w(dist - 4, 0, -5, -10), q, 'follow', [('ring', (dist, R * 1.2, 2)), ('dust', (dist, 1))]),
    ]


def whirl(look, n, step, root, r=48, R=94, th=22, cf=10, a0=100, dmg=.5, every=2, ms=32, fx=None, pose='cut', half=None, more=None, blades=1, start=-10):
    """날을 뻗은 채 계속 돌기. step 은 프레임마다 도는 각도(음수면 시계)."""
    out = []
    flip = leads(look, 0, step)
    p, q = root
    lag = -1 if step > 0 else 1
    for i in range(n):
        angles = [a0 + step * i + k * 360 / blades for k in range(blades)]
        ws = [w(cf + r * cos(a), r * sin(a), Z, a, flip) for a in angles]
        waves = [('cres', (cf, Z, R, th, a + lag * 150, a, 0, 0)) for a in angles]
        strikes = i % every == 0
        out.append(fr(ms, ws, round(p + (q - p) * i / max(1, n - 1)), pose, waves + (fx(i) if fx else []), ghost=2, after=1 if i % 3 == 0 else 0,
                      shake=2 if strikes else 0, hits=[hit(R + cf, half or R * .8, dmg, start=start, **(more or {}))] if strikes else []))
    return out


def charge(ws, pose='crouch', fx=None, n=4):
    """길게 누르는 동안 보이는 프레임. ws(k) 는 0~1 진행의 무기 자리."""
    return [fr(110, ws(i / (n - 1)), 0, pose, fx(i) if fx else [], charge=None if fx else (.15, .45, .8, .95)[i], shake=i // 2) for i in range(n)]


# ---------- 원거리(걸으며 쏜다: 몸은 굽지 않는다) ----------
def shoot(fwd, shots, kick=8, muzzle=30, big=0, slow=1.0, fx=None, load=True):
    fx = fx or (lambda k: [('gust', (fwd + muzzle, 0, Z, 0, k, 14 + big * 6))])
    return [fr(round(45 * slow), w(fwd - 5, 0, Z, 0, pull=1 if load else 0)),
            fr(30, w(fwd + 4, 0, Z, 0), fx=fx(0), ghost=1, shake=1 + big * 2, shots=shots),
            fr(round(40 * slow), w(fwd - kick, 0, Z + 2, 8), fx=fx(1), shake=big),
            fr(round(45 * slow), w(fwd - kick * .4, 0, Z, 3), fx=fx(2))]


def shot(art, speed, reach, radius, dmg, fwd=34, height=38, **more):
    """날아가는 것."""
    return dict(art=art, speed=speed, range=reach, radius=radius, damage=dmg, forward=fwd, height=height, **more)


def zone(art, life, radius, dmg, fwd, height=0, **more):
    """그 자리에 머무는 것."""
    return dict(art=art, speed=0, life=life, radius=radius, damage=dmg, forward=fwd, height=height, **more)


def trace(art, life, fwd, side, burst, dmg, burst_art, height=0, **more):
    """맞히지 않고 있다가 끝날 때 터지는 것."""
    return zone(art, life, 0, 0, fwd, height, side=side, burst=burst, burstDamage=dmg, burstArt=burst_art, **more)
