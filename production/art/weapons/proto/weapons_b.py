"""무기 시제품 뒤 절반: 화산·호수·사막·수정·버섯. 값은 모두 PROVISIONAL(확정 아님)."""
import math

import arts
import facet as fc
from engine import Weapon, Z, fr, hit, w
from moves import GROUND_Z, charge, cos, leads, shoot, shot, sin, swing, thrust, trace, whirl, zone
from weapons_a import icon

PAL = fc.PAL


# ==================== 화산 · 호수 ====================
def EruptGauntlet():
    def punch(right, root, dmg=.7, out=56):
        """한 손을 지르고 다른 손은 몸 앞에 접어 둔다."""
        s = -1 if right else 1
        guard = w(18, -14 * s, Z, 0)
        both = lambda a: [a, guard] if right else [guard, a]
        return [fr(35, both(w(2, 16 * s, Z, 6 * s)), root[0], 'wind'),
                fr(30, both(w(out, 5 * s, Z, 0)), root[1], 'lunge', [('line', ((10, 6 * s, Z), (out + 26, 5 * s, Z), 8, 0)), ('puff', (out + 26, 5 * s, Z, 20, 0))], ghost=3, after=1, shake=2,
                   hits=[hit(out + 44, 36, dmg)]),
                fr(40, both(w(out + 2, 5 * s, Z, 0)), root[1], 'lunge', [('puff', (out + 28, 5 * s, Z, 20, 1)), ('bits', (out + 24, 5 * s, Z, 20, 1))]),
                fr(35, both(w(out - 16, 8 * s, Z, 0)), root[1], 'follow', [('puff', (out + 28, 5 * s, Z + 6, 16, 2))])]
    upper = [fr(90, [w(4, -16, -10, -50), w(16, 16, Z, 0)], 30, 'crouch', [('gather', (6, -16, -8, .3, .2))]),
             fr(35, [w(50, -4, 26, 62), w(16, 16, Z, 0)], 42, 'jump', [('cres', (20, 0, 64, 22, -70, 50, 0, 40)), ('puff', (58, 0, 44, 30, 0))], ghost=3, after=2, shake=5, hop=14,
                hits=[hit(104, 50, 1.8, status='burn', statusSeconds=2.0)]),
             fr(70, [w(46, 0, 48, 80), w(16, 16, 14, 0)], 42, 'jump', [('puff', (60, 0, 56, 34, 1)), ('bits', (58, 0, 40, 28, 1))], hop=20, shake=2),
             fr(60, [w(38, -4, 30, 60), w(16, 14, Z, 0)], 42, 'follow', [('puff', (60, 0, 66, 26, 2))], hop=6)]
    hold = charge(lambda k: [w(-10 - 8 * k, -14, Z, 4), w(22, 14, Z, 0)], 'crouch',
                  lambda i: [('gather', (-12 - 3 * i, -14, Z, .25 + .22 * i, i * .27)), ('puff', (-14, -14, Z, 5 + 3 * i, 0))])
    dash = [fr(30, [w(66, -2, Z, 0), w(10, 14, Z, 0)], 0, 'lunge', [('line', ((-70, 0, Z), (120, 0, Z), 16, 0)), ('puff', (92, 0, Z, 26, 0))], ghost=3, after=3, shake=5),
            fr(70, [w(70, -2, Z, 0), w(10, 14, Z, 0)], 0, 'lunge', [('line', ((-110, 0, Z), (110, 0, Z), 14, 1)), ('puff', (96, 0, Z, 30, 1))], after=1, shake=3),
            fr(50, [w(72, 0, Z, 0), w(10, 14, Z, 0)], 0, 'lunge', shake=7, shots=[trace(0, .02, 86, 0, 78, 2.4, 1, status='burn', statusSeconds=2.5)]),
            fr(110, [w(60, 0, Z, 6), w(14, 14, Z, 0)], 0, 'recoil', shake=3), fr(60, [w(44, -6, Z, 4), w(16, 14, Z, 0)], 0, 'follow')]
    return Weapon('EruptGauntlet', '분화 건틀릿', 'gauntlet', 'volcano', '초근접 폭발 연타 · 홀드 돌진 폭발권', '좌클릭 4연타(마지막 어퍼컷) · 길게 눌렀다 떼면 돌진 폭발권',
                  [(-8, 6, 70, 6, 3, 0), (12, -4, 84, 6, 3, math.pi)], [punch(True, (0, 12)), punch(False, (12, 22)), punch(True, (22, 30), .8, 60), upper], hold + dash,
                  [arts.boom('FistBlast', PAL['volcano'], 66)], length=34, icon=icon('gauntlet_C'), pitch=1.2, heft=1.0, dashPixels=170)


def DragonCannon():
    LAVA = PAL['volcano']
    fx = lambda k: [('puff', (88, 0, Z, 24, k)), *([('bits', (92, 0, Z, 22, k))] if k else [('line', ((60, 0, Z), (130, 0, Z), 10, 0))])]
    s = lambda a, d=1.5: shot(0, 520, 330, 14, .2, fwd=78, angle=a, burst=52, burstDamage=d, burstArt=2, status='burn', statusSeconds=1.5)
    fire = lambda shots, big=0: [*shoot(42, shots, kick=18, big=1 + big, slow=1.6, fx=fx, load=False), fr(110, w(34, 0, Z, 6))]
    hold = charge(lambda k: w(38 - 4 * k, 0, Z + 4 * k, 16 * k), None,
                  lambda i: [('gather', (74, 0, Z + 8 + 4 * i, .3 + .23 * i, i * .27)), ('puff', (74, 0, Z + 8 + 4 * i, 5 + 4 * i, 0))])
    volley = []
    for i, (f, l) in enumerate(((130, 0), (170, -52), (170, 52), (215, 0), (240, -70), (240, 70))):
        odd = i % 2
        # 떨어지는 포탄이 닿으면 터지고, 그 자리에 불바다가 남는다.
        shots = [trace(2, .42, f, l, 46, .9, 2), zone(3, 3.2, 40, .22, f, side=l, delay=.42, pulse=.4, status='burn', statusSeconds=1.0)]
        volley.append(fr(55, w(30 - 6 * odd, (-3, 3)[odd], Z + 6, 22), fx=[('gust', (80, 0, Z + 26, 24, odd, 22)), ('puff', (80, 0, Z + 26, 24 - 4 * odd, odd))], shake=4 - 2 * odd, shots=shots))
    volley.append(fr(140, w(32, 0, Z, 10), fx=[('puff', (78, 0, Z + 24, 18, 2))]))
    return Weapon('DragonCannon', '화룡포', 'cannon', 'volcano', '터지는 화염탄 · 홀드 확산 소이탄', '좌클릭 폭발 포탄 · 길게 눌렀다 떼면 앞을 불바다로 만드는 포격',
                  [(0, 8, 28, 5, 3, 0)], [fire([s(0)]), fire([s(0)]), fire([s(-11, 1.2), s(11, 1.2)], 1)], hold + volley,
                  [arts.flying('Shell', arts.fireball(9), 3), arts.boom('ShellBlast', LAVA, 50), arts.falling_bomb('Bomb'), arts.flames('FirePool', 42)],
                  length=66, rest=38, icon=icon('cannon_A'), pitch=.65, heft=1.4, walkScale=.55, holdSeconds=.7)


def WaveHarpoon():
    wet = dict(status='wet', statusSeconds=3.0)
    base = dict(out=72, tip=132, th=11, dmg=.9, more=wet, extra=[('puff', (134, 0, Z, 16, 0)), ('bits', (134, 0, Z, 24, 0))])
    one, two = thrust((0, 14), 10, **base), thrust((14, 26), -10, quick=True, **base)
    three = swing('harpoon', 100, -80, (26, 36), r=54, R=108, th=26, dmg=1.4, extra=[('bits', (90, -30, 0, 30, 0))], more=wet)
    hold = charge(lambda k: w(-4 - 10 * k, 12, Z + 12, 4), 'crouch')
    none = dict(w(40, 0), look='')
    fly = [fr(35, none, 6, 'lunge', [('line', ((10, 4, Z + 6), (150, 0, Z), 12, 0)), ('puff', (40, 0, Z, 18, 0))], after=1, shake=4,
              shots=[shot(0, 900, 250, 24, .9, fwd=46, height=34, returns=True, **wet)]),
           fr(110, none, 6, 'lunge', [('line', ((40, 4, Z + 6), (170, 0, Z), 12, 1))]), fr(120, none, 6, 'lunge'),
           # 줄을 잡아채 꿴 적을 한꺼번에 끌어온다.
           fr(60, none, 2, 'recoil', [('line', ((270, 0, Z), (50, 0, Z), 14, 0)), ('bits', (120, 0, Z, 30, 0))], after=1, shake=5, hits=[hit(290, 46, .9, pull=230, **wet)]),
           fr(130, none, 0, 'recoil', [('line', ((270, 0, Z), (50, 0, Z), 14, 1)), ('bits', (90, 0, Z, 30, 1))]),
           fr(80, w(30, 6, Z, 20), 0, 'end')]
    return Weapon('WaveHarpoon', '파도 작살', 'harpoon', 'lake', '물보라 찌르기 · 홀드 꿰어 끌어오기', '좌클릭 3단 찌르기 · 길게 눌렀다 떼면 작살을 던져 적을 끌어온다',
                  [(0, 12, 78, 5, 3, 0)], [one, two, three], hold + fly, [arts.harpoon()], length=90, rest=38, icon=icon('harpoon_A'), pitch=1.05, heft=1.0)


def AbyssAnchor():
    L = 'anchor'
    wet = dict(status='wet', statusSeconds=3.0)

    def chained(seq):
        """몸과 닻고리를 사슬로 잇는다."""
        for f in seq:
            a = f['ws'][0]
            f['fx'].insert(0, ('link', ((4, 0, Z), (a['f'] - 36 * cos(a['a']), a['l'] - 36 * sin(a['a']), a['z']), 6)))
        return seq
    base = dict(r=70, R=120, th=34, dmg=1.5, slow=1.6, shake=4, more=wet)
    one = chained(swing(L, 120, -80, (0, 10), extra=[('bits', (90, -40, 0, 34, 0))], **base))
    two = chained(swing(L, -120, 80, (10, 20), extra=[('bits', (90, 40, 0, 34, 0))], **base))
    three = chained(whirl(L, 9, -48, (20, 34), r=72, R=124, cf=24, a0=130, th=34, dmg=.75, every=3, ms=42, fx=lambda i: [('bits', (40, 40 - 10 * i, -10, 40, i % 3, i))], more=wet))
    three.append(fr(90, three[-1]['ws'], 34, 'follow', [('cres', (24, Z, 124, 30, 60, -200, 1, 0))]))
    hold = chained(charge(lambda k: w(0, 0, 58 + 8 * k, 90 + 8 * k), 'crouch', lambda i: [('gather', (0, 0, 74, .3 + .2 * i, i * .27)), ('dust', (0, i % 3))]))
    gone = dict(w(130, 0, 0, -90), look='')
    drop = [fr(35, w(60, 0, 74, 40), 0, 'jump', hop=12, ghost=3),
            fr(45, gone, 4, 'slam', [('puff', (130, 0, -6, 34, 0)), ('ring', (130, 60, 0)), ('bits', (130, 0, 0, 44, 0))], after=2, shake=7,
               hits=[hit(190, 66, 1.8, start=66, **wet)], shots=[zone(0, 3.2, 104, .22, 126, pulse=.4, pull=135, burst=104, burstDamage=1.6, burstArt=2, **wet)]),
            fr(130, gone, 4, 'slam', [('ring', (130, 84, 1)), ('bits', (130, 0, 0, 44, 1))], shake=3), fr(120, gone, 4, 'follow', [('bits', (130, 0, 0, 44, 2))])]
    return Weapon('AbyssAnchor', '심해의 거대 닻', L, 'lake', '느리고 넓은 회전타 · 홀드 소용돌이', '좌클릭 3단 휩쓸기 · 길게 눌렀다 떼면 닻을 꽂아 적을 빨아들인다',
                  [(-4, 16, -90, 5, 2, 0)], [one, two, three], hold + drop,
                  [arts.whirlpool('Whirlpool', 86), arts.boom('WaterBurst', PAL['lake'], 80, smoke=(PAL['lake'][1], PAL['ice'][2]))],
                  length=80, rest=46, icon=icon('anchor_A'), pitch=.6, heft=1.6, holdSeconds=.7)


# ==================== 사막 · 수정 ====================
def CrescentScimitars():
    L = 'scimitar'

    def cut(right, root, R=80):
        """한 자루씩 번갈아 베고, 벤 자리에 모래 잔상이 남아 한 박자 뒤에 다시 벤다."""
        s = 1 if right else -1
        a0, a1 = 110 * s, -60 * s
        flip = leads(L, a0, a1)
        at = lambda a: w(8 + 40 * cos(a), 40 * sin(a), Z, a, flip)
        other = w(20, 22 * s, Z + 4, 120 * s, not flip)
        both = lambda a: [at(a), other] if right else [other, at(a)]
        return [fr(30, both(a0 + 16 * s), root[0], 'wind'),
                fr(30, both(20 * s), root[1], 'cut', [('cres', (8, Z, R, 18, a0, 0, 0, 0))], ghost=3, after=1, shake=1, hits=[hit(R + 10, 58, .55)],
                   shots=[trace(0, .32, 62, 0, 44, .35, 2, height=8)]),
                fr(40, both(a1), root[1], 'cut', [('cres', (8, Z, R, 18, a0, a1, 0, 0))], ghost=2),
                fr(35, both(a1 - 10 * s), root[1], 'follow', [('cres', (8, Z, R, 18, a0, a1, 1, 0))])]
    cross = whirl(L, 6, -60, (44, 66), r=42, R=88, cf=18, a0=120, dmg=.5, every=2, ms=30, blades=2)
    cross[-1]['shots'] = [trace(0, .32, 50 + 40 * i, 0, 48, .5, 2, height=8) for i in range(2)]
    cross.append(fr(60, cross[-1]['ws'], 66, 'follow', [('cres', (18, Z, 88, 18, 60, -200, 1, 0))]))
    hold = charge(lambda k: [w(6, 28, Z, 150 + 60 * k), w(6, -28, Z, -30 + 60 * k)], 'crouch')
    storm = whirl(L, 18, -65, (6, 190), r=46, R=84, cf=0, a0=90, dmg=.38, every=2, ms=30, blades=2, start=-70, half=78,
                  fx=lambda i: [('tornado', (0, -GROUND_Z, 78, 58, i))] + ([('dust', (-10, i % 3))] if i % 2 else []))
    storm.append(fr(70, storm[-1]['ws'], 192, 'follow', [('tornado', (0, -GROUND_Z, 78, 64, 18, 1))]))
    return Weapon('CrescentScimitars', '초승달 쌍곡도', L, 'gold', '유려한 난무와 모래 잔상 · 홀드 모래 회오리', '좌클릭 5단 난무 · 길게 눌렀다 떼면 앞으로 나아가는 회전 베기',
                  [(-12, 4, -70, 7, 4, 0), (12, -2, -110, 7, 3, math.pi)], [cut(True, (0, 12)), cut(False, (12, 24)), cut(True, (24, 34)), cut(False, (34, 44)), cross], hold + storm,
                  [arts.sand_ghost('SandGhost'), arts.slashes('SandSlash', PAL['gold'], 36, 5)], length=46, icon=icon('scimitars2_B'), pitch=1.3, heft=.7)


def EclipseGlaive():
    L = 'glaive'
    base = dict(r=58, R=116, th=26, dmg=1.1, slow=1.2)
    mine = lambda f, l=0: trace(0, 10.0, f, l, 70, 1.5, 2, height=6, mine=True)

    def leave(seq, *shots):
        seq[2]['shots'] = list(shots)
        return seq
    one = leave(swing(L, 115, -70, (0, 12), **base), mine(84, -14))
    two = leave(swing(L, -115, 70, (12, 24), **base), mine(84, 14))
    three = whirl(L, 7, -58, (24, 42), r=58, R=118, th=28, cf=16, a0=130, dmg=.75, every=3, ms=36)
    three.append(fr(80, three[-1]['ws'], 42, 'follow', [('cres', (16, Z, 118, 28, 60, -190, 1, 0))], shots=[mine(66, 40), mine(66, -40), mine(112)]))
    hold = charge(lambda k: w(10, 10, Z + 6, 100 + 60 * k), 'crouch', lambda i: [('gather', (10, 10, Z + 10, .3 + .22 * i, i * .27))])
    end = [fr(40, w(22, 0, 34, 90), 0, 'jump', [('puff', (22, 0, 60, 20, 0)), ('bits', (22, 0, 56, 24, 0))], ghost=2, shake=2),
           # 칼을 거두는 순간 남겨 둔 균열이 모두 터진다. 균열이 없어도 몸 앞은 벤다.
           fr(60, w(-6, 8, Z, 168), 4, 'slam', [('ring', (0, 60, 0)), ('cres', (6, Z, 110, 24, -90, 90, 0, 0))], ghost=3, after=1, shake=8, hits=[hit(118, 80, 1.2)]),
           fr(120, w(-8, 8, Z, 172), 4, 'end', [('ring', (0, 90, 1)), ('cres', (6, Z, 112, 24, -90, 90, 1, 0))], shake=4), fr(120, w(-8, 8, Z, 174), 4, 'stand')]
    return Weapon('EclipseGlaive', '일식의 언월도', L, 'volcano', '균열을 남기는 초승달 베기 · 홀드 일제 폭발', '좌클릭 3단 베기가 균열을 남긴다 · 길게 눌렀다 떼면 균열이 한꺼번에 폭발',
                  [(0, 14, 78, 4, 3, 0)], [one, two, three], hold + end, [arts.crack('EclipseCrack'), arts.boom('EclipseBurst', PAL['volcano'], 62, smoke=(fc.INK, fc.INK2))],
                  length=98, rest=40, icon=icon('glaive2_B'), pitch=.85, heft=1.2, detonate=True)


def ResonantRapier():
    zapped = dict(chain=110)

    def stabs(n, root, dmg):
        out = [fr(35, w(4, 8, Z, 4), root[0], 'wind')]
        for i in range(n):
            l = (-9, 6, -2, 10, -6)[i % 5]
            q = round(root[0] + (root[1] - root[0]) * (i + 1) / n)
            out += [fr(26, w(66 + (i % 2) * 6, l, Z + (i % 3) * 3 - 3, l * .3), q, 'lunge', [('line', ((40, l, Z), (134, l, Z), 6, 0)), ('zap', (110, 170, Z, i, 0, l, l * 3))], ghost=2,
                       after=1 if i == 0 else 0, shake=1, hits=[hit(136, 24, dmg, **zapped)]),
                    fr(24, w(34, l * .5, Z, 0), q, 'follow', [('zap', (110, 170, Z, i + 9, 1, l, l * 3))])]
        return out
    last = thrust((34, 62), 0, out=78, tip=160, th=12, dmg=1.3, extra=[('zap', (130, 210, Z, 3, 0, 0, 30)), ('zap', (130, 210, Z, 5, 0, 0, -30)), ('bits', (150, 0, Z, 24, 0))], more=zapped)
    hold = charge(lambda k: w(-2 - 6 * k, 6, Z + 4, 0), 'crouch', lambda i: [('gather', (40 - 6 * i, 4, Z + 4, .25 + .22 * i, i * .27)), ('zap', (10, 60, Z, i * 3, 1, -10, 14))])
    ray = [fr(35, w(80, 0, Z, 0), 26, 'lunge', [('beam', (110, 360, Z, 13, 0)), ('zap', (110, 340, Z, 1, 0, 0, 20, 16)), ('puff', (112, 0, Z, 20, 0))], ghost=3, after=3, shake=7,
              hits=[hit(366, 26, 2.6, **zapped)]),
           fr(60, w(82, 0, Z, 0), 28, 'lunge', [('beam', (110, 360, Z, 13, 1)), ('zap', (120, 340, Z, 4, 0, 0, -20, 16)), ('bits', (112, 0, Z, 24, 1))], shake=3),
           fr(60, w(78, 0, Z, 0), 28, 'lunge', [('beam', (110, 360, Z, 13, 2)), ('zap', (120, 340, Z, 7, 1, 0, 10, 16))]), fr(80, w(56, 0, Z, 0), 28, 'follow')]
    return Weapon('ResonantRapier', '공명 레이피어', 'rapier', 'crystal', '전류가 번지는 다단 찌르기 · 홀드 관통 광선', '좌클릭 3단 연속 찌르기 · 길게 눌렀다 떼면 관통 광선 찌르기',
                  [(0, 10, -80, 6, 3, 0)], [stabs(3, (0, 16), .42), stabs(4, (16, 34), .4), last], hold + ray, [arts.flash('Current', PAL['crystal'], 24)], length=78,
                  icon=icon('rapier_A'), pitch=1.5, heft=.6, chainArt=1)


def PrismStaff():
    ramps = [PAL['volcano'], PAL['gold'], PAL['grass'], PAL['ice'], PAL['crystal']]
    s = lambda art, a: shot(art, 720, 460, 11, .5, fwd=66, angle=a, bounces=1)
    fx = lambda k: [('gust', (74, 0, Z, 0, k, 15)), ('bits', (74, 0, Z, 12, k))]
    pop = lambda *shots: shoot(40, list(shots), kick=6, slow=.8, fx=fx, load=False)
    hold = charge(lambda k: w(36, 0, Z + 4, 0), None, lambda i: [('gather', (74, 0, Z + 4, .3 + .23 * i, i * .27))])
    bands = [ramps[0][1], ramps[1][2], ramps[2][1], ramps[3][1], ramps[4][1]]
    ray = []
    for i in range(22):
        stage = 0 if i < 19 else i - 19
        strikes = i % 3 == 0 and i < 19
        ray.append(fr(45, w(38 - (i % 2) * 2, 0, Z + 4, 0), fx=[('beam', (76, 372, Z + 4, (15, 18, 16)[i % 3], stage, bands[i % 5:] + bands[:i % 5])),
                                                              ('wring', (92 + (i * 26) % 240, Z + 4, 24, 1)), ('bits', (372, 0, Z + 4, 26, i % 3, i))],
                      shake=2 if strikes else 0, hits=[hit(384, 28, .4, start=40)] if strikes else []))
    ray.append(fr(80, w(36, 0, Z, 6)))
    return Weapon('PrismStaff', '프리즘 스태프', 'prism', 'crystal', '벽에서 꺾이는 광선탄 · 홀드 무지개 광선', '좌클릭 광선탄 연사 · 길게 눌렀다 떼면 무지개 레이저',
                  [(0, 8, 82, 6, 3, 0)], [pop(s(0, 0)), pop(s(2, 4)), pop(s(3, -4)), pop(s(1, -9), s(4, 0), s(0, 9))], hold + ray,
                  [arts.flying(f'Ray{i}', arts.shard(r), 2) for i, r in enumerate(ramps)], length=62, icon=icon('prism_C'),
                  pitch=1.6, heft=.5, walkScale=.85, specialWalkScale=.3, holdSeconds=.7)


# ==================== 버섯 ====================
def MycelScythe():
    L = 'scythe'
    poison = dict(status='poison', statusSeconds=3.0)
    base = dict(r=62, R=134, th=32, dmg=1.3, slow=1.45, shake=3, cf=4, more=dict(pull=70, **poison))
    one = swing(L, 125, -75, (0, 10), **base)
    two = swing(L, -125, 75, (10, 20), **base)
    three = whirl(L, 10, 44, (20, 30), r=64, R=138, th=36, cf=10, a0=-140, dmg=.7, every=3, ms=38, more=dict(pull=70, **poison))
    three.append(fr(100, three[-1]['ws'], 30, 'follow', [('cres', (10, Z, 138, 34, -60, 230, 1, 0))]))
    hold = charge(lambda k: w(-20 - 10 * k, 24, Z - 10, 165, True), 'crouch', lambda i: [('gather', (-30, 20, 0, .3 + .2 * i, i * .27)), ('dust', (-20, i % 3))])
    drag = [fr(40, w(40, 20, -14, 70, True), 10, 'cut', [('cres', (4, -6, 128, 30, 170, 60, 0, 0)), ('dust', (30, 0))], ghost=3, after=1, shake=3),
            fr(40, w(78, -6, -10, -10, True), 18, 'slam', [('cres', (4, -6, 134, 34, 150, -30, 0, 0)), ('puff', (110, 0, 0, 30, 0))], ghost=3, after=2, shake=6, hits=[hit(140, 90, 1.4, **poison)],
               shots=[shot(0, 260, 270, 46, .28, fwd=80, height=4, angle=a, pulse=.35, life=.35, **poison) for a in (-34, -12, 12, 34)]),
            fr(110, w(76, -14, -10, -24, True), 18, 'slam', [('cres', (4, -6, 136, 34, 150, -30, 1, 0)), ('dust', (90, 1))], shake=2), fr(120, w(70, -18, -4, -30, True), 18, 'follow')]
    return Weapon('MycelScythe', '균사 대낫', L, 'mushroom', '적을 쓸어 모으는 초대형 낫질 · 홀드 포자 파동', '좌클릭 3단 쓸어 모으기(중독) · 길게 눌렀다 떼면 퍼지는 맹독 파동',
                  [(-2, 22, 84, 4, 3, 0)], [one, two, three], hold + drag, [arts.cloud('SporeWave', PAL['mushroom'], 34)], length=120, rest=46,
                  icon=icon('scythe_A'), pitch=.7, heft=1.3, holdSeconds=.6)


def SporeTome():
    MU, CR = PAL['mushroom'], PAL['crystal']
    s = lambda a, art=0: shot(art, 330, 380, 13, .42, fwd=48, height=40, angle=a, homing=230, status='poison', statusSeconds=2.0)
    fx = lambda k: [('puff', (54, 0, Z + 10, 12, k)), ('bits', (54, 0, Z + 10, 14, k))]
    book = lambda f, l, z, tilt: dict(w(f, l, z), book=tilt)

    def cast(l, shots):
        """책이 펄럭 튀어 오르며 포자를 뱉는다."""
        return [fr(40, book(34, l, Z + 2, 100)), fr(30, book(40, l, Z + 12, 80), fx=fx(0), ghost=1, shake=1, shots=shots),
                fr(40, book(38, l, Z + 8, 94), fx=fx(1)), fr(45, book(35, l, Z + 4, 90), fx=fx(2))]
    hold = charge(lambda k: book(30, 0, Z + 10 + 10 * k, 90 + 8 * math.sin(k * 12)), None, lambda i: [('gather', (32, 0, Z + 14 + 4 * i, .3 + .2 * i, i * .27))])
    call = [fr(40, book(40, 0, Z + 26, 70), fx=[('puff', (52, 0, Z + 20, 24, 0)), ('line', ((60, 0, Z), (140, 0, Z), 8, 0))], ghost=2, shake=4,
               shots=[zone(2, 5.0, 40, .3, 130, pulse=.45, emit=2, burst=96, burstDamage=2.2, burstArt=4, status='poison', statusSeconds=3.0)]),
            fr(90, book(38, 0, Z + 18, 100), fx=[('puff', (130, 0, -8, 34, 1)), ('ring', (130, 40, 0))], shake=2),
            fr(110, book(36, 0, Z + 10, 92), fx=[('puff', (130, 0, 0, 34, 2)), ('ring', (130, 56, 1))])]
    return Weapon('SporeTome', '포자 마도서', 'tome', 'mushroom', '유도 포자탄 · 홀드 독버섯 포탑', '좌클릭 유도 포자탄 · 길게 눌렀다 떼면 스스로 쏘다 터지는 독버섯',
                  [(0, 10, 90, 5, 5, 0)], [cast(6, [s(16)]), cast(-6, [s(-16)]), cast(0, [s(-34), s(0, 1), s(34)])], hold + call,
                  [arts.flying('Spore', arts.spore(MU), 2), arts.flying('SporeSmall', arts.spore(CR, 4), 2), arts.turret('Turret'), arts.boom('SporeBurst', MU, 76, smoke=(CR[0], CR[1]))],
                  length=36, icon=icon('tome_C'), pitch=1.1, heft=.5, walkScale=.9)


ALL = (EruptGauntlet, DragonCannon, WaveHarpoon, AbyssAnchor, CrescentScimitars, EclipseGlaive, ResonantRapier, PrismStaff, MycelScythe, SporeTome)
