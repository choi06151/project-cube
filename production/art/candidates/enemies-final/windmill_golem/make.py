"""풍차 골렘(초원 중장) 완성형 도트. 크기 2.5 → 지붕~발 약 106px. 이끼 낀 돌덩이 통짜 몸, 머리 대신 작은 풍차 지붕(창문 눈에 노란 불빛),
어깨에서 천을 댄 나무 날개 네 장, 등의 놋쇠 톱니바퀴(약점, 공격 준비 때 빨라지며 빛남)."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 140, 124
G = 120
BX = 66
OUTLINE = style_outline(32)
STONE = style_ramp(32, 0.33, 0.14)
WOOD = style_ramp(26, 0.44, 0.22)
CLOTH_R = style_ramp(356, 0.46, 0.30, cool=0.05)
CLOTH_W = style_ramp(40, 0.14, 0.04, values=(0.42, 0.55, 0.68, 0.79, 0.87, 0.93))
ROOF = CLOTH_R  # 지붕과 날개 천의 붉은색을 같이 쓴다(색 수 절약)
BRASS = style_ramp(42, 0.58, 0.40, cool=0.05)
MOSS = [style_ramp(96, 0.45, 0.35)[i] for i in (1, 2, 3)]
WIN = hexc('ffd860'); WIN_HI = hexc('fff4c0'); WIN_OFF = hexc('3a2a20')
STEAM = hexc('e8ecf0')


def build(sail=0.0, dy=0, legs=(0, 0), lean=0, gear=0, window='on', steam=False, crack=False):
    """sail: 날개 회전(도). legs: (먼 다리, 가까운 다리) 들기. gear: 0 보통 / 1 빨라짐(빛) / 2 가장 밝음."""
    c = Canvas(W, H)
    # 등의 톱니바퀴(몸 뒤로 반쯤 나옴)
    gx, gy = 40 + lean, 70 + dy
    c.ellipse(gx, gy, 10, 10, 'g')
    # 다리: 돌 기둥
    for (x, ch), lift in zip(((52, 'f'), (70, 'k')), legs):
        c.poly([(x, 92 + dy), (x + 15, 92 + dy), (x + 16, G - lift), (x - 1, G - lift)], ch)
    # 몸통: 아래가 넓은 돌 더미
    c.poly([(44 + lean, 50 + dy), (86 + lean, 50 + dy), (92 + lean, 70 + dy), (90 + lean, 96 + dy), (42 + lean, 96 + dy), (38 + lean, 72 + dy)], 'b')
    # 풍차 집(머리): 벽 + 원뿔 지붕
    hx = 56 + lean
    c.poly([(hx, 34 + dy), (hx + 22, 34 + dy), (hx + 23, 52 + dy), (hx - 1, 52 + dy)], 'h')
    c.poly([(hx - 4, 35 + dy), (hx + 11, 14 + dy), (hx + 26, 35 + dy)], 'r')
    # 날개 네 장: 어깨 앞 축에서
    hub = (84 + lean, 58 + dy)
    sails = []
    for k in range(4):
        a = math.radians(sail + 90 * k + 20)
        d = (math.cos(a), math.sin(a))
        n = (-d[1], d[0])
        tip = (hub[0] + d[0] * 40, hub[1] + d[1] * 40)
        a0 = (hub[0] + d[0] * 10, hub[1] + d[1] * 10)
        c.poly([a0, tip, (tip[0] + n[0] * 9, tip[1] + n[1] * 9), (a0[0] + n[0] * 7, a0[1] + n[1] * 7)], 'c')
        c.line([hub, tip], 'w', 3.2)
        sails.append((d, n))
    c.ellipse(hub[0], hub[1], 4, 4, 'x')
    ramps = {'g': BRASS, 'f': far_of(STONE), 'k': STONE, 'b': STONE, 'h': STONE, 'r': ROOF, 'c': CLOTH_W, 'w': WOOD, 'x': WOOD}
    z = {'g': 0, 'f': 1, 'b': 2, 'k': 3, 'h': 4, 'r': 5, 'c': 6, 'w': 7, 'x': 8}
    img = render(c, ramps, z, OUTLINE, bias={'c': -0.1})
    pen = Pen(img)
    p = pen.p
    # 돌 쌓은 이음새: 엇갈린 벽돌 줄
    for row, y in enumerate(range(56, 96, 8)):
        yy = y + dy
        for x in range(36, 96):
            X = x + lean
            if c.grid[yy][X] == 'b':
                p(X, yy, STONE[1])
        for x in range(40 + (8 if row % 2 else 0), 96, 16):
            X = x + lean
            for t in range(1, 8):
                if c.grid[yy + t][X] == 'b':
                    p(X, yy + t, STONE[1])
            if c.grid[yy + 1][X + 1] == 'b':
                p(X + 1, yy + 1, STONE[4])
    # 벽(머리)의 판자 줄
    for y in range(38, 52, 4):
        for x in range(hx, hx + 22):
            if c.grid[y + dy][x] == 'h':
                p(x, y + dy, STONE[1])
    # 지붕 기와 줄
    for y in range(20, 35, 4):
        for x in range(hx - 4, hx + 26):
            if c.grid[y + dy][x] == 'r' and (x + y) % 2 == 0:
                p(x, y + dy, ROOF[1])
    # 이끼(어깨·지붕 끝·발치)
    for x, y in ((46, 51), (47, 51), (48, 52), (60, 51), (61, 51), (78, 51), (79, 52), (40, 73), (41, 74), (89, 72), (44, 95), (45, 95)):
        X, Y = x + lean, y + dy
        if c.grid[Y][X] in ('b',):
            p(X, Y, MOSS[1]); p(X, Y - 1, MOSS[2]) if c.grid[Y - 1][X] == 'b' else None
    # 창문 눈 두 개
    for wx in (hx + 9, hx + 16):
        col = WIN if window == 'on' else WIN_OFF
        for x in range(wx, wx + 4):
            for y in range(41 + dy, 46 + dy):
                p(x, y, col)
        if window == 'on':
            p(wx, 41 + dy, WIN_HI); p(wx + 1, 41 + dy, WIN_HI)
        for y in range(41 + dy, 46 + dy):
            p(wx + 2, y, ROOF[1] if window == 'on' else OUTLINE)
    # 날개 천의 붉은 줄무늬
    for (d, nv) in sails:
        for t in range(10, 41):
            if (t // 5) % 2 == 0:
                for s in range(0, 9):
                    x = round(hub[0] + d[0] * t + nv[0] * s)
                    y = round(hub[1] + d[1] * t + nv[1] * s)
                    if 0 <= x < W and 0 <= y < H and c.grid[y][x] == 'c':
                        p(x, y, CLOTH_R[3 if s < 4 else 2])
    # 톱니 이빨과 빛
    for k in range(10):
        a = math.radians(k * 36 + gear * 15 + sail * 0.5)
        x, y = round(gx + math.cos(a) * 11), round(gy + math.sin(a) * 11)
        if c.grid[y][x] is None:
            pen.stamp(x - 1, y - 1, ["OOO", "ObO", "OOO"], {'O': OUTLINE, 'b': BRASS[3 + min(gear, 2)]})
    if gear:
        for r in (3, 6):
            for k in range(8):
                a = math.radians(k * 45 + gear * 20)
                p(round(gx + math.cos(a) * r), round(gy + math.sin(a) * r), BRASS[5] if gear == 2 else BRASS[4])
    if crack:
        for x, y in ((60, 60), (61, 61), (61, 62), (62, 63), (62, 64)):
            p(x + lean, y + dy, OUTLINE)
    if steam:
        for x, y in ((30, 56), (28, 52), (31, 48), (27, 45), (30, 42)):
            p(x + lean, y + dy, STEAM)
    return img, G


POSES = [
    dict(sail=0),
    dict(sail=22, dy=1),
    dict(sail=40, legs=(6, 0), dy=-1),
    dict(sail=55, legs=(0, 6), dy=-1),
    dict(sail=-30, lean=-2, gear=1),
    dict(sail=-45, lean=-3, gear=2, window='on'),
    dict(sail=60, lean=3, gear=2),
    dict(sail=10, dy=2, steam=True, gear=0),
    dict(sail=10, dy=2, steam=True, gear=0, window='off', crack=True),
]
if __name__ == '__main__':
    make_enemy('windmill_golem', build, POSES, HERE, anchor_x=BX)
