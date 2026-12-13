"""풍뎅이 떼(사막 떼) 완성형 도트. 크기 0.3 → 뿔~발 약 13px. 반구 등껍질, 짧은 다리 여섯, 금속처럼 반짝이는 금색 껍질과
가장자리 청록 띠, 앞으로 뻗은 작은 뿔. 솟아오를 때 껍질이 열리며 안쪽 날개가 주황빛으로 비친다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 32, 26
G = 22
BX = 15
OUTLINE = style_outline(40)
GOLD = style_ramp(46, 0.62, 0.42, cool=0.04)
TEAL = style_ramp(178, 0.5, 0.36)
LEG = style_ramp(30, 0.3, 0.2)
WING = [hexc('e2782a'), hexc('ffb050'), hexc('ffe2a0')]
SAND = style_ramp(40, 0.34, 0.16)
EYE = hexc('1a140e')


def build(mode='walk', step=0, dy=0, open_=False, burrow=False, heave=0):
    """mode: walk | fly | flip. burrow: 모래 속에서 뿔만. heave: 모래 들썩임 정도."""
    c = Canvas(W, H)
    if burrow:
        c.ellipse(BX, G, 9, 3 + heave, 'm')
        c.poly([(BX + 3, G - 3 - heave), (BX + 7, G - 6 - heave), (BX + 6, G - 2 - heave)], 'h')
        img = render(c, {'m': SAND, 'h': GOLD}, {'m': 0, 'h': 1}, OUTLINE, bias={'m': -0.25, 'h': -0.3})
        pen = Pen(img)
        if heave:
            for x, y in ((BX - 9, G - 3), (BX + 10, G - 4), (BX - 6, G - 6), (BX + 8, G - 7)):
                pen.p(x, y - heave, SAND[4])
        return img, G
    if mode == 'flip':
        c.ellipse(BX, G - 3, 7, 4, 's')
        img = render(c, {'s': GOLD}, {'s': 0}, OUTLINE)
        pen = Pen(img)
        for k, x in enumerate(range(BX - 4, BX + 5, 3)):
            pen.p(x, G - 8 - (k % 2), LEG[1]); pen.p(x, G - 7, LEG[1]); pen.p(x + 1, G - 9 - (k % 2), LEG[1])
        for x in range(BX - 5, BX + 6):
            pen.p(x, G - 6, TEAL[2])
        return img, G
    lift = 6 if mode == 'fly' else 0
    cy = G - 5 - lift + dy
    # 다리 여섯(먼 쪽 셋은 짧게 보임)
    if mode == 'walk':
        legs_far = [(BX - 4, -1), (BX, 1), (BX + 4, -1)]
        legs_near = [(BX - 5, 1), (BX - 1, -1), (BX + 3, 1)]
    else:
        legs_far, legs_near = [], []
    img_legs = []
    # 날개(열림)
    if open_:
        c.poly([(BX - 2, cy - 3), (BX - 12, cy - 8), (BX - 11, cy - 4), (BX - 3, cy)], 'w')
    # 껍질(반구)
    for y in range(H):
        for x in range(W):
            if ((x + 0.5 - BX) / 7.2) ** 2 + ((y + 0.5 - cy) / 5.6) ** 2 <= 1 and y + 0.5 <= cy + 2:
                c.grid[y][x] = 's'
    if open_:
        # 껍질이 들려 열림: 뒤쪽 절반을 위로
        for y in range(H):
            for x in range(W):
                if c.grid[y][x] == 's' and x < BX - 1:
                    c.grid[y][x] = None
        c.poly([(BX - 1, cy - 5), (BX - 7, cy - 9), (BX - 9, cy - 6), (BX - 2, cy - 2)], 's')
        c.poly([(BX - 1, cy - 2), (BX - 6, cy - 1), (BX - 6, cy + 2), (BX - 1, cy + 2)], 'b')
    # 머리와 뿔
    c.ellipse(BX + 7, cy + 0.5, 2.2, 2.0, 'h')
    c.poly([(BX + 7, cy - 1), (BX + 11, cy - 4.5), (BX + 10, cy + 0)], 'h')
    ramps = {'s': GOLD, 'h': GOLD, 'w': [WING[0]] * 2 + [WING[1]] * 2 + [WING[2]] * 2, 'b': far_of(GOLD)}
    img = render(c, ramps, {'w': 0, 'b': 0.5, 's': 1, 'h': 2}, OUTLINE, bias={'s': -0.3, 'h': -0.1})
    pen = Pen(img)
    p = pen.p
    # 청록 가장자리 띠와 금속 반짝임
    for x in range(BX - 7, BX + 7):
        y = round(cy + 1)
        if c.grid[y][x] == 's':
            p(x, y, TEAL[3] if x % 2 else TEAL[2])
    p(BX - 3, round(cy - 3), GOLD[5]); p(BX - 2, round(cy - 4), GOLD[5]); p(BX - 1, round(cy - 4), GOLD[4])
    p(BX + 7, round(cy), EYE)
    # 다리
    for x, ph in legs_far:
        sx = x + step * ph
        for y in range(round(cy + 2), G + 1):
            p(sx + (ph if y > cy + 3 else 0), y, LEG[0])
    for x, ph in legs_near:
        sx = x + step * ph
        for y in range(round(cy + 2), G + 1):
            p(sx + (ph if y > cy + 3 else 0), y, OUTLINE)
    if mode == 'fly':
        for x, y in ((BX - 13, cy), (BX - 15, cy + 3), (BX - 12, cy + 5)):
            p(x, round(y), SAND[4])
    return img, G


POSES = [
    dict(burrow=True),
    dict(burrow=True, heave=0),
    dict(mode='walk', step=1),
    dict(mode='walk', step=-1, dy=-1),
    dict(burrow=True, heave=1),
    dict(mode='walk', open_=True, dy=-1),
    dict(mode='fly', open_=True),
    dict(mode='flip'),
    dict(mode='flip'),
]
if __name__ == '__main__':
    make_enemy('scarab', build, POSES, HERE, anchor_x=BX)
