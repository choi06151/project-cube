"""질주 타조(사막 돌격) 완성형 도트. 크기 1.5 → 머리~발 약 64px. 긴 목·긴 다리가 실루엣의 전부, 몸통은 둥근 깃털 뭉치.
검은 몸 깃털, 흰 꼬리와 날개 끝, 분홍 맨살 목과 다리, 얼굴 절반만 한 큰 눈과 긴 속눈썹, 굵고 누런 발톱 둘. 달리기 전 눈이 붉게 빛난다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 90, 76
G = 72
BX = 40
OUTLINE = style_outline(300)
FEATHER = style_ramp(262, 0.22, 0.10, values=(0.13, 0.20, 0.28, 0.38, 0.50, 0.64))
WHITE = style_ramp(40, 0.10, 0.03, values=(0.46, 0.60, 0.72, 0.82, 0.90, 0.96))
PINK = style_ramp(352, 0.44, 0.28)
CLAW = hexc('d8b860')
EYE_W = hexc('fff8ee'); EYE = hexc('1a1418'); RED = hexc('ff3a2a')
SAND = style_ramp(40, 0.34, 0.16)


def build(neck='up', legs='stand', step=0, dy=0, red=False, dust=0, blink=False, sit=False):
    """neck: up | forward(달리기) | buried(모래에 박음). legs: stand | walk | run | scrape | sit."""
    c = Canvas(W, H)
    by = 34 + dy + (14 if sit else 0)
    hipx = 36
    # 다리(분홍, 두 마디, 발목이 뒤로)
    def leg(top, knee, foot, ch):
        c.line([top, knee, foot], ch, 3.4)
        c.poly([(foot[0] - 1, foot[1] - 1), (foot[0] + 6, foot[1] - 1), (foot[0] + 6, foot[1] + 1), (foot[0] - 1, foot[1] + 1)], ch)
    LG = {
        'stand': [((34, by + 6), (38, by + 20), (34, G - 1)), ((40, by + 6), (44, by + 20), (41, G - 1))],
        'walk': [((34, by + 6), (40 + step, by + 19), (36 + step * 3, G - 1)), ((40, by + 6), (42 - step, by + 20), (40 - step * 3, G - 1 - max(0, -step)))],
        'run': [((34, by + 6), (24, by + 16), (14, by + 22)), ((40, by + 6), (52, by + 16), (62, G - 2))],
        'scrape': [((34, by + 6), (38, by + 20), (34, G - 1)), ((40, by + 6), (46, by + 18), (40 + step * 4, G - 3))],
        'sit': [((34, by + 4), (44, by + 8), (54, by + 10)), ((40, by + 4), (50, by + 9), (60, by + 12))],
    }[legs]
    leg(*LG[0], 'f')
    # 몸통: 둥근 깃털 뭉치
    c.ellipse(36, by, 15, 10, 'b')
    # 꼬리 깃(흰)
    c.poly([(22, by - 4), (14, by - 10), (12, by - 3), (16, by + 2), (23, by + 3)], 't')
    # 목과 머리
    if neck == 'up':
        pts = [(46, by - 4), (50, by - 14), (52, by - 26)]
        hx, hy = 54, by - 28
    elif neck == 'forward':
        pts = [(48, by - 2), (58, by - 6), (68, by - 8)]
        hx, hy = 71, by - 9
    else:
        pts = [(48, by - 2), (56, by + 8), (60, G - 6)]
        hx, hy = 61, G - 3
    c.line(pts, 'n', 3.6)
    if neck != 'buried':
        c.ellipse(hx, hy, 4.5, 4, 'h')
        c.poly([(hx + 3, hy - 1), (hx + 9, hy + 1), (hx + 3, hy + 2.5)], 'k')
    else:
        c.ellipse(hx, G - 1, 7, 2.5, 'm')
    # 가까운 다리, 가까운 날개
    leg(*LG[1], 'g')
    c.poly([(30, by - 6), (46, by - 5), (44, by + 4), (32, by + 4)], 'w')
    ramps = {'f': far_of(PINK), 'b': FEATHER, 't': WHITE, 'n': PINK, 'h': PINK, 'k': PINK, 'g': PINK, 'w': FEATHER, 'm': SAND}
    z = {'f': 0, 't': 1, 'b': 2, 'n': 3, 'h': 4, 'k': 5, 'm': 6, 'g': 7, 'w': 8}
    img = render(c, ramps, z, OUTLINE, bias={'t': -0.2, 'h': -0.3, 'n': -0.3, 'k': -0.3, 'g': -0.3, 'f': -0.1, 'm': -0.2})
    pen = Pen(img)
    p = pen.p
    # 날개 끝 흰 깃
    for x, y in ((32, by + 3), (34, by + 4), (36, by + 3), (38, by + 4), (33, by + 2)):
        p(x, y, WHITE[4])
    # 몸 깃 결
    for x in range(24, 50, 4):
        for y in range(by - 6, by + 8, 4):
            if c.grid[y][x] == 'b':
                p(x, y, FEATHER[3])
    # 큰 눈과 속눈썹
    if neck != 'buried':
        ex, ey = hx, hy - 1
        if blink:
            for x in range(ex - 1, ex + 3):
                p(x, ey + 1, EYE)
        else:
            pen.stamp(ex - 1, ey - 1, ["www", "wEE", "wEE"], {'w': EYE_W, 'E': RED if red else EYE})
        p(ex - 2, ey - 2, EYE); p(ex, ey - 3, EYE); p(ex + 2, ey - 2, EYE)
    # 발톱
    for top, knee, foot in LG:
        p(round(foot[0] + 6), round(foot[1]), CLAW); p(round(foot[0] + 7), round(foot[1]), CLAW)
    for k in range(dust):
        for x, y in ((LG[1][2][0] - 4, G - 2), (LG[1][2][0] - 8, G - 4), (LG[1][2][0] - 2, G - 6), (LG[1][2][0] - 11, G - 1)):
            p(round(x - k * 3), y - k, SAND[4]); p(round(x - k * 3) + 1, y - k, SAND[3])
    return img, G


POSES = [
    dict(),
    dict(blink=True, dy=1),
    dict(legs='walk', step=3, neck='up', dy=-1),
    dict(legs='walk', step=-3, neck='up'),
    dict(neck='buried', dy=2),
    dict(neck='up', legs='scrape', step=-2, red=True, dust=2),
    dict(neck='forward', legs='run', red=True, dust=1, dy=-2),
    dict(neck='up', legs='sit', sit=True, dust=2),
    dict(neck='up', legs='sit', sit=True, blink=True),
]
if __name__ == '__main__':
    make_enemy('ostrich', build, POSES, HERE, anchor_x=BX)
