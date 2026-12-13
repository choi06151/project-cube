"""통통 개구리단(호수 떼) 완성형 도트. 크기 0.5 → 눈~발 약 20px. 거의 공 같은 몸, 긴 뒷다리, 연두 등·크림 배, 볼의 분홍 점,
머리 위로 튀어나온 눈(뿔처럼), 머리에 쓴 연잎. 뛰기 직전 목주머니가 풍선처럼 부풀며 하얗게 빛난다. 입을 꾹 다문 뚱한 얼굴."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 40, 34
G = 30
BX = 19
OUTLINE = style_outline(110)
SKIN = style_ramp(80, 0.52, 0.34)
BELLY = style_ramp(52, 0.30, 0.10)
LEAF = style_ramp(130, 0.44, 0.26)
PINK = hexc('e89aa0')
SAC = hexc('f4f0d8'); SAC_HI = hexc('ffffff')
EYE = hexc('1a1a14')


def build(dy=0, squash=0, legs='sit', sac=0, airborne=0, flat=False, blink=False, leaf_dx=0):
    """legs: sit | hop | jump(뻗음). sac: 목주머니 0~2. flat: 납작하게 눌림."""
    c = Canvas(W, H)
    ry = 6.5 - squash - (2.5 if flat else 0)
    rx = 8 + squash * 0.8 + (3 if flat else 0)
    cy = G - 1 - ry - airborne + dy
    # 뒷다리
    if legs == 'sit':
        c.ellipse(BX - 5, G - 3 - airborne, 4.5, 3.2, 'k')
        c.ellipse(BX - 2, G - 0.6 - airborne, 4, 1.4, 'k')
    elif legs == 'hop':
        c.line([(BX - 4, cy + 3), (BX - 9, cy + 6), (BX - 12, cy + 9)], 'k', 3.2)
    else:
        c.line([(BX - 4, cy + 2), (BX - 10, cy + 4), (BX - 16, cy + 6)], 'k', 3.2)
    # 몸통(공)
    c.ellipse(BX, cy, rx, ry, 'b')
    c.ellipse(BX + 4, cy + 2.5, rx * 0.45, ry * 0.5, 'w')
    # 앞발
    c.ellipse(BX + 5, G - 0.6 - airborne + (0 if legs != 'jump' else -3), 2.4, 1.3, 'k')
    # 튀어나온 눈 둘(뿔처럼)
    c.ellipse(BX + 1, cy - ry + 0.5, 2.6, 2.6, 'e')
    c.ellipse(BX + 6, cy - ry + 1.0, 2.6, 2.6, 'e')
    # 연잎 모자
    c.poly([(BX - 6 + leaf_dx, cy - ry - 1), (BX + 1 + leaf_dx, cy - ry - 4), (BX + 4 + leaf_dx, cy - ry - 1), (BX - 1 + leaf_dx, cy - ry + 1)], 'l')
    # 목주머니
    if sac:
        c.ellipse(BX + 6, cy + 2.5, 2.5 + sac * 1.6, 2.2 + sac * 1.4, 's')
    ramps = {'k': SKIN, 'b': SKIN, 'w': BELLY, 'e': SKIN, 'l': LEAF, 's': BELLY}
    z = {'k': 0, 'b': 1, 'w': 2, 'e': 3, 'l': 4, 's': 5}
    img = render(c, ramps, z, OUTLINE, bias={'w': -0.15, 's': -0.4, 'b': -0.2, 'e': -0.2, 'k': -0.1})
    pen = Pen(img)
    p = pen.p
    # 눈동자
    for ex in (BX + 1, BX + 6):
        ey = round(cy - ry + 0.5 + (0.5 if ex > BX + 3 else 0))
        if blink:
            p(ex - 1, ey, EYE); p(ex, ey, EYE); p(ex + 1, ey, EYE)
        else:
            p(ex, ey, EYE); p(ex + 1, ey, EYE); p(ex, ey - 1, SKIN[5])
    # 볼 분홍, 꾹 다문 입
    p(BX + 4, round(cy), PINK); p(BX + 5, round(cy), PINK)
    for x in range(BX + 3, BX + 8):
        p(x, round(cy + 1), OUTLINE)
    if sac == 2:
        p(BX + 6, round(cy + 1), SAC_HI); p(BX + 7, round(cy + 1), SAC_HI); p(BX + 5, round(cy + 2), SAC_HI)
    # 등 점무늬
    for x, y in ((BX - 4, -2), (BX - 1, -4), (BX - 5, 1)):
        if c.grid[round(cy + y)][x] == 'b':
            p(x, round(cy + y), SKIN[1])
    return img, G


POSES = [
    dict(),
    dict(blink=True, dy=1, squash=0.5),
    dict(legs='hop', airborne=4, squash=-0.5, leaf_dx=-1),
    dict(legs='sit', squash=1),
    dict(sac=1, squash=1),
    dict(sac=2, squash=1.5),
    dict(legs='jump', airborne=9, squash=-1, leaf_dx=-2),
    dict(flat=True),
    dict(flat=True),
]
if __name__ == '__main__':
    make_enemy('plump_frog', build, POSES, HERE, anchor_x=BX)
