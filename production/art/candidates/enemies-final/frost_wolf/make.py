"""서리 늑대(설원 돌격) 완성형 도트. 크기 1.1 → 귀~발 약 46px. 다 자란 늑대: 어깨가 높고 허리가 가늘다. 눈처럼 흰 털,
목과 등줄기 갈기가 고드름으로 되어 뒤로 뻗는다. 눈과 입 안이 얼음빛 파랑. 울부짖을 때 푸른 김, 발밑이 언다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 84, 60
G = 55
BX = 38
OUTLINE = style_outline(225)
FUR = style_ramp(218, 0.20, 0.04, cool=0.05, values=(0.40, 0.54, 0.67, 0.79, 0.88, 0.95))
FAR = far_of(FUR)
ICE = style_ramp(196, 0.50, 0.24, cool=0.0, values=(0.36, 0.50, 0.64, 0.78, 0.89, 0.97))
EYE = hexc('7fe0ff'); EYE_HI = hexc('e8fbff')
MOUTH = hexc('3a8ac0')
BREATH = hexc('bfefff')


def leg(c, top, knee, foot, ch, w=4.2):
    c.line([top, knee, foot], ch, w)
    c.ellipse(foot[0] + 1, foot[1] - 0.5, 2.8, 1.6, ch)


def build(dy=0, head='rest', legs='stand', low=0, breath=0, frost=False, tilt=0, step=0):
    """head: rest | howl | dash. legs: stand | walk | dash | slide."""
    c = Canvas(W, H)
    by = 30 + dy + low
    # 다리 (먼 쪽 둘, 가까운 쪽 둘)
    s = step
    LEGS = {
        'stand': [((26, by + 4), (22, by + 14), (24, G - 1)), ((46, by + 4), (46, by + 14), (46, G - 1)),
                  ((30, by + 4), (27, by + 15), (30, G - 1)), ((50, by + 4), (50, by + 14), (51, G - 1))],
        'walk': [((26, by + 4), (21 - s, by + 14), (22 - s * 2, G - 1)), ((46, by + 4), (47 + s, by + 13), (49 + s * 2, G - 2 - s)),
                 ((30, by + 4), (28 + s, by + 14), (32 + s * 2, G - 2 - s)), ((50, by + 4), (49 - s, by + 14), (47 - s * 2, G - 1))],
        'dash': [((26, by + 4), (16, by + 9), (10, by + 12)), ((46, by + 4), (56, by + 8), (62, by + 10)),
                 ((30, by + 4), (20, by + 10), (14, by + 14)), ((50, by + 4), (60, by + 9), (66, by + 12))],
        'slide': [((26, by + 4), (18, by + 12), (14, G - 1)), ((46, by + 4), (54, by + 12), (58, G - 1)),
                  ((30, by + 4), (24, by + 13), (20, G - 1)), ((50, by + 4), (58, by + 13), (63, G - 1))],
    }[legs]
    for (t, k, f), ch in zip(LEGS, ('f', 'f', 'k', 'n')):
        leg(c, t, k, f, ch)
    # 꼬리(풍성하게 낮게)
    c.poly([(22, by - 2), (12, by + 2), (8, by + 10), (12, by + 12), (18, by + 6), (24, by + 4)], 't')
    # 몸통: 가슴이 깊고 허리가 가늘다
    c.poly([(21, by - 4), (34, by - 7), (48, by - 8), (57, by - 3), (57, by + 8), (48, by + 11), (36, by + 7), (26, by + 7), (20, by + 3)], 'b')
    # 목과 머리
    hy = by - 8 + (-6 if head == 'howl' else 4 if head == 'dash' else 0)
    hx = 56 + (2 if head == 'dash' else 0)
    if head == 'howl':
        c.poly([(48, by - 6), (56, by + 4), (60, hy + 2), (55, hy - 4)], 'h')
        c.poly([(54, hy - 3), (60, hy - 7), (68, hy - 14), (71, hy - 11), (64, hy - 4), (61, hy + 3)], 'h')   # 들어 올린 주둥이
        c.poly([(54, hy - 2), (52, hy - 10), (57, hy - 5)], 'e')
    else:
        c.poly([(48, by - 6), (56, by + 4), (60, hy + 6), (58, hy - 2)], 'h')
        c.poly([(54, hy - 1), (60, hy - 4), (66, hy - 2), (74, hy + 1), (74, hy + 4), (66, hy + 6), (58, hy + 6)], 'h')
        c.poly([(56, hy - 2), (55, hy - 10), (61, hy - 4)], 'e')
    # 고드름 갈기: 목과 등줄기에서 뒤로 뻗는 삼각형들
    spikes = [(57, by - 9), (50, by - 9), (43, by - 8), (36, by - 7)]
    for i, (x, y) in enumerate(spikes):
        ln = 11 - i * 1.5
        c.poly([(x + 2, y + 4), (x - ln, y - ln * 0.55), (x - 4, y + 4)], 'i')
    # 앞가슴 갈기
    c.poly([(56, by), (60, by + 6), (55, by + 5)], 'i')
    ramps = {'f': FAR, 't': FUR, 'b': FUR, 'k': FUR, 'n': FUR, 'h': FUR, 'e': FUR, 'i': ICE}
    z = {'f': 0, 't': 1, 'b': 2, 'k': 3, 'n': 4, 'i': 5, 'h': 6, 'e': 5.5}
    if tilt:
        pass
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.1, 'h': -0.1, 'i': -0.15})
    pen = Pen(img)
    p = pen.p
    # 털 결(배 아래 그늘), 꼬리 끝
    for x in range(30, 50, 3):
        p(x, by + 6, FUR[1])
    # 눈·입
    if head == 'howl':
        p(62, hy - 6, EYE); p(63, hy - 7, EYE_HI); p(61, hy - 6, OUTLINE)
        for x, y in ((66, hy - 8), (67, hy - 9), (68, hy - 9), (67, hy - 8)):
            p(x, y, MOUTH)
        for k in range(breath):
            for x, y in ((71, hy - 15), (73, hy - 17), (70, hy - 18), (74, hy - 20), (72, hy - 21)):
                p(x + k, y - k * 2, BREATH)
    else:
        p(63, hy, EYE); p(64, hy, EYE); p(64, hy - 1, EYE_HI); p(62, hy, OUTLINE); p(63, hy - 1, OUTLINE)
        p(74, hy + 1, OUTLINE)
        for x in range(66, 73):
            p(x, hy + 4, MOUTH if x % 3 else EYE_HI)
        for k in range(breath):
            for x, y in ((76, hy + 3), (78, hy + 2), (80, hy + 4)):
                p(x + k * 2, y, BREATH)
    if frost:
        for x in range(10, 70):
            if (x * 7) % 5 < 3:
                p(x, G, ICE[4] if x % 2 else ICE[5])
                if x % 4 == 0:
                    p(x, G - 1, ICE[5])
    return img, G


POSES = [
    dict(breath=1),
    dict(dy=1, breath=2),
    dict(legs='walk', step=2, low=1),
    dict(legs='walk', step=-2, low=1),
    dict(head='howl', breath=1),
    dict(head='howl', breath=3, frost=True),
    dict(head='dash', legs='dash', low=9, frost=True),
    dict(head='rest', legs='slide', low=4),
    dict(head='rest', legs='slide', low=4),
]
if __name__ == '__main__':
    make_enemy('frost_wolf', build, POSES, HERE, anchor_x=BX)
