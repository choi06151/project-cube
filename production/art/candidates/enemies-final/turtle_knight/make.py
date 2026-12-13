"""거북 기사(호수 중장) 완성형 도트. 크기 2.2 → 투구~발 약 94px. 두 발로 선 통통한 거북, 등껍질이 몸의 3분의 2, 이끼 낀 짙은 초록 껍질의
육각 무늬와 따개비, 큰 조개껍데기 투구, 분홍 산호 가지 창, 투구 틈의 노란 눈. 구르기 전 껍질 테두리가 푸르게 빛난다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 150, 110
G = 105
BX = 64
OUTLINE = style_outline(150)
SHELL = style_ramp(140, 0.42, 0.22)
SKIN = style_ramp(88, 0.36, 0.18)
PLAST = style_ramp(46, 0.36, 0.14)
CLAM = PLAST  # 조개 투구와 배딱지가 같은 베이지(색 수 절약)
CORAL = style_ramp(352, 0.46, 0.30, cool=0.04)
BARN = hexc('d8d0c0'); BARN_D = hexc('8a8478')
EYE = hexc('ffd84a')
RIM = hexc('7fe6ff')


def hexes(pen, c, ch, color, color_hi, size=7):
    for y in range(c.H):
        for x in range(c.W):
            if c.grid[y][x] != ch:
                continue
            col = (x // size + (y // size) % 2 * 0.5)
            fx = (x + ((y // size) % 2) * size // 2) % size
            fy = y % size
            if fx == 0 or fy == 0:
                pen.p(x, y, color)
            elif fx == 1 and fy == 1:
                pen.p(x, y, color_hi)


def build(spear='rest', dy=0, lean=0, legs=(0, 0), rim=False, flipped=False, chest=0):
    """spear: rest(세워 짚음) | back(당김) | thrust(찌름). flipped: 뒤집혀 버둥(회수)."""
    c = Canvas(W, H)
    if flipped:
        # 뒤집힌 껍질 위에 배와 팔다리가 하늘로
        c.ellipse(BX, G - 12, 34, 13, 's')
        c.ellipse(BX, G - 22, 28, 9, 'w')
        for x, a in ((BX - 22, -0.6), (BX - 8, -0.2), (BX + 10, 0.3), (BX + 24, 0.7)):
            c.line([(x, G - 26), (x + a * 10, G - 38)], 'k', 7)
        c.ellipse(BX + 34, G - 26, 8, 7, 'k')
        ramps = {'s': SHELL, 'w': PLAST, 'k': SKIN}
        img = render(c, ramps, {'s': 0, 'w': 1, 'k': 2}, OUTLINE)
        pen = Pen(img)
        for x in range(BX - 26, BX + 26, 6):
            pen.p(x, G - 22, PLAST[1])
        pen.p(BX + 37, G - 28, EYE); pen.p(BX + 38, G - 28, EYE)
        # 굴러간 투구
        pen.stamp(BX - 50, G - 12, ["..OOOOOO..", ".OccccccO.", "OcCccCccCO", "OcccCcccCO", "OOOOOOOOOO"], {'O': OUTLINE, 'c': CLAM[3], 'C': CLAM[1]})
        return img, G
    L = lean
    by = 40 + dy
    # 다리(짧고 굵게)
    for (x, ch), lift in zip(((48, 'f'), (68, 'k')), legs):
        c.poly([(x + L * 0.3, 88 + dy), (x + 13 + L * 0.3, 88 + dy), (x + 14, G - lift), (x - 1, G - lift)], ch)
        c.ellipse(x + 7, G - 1 - lift, 9, 3, ch)
    # 등껍질(뒤쪽, 몸의 2/3)
    c.ellipse(52 + L, by + 26, 26, 34, 's')
    # 배(앞쪽 배딱지, 가슴을 내밂)
    c.ellipse(68 + L + chest, by + 30, 14, 26, 'w')
    # 머리
    hx, hy = 76 + L, by - 6
    c.ellipse(hx, hy + 2, 10, 9, 'h')
    # 조개 투구
    c.poly([(hx - 17, hy + 2), (hx - 13, hy - 15), (hx + 2, hy - 21), (hx + 16, hy - 13), (hx + 18, hy - 1), (hx + 4, hy - 3)], 'c')
    # 창(산호 가지): 손 위치
    hand = {'rest': (88 + L, by + 30), 'back': (64 + L, by + 30), 'thrust': (104 + L, by + 26)}[spear]
    if spear == 'rest':
        shaft = [(hand[0] + 2, G - 1), (hand[0], by - 30)]
        tines = [[(hand[0], by - 24), (hand[0] - 6, by - 32)], [(hand[0], by - 20), (hand[0] + 6, by - 28)], [(hand[0], by - 28), (hand[0] + 3, by - 36)]]
    else:
        d = 1
        shaft = [(hand[0] - 34, hand[1] + 3), (hand[0] + 30, hand[1] - 3)]
        tx, ty = shaft[1]
        tines = [[(tx - 6, ty), (tx + 2, ty - 7)], [(tx - 4, ty + 1), (tx + 3, ty + 7)], [(tx - 1, ty), (tx + 8, ty - 2)]]
    c.line(shaft, 'r', 3.4)
    for t in tines:
        c.line(t, 'r', 3.0)
    # 팔(창을 쥔)
    c.line([(66 + L, by + 18), hand], 'a', 7)
    c.ellipse(hand[0], hand[1], 4.5, 4.5, 'a')
    ramps = {'f': far_of(SKIN), 'k': SKIN, 's': SHELL, 'w': PLAST, 'h': SKIN, 'c': CLAM, 'r': CORAL, 'a': SKIN}
    z = {'f': 0, 's': 1, 'k': 2, 'w': 3, 'h': 4, 'c': 5, 'r': 6, 'a': 7}
    img = render(c, ramps, z, OUTLINE, bias={'c': -0.15, 'r': -0.2, 'w': -0.05})
    pen = Pen(img)
    p = pen.p
    hexes(pen, c, 's', SHELL[1], SHELL[4])
    # 배딱지 가로 줄
    for y in range(by + 10, by + 54, 7):
        for x in range(W):
            if c.grid[y][x] == 'w' and img.getpixel((x, y)) != OUTLINE:
                p(x, y, PLAST[1])
    # 이끼·따개비
    for x, y in ((40, by + 2), (44, by - 2), (36, by + 10), (30, by + 26), (34, by + 40)):
        X = x + L
        if c.grid[y][X] == 's':
            pen.stamp(X - 1, y - 1, [".b.", "bBb", ".b."], {'b': BARN_D, 'B': BARN})
    for x, y in ((48, by - 6), (52, by - 7), (56, by - 6), (30, by + 14)):
        X = x + L
        if c.grid[y][X] == 's':
            p(X, y, style_ramp(100, 0.5, 0.4)[3]); p(X + 1, y, style_ramp(100, 0.5, 0.4)[2])
    # 조개 투구 골
    for k in range(5):
        a = math.radians(200 + k * 30)
        for r in range(4, 19):
            x, y = round(hx + 1 + math.cos(a) * r), round(hy - 2 + math.sin(a) * r * 0.9)
            if c.grid[y][x] == 'c' and img.getpixel((x, y)) != OUTLINE:
                p(x, y, CLAM[1])
    # 투구 틈의 노란 눈
    p(hx + 5, hy + 1, EYE); p(hx + 6, hy + 1, EYE); p(hx + 4, hy + 1, OUTLINE)
    p(hx + 9, hy + 5, OUTLINE)
    if rim:
        for y in range(H):
            for x in range(W):
                if c.grid[y][x] == 's' and img.getpixel((x, y)) == OUTLINE:
                    p(x, y, RIM)
    return img, G


POSES = [
    dict(spear='rest', chest=1),
    dict(spear='rest', chest=2, dy=1),
    dict(spear='rest', legs=(4, 0), lean=1),
    dict(spear='rest', legs=(0, 4), lean=1, dy=-1),
    dict(spear='back', lean=-2),
    dict(spear='back', lean=-3, rim=True),
    dict(spear='thrust', lean=5, legs=(0, 2)),
    dict(flipped=True),
    dict(flipped=True),
]
if __name__ == '__main__':
    make_enemy('turtle_knight', build, POSES, HERE, anchor_x=BX)
