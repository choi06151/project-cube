"""불씨 도깨비(화산 떼) 완성형 도트. 크기 0.4 → 불꽃 끝~발 약 20px. 숯덩이 같은 검은 몸, 짧은 팔다리, 머리 위 불꽃 머리카락
(주황→끝이 노랑), 흰 점 눈 둘, 귀까지 찢어진 초승달 입, 이마의 작은 뿔. 달라붙기 직전 온몸이 하얗게 달아오르고 불꽃이 길어진다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 36, 36
G = 32
BX = 17
OUTLINE = style_outline(260)
CHAR = style_ramp(262, 0.26, 0.10, values=(0.13, 0.20, 0.28, 0.37, 0.48, 0.60))
HOTB = style_ramp(30, 0.40, 0.10, cool=0.0, values=(0.50, 0.64, 0.76, 0.86, 0.93, 0.98))
FLAME = [hexc('c83a1e'), hexc('ee6a24'), hexc('ffa338'), hexc('ffd860'), hexc('fff6c0')]
EYE = hexc('fff6e6')
MOUTH = hexc('ff8a3a')


def build(dy=0, squash=0, limbs='down', flame=0, hot=False, sit=False, flick=0):
    """squash: 웅크림(+) / 늘어남(-). limbs: down | up | spread. flame: 0 보통 / 1 김 / 2 아주 김 / -1 작게."""
    c = Canvas(W, H)
    ry = 6.2 - squash * 0.8
    rx = 6.4 + squash * 0.6
    cy = G - 3 - ry + dy - (0 if not sit else -1)
    # 다리
    if limbs == 'spread':
        c.line([(BX - 3, cy + 4), (BX - 7, cy + 8)], 'k', 2.6)
        c.line([(BX + 3, cy + 4), (BX + 7, cy + 8)], 'k', 2.6)
    elif sit:
        c.line([(BX - 2, cy + 5), (BX + 4, cy + 6)], 'k', 2.6)
    else:
        c.line([(BX - 2, cy + 5), (BX - 2, G - 0.5)], 'k', 2.6)
        c.line([(BX + 2, cy + 5), (BX + 3, G - 0.5)], 'k', 2.6)
    # 몸(공)
    c.ellipse(BX, cy, rx, ry, 'b')
    # 팔
    A = {'down': [((BX - 5, cy + 1), (BX - 8, cy + 4)), ((BX + 5, cy + 1), (BX + 8, cy + 4))],
         'up': [((BX - 5, cy - 1), (BX - 8, cy - 5)), ((BX + 5, cy - 1), (BX + 8, cy - 5))],
         'spread': [((BX - 5, cy), (BX - 10, cy - 2)), ((BX + 5, cy), (BX + 10, cy - 2))]}[limbs]
    for a, b in A:
        c.line([a, b], 'k', 2.6)
    # 뿔
    c.poly([(BX + 1, cy - ry + 1), (BX + 3, cy - ry - 2.5), (BX + 3.5, cy - ry + 1)], 'a')
    ramps = {'k': HOTB if hot else CHAR, 'b': HOTB if hot else CHAR, 'a': HOTB if hot else CHAR}
    img = render(c, ramps, {'k': 0, 'b': 1, 'a': 2}, OUTLINE, bias={'b': -0.1})
    pen = Pen(img)
    p = pen.p
    # 불꽃 머리카락: 몸 위로 혀 셋
    fl = 8 + flame * 3
    top = cy - ry
    for k, (ox, h) in enumerate(((-3, 0.6), (0, 1.0), (3, 0.75))):
        hh = max(2, round(fl * h))
        sway = round(math.sin(flick + k * 1.7) * 1.2)
        for i in range(hh):
            t = i / max(1, hh - 1)
            w = 1 if t < 0.55 else 0
            x0 = BX + ox + round(sway * t)
            y = round(top + 1 - i)
            col = FLAME[min(4, int(t * 4) + (1 if hot else 0))]
            for x in range(x0 - w, x0 + w + 1):
                p(x, y, col)
            p(x0 - w - 1, y, FLAME[0]) if w > 0 else None
    # 숯 무늬, 눈, 입
    if not hot:
        for x, y in ((BX - 4, cy + 2), (BX - 3, cy + 3), (BX + 4, cy - 2), (BX - 1, cy + 4)):
            p(x, round(y), FLAME[0])
    ex, ey = BX + 1, round(cy - 1)
    p(ex, ey, EYE); p(ex + 3, ey, EYE)
    for x in range(BX - 2, BX + 6):
        yy = round(cy + 2 + (1 if BX < x < BX + 4 else 0))
        p(x, yy, MOUTH if not hot else FLAME[1])
    if hot:
        for x, y in ((BX - 9, cy - 6), (BX + 9, cy - 7), (BX - 8, cy + 6), (BX + 10, cy + 4)):
            p(x, round(y), FLAME[4])
    return img, G


POSES = [
    dict(limbs='down', flick=0),
    dict(limbs='up', dy=-3, squash=-1, flick=1.5),
    dict(limbs='up', dy=-5, squash=-1, flick=0.6),
    dict(limbs='down', squash=1, flick=2.4),
    dict(limbs='down', squash=2, hot=True, flame=1, flick=0.3),
    dict(limbs='down', squash=2, hot=True, flame=2, flick=1.8),
    dict(limbs='spread', dy=-6, squash=-1, hot=True, flame=1),
    dict(limbs='down', sit=True, flame=-1, squash=1),
    dict(limbs='down', sit=True, flame=-1, squash=1),
]
if __name__ == '__main__':
    make_enemy('ember_imp', build, POSES, HERE, anchor_x=BX)
