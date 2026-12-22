"""무기 시제품 앞 절반: 공용·초원·숲·설원·빙판. 값은 모두 PROVISIONAL(확정 아님)."""
import math
import os

import arts
import facet as fc
from engine import CANDIDATES, Weapon, Z, fr, hit, looks, w
from moves import charge, cos, leads, shoot, shot, sin, slam, swing, thrust, trace, whirl, zone

PAL = fc.PAL
LOOKS = os.path.join(CANDIDATES, 'weapon-looks-v1')


def icon(name):
    return os.path.join(LOOKS, name + '.png')


# ==================== 공용 2종 ====================
def WindBow():
    """디렉터가 고른 모션 B(돌려 쏘기, candidates/bow-motion-v1)."""
    fore = 12
    WIND = PAL['desert']

    def twirl(l0, l1, spin, fan=(0,)):
        out = []
        for j in range(4):
            u = (j + 1) / 4
            f, l = fore + 30 + 8 * math.sin(math.pi * u), l0 + (l1 - l0) * u
            dx, dy = 18 * math.cos(j * 1.5), 18 * math.sin(j * 1.5)
            out.append(fr(28, w(f, l, Z + 6 * math.sin(math.pi * u), spin * 360 * u, pull=.3 * u),
                          fx=[('line', ((f - dx, l - dy, Z + 4), (f + dx, l + dy, Z + 4), 3, 1))] if j in (1, 2) else [], ghost=3))
        out.append(fr(40, w(fore + 24, l1, Z, 0, pull=1)))
        shots = [shot(0, 900, 420, 12, .75 if len(fan) == 1 else .6, fwd=fore + 36, side=l1, angle=a) for a in fan]
        out.append(fr(30, w(fore + 32, l1, Z, 0), fx=[('gust', (fore + 42, l1, Z, 0, 0, 16))], ghost=1, shake=1, shots=shots))
        out.append(fr(40, w(fore + 26, l1, Z, spin * 12), fx=[('gust', (fore + 36, l1, Z, 0, 1, 16))]))
        return out
    hold = [fr(45, w(fore + 34, 0, Z + 2, k * k * 36), fx=[('wring', (fore + 34, Z + 2, 16 + 3 * k, 0 if k % 2 else 1))], ghost=3 if k else 0) for k in range(5)]
    hold += [fr(70, w(fore + 28, 0, Z + 2, 0, pull=1), fx=[('gather', (fore + 42, 0, Z + 2, .8, k * .3))], shake=1) for k in range(5, 8)]
    gale = []
    for k in range(6):
        fx = []
        if k < 4:
            fx.append(('line', ((34 + k * 30, 0, Z), (290, 0, Z), (12, 9, 7, 5)[k], 0 if k < 2 else 1)))
        fx += [('wring', (df + (k - j) * 4, Z, (14, 20, 25, 28)[k - j] + j * 3, min(2, k - j))) for j, df in enumerate((62, 108, 160)) if 0 <= k - j < 4]
        if k < 3:
            fx.append(('spiral', (36 + k * 14, 250, Z, 15 + 2 * k, k * 1.3, 0 if k < 2 else 1)))
        gale.append(fr((35, 40, 45, 50, 55, 60)[k], w(fore + (34, 28, 25, 26, 27, 27)[k], 0, Z, (0, 14, 18, 12, 6, 0)[k]), fx=fx, ghost=2 if k == 0 else 0,
                       shake=(6, 4, 3, 1, 0, 0)[k], shots=[shot(1, 1300, 620, 22, 3.0, fwd=fore + 40, pierce=99)] if k == 0 else []))
    return Weapon('WindBow', '바람 사냥활', 'bow', 'desert', '걸으며 연사 · 홀드 관통샷', '좌클릭 돌려 쏘기 3연 · 길게 눌렀다 떼면 강풍 관통샷',
                  [(0, 0, 22, 5, 3, 0)], [twirl(-13, 13, 1), twirl(13, -13, -1), twirl(-13, 0, 2, (-8, 8))], hold + gale,
                  [arts.flying('Arrow', arts.arrow(36, (WIND[1], WIND[2], fc.M3), WIND)),
                   arts.flying('BigArrow', arts.arrow(56, (WIND[1], WIND[2], fc.M3), WIND, 6, WIND))],
                  length=50, icon=icon('bow_A'), pitch=1.5, heft=.6, chargeFrames=8, holdSeconds=.6, walkScale=.85)


def StarWand():
    LAKE = PAL['lake']

    def flick(l, shots):
        """지팡이 끝으로 별을 튕긴다."""
        return [fr(45, w(26, l + 14, Z + 8, 60), ghost=1),
                fr(30, w(40, l, Z, -10), fx=[('gust', (74, l, Z, 0, 0, 15)), ('bits', (74, l, Z, 12, 0))], ghost=3, shake=1, shots=shots),
                fr(45, w(38, l - 8, Z - 2, -34), fx=[('bits', (74, l, Z, 12, 1))], ghost=1),
                fr(50, w(34, l - 4, Z, -20), fx=[('bits', (74, l, Z, 12, 2))])]
    s = lambda a, side=0: shot(0, 420, 380, 12, .7, fwd=52, side=side, angle=a, homing=200, burst=10, burstArt=3)
    hold = charge(lambda k: w(26, 0, Z + 10 + 8 * k, 90 - 6 * k), None, lambda i: [('gather', (40, 0, Z + 40, .2 + .25 * i, i * .27))])
    cast = [fr(40, w(28, 0, Z + 24, 100), fx=[('bits', (30, 0, Z + 54, 14, 0))], ghost=2),
            fr(35, w(44, 0, Z, -20), fx=[('gust', (84, 0, Z, 0, 0, 20)), ('ring', (90, 20, 0))], ghost=3, shake=3,
               shots=[zone(1, 1.3, 88, .25, 170, pulse=.25, pull=150, burst=96, burstDamage=2.2, burstArt=4)]),
            fr(70, w(42, 0, Z, -30), fx=[('gust', (84, 0, Z, 0, 1, 20))], shake=1), fr(90, w(38, 0, Z, -20))]
    return Weapon('StarWand', '별빛 마법봉', 'wand', 'lake', '유도 별 · 홀드 끌어당기는 구슬', '좌클릭 유도 별 3연 · 길게 눌렀다 떼면 적을 모아 터뜨리는 별 구슬',
                  [(0, 6, 78, 7, 4, 0)], [flick(6, [s(8)]), flick(-6, [s(-8)]), flick(0, [s(-26), s(0), s(26)])], hold + cast,
                  [arts.flying('Star', arts.star(LAKE, 8), 3), arts.orb('Orb', LAKE, 70), arts.flash('StarHit', LAKE, 20), arts.boom('OrbBurst', LAKE, 74)],
                  length=48, icon=icon('wand_B'), pitch=1.6, heft=.5, walkScale=.85)


# ==================== 초원 · 숲 ====================
def ChainScythes():
    L = 'sickle'

    def pair(a0, a1, root, dmg, R=106):
        """사슬로 이은 두 낫이 앞뒤로 따라 돈다."""
        s = 1 if a1 > a0 else -1
        flip = leads(L, a0, a1)
        out = []
        steps = ((50, a0 - s * 20, 'wind', None), (30, a0 + (a1 - a0) * .5, 'cut', 0), (40, a1, 'cut', 0), (45, a1 + s * 10, 'follow', 1), (40, a1 + s * 14, 'end', 2))
        for i, (ms, a, pose, stage) in enumerate(steps):
            b = a - s * 58
            r = 74 if i else 50
            ws = [w(14 + r * cos(a), r * sin(a), Z, a, flip), w(14 + r * .55 * cos(b), r * .55 * sin(b), Z + 4, b, flip)]
            fx = [] if stage is None else [('cres', (14, Z, R, 24, a0 - s * 12, a + s * 8, stage, 0)), ('cres', (14, Z, R * .62, 14, a0 - s * 50, b + s * 8, stage, 0))]
            out.append(fr(ms, ws, root[0] if i == 0 else root[1], pose, fx, ghost=3 if stage == 0 else 0, after=1 if i == 1 else 0, shake=2 if stage == 0 else 0,
                          hits=[hit(R + 14, 84, dmg)] if i == 1 else []))
        return out
    spin = whirl(L, 8, -50, (30, 44), r=62, R=102, cf=22, a0=130, dmg=.4, every=2, blades=2)
    spin.append(fr(50, spin[-1]['ws'], 44, 'end', [('cres', (22, Z, 102, 22, 100, -160, 1, 0))]))
    ws = lambda k: [w(8, 26, Z + 4, 120 + 200 * k), w(8, -26, Z + 4, -60 + 200 * k)]
    # 특수기: 몸 둘레로 사슬낫을 돌리며 걷는다. 몸은 게임의 걷는 몸 그대로다.
    storm = whirl(L, 24, -45, (0, 0), r=66, R=108, cf=0, a0=90, dmg=.42, every=3, ms=34, blades=2, pose=None, half=108, start=-108,
                  fx=lambda i: [('dust', (0, i % 3))] if i % 4 == 0 else [])
    storm.append(fr(60, storm[-1]['ws'], 0, None, [('cres', (0, Z, 108, 22, 60, -200, 1, 0))]))
    return Weapon('ChainScythes', '수확의 사슬쌍낫', L, 'gold', '넓게 휘몰아치는 회전 · 홀드 이동 회전', '좌클릭 3단 휩쓸기 · 길게 눌렀다 떼면 걸으며 몸 둘레 회전',
                  [(-13, 4, 60, 8, 4, 0), (13, -4, -120, 8, 3, math.pi)], [pair(105, -80, (0, 12), .9), pair(-105, 80, (12, 22), .9), spin],
                  charge(ws) + storm, length=44, rest=38, icon=os.path.join(CANDIDATES, 'chain-scythes-v3', 'icon_B_swirl.png'),
                  chain=True, pitch=1.15, heft=.9, specialWalkScale=.8)


def VineWhip():
    hand = lambda a, z=Z: dict(w(16 + 8 * cos(a), 8 * sin(a), z, a), look='')

    def lash(a0, a1, root, dmg, reach=166):
        """긴 채찍을 후린다. 끝이 늦게 따라오고, 끝에 맞으면 속박된다."""
        s = 1 if a1 > a0 else -1
        plan = ((60, a0 - s * 24, 70 * s, 70, 'wind', None), (35, a0 + (a1 - a0) * .45, 80 * s, reach * .85, 'cut', 0), (45, a1, 40 * s, reach, 'cut', 0),
                (50, a1 + s * 10, -20 * s, reach * .9, 'follow', 1), (45, a1 + s * 14, -50 * s, reach * .6, 'end', 2))
        out = []
        for i, (ms, a, lag, ln, pose, stage) in enumerate(plan):
            fx = [('whip', (a, lag, ln))]
            if stage is not None:
                fx.insert(0, ('cres', (14, Z, reach + 8, 16, a0 - s * 40, a1 if i > 1 else a0 + (a1 - a0) * .3, stage, 0)))
            out.append(fr(ms, hand(a), root[0] if i == 0 else root[1], pose, fx, after=1 if i == 1 else 0, shake=2 if stage == 0 else 0,
                          hits=[hit(120, 90, dmg), hit(reach + 16, 96, dmg * 1.1, start=120, status='root', statusSeconds=.8)] if i == 1 else []))
        return out

    def crack(root):
        """마지막 타: 곧게 뻗어 끝에서 터진다."""
        return [fr(110, hand(150, 20), root[0], 'crouch', [('whip', (170, -60, 60, 24))]),
                fr(35, hand(0), root[1], 'lunge', [('whip', (6, 12, 190)), ('line', ((30, 0, Z), (212, 0, Z), 8, 0)), ('puff', (206, 0, Z, 18, 0))], after=2, shake=5,
                   hits=[hit(222, 34, 1.7, status='root', statusSeconds=1.0)]),
                fr(80, hand(0), root[1], 'lunge', [('whip', (0, 0, 190)), ('line', ((60, 0, Z), (212, 0, Z), 8, 1)), ('bits', (206, 0, Z, 20, 1))], shake=2),
                fr(60, hand(-6), root[1], 'follow', [('whip', (-4, -20, 130)), ('bits', (206, 0, Z, 20, 2))])]
    hold = charge(lambda k: hand(160 + 20 * k, 16), 'crouch', lambda i: [('whip', (165 + 10 * i, -90, 60 + 6 * i, 18)), ('gather', (0, 0, 24, .15 * i + .1, i * .27))])
    yank = [fr(35, hand(0), 0, 'lunge', [('whip', (0, 10, 236)), ('line', ((30, 0, Z), (262, 0, Z), 8, 0))], after=1, shake=3, hits=[hit(266, 46, .8, status='root', statusSeconds=.3)]),
            fr(60, hand(0), 0, 'lunge', [('whip', (0, 0, 240)), ('bits', (250, 0, Z, 20, 0))]),
            fr(40, hand(150, 16), -4, 'recoil', [('whip', (30, 160, 170)), ('line', ((250, 0, Z), (60, 0, Z), 12, 0))], after=2, shake=6,
               hits=[hit(266, 60, 1.6, pull=200, status='stagger', statusSeconds=.7)]),
            fr(90, hand(165, 14), -6, 'recoil', [('whip', (150, 80, 100)), ('line', ((250, 0, Z), (60, 0, Z), 12, 1)), ('dust', (60, 0))], shake=2),
            fr(60, hand(170, 10), -6, 'end', [('whip', (165, 60, 70))])]
    return Weapon('VineWhip', '가시 덩굴채찍', 'whip', 'forest', '긴 후리기(끝에 맞으면 속박) · 홀드 낚아채기', '좌클릭 3단 후리기 · 길게 눌렀다 떼면 적을 앞으로 낚아채기',
                  [(0, 2, 66, 8, 3, 0)], [lash(80, -60, (0, 6), .7), lash(-80, 60, (6, 12), .7), crack((12, 18))], hold + yank,
                  length=40, icon=icon('whip_A'), pitch=1.35, heft=.8)


def MoonBow():
    CR = PAL['crystal']
    s = lambda a, d, art=0: shot(art, 1100, 500, 12, d, fwd=48, angle=a, pierce=1)
    aim = lambda shots, big=0: [fr(60, w(30, 0, Z, 0, pull=.5), fx=[('gather', (52, 0, Z, .1 + .2 * big, .2))]), *shoot(36, shots, muzzle=16, big=big, slow=1.15)]
    hold = charge(lambda k: w(26, 0, Z + 6 + 14 * k, 60 * k, pull=k), None, lambda i: [('gather', (32, 0, Z + 16 + 10 * i, .2 + .2 * i, i * .27))])
    rain = [fr(40, w(22, 0, Z + 26, 74), fx=[('gust', (30, 0, Z + 40, 70, 0, 26)), ('bits', (30, 0, Z + 60, 26, 0))], ghost=2, shake=4,
               shots=[zone(2, .55, 34, 1.6, 110 + 26 * i, side=(0, 34, -34, 18, -18, 0)[i], delay=.24, seek=330, seekIndex=i) for i in range(6)]),
            fr(90, w(22, 0, Z + 22, 80), fx=[('bits', (30, 0, Z + 80, 26, 1))], shake=1), fr(110, w(24, 0, Z + 16, 70), fx=[('bits', (30, 0, Z + 96, 26, 2))])]
    head = (CR[1], CR[2], fc.M3)
    return Weapon('MoonBow', '달빛 장궁', 'moonbow', 'crystal', '빠른 관통 화살 · 홀드 화살비', '좌클릭 달빛 화살 · 길게 눌렀다 떼면 가까운 적 머리 위로 화살비',
                  [(0, 8, 14, 5, 3, 0)], [aim([s(0, 1.1)]), aim([s(0, 1.1)]), aim([s(-7, .8, 1), s(0, .9, 1), s(7, .8, 1)], 1)], hold + rain,
                  [arts.flying('MoonArrow', arts.arrow(44, head, CR, 4.6, PAL['snow'])), arts.flying('MoonArrowBig', arts.arrow(52, head, CR, 6, PAL['snow'])),
                   arts.arrow_rain('MoonRain')],
                  length=70, rest=38, icon=icon('moonbow_A'), pitch=1.3, heft=.8, walkScale=.7)


# ==================== 설원 · 빙판 ====================
def FrostChakram():
    away = lambda: dict(w(44, 0), look='')
    cold = dict(status='slow', statusSeconds=1.2)

    def toss(side, shots, big=0):
        return [fr(50, w(8, 26 * side, Z, 120 * side), ghost=1),
                fr(30, w(40, 8 * side, Z, 0), fx=[('cres', (10, Z, 56, 14, 90 * side, -10 * side, 0, 0)), ('gust', (56, 0, Z, 0, 0, 16))], ghost=3, shake=1 + big, shots=shots),
                fr(60, away(), fx=[('cres', (10, Z, 56, 14, 90 * side, -10 * side, 1, 0))]), fr(110, away()), fr(110, away())]
    s = lambda a, curve: shot(0, 520, 210, 26, .75, fwd=40, height=30, angle=a, curve=curve, returns=True, **cold)
    hold = charge(lambda k: w(34, 0, Z + 14, 720 * k * k), None, lambda i: [('wring', (34, Z + 14, 22 + 4 * i, i % 2)), ('gather', (34, 0, Z + 14, .2 + .2 * i, i * .3))])
    throw = [fr(35, w(48, 0, Z, 0), fx=[('gust', (70, 0, Z, 0, 0, 24)), ('line', ((30, 0, Z), (140, 0, Z), 10, 0))], ghost=3, shake=4,
                shots=[shot(1, 620, 170, 54, .32, fwd=44, height=24, life=2.6, returns=True, pulse=.22, **cold)]),
             fr(80, away(), fx=[('line', ((60, 0, Z), (150, 0, Z), 10, 1))]), fr(120, away()), fr(120, away())]
    return Weapon('FrostChakram', '서리 차크람', 'chakram', 'ice', '휘어 돌아오는 투척 · 홀드 머무는 톱날', '좌클릭 왕복 투척 · 길게 눌렀다 떼면 앞에 머무는 눈보라 톱날',
                  [(0, 6, 0, 60, 4, 0)], [toss(1, [s(28, -75)]), toss(-1, [s(-28, 75)]), toss(1, [s(34, -90), s(-34, 90)], 1)], hold + throw,
                  [arts.spinning('Chakram', 'chakram'), arts.sawblade('Sawblade')], length=44, icon=icon('chakram_A'), pitch=1.4, heft=.7, walkScale=.8)


def YetiHammer():
    L = 'hammer'
    base = dict(r=46, R=96, th=30, dmg=1.4, slow=1.5, shake=3, more=dict(status='stagger', statusSeconds=.4))
    one = swing(L, 105, -60, (0, 12), extra=[('bits', (80, -30, 0, 26, 0))], **base)
    two = swing(L, -105, 60, (12, 22), extra=[('bits', (80, 30, 0, 26, 0))], **base)
    three = slam((22, 34), 74, 2.6, 66, dict(status='stagger', statusSeconds=.9))
    hold = charge(lambda k: w(-6 - 6 * k, 0, 44 + 8 * k, 118 + 14 * k), 'crouch', lambda i: [('gather', (-14, 0, 78, .2 + .25 * i, i * .27)), ('dust', (0, i % 3))])
    waves = [fr(30, w(40, 0, 46, 46), 4, 'jump', hop=16, ghost=3)]
    for k, sides in enumerate(((0,), (-34, 34), (-68, 0, 68))):
        # 부채꼴로 벌어지는 가시 줄. 멀수록 넓다.
        row = [zone(k, .5, 40 + 8 * k, 1.3, 80 + k * 66, side=s, status='slow', statusSeconds=1.5) for s in sides]
        fx = [('cres', (4, 20, 108, 24, 100, 0, 0, 40)), ('ring', (74, 40, 0))] if k == 0 else [('ring', (74, 40 + 16 * k, k))]
        waves.append(fr(100, w(74, 0, -8, -14), 6, 'slam', fx, ghost=3 if k == 0 else 0, after=2 if k == 0 else 0, shake=6 - k,
                        hits=[hit(130, 60, 2.0, start=20, status='stagger', statusSeconds=.8)] if k == 0 else [], shots=row))
    waves.append(fr(120, w(72, 0, -6, -12), 6, 'follow', [('dust', (74, 1))]))
    return Weapon('YetiHammer', '설인의 대망치', L, 'ice', '묵직한 휘두르기와 내려찍기 · 홀드 얼음 가시 3파', '좌클릭 3단 강타 · 길게 눌렀다 떼면 앞으로 뻗는 얼음 가시',
                  [(-2, 14, -84, 4, 2, 0)], [one, two, three], hold + waves, [arts.ice_spikes(f'Spikes{k}', 24 + 5 * k, 50 + 8 * k) for k in range(3)],
                  length=86, rest=40, icon=icon('hammer_A'), pitch=.7, heft=1.5, holdSeconds=.7)


def IceKatana():
    L = 'katana'
    base = dict(r=44, R=98, th=15, slow=.8)
    one = swing(L, 120, -70, (0, 22), dmg=.8, **base)
    two = swing(L, -120, 70, (22, 44), dmg=.8, **base)
    three = swing(L, 70, -120, (44, 70), dmg=.9, tilt=24, **base)
    four = [fr(90, w(-14, 14, Z, 172), 70, 'crouch', charge=.6),
            fr(30, w(74, -10, Z, -8), 112, 'lunge', [('line', ((-40, 0, Z), (136, 0, Z), 11, 0)), ('dust', (0, 0))], ghost=3, after=3, shake=4, hits=[hit(136, 34, 1.6, start=-50)]),
            fr(70, w(78, -14, Z, -20), 114, 'lunge', [('line', ((-20, 0, Z), (136, 0, Z), 9, 1)), ('bits', (60, 0, Z, 26, 0))], after=1),
            fr(60, w(66, -18, Z, -40), 114, 'follow', [('bits', (60, 0, Z, 26, 2))])]
    hold = charge(lambda k: w(-10 - 4 * k, 12, Z - 2, 176), 'crouch')
    dash = [fr(30, w(56, -12, Z, -10), 0, 'lunge', [('line', ((-60, 0, Z), (120, 0, Z), 13, 0)), ('dust', (0, 0))], ghost=3, after=3, shake=4),
            fr(110, w(58, -14, Z, -18), 0, 'lunge', [('line', ((-150, 0, Z), (110, 0, Z), 9, 1))], after=1),
            # 달려온 길에 가는 빛줄기를 남기고, 잠시 뒤 한꺼번에 벤다.
            fr(60, w(40, 8, Z, 60), 0, 'follow', shots=[trace(0, .55 + .03 * i, -30 - 48 * i, (10, -10)[i % 2], 52, 1.5, 2) for i in range(5)]),
            fr(130, w(6, 14, Z, 150), 0, 'end'), fr(130, w(-8, 14, Z, 174), 0, 'stand', [('bits', (-8, 10, Z, 10, 0))], shake=1)]
    return Weapon('IceKatana', '빙상 발도검', L, 'ice', '미끄러지는 4연 참격 · 홀드 질주 일섬', '좌클릭 4단 참격 · 길게 눌렀다 떼면 질주한 길이 뒤늦게 베인다',
                  [(0, 10, -76, 6, 3, 0)], [one, two, three, four], hold + dash, [arts.line_crack('Trace', PAL['ice']), arts.slashes('IceSlash', PAL['ice'], 46)],
                  length=80, icon=icon('katana_A'), pitch=1.25, heft=.8, dashPixels=230)


def DragonSpear():
    base = dict(out=78, tip=146, th=10, dmg=.9)
    one, two = thrust((0, 12), 8, **base), thrust((12, 24), -8, quick=True, **base)
    three = swing('dragonspear', 90, -70, (24, 32), r=58, R=118, th=18, dmg=1.0)
    four = thrust((32, 58), 0, out=92, tip=176, th=15, dmg=1.7, half=28, extra=[('puff', (170, 0, Z, 16, 0)), ('dust', (20, 0))], more=dict(status='slow', statusSeconds=1.0))
    hold = charge(lambda k: w(30 - 8 * k, 0, Z + 2, 0), 'crouch', lambda i: [('gather', (68 - 6 * i, 0, Z + 2, .2 + .27 * i, i * .27))])
    line = []
    for i in range(12):
        f = 34 - (i % 2) * 2
        strikes = i % 2 == 0 and i < 10
        line.append(fr(45, w(f, 0, Z + 2, 0), -min(8, i), 'recoil', [('breath', (f + 40, 300, Z + 2, 26, i, 0 if i < 9 else 1 if i < 11 else 2))], shake=3 if strikes else 0,
                       hits=[hit(306, 34, .42, start=20, status='freeze' if i == 8 else 'slow', statusSeconds=1.1)] if strikes else []))
    line.append(fr(80, w(36, 0, Z, 0), -8, 'follow', [('bits', (90, 0, Z, 24, 2))]))
    return Weapon('DragonSpear', '빙룡의 창', 'dragonspear', 'ice', '긴 직선 찌르기 · 홀드 동결 숨결', '좌클릭 4단 찌르기 · 길게 눌렀다 떼면 일직선 동결 브레스',
                  [(0, 14, 80, 4, 3, 0)], [one, two, three, four], hold + line, length=100, rest=38, icon=icon('dragonspear_A'), pitch=1.0, heft=1.0, holdSeconds=.6)


ALL = (WindBow, StarWand, ChainScythes, VineWhip, MoonBow, FrostChakram, YetiHammer, IceKatana, DragonSpear)
