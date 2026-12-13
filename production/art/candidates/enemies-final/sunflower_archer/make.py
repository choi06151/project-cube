"""해바라기 사수(초원 사수) 완성형 도트. 크기 1.3 → 꽃잎 끝~뿌리 약 56px. 굵은 줄기 위 접시만 한 꽃 얼굴,
팔 같은 잎 두 장. 씨앗 판의 동그란 눈·삐죽한 입. 쏘기 전 씨앗 판이 주황으로 달아오르고 꽃잎이 뒤로 젖혀진다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 64, 66
G = 62
BX = 30
OUTLINE = style_outline(60)
STEM = style_ramp(105, 0.34, 0.18)
PETAL = style_ramp(46, 0.50, 0.40, cool=0.04)
DISC = style_ramp(24, 0.42, 0.24)
HOT = style_ramp(20, 0.75, 0.45, cool=0.0)
EYE_W = hexc('f4ecd6')
SEED = hexc('f0c860')


def build(face=(0, 0), petals='open', glow=0, leaves=0, sway=0, brow=False, mouth='flat'):
    """petals: open | back(젖힘) | droop(축 처짐). glow: 0 꺼짐 / 1 달아오름 / 2 가장 밝음. leaves: 잎 각도(+ 위로)."""
    c = Canvas(W, H)
    fx, fy = 33 + sway + face[0], 20 + face[1]
    # 뿌리와 흙덩이
    c.ellipse(BX, G - 1, 9, 2.5, 'r')
    # 줄기: 굵게(5px), 위가 얼굴 쪽으로 휜다
    c.line([(BX, G - 2), (BX, 46), (BX + sway * 0.6, 36), (fx - 1, fy + 8)], 's', 5.0)
    # 잎 두 장(팔)
    for side, base in ((-1, 44), (1, 40)):
        a = math.radians(-20 - leaves * 18) if side > 0 else math.radians(200 + leaves * 18)
        tip = (BX + side * 2 + math.cos(a) * 15, base + math.sin(a) * 15)
        mid = (BX + side * 2 + math.cos(a) * 7, base + math.sin(a) * 7 - 3)
        c.poly([(BX + side * 2, base), (mid[0], mid[1] - 3.5), tip, (mid[0], mid[1] + 3.5)], 'l')
    # 꽃잎 고리(얼굴 뒤)
    n = 14
    pr = {'open': 13.5, 'back': 11.0, 'droop': 12.5}[petals]
    for i in range(n):
        a = 2 * math.pi * i / n
        ox, oy = math.cos(a), math.sin(a)
        if petals == 'droop':
            oy = oy * 0.8 + 0.35
        ln = pr + (1.5 if i % 2 else 0)
        sq = 0.82   # 3/4 로 보이게 가로를 줄인다
        tip = (fx + ox * ln * sq, fy + oy * ln)
        base = (fx + ox * 6 * sq, fy + oy * 6)
        c.line([base, tip], 'p' if i % 2 else 'q', 4.2 if petals != 'back' else 3.6)
    # 씨앗 판(얼굴)
    c.ellipse(fx, fy, 7.2 * 0.9, 7.6, 'd')
    ramps = {'r': far_of(DISC), 's': STEM, 'l': STEM, 'p': PETAL, 'q': far_of(PETAL) if petals == 'back' else PETAL, 'd': HOT if glow == 2 else DISC}
    z = {'r': 0, 'l': 1, 's': 2, 'q': 3, 'p': 3.5, 'd': 5}
    img = render(c, ramps, z, OUTLINE, bias={'p': -0.3, 'q': -0.1, 'd': -0.05})
    pen = Pen(img)
    p = pen.p
    # 씨앗 판 무늬: 엇갈린 점
    for y in range(int(fy - 6), int(fy + 7)):
        for x in range(int(fx - 6), int(fx + 7)):
            if c.grid[y][x] == 'd' and (x + y * 2) % 4 == 0:
                p(x, y, (HOT[2] if glow else DISC[1]))
    if glow == 1:
        for y in range(int(fy - 3), int(fy + 4)):
            for x in range(int(fx - 3), int(fx + 4)):
                if c.grid[y][x] == 'd' and (x + y) % 2 == 0:
                    p(x, y, HOT[3])
    # 동그란 눈 두 개(3/4 로 오른쪽이 가깝다), 눈썹, 입
    ex1, ex2, ey = int(fx - 2), int(fx + 3), int(fy - 2)
    for ex, wd in ((ex1, 2), (ex2, 3)):
        for x in range(ex, ex + wd):
            for y in range(ey, ey + 3):
                p(x, y, EYE_W)
        p(ex + wd - 1, ey + 1, OUTLINE); p(ex + wd - 1, ey + 2, OUTLINE)
    if brow:
        for ex, wd in ((ex1, 2), (ex2, 3)):
            p(ex, ey - 2, OUTLINE); p(ex + wd - 1, ey - 1, OUTLINE)
            if wd == 3:
                p(ex + 1, ey - 2, OUTLINE)
    my = int(fy + 3)
    if mouth == 'flat':
        for x in range(int(fx - 1), int(fx + 3)):
            p(x, my, OUTLINE)
        p(int(fx + 3), my - 1, OUTLINE)
    elif mouth == 'o':
        pen.stamp(int(fx), my - 1, ["OO", "OO"], {'O': OUTLINE})
    else:
        for x in range(int(fx - 1), int(fx + 3)):
            p(x, my + (1 if x in (int(fx - 1), int(fx + 2)) else 0), OUTLINE)
    # 줄기 잔털과 잎맥
    for y in range(48, G - 3, 3):
        p(BX - 2, y, STEM[1])
    return img, G


POSES = [
    dict(sway=0),
    dict(sway=1, face=(0, 1)),
    dict(sway=-1, face=(-1, 0)),
    dict(sway=1, face=(1, 0)),
    dict(petals='back', glow=1, brow=True, face=(-1, 1), leaves=1),
    dict(petals='back', glow=2, brow=True, face=(-2, 1), leaves=1, mouth='o'),
    dict(petals='open', glow=1, brow=True, face=(3, 0), leaves=-1, mouth='o'),
    dict(petals='droop', glow=0, face=(1, 4), leaves=-1, mouth='sad'),
    dict(petals='droop', glow=0, face=(1, 4), leaves=-1, mouth='sad'),
]
if __name__ == '__main__':
    make_enemy('sunflower_archer', build, POSES, HERE, anchor_x=BX)
