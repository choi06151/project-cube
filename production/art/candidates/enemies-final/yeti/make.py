"""설인(설원 중장) 완성형 도트. 크기 2.8 → 머리~발 약 116px. 상체가 크고 팔이 무릎 아래까지 내려오는 역삼각형 몸, 온몸 흰 털,
털 없는 얼굴·손바닥·발바닥만 푸른빛. 이마의 작은 뿔 둘, 아래턱에서 위로 솟은 어금니. 주먹을 치켜들면 손마디에 얼음이 끼며 빛난다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 140, 136
G = 132
BX = 64
OUTLINE = style_outline(222)
FUR = style_ramp(218, 0.18, 0.04, cool=0.05, values=(0.40, 0.54, 0.67, 0.79, 0.88, 0.95))
SKIN = style_ramp(206, 0.44, 0.24)
HORN = style_ramp(40, 0.24, 0.08)
ICE = hexc('bff0ff'); ICE_HI = hexc('ffffff')
EYE = hexc('ffe27a')
BREATH = hexc('e6f6ff')


def build(arms='rest', dy=0, lean=0, legs=(0, 0), glow=0, breath=0, stuck=False, mouth='shut'):
    """arms: rest | scratch | walk | raise | slam | stuck."""
    c = Canvas(W, H)
    by = 46 + dy
    L = lean
    # 다리(짧고 굵게) + 발
    for (x, ch), lift in zip(((48, 'f'), (70, 'k')), legs):
        c.poly([(x + L * 0.3, 96 + dy), (x + 16 + L * 0.3, 96 + dy), (x + 17, G - 3 - lift), (x - 1, G - 3 - lift)], ch)
        c.ellipse(x + 9, G - 2 - lift, 11, 3.5, ch)
    # 팔 자세 (어깨, 팔꿈치, 주먹)
    A = {
        'rest': (((40, by + 8), (30, by + 34), (32, by + 62)), ((88, by + 8), (98, by + 34), (98, by + 62))),
        'scratch': (((40, by + 8), (30, by + 34), (32, by + 62)), ((88, by + 8), (98, by + 30), (82, by + 26))),
        'walk': (((40, by + 8), (34, by + 36), (42, G - 8 - dy)), ((88, by + 8), (100, by + 34), (104, G - 8 - dy))),
        'raise': (((42, by + 6), (40, by - 18), (56, by - 34)), ((86, by + 6), (90, by - 18), (76, by - 36))),
        'slam': (((44, by + 10), (72, by + 38), (98, G - 9 - dy)), ((88, by + 10), (110, by + 34), (118, G - 9 - dy))),
        'stuck': (((44, by + 12), (72, by + 40), (98, G - 4 - dy)), ((88, by + 12), (110, by + 38), (118, G - 4 - dy))),
    }[arms]
    def arm(pts, ch, fist):
        pts = [(x + L, y) for x, y in pts]
        c.line(pts, ch, 14)
        fx, fy = pts[-1]
        c.ellipse(fx, fy, 9.5, 8.5, fist)
        return fx, fy
    far_fist = arm(A[0], 'q', 'Q')
    # 몸통: 역삼각형
    c.poly([(34 + L, by + 2), (60 + L, by - 6), (92 + L, by + 2), (98 + L, by + 18), (84 + L, 100 + dy), (48 + L, 100 + dy), (36 + L, by + 22)], 'b')
    c.ellipse(42 + L, by + 8, 11, 10, 'b')
    c.ellipse(90 + L, by + 8, 11, 10, 'b')
    # 머리: 어깨 사이에 박힘(오른쪽으로 치우친 3/4)
    hx, hy = 72 + L, by - 4
    c.ellipse(hx, hy, 13, 12, 'h')
    c.ellipse(hx + 5, hy + 3, 8.5, 7.5, 's')     # 털 없는 얼굴
    # 이마 뿔 둘
    c.poly([(hx - 4, hy - 9), (hx - 6, hy - 18), (hx, hy - 11)], 'a')
    c.poly([(hx + 5, hy - 9), (hx + 6, hy - 17), (hx + 9, hy - 9)], 'a')
    near_fist = arm(A[1], 'n', 'N')
    ramps = {'f': far_of(FUR), 'k': FUR, 'q': far_of(FUR), 'Q': far_of(SKIN), 'b': FUR, 'h': FUR, 's': SKIN, 'a': HORN, 'n': FUR, 'N': SKIN}
    z = {'f': 0, 'q': 1, 'Q': 1.5, 'k': 2, 'b': 3, 'h': 4, 's': 5, 'a': 4.5, 'n': 6, 'N': 7}
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.12, 'h': -0.12, 'n': -0.05, 'a': -0.2})
    pen = Pen(img)
    p = pen.p
    # 털 결: 짧은 갈고리 줄
    for y in range(by + 4, 98 + dy, 6):
        for x in range(38 + L + (y // 6) % 2 * 3, 96 + L, 7):
            if c.grid[y][x] == 'b' and c.grid[y + 1][x - 1] == 'b':
                p(x, y, FUR[2]); p(x - 1, y + 1, FUR[2])
    # 어깨 눈
    for x in range(40 + L, 60 + L):
        y = by - 3 + int(abs(x - 50 - L) / 5)
        if c.grid[y][x] == 'b':
            p(x, y, ICE_HI if x % 3 else FUR[5])
    # 얼굴: 눈, 코, 아래 어금니
    ex, ey = hx + 4, hy + 1
    for x in (ex, ex + 6):
        p(x, ey, EYE); p(x + 1, ey, EYE); p(x, ey - 1, OUTLINE); p(x + 1, ey - 1, OUTLINE)
    p(ex + 3, ey + 3, SKIN[0]); p(ex + 4, ey + 3, SKIN[0])
    my = ey + 6
    for x in range(ex - 1, ex + 9):
        p(x, my, OUTLINE)
    if mouth == 'open':
        for x in range(ex, ex + 8):
            p(x, my + 1, SKIN[0]); p(x, my + 2, OUTLINE)
    for tx in (ex, ex + 7):
        p(tx, my - 1, HORN[5]); p(tx, my - 2, HORN[4])
    # 손마디 얼음
    if glow:
        for fx, fy in (far_fist, near_fist):
            for k in range(-4, 5, 2):
                y = round(fy - 6)
                p(round(fx + k), y, ICE_HI if glow == 2 else ICE)
                p(round(fx + k), y - 1, ICE if glow == 2 else FUR[5])
    # 입김
    for k in range(breath):
        for x, y in ((hx + 15, hy + 8), (hx + 18, hy + 6), (hx + 21, hy + 7)):
            p(x + k * 3, y - k, BREATH)
    if stuck:
        for fx, fy in (far_fist, near_fist):
            for k in range(-9, 10):
                if k % 2 == 0:
                    p(round(fx + k), G - 1, ICE_HI); p(round(fx + k + 1), G - 2 + abs(k) // 5, FUR[5])
    return img, G


POSES = [
    dict(arms='rest', breath=1),
    dict(arms='scratch', dy=1, breath=2),
    dict(arms='walk', legs=(5, 0), lean=2, dy=4),
    dict(arms='walk', legs=(0, 5), lean=2, dy=3),
    dict(arms='raise', dy=-2, mouth='open'),
    dict(arms='raise', dy=-3, glow=2, mouth='open', breath=2),
    dict(arms='slam', dy=10, lean=4, glow=1, mouth='open'),
    dict(arms='stuck', dy=12, lean=4, stuck=True, breath=1),
    dict(arms='stuck', dy=12, lean=4, stuck=True),
]
if __name__ == '__main__':
    make_enemy('yeti', build, POSES, HERE, anchor_x=BX)
