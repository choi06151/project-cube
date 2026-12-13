"""들쥐 도적단(초원 떼) 완성형 도트. 크기 0.4 → 귀~발 20px. 2등신 들쥐: 큰 머리·둥근 귀·뾰족 주둥이, 붉은 두건, 허리 자루, 밀 이삭 창.
작아서 도형 대신 글자 격자로 직접 찍는다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy, canvas_from_rows, thin_line

W, H = 52, 26
OX, OY = 14, 4       # 격자를 놓는 자리(창이 앞뒤로 뻗을 여백)
G = OY + 19          # 발끝 줄
BX = OX + 11         # 몸 가운데
OUTLINE = style_outline(38)
FUR = style_ramp(36, 0.42, 0.16)
CREAM = style_ramp(40, 0.22, 0.06)
HOOD = style_ramp(356, 0.60, 0.40, cool=0.05)
SACK = far_of(style_ramp(30, 0.36, 0.2))
PINK = style_ramp(350, 0.35, 0.25)[4]
SHAFT = style_ramp(34, 0.40, 0.3)[1]
GRAIN = style_ramp(44, 0.55, 0.35)
GLEAM = hexc('fff2a8')

HEAD = [
    "..........eee........",
    ".........eeeee.......",
    "...rr...reeeee.......",
    "..rrrr.rrreeee.......",
    ".rrrrrrrrrrhhhh......",
    "rrr..rrrrrhhhhhh.....",
    "rr....rrrhhhhhhhh....",
    ".......rrhhhhhhhhhh..",
    "........rhhhhhhhhhhh.",
    ".........hhhhhhhhhh..",
    "..........hhhhhhh....",
]
BODY = [
    ".........bbbbbbb.....",
    "........bbbbbwww.....",
    ".......sbbbbwwwww....",
    "......sssbbbwwwww....",
    "......sssbbbbwwww....",
    ".......sbbbbbwww.....",
    "........bbbbbbb......",
]
LEGS = {
    0: ["........ff...kk......", ".......fff...kkk....."],
    1: [".......ff.....kk.....", "......fff.....kkk...."],
    2: ".........ff.kk........|.........fffkkk.......".split('|'),
    3: ["......ff......kk.....", ".....fff......kkk...."],
}
HOOD_TAIL = {0: None, 1: [(0, 5), (1, 6)], -1: [(1, 4)]}


def build(dy=0, lean=0, legs=0, spear='shoulder', gleam=False, nose=False, flutter=0):
    """spear: shoulder | forward | back | thrust | down. legs: 0 서기, 1·2 걷기, 3 내디딤. flutter: 두건 끝 펄럭임."""
    c = Canvas(W, H)
    canvas_from_rows(LEGS[legs], W, H, OX, OY + 18, c)
    canvas_from_rows(BODY, W, H, OX, OY + 11 + dy, c)
    head = [row for row in HEAD]
    if flutter:
        head[5] = ("." + head[5][:-1]) if flutter > 0 else head[5]
        head[6] = ".rr..." + head[6][6:] if flutter > 0 else "r....." + head[6][6:]
    canvas_from_rows(head, W, H, OX + lean, OY + dy, c)
    ramps = {'f': far_of(FUR), 'k': FUR, 'b': FUR, 'w': CREAM, 's': SACK, 'h': FUR, 'e': FUR, 'r': HOOD}
    z = {'f': 0, 's': 1, 'b': 2, 'w': 3, 'k': 4, 'h': 6, 'r': 7, 'e': 5}
    img = render(c, ramps, z, OUTLINE, bias={'w': -0.1, 'h': -0.12})
    pen = Pen(img)
    p = pen.p
    hx, hy = OX + lean, OY + dy
    # 귀 안쪽
    for x, y in ((11, 1), (12, 1), (11, 2), (12, 2)):
        p(hx + x, hy + y, PINK)
    # 눈(2x2, 반짝임), 코, 볼
    for x, y in ((15, 6), (16, 6), (15, 7), (16, 7)):
        p(hx + x, hy + y, OUTLINE)
    p(hx + 15, hy + 6, CREAM[5])
    p(hx + 19, hy + 8 - (1 if nose else 0), PINK)
    p(hx + 17, hy + 9, CREAM[4])
    # 꼬리(가는 분홍 줄)
    bx, by = OX, OY + 11 + dy
    for i, (tx, ty) in enumerate(((6, 5), (5, 5), (4, 4), (3, 3), (3, 2), (4, 1))):
        p(bx + tx, by + ty, PINK if i % 2 else FUR[2])
    # 창
    hand = {'shoulder': (BX + 2, OY + 13), 'forward': (BX + 4, OY + 14), 'back': (BX - 1, OY + 14),
            'thrust': (BX + 7, OY + 13), 'down': (BX + 5, OY + 15)}[spear]
    hand = (hand[0] + (lean if spear in ('thrust',) else 0), hand[1] + dy)
    ang, back = {'shoulder': (-145, 0.3), 'forward': (-3, 0.45), 'back': (-3, 0.75), 'thrust': (-2, 0.3), 'down': (30, 0.45)}[spear]
    L = 21
    dx, dy2 = math.cos(math.radians(ang)), math.sin(math.radians(ang))
    tip = (hand[0] + dx * L * (1 - back), hand[1] + dy2 * L * (1 - back))
    butt = (hand[0] - dx * L * back, hand[1] - dy2 * L * back)
    mid = (butt[0] + (tip[0] - butt[0]) * 0.78, butt[1] + (tip[1] - butt[1]) * 0.78)
    thin_line(pen, butt, mid, SHAFT)
    # 이삭: 낟알 두 줄
    n = 8
    for i in range(n + 1):
        t = i / n
        x = round(mid[0] + (tip[0] - mid[0]) * t)
        y = round(mid[1] + (tip[1] - mid[1]) * t)
        p(x, y, GRAIN[3])
        nx, ny = round(-dy2), round(dx)
        if i % 2 == 0 and i < n:
            p(x + nx, y + ny, GRAIN[1])
            p(x - nx, y - ny, GRAIN[4])
    tx, ty = round(tip[0]), round(tip[1])
    p(tx, ty, GRAIN[5])
    if gleam:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            p(tx + ox, ty + oy, GLEAM)
        p(tx + 2, ty, GLEAM); p(tx, ty - 2, GLEAM)
    # 앞발(창을 쥔 손): 외곽선 + 털
    hx2, hy2 = round(hand[0]), round(hand[1])
    pen.stamp(hx2 - 1, hy2 - 1, ["aa", "AO"], {"O": OUTLINE, "a": FUR[3], "A": FUR[2]})
    return img, G


POSES = [
    dict(spear='shoulder'),
    dict(spear='shoulder', dy=1, nose=True, flutter=1),
    dict(spear='forward', legs=1, lean=1, flutter=1),
    dict(spear='forward', legs=2, lean=1, dy=-1),
    dict(spear='back', legs=3, lean=-1),
    dict(spear='back', legs=3, lean=-1, gleam=True, flutter=1),
    dict(spear='thrust', legs=3, lean=2, flutter=1),
    dict(spear='down', legs=0, lean=1, dy=1),
    dict(spear='down', legs=0, lean=1, dy=1),
]
if __name__ == '__main__':
    make_enemy('field_mouse', build, POSES, HERE, anchor_x=BX)
